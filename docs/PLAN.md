# Reactor.Hero plan

Shared-element page transitions for MauiReactor.

Reactor.Hero is an independent library. It is a port of the shared-element flights in Reactor.Animate. The public package and namespace is `Reactor.Hero`. The MAUI class library project is `MauiHero`. Flights are built with `HeroTransition`. `Hero.PushAsync` plays one.

## Scope

`Hero`, `HeroTransition`, `HeroTag`, `HeroHost`, and `.Hero(tag)`. A flight is a FLIP: the incoming view is laid out at rest, moved and scaled onto the outgoing frame, then played back to rest. Page flights are 400 ms and `Easing.CubicOut`.

This library does not reference another Reactor package.

## Publish

Version is `0.1.0-alpha.1`. Do not tag until a nuget.org Trusted Publishing policy exists for this repo:

- owner `olaboutcode`
- repository `olaboutcode/reactor-hero`
- workflow file `release.yml`
- package id `Reactor.Hero`

`release.yml` packs on a `v*` tag and pushes to nuget.org and GitHub Packages. There is no GitLab mirror.
