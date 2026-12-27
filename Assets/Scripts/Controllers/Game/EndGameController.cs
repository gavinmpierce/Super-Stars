using UnityEngine;
using Unity.Netcode;

public class EndGameController : NetworkBehaviour
{
    private bool ended;

    // Call this from your win/timer logic
    public void EndMinigame()
    {
        if (!IsServer || ended) return; 
        ended = true;

        // award points here first

        GameManager.Instance.ReturnToTallyScreen();
    }
}
