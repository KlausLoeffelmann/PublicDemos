using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;
using Windows.Media.Capture;
using Windows.Media.Capture.Frames;
using Windows.Media.MediaProperties;

namespace CameraControlDemo;

/// <summary>
///  A selectable camera, i.e. a <see cref="MediaFrameSourceGroup"/> that offers at
///  least one color source.
/// </summary>
/// <param name="Group">The underlying frame source group.</param>
public sealed record CameraDevice(MediaFrameSourceGroup Group)
{
    /// <summary>
    ///  Gets the human readable device name shown in the device list.
    /// </summary>
    public string DisplayName => Group.DisplayName;

    /// <summary>
    ///  Returns the display name so the type can be bound directly to a ComboBox.
    /// </summary>
    /// <returns>The device display name.</returns>
    public override string ToString() => DisplayName;
}

/// <summary>
///  A selectable capture format of a camera.
/// </summary>
public sealed record CameraFormat
{
    /// <summary>
    ///  Snapshots display/identity metadata while the format's native source is alive.
    /// </summary>
    public CameraFormat(MediaFrameFormat format)
    {
        ArgumentNullException.ThrowIfNull(format);
        Format = format;
        Width = (int)format.VideoFormat.Width;
        Height = (int)format.VideoFormat.Height;
        Subtype = format.Subtype;
        uint numerator = format.FrameRate.Numerator;
        uint denominator = format.FrameRate.Denominator;
        FrameRate = denominator == 0 ? 0 : numerator / (double)denominator;
        Id = string.Create(CultureInfo.InvariantCulture,
            $"{Width}x{Height}:{numerator}/{denominator}:{Subtype}");
    }

    /// <summary>
    ///  Gets the native format owned by the source that published this item.
    /// </summary>
    public MediaFrameFormat Format { get; }

    /// <summary>
    ///  Gets a culture-independent format identifier that survives capture sessions.
    /// </summary>
    public string Id { get; }

    /// <summary>
    ///  Gets the frame width in pixels.
    /// </summary>
    public int Width { get; }

    /// <summary>
    ///  Gets the frame height in pixels.
    /// </summary>
    public int Height { get; }

    /// <summary>
    ///  Gets the nominal frame rate in frames per second.
    /// </summary>
    public double FrameRate { get; }

    /// <summary>
    ///  Gets the source pixel-format name without accessing a retired capture session.
    /// </summary>
    public string Subtype { get; }

    /// <summary>
    ///  Returns a "1920 x 1080 @ 30 fps (NV12)" style description for the ComboBox.
    /// </summary>
    /// <returns>The format description.</returns>
    public override string ToString()
        => $"{Width} x {Height} @ {FrameRate:0.##} fps ({Subtype})";
}

/// <summary>
///  Carries a capture failure to the UI.
/// </summary>
/// <param name="message">A message suitable for display to the user.</param>
/// <param name="exception">The underlying exception, when there is one.</param>
public sealed class CameraErrorEventArgs(string message, Exception? exception = null, int sessionId = 0)
    : EventArgs
{
    /// <summary>
    ///  Gets a message suitable for display to the user.
    /// </summary>
    public string Message { get; } = message;

    /// <summary>
    ///  Gets the underlying exception, if any.
    /// </summary>
    public Exception? Exception { get; } = exception;

    /// <summary>
    ///  Gets the session that failed, so delayed notifications cannot invalidate a newer session.
    /// </summary>
    public int SessionId { get; } = sessionId;
}

/// <summary>
///  Drives a <see cref="MediaCapture"/> based preview and pushes every frame into a
///  <see cref="CameraView"/>.
/// </summary>
/// <remarks>
///  The frame reader asks Media Foundation for BGRA8 in realtime mode and prefers
///  GPU-backed memory. Each callback passes the live <see cref="VideoMediaFrame"/> to
///  the view, which can present its Direct3D surface without a CPU copy. When a device
///  supplies only a software bitmap, the view uploads that bitmap through its DirectX
///  fallback. Holding the frame reference until presentation returns keeps either
///  backing store valid.
/// </remarks>
/// <param name="view">The view that renders the frames.</param>
public sealed class CameraCapture(CameraView view) : IAsyncDisposable
{
    /// <summary>
    ///  The view that presents captured frames.
    /// </summary>
    private readonly CameraView _view = view
        ?? throw new ArgumentNullException(nameof(view));

