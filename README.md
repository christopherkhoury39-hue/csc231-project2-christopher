# EMBERLINE: THE LAST BEACON
### CSC231 — Project 2: 2D Platformer MVP (Level 1)

**Status:** Source project and auto-generated Unity scene included. **Not yet opened, compiled, or playtested in Unity Editor.**

![Original Level 1 visual concept](Docs/Concept_Preview.png)

## Pitch / character

**Kip** is a curious miniature lantern automaton assembled by an abandoned skyway workshop. A dying star left his city in permanent twilight. Guided by his glowing battery core and a long red scarf, Kip sets off to collect scattered Light Sparks and reignite the Last Beacon. He has no weapons; his useful trick is a **double jump / aerial boost** powered by light.

Visual design: original 32 × 48 pixel-art Kip; metallic brass lantern-head, expressive cyan eyes, charcoal metal joints and a red trailing scarf. Animations: idle ×4, run ×6, jump ×2, fall ×2, hurt ×3. Additional original pixel-art sprites cover terrain, thorns, sentinels, light sparks, checkpoint, beacon, decorative lamps, and parallax layers. Every sprite is created from scratch with `generate_art.py`, not from a lecture Knight or a commercial pack.

## Open in Unity (read this first)

1. Install **Unity Hub** and **Unity 6** (the project version hint is `6000.0.38f1`; an installed compatible Unity 6 editor can upgrade it). Add **Windows Build Support** in Hub if you plan to build an EXE.
2. Unzip the project. In Unity Hub choose **Add project from disk** and select the folder containing `Assets`, `Packages`, and `ProjectSettings` — do **not** select `Assets` alone.
3. Allow package and art imports to finish. The project uses Unity's **Input System** and **uGUI** packages, resolved by Unity Package Manager.
4. On first import, the editor script should automatically create **`Assets/Scenes/Level1.unity`**, an editable scene with tile sprites, colliders, character, enemies, and pickups. If it doesn't, click **Emberline > 1. Create or Rebuild Level 1** (wait for imports to finish). This menu will *overwrite* the existing Level1 scene, so don't use it after manually editing that scene unless you want a reset.
5. Optionally run **Emberline > 3. Validate Level 1 Scene** to check for missing objects, then open `Assets/Scenes/Level1.unity` and hit **Play**. The game opens on the title screen. The level itself is visible in the Scene view in edit mode.
6. If necessary, go to **Edit > Project Settings > Player > Active Input Handling** and choose **Both** (or **Input System Package (New)**), then restart Unity. Do not choose legacy-only unless you deliberately remove the new package.
7. Play at a **16:9 Game view**, e.g. 1600 × 900 or 1920 × 1080.

> **Limitation:** No Unity Editor or Windows build pipeline was installed in the environment where this source project was authored, so an actual compiled `.exe` and hands-on gameplay verification are **not** claimed. Complete a Unity Editor playtest and fix any version-specific import issues before submitting.

## Controls

| Action | Keyboard | Gamepad |
|---|---|---|
| Move | A / D or ← / → | Left stick |
| Jump | Space / W / ↑ | South face button (A/Cross) |
| **Aerial boost** | Press jump **again while airborne** | Press jump again |
| Short hop | Release jump early | Release jump early |
| Pause / resume | Esc or P | Start button |
| Menu interaction | Mouse | Supported by Unity's UI Input System |

## Level breakdown (editable in `Assets/Scripts/LevelBuilder.cs`)

- **0–30 world units:** movement, simple jump, first non-moving thorns. Safe introduction.
- **34–62:** second wave, raised path, stronger visual cue to use jump twice.
- **62–68:** longer gap makes the aerial boost relevant.
- **68–100:** patrolling sentinels + light-spark routes.
- **104–135:** respite and **checkpoint near x=118**, elevated platforms and additional thorns.
- **141–205:** escalating combinations of gaps, thorns, moving sentinels, and higher pickups.
- **211–239:** finale; the **Last Beacon at x=234** triggers the victory screen.
- **40 Light Sparks** are scattered along safe and higher-risk optional routes. Picking them up increases the HUD counter; they are optional, so a player is never locked out of completing the stage for missing one.

Goal: reach the beacon. Pit falls, hazards, and enemies drain energy and respawn Kip at the latest checkpoint. Three total hits lead to Game Over. Death/respawn, game over, and victory can all be demonstrated for the required recording.

**First-time completion target: 2–5 minutes.** The target must be confirmed through testing: adjust movement speed, hazard placements, or level width to meet it. The base course is intentionally compact and traversal time will vary by player skill.

## Assignment requirement checklist

