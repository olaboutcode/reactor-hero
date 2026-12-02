# Reactor.Hero

[![CI](https://github.com/olaboutcode/reactor-hero/actions/workflows/ci.yml/badge.svg)](https://github.com/olaboutcode/reactor-hero/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/Reactor.Hero.svg)](https://www.nuget.org/packages/Reactor.Hero/)

Shared-element page transitions for [MauiReactor](https://github.com/adospace/reactorui-maui). A push lays the next page out, moves the tagged view from the frame it left, and plays it to rest. Pop plays that flight backward, then pops.

> [!WARNING]
> The library is still experimental, use at your own risk. Expect breaking changes as the API settles.

## Table of contents

- [Overview](#overview)
- [Getting started](#getting-started)
  - [Install](#install)
  - [Example](#example)
- [Host](#host)
- [Push and pop](#push-and-pop)
- [Tags](#tags)
- [Transitions](#transitions)
  - [Duration and easing](#duration-and-easing)
  - [Anchors](#anchors)
  - [Rotate and translate](#rotate-and-translate)
  - [Several heroes](#several-heroes)
  - [Chrome fade](#chrome-fade)
  - [Merge](#merge)
- [Events](#events)
- [What a flight does](#what-a-flight-does)
- [Platform](#platform)
- [Samples](#samples)
- [Building](#building)
- [License](#license)

## Overview

`Hero` pushes and pops a page. `HeroTransition` is the flight. `HeroTag` is the anchor, rotation, and translation for one tag. The flight scales the tagged view around that anchor.

A flight is 400 ms and `Easing.CubicOut` until the transition says otherwise. Navigation is a MauiReactor `NavigationPage`. Shell is a different stack.

## Getting started

Reactor.Hero is meant to work for a MauiReactor app.

### Install

1. Follow the [MauiReactor instructions](https://github.com/adospace/reactorui-maui#setting-up-mauireactor-from-cli) to create a MauiReactor app.
2. Install Reactor.Hero.

```xml
<ItemGroup>
  <PackageReference Include="Reactor.Hero" Version="0.1.0-alpha.1" />
</ItemGroup>
```

`Reactor.Hero` is the namespace.

### Example

```csharp
new HomePage().HeroHost();

Image("cover.jpg").Hero("cover");

await Hero.PushAsync<DetailPage>(t =>
    t.Hero("cover", h => h.AnchorCenter()));

await Hero.PopAsync();
```

The destination tags the same string. Put the tap handler on the control, then call `.Hero`.

## Host

Call `.HeroHost()` once, around the root page.

| Member | Role |
|---|---|
| `VisualNode.HeroHost()` | Wraps the node in a `HeroHost`. This is the call to use. |
| `HeroHost` | Renders a MauiReactor `NavigationPage`, suppresses the platform slide, and wires system back. |

`Hero` reads that navigation object. Calling push or pop before the host has mounted throws:

```text
Wrap the root page with .HeroHost() before calling Hero.
```

```
new HomePage().HeroHost()
  └── NavigationPage
        ├── HomePage
        │     BoxView(...).Hero("cover")
        └── DetailPage
              BoxView(...).Hero("cover")
```

Hide the navigation bar on pages that fly (`HasNavigationBar(false)`). The host already handles system back. See [Platform](#platform).

## Push and pop

```csharp
await Hero.PushAsync<DetailPage>();

await Hero.PushAsync<DetailPage>(t => t.Hero("cover"));

await Hero.PushAsync<DetailPage, DetailProps>(
    t => t.Hero("cover"),
    props => props.Id = id);

await Hero.PopAsync();
```

| Member | Role |
|---|---|
| `PushAsync<TPage>(Func<HeroTransition, HeroTransition>? transitionFactory = null)` | Pushes `TPage` with `animated: false` and plays the flight. Omit the factory when nothing is shared. `TPage : Component, new()`. |
| `PushAsync<TPage, TProps>(Func<HeroTransition, HeroTransition> transitionFactory, Action<TProps> props)` | Same push, with MauiReactor props. The factory is required. `TProps : class, new()`. |
| `PopAsync()` | Plays the reverse flight, then pops. |

Both push methods return `Task<Page>` for the destination page. `PopAsync` returns `Task`.

Use these instead of `Navigation.PushAsync` / `PopAsync` for a pair that shares a tag. A raw platform push has no flight, and a raw platform pop can slide the page out from under the clip.

`PopAsync` returns immediately, and raises no events, when a flight is already running or the stack has one page. A push that arrives while a flight is running returns the page currently on top and does not start a second flight.

On pop, rotation and translation extras are negated. `Rotate(90)` on the way in is `-90` on the way out. `Translate(50, 0)` on the way in is `(-50, 0)` on the way out. The source heroes are inverted onto the destination frames, then played back to rest on the page that is being revealed. The return clip uses `PopDuration` and `PopEasing`. Those match the push clock until `WithPopDuration` or `WithPopEasing` sets them.

Passing props, one cell from a grid:

```csharp
Hero.PushAsync<GalleryDetailPage, GalleryItemProps>(
    ht => ht.Hero($"tile-{item.Id}", h => h.AnchorCenter()).WithDuration(300),
    props =>
    {
        props.Id = item.Id;
        props.Color = item.Color;
    });
```

The destination tags the same string: `.Hero($"tile-{Props.Id}")`. Read the cell at tap time. Do not keep a `CollectionView` cell around for the return flight. The pop measures the live cell.

## Tags

```csharp
BoxView()
    .HeightRequest(72)
    .CornerRadius(12)
    .BackgroundColor(Colors.OrangeRed)
    .OnTapped(Open)
    .Hero("cover")
```

| Member | Role |
|---|---|
| `VisualNode.Hero(string tag)` | Marks the node as a shared element. The same tag on the destination is the other end of the pair. |

Put gesture handlers on the control, then call `.Hero()`. `Hero` returns the wrapper, so a handler chained after it attaches to that wrapper.

`.Hero` works on any `VisualElement`: `BoxView`, `Image`, `Border`, `Button`, a layout. The call wraps the node in a `Grid` and registers the first visual child of that grid as the flying view. The wrapper itself does not fly.

Tags are ordinal strings. A view has one tag. One push can fly several pairs, one pair per tag. A tag with no match on the other page is skipped.

The flight morphs the frame (position and size) and compatible properties such as background color and corner radius. Color blends on the shortest hue arc. An `Image` with the same `Source` and a similar `Aspect` looks like the photo growing or shrinking. A different `Source` cuts to the new bitmap. `AspectFit` against `AspectFill` can jump on the last frame, because the rect flies and the fit inside the rect does not.

## Transitions

`HeroTransition` is the flight. `HeroTag` is one tagged view. Both are immutable. Every method returns a new value. The factory starts from an empty flight, so `Tags` is empty until you call `.Hero`.

```csharp
ht => ht
    .Hero("cover", h => h.AnchorCenter())
    .WithDuration(300)
    .WithEasing(Easing.CubicInOut)
```

The configure callback is a `HeroTag`. Duration, easing, chrome fade, and further tags stay on `ht`.

| Member | On | Role |
|---|---|---|
| `.Hero(params string[] tags)` | `HeroTransition` | Flies those tags with no extras. |
| `.Hero(string tag, Func<HeroTag, HeroTag> configure)` | `HeroTransition` | One tag, with its own anchor, rotation, and translation. |
| `.Hero(IReadOnlyList<string> tags, Func<HeroTag, HeroTag> configure)` | `HeroTransition` | Several tags that share one `HeroTag`. |
| `.WithDuration(uint milliseconds)` | `HeroTransition` | Push length. Default 400. Pop uses this until `.WithPopDuration`. |
| `.WithPopDuration(uint milliseconds)` | `HeroTransition` | Pop length. Falls back to the push length. |
| `.WithEasing(Easing easing)` | `HeroTransition` | Push easing. Default `Easing.CubicOut`. Pop uses this until `.WithPopEasing`. |
| `.WithPopEasing(Easing easing)` | `HeroTransition` | Pop easing. Falls back to the push easing. |
| `.WithDelay(uint milliseconds)` | `HeroTransition` | Push hold before the morph. Default 0. Pop uses this until `.WithPopDelay`. |
| `.WithPopDelay(uint milliseconds)` | `HeroTransition` | Pop hold before the return morph. Falls back to the push hold. |
| `.WithoutChromeFade()` | `HeroTransition` | Leave non-hero chrome alone on this flight. |
| `.Merge(HeroTransition other)` | `HeroTransition` | Combines two flights. See [Merge](#merge). |
| `.Anchor(double x, double y)` | `HeroTag` | Origin of the frame scale and of `.Rotate`. `(0, 0)` is the top-left. `(0.5, 0.5)` is the center. |
| `.AnchorCenter()` | `HeroTag` | `(0.5, 0.5)`. |
| `.AnchorTopLeft()` | `HeroTag` | `(0, 0)`. |
| `.AnchorTopRight()` | `HeroTag` | `(1, 0)`. |
| `.AnchorBottomLeft()` | `HeroTag` | `(0, 1)`. |
| `.AnchorBottomRight()` | `HeroTag` | `(1, 1)`. |
| `.Rotate(double degrees)` | `HeroTag` | Extra rotation, in degrees, baked into the invert and played back to rest. Pop uses the negated angle. |
| `.Translate(double x, double y)` | `HeroTag` | Extra translation, in device-independent pixels, baked into the invert. Pop uses the negated offset. |

`Duration`, `PopDuration`, `Easing`, `PopEasing`, `Delay`, `PopDelay`, and `Tags` are readable on the flight. `Tags` is the distinct set of hero tags, in first-seen order. The flight already scales each tagged view to the other frame. The anchor is the origin of that scale.

### Duration and easing

The default is 400 milliseconds, `Easing.CubicOut`, for both directions.

```csharp
ht => ht.Hero("cover").WithDuration(300).WithEasing(Easing.SinOut)
```

`WithDuration` and `WithEasing` are the push clock. They cover every hero tag and the chrome fade on the way in. Pop uses that same clock unless you override it:

```csharp
ht => ht
    .Hero("cover", h => h.AnchorCenter())
    .WithDuration(400)
    .WithPopDuration(200)
    .WithEasing(Easing.CubicOut)
    .WithPopEasing(Easing.CubicIn)
```

`PopDuration` and `PopEasing` fall back to the push values. Tags, anchor, rotation, and translation stay one description. Pop still plays the negated rotation and translation. A later `WithDuration` or `WithEasing` does not clear a pop override. Chrome fade stays one switch for the whole flight.

`WithDelay` waits before the push flight starts. `WithPopDelay` does the same on the way back. The page on screen stays as it is. An unset pop hold uses the push hold. `WithPopDelay(0)` is an explicit hold of none, so a later `WithDelay` does not put that wait on the pop. Neither call changes the morph length or the curve.

```csharp
ht => ht
    .Hero("delay", h => h.AnchorCenter())
    .WithDuration(400)
    .WithDelay(700)
    .WithPopDelay(0)
```

The page on screen stays as it is for that hold, then the flight runs. The morph, the chrome fade, and `InFlight` start when the hold ends. A 700 ms hold and a 400 ms morph ends 1100 ms after the push begins. Chrome fade is still the last 30% of the 400 ms morph. `e.Transition.Duration` stays the push morph length. `e.Transition.Delay` is the wait before the push flight, and `e.Transition.PopDelay` is the wait before the return. `Progress` stays 0–1 along the morph.

### Anchors

The anchor is the origin of the scale (and of `.Rotate`) while the view covers the other frame.

```csharp
ht => ht.Hero("cover", h => h.AnchorCenter())
ht => ht.Hero("from_tl", h => h.AnchorTopLeft())
ht => ht.Hero("cover", h => h.Anchor(0.5, 0))
```

The default origin is `(0, 0)`. Set it inside the `HeroTag` configure when a tag needs a specific point.

### Rotate and translate

```csharp
ht => ht.Hero("spin", h => h.AnchorCenter().Rotate(90).Translate(0, -24))
```

Both are extras on the invert. The clip plays them back to rest on push. Pop uses the negated angle and the negated offset.

### Several heroes

Each `.Hero` call appends a layer. A layer can name one tag or many. The configure callback sets that layer only.

```csharp
Hero.PushAsync<DetailPage>(ht => ht
    .Hero("cover", h => h.AnchorCenter())
    .Hero("from_tl", h => h.AnchorTopLeft())
    .Hero("spin_90", h => h.AnchorCenter().Rotate(90))
    .Hero(["c", "d"], h => h.AnchorCenter())
    .WithEasing(Easing.CubicInOut));
```

`.Hero("c", "d")` flies `c` and `d` with no extras. `.Hero(["c", "d"], h => h.AnchorCenter())` puts the same origin on both. A later `.Hero("e", h => h.AnchorTopLeft())` does not change `c` or `d`.

If the same tag appears in more than one layer, the later layer supplies that tag's extras. `Tags` still lists it once, at the first position.

### Chrome fade

By default, non-hero content on the incoming page fades in. The fade starts at 70% of the clip: opacity goes from 0 to 1 over the remaining time.

The walk skips:

- the flying heroes
- ancestors of those heroes
- any view whose `TranslationX` or `TranslationY` is already non-zero

Views with a non-zero translation are left alone so a staged entrance can own them. There is no chrome fade when the transition has no matching heroes.

```csharp
await Hero.PushAsync<DetailPage>(ht => ht
    .Hero("orb")
    .WithoutChromeFade());
```

`WithoutChromeFade()` leaves destination chrome at rest, including a view whose `TranslationX` is 0.

### Merge

`Merge` combines two flights. Hero layers append. Timing uses the empty-flight default as the sentinel:

- Duration: the right-hand value wins when it is not 400. Otherwise the left-hand duration is kept.
- Easing: the right-hand easing wins when it is not the default `CubicOut` instance. Otherwise the left-hand easing is kept.
- Pop duration: an explicit `WithPopDuration` on the right replaces the left. A right-hand flight with no pop duration leaves the left one in place. Same for `WithPopEasing`, `WithDelay`, and `WithPopDelay`. Setting only the push duration does not clear a pop override.
- Chrome fade: the result fades only when both sides still fade. Either `WithoutChromeFade()` turns it off.

A repeated tag keeps the extras from the later layer.

Start each helper from the flight the factory passed in:

```csharp
static HeroTransition WithSpin(HeroTransition ht)
    => ht.Hero("spin", h => h.Rotate(90)).WithDuration(500);

static HeroTransition WithCover(HeroTransition ht)
    => ht.Hero("cover").WithEasing(Easing.SinOut);

static Task Open()
    => Hero.PushAsync<DetailPage>(ht => WithSpin(ht).Merge(WithCover(ht)));
```

The merged flight has both tags, a duration of 500 (the cover side is still the default 400, so 500 stays), and `SinOut` (the cover easing is not the default).

Chaining `.Hero` is the usual way to build one flight. `Merge` is for two flights built separately.

## Events

`Hero` raises three events for every flight that actually runs. Subscribe for the lifetime of the component. A new lambda on every tap is a new delegate and stacks. The same delegate instance is stored once.

```csharp
protected override void OnMounted()
{
    Hero.Started += OnStarted;
    Hero.InFlight += OnInFlight;
    Hero.Ended += OnEnded;
    base.OnMounted();
}

protected override void OnWillUnmount()
{
    Hero.Started -= OnStarted;
    Hero.InFlight -= OnInFlight;
    Hero.Ended -= OnEnded;
    base.OnWillUnmount();
}
```

| Event | When | What is safe |
|---|---|---|
| `Started` | `e.Page` is laid out. A hold frame still covers the window. Invert has not run. | Change page content, including hero layout. The next measure is what the invert sees. |
| `InFlight` | The hold is gone and the clip is on screen. Raised once per flight, not on every frame. | Work that should appear with the morph. Layout of a flying hero is locked. Follow the curve with `e.At`. |
| `Ended` | The clip finished, or there was nothing to play. Always raised after `Started`, including when a handler throws. | Follow-up work on the live page. Layout is unlocked. |

A handler that throws is logged to debug output and skipped. The flight continues, and `Ended` is still raised.

A busy flight and a one-page `PopAsync` do not enter this sequence, so they raise nothing.

`HeroTransitionEventArgs`:

| Member | Meaning |
|---|---|
| `IsPushTransition()` | This flight is a push. |
| `IsPopTransition()` | This flight is a pop. |
| `Page` | The destination page on push. The page being revealed on pop. |
| `Transition` | The `HeroTransition` that was played. |
| `Tags` | `Transition.Tags`. |
| `Progress` | 0–1 along the clip, in the flight easing. 0 at `Started`, 1 at `Ended`. |
| `At(Action<double> callback)` | Invokes `callback` with `Progress` immediately, then on each later tick of this flight. |

```csharp
void OnInFlight(object? sender, HeroTransitionEventArgs e)
{
    if (!e.IsPushTransition())
        return;

    e.At(t =>
    {
        if (t >= 0.7)
            SetState(s => s.ShowChrome = true);
    });
}
```

Filter on direction and `Tags`. The events are app-wide. Every mounted subscriber hears every flight.

`Progress` uses the easing of the clip that is playing: `e.Transition.Easing` on push, `e.Transition.PopEasing` on pop. `e.Transition.Duration` stays the push length during a pop. The playing length on the way back is `e.Transition.PopDuration`. `Progress` is monotonic. `NaN` and infinities are ignored. A value less than or equal to the current progress is ignored. Listeners are copied before they run, and a listener that throws is logged and skipped.

Subscribe from `Started` or `InFlight`. `At` on `Ended` only sees the final `1`, because the clip has already finished. `At(1)` can still run while the layout lock is held. Work that needs the unlocked page belongs in `Ended`.

## What a flight does

```
push                                         pop
snapshot source heroes                       snapshot destination heroes
hold the source frame                        hold the destination frame
push the destination, no platform slide      pop the destination, no platform slide
invert destination onto the source frames    invert source onto the destination frames
  plus Rotate / Translate                      plus the negated extras
InFlight, hold lifts                         InFlight, hold lifts
play the destination to rest                play the source to rest
```

The library animates the frame.

Before the clip, ancestor layouts are unclipped and the flying view is raised, so a hero inside a `CollectionView` can grow past the cell. Clips and z-order are restored when the flight ends. The flying view itself keeps its own mask, so a `BoxView` corner radius stays round.

Heroes inside a virtualized `CollectionView` are measured in window space. Cell `Bounds` are often `(0, 0)` and are not the on-screen rect.

From `InFlight` through the release before `Ended`, the library:

- Reverts size, margin, alignment, and visibility changes on the flying heroes.
- Defers unregistration of those heroes, so a re-render cannot drop them mid-flight.
- Keeps writing the transforms the clip owns. Setting `Translation` or `Scale` on a flying hero in a handler does not stick.

Non-hero chrome is not locked.

## Platform

| Platform | What the host does |
|---|---|
| iOS, Mac Catalyst | Disables the interactive edge-swipe on the navigation controller. That gesture would pop with the platform slide during the drag. Back runs through `PopAsync`, which plays the full reverse. |
| Android | Intercepts system back and predictive back, then calls `PopAsync`. On the root page, back still leaves the app. |

Hide the navigation bar on pages that fly. A custom in-page bar is ordinary chrome and can take part in the fade.

Use a MauiReactor `NavigationPage` for morphing pairs. The host is that navigation page. Shell is a different stack.

## Samples

`samples/Sample` is a MauiReactor gallery of these flights.

## Building

```bash
dotnet test tests/MauiHero.Tests/MauiHero.Tests.csproj -c Release -f net10.0
```

## License

MIT. See [LICENSE](LICENSE).
