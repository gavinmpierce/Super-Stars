using UnityEngine;

public class MiniGameBox : MonoBehaviour
{
    [SerializeField] private string sceneName;
    [SerializeField] private Renderer cubeRenderer;
    [SerializeField] private Color availableTint = Color.white;
    [SerializeField] private Color completedTint = Color.black;

    public string SceneName => sceneName;

    private Material mat;

    private void Awake()
    {
        mat = cubeRenderer.material; // per-cube copy, so cubes don't tint each other
        SetCompleted(false);
    }

    public void SetCompleted(bool completed)
    {
        mat.color = completed ? completedTint : availableTint;
    }
}