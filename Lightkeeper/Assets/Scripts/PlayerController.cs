using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Shooting")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float shootCooldown = 0.25f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector2 moveInput;
    private Vector2 lastMoveDirection = Vector2.right;
    private float nextShootTime = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // Read keyboard movement input (WASD / Arrow Keys)
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(moveX, moveY);

        if (moveInput.sqrMagnitude > 1f)
        {
            moveInput.Normalize();
        }

        // Remember last direction for Spacebar shooting
        if (moveInput.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = moveInput.normalized;
        }

        // Flip sprite horizontally based on movement
        if (moveX > 0.01f)
            spriteRenderer.flipX = false;
        else if (moveX < -0.01f)
            spriteRenderer.flipX = true;

        // Update Animator Idle/Walk transition
        if (animator != null)
        {
            animator.SetFloat("Speed", moveInput.sqrMagnitude);
        }

        // Shoot with Left Mouse Click (aimed at mouse) or Spacebar (facing direction)
        if (Time.time >= nextShootTime && Time.timeScale > 0f)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                mouseWorld.z = 0f;
                Vector2 aimDir = ((Vector2)(mouseWorld - firePoint.position)).normalized;
                if (aimDir.sqrMagnitude < 0.001f) aimDir = lastMoveDirection;
                Shoot(aimDir);
            }
            else if (Input.GetKeyDown(KeyCode.Space))
            {
                Shoot(lastMoveDirection);
            }
        }
    }

    private void FixedUpdate()
    {
        rb.velocity = moveInput * moveSpeed;
    }

    private void Shoot(Vector2 direction)
    {
        if (projectilePrefab == null || firePoint == null) return;

        nextShootTime = Time.time + shootCooldown;

        // Instantiate projectile prefab at firePoint
        GameObject boltObj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Projectile bolt = boltObj.GetComponent<Projectile>();
        if (bolt != null)
        {
            bolt.SetDirection(direction);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayShoot();
        }
    }
}
