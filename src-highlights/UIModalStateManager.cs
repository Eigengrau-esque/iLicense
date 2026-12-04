using UnityEngine;
using StarterAssets;

public class UIModalStateManager : MonoBehaviour
{
    public static UIModalStateManager Instance { get; private set; }

    public bool IsModalActive { get; private set; } = false;
    public bool IsDialogueActive { get; private set; } = false;
    public bool IsFullPanelActive { get; private set; } = false;

    [Header("References (Auto-found if unassigned)")]
    [SerializeField] private StarterAssetsInputs _playerInput;
    [SerializeField] private GameObject _joystickCanvas;
    [SerializeField] private GameObject _settingsCogwheel;
    [SerializeField] private GameObject _minimapFrame;

    private const string OVERWORLD_SCENE_NAME = "DocCollection";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ApplyMinimapVisibility();
    }

    private bool IsOverworldScene()
    {
        return UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == OVERWORLD_SCENE_NAME;
    }

    private void ApplyMinimapVisibility()
    {
        if (_minimapFrame == null)
        {
            GameObject found = GameObject.Find("MinimapFrame");
            if (found != null) _minimapFrame = found;
        }

        if (_minimapFrame != null)
            _minimapFrame.SetActive(IsOverworldScene() && !IsModalActive);
    }

    /// <summary>
    /// UnityEvent-friendly wrapper for dialogue start/end.
    /// </summary>
    public void SetDialogueModalActive(bool active)
    {
        SetModalActive(active, isDialogue: true);
    }

    /// <summary>
    /// EXISTING signature, unchanged behavior.
    /// </summary>
    public void SetModalActive(bool modalOpen)
    {
        SetModalActive(modalOpen, isDialogue: false);
    }

    /// <summary>
    /// Updates modal states, handles cursor locking, UI visibility, and minimap overworld rules.
    /// </summary>
    public void SetModalActive(bool modalOpen, bool isDialogue)
    {

        IsModalActive = modalOpen;
        IsDialogueActive = modalOpen && isDialogue;
        IsFullPanelActive = modalOpen && !isDialogue;

        if (_joystickCanvas == null)
        {
            GameObject found = GameObject.Find("UI_Canvas_StarterAssetsInputs_Joysticks");
            if (found != null) _joystickCanvas = found;
        }
        if (_settingsCogwheel == null)
        {
            GameObject found = GameObject.Find("Pause_Button");
            if (found != null) _settingsCogwheel = found;
        }

        Cursor.lockState = modalOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = modalOpen;

        if (_playerInput != null)
        {
            _playerInput.cursorInputForLook = !modalOpen;
            _playerInput.cursorLocked = !modalOpen;
        }

        if (_joystickCanvas != null)
            _joystickCanvas.SetActive(!IsModalActive);

        if (_settingsCogwheel != null)
            _settingsCogwheel.SetActive(!IsModalActive);

        if (MoneyHUD.Instance != null)
            MoneyHUD.Instance.SetHUDVisible(!IsFullPanelActive);

        if (ObjectiveHUD.Instance != null)
            ObjectiveHUD.Instance.SetHUDVisible(!IsFullPanelActive);

        // Pause hint display during BOTH dialogues and full modal panels to keep reading focus clear
        if (HintManager.Instance != null)
        {
            if (IsModalActive)
                HintManager.Instance.PauseHintDisplay();
            else
                HintManager.Instance.ResumeHintDisplay();
        }

        // Enforce Minimap visibility rules (Only active in DocCollection overworld and when no modal is open)
        ApplyMinimapVisibility();
    }
}