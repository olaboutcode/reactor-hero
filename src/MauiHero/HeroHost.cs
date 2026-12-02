using MauiReactor;

namespace Reactor.Hero;

/// <summary>
/// App-level host. Prefer <see cref="VisualNodeExtensions.HeroHost"/>. Renders a
/// <see cref="MauiReactor.NavigationPage"/> so <see cref="Hero"/> can
/// suppress platform transitions and play shared-element clips.
/// </summary>
public class HeroHost : Component
{
    /// <inheritdoc/>
    public override VisualNode Render()
        => NavigationPage(page =>
            {
                HostContext.Current.Navigation = page?.Navigation;
                PlatformPop.Attach(page);
            }, Children())
            .OnUnloaded(() =>
            {
                PlatformPop.Detach();
                HostContext.Current.Navigation = null;
            });
}
