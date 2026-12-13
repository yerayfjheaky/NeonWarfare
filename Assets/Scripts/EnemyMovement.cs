using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float speed = 2f;

    [Header("Puntos")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    private Transform targetPoint;
    private Vector3 originalScale;
    private EnemyAttack enemyAttack;

    void Start()
    {
        // si no están asignados, intento buscarlos entre los hijos
        if (pointA == null)
        {
            Transform foundPointA = transform.Find("PointA");
            if (foundPointA != null)
            {
                pointA = foundPointA;
            }
        }

        if (pointB == null)
        {
            Transform foundPointB = transform.Find("PointB");
            if (foundPointB != null)
            {
                pointB = foundPointB;
            }
        }

        // si falta alguno, no sigo
        if (pointA == null || pointB == null)
        {
            Debug.LogError("Faltan PointA o PointB en " + gameObject.name);
            enabled = false;
            return;
        }

        // empieza yendo hacia el punto B
        targetPoint = pointB;

        // guardo escala para girar sin romper tamaño
        originalScale = transform.localScale;

        // guardo el script de ataque
        enemyAttack = GetComponent<EnemyAttack>();
    }

    void Update()
    {
        // si está atacando, no se mueve
        if (enemyAttack != null && enemyAttack.IsAttacking())
        {
            return;
        }

        // mover hacia el punto objetivo
        transform.position = Vector2.MoveTowards(transform.position, targetPoint.position, speed * Time.deltaTime);

        // cambiar al otro punto si llega
        if (Mathf.Abs(transform.position.x - targetPoint.position.x) < 0.2f)
        {
            if (targetPoint == pointA)
            {
                targetPoint = pointB;
            }
            else
            {
                targetPoint = pointA;
            }
        }

        // girarse según hacia dónde camina
        if (targetPoint.position.x > transform.position.x)
        {
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }
        else
        {
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }
    }
}