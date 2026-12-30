# LuaLander CodeMonkey

A 2D lunar lander game built in Unity 6 (6000.7.1f1), following Code Monkey's lander tutorial and extended with my own changes.

## Controls

| Key | Action |
| --- | --- |
| W | Thrust |
| A | Rotate left |
| D | Rotate right |

## How it works

- **Lander.cs** handles thrust, rotation, launch detection, and landing checks.
  - Thrust is applied with `AddForce` along the ship's up direction.
  - Rotation uses `AddTorque`, so turning follows the physics.
  - **Launch detection:** the ship must climb `Launch Height` above the last surface it touched. Hops from the pad that don't reach that height don't count, so spamming W on the pad gives no score.
  - **Landing checks:** after launch, each landing on the launchpad is checked for angle and impact speed. The script logs one of: crash (too steep), crash (too fast), smooth as butter, or soft landing.
  - **Scoring:** a landing that passes the checks gets an angle score and a speed score, each out of 100.
- **Launchpad** uses `LandingPad.cs` to mark the pad. Landings on anything without that component count as terrain crashes.
- **Terrain and launchpad** use colliders so the lander can land and crash on them.
- **Background** uses a recolored rock texture set to repeat.

## Tuning

Values in the Inspector (on the Lander component):

- `Launch Height`: how far the ship must climb above the last contact before landings count (default 3)

Values at the top of `Lander.cs`:

- `force`: thrust strength (default 700)
- `turnSpeed`: rotation speed (default 100)

Values inside `OnCollisionEnter2D` in `Lander.cs`:

- `softLandingMagnitude`: the speed above which a landing is a crash (default 4)
- `butterLandingMagnitude`: the speed below which a landing is smooth (default 1)
- `minDotVector`: how upright the ship must be to land safely (default 0.90)

## Requirements

- Unity 6 (6000.7.1f1 or newer)
- Input System package

## Credits

- Tutorial: Code Monkey
- Art: lander and rock sprites recolored from the original images used in this project

## Status

Work in progress. Planned: fuel, levels, and a scoring system.
