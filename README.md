# MathNerd — A Mario-style Platformer for People Who Fear Fractions

> "A noble attempt. Tragically wrong, but noble."

## What is this?

A side-scrolling platformer in the spirit of Mario Bros, built with **Godot 4** and **C#**.
You play as a 🤓 nerd who must survive Mathland by solving math problems.
Fail and the nerd suffers. Succeed and the nerd... still suffers, but slightly less.

## Math Categories

| Category | Description |
|---|---|
| Easy | Addition, subtraction, multiplication (1–12) |
| Negative | Operations with negative numbers |
| Fractions | Same-denominator fraction addition |
| Powers | Simple exponents (2^3, 3^2, 10^2, etc.) |
| Algebra | Solve for x: ax + b = c |

## Controls

| Key | Action |
|---|---|
| A / Left Arrow | Move left |
| D / Right Arrow | Move right |
| W / Space / Up Arrow | Jump |

## Gameplay

- **Question Blocks** (gold `?` blocks) — walk into them to get a math challenge.
  Correct answer = 100 points. Wrong answer = the block mocks you for 3 seconds.
- **Enemies** — stomp them from above to trigger a math duel.
  Correct answer = enemy defeated + 200 points.
  Wrong answer = you lose a life and get knocked back with dignity-destroying force.
- **3 lives** — lose them all and it's game over. The game restarts automatically.
- **3 attempts** per question before the popup closes and consequences ensue.

## Setup in Godot 4

1. Open Godot 4, click **Import** and select `project.godot`.
2. Wait for the project and C# solution to load.
3. In the editor, go to **Project → Project Settings → AutoLoad** and verify
   `GameManager` points to `res://scripts/GameManager.cs`.
4. Press **F5** (or the Play button) to run.

### If scenes appear empty

The level is built entirely in code via `Level.cs`. The scene file is minimal on purpose.
All platforms, enemies, question blocks, player and UI are spawned in `_Ready()`.

### Adjusting the SDK version

If you see a build error about `Godot.NET.Sdk`, open `MathNerd.csproj` and change
`4.2.2` to match the exact Godot version you have installed.

## Project Structure

```
math-nerd/
├── project.godot            — Godot project config + input map + autoload
├── MathNerd.csproj         — .NET project file
├── scripts/
│   ├── MathQuestion.cs      — Question data class + answer checking (fractions, algebra)
│   ├── MathChallengeManager.cs — Question bank + funny quips
│   ├── GameManager.cs       — AutoLoad singleton: lives, score, challenge dispatch
│   ├── Player.cs            — CharacterBody2D: movement, stomp detection, death
│   ├── Enemy.cs             — Patrolling enemy that challenges you when stomped
│   ├── QuestionBlock.cs     — Area2D "?" block that triggers challenges
│   ├── MathPopup.cs         — Overlay UI: shows question, checks answer, shows quips
│   ├── HUD.cs               — Lives + score display + rotating taunts
│   └── Level.cs             — Procedurally builds platforms, enemies, blocks, UI
└── scenes/
    ├── Level.tscn           — Root scene (minimal, Level.cs does the work)
    ├── Player.tscn          — CharacterBody2D with capsule collision + emoji label
    ├── Enemy.tscn           — CharacterBody2D with name label
    ├── QuestionBlock.tscn   — Area2D gold block
    ├── MathPopup.tscn       — Full-screen overlay CanvasLayer
    └── HUD.tscn             — CanvasLayer with lives/score/taunts
```

## Extending the Game

- **Add more questions**: edit `MathChallengeManager.cs` — each `Generate*Question()` method
  returns a `MathQuestion`. Add more variety or increase number ranges.
- **Add categories**: add a value to the `MathCategory` enum, add a case in `GenerateQuestion()`.
- **Add levels**: create a new `LevelN.tscn` and change `run/main_scene` in `project.godot`,
  or implement a level selector scene.
- **Add sprites**: replace the `ColorRect` + emoji `Label` nodes in each `.tscn` with
  `AnimatedSprite2D` nodes pointing to your sprite sheets.
