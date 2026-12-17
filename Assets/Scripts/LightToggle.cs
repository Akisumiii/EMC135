using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Week 3-4 - L toggles the lights; Up/Down arrows change Bloom intensity.
public class LightToggle : MonoBehaviour
{
    [SerializeField] Light[] lights;
    [SerializeField] Volume volume;          // the Global Volume in your scene
    [SerializeField] float bloomStep = 0.5f;

    Bloom bloom;

    void Start()
    {
        if (volume != null && volume.profile.TryGet(out bloom))
            bloom.intensity.overrideState = true; // let the script control it
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.lKey.wasPressedThisFrame)
            foreach (Light l in lights) l.enabled = !l.enabled;

        if (bloom == null) return;
        if (kb.upArrowKey.wasPressedThisFrame) bloom.intensity.value += bloomStep;
        if (kb.downArrowKey.wasPressedThisFrame) bloom.intensity.value = Mathf.Max(0f, bloom.intensity.value - bloomStep);
    }
}