    /// <summary>
    ///  Serializes <see cref="StartAsync"/> and <see cref="StopAsync"/> so switching
    ///  device or format can never overlap with a running teardown.
    /// </summary>
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly Lock _frameSync = new();
    private TaskCompletionSource<SoftwareBitmap>? _snapshotRequest;
    private int _sessionId;

    /// <summary>
    ///  The active capture session, or <see langword="null"/> while stopped.
    /// </summary>
    private MediaCapture? _mediaCapture;

    /// <summary>
    ///  The active frame reader, or <see langword="null"/> while stopped.
    /// </summary>
    private MediaFrameReader? _frameReader;

    /// <summary>
    ///  Non-zero once a frame handler failure has been reported for the current
    ///  session, so the error is surfaced exactly once instead of per frame.
    /// </summary>
    private int _frameErrorReported;

    /// <summary>
    ///  Raised when capture fails, either during start-up or in the frame handler.
    /// </summary>
    public event EventHandler<CameraErrorEventArgs>? Error;

    /// <summary>
    ///  Gets the capture formats of the currently selected source, in a stable order.
    /// </summary>
    public IReadOnlyList<CameraFormat> SupportedFormats { get; private set; } = [];

    /// <summary>
    ///  Gets the format actually configured on the active source.
    /// </summary>
    public CameraFormat? CurrentFormat { get; private set; }

    /// <summary>
    ///  Gets the current session generation, including stopped sessions.
    /// </summary>
    public int SessionId => Volatile.Read(ref _sessionId);

    /// <summary>
    ///  Enumerates all frame source groups that expose a color video source.
    /// </summary>
    /// <returns>The selectable camera devices.</returns>
    public static async Task<IReadOnlyList<CameraDevice>> GetDevicesAsync()
    {
        IReadOnlyList<MediaFrameSourceGroup> groups =
            await MediaFrameSourceGroup.FindAllAsync();

        return [.. groups
            .Where(group => group.SourceInfos.Any(IsColorVideoSource))
            .Select(group => new CameraDevice(group))];
    }

