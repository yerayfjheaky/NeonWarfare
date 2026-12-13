using UnityEngine;
using UnityEngine.SceneManagement;

public class OptionsMenuManager : MonoBehaviour
{
    [SerializeField] private string MenuSceneName = "MainMenu";

    public void MainMenu()
    {
        SceneManager.LoadScene(MenuSceneName);
    }
}