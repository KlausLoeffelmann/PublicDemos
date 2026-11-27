using System.Drawing;
using System.Globalization;

using WarpClock.Abstractions;
using WarpToolkit.WinForms.DirectX.D2D;

namespace WarpClock.Themes.Builtin;

public sealed class ChristmasConveyorTheme : IClockTheme
{
    public const string FamilyName = "Christmas Conveyor";
    internal const int TreeCount = 13;
    internal static ClockElementId EyesId => ClockElementId.CustomElement(50);
    private static readonly PointF[] Stations = CreateStations();
    private readonly ClockThemeVariantKind _variant;

    public ChristmasConveyorTheme() : this(ClockThemeVariantKind.Day)
    {
    }

    private ChristmasConveyorTheme(ClockThemeVariantKind variant) => _variant = variant;

    public string Name => ClockThemeVariants.FormatDisplayName(FamilyName, _variant);
    public string Description => "A variable-speed forest of icy second lights, four HH:mm treetops and Santa's tumbling calendar.";
    public string Author => "Klaus Loeffelmann";
    public ThemeCapabilities Capabilities => ThemeCapabilities.Default;
    public IReadOnlyList<ClockThemeVariantKind> SupportedVariants => ClockThemeVariants.DayNightOled;

    public IClockTheme ResolveVariant(ClockThemeVariantKind variant)
    {
        if (!ClockThemeVariants.Supports(SupportedVariants, variant))
        {
            throw ClockThemeVariants.CreateUnsupportedVariantException(FamilyName, SupportedVariants, variant);
        }

        return variant == _variant ? this : new ChristmasConveyorTheme(variant);
    }

    public IReadOnlyList<ClockElementDescriptor> CreateElements()
    {
        List<ClockElementDescriptor> elements =
        [
            new() { Id = ClockElementId.Face, ContentSize = new(1000, 1000), Pivot = new(500, 500), ZOrder = 0 },
            new() { Id = EyesId, ContentSize = new(52, 120), Pivot = new(26, 60), ZOrder = 25, RedrawPerFrame = true },
            new() { Id = ClockElementId.Day, ContentSize = new(190, 72), Pivot = new(95, 36), ZOrder = 30, RedrawPerFrame = true },
            new() { Id = ClockElementId.Weekday, ContentSize = new(190, 72), Pivot = new(95, 36), ZOrder = 30, RedrawPerFrame = true },
            ChristmasFlight.CreateDescriptor(),
        ];
        for (int i = 0; i < TreeCount; i++)
        {
            elements.Add(new() { Id = ClockElementId.CustomElement(i), ContentSize = new(200, 250), Pivot = new(100, 125), ZOrder = 20, RedrawPerFrame = true });
        }

        return elements;
    }

    public IClockLayout CreateLayout() => new ChristmasLayout();
    public IClockElementRenderer CreateRenderer() => new ChristmasRenderer(_variant);
    public IThemeAnimator CreateAnimator() => new ChristmasConveyorAnimator();

    internal static PointF RingPosition(float degrees)
    {
        float angle = degrees * MathF.PI / 180f;
        return new(340f * MathF.Sin(angle), 90f - 340f * MathF.Cos(angle));
    }

