using Unity.Netcode;
using UnityEngine;

public class TallyTrigger : MonoBehaviour
{
    private bool triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer) return;

        NetworkObject player = other.GetComponentInParent<NetworkObject>();
        if (player == null || !player.IsPlayerObject) return;

        triggered = true;
        GameManager.Instance.ReturnToTallyScreen();

        Debug.Log($"Player {player.OwnerClientId} triggered the tally screen.");
    }
}