| Requirement | Implementation |
|---|---|
| Original protagonist/backstory | Kip, original lantern automaton |
| Idle/run/jump/fall/hurt | `PlayerVisuals.cs`, 17 hero sprite frames |
| Signature move | Aerial boost (double jump) in `PlayerController.cs` |
| Two hazard types | Stationary thorns + moving sentinels (also pits) |
| Collectible + counter | 40 Light Sparks and HUD |
| Checkpoint | `Checkpoint.cs` stores a safe respawn coordinate |
| Level Complete | `GoalBeacon.cs`, victory UI |
| Title / HUD / pause / win / game over | `GameUI.cs` |
| Pause: resume / restart / quit | Menu buttons in `GameUI.cs` |
| SFX: jump / land / collect / hurt / win | Procedural audio in `AudioManager.cs` |
| Original music + mute | Generated looping melody and a mute button in Pause |
| Three or more effects | Landing dust, boost burst, collectible particles, hit flash, camera shake |
| Depth and consistent art | Three parallax layers + matching pixel-art assets |
| Windows standalone build | Editor menu **Emberline > 2. Build Windows Standalone** |
| README + playtest notes | This file + `Docs/Playtest_Notes_TEMPLATE.md` |
| GitHub daily commits | **Not done automatically**; instructions below |
| 1–2 minute demonstration video | **Record separately** (as requested) |

## Standalone Windows build

1. In Unity, open **File > Build Profiles** and ensure the **Windows** platform is selected and installed.
2. Select **Emberline > 2. Build Windows Standalone** or build manually using the included `Level1` scene.
3. Unity writes `Builds/Windows/Emberline.exe` plus its associated data and libraries. **ZIP the entire `Builds/Windows` folder**. Do not submit only the `.exe`, and do not expect a standalone build to run without its data folder.
4. Test the ZIP by extracting it on another Windows computer, then launch the EXE without opening Unity. Check input, audio, pause/resume, deaths, checkpoint, finish, and restart.

The Unity *source project* and the *Windows standalone build* are separate deliverables. `Builds/` is excluded from Git using `.gitignore`, so upload the zipped standalone separately.

## Scripts and design architecture

- `GameDirector.cs`: game state, lives, level timer, checkpoint position, UI state, win/loss, reset.
- `LevelBuilder.cs`: stage geometry, floor gaps, platform placements, hazards, item locations, and win goal.
- `PlayerController.cs`: responsive movement, coyote time, jump buffering, short-hop, double-jump, damage, respawn.
- `PlayerVisuals.cs`: frame-based state animation and hurt flash.
- `GameInput.cs`: Unity Input System keyboard/gamepad abstraction.
- `Hazard.cs`, `Collectible.cs`, `Checkpoint.cs`, `GoalBeacon.cs`: trigger-based interactions.
- `GameUI.cs`: UI hierarchy, title, pause, HUD, win/game-over screens, mute button.
- `CameraFollow.cs` + `ParallaxBackground.cs`: follow camera and depth.
- `VFXController.cs`: particle-style debris/auras and camera shake.
- `AudioManager.cs`: original self-generated SFX and music, no outside dependencies.
- `Assets/Editor/EmberlineProjectSetup.cs`: **editor-only** scene generation and Windows build menu.
- `Assets/Editor/PixelSpriteImporter.cs`: pixel sharpness, consistent 32 pixels/world unit.

## GitHub — create your own history as you develop

Repository name required by class: **`csc231-project2-<yourname>`**. Replace `<yourname>` with your actual name/handle and create the repository through GitHub. If private, invite **`firaseljerdy`** under **Settings > Collaborators**.

```bash
git init
git branch -M main
git add Assets Packages ProjectSettings README.md Docs .gitignore generate_art.py
git commit -m "Initialize Emberline Unity project and original art"
git remote add origin https://github.com/YOUR-USERNAME/csc231-project2-YOURNAME.git
git push -u origin main
```

**Important:** A ZIP by itself is not a GitHub commit history. You must personally create **genuine commits and pushes throughout the next two weeks**, after each new or modified function; do not fabricate backdated commits. Start with the initial import, then separate authentic improvements into commits such as `Implement buffered jump and aerial boost`, `Add checkpoint and hazard respawns`, `Create UI pause and win screens`, `Tune sentinel patrols after playtest`, and `Polish procedural audio and camera shake`. For a requirement that specifically expects coding activity across multiple days, the instructor may want to see modifications rather than a single project import, so schedule real changes and improvements after receiving this starter project.

## Credits / tools

- Engine: Unity 6, 2D Physics, Input System and uGUI.
- Design and programming: original starter implementation prepared for the CSC231 student project.
- Pixel art and level art: original procedural designs in `generate_art.py`, editable by the student.
- Music and SFX: entirely original, synthesized at runtime in `AudioManager.cs`.
- External assets: **none**. No commercial sprites, songs, or borrowed character art.

Use the starter responsibly: read, test, and modify the scripts so you can fully explain the movement, collision, state transitions, and checkpoint system during check-ins and demo.
