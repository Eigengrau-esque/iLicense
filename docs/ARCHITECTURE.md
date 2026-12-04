# Architecture

This document explains how iLicense is structured: how data moves, how scenes are organized, and which systems coordinate gameplay. It is written for reviewers who want to see the engineering behind the game.

---

## 1. Design goals

| Goal | How it shaped the design |
|---|---|
| Works fully offline | SQLite is the primary store. The game never waits on the network. |
| Mirrors the real LTO process | Progress is driven by documents and certificates, not abstract levels. |
| Runs on mid-range Android | Lightweight scenes, a single low quality tier, and pre-built assets. |
| Easy to extend | Content lives in data assets, and shared UI is built once as a prefab. |

---

## 2. System overview

```mermaid
flowchart TD
    subgraph Device["Android device"]
        UI["UI layer<br/>HUDs, panels, popups"]
        Logic["Game logic<br/>managers per scene"]
        State["PlayerProfile<br/>in-memory player state"]
        DB[("SQLite<br/>local database")]
    end
    Cloud[("Firebase<br/>per-student data")]
    Dash["Instructor dashboard<br/>web app"]

    UI --> Logic
    Logic --> State
    State <-->|save and load| DB
    DB -.->|sync when online| Cloud
    Cloud --> Dash
```

Gameplay reads and writes only the local layer. Cloud sync runs in the background whenever a connection is available, including during play, and never blocks the game.

---

## 3. Data layer

### Local storage (SQLite)

All progress lives in a local database accessed through a single `DatabaseManager`. The main records are:

| Record | Purpose |
|---|---|
| `PlayerRecord` | Account and progression flags, budget, current objective, fee status |
| `DocumentRecord` | Which documents the player has collected, with issue and expiry dates |
| `TDCModuleProgressRecord` | Slide progress and completion for each Theoretical Driving Course module |
| `StudyHubModuleProgressRecord` | Slide progress and completion for each Study Hub module |
| `StageSixActivityRecord` | Activities completed during the waiting period |

New columns are added to existing records as features grow, and the database library creates them on the next table creation call, so no manual migration step is needed.

### Player state (`PlayerProfile`)

`PlayerProfile` is the single in-memory source of truth for the active player. Other systems read flags such as `docStudentPermit` or `hasInquiredLTO` from it instead of keeping their own copies.

Three rules keep it reliable:

1. Every persisted field follows the same three-step pattern: declare, load in `BindToPlayerRecord()`, save in `PersistSessionToDatabase()`.
2. `BindToPlayerRecord()` first calls `ResetAllFieldsInMemory()`, so one account's progress can never leak into the next login.
3. Completion events are exposed as C# events, such as `OnBudgetChanged`, so the UI reacts without polling.

### Cloud sync (Firebase)

Firebase handles account authentication and stores per-student data for instructor monitoring. SQLite is always written first, so the game behaves the same with or without a connection.

- **Keyed by account.** Cloud records are stored under each student's Firebase user ID, for example a profile record and a telemetry stream per student.
- **Telemetry outbox.** Gameplay events are written to a local queue table. Each event carries a unique key, so a retry after a dropped connection never creates a duplicate.
- **Background push.** When the device is online, queued events and profile updates are pushed while the game runs. When it is offline, they wait in the queue.
- **Ownership rules.** Database security rules let a student write only to their own records. Administrative flags, such as disabling an account, can be set only by an administrator.
- **Clean installs.** Android backup is disabled, so a fresh install cannot restore a stale local database.

### Instructor dashboard

A web dashboard reads the synced data so instructors can monitor performance without touching the mobile app. It provides real-time student progress and telemetry analytics, and account management such as revoking access. It is a separate web application and does not modify game content.

---

## 4. Scene structure

The game is split into focused scenes. A player moves between them through a shared transition screen.

| Scene | Role |
|---|---|
| `MainMenu` | Splash, login and signup, settings, resume |
| `Stage1_Home` | Opening cutscene, tutorial, family dialogue |
| `DocCollection` | Overworld town with building entrances and the minimap |
| `Stage1_InternetCafe` | LTMS kiosk and Study Hub |
| `DrivingSchool` | TDC classroom and PDC enrollment |
| `MedicalClinic` | Medical examination |
| `BuildingRoom` | City Hall and Barangay Hall document pickup |
| `LTOOffice_SP` | Student Permit inquiry and application |
| `Stage5_NPDL` | Non-Professional License application and processing |
| `Stage5_Drive_Car` / `Stage5_Drive_Motorcycle` | Practical driving, shared by training and the formal exam |

A mode flag (`isTrainingMode`) lets the same driving scenes serve both the Practical Driving Course and the formal exam, which avoids maintaining duplicate vehicle and road setups.

---

## 5. Core systems

### Quest and objective flow

`QuestManager` is a persistent singleton that decides what the player should do next. It evaluates a priority-ordered, non-linear checklist against `PlayerProfile` flags and updates three things from one `RefreshQuest()` call:

- the objective text on the Objective HUD
- the active minimap marker
- the dotted minimap path line

Requirements can be completed in any order, matching how real applicants gather documents.

### Gate states

Before a building offers a document or exam, it asks `QuestManager.GetGateState()` for one of three results: **Locked**, **AlreadyComplete**, or **Available**. This prevents out-of-order access and stops completed items from being offered twice.

### Hints

`HintManager` uses two layers. A persistent **quest hint** reflects overall progress, and a transient **room hint** reflects what to do in the current location. The room hint wins when present and is cleared on scene load, so a stale message cannot carry into the next scene.

### UI and input coordination

- `UIModalStateManager` tracks when dialogue or a full panel is open. It hides joysticks and the settings button, and unlocks the cursor, in one place.
- `Universal_Game_UI` is a single shared prefab holding the HUD, settings, and hints. It is deployed across every gameplay scene, so a fix made once applies everywhere.
- `CanvasSortOrderEnforcer` gives every canvas an explicit sort order to avoid input conflicts between overlapping canvases.

### Dialogue

Story and NPC conversations use Yarn Spinner. Game systems call into dialogue through custom commands, and dialogue pushes results back by updating `PlayerProfile` through manager methods.

### Content as data

Lessons and quizzes are defined as ScriptableObjects (`LessonDataSO`, `QuizDataSO`). Adding or editing content does not require touching gameplay code.

---

## 6. Offline-first behavior

1. The player acts in the game.
2. `PlayerProfile` updates in memory and writes to SQLite.
3. Telemetry events are added to the local outbox queue.
4. If a connection exists, queued data is pushed to Firebase in the background and appears on the instructor dashboard.
5. If not, the game continues normally and the queue is sent later.

A save toast and a resume screen confirm saved progress to the player.

---

## 7. Known limitations

- The game does not connect to the real LTMS or any government system.
- Player position is not saved within a scene. Each scene uses a default spawn point, which avoids spawning inside geometry after level changes.
- A full migration to Unity's Input System is planned. Touch dragging currently relies on a targeted workaround for sliders and scroll views.
