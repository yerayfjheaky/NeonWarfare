using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Escena de victoria")]
    [SerializeField] private string victorySceneName = "VictoryScene";

    [Header("Zonas de spawn")]
    [SerializeField] private int totalSpawnZones = 1;

    private int activatedSpawnZones;
    private int enemiesAlive;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RegisterSpawnZoneActivated()
    {
        activatedSpawnZones++;
        Debug.Log("Zonas activadas: " + activatedSpawnZones + " / " + totalSpawnZones);
        CheckWinCondition();
    }

    public void RegisterEnemySpawn()
    {
        enemiesAlive++;
        Debug.Log("Enemigos vivos: " + enemiesAlive);
    }

    public void RegisterEnemyDeath()
    {
        enemiesAlive--;

        if (enemiesAlive < 0)
        {
            enemiesAlive = 0;
        }

        Debug.Log("Enemigos vivos restantes: " + enemiesAlive);
        CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        if (activatedSpawnZones >= totalSpawnZones && enemiesAlive <= 0)
        {
            WinLevel();
        }
    }

    private void WinLevel()
    {
        SceneManager.LoadScene(victorySceneName);
    }
}