    internal static ChristmasConveyorPose SampleConveyor(float phase)
    {
        float wrapped = (phase % TreeCount + TreeCount) % TreeCount;
        int station = (int)MathF.Floor(wrapped);
        float t = wrapped - station;
        PointF p0 = Stations[(station + TreeCount - 1) % TreeCount];
        PointF p1 = Stations[station];
        PointF p2 = Stations[(station + 1) % TreeCount];
        PointF p3 = Stations[(station + 2) % TreeCount];
        float t2 = t * t;
        float t3 = t2 * t;
        PointF position = new(
            0.5f * (2f * p1.X + (p2.X - p0.X) * t
                + (2f * p0.X - 5f * p1.X + 4f * p2.X - p3.X) * t2
                + (-p0.X + 3f * p1.X - 3f * p2.X + p3.X) * t3),
            0.5f * (2f * p1.Y + (p2.Y - p0.Y) * t
                + (2f * p0.Y - 5f * p1.Y + 4f * p2.Y - p3.Y) * t2
                + (-p0.Y + 3f * p1.Y - 3f * p2.Y + p3.Y) * t3));
        float eased = t * t * (3f - 2f * t);
        float topWeight = station switch
        {
            8 => eased,
            12 => 1f - eased,
            >= 9 => 1f,
            _ => 0f,
        };
        float startAngle = station < 9 ? 60f + station * 30f : 360f;
        float endAngle = station == 12 ? 420f : station < 8 ? startAngle + 30f : 360f;
        return new(position, (startAngle + (endAngle - startAngle) * t) % 360f,
            0.68f + topWeight * 0.37f, (station + (t >= 0.5f ? 1 : 0)) % TreeCount, topWeight);
    }

    internal static string GetTreeLabel(ClockTimeSnapshot time, ChristmasTreePresentation tree)
        => tree.TimeDigit >= 0
            ? time.Now.ToString("HHmm", CultureInfo.InvariantCulture)[tree.TimeDigit].ToString()
            : tree.SecondNumeral.ToString("D2", CultureInfo.InvariantCulture);

    private static PointF[] CreateStations()
    {
        PointF[] stations = new PointF[TreeCount];
        for (int i = 0; i < 9; i++)
        {
            stations[i] = RingPosition(60f + i * 30f);
        }

        stations[9] = new(-290f, -335f);
        stations[10] = new(-120f, -335f);
        stations[11] = new(120f, -335f);
        stations[12] = new(290f, -335f);
        return stations;
    }

    private sealed class ChristmasLayout : IClockLayout
    {
        public bool TryGetAnchor(ClockElementId id, SizeF surface, out PointF anchor)
        {
            PointF center = new(surface.Width / 2f, surface.Height / 2f);
            anchor = center;
            return true;
        }
    }

    private sealed class ChristmasRenderer(ClockThemeVariantKind variant) : IClockElementRenderer
    {
        private readonly bool _night = ClockThemeVariants.IsNight(variant);
        private readonly bool _oled = ClockThemeVariants.IsOled(variant);

        public void DrawElement(ID2DGraphics g, IClockRenderContext ctx)
        {
            g.AntialiasMode = D2DAntialiasMode.PerPrimitive;
            float s = ctx.Scale;
            float shimmer = (float)ctx.Time.Now.TimeOfDay.TotalSeconds;
            switch (ctx.Id.Kind)
            {
                case ClockElementKind.Face:
                    Color background = _oled ? Color.Black : _night ? Color.FromArgb(2, 5, 9) : Color.FromArgb(4, 10, 15);
                    g.FillEllipse(background, 0, 0, ctx.ContentSize.Width, ctx.ContentSize.Height);
                    // The dial interior stays empty; snow and the time display frame the forest.
                    for (int i = 0; i < 36; i++)
                    {
                        float angle = i * 2.39996f;
                        float r = 450f + i % 3 * 10f;
                        ChristmasDrawing.Dot(g, new(ctx.Pivot.X + MathF.Cos(angle) * r * s, ctx.Pivot.Y + MathF.Sin(angle) * r * s),
                            (i % 3 + 1) * s, Color.FromArgb(_night ? 25 : 40, 130, 165, 191));
                    }

                    break;
                case ClockElementKind.Custom when ctx.Id == ChristmasFlight.ElementId:
                    ChristmasDrawing.Sleigh(g, ctx);
                    break;
                case ClockElementKind.Custom when ctx.Id == EyesId:
                    DrawEyes(g, ctx);
                    break;
                case ClockElementKind.Custom when ctx.Parameters.Tag is ChristmasTreePresentation tree:
                    Color cold = _night ? Color.FromArgb(89, 157, 201) : Color.FromArgb(116, 186, 230);
                    Color warm = _night ? Color.FromArgb(197, 225, 219) : Color.FromArgb(243, 253, 230);
                    float warmth = tree.TimeDigit >= 0 ? 0.75f + tree.TopWeight * 0.25f : 0f;
                    Color lights = tree.Highlighted ? Color.FromArgb(245, 253, 255) : Blend(cold, warm, warmth);
                    ChristmasDrawing.Tree(g, ctx.Pivot, 150f * s, 205f * s, 0f,
                        GetTreeLabel(ctx.Time, tree), lights, shimmer,
                        glow: tree.Highlighted ? 1f : tree.TimeDigit >= 0 ? 0.8f : 0.25f + tree.TopWeight * 0.15f);
                    break;
                case ClockElementKind.Day:
                case ClockElementKind.Weekday:
                    DrawSign(g, ctx);
                    break;
            }
        }

