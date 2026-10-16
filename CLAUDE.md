# BZZT — Stealth Haptic Rhythm Game

## Project Overview
Infinite rhythm game played on a pitch-black screen (`#000000`) with haptics and the hardware volume buttons. Built for discreet play: no visuals or sound needed during a run.

- **Platforms:** Android and iOS. Unity 6000.2.14f1, C#.
- **Baseline device:** modern flagship haptic drivers (linear actuators, Taptic Engine).
- **Testing:** haptics and volume-key interception don't work in the Editor. Test on a physical device.

## Gameplay
- **Inputs:** Volume Up = short pulse. Volume Down = long pulse. Each press gives an immediate haptic echo.
- **Metronome:** a faint background tick on a fixed beat grid marks the tempo and means "game active".
- **Round:** the game plays the sequence, one pulse every 2 beats. The player then echoes it exactly.
  - A full match gives +1 score, +3 BPM and one new random pulse, then a 4-beat breather before the next playback.
  - The first pulse of every run is always `StrongShort`. Only pulses added later are random.
  - Any mismatch is Game Over. The player phase has **no time limit**.
- **Difficulty:** BPM starts at 100, rises 3 per round, and is capped at 160. Sequences grow by one pulse per round.
- **Game Over:** the metronome stops, then a 500 ms buzz plays after a short delay. Any volume button restarts.

## State Machine (`SequenceManager.State`)
`Idle → Countdown → Playback → Player → (Playback …) → GameOver → Countdown …`

- **Idle** is the launch state. It is silent, and no run starts on load.
- Any volume press in Idle or GameOver is **consumed, not scored**. It calls `StartMetronome()` and `StartRun()`.
- **Countdown** waits 3 full beats on the metronome grid. The wait begins after any input echo has finished (`SilentUntil`), so the count-in ticks are clean. Playback then starts on the 4th beat.
- **Player:** input is checked against the sequence.

## Architecture
Each concern has its own script. Prefer editing these over adding new ones.

| Script | Namespace | Role |
|---|---|---|
| `Assets/Scripts/Input/VolumeInputManager.cs` | `BZZT.Input` | Singleton. Raises `OnLightPulse` and `OnHeavyPulse`. It receives native events via `UnitySendMessage`, so the GameObject **must be named `VolumeInputManager`**. It has an arrow-key fallback in the Editor. |
| `Assets/Scripts/Haptics/HapticMetronomePrototype.cs` | `BZZT.Haptics` | Beat grid, metronome, and all vibration output. |
| `Assets/Scripts/Game/SequenceManager.cs` | `BZZT.Game` | State machine, sequence generation, scoring and BPM scaling. |
| `Assets/Scripts/UI/UIManager.cs` | `BZZT.UI` | IMGUI menu, game-over screen, score peek, PlayerPrefs. |
| `AndroidPlugin/` | Kotlin | `BzztPlayerActivity` extends `UnityPlayerActivity` and intercepts volume keys. It suppresses the OS volume UI. |

Inside `BZZT.*` namespaces, `Input` resolves to the `BZZT.Input` namespace. Use `UnityEngine.Input` fully qualified.

### Beat grid and timing
- All timing uses `Time.unscaledTime`.
- `SetBpm` rebases `_gridOrigin` at `_nextBeat`, so tempo changes stay phase-continuous.
- `NextBeatTime(t)` returns the next grid beat at or after `t`. Playback and Countdown schedule against it.
- The metronome loop idles while `!_metronomeOn`. `StartMetronome()` resets the grid origin to now.

## Haptic Tuning Rules
| Effect | Duration | Amplitude |
|---|---|---|
| Metronome tick | 20 ms | 45 (background noise only) |
| `StrongShort` | 80 ms | 255 |
| `StrongLong` | 220 ms | 255 |
| Game Over | 500 ms | 180 |

- Uses `VibrationEffect.createOneShot` through `AndroidJavaObject`. A new `vibrate` call **replaces** the current one.
- Any manual haptic mutes metronome ticks for `Max(0.15 s, durationMs/1000 + 0.05 s)`. This is tracked in `_metronomeMutedUntil` and exposed as `SilentUntil`. It stops ticks cutting off pulses or echoes.
- `MaxBpm = 160` gives a 375 ms beat, so a 220 ms long pulse always finishes before the next beat slot.
- Keep the metronome tick subtle. Raise the strong pulses before raising the tick.

## UI (IMGUI / `OnGUI`)
The project has no uGUI or TextMeshPro package (`Packages/manifest.json`). UI is deliberately IMGUI: `OnGUI` and `GUIStyle`. Don't add packages for it.

- **Background:** the camera is forced to `SolidColor` black in `Start`. All text is white (`#FFFFFF`).
- **Font sizes are fixed pixel constants:** Title 80, Scores 45, Prompt 35, Button 35, Handbook 30.
- **Idle:** "BZZT" title, HIGH and LAST scores, a pulsing "Press any volume button to start", and a Handbook button. The button replaces the menu with the word-wrapped `HandbookText` and toggles back.
- **Countdown, Playback and Player:** nothing is drawn (pure black).
- **Score peek:** a tap during active play shows SCORE and HIGH for 2 s, then fades over 0.5 s. `UnityEngine.Input.GetMouseButtonDown(0)` also handles touch.
- **GameOver:** SCORE, the score, HIGH, and a pulsing "Press any button to retry".
- **Persistence:** PlayerPrefs keys `HighScore` and `LastRunScore`. They are saved on entering GameOver.
- Input handling is the old Input Manager (`activeInputHandler: 0`).

## Working Conventions
- Keep code concise and modular. No boilerplate, speculative abstractions, unused scaffolding or third-party dependencies.
- No comments unless they explain non-obvious native-interop or haptic-timing behavior.
- Prefer editing existing scripts over creating new ones.
- Keep token use in code and responses low.

## Android Build Notes
- **Plugin:** `AndroidPlugin/` uses AGP 8.2.2 and Gradle 8.2, with `compileOnly` on `libs/classes.jar` and `libs/unity-activity.jar`. Kotlin param, call and receiver assertions are disabled.
- **Manifest:** `Assets/Plugins/Android/AndroidManifest.xml` includes the `VIBRATE` permission. The Activity entry is used (`androidApplicationEntry: 1`).
- **Gradle JDK:** point `.idea/gradle.xml` `gradleJvm` at Unity's bundled OpenJDK 17.
- **Build:** run Build > Make Module 'AndroidPlugin' to get `AndroidPlugin/build/outputs/aar/bzzt-volumeplugin.aar`, then copy it into `Assets/Plugins/Android/` (see `AndroidPlugin/README.md`).
- **Scene edits:** `Assets/Scenes/Sprint1_Prototype.unity` and its `.meta` files were hand-edited. Close the Unity Editor or reload the project before building so they aren't overwritten.
- **Test device:** it has Dual Messenger and Secure Folder, which explains the duplicate app icon.

## Status
- **Sprints 1–3 code:** written, but **not yet compiled or run on a device**.
- **Next:**
  1. Rebuild the AAR and copy it into `Assets/Plugins/Android/`.
  2. Build the APK.
  3. Test on the physical device: volume interception, haptic feel and timing, countdown, and the UI.
- **Not implemented:** shrinking input windows. The player phase intentionally has no timeout.
