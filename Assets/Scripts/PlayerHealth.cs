using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida del jugador")]
    [SerializeField] private int maxHealth = 5;

    [Header("Daño")]
    [SerializeField] private float invulnerabilityTime = 1f;
    [SerializeField] private float blinkInterval = 0.1f;

    [Header("Visual")]
    [SerializeField] private SpriteRenderer playerSprite;

    [Header("Escenas")]
    [SerializeField] private string gameOverSceneName = "GameOver";

    private int currentHealth;
    private bool isInvulnerable;
    private Color originalColor;

    public bool IsInvulnerable => isInvulnerable;

    void Start()
    {
        currentHealth = maxHealth;

        if (playerSprite != null)
        {
            originalColor = playerSprite.color;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isInvulnerable) return;

        currentHealth -= damage;
        Debug.Log("Vida del jugador: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(Invulnerability());
    }

    IEnumerator Invulnerability()
    {
        isInvulnerable = true;

        float timer = 0f;
        bool visible = true;

        while (timer < invulnerabilityTime)
        {
            if (playerSprite != null)
            {
                visible = !visible;
                playerSprite.color = visible
                    ? new Color(originalColor.r, originalColor.g, originalColor.b, 1f)
                    : new Color(originalColor.r, originalColor.g, originalColor.b, 0.2f);
            }

            yield return new WaitForSeconds(blinkInterval);
            timer += blinkInterval;
        }

        if (playerSprite != null)
        {
            playerSprite.color = originalColor;
        }

        isInvulnerable = false;
    }

    void Die()
    {
        Debug.Log("El jugador ha muerto");
        SceneManager.LoadScene(gameOverSceneName);
    }
}