using System.Diagnostics;
using System.Runtime.InteropServices;
using CameraControlDemo.Components;
using Windows.Graphics.Imaging;

namespace CameraControlDemo;

/// <summary>
///  Selects and previews cameras, retaining window placement and per-camera formats.
/// </summary>
public partial class MainForm : Form
{
    private const float BaseFontSize = 10F;
    private readonly CameraCapture _capture;
    private readonly SemaphoreSlim _operationGate = new(1, 1);
    private readonly string _settingsPath = CameraSettings.FilePath;
    private CameraSettings _settings = new();
    private Font? _scaledFont;
    private Size _frameSize;
    private Rectangle _windowedBounds;
    private bool _windowedMaximized;
    private bool _settingsLoaded;
    private bool _toolbarVisible = true;
    private bool _suppressSelectionChanged;
    private bool _adjustingBounds;
    private bool _changingFullScreen;
    private bool _busy;
    private bool _snapshotBusy;
    private bool _closing;
    private bool _shutdownComplete;

    /// <summary>
    ///  Initializes the camera demo shell.
    /// </summary>
    public MainForm()
    {
        InitializeComponent();
        _capture = new CameraCapture(_cameraView);
        _capture.Error += Capture_Error;
        _cameraView.StatusText = "Looking for cameras\u2026";
    }

