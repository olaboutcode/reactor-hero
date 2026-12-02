using Reactor.Hero;

namespace Reactor.Hero.Internals;

/// <summary>
/// Default timing for a page flight: 400 ms <see cref="Easing.CubicOut"/>.
/// <see cref="HeroTransition.Merge"/> treats these defaults as unset, so a later
/// explicit duration or easing replaces them.
/// </summary>
internal static class Timing
{
    public const uint PageDuration = 400;

    public static Easing PageEasing { get; } = Easing.CubicOut;
}
