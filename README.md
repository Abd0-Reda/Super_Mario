# Super Mario Inspired — 2D Platformer (HT-Engine / OpenGL)

A classic 2D platformer game built from scratch in **C#** on top of **HT-Engine** (OpenGL / OpenTK), applying clean Object-Oriented Programming (OOP), custom AABB collision detection, and 2D geometric transformations (`Translation`, `Rotation`, `Scaling`, and `Reflection`).

## Key Features
- **5 Progressive Levels & Dynamic Themes:** Distinct visual atmospheres for every stage (Sunny Day, Sunset, Starry Night, Golden Desert, and Twilight Castle) selectable directly from the in-game **Level Select** menu (`1`–`5` or mouse click).
- **Enemy Variety & Final Boss Fight:** Features ground patrollers, spikes, sine-wave **Flying Enemies**, and a multi-HP **Level 5 Boss** that jumps and fires projectiles before unlocking the victory flag.
- **Interactive World Mechanics:** Horizontal moving platforms, **Vertical & Diagonal Elevators**, mystery **`?` Question Blocks** (granting bonus coins or extra lives), and a 1.5-second post-damage invulnerability window with blinking feedback.
- **Custom OpenGL HUD & UX:** In-game heart icons, 7-segment score counter, persistent **High Score** tracking (`highscore.txt`), in-game Pause (`P`/`Esc`), instant Level Restart (`R`), and Audio Mute toggle (`M`).
- **Embedded Audio System:** Background music loop and sound effects (`jump`, `coin`, `die`) packaged directly into the executable via `Embedded Resources` and `WMPLib`.

## Controls
| Key | Action |
| :--- | :--- |
| `A` / `D` or `Left` / `Right` | Move Left / Right |
| `W` / `Space` / `Up` | Jump & Hit `?` Blocks |
| `1` – `5` or Mouse Click | Select Level (on Level Select screen) |
| `L` | Open Level Select Menu |
| `P` / `Esc` | Pause / Resume |
| `R` | Restart Current Level |
| `M` | Mute / Unmute Audio |

## Tech Stack
- **Language:** C# (.NET Framework)
- **Graphics & Engine:** OpenGL, OpenTK, HT-Engine
- **Audio:** Windows Media Player COM (`WMPLib`) with Embedded Resources
