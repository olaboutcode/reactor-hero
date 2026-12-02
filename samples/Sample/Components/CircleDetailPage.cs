namespace Sample.Components;

sealed class CircleDetailPage : Component
{
    bool _show;

    protected override void OnMounted()
    {
        Hero.InFlight += OnInFlight;
        base.OnMounted();
    }

    protected override void OnWillUnmount()
    {
        Hero.InFlight -= OnInFlight;
        base.OnWillUnmount();
    }

    void OnInFlight(object? sender, HeroTransitionEventArgs e)
    {
        if (!e.IsPushTransition() || _show)
            return;

        e.At(t =>
        {
            if (t < 0.7 || _show)
                return;

            _show = true;
            Invalidate();
        });
    }

    public override VisualNode Render()
        => ContentPage(
            Grid("120, auto, *", "*",
                BoxView()
                    .WidthRequest(88)
                    .HeightRequest(88)
                    .CornerRadius(44)
                    .BackgroundColor(Colors.OrangeRed)
                    .HCenter()
                    .VCenter()
                    .Hero("orb")
                    .GridRow(0),

                VStack(
                    Label("From the center")
                        .FontSize(28),
                    Label("The circle flew here from the middle of the previous page. This block slides in from the left.")
                        .FontSize(16)
                        .Margin(0, 8, 0, 0),
                    Button("Back", PageNavigation.Pop)
                        .HStart()
                        .Margin(0, 24, 0, 0)
                )
                .Padding(24)
                .Opacity(_show ? 1 : 0)
                .TranslationX(_show ? 0 : -100)
                .WithAnimation(duration: 300, easing: Easing.CubicOut)
                .GridRow(1)
            )
        )
        .HideNavigationBar();
}
