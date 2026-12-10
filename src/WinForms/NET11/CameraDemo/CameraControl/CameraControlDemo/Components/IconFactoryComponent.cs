using System.ComponentModel;
using System.Drawing.Text;

namespace CameraControlDemo.Components;

/// <summary>
///  Segoe Fluent Icons and Segoe MDL2 Assets code points used by the camera toolbar.
/// </summary>
internal enum SymbolGlyph
{
    AspectRatio = 0xE799,
    Refresh = 0xE72C,
    FullScreen = 0xE740,
    BackToWindow = 0xE73F,
    OriginalSize = 0xE9A6,
    Snapshot = 0xE722,
}

/// <summary>
///  Creates and owns DPI-aware toolbar images rendered from a Windows symbol font.
/// </summary>
internal sealed class IconFactoryComponent : Component
{
    private readonly Dictionary<ToolStripItem, Image> _images = [];
    private readonly string _fontName = ResolveFontName();

    /// <summary>
    ///  Registers the image factory for disposal with its form.
    /// </summary>
    public IconFactoryComponent(IContainer container)
    {
        ArgumentNullException.ThrowIfNull(container);
        container.Add(this);
    }

    /// <summary>
    ///  Renders a glyph at the requested logical pixel size and replaces the item's image.
    /// </summary>
    public void SetImage(ToolStripItem item, SymbolGlyph glyph, int logicalSize, int dpi, Color color)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(logicalSize);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dpi);

        int pixelSize = (int)Math.Round(logicalSize * dpi / 96D);
        Bitmap bitmap = new(pixelSize, pixelSize);

        try
        {
            bitmap.SetResolution(dpi, dpi);
            using Graphics graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.Transparent);
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using Font font = new(_fontName, pixelSize * 0.72F, FontStyle.Regular, GraphicsUnit.Pixel);
            using SolidBrush brush = new(color);
            using StringFormat format = new()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
            };

            graphics.DrawString(char.ConvertFromUtf32((int)glyph), font, brush,
                new RectangleF(0, 0, pixelSize, pixelSize), format);
        }
        catch
        {
            bitmap.Dispose();
            throw;
        }

        item.Image = bitmap;

        if (_images.Remove(item, out Image? previous))
        {
            previous.Dispose();
        }

        _images.Add(item, bitmap);
    }

    private static string ResolveFontName()
    {
        using InstalledFontCollection fonts = new();
        foreach (string candidate in new[] { "Segoe Fluent Icons", "Segoe MDL2 Assets" })
        {
            if (fonts.Families.Any(family => family.Name.Equals(candidate, StringComparison.OrdinalIgnoreCase)))
            {
                return candidate;
            }
        }

        throw new InvalidOperationException("The camera toolbar requires Segoe Fluent Icons or Segoe MDL2 Assets.");
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach ((ToolStripItem item, Image image) in _images)
            {
                item.Image = null;
                image.Dispose();
            }

            _images.Clear();
        }

        base.Dispose(disposing);
    }
}
