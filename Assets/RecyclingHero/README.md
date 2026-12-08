# Recycling Hero

**Theme 5: Circular Economy** — a 3D educational game that teaches waste segregation,
recycling, and sustainable consumption.

## How to Run (5 minutes)

1. Open this project in **Unity 6.3 (6000.3.24f1)** and let it import.
2. Wait for scripts to compile (check the Console for errors — there should be none).
3. In the top menu bar, click **Tools → Recycling Hero → Build Main Menu**.
4. Click **Tools → Recycling Hero → Build Game Scene**.
5. Click **Tools → Recycling Hero → Add Both Scenes To Build Settings**.
6. Open **File → Build Settings** and confirm `MainMenu` is first and `RecyclingHero` second.
7. Open **Assets/Scenes/MainMenu.unity** in the Project window.
8. Press **Play** (▶). The menu appears. Click **Start Game**.

No assets, models, or audio files are needed — everything is generated procedurally.

## Controls

| Key / Mouse | Action |
|---|---|
| W A S D | Move |
| Mouse | Look around (third-person camera) |
| E | Pick up / drop waste |
| Esc | Pause |

## Gameplay

- Four bins, each accepts one waste type:
  - **Blue** = Plastic · **Orange** = Paper · **Green** = Glass · **Brown** = Organic
- Collect a piece of waste (walk up + press **E**), carry it to the matching bin, press **E** again to drop it.
- **Correct bin:** +100 points. **Wrong bin:** -25 points and the bin flashes red.
- Recycle **all 12 pieces** before the **3:00 timer** runs out to win.
- If time runs out with waste left, it's game over — restart and try again.

## Educational Focus

Players learn waste segregation (the 4 Philippine/standard categories), the
difference between recycling and contamination, and that correct sorting is what
makes recycling actually work — the core idea of the **Circular Economy**.

## Scenes

| Scene | Purpose |
|---|---|
| `Assets/Scenes/MainMenu.unity` | Title screen, instructions, start/quit |
| `Assets/Scenes/RecyclingHero.unity` | The playable game |

## Files

| File | Role |
|---|---|
| `Scripts/WasteType.cs` | Enum of the 4 waste categories |
| `Scripts/WasteItem.cs` | Collectible waste (bobs + spins) |
| `Scripts/RecyclingBin.cs` | Accepts one type, flashes red on wrong |
| `Scripts/PlayerController.cs` | WASD + mouse third-person movement |
| `Scripts/GameManager.cs` | Score, timer, pickup/drop, win/lose |
| `Scripts/UIManager.cs` | HUD, toast, pause, end screen |
| `Scripts/AudioManager.cs` | Procedural sound effects (no assets) |
| `Scripts/SceneLoader.cs` | Menu scene loading |
| `Editor/RecyclingHeroSceneBuilder.cs` | One-click game scene generator |
| `Editor/MainMenuSceneBuilder.cs` | One-click menu scene generator |

## Requirements Checklist (from the assignment)

- ✅ 3D game environment (ground, bins, waste, player)
- ✅ Functional gameplay and interactive elements (pickup/drop, scoring, timer)
- ✅ User interface (Main Menu, Instructions, HUD, Pause Menu, End screen)
- ✅ Audio and sound effects (procedural tones)
- ✅ Game objectives, challenges (recycle all waste before time runs out)
- ✅ Victory / game-over conditions
