namespace CameraControlDemo;

/// <summary>
///  Calculates window bounds from the video area, excluding toolbar and window chrome.
/// </summary>
internal static class WindowGeometry
{
    /// <summary>
    ///  Constrains a proposed WM_SIZING rectangle, keeping the opposite drag edge fixed.
    /// </summary>
    public static Rectangle Constrain(Rectangle bounds, Size chrome, Size frame, Size minimum, int edge)
    {
        if (frame.Width <= 0 || frame.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(frame));
        }

        double ratio = frame.Width / (double)frame.Height;
        bool heightDriven = edge is 3 or 6;
        int width = Math.Max(1, bounds.Width - chrome.Width);
        int height = Math.Max(1, bounds.Height - chrome.Height);
        width = heightDriven ? (int)Math.Round(height * ratio) : width;
        width = Math.Max(width, Math.Max(1, minimum.Width - chrome.Width));
        height = (int)Math.Round(width / ratio);
        if (height < Math.Max(1, minimum.Height - chrome.Height))
        {
            height = Math.Max(1, minimum.Height - chrome.Height);
            width = (int)Math.Round(height * ratio);
        }

        int outerWidth = width + chrome.Width;
        int outerHeight = height + chrome.Height;
        int x = edge is 1 or 4 or 7 ? bounds.Right - outerWidth : bounds.Left;
        int y = edge is 3 or 4 or 5 ? bounds.Bottom - outerHeight : bounds.Top;
        return new Rectangle(x, y, outerWidth, outerHeight);
    }
}
