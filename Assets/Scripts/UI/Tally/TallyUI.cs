using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

[System.Serializable]
public class GameIcon
{
    public string sceneName; // exact scene name, same as in gameNames
    public Texture icon;
}

public class TallyUI : NetworkBehaviour
{
    [Header("Timer")]
    [SerializeField] private float tallyDuration = 8f;
    [SerializeField] private TMP_Text timerLabel;

    [Header("Game Cubes (drag each cube in from the scene)")]
    [SerializeField] private MiniGameBox[] gameBoxes;

    private readonly NetworkVariable<int> secondsLeft = new();
    private readonly NetworkVariable<FixedString512Bytes> playedGames = new();

    private float serverTimer;
    private bool advanced;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            serverTimer = tallyDuration;
            secondsLeft.Value = Mathf.CeilToInt(tallyDuration);
            playedGames.Value = string.Join(",", GameManager.Instance.GamesPlayed);
        }

        playedGames.OnValueChanged += OnPlayedChanged;
        secondsLeft.OnValueChanged += OnSecondsChanged;

        RefreshList();
        RefreshTimer();
    }

    public override void OnNetworkDespawn()
    {
        playedGames.OnValueChanged -= OnPlayedChanged;
        secondsLeft.OnValueChanged -= OnSecondsChanged;
    }

    private void Update()
    {
        if (!IsServer || advanced) return;

        serverTimer -= Time.deltaTime;

        int secs = Mathf.Max(0, Mathf.CeilToInt(serverTimer));
        if (secs != secondsLeft.Value) secondsLeft.Value = secs;

        if (serverTimer <= 0f)
        {
            advanced = true;
            GameManager.Instance.NextGame(); // goes to the podium if no games are left
        }
    }

    private void OnPlayedChanged(FixedString512Bytes oldValue, FixedString512Bytes newValue) => RefreshList();
    private void OnSecondsChanged(int oldValue, int newValue) => RefreshTimer();

    private void RefreshTimer()
    {
        if (timerLabel != null)
            timerLabel.text = $"Next game in {secondsLeft.Value}";
    }

    private void RefreshList()
    {
        var played = new HashSet<string>(
            playedGames.Value.ToString().Split(',', System.StringSplitOptions.RemoveEmptyEntries));

        foreach (var box in gameBoxes)
            if (box != null)
                box.SetCompleted(played.Contains(box.SceneName));
    }
}