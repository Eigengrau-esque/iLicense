# iLicense

**An offline-first 3D Android learning game that walks players through the Philippine LTO driver's license process, from Student Permit to Non-Professional Driver's License.**

![Unity](https://img.shields.io/badge/Unity-6-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![Android](https://img.shields.io/badge/Android-8.0%2B-3DDC84?logo=android&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-offline--first-003B57?logo=sqlite&logoColor=white)
![Firebase](https://img.shields.io/badge/Firebase-sync-FFCA28?logo=firebase&logoColor=black)

<p align="center">
  <a href="https://youtu.be/6nkJ9uId-vk">
    <img src="https://img.youtube.com/vi/6nkJ9uId-vk/hqdefault.jpg" alt="Watch the iLicense trailer on YouTube" width="85%">
  </a>
  <br>
  <b><a href="https://youtu.be/6nkJ9uId-vk">Watch the trailer</a></b>
</p>

> **Internal codename:** Game_Gulong
> **Status:** Capstone project, Southern Luzon State University – Lucban (BindTech Automotive Technology)

---

## Why iLicense exists

In the Philippines, getting a driver's license means following a structured process: a Student Permit first, then a Non-Professional Driver's License. Most preparation still relies on lectures, scattered PDF reviewers, and static materials. These help learners memorize rules, but they rarely let learners practice the *process* or apply rules in context.

iLicense turns that process into a playable experience. Players collect real documents, create an account on a simulated LTMS portal, take the Theoretical Driving Course, pass a medical exam, apply for a Student Permit, train in the Practical Driving Course, and sit the written and practical exams. Each step follows the real LTO sequence.

It is built to work **fully offline**, so learners with unreliable internet can still use it.

> **Disclaimer:** iLicense is a supplementary learning tool. It is not an official LTO platform, does not connect to the real LTMS, and does not replace the official Theoretical or Practical Driving Course or the LTO examinations.

---

## Screenshots

| | |
|---|---|
| ![Splash](docs/images/01-splash.jpg) **Splash and loading** | ![Main menu](docs/images/02-main-menu.jpg) **Main menu** |
| ![Auth](docs/images/03-auth-panel.jpg) **Login and signup** | ![NPC interaction](docs/images/04-npc-interaction.jpg) **NPC dialogue and story guidance** |
| ![Overworld](docs/images/05-overworld.jpg) **Overworld exploration** | ![Quiz](docs/images/06-quiz.png) **Quiz checkpoints with feedback** |
| ![Module](docs/images/07-interactive-module.png) **Interactive learning module** | ![Medical exam](docs/images/08-medical-exam.png) **Medical exam (vision tests)** |
| ![Motorcycle](docs/images/09-motorcycle.png) **Practical driving: motorcycle** | ![Car](docs/images/10-car.png) **Practical driving: car** |

<p align="center">
  <img src="docs/images/11-license-issued.png" alt="Non-Professional Driver's License issued" width="70%"><br>
  <b>The end goal: a Non-Professional Driver's License</b>
</p>

---

## Features

**Real licensing flow**
- Linear milestone progression that mirrors the LTO process, with each step unlocked by completing the previous one
- Document collection (PSA Birth Certificate, Valid ID, Parental Consent for applicants under 18)
- Simulated LTMS account registration with email verification
- Student Permit and Non-Professional License applications, with a built-in 31-day maturity requirement represented through a Study Hub and Practical Driving Course

**Learning content**
- Theoretical Driving Course with five interactive lesson modules and a final assessment
- Study Hub with five modules and quizzes, grounded in LTO reference materials
- Quiz checkpoints with immediate feedback and retry
- Medical exam with Snellen visual acuity and Ishihara color plate tests

**Practical driving**
- Practical Driving Course for motorcycle and passenger car, manual and automatic
- Formal practical exam with mistake tracking and pass or fail rules
- Pre-drive safety actions such as seatbelt and helmet

**Game systems**
- Smartphone-style HUD: objective tracker with requirements checklist, money tracker, and minimap with a dotted path to the active destination
- Budget system: every fee (TDC, medical, PDC, LTO fees) is deducted from a starter allowance
- Context-aware hints driven by the player's current progress
- Document popups, certificates, and ending cutscenes
- Settings for volume, sensitivity, subtitles, dialogue speed, and hints

**Offline-first data**
- All progress stored locally in SQLite
- Per-player data and gameplay telemetry queued on the device and pushed to Firebase whenever a connection is available, including while the game is running

**Instructor dashboard**
- A web dashboard for instructors to monitor student progress, performance, and engagement in real time: [ilicense.web.app](https://ilicense.web.app/)
- Access is limited to authorized instructor accounts. It is not a public demo, and no student data or credentials appear in this repository
- Account management controls, including revoking access
- Data is keyed per student account, with security rules so each player can only write their own records

---

## Tech stack

| Area | Technology |
|---|---|
| Engine | Unity 6 |
| Language | C# |
| Platform | Android 8.0+ (2 GB RAM minimum) |
| Local storage | SQLite (sqlite-net) |
| Cloud sync | Firebase Authentication and Realtime Database |
| Instructor dashboard | Web app hosted on Firebase Hosting |
| Dialogue | Yarn Spinner |
| Camera | Cinemachine |
| UI | Unity UI (uGUI) with TextMeshPro |
| 3D assets | Blender and licensed asset packs |

---

## Architecture at a glance

```
            +--------------------------+
            |  Unity game (Android)    |
            |  gameplay, UI, quests    |
            +------------+-------------+
                         |
              reads / writes (always)
                         |
            +------------v-------------+
            |  SQLite (on device)      |   works with no internet
            +------------+-------------+
                         |
              syncs when online
                         |
            +------------v-------------+
            |  Firebase (per student)  |
            +------------+-------------+
                         |
            +------------v-------------+
            |  Instructor dashboard    |   web, real time
            +--------------------------+
```

More detail is in [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md).

---

## Engineering highlights

A few of the problems solved while building this project. Details are in [`docs/ENGINEERING_NOTES.md`](docs/ENGINEERING_NOTES.md).

- **Central quest state machine.** `QuestManager` evaluates a non-linear checklist against persisted player flags and drives the objective text, minimap marker, and path line from a single `RefreshQuest()` call. This replaced scattered per-scene objective calls that had caused regressions.
- **Two-tier hint system.** `HintManager` separates a persistent quest hint from transient room hints, so a leftover message from one scene can no longer overwrite important state in the next.
- **Modal-aware input.** `UIModalStateManager` coordinates the cursor, joysticks, and HUD visibility across dialogue, panels, and settings, including a mobile-only input gap that Editor testing could not reproduce.
- **Ground-truth debugging.** An invisible, fully transparent dialogue object kept swallowing taps. The cause was found with a temporary `EventSystem.RaycastAll()` probe logged over `adb logcat` on a real device, not by guessing.
- **Mobile touch workaround.** `StandaloneInputModule` failed to fire `OnDrag` on the test device, so sliders and scroll views use a small touch-polling layer that compiles only for Android and iOS.
- **Persistence hardening.** Fixed a class of bugs where state leaked between accounts, including static fields and stale `PlayerPrefs` values, by resetting all in-memory fields before every account bind.

---

## Project status

| Area | State |
|---|---|
| Student Permit path (documents, LTMS, TDC, medical, permit) | Built |
| Study Hub, Practical Driving Course, maturity cutscene | Built |
| Non-Professional License (written exam, practical exam, issuance) | Built |
| Ending cutscenes | Built |
| Instructor web dashboard and cloud sync | Built |
| Pilot testing at SLSU–Lucban | Part of the study |

---

## Availability

iLicense is a university capstone project that is being turned over to Southern Luzon State University. For that reason, the game is **not distributed publicly**. During the pilot evaluation, it was installed directly on Android 8.0+ devices as an APK by the research team.

This repository documents the design, architecture, and engineering behind the game. For a demonstration, reach out through my GitHub profile.

---

## Repository contents

This is a **showcase repository**. The full Unity project is not published here because it contains licensed third-party assets and project configuration.

```
iLicense/
├── README.md
├── docs/
│   ├── images/              screenshots
│   ├── ARCHITECTURE.md      system design and data flow
│   ├── GAME_FLOW.md         the player journey, mapped to the LTO process
│   └── ENGINEERING_NOTES.md problems solved and patterns used
└── src-highlights/          selected original C# scripts
```

---

## Team

Southern Luzon State University – Lucban, College of Industrial Technology

- **Adrian B. Almacen**
- **John Felix A. Sante**
- **James Ryan U. Villamor**

**Adviser:** Reynaldo V. Danganan, MIT
**Co-Adviser:** Giles A. Dela Rosa, LPT
**Client and subject matter expert:** Prof. John Michael Fulguerinas, BindTech Automotive Technology program

---

## Credits and notes

- Licensing content is based on Land Transportation Office public learning materials and was verified by the BindTech Automotive Technology program's professor, who served as the project client.
- Third-party 3D assets and packages remain the property of their respective authors and are not redistributed in this repository.

Developed as a capstone project at Southern Luzon State University – Lucban. All rights reserved. Ownership and reuse of the project are subject to university policy, and the contents of this repository may not be reused without permission.
