using System.Drawing;

using WarpClock.Abstractions;

namespace WarpClock.Themes.Builtin;

public static class ChristmasSeason
{
    public static bool IsActive(DateTime displayedTime)
        => displayedTime.Month == 11 && displayedTime.Day >= 24
            || displayedTime.Month == 12 && displayedTime.Day <= 27;
}

internal sealed class ChristmasFlight
{
    internal static ClockElementId ElementId => ClockElementId.CustomElement(100);
    private const float Duration = 18f;
    private readonly Random _random;
    private float _elapsed;
    private float _wait;

    public ChristmasFlight(Random random, float initialWait = 0f)
    {
        _random = random;
        _wait = initialWait;
    }

    public bool Active { get; private set; }
    public float Progress => Math.Clamp(_elapsed / Duration, 0f, 1f);
    public PointF Offset { get; private set; }

    public void Cancel(float cooldown)
    {
        if (Active)
        {
            Active = false;
            _wait = MathF.Max(_wait, cooldown);
        }
    }

    public static ClockElementDescriptor CreateDescriptor() => new()
    {
        Id = ElementId,
        ContentSize = new SizeF(420, 220),
        Pivot = new PointF(210, 110),
        ZOrder = 50,
        RedrawPerFrame = true,
    };

    public void Tick(IClockTickContext context, float dt, bool enabled, bool requestVisit, float cooldown)
    {
        _wait = MathF.Max(0f, _wait - dt);
        ClockElementParameters parameters = context.GetParameters(ElementId);
        if (!enabled)
        {
            Active = false;
            parameters.Visible = false;
            return;
        }

        if (!Active && requestVisit && _wait <= 0f)
        {
            Active = true;
            _elapsed = 0f;
        }

        if (Active)
        {
            _elapsed += dt;
            if (_elapsed >= Duration)
            {
                Active = false;
                _wait = cooldown + (float)_random.NextDouble() * 120f;
            }
        }

        parameters.Visible = Active;
        if (!Active)
        {
            return;
        }

        float scale = MathF.Max(0.001f, MathF.Min(context.SurfaceSize.Width, context.SurfaceSize.Height) / 1000f);
        float p = Progress;
        float width = context.SurfaceSize.Width / scale;
        float height = context.SurfaceSize.Height / scale;
        Offset = new PointF(
            (p * 1.7f - 0.8f) * width,
            MathF.Sin(p * MathF.PI * 5f) * height * (0.08f + p * 0.14f) - height * 0.10f);
        parameters.AnchorOffset = Offset;
        parameters.Scale = 0.12f + p * p * 2.8f;
        parameters.ExtraRotationDegrees = MathF.Cos(p * MathF.PI * 5f) * 12f;
        parameters.Progress = p;
    }
}

internal enum ChristmasHandStyle
{
    Plain,
    Candle,
    CandyCane,
}

internal readonly record struct ChristmasFaceVisit(bool Reindeer, float Opacity);

internal sealed class ScatterChristmasAnimation
{
    private static readonly ClockElementId[] Hands = [ClockElementId.HourHand, ClockElementId.MinuteHand, ClockElementId.SecondHand];
    private readonly Random _random;
    private readonly ChristmasFlight _flight;
    private float _handWait;
    private float _handRemaining;
    private float _hatWait;
    private float _hatRemaining;
    private int _hats;
    private float _faceWait;
    private float _faceElapsed;
    private bool _faceActive;
    private bool _reindeer;
    private ChristmasHandStyle _handStyle;

    public ScatterChristmasAnimation(Random random)
    {
        _random = random;
        _flight = new ChristmasFlight(_random, Between(25f, 80f));
        _handWait = Between(5f, 20f);
        _hatWait = Between(2f, 12f);
        _faceWait = Between(15f, 50f);
    }

    public void OnActivation() => _flight.Cancel(600f);

    public void Tick(IClockTickContext context, bool enabled, float dt)
    {
        bool seasonal = enabled && ChristmasSeason.IsActive(context.Time.Now);
        _flight.Tick(context, dt, seasonal, requestVisit: true, cooldown: 600f);
        if (!seasonal)
        {
            _handStyle = ChristmasHandStyle.Plain;
            _hats = 0;
            _faceActive = false;
        }
        else
        {
            _handWait -= dt;
            _handRemaining -= dt;
            if (_handRemaining <= 0f)
            {
                _handStyle = ChristmasHandStyle.Plain;
                if (_handWait <= 0f)
                {
                    _handStyle = _random.Next(2) == 0 ? ChristmasHandStyle.Candle : ChristmasHandStyle.CandyCane;
                    _handRemaining = Between(6f, 14f);
                    _handWait = _handRemaining + Between(18f, 55f);
                }
            }

            _hatWait -= dt;
            _hatRemaining -= dt;
            if (_hatRemaining <= 0f)
            {
                _hats = 0;
                if (_hatWait <= 0f)
                {
                    for (int i = 0; i < 12; i++)
                    {
                        if (_random.Next(4) == 0)
                        {
                            _hats |= 1 << i;
                        }
                    }

                    _hatRemaining = Between(12f, 28f);
                    _hatWait = _hatRemaining + Between(8f, 30f);
                }
            }

            _faceWait -= dt;
            if (!_faceActive && _faceWait <= 0f)
            {
                _faceActive = true;
                _faceElapsed = 0f;
                _reindeer = _random.Next(2) == 0;
                _faceWait = Between(55f, 110f);
            }

            if (_faceActive)
            {
                _faceElapsed += dt;
                _faceActive = _faceElapsed < 16f;
            }
        }

        foreach (ClockElementId id in Hands)
        {
            ClockElementParameters hand = context.GetParameters(id);
            if (hand.Tag is not ChristmasHandStyle old || old != _handStyle)
            {
                hand.Tag = _handStyle;
                hand.RedrawRequested = true;
            }

            if (_handStyle == ChristmasHandStyle.Candle)
            {
                hand.RedrawRequested = true;
            }
        }

        for (int i = 0; i < 12; i++)
        {
            ClockElementParameters numeral = context.GetParameters(ClockElementId.HourMarker(i));
            bool hat = (_hats & (1 << i)) != 0;
            if (numeral.Tag is not bool old || old != hat)
            {
                numeral.Tag = hat;
                numeral.RedrawRequested = true;
            }
        }

        float opacity = _faceActive
            ? MathF.Sin(Math.Clamp(_faceElapsed / 16f, 0f, 1f) * MathF.PI) * 0.42f
            : 0f;
        ClockElementParameters face = context.GetParameters(ClockElementId.Face);
        ChristmasFaceVisit visit = new(_reindeer, opacity);
        if (face.Tag is not ChristmasFaceVisit previous || previous != visit)
        {
            face.Tag = visit;
            face.RedrawRequested = true;
        }
    }

    private float Between(float min, float max) => min + (float)_random.NextDouble() * (max - min);
}
