# Source Highlights

Five original C# scripts from iLicense, selected to show how the game's core systems are designed. They are written by the project team for this capstone.

> These files are excerpts, not a buildable project. They depend on other scripts, scenes, and assets in the full Unity project, which is not published here because it contains licensed third-party assets. Read them for design and structure, not to run them.

---

## The scripts

| Script | What it does | Read it for |
|---|---|---|
| [`QuestManager.cs`](QuestManager.cs) | Persistent singleton that decides what the player should do next. Evaluates a priority-ordered, non-linear requirements checklist for both licensing phases, and updates the objective text, minimap marker, and path line from one refresh call. Also answers whether a building should be locked, already complete, or available. | State machine design, gate states, keeping several UI systems in sync from one source |
| [`HintManager.cs`](HintManager.cs) | Two-layer hint system: a persistent quest hint and a transient room hint. Setup runs in `Awake()` to avoid a script execution-order race, and room hints are cleared on scene load. | Singleton lifecycle, execution order, avoiding stale UI state |
| [`UIModalStateManager.cs`](UIModalStateManager.cs) | Tracks when dialogue or a full panel is open, and coordinates the cursor, joystick canvas, settings button, and HUD visibility in one place. | Centralized input and UI coordination, mobile versus editor differences |
| [`CanvasSortOrderEnforcer.cs`](CanvasSortOrderEnforcer.cs) | Applies explicit sort orders to named canvases at runtime, so overlapping UI cannot end up tied and cause unstable input. | Small, focused guard against a hard-to-reproduce bug class |
| [`TouchClaimRegistry.cs`](TouchClaimRegistry.cs) | Lets one script claim a touch so two scripts cannot react to the same finger, with a timeout that releases claims that were never closed. | Defensive design for mobile touch input |

---

## Related notes

The reasoning behind these designs, including the bugs that led to them, is written up in [`docs/ENGINEERING_NOTES.md`](../docs/ENGINEERING_NOTES.md). The wider system design is in [`docs/ARCHITECTURE.md`](../docs/ARCHITECTURE.md).

Third-party scripts, such as Unity Starter Assets and vehicle controller packages, are intentionally excluded.
