namespace WarpClock.Abstractions;

/// <summary>
///  Chooses how a hand element finds its authoritative target.
/// </summary>
public enum ClockHandTargetMode
{
    /// <summary>Use the theme/engine default for the active layout.</summary>
    ThemeDefault,

    /// <summary>Point at the authoritative radial dial angle.</summary>
    Radial,

    /// <summary>Point at free-floating interpolated target anchors when safely supported.</summary>
    FreeFloating,

    /// <summary>
    ///  Point from the nearest hour numeral wherever the theme placed it, switching
    ///  at interval midpoints and applying signed authoritative time compensation.
    ///  Unlike the other modes this one is honored even when the host's global
    ///  magnetic-numerals switch is off.
    /// </summary>
    MagneticNumerals,
}
