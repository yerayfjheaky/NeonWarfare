using UnityEngine;

public class EnemySpawnTrigger : MonoBehaviour
{
    [Header("Enemigos a activar")]
    [SerializeField] private GameObject[] enemiesToActivate;

    [Header("Solo una vez")]
    [SerializeField] private bool activateOnlyOnce = true;

    private bool hasActivated;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasActivated && activateOnlyOnce) return;

        if (collision.CompareTag("Player"))
        {
            ActivateEnemies();

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.RegisterSpawnZoneActivated();
            }

            if (activateOnlyOnce)
            {
                hasActivated = true;
            }
        }
    }

    private void ActivateEnemies()
    {
        foreach (GameObject enemy in enemiesToActivate)
        {
            if (enemy != null)
            {
                enemy.SetActive(true);

                if (LevelManager.Instance != null)
                {
                    LevelManager.Instance.RegisterEnemySpawn();
                }
            }
        }
    }
}