        private static Color Blend(Color from, Color to, float amount) => Color.FromArgb(
            (int)(from.R + (to.R - from.R) * amount),
            (int)(from.G + (to.G - from.G) * amount),
            (int)(from.B + (to.B - from.B) * amount));

        private void DrawEyes(ID2DGraphics g, IClockRenderContext ctx)
        {
            float s = ctx.Scale;
            bool blink = ctx.Parameters.Progress > 0f;
            for (int i = 0; i < 2; i++)
            {
                PointF center = new(ctx.Pivot.X, ctx.Pivot.Y + (i == 0 ? -21f : 21f) * s);
                Color white = _night ? Color.FromArgb(160, 190, 204) : Color.FromArgb(227, 242, 246);
                g.FillEllipse(white, center.X - 14f * s, center.Y - (blink ? 2f : 12f) * s, 28f * s, (blink ? 4f : 24f) * s);
                if (!blink)
                {
                    ChristmasDrawing.Dot(g, new(center.X + 2f * s, center.Y), 5f * s, Color.FromArgb(13, 31, 49));
                    ChristmasDrawing.Dot(g, new(center.X + 3f * s, center.Y - 2f * s), 1.5f * s, white);
                }
            }
        }

        private void DrawSign(ID2DGraphics g, IClockRenderContext ctx)
        {
            float s = ctx.Scale;
            float opacity = ctx.Parameters.Opacity;
            using var wood = new SolidBrush(ChristmasDrawing.Fade(Color.FromArgb(51, 34, 25), opacity));
            g.FillPolygon(wood,
            [
                new PointF(3f * s, 7f * s), new PointF(ctx.ContentSize.Width - 7f * s, 3f * s),
                new PointF(ctx.ContentSize.Width - 2f * s, ctx.ContentSize.Height - 6f * s), new PointF(7f * s, ctx.ContentSize.Height - 2f * s),
            ]);
            for (int i = 0; i < 3; i++)
            {
                using var grain = new Pen(ChristmasDrawing.Fade(Color.FromArgb(82, 55, 37), opacity), 1.5f * s);
                g.DrawLine(grain, new PointF(10f * s, (18f + i * 20f) * s),
                    new PointF(ctx.ContentSize.Width - 10f * s, (15f + i * 20f) * s));
            }

            ChristmasDrawing.Dot(g, new(ctx.Pivot.X, 10f * s), 3f * s, ChristmasDrawing.Fade(Color.FromArgb(212, 208, 184), opacity));
            string text = ctx.Time.Now.ToString(ctx.Id.Kind == ClockElementKind.Day ? "dd MMM" : "dddd", CultureInfo.CurrentCulture);
            using var font = new Font("Segoe UI", 27f * s, FontStyle.Bold, GraphicsUnit.Pixel);
            using var brush = new SolidBrush(ChristmasDrawing.Fade(Color.FromArgb(205, 214, 195), opacity));
            using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            g.DrawString(text, font, brush, new RectangleF(8f * s, 8f * s, ctx.ContentSize.Width - 16f * s, ctx.ContentSize.Height - 8f * s), format);
        }
    }
}

