# PICO setup for Orbitfolio

Target: Unity 2022.3 LTS, Android build for PICO devices, PICO Unity
Integration SDK (`com.unity.xr.picoxr`) via Unity XR Management.

## Editor setup

1. Open this folder in Unity Hub with Unity 2022.3 LTS. The Package Manager
   resolves `Packages/manifest.json`, including the PICO Unity Integration
   SDK from the official Pico-Developer GitHub repository. If the git
   dependency fails to resolve, download the SDK from the PICO developer
   site and import it from disk instead, keeping the package name
   `com.unity.xr.picoxr`.
2. Switch the build platform to Android (File → Build Settings).
3. In Project Settings → XR Plug-in Management, enable the PICO loader for
   Android and Initialize XR on Startup.
4. Create or open an empty scene and press Play. `OrbitfolioBootstrap`
   builds the scene procedurally; on desktop you should see the orbiting
   sample portfolio and a HUD reporting that no XR device is active.

## Device build

1. Configure Player Settings for Android: IL2CPP, ARM64, minimum API level
   per the PICO SDK requirements, and a signing keystore (never commit the
   keystore; it is gitignored).
2. Build an APK and install it on a PICO device or the official PICO
   emulator with `adb install`.
3. In the headset, the HUD status line should report the loaded XR device
   and controller count. Point the right controller at a body and pull the
   trigger to select it.

## Verification checklist (not yet done)

- [ ] Project opens in Unity 2022.3 LTS with no compile errors.
- [ ] PICO loader enabled; desktop Play mode shows the sample portfolio.
- [ ] APK builds and installs on a PICO device or official emulator.
- [ ] Controller selection and HUD verified in-headset.
- [ ] Demo footage recorded running on the PICO platform or emulator.
