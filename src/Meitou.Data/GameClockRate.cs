namespace Meitou.Data;

/// <summary>
/// The game's clock rate: one game hour is 1200/11 = 109.09 game seconds at speed 1 (docs/game/game-loop.md "The clock", <b>Verified</b>; the
/// game's 0.0091666... hours per second, SkyX's time multiplier). The one definition of it; never write <c>1200.0 / 11</c> or
/// <c>11.0 / 1200.0</c> inline. Each spelling below keeps its own type and order of operations: they are not each other's reciprocals bit for bit.
/// </summary>
public static class GameClockRate
{
    /// <summary>
    /// Game seconds per game hour, 1200/11 in double.
    /// </summary>
    public const double SecondsPerHour = 1200.0 / 11;

    /// <summary>
    /// Game seconds per game hour, 1200/11 in float.
    /// </summary>
    public const float SecondsPerHourF = 1200f / 11f;

    /// <summary>
    /// Game hours per game second, 11/1200 in double.
    /// </summary>
    public const double HoursPerSecond = 11.0 / 1200.0;

    /// <summary>
    /// Game hours per game second, 11/1200 in float.
    /// </summary>
    public const float HoursPerSecondF = 11f / 1200;

    /// <summary>
    /// The game hours in <paramref name="seconds"/> game seconds, computed as <c>seconds x 11.0 / 1200.0</c> in that order (not
    /// <c>seconds x <see cref="HoursPerSecond"/></c>, which rounds differently).
    /// </summary>
    public static double HoursIn(double seconds) => seconds * 11.0 / 1200.0;
}
