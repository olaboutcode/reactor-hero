# Reactor.Hero

Reactor.Hero is an independent library for shared-element page transitions in MauiReactor. It is a port of the shared-element flights in Reactor.Animate. The public package and namespace are `Reactor.Hero`. The class library project is `src/MauiHero`. Flights are built with `HeroTransition`.

`docs/PLAN.md` is the scope and publish plan. `README.md` is the public API. XML comments on public members are part of that API. `llms.txt` is the agent index. It links these docs and does not restate them.

This library does not reference another Reactor package.

## Scope

`Hero` is the static push and pop API. `HeroTag` is the anchor, rotation, and translation for one tag. `HeroTransition` is the flight. `HeroHost()` wraps the root page. `.Hero(tag)` tags a node.

Lottie and Rive play authored files. They are not a model for this API.

## Layout

- `src/MauiHero` is the library. Public types live in `Reactor.Hero`. Implementation details live in `Reactor.Hero.Internals`.
- `tests/MauiHero.Tests` is xUnit. `InternalsVisibleTo` lets tests reach internal members.
- `samples/Sample` is the MauiReactor gallery.
- `Directory.Packages.props` holds package versions. `global.json` pins the SDK.

## Build

Test the library on `net10.0`. That is the CI gate.

```bash
dotnet test tests/MauiHero.Tests/MauiHero.Tests.csproj -c Release -f net10.0 --nologo
```

Build the sample the same way when a gallery page changes.

```bash
dotnet build samples/Sample/Sample.csproj -c Release -f net10.0 --nologo
```

The sample is a MAUI app. A successful `net10.0` build does not mean the page was exercised on a device.

Warnings fail the library and the test project. The sample is still expected to build with no warnings.

- MA0051: keep methods at or under 100 lines.
- CA1822: a helper that does not use instance state is `static`.
- CA1859: return the concrete type, such as `HeroHost`, rather than `VisualNode`.
- `Color.WithAlpha` takes a `float`. Write `0.35f`.
- `GestureStatus` is in `Microsoft.Maui`. The name `MauiControls.GestureStatus` does not exist.

## Flight model

`HeroTransition` is immutable. It stores tags and timing. It does not store views. `Hero.PushAsync` plays it. A new field has to be threaded through the constructor and `Merge`.

The factory receives an empty flight: 400 ms, `Easing.CubicOut`, no tags, chrome fade on. `HeroTag` defaults to anchor `(0, 0)`. Pop negates `Rotate` and `Translate`.

`.Hero(tag)` wraps the node. The first visual child flies. Put gesture handlers on the control, then call `.Hero`. A missing match is skipped. Tags compare as ordinal strings.

`HeroHost()` once, around the root. Push and pop before the host has mounted throw. Navigation is a MauiReactor `NavigationPage`. Shell is a different stack.

A push that starts while a flight is running returns the current page. `PopAsync` returns immediately when a flight is running or the stack has one page. Those paths raise no events.

`Started` runs when the page is laid out and the hold frame still covers the window. `InFlight` runs once, when the hold is gone and the clip is on screen. `Ended` runs when the clip finishes, including when a handler throws. The same handler instance is stored once. `At` follows `Progress`. It does not run a new flight.

From `InFlight` until the release before `Ended`, size, margin, alignment, and visibility changes on a flying hero are reverted. Unregister waits. The clip keeps writing the transforms it owns.

Measure a `CollectionView` cell at tap time. Do not hold the cell for the return flight. Cell `Bounds` are often `(0, 0)`.

Hide the system navigation bar on pages that fly. The host disables the iOS interactive edge-swipe and routes Android back through `PopAsync`. Do not set `UIScrollView.PanGestureRecognizer.ShouldBegin`. That overwrites MAUI's delegate.

Tests that step time use `new MotionClock(manual: true)` and `Tick`. Do not sleep. A headless `Border.Measure` returns 0 without a handler.

## Samples

A gallery page shows a flight the library already has. Do not add a library API so that one sample can be written. Each example on a long page has its own control, and that control resets the example before it runs.

## Docs

Update every doc the change affects in the same change.

- Public behavior: `README.md` and the XML comments on the public members.
- Scope or publish rules: `docs/PLAN.md`.
- Agent workflow or build rules: `AGENTS.md`.
- Agent index: `llms.txt`. Keep it a link list.

Leave a doc describing the behavior that the code now has. A sample-only change updates the README samples paragraph when that paragraph lists the page.

## New features

A new feature follows this order. Wait for the user before each confirmation step.

1. Open a GitHub issue that says what the feature does and how it fits the existing API.
2. Create a branch for that issue.
3. Switch to the branch.
4. Do the work on that branch. Include tests and the doc updates from [Docs](#docs).
5. On confirmation, commit with a message that says what changed and why.
6. On confirmation, push the branch.
7. On confirmation, fast-forward `main`, push `main`, comment on the issue, close it as completed, and delete the branch locally and on origin.

Do not commit, push, merge, or close the issue before that confirmation. Leave the issue open while the branch is unmerged. Read the issue before editing. The open issues are the backlog.
