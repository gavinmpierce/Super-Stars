using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonMashingController : MonoBehaviour
{
    public event Action Pressed;

    [SerializeField] InputActionReference action1; 
    [SerializeField] InputActionReference action2; 

    int lastButton; 

    void OnEnable()
    {
        lastButton = 0;
        action1.action.Enable();
        action2.action.Enable();
    }

    void Update()
    {
        if (action1.action.WasPressedThisFrame())
        { 
            TryPress(1);
        }
        if (action2.action.WasPressedThisFrame()) 
        { 
            TryPress(2);
        }
    }

    void TryPress(int button)
    {
        if (button == lastButton)
        { 
            return;
        }

        lastButton = button;
        Pressed?.Invoke();
    }
}
