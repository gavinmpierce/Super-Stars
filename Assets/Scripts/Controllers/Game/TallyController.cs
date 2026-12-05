using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class TallyController : NetworkBehaviour
{
    [SerializeField] private float tallyDuration = 8f;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        StartCoroutine(AdvanceAfterDelay());
    }

    private IEnumerator AdvanceAfterDelay()
    {
        yield return new WaitForSeconds(tallyDuration);
        GameManager.Instance.NextGame(); // goes to the podium automatically when no games are left
    }
}