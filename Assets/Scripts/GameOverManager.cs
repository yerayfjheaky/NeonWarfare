using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private string levelSceneName = "SampleScene";
    [SerializeField] private string MenuSceneName = "MainMenu";

    public void RetryLevel()
    {
        SceneManager.LoadScene(levelSceneName);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(MenuSceneName);
    }
}