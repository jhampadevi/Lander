# LuaLander CodeMonkey

A 2D lunar landing game built in Unity 6, based on Code Monkey's lander tutorial and expanded with custom terrain, scoring, and thruster visuals.

## Controls

| Platform | Control | Action |
| --- | --- | --- |
| PC | W | Thrust |
| PC | A | Rotate left |
| PC | D | Rotate right |
| Android | THRUST button | Thrust |
| Android | LEFT button | Rotate left |
| Android | RIGHT button | Rotate right |

Touch buttons appear at runtime on mobile devices. They use the same Input System keyboard controls as the PC version.

## Gameplay

Launch from the pad and land upright on a landing pad at a safe speed. The ship must climb above the last contact point by the configured Launch Height before landings count. Landing on terrain, tilting too far, or hitting a pad too fast counts as a crash. Landing scores combine uprightness and impact speed, then apply the pad's score multiplier.

## Project features

- Physics-based thrust and rotation using Unity's 2D Rigidbody.
- A sculpted lunar landscape with custom rock textures and terrain edges.
- Launchpad prefabs with score multipliers.
- Floating, pulsing TextMesh Pro multiplier labels.
- Thruster particles controlled by flight events.
- Fuel pickups restore fuel and shrink away with a short collection animation.
- A fuel bar displays the lander's current fuel.
- Thruster, crash, landing, and fuel pickup sound effects.
- Runtime touch controls for Android.

## Opening the project

Open the project in Unity 6000.7.1f1 and load `Assets/Scenes/SampleScene.unity`. Press Play to fly.

Flight and landing settings are editable on the Lander component in the Inspector. Each LandingPad component has a score multiplier. The LanderVisuals component holds references to the three thruster particle systems.

## Main scripts

| Script | Purpose |
| --- | --- |
| `Lander.cs` | Flight controls, collision checks, and landing score calculation |
| `FuelPickup.cs` | Fuel collection and pickup animation |
| `FuelBarUI.cs` | Fuel bar display |
| `LanderAudio.cs` | Thruster, crash, landing, and pickup sounds |
| `LandingPad.cs` | Pad score multiplier |
| `LanderVisuals.cs` | Thruster particle emissions |
| `MobileLanderControls.cs` | Android touch buttons for thrust and steering |
| `ScoreTextAnimation.cs` | Floating and pulsing score labels |

## Android build

The repository includes the Android touch controls but does not include a prebuilt APK. To build one, use **File > Build Profiles** in Unity and select Android. Android Build Support, OpenJDK, and Android SDK & NDK Tools must be installed for the same Unity Editor version used to open this project.

## Credits

Based on Code Monkey's lunar lander tutorial.
