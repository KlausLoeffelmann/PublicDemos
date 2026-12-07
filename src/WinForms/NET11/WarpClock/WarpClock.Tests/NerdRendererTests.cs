using System.Drawing;
using System.Reflection;

using WarpClock.Abstractions;
using WarpClock.Themes.Builtin;
using WarpToolkit.WinForms.DirectX.D2D;

namespace WarpClock.Tests;

public sealed class NerdRendererTests
{
    [Theory]
    [InlineData(ClockThemeVariantKind.Day)]
    [InlineData(ClockThemeVariantKind.Night)]
    public void HandDrawsLitBitsWithGlowAndUnlitBitsWithoutGlow(ClockThemeVariantKind variant)
    {
        NerdThemePalette palette = NerdTheme.CreatePalette(variant);
        ID2DGraphics graphics = DispatchProxy.Create<ID2DGraphics, RecordingGraphics>();
        RecordingGraphics recording = (RecordingGraphics)graphics;

        NerdRenderer.DrawRadialBank(graphics, 125f, 490f, 1f, 3,
            NerdThemeGeometry.HourBitCount, NerdThemeGeometry.HourBankInnerRadius, palette.HourOn, palette.HourOff);
        NerdRenderer.DrawRadialBank(graphics, 125f, 490f, 1f, 5,
            NerdThemeGeometry.MinuteBitCount, NerdThemeGeometry.MinuteBankInnerRadius, palette.MinuteOn, palette.MinuteOff);

        Color[] colors = recording.Ellipses.Select(call => call.Color).ToArray();
        Assert.Equal(
            [palette.HourOn, palette.HourOn, palette.HourOff, palette.HourOff, palette.HourOff,
             palette.MinuteOn, palette.MinuteOff, palette.MinuteOn, palette.MinuteOff, palette.MinuteOff, palette.MinuteOff],
            colors.Where(color => color.A == 255));
        Assert.Equal(8, colors.Count(color => color.A is > 0 and < 255));
    }

    [Theory]
    [InlineData(ClockThemeVariantKind.Day)]
    [InlineData(ClockThemeVariantKind.Night)]
    public void SledDrawsPositionBitsAsTilesAndFadesTheirGlow(ClockThemeVariantKind variant)
    {
        NerdThemePalette palette = NerdTheme.CreatePalette(variant);
        ID2DGraphics graphics = DispatchProxy.Create<ID2DGraphics, RecordingGraphics>();
        RecordingGraphics recording = (RecordingGraphics)graphics;
        TestRenderContext context = new(ClockElementId.CustomElement(0));
        context.Parameters.Opacity = 0.5f;
        context.Parameters.Tag = new NerdSlideRenderState(0f, NerdThemeGeometry.SledRadius, 1f, 5, 0f);

        new NerdRenderer(palette).DrawElement(graphics, context);

        var tiles = recording.Polygons.Where(call => call.Points.Length == 4).ToArray();
        Assert.Empty(recording.Ellipses);
        Assert.Equal(10, tiles.Length);
        Assert.Equal(
            [true, false, true, false, false, false],
            tiles.Where(call => call.Color.A == 128).Select(call => call.Color.R == palette.SecondOn.R));
        Assert.Equal(4, tiles.Count(call => call.Color.A is > 0 and < 128));
        Assert.All(tiles, tile => Assert.Equal(4, tile.Points.Length));
    }

    private sealed class TestRenderContext(ClockElementId id) : IClockRenderContext
    {
        public ClockElementId Id { get; } = id;
        public SizeF ContentSize => NerdThemeGeometry.SledContentSize;
        public PointF Pivot => NerdThemeGeometry.SledPivot;
        public ClockElementParameters Parameters { get; } = new();
        public ClockTimeSnapshot Time => new()
        {
            Now = new DateTime(2026, 1, 1, 3, 5, 0),
            HourAngle = 0f,
            MinuteAngle = 0f,
            SecondAngle = 0f,
            SubSecondAngle = 0f,
        };
        public float Scale => 1f;
    }

    public class RecordingGraphics : DispatchProxy
    {
        public List<(Color Color, PointF[] Points)> Polygons { get; } = [];
        public List<(Color Color, float X, float Y, float Width, float Height)> Ellipses { get; } = [];

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            ArgumentNullException.ThrowIfNull(targetMethod);
            ArgumentNullException.ThrowIfNull(args);
            switch (targetMethod.Name)
            {
                case "set_AntialiasMode":
                    break;
                case "FillPolygon":
                    Polygons.Add((((SolidBrush)args[0]!).Color, (PointF[])args[1]!));
                    break;
                case "FillEllipse":
                    Ellipses.Add(((Color)args[0]!, (float)args[1]!, (float)args[2]!, (float)args[3]!, (float)args[4]!));
                    break;
                default:
                    throw new NotSupportedException(targetMethod.Name);
            }

            return null;
        }
    }
}
