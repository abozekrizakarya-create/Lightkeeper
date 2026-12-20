using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol")]
    public float moveSpeed = 2f;
    public Vector2 patrolOffset = new Vector2(4f, 0f);

    [Header("Damage")]
    public int damage = 1;

    private Vector3 pointA;
    private Vector3 pointB;
    private Vector3 targetPoint;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        pointA = transform.position;
        pointB = transform.position + (Vector3)patrolOffset;
        targetPoint = pointB;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPoint, moveSpeed * Time.deltaTime);

        if (spriteRenderer != null)
        {
            float dx = targetPoint.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.05f)
                spriteRenderer.flipX = dx < 0f;
        }

        if (Vector3.Distance(transform.position, targetPoint) < 0.05f)
        {
            targetPoint = (targetPoint == pointB) ? pointA : pointB;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }
}
