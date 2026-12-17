using UnityEngine;

// Week 3-4 - Animate a Shader Graph property from C#.
// In Shader Graph, add a Float property and set its Reference to "_Dissolve".
public class DissolveController : MonoBehaviour
{
    [SerializeField] Renderer targetRenderer;
    [SerializeField] string propertyName = "_Dissolve";
    [SerializeField] float speed = 0.5f;

    Material material;

    void Start()
    {
        material = targetRenderer.material; // a copy just for this object
    }

    void Update()
    {
        float amount = Mathf.PingPong(Time.time * speed, 1f); // 0 -> 1 -> 0
        material.SetFloat(propertyName, amount);
    }
}