    /// <inheritdoc/>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        ApplyToolStripImages();
        ApplySystemTextSize();
        RestoreSettings();
        _previewTimer.Start();
    }

    /// <inheritdoc/>
    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await RunCameraOperationAsync(reloadDevices: true, reloadFormats: true);
    }

    /// <inheritdoc/>
    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        ApplyToolStripImages();
        FitWindowToFrame();
    }

    /// <inheritdoc/>
    protected override void OnSystemVisualSettingsChanged(SystemVisualSettingsChangedEventArgs e)
    {
        base.OnSystemVisualSettingsChanged(e);
        if (e.Changed == SystemVisualSettingsCategories.TextScale)
        {
            ApplySystemTextSize();
        }
    }

    /// <inheritdoc/>
    protected override void OnSystemColorsChanged(EventArgs e)
    {
        base.OnSystemColorsChanged(e);
        if (IsHandleCreated)
        {
            ApplyToolStripImages();
        }
    }

    private void ApplySystemTextSize()
    {
        float size = BaseFontSize * (float)Application.SystemVisualSettings.TextScaleFactor;

        // WinForms retains an equal Font, so it must not be replaced and disposed.
        if (_scaledFont?.SizeInPoints == size)
        {
            return;
        }

        Font newFont = new("Segoe UI", size, FontStyle.Regular, GraphicsUnit.Point);
        Font? previous = _scaledFont;
        _scaledFont = newFont;
        Font = newFont;
        _controlBar.Font = newFont;
        _cameraComboBox.Font = newFont;
        _formatComboBox.Font = newFont;
        previous?.Dispose();
        FitWindowToFrame();
    }

    private void ApplyToolStripImages()
    {
        _iconFactory.SetImage(_keepAspectRatioButton, SymbolGlyph.AspectRatio, 24, DeviceDpi, _controlBar.ForeColor);
        _iconFactory.SetImage(_originalSizeButton, SymbolGlyph.OriginalSize, 24, DeviceDpi, _controlBar.ForeColor);
        _iconFactory.SetImage(_snapshotButton, SymbolGlyph.Snapshot, 24, DeviceDpi, _controlBar.ForeColor);
        _iconFactory.SetImage(_refreshButton, SymbolGlyph.Refresh, 24, DeviceDpi, _controlBar.ForeColor);
        ApplyFullScreenImage();
    }

    private void ApplyFullScreenImage()
        => _iconFactory.SetImage(_fullScreenButton,
            _kioskModeComponent.FullScreen ? SymbolGlyph.BackToWindow : SymbolGlyph.FullScreen,
            24, DeviceDpi, _controlBar.ForeColor);

    /// <inheritdoc/>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F11 || (keyData == Keys.Escape && _kioskModeComponent.FullScreen))
        {
            ToggleFullScreen();
            return true;
        }

        if (keyData == Keys.F12)
        {
            if (_toolbarVisible && _controlBar.ContainsFocus)
            {
                Select();
            }

            _toolbarVisible = !_toolbarVisible;
            _controlBar.Visible = _toolbarVisible;
            FitWindowToFrame();
            QueueSettingsSave();
            return true;
        }

        if (keyData == Keys.Escape)
        {
            Close();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    /// <inheritdoc/>
    protected override void WndProc(ref Message m)
    {
        const int WmSizing = 0x0214;

        if (m.Msg == WmSizing && CanConstrainWindow)
        {
            SizingRectangle proposed = Marshal.PtrToStructure<SizingRectangle>(m.LParam);

            Rectangle bounds = WindowGeometry.Constrain(
                Rectangle.FromLTRB(proposed.Left, proposed.Top, proposed.Right, proposed.Bottom),
                WindowChrome, _frameSize, MinimumSize, (int)m.WParam);

            proposed.Left = bounds.Left;
            proposed.Top = bounds.Top;
            proposed.Right = bounds.Right;
            proposed.Bottom = bounds.Bottom;
            Marshal.StructureToPtr(proposed, m.LParam, false);
            m.Result = 1;
            return;
        }

        base.WndProc(ref m);
    }

    /// <inheritdoc/>
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);

        if (_settingsLoaded)
        {
            FitWindowToFrame();
            RememberWindowPlacement();
            QueueSettingsSave();
        }
    }

    /// <inheritdoc/>
    protected override void OnLocationChanged(EventArgs e)
    {
        base.OnLocationChanged(e);
        if (_settingsLoaded)
        {
            RememberWindowPlacement();
            QueueSettingsSave();
        }
    }

    private bool CanConstrainWindow 
        => _settingsLoaded && !_adjustingBounds
            && !_changingFullScreen && !_kioskModeComponent.FullScreen
            && FormBorderStyle != FormBorderStyle.None && WindowState == FormWindowState.Normal
            && _keepAspectRatioButton.Checked && _frameSize.Width > 0 && _frameSize.Height > 0;

    private Size WindowChrome 
        => new(Width - _cameraView.Width, Height - _cameraView.Height);

    private void FitWindowToFrame()
    {
        if (!CanConstrainWindow)
        {
            return;
        }

        Rectangle bounds = WindowGeometry.Constrain(Bounds, WindowChrome, _frameSize, MinimumSize, 2);
        SetVideoWindowBounds(bounds);
    }

    private void SetVideoWindowBounds(Rectangle bounds)
    {
        _adjustingBounds = true;

        try
        {
            SetBounds(bounds.X, bounds.Y, bounds.Width, bounds.Height);
        }
        finally
        {
            _adjustingBounds = false;
        }

        RememberWindowPlacement();
    }

    private void OriginalSizeButton_Click(object? sender, EventArgs e)
    {
        if (_kioskModeComponent.FullScreen || _frameSize.IsEmpty)
        {
            return;
        }

        _adjustingBounds = true;

        try
        {
            WindowState = FormWindowState.Normal;
            Size chrome = WindowChrome;
            SetBounds(Left, Top, _frameSize.Width + chrome.Width, _frameSize.Height + chrome.Height);
        }
        finally
        {
            _adjustingBounds = false;
        }

        RememberWindowPlacement();
        QueueSettingsSave();
    }

    private void KeepAspectRatioButton_CheckedChanged(object? sender, EventArgs e)
    {
        _cameraView.KeepAspectRatio = _keepAspectRatioButton.Checked || _kioskModeComponent.FullScreen;
        FitWindowToFrame();
        QueueSettingsSave();
    }

    private void FullScreenButton_Click(object? sender, EventArgs e)
        => ToggleFullScreen();

    private void ToggleFullScreen()
    {
        RememberWindowPlacement();
        _changingFullScreen = true;

        try
        {
            _kioskModeComponent.ToggleFullScreen();
        }
        finally
        {
            _changingFullScreen = false;
        }

        FitWindowToFrame();
    }

    private void KioskMode_FullScreenChanged(object? sender, EventArgs e)
    {
        _cameraView.KeepAspectRatio =
            _kioskModeComponent.FullScreen || _keepAspectRatioButton.Checked;

        ApplyFullScreenImage();
        UpdateCommands();
        FitWindowToFrame();
    }

    private void PreviewTimer_Tick(object? sender, EventArgs e)
    {
        Size size = _cameraView.FrameSize;

        if (!size.IsEmpty && size != _frameSize)
        {
            _frameSize = size;
            FitWindowToFrame();
        }

        UpdateCommands();
    }

    private async void CameraComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_suppressSelectionChanged)
        {
            await RunCameraOperationAsync(reloadDevices: false, reloadFormats: true);
        }
    }

    private async void FormatComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_suppressSelectionChanged)
        {
            await RunCameraOperationAsync(reloadDevices: false, reloadFormats: false);
        }
    }

    private async void RefreshButton_Click(object? sender, EventArgs e)
        => await RunCameraOperationAsync(reloadDevices: true, reloadFormats: true);

    private async Task RunCameraOperationAsync(bool reloadDevices, bool reloadFormats)
    {
        await _operationGate.WaitAsync();

        try
        {
            if (_closing)
            {
                return;
            }

            SetBusy(true);

            if (reloadDevices)
            {
                string? selectedId = (_cameraComboBox.SelectedItem as CameraDevice)?.Group.Id
                    ?? _settings.SelectedCameraId;
                IReadOnlyList<CameraDevice> devices = await CameraCapture.GetDevicesAsync();

                if (_closing)
                {
                    return;
                }

                _suppressSelectionChanged = true;

                try
                {
                    _cameraComboBox.ComboBox.DataSource = devices.ToList();
                    _cameraComboBox.SelectedItem = devices
                        .FirstOrDefault(device => device.Group.Id == selectedId)
                            ?? devices.FirstOrDefault();
                    _formatComboBox.ComboBox.DataSource = null;
                }
                finally
                {
                    _suppressSelectionChanged = false;
                }
            }

            if (_cameraComboBox.SelectedItem is not CameraDevice device)
            {
                await _capture.StopAsync();
                _cameraView.ClearFrame();
                _frameSize = Size.Empty;
                _cameraView.StatusText = "No camera found.";

                return;
            }

            CameraFormat? format = reloadFormats 
                ? null 
                : _formatComboBox.SelectedItem as CameraFormat;

            if (reloadFormats)
            {
                _suppressSelectionChanged = true;
                try
                {
                    _formatComboBox.ComboBox.DataSource = null;
                }
                finally
                {
                    _suppressSelectionChanged = false;
                }
            }

            _settings.CameraFormats.TryGetValue(device.Group.Id, out string? preferredFormatId);
            _cameraView.StatusText = $"Starting {device.DisplayName}\u2026";
            _frameSize = Size.Empty;

            bool started = await _capture.StartAsync(device, format, preferredFormatId);

            if (!started || _closing)
            {
                return;
            }

            _suppressSelectionChanged = true;

            try
            {
                // Bind formats from this session, and select the format actually running.
                _formatComboBox.ComboBox.DataSource = _capture.SupportedFormats.ToList();
                _formatComboBox.SelectedItem = _capture.SupportedFormats
                    .FirstOrDefault(candidate => candidate.Id == _capture.CurrentFormat?.Id);
            }
            finally
            {
                _suppressSelectionChanged = false;
            }

            if (_capture.CurrentFormat is CameraFormat activeFormat)
            {
                _frameSize = new Size(activeFormat.Width, activeFormat.Height);
                _settings.CameraFormats[device.Group.Id] = activeFormat.Id;
            }

            _settings.SelectedCameraId = device.Group.Id;
            FitWindowToFrame();
            SaveSettings();
            _cameraView.StatusText = "Waiting for the first frame\u2026";
        }
        catch (Exception ex)
        {
            ShowCaptureError($"The camera settings could not be applied: {ex.Message}", ex);
        }
        finally
        {
            if (!_closing)
            {
                SetBusy(false);
            }

            _operationGate.Release();
        }
    }

    private async void SnapshotButton_Click(object? sender, EventArgs e)
    {
        _snapshotBusy = true;
        UpdateCommands();

        try
        {
            using CancellationTokenSource timeout = new(TimeSpan.FromSeconds(10));
            using SoftwareBitmap bitmap = await _capture.CaptureSnapshotAsync(timeout.Token);

            if (_closing)
            {
                return;
            }

            using SaveFileDialog dialog = new()
            {
                Title = "Save camera snapshot",
                Filter = "PNG image (*.png)|*.png",
                DefaultExt = "png",
                AddExtension = true,
                FileName = $"Camera-{DateTime.Now:yyyyMMdd-HHmmssfff}.png",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                OverwritePrompt = true,
                RestoreDirectory = true,
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                await CameraCapture.SaveSnapshotAsync(bitmap, dialog.FileName);
            }
        }
        catch (Exception ex)
        {
            ReportError($"The snapshot could not be saved: {ex.Message}", ex);
        }
        finally
        {
            _snapshotBusy = false;

            if (!IsDisposed)
            {
                UpdateCommands();
            }
        }
    }

    private void Capture_Error(object? sender, CameraErrorEventArgs e)
    {
        if (_closing || !IsHandleCreated)
        {
            return;
        }

        // An old reader may have queued its error before a replacement session started.
        void ReportCurrentError()
        {
            if (!_closing && e.SessionId == _capture.SessionId)
            {
                ShowCaptureError(e.Message, e.Exception);
            }
        }

        if (InvokeRequired)
        {
            _ = InvokeAsync(ReportCurrentError);
        }
        else
        {
            ReportCurrentError();
        }
    }

    private void ShowCaptureError(string message, Exception? exception = null)
    {
        if (_closing || IsDisposed)
        {
            return;
        }

        _cameraView.ClearFrame();
        _frameSize = Size.Empty;
        _cameraView.StatusText = message;
        ReportError(message, exception);
    }

    private void ReportError(string message, Exception? exception = null)
    {
        Trace.TraceError("{0:O} {1}\n{2}", DateTimeOffset.Now, message, exception);
        if (!IsDisposed)
        {
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        _controlBar.Enabled = !busy;
        UseWaitCursor = busy;
        UpdateCommands();
    }

    private void UpdateCommands()
    {
        _originalSizeButton.Enabled = !_busy && !_kioskModeComponent.FullScreen && !_frameSize.IsEmpty;
        _snapshotButton.Enabled = !_busy && !_snapshotBusy && !_cameraView.FrameSize.IsEmpty;
    }

    private void RestoreSettings()
    {
        try
        {
            _settings = CameraSettings.Load(_settingsPath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            ReportError($"The saved camera settings could not be loaded: {ex.Message}", ex);
        }

        _suppressSelectionChanged = true;

        try
        {
            _keepAspectRatioButton.Checked = _settings.KeepAspectRatio;
            _cameraView.KeepAspectRatio = _settings.KeepAspectRatio;
            _toolbarVisible = _settings.ToolbarVisible;
            _controlBar.Visible = _toolbarVisible;

            if (_settings.WindowWidth > 0 && _settings.WindowHeight > 0)
            {
                Rectangle saved = new(_settings.WindowX, _settings.WindowY,
                    _settings.WindowWidth, _settings.WindowHeight);

                Rectangle workArea = Screen.FromRectangle(saved).WorkingArea;

                Size size = new(
                    Math.Clamp(saved.Width, Math.Clamp(MinimumSize.Width, 1, workArea.Width), workArea.Width),
                    Math.Clamp(saved.Height, Math.Clamp(MinimumSize.Height, 1, workArea.Height), workArea.Height));

                Bounds = new Rectangle(
                    Math.Clamp(saved.X, workArea.Left, workArea.Right - size.Width),
                    Math.Clamp(saved.Y, workArea.Top, workArea.Bottom - size.Height), size.Width, size.Height);
            }

            _windowedBounds = Bounds;
            _windowedMaximized = _settings.Maximized;
            if (_windowedMaximized)
            {
                WindowState = FormWindowState.Maximized;
            }
        }
        finally
        {
            _suppressSelectionChanged = false;
        }

        _settingsLoaded = true;
    }

    private void RememberWindowPlacement()
    {
        if (!_settingsLoaded || _changingFullScreen || _kioskModeComponent.FullScreen
            || FormBorderStyle == FormBorderStyle.None || _adjustingBounds)
        {
            return;
        }

        if (WindowState == FormWindowState.Normal)
        {
            _windowedBounds = Bounds;
        }

        if (WindowState != FormWindowState.Minimized)
        {
            _windowedMaximized = WindowState == FormWindowState.Maximized;
        }
    }

    private void QueueSettingsSave()
    {
        if (_settingsLoaded && !_closing)
        {
            _settingsTimer.Stop();
            _settingsTimer.Start();
        }
    }

    private void SettingsTimer_Tick(object? sender, EventArgs e)
    {
        _settingsTimer.Stop();
        SaveSettings();
    }

    private void SaveSettings()
    {
        if (!_settingsLoaded)
        {
            return;
        }

        _settings.WindowX = _windowedBounds.X;
        _settings.WindowY = _windowedBounds.Y;
        _settings.WindowWidth = _windowedBounds.Width;
        _settings.WindowHeight = _windowedBounds.Height;
        _settings.Maximized = _windowedMaximized;
        _settings.ToolbarVisible = _toolbarVisible;
        _settings.KeepAspectRatio = _keepAspectRatioButton.Checked;
        try
        {
            _settings.Save(_settingsPath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ReportError($"The camera settings could not be saved: {ex.Message}", ex);
        }
    }

    /// <inheritdoc/>
    protected override async void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.Cancel || _shutdownComplete)
        {
            return;
        }

        e.Cancel = true;
        if (_closing)
        {
            return;
        }

        _closing = true;
        _settingsTimer.Stop();
        _previewTimer.Stop();
        RememberWindowPlacement();

        if (!_kioskModeComponent.FullScreen && WindowState != FormWindowState.Normal)
        {
            _windowedBounds = RestoreBounds;
        }

        SaveSettings();
        await _operationGate.WaitAsync();

        try
        {
            await _capture.DisposeAsync();
        }
        catch (Exception ex)
        {
            ReportError($"The camera could not be shut down cleanly: {ex.Message}", ex);
        }
        finally
        {
            _operationGate.Release();
            _shutdownComplete = true;
            Close();
        }
    }

    private void MainForm_Disposed(object? sender, EventArgs e)
    {
        _scaledFont?.Dispose();
        _scaledFont = null;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SizingRectangle
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }
}
