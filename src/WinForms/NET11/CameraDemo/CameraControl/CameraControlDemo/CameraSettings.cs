using System.Text.Json;

namespace CameraControlDemo;

/// <summary>
///  Serializable window placement and stable camera/format identifiers.
/// </summary>
internal sealed class CameraSettings
{
    public int WindowX { get; set; }
    public int WindowY { get; set; }
    public int WindowWidth { get; set; }
    public int WindowHeight { get; set; }
    public bool Maximized { get; set; }
    public bool KeepAspectRatio { get; set; } = true;
    public bool ToolbarVisible { get; set; } = true;
    public string? SelectedCameraId { get; set; }
    public Dictionary<string, string> CameraFormats { get; set; } = [];

    /// <summary>
    ///  Gets the per-user settings file, outside the source tree.
    /// </summary>
    public static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CameraControlDemo", "settings.json");

    /// <summary>
    ///  Reads settings, allowing the caller to report malformed or inaccessible files.
    /// </summary>
    public static CameraSettings Load(string path)
    {
        if (!File.Exists(path))
        {
            return new();
        }

        CameraSettings settings = JsonSerializer.Deserialize<CameraSettings>(File.ReadAllText(path))
            ?? throw new JsonException("The camera settings file is empty.");
        if (settings.CameraFormats is null)
        {
            throw new JsonException("The camera format preferences are invalid.");
        }

        return settings;
    }

    /// <summary>
    ///  Atomically replaces the settings file so an interrupted save cannot truncate it.
    /// </summary>
    public void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        string temporaryPath = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(this, new JsonSerializerOptions
            {
                WriteIndented = true,
            }));
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }
}
