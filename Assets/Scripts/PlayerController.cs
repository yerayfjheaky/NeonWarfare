using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 10f;

    [Header("Disparo")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Vector2 standingFirePointLocalPosition = new Vector2(0.8f, 0.1f);
    [SerializeField] private Vector2 crouchingFirePointLocalPosition = new Vector2(0.8f, -0.35f);
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip playerShoot;

    [Header("Plataformas")]
    [SerializeField] private float dropThroughTime = 0.35f;
    [SerializeField] private float dropForce = 5f;

    [Header("Agacharse")]
    [SerializeField] private Vector2 crouchingColliderSize = new Vector2(1.5f, 1.7f);

    [Header("Suelo")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayerMask;

    private Rigidbody2D rb;
    private CapsuleCollider2D playerCollider;
    private Animator animator;

    private bool facingRight = true;
    private bool isDropping;
    private bool isCrouching;

    private Vector3 originalScale;
    private Vector2 standingColliderSize;
    private Vector2 standingColliderOffset;

    private Collider2D currentPlatform;

    public bool IsCrouching => isCrouching;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<CapsuleCollider2D>();
        animator = GetComponentInChildren<Animator>();

        originalScale = transform.localScale;

        // guardo el collider real de pie
        standingColliderSize = playerCollider.size;
        standingColliderOffset = playerCollider.offset;

        // dejo el firepoint en su posición normal al empezar
        UpdateFirePointPosition();
    }

    void Update()
    {
        float move = Input.GetAxisRaw("Horizontal");
        bool isGrounded = CheckIfGrounded();

        // bajar plataforma con S + Espacio
        if (Input.GetKey(KeyCode.S) && Input.GetKeyDown(KeyCode.Space) && isGrounded && !isDropping && currentPlatform != null)
        {
            StartCoroutine(DropThroughCurrentPlatform());
            return;
        }

        // agacharse solo en el suelo
        bool wantsToCrouch = Input.GetKey(KeyCode.S) && isGrounded && !isDropping;

        if (wantsToCrouch)
        {
            if (!isCrouching)
            {
                Crouch();
            }
        }
        else
        {
            if (isCrouching)
            {
                StandUp();
            }
        }

        // movimiento
        if (isCrouching)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);
        }

        // giro
        if (!isCrouching)
        {
            if (move > 0)
            {
                facingRight = true;
                transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
            }
            else if (move < 0)
            {
                facingRight = false;
                transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
            }
        }

        // salto
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isDropping && !isCrouching)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // disparo
        if (Input.GetKeyDown(KeyCode.J))
        {
            Shoot();
        }

        // animator
        if (animator != null)
        {
            animator.SetFloat("speed", Mathf.Abs(move));
            animator.SetBool("isJumping", !isGrounded);
            animator.SetBool("isCrouching", isCrouching);
        }
    }

    private bool CheckIfGrounded()
    {
        if (groundCheck == null) return false;

        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayerMask);
    }

    private void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        Collider2D bulletCollider = bullet.GetComponent<Collider2D>();
        Collider2D playerCol = GetComponent<Collider2D>();

        if (bulletCollider != null && playerCol != null)
        {
            Physics2D.IgnoreCollision(bulletCollider, playerCol);
        }

        Bullet bulletScript = bullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            bulletScript.SetDirection(facingRight ? 1f : -1f);
        }

        if (audioSource != null && playerShoot != null)
        {
            audioSource.PlayOneShot(playerShoot);
        }
    }

    private void Crouch()
    {
        isCrouching = true;

        playerCollider.size = crouchingColliderSize;

        // mantiene los pies en el mismo sitio para no meterse en el suelo
        float standingBottom = standingColliderOffset.y - standingColliderSize.y / 2f;
        float newOffsetY = standingBottom + crouchingColliderSize.y / 2f;

        playerCollider.offset = new Vector2(standingColliderOffset.x, newOffsetY);

        UpdateFirePointPosition();
    }

    private void StandUp()
    {
        isCrouching = false;
        playerCollider.size = standingColliderSize;
        playerCollider.offset = standingColliderOffset;

        UpdateFirePointPosition();
    }

    private void UpdateFirePointPosition()
    {
        if (firePoint == null) return;

        if (isCrouching)
        {
            firePoint.localPosition = new Vector3(
                crouchingFirePointLocalPosition.x,
                crouchingFirePointLocalPosition.y,
                firePoint.localPosition.z
            );
        }
        else
        {
            firePoint.localPosition = new Vector3(
                standingFirePointLocalPosition.x,
                standingFirePointLocalPosition.y,
                firePoint.localPosition.z
            );
        }
    }

    private IEnumerator DropThroughCurrentPlatform()
    {
        isDropping = true;

        if (isCrouching)
        {
            StandUp();
        }

        Collider2D platformToIgnore = currentPlatform;

        if (platformToIgnore != null)
        {
            Physics2D.IgnoreCollision(playerCollider, platformToIgnore, true);
        }

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, -dropForce);

        yield return new WaitForSeconds(dropThroughTime);

        if (platformToIgnore != null)
        {
            Physics2D.IgnoreCollision(playerCollider, platformToIgnore, false);
        }

        isDropping = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Platform"))
        {
            currentPlatform = collision.collider;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Platform"))
        {
            currentPlatform = collision.collider;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider == currentPlatform)
        {
            currentPlatform = null;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}