    /// <summary>
    ///  Starts previewing the given device, optionally with an explicit capture format.
    /// </summary>
    /// <param name="device">The device to preview.</param>
    /// <param name="format">
    ///  The capture format to match against the new source, or <see langword="null"/>
    ///  to restore the saved preference or use the source default.
    /// </param>
    /// <param name="preferredFormatId">A saved format to restore when no explicit format is supplied.</param>
    /// <returns>
    ///  <see langword="true"/> when the preview was started successfully.
    /// </returns>
    public async Task<bool> StartAsync(CameraDevice device, CameraFormat? format, string? preferredFormatId = null)
    {
        ArgumentNullException.ThrowIfNull(device);
        string? requestedId = format?.Id ?? preferredFormatId;

        await _gate.WaitAsync();

        try
        {
            // Always tear the previous session down completely first - that is what
            // makes switching device or format race free.
            await StopCoreAsync();

            Interlocked.Exchange(ref _frameErrorReported, 0);

            MediaCapture mediaCapture = new();

            MediaCaptureInitializationSettings settings = new()
            {
                SourceGroup = device.Group,
                MemoryPreference = MediaCaptureMemoryPreference.Auto,
                StreamingCaptureMode = StreamingCaptureMode.Video,
                SharingMode = MediaCaptureSharingMode.ExclusiveControl
            };

            try
            {
                await mediaCapture.InitializeAsync(settings);
            }
            catch (UnauthorizedAccessException ex)
            {
                mediaCapture.Dispose();

                OnError(
                    "Access to the camera was denied. Enable it under "
                        + "Settings > Privacy & security > Camera and make sure "
                        + "\"Let desktop apps access your camera\" is switched on.",
                    ex);

                return false;
            }
            catch (Exception ex)
            {
                mediaCapture.Dispose();
                OnError($"The camera could not be initialized: {ex.Message}", ex);

                return false;
            }

            _mediaCapture = mediaCapture;

            MediaFrameSource? source = mediaCapture.FrameSources.Values
                .FirstOrDefault(candidate => IsColorVideoSource(candidate.Info));

            if (source is null)
            {
                await StopCoreAsync();
                OnError("The selected device does not expose a color video source.");

                return false;
            }

            SupportedFormats = [.. source.SupportedFormats
                .Where(candidate => candidate.VideoFormat is not null)
                .Select(candidate => new CameraFormat(candidate))
                .OrderByDescending(candidate => candidate.Width * candidate.Height)
                .ThenByDescending(candidate => candidate.FrameRate)];

            CameraFormat? requestedFormat = SupportedFormats.FirstOrDefault(candidate => candidate.Id == requestedId);
            if (format is not null && requestedFormat is null)
            {
                throw new InvalidOperationException("The selected format is no longer offered by this camera.");
            }

            if (requestedFormat is not null)
            {
                // Formats belong to their source/session. Never pass a previous
                // MediaCapture's format object into the newly opened source.
                await source.SetFormatAsync(requestedFormat.Format);
            }

            CurrentFormat = new CameraFormat(source.CurrentFormat);
            // Bgra8 lets Media Foundation do the conversion - never unpack NV12 here.
            MediaFrameReader reader = await mediaCapture.CreateFrameReaderAsync(
                source,
                MediaEncodingSubtypes.Bgra8);

            reader.AcquisitionMode = MediaFrameReaderAcquisitionMode.Realtime;
            reader.FrameArrived += OnFrameArrived;

            lock (_frameSync)
            {
                _frameReader = reader;
            }

            MediaFrameReaderStartStatus status = await reader.StartAsync();

            if (status != MediaFrameReaderStartStatus.Success)
            {
                await StopCoreAsync();
                OnError($"The camera preview could not be started ({status}).");

                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            await StopCoreAsync();
            OnError($"The camera preview could not be started: {ex.Message}", ex);

            return false;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    ///  Stops the preview and releases the reader and the capture device.
    /// </summary>
    /// <returns>A task that completes once everything is torn down.</returns>
    public async Task StopAsync()
    {
        await _gate.WaitAsync();

        try
        {
            await StopCoreAsync();
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    ///  Stops the preview and releases all resources.
    /// </summary>
    /// <returns>A task that completes once everything is torn down.</returns>
    public async ValueTask DisposeAsync()
    {
        await StopAsync();
        _gate.Dispose();
    }

    /// <summary>
    ///  Copies the next frame at its native resolution without reading back the scaled preview.
    /// </summary>
    public async Task<SoftwareBitmap> CaptureSnapshotAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        TaskCompletionSource<SoftwareBitmap> request = new(TaskCreationOptions.RunContinuationsAsynchronously);
        lock (_frameSync)
        {
            if (_frameReader is null)
            {
                throw new InvalidOperationException("Start a camera before taking a snapshot.");
            }

            if (_snapshotRequest is not null)
            {
                throw new InvalidOperationException("A snapshot is already waiting for a frame.");
            }

            _snapshotRequest = request;
        }

        using CancellationTokenRegistration registration = cancellationToken.Register(
            () => request.TrySetCanceled(cancellationToken));
        try
        {
            return await request.Task;
        }
        finally
        {
            lock (_frameSync)
            {
                if (ReferenceEquals(_snapshotRequest, request))
                {
                    _snapshotRequest = null;
                }
            }
        }
    }

    /// <summary>
    ///  Writes an unscaled camera bitmap to a PNG file.
    /// </summary>
    public static async Task SaveSnapshotAsync(SoftwareBitmap bitmap, string filePath)
    {
        ArgumentNullException.ThrowIfNull(bitmap);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        using InMemoryRandomAccessStream stream = new();
        BitmapEncoder encoder = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, stream);
        encoder.SetSoftwareBitmap(bitmap);
        await encoder.FlushAsync();
        using DataReader reader = new(stream.GetInputStreamAt(0));
        uint length = checked((uint)stream.Size);
        await reader.LoadAsync(length);
        byte[] bytes = new byte[length];
        reader.ReadBytes(bytes);
        await File.WriteAllBytesAsync(filePath, bytes);
    }

    /// <summary>
    ///  Determines whether a source info describes a color video stream.
    /// </summary>
    /// <param name="info">The source info to test.</param>
    /// <returns><see langword="true"/> for color preview/record streams.</returns>
    private static bool IsColorVideoSource(MediaFrameSourceInfo info)
        => info.SourceKind == MediaFrameSourceKind.Color
            && info.MediaStreamType is MediaStreamType.VideoPreview
                or MediaStreamType.VideoRecord;

    /// <summary>
    ///  Performs the actual teardown. The caller must hold <see cref="_gate"/>.
    /// </summary>
    /// <returns>A task that completes once everything is torn down.</returns>
    private async Task StopCoreAsync()
    {
        MediaFrameReader? reader;
        lock (_frameSync)
        {
            Interlocked.Increment(ref _sessionId);
            reader = _frameReader;
            _frameReader = null;
            _snapshotRequest?.TrySetException(new InvalidOperationException(
                "The camera changed or stopped before a snapshot frame arrived."));
            _snapshotRequest = null;
        }

        try
        {
            if (reader is not null)
            {
                reader.FrameArrived -= OnFrameArrived;
                try
                {
                    await reader.StopAsync();
                }
                catch (ObjectDisposedException ex)
                {
                    Trace.TraceWarning("The camera reader was already disposed: {0}", ex);
                }
                catch (COMException ex) when (ex.HResult is unchecked((int)0x80000013) or unchecked((int)0xC00D3E85))
                {
                    Trace.TraceWarning("The camera reader was already shut down: {0}", ex);
                }
                finally
                {
                    reader.Dispose();
                }
            }
        }
        finally
        {
            MediaCapture? mediaCapture = _mediaCapture;
            _mediaCapture = null;
            SupportedFormats = [];
            CurrentFormat = null;
            try
            {
                mediaCapture?.Dispose();
            }
            finally
            {
                // The frame lock is a barrier: no retired callback can present after this clear.
                _view.ClearFrame();
            }
        }
    }

    /// <summary>
    ///  Copies the arrived frame into the view's back buffer. Runs on a capture thread.
    /// </summary>
    /// <param name="sender">The frame reader.</param>
    /// <param name="args">Unused event data.</param>
    private void OnFrameArrived(MediaFrameReader sender, MediaFrameArrivedEventArgs args)
    {
        Exception? failure = null;
        int sessionId;
        lock (_frameSync)
        {
            if (!ReferenceEquals(sender, _frameReader))
            {
                return;
            }

            sessionId = SessionId;
            try
            {
                MediaFrameReference? frame = sender.TryAcquireLatestFrame();
                try
                {
                    if (frame?.VideoMediaFrame is not VideoMediaFrame videoFrame)
                    {
                        return;
                    }

                    _view.TryPresentFrame(videoFrame);
                    if (_snapshotRequest is { Task.IsCompleted: false } request)
                    {
                        _snapshotRequest = null;
                        _ = CopySnapshotAsync(frame, request);
                        frame = null;
                    }
                }
                finally
                {
                    frame?.Dispose();
                }
            }
            catch (Exception ex)
            {
                if (Interlocked.Exchange(ref _frameErrorReported, 1) == 0)
                {
                    failure = ex;
                }
            }
        }

        if (failure is not null)
        {
            Error?.Invoke(this, new CameraErrorEventArgs(
                $"The camera frame could not be processed: {failure.Message}", failure, sessionId));
        }
    }

    private static async Task CopySnapshotAsync(
        MediaFrameReference frame, TaskCompletionSource<SoftwareBitmap> request)
    {
        SoftwareBitmap? bitmap = null;
        try
        {
            using (frame)
            {
                VideoMediaFrame videoFrame = frame.VideoMediaFrame;
                bitmap = videoFrame.Direct3DSurface is { } surface
                    ? await SoftwareBitmap.CreateCopyFromSurfaceAsync(surface)
                    : SoftwareBitmap.Copy(videoFrame.SoftwareBitmap
                        ?? throw new InvalidOperationException("The camera frame has no accessible pixels."));
            }

            if (!request.TrySetResult(bitmap))
            {
                bitmap.Dispose();
            }
        }
        catch (Exception ex)
        {
            bitmap?.Dispose();
            request.TrySetException(ex);
        }
    }

    /// <summary>
    ///  Raises the <see cref="Error"/> event.
    /// </summary>
    /// <param name="message">A message suitable for display to the user.</param>
    /// <param name="exception">The underlying exception, when there is one.</param>
    private void OnError(string message, Exception? exception = null)
        => Error?.Invoke(this, new CameraErrorEventArgs(message, exception, SessionId));
}
