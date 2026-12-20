using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public float invulnerabilityDuration = 1.0f;

    public int CurrentHealth { get; private set; }

    private SpriteRenderer spriteRenderer;
    private float invulnTimer = 0f;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateHealth(CurrentHealth, maxHealth);
        }
    }

    private void Update()
    {
        if (invulnTimer > 0f)
        {
            invulnTimer -= Time.deltaTime;

            // Simple blink feedback while invulnerable
            if (spriteRenderer != null)
            {
                bool visible = Mathf.FloorToInt(invulnTimer * 12f) % 2 == 0;
                spriteRenderer.color = visible ? Color.white : new Color(1f, 0.4f, 0.4f, 0.6f);
            }

            if (invulnTimer <= 0f && spriteRenderer != null)
            {
                spriteRenderer.color = Color.white;
            }
        }
    }

    public void TakeDamage(int amount)
    {
        if (invulnTimer > 0f || CurrentHealth <= 0) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        invulnTimer = invulnerabilityDuration;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayHurt();
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateHealth(CurrentHealth, maxHealth);
            if (CurrentHealth <= 0)
            {
                GameManager.Instance.LoseGame();
            }
        }
    }
}
