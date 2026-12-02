using MauiReactor;

namespace Reactor.Hero;

/// <summary>
/// MauiReactor node extensions: host the app, or tag a shared element.
/// </summary>
public static class VisualNodeExtensions
{
    /// <summary>
    /// Hosts <paramref name="node"/> in a navigation page so
    /// <see cref="Hero"/> can play shared-element flights.
    /// Call this once, around the root page.
    /// </summary>
    public static HeroHost HeroHost(this VisualNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        var host = new HeroHost
        {
            node
        };
        return host;
    }

    /// <summary>
    /// Tags <paramref name="node"/> so a later <see cref="Hero"/> push
    /// can fly it to the view with the same <paramref name="tag"/>.
    /// Put gesture handlers on the control, then call this.
    /// </summary>
    /// <returns>A wrapper around <paramref name="node"/>. The first visual child flies.</returns>
    public static VisualNode Hero(this VisualNode node, string tag)
    {
        ArgumentNullException.ThrowIfNull(node);
        var hero = new HeroElement(tag)
        {
            node
        };
        return hero;
    }
}
