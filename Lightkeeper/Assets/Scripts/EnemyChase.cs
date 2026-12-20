using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [Header("Chase AI")]
    public float moveSpeed = 2.6f;
    public float chaseRange = 5.5f;
    public int damage = 1;

    private Transform player;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void FixedUpdate()
    {
        if (player == null)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= chaseRange)
        {
            Vector2 dir = ((Vector2)(player.position - transform.position)).normalized;
            rb.velocity = dir * moveSpeed;

            if (spriteRenderer != null && Mathf.Abs(dir.x) > 0.05f)
            {
                spriteRenderer.flipX = dir.x < 0f;
            }
        }
        else
        {
            rb.velocity = Vector2.zero;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }
}
