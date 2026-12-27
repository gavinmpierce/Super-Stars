using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Games")]
    public IReadOnlyList<string> AllGames => gameNames;
    public IReadOnlyList<string> GamesPlayed => gamesPlayed;
    public IReadOnlyList<string> GamesLeft => gamesLeft;
    public bool HasGamesLeft => gamesLeft.Count > 0;

    public event Action OnGamesChanged;

    [SerializeField] private List<string> gamesPlayed = new();
    [SerializeField] private List<string> gamesLeft = new();
    [SerializeField] private List<string> gameNames = new();

    private SceneSwapper sceneSwapper;
    private RandomGame randomGame;

    [SerializeField] private string TallyScene = "tallyRoom";
    [SerializeField] private string PodiumScene = "podiumRoom";
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        sceneSwapper = GetComponent<SceneSwapper>();
        randomGame = GetComponent<RandomGame>();
        
        ResetGames();
    }

    private static bool IsServer =>
        NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer;

    public void ReturnToTallyScreen()
    {
       if (!IsServer) return;
       sceneSwapper.SwapScene(TallyScene);
    }

    public void TransportToPodiumScene()
    {
        if (!IsServer) return;
        sceneSwapper.SwapScene(PodiumScene);
    }

    public void NextGame()
    {
        if (!IsServer) return;

        if (!HasGamesLeft)
        {
            TransportToPodiumScene();
            return;
        }

        ChangeGames(randomGame.RandomSelection(gamesLeft));
    }

    public void RandomGameSelection()
        {
            string randomGameName = randomGame.RandomSelection(gamesLeft);
            ChangeGames(randomGameName);
        }
    
    public void ChangeGames(string gameName)
    {
        if (!IsServer) return;

        if (!gamesLeft.Contains(gameName))
        {
            Debug.LogWarning($"GameManager: '{gameName}' is not in the remaining games.");
            return;
        }

        gamesLeft.Remove(gameName);
        gamesPlayed.Add(gameName);
        OnGamesChanged?.Invoke();

        sceneSwapper.SwapScene(gameName);
    }

    public void ResetGames()
    {
        gamesPlayed.Clear();
        gamesLeft.Clear();
        gamesLeft.AddRange(gameNames);
        OnGamesChanged?.Invoke();
    }

    public void ReturnToLobby()
    {
        if (!IsServer) return;
        ResetGames();
        sceneSwapper.SwapScene("LobbyRoom");
    }
}
