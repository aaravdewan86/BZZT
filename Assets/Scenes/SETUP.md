# Sprint1_Prototype Scene — Manual Setup

Create in Unity Editor (File > New Scene, save as `Sprint1_Prototype.unity` in this folder):

1. Empty GameObject named exactly `VolumeInputManager` (name is load-bearing — see comment in `VolumeInputManager.cs`) with the `VolumeInputManager` component attached.
2. Empty GameObject named `HapticMetronome` with the `HapticMetronomePrototype` component attached.
3. Switch build platform to Android (Player Settings: Min API Level 26, target the custom `BzztPlayerActivity` per `Assets/Plugins/Android/AndroidManifest.xml`).
4. Build & deploy to a physical device — see plan's Verification section.
