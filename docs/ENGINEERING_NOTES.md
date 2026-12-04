# Engineering Notes

A selection of real problems solved while building iLicense. Each entry follows the same format: what happened, why, how it was fixed, and what it taught the team. They show how issues were investigated, not only what was changed.

---

## 1. An invisible object swallowing taps

**Symptom.** Some buttons in the LTO scenes did not register taps, even in the Editor. Buttons elsewhere on the same panel worked fine.

**Investigation.** Checking each button's parent chain found nothing. A temporary script called `EventSystem.RaycastAll()` on every click and logged every object hit, in priority order. The first result for the broken region was a dialogue canvas background, not the button.

**Cause.** The dialogue presenter faded in and out using a `CanvasGroup`. Alpha and Interactable were off while hidden, but **Blocks Raycasts** is a separate flag and was still on. An invisible object was absorbing every click inside its bounds.

**Fix.** Turned off Blocks Raycasts on that `CanvasGroup`, and later turned off Raycast Target on its background image.

**Lesson.** A blocker does not have to be a parent. It can be a spatially overlapping sibling from a different system. Ground-truth diagnostics beat further guessing, and the probe script was removed after use.

---

## 2. A hint system that only worked after toggling Settings

**Symptom.** Hints often did not appear until the player opened and closed Settings.

**Cause.** A script execution-order race. `HintManager` set its UI up in `Start()`. Another script could call into it from its own `Start()` first, get a correct result, and then have `HintManager`'s later `Start()` hide it again.

**Fix.** Moved all setup into `Awake()`, which Unity completes for every object before any `Start()` runs.

A related bug was a second, unwired `HintManager` on another object that won the singleton race and silently ignored every call.

**Lesson.** Do UI and singleton setup in `Awake()`. Search for duplicate component instances whenever a singleton behaves oddly.

---

## 3. A manager that never initialized

**Symptom.** A welcome-back overlay never appeared, with no errors.

**Cause.** The controller script sat on a GameObject that started inactive. Unity does not run `Awake()` on components of inactive objects, so the singleton instance stayed null.

**Fix.** Moved the script onto an always-active manager object and left only the visual panel inactive.

**Lesson.** Controllers should never live on the object they show and hide.

---

## 4. A blank objective HUD after resuming

**Symptom.** Players who resumed directly inside a building saw an empty objective HUD until they visited the overworld.

**Cause.** The persistent `QuestManager` only existed in the overworld scene. A login that resumed into another scene skipped that scene, so the singleton was never created.

**Fix.** Moved `QuestManager` to the main menu, which every boot path loads first.

**Considered and rejected.** Auto-creating the manager on demand. It would have no Inspector-configured data, which turns a visible blank HUD into a quietly wrong quest state, a worse failure.

**Lesson.** A `DontDestroyOnLoad` singleton only exists if some guaranteed scene creates it.

---

## 5. Progress leaking between accounts

**Symptom.** After finishing the game, a new account showed the old account's progress.

**Cause.** Loading a player's record only overwrote fields that had saved values, so anything else kept the previous account's in-memory data. Static variables and shared `PlayerPrefs` keys leaked the same way.

**Fix.** `BindToPlayerRecord()` now calls `ResetAllFieldsInMemory()` first, and leaking static fields were moved into real persisted profile fields.

**Lesson.** When migrating a static field, search for every reference, not only the obvious one.

---

## 6. Scenes that loaded themselves

**Symptom.** After a driving exam round trip, a scene sometimes reloaded itself in a loop.

**Cause.** A stale `returnScene` value in `PlayerPrefs` from an earlier visit.

**Fix.** Reset the value when entering each scene that depends on it, and route each exam path to the right return scene explicitly.

**Lesson.** Any persisted value needs a clear owner and a clear scope: permanent per account, or scoped to one session.

---

## 7. Touch drag not firing on a real device

**Symptom.** Sliders and scroll views did not drag on Android, though they worked with a mouse.

**Investigation.** `adb logcat` showed a pointer-down followed immediately by pointer-up with zero drag events, across several controls. Drag threshold, canvas mode, and element size were ruled out with evidence.

**Cause.** The legacy input module did not reliably deliver drag events on the test device.

**Fix.** A small touch-polling layer for the affected sliders and scroll views, compiled only for mobile builds, plus a claim registry so two scripts cannot react to the same finger.

**Decision.** Switching the whole project's input system was deferred. Weeks of prior input work depended on current behavior, so the migration is planned on its own branch with device testing.

**Lesson.** Editor testing cannot reproduce every mobile input problem. Test on hardware, and choose the narrowest fix when the risk of a global change is high.

---

## 8. Reference counting that made things worse

**Attempt.** Make the modal state a counter so overlapping panels would stack correctly.

**Result.** Some older call sites opened a modal without a matching close. The counter drifted upward and stranded the game in a locked state.

**Fix.** Reverted to a simple boolean, and fixed the one real race with a narrow change.

**Lesson.** A more elegant design is not safe until every call site is audited. Knowing when to revert is part of the job.

---

## 9. Canvas sort order ties

**Symptom.** Intermittent, hard-to-reproduce input failures between overlapping canvases.

**Cause.** Two canvases left at the same default sort order.

**Fix.** Every canvas now has an explicit, unique value, and a small enforcer component corrects drift at runtime.

---

## 10. A build that did not update the phone

**Symptom.** Several "regressions" appeared in one session, including buttons that had already been fixed.

**Cause.** The build's run device was not set, so builds completed successfully but never deployed to the test phone. It was not a code problem.

**Lesson.** Before assuming new code broke something, confirm the build under test is the build you just made.

---

## Working practices

| Practice | Why |
|---|---|
| Verify ground truth before fixing | Real hierarchy, real active states, and real code paths beat plausible theories |
| Reuse existing managers instead of duplicating logic | Lean gate scripts hand off to proven managers, so rules live in one place |
| Keep temporary diagnostics temporary | Probe scripts are removed after the cause is found |
| Test persistence on a real device | Editor teardown is too clean to expose lifecycle and save races |
| Stop and revert when guessing starts | Return to a known-good state instead of layering changes |
