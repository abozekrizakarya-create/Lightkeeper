using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 9f;
    public float lifeTime = 2f;
    public int damage = 1;
    public GameObject hitEffectPrefab;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Destroy projectile automatically after lifeTime seconds
        Destroy(gameObject, lifeTime);
    }

    public void SetDirection(Vector2 direction)
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        rb.velocity = direction.normalized * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore the Player and non-blocking triggers (like Crystals or Portal)
        if (other.CompareTag("Player")) return;
        if (other.isTrigger && !other.CompareTag("Enemy")) return;

        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemy = other.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }

        if (other.CompareTag("Wall") || other.CompareTag("Enemy"))
        {
            if (hitEffectPrefab != null)
            {
                GameObject fx = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
                Destroy(fx, 1f);
            }

            Destroy(gameObject);
        }
    }
}
