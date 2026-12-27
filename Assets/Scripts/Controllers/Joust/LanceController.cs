// LanceController.cs
using UnityEngine;

public class LanceController : MonoBehaviour
{
    [SerializeField] Transform lance;
    [SerializeField] float growthPerPress = 0.05f;
    Vector3 startScale;

    void Awake() => startScale = lance.localScale;

    public void SetSize(int presses)
    {
        lance.localScale = startScale + Vector3.forward * (presses * growthPerPress);
    }
}