# LuaLander CodeMonkey

A 2D lunar landing game built in Unity 6, based on Code Monkey's lander tutorial and expanded with custom terrain, scoring, and thruster visuals.

## Controls

| Key | Action |
| --- | --- |
| W | Thrust |
| A | Rotate left |
| D | Rotate right |

## Gameplay

Launch from the pad and land upright on a landing pad at a safe speed. The ship must climb above the last contact point by the configured Launch Height before landings count. Landing on terrain, tilting too far, or hitting a pad too fast counts as a crash. Landing scores combine uprightness and impact speed, then apply the pad's score multiplier.

## Project features

- Physics-based thrust and rotation using Unity's 2D Rigidbody.
- A sculpted lunar landscape with custom rock textures and terrain edges.
- Launchpad prefabs with score multipliers.
- Floating, pulsing TextMesh Pro multiplier labels.
- Thruster particles controlled by flight events.

## Opening the project

Open the project in Unity 6000.7.1f1 and load `Assets/Scenes/SampleScene.unity`. Press Play to fly.

Flight and landing settings are editable on the Lander component in the Inspector. Each LandingPad component has a score multiplier. The LanderVisuals component holds references to the three thruster particle systems.

## Main scripts

| Script | Purpose |
| --- | --- |
| `Lander.cs` | Flight controls, collision checks, and landing score calculation |
| `LandingPad.cs` | Pad score multiplier |
| `LanderVisuals.cs` | Thruster particle emissions |
| `ScoreTextAnimation.cs` | Floating and pulsing score labels |

## Credits

Based on Code Monkey's lunar lander tutorial.
