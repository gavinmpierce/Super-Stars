using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Games")]
    public string[] GameNames;
    public List<string> GamesPlayed;
    public List<string> GamesLeft;

    [Header("Players")]
    public string[] Players;
    
    private SceneSwapper sceneSwapper;
    private RandomGame randomGame;

    private string TallyScene = "tallyScene";
    private string PodiumScene = "podiumScene";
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
        GamesPlayed = new List<string>();
        GamesLeft = new List<string>(GameNames);
        PopulatePlayers(Players);
    }

    public void ReturnToTallyScreen()
    {
       sceneSwapper.SwapScene(TallyScene);
    }

    public void TransportToPodiumScene()
    {
        sceneSwapper.SwapScene(PodiumScene);
    }
    public void RandomGameSelection()
        {
            string randomGameName = randomGame.RandomSelection(GamesLeft);
            ChangeGames(randomGameName);
        }
    
    public void ChangeGames(string gameName)
    {
        sceneSwapper.SwapScene(gameName);
        GamesPlayed.Add(gameName);
        GamesLeft.Remove(gameName);
    }

    public void ResetGames()
    {
        GamesPlayed.Clear();
        GamesLeft = new List<string>(GameNames);
    }

    private void PopulatePlayers(string[] players)
    {
        players = new string[NetworkManager.Singleton.ConnectedClientsList.Count];
        for (int i = 0; i < NetworkManager.Singleton.ConnectedClientsList.Count; i++)
        {
            players[i] = NetworkManager.Singleton.ConnectedClientsList[i].PlayerObject.name;
        }
    }
}
