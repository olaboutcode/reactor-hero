namespace Reactor.Hero;

/// <summary>
/// How a flight blends a color.
/// </summary>
internal enum ColorSpace
{
    /// <summary>Shortest hue arc. Alpha stays linear. This is what a flight uses.</summary>
    Hsv,

    /// <summary>Each channel, including alpha, in a straight line.</summary>
    Rgb,
}