internal readonly record struct ChristmasConveyorPose(PointF Position, float Rotation, float Scale, int Station, float TopWeight);
internal readonly record struct ChristmasTreePresentation(int TimeDigit, int SecondNumeral, bool Highlighted, float TopWeight);

internal sealed class ChristmasConveyorAnimator : IThemeAnimator
{
    private readonly Random _random;
    private readonly ChristmasFlight _flight;
    private readonly CalendarSign[] _signs =
    [
        new(ClockElementId.Weekday),
        new(ClockElementId.Day),
    ];
    private readonly ChristmasConveyorPose[] _treePoses = new ChristmasConveyorPose[ChristmasConveyorTheme.TreeCount];
    private float _beltPosition;
    private float _speed = 0.12f;
    private float _targetSpeed = 0.12f;
    private float _speedWait;
    private float _blinkWait;
    private float _blinkRemaining;
    private bool _delivered;
    private bool _wasFlying;

    public ChristmasConveyorAnimator() : this(new Random())
    {
    }

    internal ChristmasConveyorAnimator(Random random)
    {
        _random = random;
        _flight = new ChristmasFlight(random);
        _speedWait = Between(3f, 8f);
        _blinkWait = Between(3f, 10f);
    }

    internal float BeltPosition => _beltPosition;

    public void Initialize(IClockTickContext context)
    {
        foreach (CalendarSign sign in _signs)
        {
            context.GetParameters(sign.Id).Visible = false;
        }

        context.GetParameters(ChristmasFlight.ElementId).Visible = false;
        UpdateTrees(context);
    }

    public void OnTick(IClockTickContext context)
    {
        float dt = (float)Math.Max(0d, context.FrameDelta.TotalSeconds);
        _speedWait -= dt;
        if (_speedWait <= 0f)
        {
            _targetSpeed = Between(0.035f, 0.22f);
            _speedWait = Between(4f, 13f);
        }

        _speed += (_targetSpeed - _speed) * (1f - MathF.Exp(-dt * 0.7f));
        _beltPosition = (_beltPosition + _speed * dt) % ChristmasConveyorTheme.TreeCount;
        UpdateTrees(context);

        _blinkWait -= dt;
        _blinkRemaining = MathF.Max(0f, _blinkRemaining - dt);
        if (_blinkWait <= 0f)
        {
            _blinkRemaining = 0.18f;
            _blinkWait = Between(3f, 11f);
        }

        context.GetParameters(ChristmasConveyorTheme.EyesId).Progress = _blinkRemaining > 0f ? 1f : 0f;

        bool needsCalendar = _signs.All(sign => sign.Phase == SignPhase.Hidden);
        _flight.Tick(context, dt, enabled: true, requestVisit: needsCalendar, cooldown: 0f);
        if (_flight.Active && !_wasFlying)
        {
            _delivered = false;
        }

        if (_flight.Active && !_delivered && _flight.Progress >= 0.43f)
        {
            _delivered = true;
            for (int i = 0; i < _signs.Length; i++)
            {
                CalendarSign sign = _signs[i];
                sign.Phase = SignPhase.Thrown;
                sign.Elapsed = 0f;
                sign.From = _flight.Offset;
                sign.Landing = new PointF((i == 0 ? -125f : 125f) + Between(-38f, 38f), 160f + Between(-45f, 45f));
                sign.Rotation = Between(-16f, 16f);
                sign.Dwell = i == 0 ? Between(22f, 45f) : Between(52f, 85f);
            }
        }

        _wasFlying = _flight.Active;
        foreach (CalendarSign sign in _signs)
        {
            UpdateSign(sign, context, dt);
        }
    }

    private void UpdateTrees(IClockTickContext context)
    {
        int currentSecond = context.Time.Now.Second;
        float secondAngle = currentSecond * 6f;
        float nearestDistance = float.MaxValue;
        int highlightedTree = -1;
        for (int i = 0; i < _treePoses.Length; i++)
        {
            ChristmasConveyorPose pose = ChristmasConveyorTheme.SampleConveyor(i + _beltPosition);
            _treePoses[i] = pose;
            if (pose.Station < 9 && secondAngle is >= 45f and < 315f)
            {
                float distance = MathF.Abs((pose.Rotation - secondAngle + 540f) % 360f - 180f);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    highlightedTree = i;
                }
            }
        }

