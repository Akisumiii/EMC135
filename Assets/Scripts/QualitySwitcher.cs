using UnityEngine;
using UnityEngine.InputSystem;

// Week 1-2 - Switch quality from a UI button or the 1 / 2 keys.
// The Unity 6 URP template has two quality levels: "Mobile" and "PC".
// STEP 1 (once): Project Settings > Quality > tick BOTH levels for your platform,
// otherwise only one level exists while you play on a PC.
public class QualitySwitcher : MonoBehaviour
{
    // Hook this up to a UI Button's OnClick() and type Mobile or PC.
    public void SetQualityByName(string levelName)
    {
        int index = System.Array.IndexOf(QualitySettings.names, levelName);
        if (index < 0)
        {
            Debug.LogWarning("Quality level '" + levelName + "' is not enabled. Tick it in Project Settings > Quality.");
            return;
        }
        QualitySettings.SetQualityLevel(index, true);
        Debug.Log("Quality is now: " + levelName);
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.digit1Key.wasPressedThisFrame) SetQualityByName("Mobile");
        if (Keyboard.current.digit2Key.wasPressedThisFrame) SetQualityByName("PC");
    }
}
