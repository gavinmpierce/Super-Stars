using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;

public class SceneSwapper : MonoBehaviour
{
    public void SwapScene(string sceneName)
    {
        if (NetworkManager.Singleton.IsServer)
        {
            NetworkManager.Singleton.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
    }
}
