namespace Sample.Components;

/// <summary>
/// A list of the sample flights.
/// </summary>
sealed class HomePage : Component
{
    static readonly Color Ink = Color.FromArgb("#1C1C1E");
    static readonly Color Paper = Color.FromArgb("#F7F5F2");
    static readonly Color Night = Color.FromArgb("#111110");
    static readonly Color Muted = Color.FromArgb("#8E8E93");

    public override VisualNode Render()
    {
        var ink = Theme.IsDarkTheme ? Paper : Ink;
        return ContentPage("Reactor.Hero",
            ScrollView(
                VStack(
                    Label("Reactor.Hero")
                        .FontSize(22)
                        .TextColor(ink),
                    Label("Page heroes, gallery, photos, nested scrolls, circle, push and pop, and delay.")
                        .FontSize(16)
                        .TextColor(Muted)
                        .Margin(0, 8, 0, 0),
                    VStack(
                        Row("Page heroes", () => PageNavigation.Push<HeroesPage>(), ink),
                        Row("Gallery", () => PageNavigation.Push<GalleryPage>(), ink),
                        Row("Photos", () => PageNavigation.Push<PhotoPage>(), ink),
                        Row("Nested scrolls", () => PageNavigation.Push<NestedScrollPage>(), ink),
                        Row("Circle to top", () => PageNavigation.Push<CirclePage>(), ink),
                        Row("Push and pop timing", () => PageNavigation.Push<PushPopPage>(), ink),
                        Row("Delay", () => PageNavigation.Push<DelayPage>(), ink)
                    )
                    .Spacing(0)
                    .Margin(0, 8, 0, 0)
                )
                .Spacing(0)
                .Padding(16)
            )
            .VerticalScrollBarVisibility(ScrollBarVisibility.Never)
        )
        .BackgroundColor(Theme.IsDarkTheme ? Night : Paper)
        .HideNavigationBar();
    }

    static MauiReactor.Grid Row(string title, Action open, Color ink)
        => Grid("44", "*,auto",
                Label(title)
                    .FontSize(16)
                    .TextColor(ink)
                    .VCenter(),
                Chevron()
                    .GridColumn(1)
                    .VCenter()
            )
            .HFill()
            .BackgroundColor(Colors.Transparent)
            .OnTapped(open);

    static MauiReactor.Image Chevron()
        => Image(PhosphorIcons.CaretRight)
            .Width(20)
            .Height(20)
            .Aspect(Aspect.AspectFit)
            .InputTransparent(inputTransparent: true);
}
