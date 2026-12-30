# LuaLander CodeMonkey

A 2D lunar lander game built in Unity 6 (6000.7.1f1), following Code Monkey's lander tutorial and extended with my own changes.

## Controls

| Key | Action |
| --- | --- |
| W | Thrust |
| A | Rotate left |
| D | Rotate right |

## How it works

- **Lander.cs** handles thrust, rotation, and landing checks.
  - Thrust is applied with `AddForce` along the ship's up direction.
  - Rotation uses `AddTorque`, so turning follows the physics.
  - On collision, the script checks the landing angle and impact speed. It logs one of: crash (too steep), crash (too fast), smooth as butter, or soft landing.
- **Terrain and launchpad** use colliders so the lander can land and crash on them.
- **Background** uses a recolored rock texture set to repeat.

## Tuning

These values are set in the Inspector or at the top of `Lander.cs`:

- `force`: thrust strength (default 700)
- `turnSpeed`: rotation speed (default 100)
- `softLandingMagnitude`: the speed above which a landing is a crash (default 4)
- `butterLandingMagnitude`: the speed below which a landing is smooth (default 1)
- `minDotVector`: how upright the ship must be to land safely (default 0.90)

## Requirements

- Unity 6 (6000.7.1f1 or newer)
- Input System package

## Credits

- Tutorial: Code Monkey
- Art: [add the source or credit for your sprites]

## Status

Work in progress. Planned: [add next steps, such as fuel, levels, or a score].
