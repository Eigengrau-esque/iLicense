using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class HintManager : MonoBehaviour
{
    public static HintManager Instance;

    [Header("Hint UI")]
    public GameObject hintPanel;
    public TextMeshProUGUI hintText;

    [Header("Animation")]
    public float fadeSpeed = 0.3f;
    private CanvasGroup canvasGroup;

    [Header("Hint Toggle (Settings)")]
    public bool hintsEnabled = true;
    private const string HINTS_ENABLED_KEY = "hintsEnabled";

    private bool isDestroyed = false;
    private bool isPaused = false;
    private bool hintVisible = false;
    private Coroutine activeFadeRoutine = null;

    // Two-tier state model:
    // _questFloorMessage: Macro objective set EXCLUSIVELY by QuestManager in overworld.
    // _roomStepMessage: Transient room-specific guidance set by scene scripts.
    private string _questFloorMessage = null;
    private string _roomStepMessage = null;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        hintsEnabled = PlayerPrefs.GetInt(HINTS_ENABLED_KEY, 1) == 1;

        // Life-cycle subscription to automatically clear transient room hints on scene loads
        SceneManager.sceneLoaded += OnSceneLoaded;

        // Move Canvas Group & Panel setup here so it completes BEFORE any Start() calls
        canvasGroup = hintPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = hintPanel.AddComponent<CanvasGroup>();
            
        canvasGroup.alpha = 0f;
        hintPanel.SetActive(false);
        hintVisible = false;
    }

    void Start()
    {
        // Kept empty by design — initialization moved to Awake() to prevent Start() race conditions
    }

    void OnDestroy()
    {
        isDestroyed = true;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (Instance == this) Instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Reset transient room steps on every scene transition
        _roomStepMessage = null;
        Reevaluate();
    }

    /// <summary>
    /// Persistent floor state — called EXCLUSIVELY by QuestManager.RefreshQuest().
    /// </summary>
    public void SetQuestHint(string message)
    {
        if (isDestroyed) return;
        _questFloorMessage = message;
        Reevaluate();
    }

    /// <summary>
    /// Transient room-step guidance — called by local scene scripts.
    /// Overrides quest floor until replaced or cleared on scene load.
    /// </summary>
    public void ShowRoomStep(string message)
    {
        if (isDestroyed) return;
        _roomStepMessage = message;
        Reevaluate();
    }

    /// <summary>
    /// Clears room step immediately and falls back to quest floor state.
    /// </summary>
    public void ClearRoomStep()
    {
        if (isDestroyed) return;
        _roomStepMessage = null;
        Reevaluate();
    }

    private void Reevaluate()
    {
        if (isDestroyed) return;

        string activeMessage = _roomStepMessage ?? _questFloorMessage;
        bool shouldShow = hintsEnabled && !isPaused && !string.IsNullOrEmpty(activeMessage);

        if (shouldShow)
        {
            if (hintText != null) hintText.text = activeMessage;

            if (!hintVisible)
            {
                if (activeFadeRoutine != null) StopCoroutine(activeFadeRoutine);
                activeFadeRoutine = StartCoroutine(FadeIn());
                hintVisible = true;
            }
        }
        else if (hintVisible)
        {
            HideHint();
        }
    }

    public void HideHint()
    {
        if (isDestroyed) return;
        if (activeFadeRoutine != null) { StopCoroutine(activeFadeRoutine); activeFadeRoutine = null; }
        if (hintPanel != null) activeFadeRoutine = StartCoroutine(FadeOut());
        hintVisible = false;
    }

    public void SetHintsEnabled(bool enabled)
    {
        hintsEnabled = enabled;
        PlayerPrefs.SetInt(HINTS_ENABLED_KEY, enabled ? 1 : 0);
        PlayerPrefs.Save();
        Reevaluate();
    }

    public void PauseHintDisplay()
    {
        if (isDestroyed) return;
        isPaused = true;
        Reevaluate();
    }

    public void ResumeHintDisplay()
    {
        if (isDestroyed) return;
        isPaused = false;
        Reevaluate();
    }

    IEnumerator FadeIn()
    {
        if (isDestroyed || hintPanel == null) yield break;
        hintPanel.SetActive(true);
        RectTransform rt = hintPanel.GetComponent<RectTransform>();
        if (rt != null) LayoutRebuilder.ForceRebuildLayoutImmediate(rt);

        float elapsed = 0f;
        while (elapsed < fadeSpeed)
        {
            if (isDestroyed) yield break;
            elapsed += Time.unscaledDeltaTime;
            if (canvasGroup != null) canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeSpeed);
            yield return null;
        }
        if (canvasGroup != null) canvasGroup.alpha = 1f;
        activeFadeRoutine = null;
    }

    IEnumerator FadeOut()
    {
        if (isDestroyed || hintPanel == null) yield break;
        float elapsed = 0f;
        while (elapsed < fadeSpeed)
        {
            if (isDestroyed) yield break;
            elapsed += Time.unscaledDeltaTime;
            if (canvasGroup != null) canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeSpeed);
            yield return null;
        }
        if (canvasGroup != null) canvasGroup.alpha = 0f;
        if (hintPanel != null) hintPanel.SetActive(false);
        activeFadeRoutine = null;
    }
}