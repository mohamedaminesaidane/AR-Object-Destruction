# AR Object Destruction — Unity AR Project

An Android AR playground built with Unity's AR Foundation and the XR Interaction Toolkit. Point your phone at a real-world surface, build a scene out of placeable primitives (cubes, planes, spheres, and more), then blow it all up with a grenade and rack up points for how far you send everything flying.

![App Screenshot](screenshot.png)

## How It Works

1. **Place objects** — Use the in-app placement bar to drop shapes (rectangles, planes, and other primitives) onto detected real-world surfaces via your phone's camera.
2. **Build a scene** — Arrange, move, and scale the placed objects using the built-in transform gizmos (move / rotate / scale).
3. **Throw a grenade** — Shoot a grenade at your creation.
4. **Watch it explode** — On impact, the grenade detonates with a scalable explosion radius and force, launching nearby objects and playing VFX/audio.
5. **Score points** — Objects tagged as trackable award points based on how far they're displaced by the blast, weighted per-object. Your running score is shown on screen.
6. **Tune the chaos** — An in-game slider adjusts the explosion multiplier (radius, force, and VFX scale) in real time, and a reset button restores the scene to its starting state.

## Key Features

- **AR placement system** — Place, select, and transform objects on real-world surfaces detected by the device camera (Android only).
- **Interactive gizmos** — Move/rotate/scale tools for adjusting placed objects before detonation.
- **Physics-based grenade system** — Explosion force and radius scale dynamically with a user-controlled multiplier.
- **Scoring system** — Tracks per-object displacement after an explosion and tallies a live score.
- **UI-driven game loop** — Start, Shoot, and Reset buttons control game state; a slider adjusts explosion intensity.
- **Object reset & respawn** — Rigidbody positions/rotations reset cleanly between rounds.

## Tech Stack

- **Engine:** Unity (URP)
- **AR:** AR Foundation / ARCore (Android)
- **Interaction:** Unity XR Interaction Toolkit, custom AR placement bar & gizmo system
- **UI:** Unity UI + TextMeshPro
- **Scripting:** C#

## Requirements

- Unity 6000.3.5f1 (or compatible)
- Android build support module installed via Unity Hub
- ARCore-compatible Android device for testing/deployment

## Getting Started

1. Clone the repository.
2. Open the project in Unity Hub with a matching editor version.
3. Switch the build platform to **Android** (`File > Build Settings`).
4. Connect an ARCore-compatible Android device.
5. Build and run.

## Project Structure Highlights

| Area | Description |
|---|---|
| `ARMagicBar/` | AR placement bar, gizmo tools, and transform logic for placing/manipulating objects |
| `Scripts/Grenade.cs` | Explosion logic — radius, force, VFX, and audio |
| `Scripts/ScoreManager.cs` | Tracks and displays the player's score |
| `Scripts/TrackableObject.cs` | Marks objects as scorable and measures displacement |
| `Scripts/UIButtonHandler.cs` | Wires up Start/Shoot/Reset buttons and the explosion multiplier slider |
| `Scripts/ShootBallLogic.cs` | Handles projectile/ball spawning and firing |
| `Scripts/ResetRbPositionOfObject.cs` | Resets Rigidbody transforms on demand |

## Roadmap Ideas

- iOS (ARKit) support
- Multiple grenade/weapon types
- Persistent high scores
- Multiplayer scene sharing

## License

Add your preferred license here (e.g., MIT).
