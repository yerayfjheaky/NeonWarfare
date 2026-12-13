using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "SampleScene";
    [SerializeField] private string optionsMenuSceneName = "OptionsMenu";

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void Options()
    {
        SceneManager.LoadScene(optionsMenuSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}