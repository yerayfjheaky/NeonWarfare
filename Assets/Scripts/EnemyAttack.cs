using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    private const string IsAttackingParam = "isAttacking";

    [Header("Jugador")]
    [SerializeField] private Transform player;

    [Header("Ataque")]
    [SerializeField] private float attackRange = 6f;
    [SerializeField] private float attackCooldown = 2f;

    [Header("Disparo")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip enemyShoot;

    private Animator animator;
    private float attackTimer;
    private bool isAttacking;
    private Vector3 originalScale;

    void Start()
    {
        // guardo el animator del enemigo
        animator = GetComponent<Animator>();

        // guardo la escala original
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (player == null) return;

        attackTimer += Time.deltaTime;

        float distance = Vector2.Distance(transform.position, player.position);

        if (!isAttacking && distance <= attackRange && attackTimer >= attackCooldown)
        {
            Attack();
        }
    }

    void Attack()
    {
        isAttacking = true;
        attackTimer = 0f;

        // mirar hacia el jugador antes de disparar
        LookAtPlayer();

        // cambio al estado de ataque en el animator
        if (animator != null)
        {
            animator.SetBool(IsAttackingParam, true);
        }

        // disparo la bala
        Shoot();

        // vuelvo a caminar al poco tiempo
        Invoke(nameof(StopAttack), 0.5f);
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        EnemyBullet bulletScript = bullet.GetComponent<EnemyBullet>();

        if (bulletScript != null)
        {
            float direction = transform.localScale.x > 0 ? 1f : -1f;
            bulletScript.SetDirection(direction);
        }
        
        if (audioSource != null && enemyShoot != null)
        {
            audioSource.PlayOneShot(enemyShoot);
        }
        
    }

    void StopAttack()
    {
        isAttacking = false;

        if (animator != null)
        {
            animator.SetBool(IsAttackingParam, false);
        }
    }

    void LookAtPlayer()
    {
        if (player.position.x > transform.position.x)
        {
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }
        else
        {
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }
    }

    public bool IsAttacking()
    {
        return isAttacking;
    }
}