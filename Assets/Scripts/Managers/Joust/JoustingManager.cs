using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class JoustingManager : NetworkBehaviour
{
    [SerializeField] JoustPlayer[] players;
    [SerializeField] Transform LaneStartA, LaneEndA, LaneStartB, LaneEndB;
    [SerializeField] float mashTime = 5f;
    [SerializeField] float chargeTime = 3f;
    [SerializeField] JoustPlayer joustPrefab;

    float[] points = new float[4];
    int winner, loser;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            NetworkManager.SceneManager.OnLoadEventCompleted += OnLoaded;
        }
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer)
        {
            NetworkManager.SceneManager.OnLoadEventCompleted -= OnLoaded;
        }
    }

    void OnLoaded(string scene, LoadSceneMode mode, List<ulong> done, List<ulong> timedOut)
    {
        players = new JoustPlayer[4];
        int i = 0;
        foreach (ulong id in NetworkManager.ConnectedClientsIds)
        {
            if (i >= 4) break;
            JoustPlayer player = Instantiate(joustPrefab);
            player.NetworkObject.SpawnWithOwnership(id, true); // true = destroyed when the scene unloads
            players[i++] = player;
        }

        StartCoroutine(RunBracket());
    }

    IEnumerator RunBracket()
    {
        yield return Round(0, 1, true);
        int winner1 = winner;
        int loser1 = loser;

        yield return Round(2, 3, true);
        int winner2 = winner;
        int loser2 = loser;

        yield return Round(winner1, winner2, false);
        yield return Round(loser1, loser2, false);
    }

    IEnumerator Round(int a, int b, bool semifinal)
    {
        // Set up
        JoustPlayer A = players[a];
        JoustPlayer B = players[b];
        A.SetupRpc(LaneStartA.position, LaneEndA.position, true);
        B.SetupRpc(LaneStartB.position, LaneEndB.position, true);
        A.Presses.Value = 0;
        B.Presses.Value = 0;

        // Button Mashing Phase
        yield return new WaitForSeconds(3f);
        A.Accepting = true;
        B.Accepting = true;
        A.CanMash.Value = true;
        B.CanMash.Value = true;
        yield return new WaitForSeconds(mashTime);
        A.CanMash.Value = false;
        B.CanMash.Value = false;
        yield return new WaitForSeconds(.5f);
        A.Accepting = false;
        B.Accepting = false;

        // Charge Phase
        A.ChargeRpc(LaneStartA.position, LaneEndA.position);
        B.ChargeRpc(LaneStartB.position, LaneEndB.position);
        yield return new WaitForSeconds(chargeTime * 0.707f);

        // Determine winner
        bool tie = A.Presses.Value == B.Presses.Value;
        bool aWins = tie ? UnityEngine.Random.value < 0.5f : A.Presses.Value > B.Presses.Value;
        winner = aWins ? a : b;
        loser = aWins ? b : a;

        if (tie)
        {
            points[a] += 0.5f;
            points[b] += 0.5f;
        }
        else
        {
            points[winner] += 1f;
        }

        if (!tie)
        {
            players[loser].FallRpc();
        }
        else
        {
            players[a].FallRpc();
            players[b].FallRpc();
        }

        yield return new WaitForSeconds(2f);

        A.HideRpc();
        B.HideRpc();
    }
}
