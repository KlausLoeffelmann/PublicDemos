using System.Drawing;

using WarpClock.Abstractions;
using WarpToolkit.WinForms.DirectX.D2D;

namespace WarpClock.Themes.Builtin;

internal static class ChristmasDrawing
{
    private static readonly string[] Digits =
    [
        "111101101101111", "010110010010111", "111001111100111", "111001111001111", "101101111001001",
        "111100111001111", "111100111101111", "111001010010010", "111101111101111", "111101111001111",
    ];

    public static Color Fade(Color color, float opacity)
        => Color.FromArgb((int)(Math.Clamp(opacity, 0f, 1f) * color.A), color.R, color.G, color.B);

    public static void Tree(ID2DGraphics g, PointF center, float width, float height, float rotation,
        string label, Color lights, float shimmer, float opacity = 1f, float glow = 0f)
    {
        float radians = rotation * MathF.PI / 180f;
        PointF At(float x, float y) => new(
            center.X + x * MathF.Cos(radians) - y * MathF.Sin(radians),
            center.Y + x * MathF.Sin(radians) + y * MathF.Cos(radians));

        Polygon(g, Fade(Color.FromArgb(58, 37, 23), opacity),
        [
            At(-width * 0.09f, height * 0.32f), At(width * 0.09f, height * 0.32f),
            At(width * 0.09f, height * 0.50f), At(-width * 0.09f, height * 0.50f),
        ]);
        for (int tier = 2; tier >= 0; tier--)
        {
            float top = -height * 0.50f + tier * height * 0.17f;
            float bottom = top + height * 0.50f;
            float half = width * (0.29f + tier * 0.105f);
            Polygon(g, Fade(Color.FromArgb(5 + tier * 2, 32 + tier * 6, 22 + tier * 3), opacity),
            [
                At(0, top),
                At(half * 0.45f, top + height * 0.22f),
                At(half * 0.30f, top + height * 0.22f),
                At(half * 0.76f, top + height * 0.36f),
                At(half * 0.57f, top + height * 0.36f),
                At(half, bottom),
                At(0, bottom - height * 0.025f),
                At(-half, bottom),
                At(-half * 0.57f, top + height * 0.36f),
                At(-half * 0.76f, top + height * 0.36f),
                At(-half * 0.30f, top + height * 0.22f),
                At(-half * 0.45f, top + height * 0.22f),
            ]);
            Line(g, Fade(Color.FromArgb(16, 65, 40), opacity), MathF.Max(1f, width * 0.018f),
                At(-half, bottom), At(0, top));
        }

        PointF star = At(0f, -height * 0.49f);
        Star(g, star, width * 0.08f, Fade(Color.FromArgb(247, 212, 135), opacity), rotation);
        for (int row = 0; row < 3; row++)
        {
            float y = -height * 0.20f + row * height * 0.18f;
            float half = width * (0.16f + row * 0.115f);
            Color wire = Fade(lights, opacity * 0.22f);
            float thickness = MathF.Max(0.6f, width * 0.012f);
            Line(g, wire, thickness, At(-half, y), At(-half * 0.35f, y + height * 0.04f));
            Line(g, wire, thickness, At(-half * 0.35f, y + height * 0.04f), At(half * 0.35f, y + height * 0.04f));
            Line(g, wire, thickness, At(half * 0.35f, y + height * 0.04f), At(half, y));
        }

        for (int i = 0; i < 9; i++)
        {
            float y = -height * 0.26f + i * height * 0.069f;
            float x = MathF.Sin(i * 2.5f) * width * (0.10f + i * 0.022f);
            Light(g, At(x, y), width * 0.020f,
                Fade(lights, opacity * (0.4f + 0.25f * MathF.Sin(shimmer + i))), glow);
        }

        float cell = width * (label.Length == 1 ? 0.16f : 0.10f);
        float total = (label.Length * 4 - 1) * cell;
        for (int digit = 0; digit < label.Length; digit++)
        {
            int number = label[digit] - '0';
            if (number is < 0 or > 9)
            {
                continue;
            }

            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    if (Digits[number][row * 3 + col] == '1')
                    {
                        PointF light = At(-total * 0.5f + (digit * 4 + col + 0.5f) * cell,
                            height * 0.015f + (row - 2) * cell);
                        Light(g, light, cell * 0.31f, Fade(lights, opacity), glow);
                    }
                }
            }
        }
    }

    private static void Light(ID2DGraphics g, PointF center, float radius, Color color, float glow)
    {
        if (glow > 0f)
        {
            Dot(g, center, radius * 3.6f, Fade(color, glow * 0.025f));
            Dot(g, center, radius * 2.4f, Fade(color, glow * 0.06f));
            Dot(g, center, radius * 1.5f, Fade(color, glow * 0.13f));
        }

        Dot(g, center, radius, color);
    }

    public static void Hat(ID2DGraphics g, PointF center, float width, float scale, float opacity = 1f)
    {
        Polygon(g, Fade(Color.FromArgb(191, 38, 51), opacity),
        [
            new(center.X - width * 0.47f, center.Y),
            new(center.X + width * 0.08f, center.Y - width * 0.54f),
            new(center.X + width * 0.49f, center.Y - width * 0.13f),
            new(center.X + width * 0.36f, center.Y),
        ]);
        Line(g, Fade(Color.FromArgb(248, 240, 224), opacity), 13f * scale,
            new(center.X - width * 0.47f, center.Y), new(center.X + width * 0.36f, center.Y));
        Dot(g, new(center.X + width * 0.49f, center.Y - width * 0.13f), 11f * scale,
            Fade(Color.FromArgb(255, 247, 230), opacity));
    }

    public static void Face(ID2DGraphics g, PointF center, float size, bool reindeer, float opacity)
    {
        Color fur = Fade(reindeer ? Color.FromArgb(155, 99, 60) : Color.FromArgb(237, 181, 143), opacity);
        if (reindeer)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                PointF root = new(center.X + side * size * 0.24f, center.Y - size * 0.23f);
                PointF top = new(center.X + side * size * 0.35f, center.Y - size * 0.65f);
                Color antler = Fade(Color.FromArgb(107, 76, 45), opacity);
                Line(g, antler, size * 0.045f, root, top);
                Line(g, antler, size * 0.03f, new(top.X, top.Y + size * 0.10f),
                    new(top.X + side * size * 0.17f, top.Y - size * 0.06f));
                Line(g, antler, size * 0.03f, new(root.X, root.Y - size * 0.16f),
                    new(root.X - side * size * 0.12f, root.Y - size * 0.32f));
                Dot(g, new(center.X + side * size * 0.35f, center.Y - size * 0.14f), size * 0.15f, fur);
            }
        }

        Dot(g, center, size * 0.37f, fur);
        if (!reindeer)
        {
            for (int i = 0; i < 7; i++)
            {
                float a = i * MathF.PI / 6f;
                Dot(g, new(center.X + MathF.Cos(a) * size * 0.27f, center.Y + MathF.Sin(a) * size * 0.28f),
                    size * 0.16f, Fade(Color.FromArgb(250, 242, 224), opacity));
            }

            Hat(g, new(center.X, center.Y - size * 0.27f), size * 0.76f, size / 150f, opacity);
        }

        for (int side = -1; side <= 1; side += 2)
        {
            PointF eye = new(center.X + side * size * 0.13f, center.Y - size * 0.07f);
            Dot(g, eye, size * 0.06f, Fade(Color.FromArgb(253, 245, 233), opacity));
            Dot(g, new(eye.X, eye.Y + size * 0.012f), size * 0.025f, Fade(Color.FromArgb(28, 29, 36), opacity));
        }

        Dot(g, new(center.X, center.Y + size * 0.08f), size * (reindeer ? 0.09f : 0.06f),
            Fade(Color.FromArgb(211, 53, 62), opacity));
        Line(g, Fade(Color.FromArgb(103, 52, 48), opacity), size * 0.022f,
            new(center.X - size * 0.07f, center.Y + size * 0.20f),
            new(center.X + size * 0.07f, center.Y + size * 0.20f));
    }

    public static void HolidayHand(ID2DGraphics g, IClockRenderContext ctx, ChristmasHandStyle style)
    {
        float s = ctx.Scale;
        float x = ctx.Pivot.X;
        float top = 35f * s;
        float bottom = ctx.Pivot.Y + 20f * s;
        float width = ctx.ContentSize.Width * (style == ChristmasHandStyle.CandyCane ? 0.20f : 0.34f);
        Color wax = Color.FromArgb(251, 233, 187);
        Line(g, wax, width, new(x, top), new(x, bottom));
        if (style == ChristmasHandStyle.CandyCane)
        {
            for (float y = top + 8f * s; y < bottom; y += 23f * s)
            {
                Polygon(g, Color.FromArgb(198, 39, 55),
                [
                    new(x - width * 0.5f, y),
                    new(x + width * 0.5f, MathF.Min(bottom, y + 10f * s)),
                    new(x + width * 0.5f, MathF.Min(bottom, y + 17f * s)),
                    new(x - width * 0.5f, MathF.Min(bottom, y + 7f * s)),
                ]);
            }

            float hook = ctx.ContentSize.Width * 0.20f;
            PointF previous = new(x, top);
            for (int i = 1; i <= 12; i++)
            {
                float angle = MathF.PI - i * MathF.PI / 12f;
                PointF next = new(x + hook + MathF.Cos(angle) * hook, top - MathF.Sin(angle) * hook);
                Line(g, i % 3 == 0 ? Color.FromArgb(198, 39, 55) : wax, width * 0.75f, previous, next);
                previous = next;
            }
        }
        else
        {
            Line(g, Color.FromArgb(74, 46, 33), 3f * s, new(x, top), new(x, top - 9f * s));
            float flicker = MathF.Sin((float)ctx.Time.Now.TimeOfDay.TotalSeconds * 19f) * 3f * s;
            Polygon(g, Color.FromArgb(110, 255, 151, 38),
            [
                new(x, 2f * s), new(x + width, top - 13f * s),
                new(x, top), new(x - width, top - 13f * s),
            ]);
            Polygon(g, Color.FromArgb(253, 198, 60),
            [
                new(x + flicker, 7f * s), new(x + width * 0.5f, top - 10f * s),
                new(x, top - 3f * s), new(x - width * 0.5f, top - 10f * s),
            ]);
            Dot(g, new(x, top - 10f * s), 4f * s, Color.FromArgb(255, 246, 188));
        }
    }

    public static void Sleigh(ID2DGraphics g, IClockRenderContext ctx)
    {
        float s = ctx.Scale;
        PointF At(float x, float y) => new(x * s, y * s);
        float bounce = MathF.Sin(ctx.Parameters.Progress * 95f) * 4f;
        for (int i = 0; i < 8; i++)
        {
            Dot(g, At(15 + i * 13, 172 + MathF.Sin(i + ctx.Parameters.Progress * 50) * 13),
                (2 + i % 3) * s, Color.FromArgb(100, 214, 236, 255));
        }

        Polygon(g, Color.FromArgb(174, 30, 49), [At(55, 134), At(178, 134), At(191, 172), At(80, 172)]);
        Line(g, Color.FromArgb(237, 190, 88), 6f * s, At(48, 179), At(206, 179));
        Line(g, Color.FromArgb(237, 190, 88), 6f * s, At(206, 179), At(219, 161));
        Line(g, Color.FromArgb(237, 190, 88), 4f * s, At(90, 168), At(98, 179));
        Line(g, Color.FromArgb(237, 190, 88), 4f * s, At(177, 168), At(181, 179));
        Dot(g, At(94, 112), 33f * s, Color.FromArgb(126, 75, 52));
        Polygon(g, Color.FromArgb(192, 37, 49), [At(119, 91), At(155, 91), At(173, 139), At(106, 139)]);
        Face(g, At(138, 79), 62f * s, reindeer: false, opacity: 1f);
        Line(g, Color.FromArgb(212, 176, 130), 2f * s, At(163, 120), At(290, 112 + bounce));

        for (int deer = 0; deer < 2; deer++)
        {
            float x = 273 + deer * 84;
            float y = 120 + bounce * (deer == 0 ? 1 : -1);
            Polygon(g, Color.FromArgb(150, 94, 54), [At(x - 29, y - 12), At(x + 23, y - 16), At(x + 26, y + 10), At(x - 29, y + 10)]);
            Face(g, At(x + 30, y - 25), 38f * s, reindeer: true, opacity: 1f);
            for (int leg = 0; leg < 2; leg++)
            {
                float root = x - 17 + leg * 33;
                float kick = MathF.Sin(ctx.Parameters.Progress * 80f + leg * 3 + deer) * 16;
                Line(g, Color.FromArgb(130, 79, 46), 5f * s, At(root, y + 5), At(root + kick, y + 31));
            }
        }
    }

    private static void Star(ID2DGraphics g, PointF center, float radius, Color color, float rotation)
    {
        PointF[] points = new PointF[10];
        for (int i = 0; i < points.Length; i++)
        {
            float angle = (rotation - 90f + i * 36f) * MathF.PI / 180f;
            float r = i % 2 == 0 ? radius : radius * 0.43f;
            points[i] = new(center.X + MathF.Cos(angle) * r, center.Y + MathF.Sin(angle) * r);
        }

        Polygon(g, color, points);
    }

    internal static void Dot(ID2DGraphics g, PointF center, float radius, Color color)
        => g.FillEllipse(color, center.X - radius, center.Y - radius, radius * 2f, radius * 2f);

    private static void Polygon(ID2DGraphics g, Color color, PointF[] points)
    {
        using var brush = new SolidBrush(color);
        g.FillPolygon(brush, points);
    }

    private static void Line(ID2DGraphics g, Color color, float width, PointF start, PointF end)
    {
        using var pen = new Pen(color, width);
        g.DrawLine(pen, start, end);
    }
}
