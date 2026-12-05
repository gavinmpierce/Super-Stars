using Unity.Netcode;
using UnityEngine;

public class MinigameEnd : NetworkBehaviour
{
    public void EndMinigame()
    {
        if (!IsServer) return;
        // Award points here first, then:
        GameManager.Instance.ReturnToTallyScreen();
    }
}