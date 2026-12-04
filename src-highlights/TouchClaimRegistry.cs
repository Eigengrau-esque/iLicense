using System.Collections.Generic;
using UnityEngine;

public static class TouchClaimRegistry
{
    private static Dictionary<int, float> claimedTouchIds = new Dictionary<int, float>();
    private const float STALE_TIMEOUT = 3f;

    public static bool TryClaim(int touchId)
    {
        if (claimedTouchIds.ContainsKey(touchId))
        {
            if (Time.unscaledTime - claimedTouchIds[touchId] < STALE_TIMEOUT)
                return false;
        }
        claimedTouchIds[touchId] = Time.unscaledTime;
        return true;
    }

    public static void Release(int touchId)
    {
        claimedTouchIds.Remove(touchId);
    }

    public static bool IsClaimed(int touchId)
    {
        return claimedTouchIds.ContainsKey(touchId);
    }
}