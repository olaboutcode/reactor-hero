namespace Sample.Components;

sealed class DelayPage : Component
{
    public override VisualNode Render()
        => ContentPage(
            Grid("auto,*", "*",
                NavigationBar
                    .BackNavigation("Home")
                    .GridRow(0),

                ScrollView(
                    VStack(
                        BoxView()
                            .WidthRequest(88)
                            .HeightRequest(88)
                            .CornerRadius(20)
                            .BackgroundColor(Colors.Teal)
                            .HCenter()
                            .OnTapped(Open)
                            .Hero("delay"),

                        Label("Tap the tile. Push waits 700 ms, then flies for 400 ms. Back starts at once.")
                            .FontSize(16)
                            .HorizontalTextAlignment(TextAlignment.Center)
                    )
                    .Spacing(16)
                    .Padding(24)
                )
                .GridRow(1)
            )
        )
        .HideNavigationBar();

    static Task Open()
        => Hero.PushAsync<DelayDetailPage>(t => t
            .Hero("delay", h => h.AnchorCenter())
            .WithDuration(400)
            .WithDelay(700)
            .WithPopDelay(0));
}
