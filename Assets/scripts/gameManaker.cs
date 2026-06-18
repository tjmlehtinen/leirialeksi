using UnityEngine;
using UnityEngine.SceneManagement;


public class gameManaker : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("gamemode");
    }
}
