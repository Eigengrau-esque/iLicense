# Game Flow

iLicense follows the real Philippine licensing sequence. This document walks through the player journey and shows how each in-game step maps to what an actual applicant does.

> The in-game LTMS portal and LTO office are simplified simulations. Fees and procedures follow public LTO materials but are condensed for gameplay. The game is a supplementary learning tool, not an official LTO platform.

---

## 1. Journey at a glance

```mermaid
flowchart TD
    A["Opening cutscene<br/>and controls tutorial"] --> B["Talk to parents<br/>starter budget"]
    B --> C["Visit the LTO<br/>learn the requirements"]
    C --> D["Gather requirements<br/>in any order"]

    subgraph REQ["Student Permit requirements"]
        D1["PSA Birth Certificate"]
        D2["Valid ID"]
        D3["Parental Consent<br/>under 18 only"]
        D4["LTMS account"]
        D5["Theoretical Driving<br/>Course certificate"]
        D6["Medical Certificate"]
    end

    D --> D1 & D2 & D3 & D4 & D5 & D6
    D1 & D2 & D3 & D4 & D5 & D6 --> E["Return to the LTO<br/>claim Student Permit"]

    E --> F{"Age path"}
    F -->|"16 years old"| G["Student Permit ending"]
    F -->|"17 and above"| H["Waiting period:<br/>Practical Driving Course<br/>and Study Hub"]

    H --> I["Permit matures<br/>cutscene"]
    I --> J["Non-Professional License<br/>application"]
    J --> K["Written exam"]
    K --> L["Practical driving exam"]
    L --> M["License processing<br/>and issuance"]
    M --> N["Ending cutscene"]
```

---

## 2. How the game maps to the real process

| In-game step | Real-world equivalent | Notes |
|---|---|---|
| Collect PSA Birth Certificate and Valid ID | Prepare identity documents | Retrieved from the home filing cabinet or City Hall and Barangay Hall |
| Parental Consent popup | Parent or guardian consent for applicants under 18 | Only appears for minors, and only after the player has asked the LTO |
| LTMS kiosk registration | Create an LTMS portal account | Includes a simulated email verification code |
| Theoretical Driving Course | Mandatory TDC before the Student Permit | Lessons and a final assessment, then a certificate |
| Medical exam | Medical Certificate from an accredited clinic | Vision acuity and color plate tests |
| LTO inquiry and Student Permit counter | Student Permit application at the LTO | Document check, biometrics, fee payment, permit release |
| Practical Driving Course | PDC from an accredited driving school | Choose vehicle and transmission, then training drives |
| Study Hub | Self-review during the waiting period | Stands in for the real 31-day wait the game cannot simulate in real time |
| Non-Professional License application | NPDL application | Requires a matured permit and all documents |
| Written and practical exams | LTO theoretical exam and driving test | Mistake tracking with pass or fail rules |
| License issuance | Final processing and release | Multi-step processing sequence ending in the license popup |

---

## 3. Stage by stage

### Opening
The game starts on the player's birthday at home. A short cutscene introduces why licensing matters, then a guided tutorial teaches movement, camera, sprint, jump, and settings one control at a time. The player's parents give them a starter budget, and the Money HUD is revealed.

### Visit the LTO
The player leaves home into the town and visits the LTO reception. Only after this inquiry does the game start guiding the player toward the requirements. This prevents players from knowing what to collect before being told, the same as in real life.

### Gather requirements
The six Student Permit requirements can be completed in **any order**. The Objective HUD shows a live checklist, and the minimap draws a dotted path to the active destination.

| Requirement | Where it happens |
|---|---|
| LTMS account | Internet Cafe kiosk (small cafe fee) |
| Theoretical Driving Course | Driving School classroom, then a final assessment |
| Medical Certificate | Medical Clinic, with a vision exam and a fee |
| PSA Birth Certificate | City Hall or Barangay Hall |
| Valid ID | City Hall or Barangay Hall |
| Parental Consent (under 18) | Home, after the LTO inquiry |

Each building checks the player's progress before offering anything. A locked building explains what is missing, and a completed one does not offer the same document twice.

### Claim the Student Permit
With every requirement met, the player returns to the LTO. The officer verifies the documents, runs through biometrics, collects the fee, and releases the permit.

### Branching by age
- **16 years old:** the legal route ends at the Student Permit. The player receives a dedicated ending cutscene.
- **17 and above:** the journey continues toward the Non-Professional License.

### Waiting period
The real process requires a Student Permit to be at least 31 days old before the license application. In the game, this is represented by two activities:

1. **Practical Driving Course:** choose motorcycle or car, then manual or automatic, pay the fee, and complete the training drive.
2. **Study Hub:** pay a small fee at the Internet Cafe, then study modules with quizzes. Completing the first module counts toward permit maturity.

When both requirements are met, in either order, a cutscene announces that the permit has matured.

### Non-Professional License
The player returns to the LTO and applies. The flow has three parts:

1. **Eligibility check:** LTMS account, Valid ID, Medical Certificate, PDC certificate, matured permit, and parental consent where applicable.
2. **Written exam:** a quiz with a retry on failure.
3. **Practical exam:** the player drives the vehicle they trained on, with mistake tracking. Passing returns them to the LTO.

### License issuance
A multi-window processing sequence, similar to a real LTO release line, ends with the license popup showing the player's details, DL code, issue date, and expiry. An ending cutscene closes the journey.

---

## 4. Budget and fees

The player starts with an allowance from their parents. Every fee is deducted automatically and shown on the Money HUD with a short flash, so players see what the process costs.

| Expense | Where it is paid |
|---|---|
| LTMS cafe fee | Internet Cafe |
| Theoretical Driving Course | Driving School |
| Medical examination | Medical Clinic |
| Student Permit fee | LTO |
| Study Hub access | Internet Cafe |
| Practical Driving Course | Driving School, priced by vehicle and transmission |
| Non-Professional License fee | LTO |

Amounts are configurable in code and were chosen to follow public LTO fee figures and the project's own budget guide.

---

## 5. Mistakes are part of the design

- A failed quiz or exam never blocks the player permanently. The player can retry.
- The practical exam explains each infraction, such as running a red light or exceeding a speed limit, so errors teach the rule behind them.
- Quiz and exam feedback is designed to connect the mistake to the real traffic law or LTO requirement.

---

## 6. Save and resume

Progress saves automatically at milestones, such as collecting a document or finishing a stage. A resume screen summarizes the player's last location and progress when they log back in. Because all data is stored locally first, the journey continues the same way offline.
