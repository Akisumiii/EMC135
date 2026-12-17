using UnityEngine;

// Week 1-2 - Code Corner: show the FPS on screen.
public class FPSCounter : MonoBehaviour
{
    float fps;

    void Update()
    {
        // 1 second / time of this frame = frames per second
        fps = 1f / Time.deltaTime;
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 200, 30), "FPS: " + Mathf.RoundToInt(fps));
    }
}
