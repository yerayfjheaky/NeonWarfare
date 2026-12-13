using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifeTime = 2f;
    [SerializeField] private int damage = 1;

    private Rigidbody2D rb;
    private float direction = 1f;

    void Start()
    {
        // cojo el rigidbody de la bala
        rb = GetComponent<Rigidbody2D>();

        // la muevo hacia donde toque
        rb.linearVelocity = new Vector2(speed * direction, 0f);

        // la destruyo después de un tiempo
        Destroy(gameObject, lifeTime);
    }

    public void SetDirection(float dir)
    {
        // esto lo usa el player para saber hacia dónde disparar
        direction = dir;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // si la bala toca un enemigo, le hace daño
        if (collision.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = collision.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            // destruyo la bala al golpear
            Destroy(gameObject);
        }
    }
}