        PointF hourUnits = default;
        PointF minuteTens = default;
        for (int i = 0; i < _treePoses.Length; i++)
        {
            ChristmasConveyorPose pose = _treePoses[i];
            int timeDigit = pose.Station >= 9 ? pose.Station - 9 : -1;
            bool highlighted = i == highlightedTree;
            int numeral = highlighted ? currentSecond : (int)MathF.Round(pose.Rotation / 6f) % 60;
            ClockElementParameters tree = context.GetParameters(ClockElementId.CustomElement(i));
            tree.AnchorOffset = pose.Position;
            tree.ExtraRotationDegrees = pose.Rotation;
            tree.Scale = pose.Scale;
            tree.Tag = new ChristmasTreePresentation(timeDigit, numeral, highlighted, pose.TopWeight);
            if (timeDigit == 1)
            {
                hourUnits = pose.Position;
            }
            else if (timeDigit == 2)
            {
                minuteTens = pose.Position;
            }
        }

        context.GetParameters(ChristmasConveyorTheme.EyesId).AnchorOffset = new(
            (hourUnits.X + minuteTens.X) / 2f, (hourUnits.Y + minuteTens.Y) / 2f + 20f);
    }

    private void UpdateSign(CalendarSign sign, IClockTickContext context, float dt)
    {
        ClockElementParameters parameters = context.GetParameters(sign.Id);
        parameters.Visible = sign.Phase != SignPhase.Hidden;
        if (!parameters.Visible)
        {
            return;
        }

        sign.Elapsed += dt;
        parameters.Opacity = 1f;
        switch (sign.Phase)
        {
            case SignPhase.Thrown:
                float t = Math.Clamp(sign.Elapsed / 1.2f, 0f, 1f);
                parameters.AnchorOffset = new(
                    sign.From.X + (sign.Landing.X - sign.From.X) * t,
                    sign.From.Y + (sign.Landing.Y - sign.From.Y) * t - MathF.Sin(t * MathF.PI) * 120f);
                parameters.ExtraRotationDegrees = sign.Rotation + (1f - t) * 340f;
                if (t >= 1f)
                {
                    sign.Phase = SignPhase.Hanging;
                    sign.Elapsed = 0f;
                }

                break;
            case SignPhase.Hanging:
                parameters.AnchorOffset = sign.Landing;
                parameters.ExtraRotationDegrees = sign.Rotation + MathF.Sin(sign.Elapsed * 2f) * 4f * MathF.Exp(-sign.Elapsed * 0.08f);
                if (sign.Elapsed >= sign.Dwell)
                {
                    sign.Phase = SignPhase.Falling;
                    sign.Elapsed = 0f;
                }

                break;
            case SignPhase.Falling:
                parameters.AnchorOffset = new(sign.Landing.X + sign.Elapsed * sign.Rotation * 5f,
                    sign.Landing.Y + sign.Elapsed * sign.Elapsed * 420f);
                parameters.ExtraRotationDegrees = sign.Rotation + sign.Elapsed * 150f;
                parameters.Opacity = Math.Clamp(1f - sign.Elapsed / 1.8f, 0f, 1f);
                if (sign.Elapsed >= 1.8f)
                {
                    sign.Phase = SignPhase.Hidden;
                    parameters.Visible = false;
                }

                break;
        }
    }

    private float Between(float min, float max) => min + (float)_random.NextDouble() * (max - min);

    private enum SignPhase { Hidden, Thrown, Hanging, Falling }

    private sealed class CalendarSign(ClockElementId id)
    {
        public ClockElementId Id { get; } = id;
        public SignPhase Phase;
        public PointF From;
        public PointF Landing;
        public float Elapsed;
        public float Dwell;
        public float Rotation;
    }
}
