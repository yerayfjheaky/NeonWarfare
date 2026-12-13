using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryManager : MonoBehaviour
{
    [SerializeField] private string MenuSceneName = "MainMenu";

    public void MainMenu()
    {
        SceneManager.LoadScene(MenuSceneName);
    }
}