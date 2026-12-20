using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ExitPortal : MonoBehaviour
{
    private bool isUnlocked = false;
    private SpriteRenderer spriteRenderer;
    private Light2D portalLight;
    private Animator animator;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        portalLight = GetComponent<Light2D>();
        animator = GetComponent<Animator>();
        LockPortal();
    }

    public void LockPortal()
    {
        isUnlocked = false;
        if (spriteRenderer != null)
            spriteRenderer.color = new Color(0.35f, 0.35f, 0.4f, 0.7f);
        if (portalLight != null)
            portalLight.intensity = 0.15f;
        if (animator != null)
            animator.speed = 0.2f;
    }

    public void UnlockPortal()
    {
        isUnlocked = true;
        if (spriteRenderer != null)
            spriteRenderer.color = Color.white;
        if (portalLight != null)
            portalLight.intensity = 2.2f;
        if (animator != null)
            animator.speed = 1f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isUnlocked) return;

        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CompleteLevel();
            }
        }
    }
}
