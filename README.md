# Orbitfolio for PICO

A Unity spatial portfolio explorer for the PICO Space Program (Unity track):
holdings become orbiting bodies around a portfolio core — body size is
portfolio weight, orbit ring is asset class, and color switches between
risk (blue → amber → red) and day return (green/red). A flat table hides
concentration; in space, a heavy high-risk position is visibly a big red
body on a wide orbit.

A WebXR/Three.js prototype of the same idea lives at
[aaravjj2/orbitfolio](https://github.com/aaravjj2/orbitfolio). This repo is
the PICO build.

## What is built now

- Procedural Unity scene (`OrbitfolioBootstrap`): portfolio core, one orbit
  ring per asset class, and a labeled body per holding, built at startup so
  the project runs from an empty scene.
- Portfolio model (`Holding`, `SamplePortfolio`) with synthetic sample
  holdings — no real positions, prices, accounts, or investment advice.
- Risk/return color scale (`RiskColorScale`), pause/resume orbits, and
  selection by mouse click on desktop or right-controller trigger ray in XR.
- HUD (`PortfolioHud`) with color-mode and motion controls, the selected
  holding's weight/risk/return, and an honest XR runtime status line
  (`PicoRuntimeStatus`) that reports the loaded XR device and controller
  count instead of assuming a headset is present.
- PICO Unity Integration SDK referenced in `Packages/manifest.json`
  (`com.unity.xr.picoxr`, from the official
  [Pico-Developer/PICO-Unity-Integration-SDK](https://github.com/Pico-Developer/PICO-Unity-Integration-SDK)
  repository) alongside Unity XR Management.

## Setup

See [docs/SETUP_PICO.md](docs/SETUP_PICO.md) for the editor, XR Plug-in
Management, and Android build steps.

## Status

Started December 2026 for the PICO Space Program. The C# scene code is
complete for the first prototype, but it has not yet been opened in the
Unity editor, built to an APK, or run on a PICO headset/emulator — those
verification steps are next, and this README will be updated with what they
show. Sample data only; not financial advice.

## Next steps

- Verify in Unity 2022.3 LTS, configure the PICO loader, build and install
  an APK on a PICO device or the official emulator, and record demo footage.
- Load user-supplied holdings from CSV instead of the sample data.
- World-space HUD panel and controller laser pointer for headset selection.
- Scenario mode: shock one asset class and watch bodies resize/recolor.
