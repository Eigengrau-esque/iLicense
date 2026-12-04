using UnityEngine;

// Runs once per scene load, guarantees Canvas Sort Order values stay correct
// regardless of accidental Editor drift or a Play-Mode-only edit that was
// never actually saved, both of which have happened more than once this
// session. Enforced in code instead of relying on a human remembering to set
// an Editor field correctly and keep it that way forever.
public class CanvasSortOrderEnforcer : MonoBehaviour
{
    [System.Serializable]
    public struct CanvasSortOrderRule
    {
        [Tooltip("Exact GameObject name of the Canvas to enforce, e.g. 'Canvas' or 'UI_Canvas_StarterAssetsInputs_Joysticks'.")]
        public string canvasObjectName;
        public int sortOrder;
    }

    [Tooltip("Set these once per scene in the Inspector, matching the project's standing convention: Joysticks 0, LTO UI 10, Dialogue 20+.")]
    public CanvasSortOrderRule[] rules;

    void Awake()
    {
        foreach (var rule in rules)
        {
            GameObject go = GameObject.Find(rule.canvasObjectName);
            if (go == null)
            {
                Debug.LogWarning($"[CanvasSortOrderEnforcer] Could not find '{rule.canvasObjectName}' to enforce Sort Order.");
                continue;
            }

            Canvas canvas = go.GetComponent<Canvas>();
            if (canvas == null)
            {
                Debug.LogWarning($"[CanvasSortOrderEnforcer] '{rule.canvasObjectName}' has no Canvas component.");
                continue;
            }

            if (canvas.sortingOrder != rule.sortOrder)
            {
                // Logged deliberately, if this line ever appears in logcat,
                // that's visible proof a drift happened again and was
                // self-corrected, rather than silently failing like before.
                Debug.Log($"[CanvasSortOrderEnforcer] Correcting {rule.canvasObjectName} Sort Order: {canvas.sortingOrder} -> {rule.sortOrder}");
                canvas.sortingOrder = rule.sortOrder;
            }
        }
    }
}