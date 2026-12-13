using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    private const string IsDeadParam = "isDead";

    [Header("Vida del enemigo")]
    [SerializeField] private int maxHealth = 3;

    [Header("Tiempo antes de destruir")]
    [SerializeField] private float destroyDelay = 1.5f;

    private int currentHealth;
    private bool isDead;
    private Animator animator;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        if (animator != null)
        {
            animator.SetBool(IsDeadParam, true);
        }

        EnemyMovement movement = GetComponent<EnemyMovement>();
        EnemyAttack attack = GetComponent<EnemyAttack>();
        Collider2D colliderEnemy = GetComponent<Collider2D>();

        if (movement != null)
        {
            movement.enabled = false;
        }

        if (attack != null)
        {
            attack.enabled = false;
        }

        if (colliderEnemy != null)
        {
            colliderEnemy.enabled = false;
        }

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.RegisterEnemyDeath();
        }

        StartCoroutine(DestroyEnemyAfterTime());
    }

    IEnumerator DestroyEnemyAfterTime()
    {
        yield return new WaitForSeconds(destroyDelay);
        Destroy(gameObject);
    }
}