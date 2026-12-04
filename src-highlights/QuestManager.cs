using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    public enum GateState
    {
        Locked,
        AlreadyComplete,
        Available
    }

    [System.Serializable]
    public class RequirementLink
    {
        public string key;
        public string displayName;
        public string hintMessage;
        public string destinationObjectName;
        public string markerObjectName;
    }

    [System.Serializable]
    public class ChecklistItem
    {
        public string label;
        public bool isMet;
    }

    [Header("Phase 1 Requirements (priority order)")]
    public List<RequirementLink> requirements = new List<RequirementLink>();

    [Header("Phase 2 Requirements (priority order)")]
    public List<RequirementLink> phase2Requirements = new List<RequirementLink>();

    [Header("LTO Marker (destination before inquiry AND after all requirements complete)")]
    public string ltoMarkerObjectName = "Marker_LTO";
    public string ltoDestinationObjectName = "Trigger_LTO";

    private const string OVERWORLD_SCENE_NAME = "DocCollection";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshQuest();
    }

    private void Start()
    {
        RefreshQuest();
    }

    public GateState GetGateState(string requirementKey, PlayerProfile profile)
    {
        if (profile == null) return GateState.Locked;

        // Gate 1: Must inquire at LTO Office first
        if (!profile.hasInquiredLTO)
            return GateState.Locked;

        // Gate 2: Check if requirement is already completed
        if (IsRequirementMet(requirementKey, profile))
            return GateState.AlreadyComplete;

        // Gate 3: Available for non-linear collection/processing
        return GateState.Available;
    }

    public void RefreshQuest()
    {
        var profile = PlayerProfile.Instance;
        if (profile == null) return;
        if (!profile.parentsTalked) return; // <-- ADD THIS LINE

        bool isOutdoors = SceneManager.GetActiveScene().name == OVERWORLD_SCENE_NAME;

        if (!profile.hasInquiredLTO)
        {
            string inquiryText = "Go to the LTO Office to inquire about Student Permit requirements.";
            ObjectiveHUD.Instance?.SetObjective(inquiryText);
            if (isOutdoors) HintManager.Instance?.SetQuestHint(inquiryText);
            ApplyMarkerAndPath(ltoDestinationObjectName, ltoMarkerObjectName);
            return;
        }

        RequirementLink target = GetActiveRequirement(profile);
        if (target == null)
        {
            string text = profile.docStudentPermit
                ? "Permit Matured! Return to the LTO Office to apply for your Non-Professional Driver's License."
                : "Return to the LTO Office to claim your Student Permit.";

            ObjectiveHUD.Instance?.SetObjective(text);
            if (isOutdoors) HintManager.Instance?.SetQuestHint(text);

            if (profile.docStudentPermit && profile.IsStudentPermitMatured())
                ApplyMarkerAndPath(ltoDestinationObjectName, ltoMarkerObjectName);
            else if (profile.docStudentPermit)
                ApplyMarkerAndPath(null, null);
            else
                ApplyMarkerAndPath(ltoDestinationObjectName, ltoMarkerObjectName);
            return;
        }

        ObjectiveHUD.Instance?.SetObjective(target.displayName);
        if (isOutdoors) HintManager.Instance?.SetQuestHint(target.hintMessage);
        ApplyMarkerAndPath(target.destinationObjectName, target.markerObjectName);
    }

    private RequirementLink GetActiveRequirement(PlayerProfile profile)
    {
        if (!profile.hasInquiredLTO) return null;

        List<RequirementLink> activeList = profile.docStudentPermit ? phase2Requirements : requirements;

        foreach (var req in activeList)
        {
            if (!IsRequirementMet(req.key, profile))
                return req;
        }
        return null;
    }

    public bool IsRequirementMet(string key, PlayerProfile profile)
    {
        if (profile == null) return false;

        switch (key)
        {
            case "LTMS": return profile.docLTMSAccount;
            case "ValidID": return profile.docValidID;
            case "BirthCert": return profile.docBirthCert;
            case "ParentConsent": return !profile.needsParentalConsent || profile.docParentConsent;
            case "TDC": return profile.docTDCCert;
            case "Medical": return profile.docMedicalCert;
            case "PDC": return profile.docPDCCert;
            case "StudyHub": return IsStudyHubComplete(profile);
            case "Maturity": return profile.IsStudentPermitMatured();
            default: return true;
        }
    }

    private bool IsStudyHubComplete(PlayerProfile profile)
    {
        return profile != null && profile.IsStudyHubReviewComplete();
    }

    public bool ArePhase1RequirementsComplete(PlayerProfile profile)
    {
        if (profile == null) return false;
        foreach (var req in requirements)
        {
            if (!IsRequirementMet(req.key, profile)) return false;
        }
        return true;
    }

    public List<ChecklistItem> GetPhase1Checklist(PlayerProfile profile)
    {
        var items = new List<ChecklistItem>();
        List<RequirementLink> activeList = profile.docStudentPermit ? phase2Requirements : requirements;

        foreach (var req in activeList)
        {
            if (req.key == "ParentConsent" && !profile.needsParentalConsent)
                continue;

            items.Add(new ChecklistItem
            {
                label = ChecklistLabelFor(req.key),
                isMet = IsRequirementMet(req.key, profile)
            });
        }
        return items;
    }

    private string ChecklistLabelFor(string key)
    {
        switch (key)
        {
            case "LTMS": return "LTMS Account Registration";
            case "ValidID": return "National ID";
            case "BirthCert": return "PSA Birth Certificate";
            case "ParentConsent": return "Parental Consent Form";
            case "TDC": return "Theoretical Driving Course (TDC)";
            case "Medical": return "Medical Certificate";
            case "PDC": return "PDC Certificate (Driving School)";
            case "StudyHub": return "Study Hub Review (Internet Cafe)";
            case "Maturity": return "31-Day Permit Maturity";
            default: return key;
        }
    }

    private Transform ResolveDestination(string objectName)
    {
        if (string.IsNullOrEmpty(objectName)) return null;
        GameObject found = GameObject.Find(objectName);
        return found != null ? found.transform : null;
    }

    private MinimapMarker ResolveMarker(string objectName)
    {
        if (string.IsNullOrEmpty(objectName)) return null;
        GameObject found = GameObject.Find(objectName);
        return found != null ? found.GetComponent<MinimapMarker>() : null;
    }

    private void ApplyMarkerAndPath(string destinationObjectName, string markerObjectName)
    {
        Transform destination = ResolveDestination(destinationObjectName);
        MinimapMarker activeMarker = ResolveMarker(markerObjectName);

        var pathLine = FindFirstObjectByType<MinimapPathLine>();
        if (pathLine != null)
            pathLine.destination = destination;

        List<RequirementLink> activeList = (PlayerProfile.Instance != null && PlayerProfile.Instance.docStudentPermit)
            ? phase2Requirements
            : requirements;

        foreach (var req in activeList)
        {
            var m = ResolveMarker(req.markerObjectName);
            if (m != null) m.SetActiveTarget(m == activeMarker);
        }

        var ltoM = ResolveMarker(ltoMarkerObjectName);
        if (ltoM != null) ltoM.SetActiveTarget(ltoM == activeMarker);
    }

    public void ShowSceneEntryHint(string fallback)
    {
        var profile = PlayerProfile.Instance;
        if (profile == null || HintManager.Instance == null) return;

        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "LTOOffice_SP")
        {
            if (profile.docStudentPermit && profile.IsStudentPermitMatured())
                HintManager.Instance.ShowRoomStep("Speak with the LTO Officer to submit your matured permit and apply for Non-Pro.");
            else if (profile.docStudentPermit)
                HintManager.Instance.ShowRoomStep("You've already claimed your Student Permit.");
            else if (!profile.hasInquiredLTO)
                HintManager.Instance.ShowRoomStep("Speak with the LTO Receptionist.");
            else if (GetActiveRequirement(profile) == null)
                HintManager.Instance.ShowRoomStep("Speak with the LTO Receptionist to submit your documents and claim your Student Permit.");
            else
                HintManager.Instance.ShowRoomStep(fallback);
            return;
        }

        string reqKey = SceneNameToRequirementKey(sceneName, profile);
        if (reqKey != null)
        {
            if (IsRequirementMet(reqKey, profile))
            {
                HintManager.Instance.ShowRoomStep("Head to the exit door to return to the street.");
                return;
            }

            List<RequirementLink> activeList = profile.docStudentPermit ? phase2Requirements : requirements;
            var match = activeList.Find(r => r.key == reqKey);
            if (match != null)
            {
                HintManager.Instance.ShowRoomStep(match.hintMessage);
                return;
            }
        }

        HintManager.Instance.ShowRoomStep(fallback);
    }

    private string SceneNameToRequirementKey(string sceneName, PlayerProfile profile)
    {
        bool isPhase2 = profile != null && profile.docStudentPermit;

        switch (sceneName)
        {
            case "Stage1_InternetCafe": return isPhase2 ? "StudyHub" : "LTMS";
            case "DrivingSchool": return isPhase2 ? "PDC" : "TDC";
            case "MedicalClinic": return "Medical";
            default: return null;
        }
    }
}