using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class PlayerSpawner : NetworkBehaviour
{
    [SerializeField] private NetworkObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        int i = 0;
        foreach (ulong id in NetworkManager.ConnectedClientsIds)
        {
            PlaceOrSpawn(id, i++);
        }

        NetworkManager.OnClientConnectedCallback += OnClientConnected;
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager != null)
        { 
            NetworkManager.OnClientConnectedCallback -= OnClientConnected;
        }
    }

    private void OnClientConnected(ulong clientId)
    {
        PlaceOrSpawn(clientId, NetworkManager.ConnectedClientsIds.Count - 1);
    }

    private void PlaceOrSpawn(ulong clientId, int index)
    {
        Transform point = spawnPoints[index % spawnPoints.Length];
        NetworkObject existing = NetworkManager.ConnectedClients[clientId].PlayerObject;

        if (existing != null)
        {
            Teleport(existing, point);
            return;
        }

        NetworkObject player = Instantiate(playerPrefab, point.position, point.rotation);
        player.SpawnAsPlayerObject(clientId);
    }

    private void Teleport(NetworkObject player, Transform point)
    {
        if (player.TryGetComponent(out NetworkTransform nt))
        {
            nt.Teleport(point.position, point.rotation, player.transform.localScale);
        }
        else
        {     
            player.transform.SetPositionAndRotation(point.position, point.rotation);
        }
    }
}