using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public int health = 1;
    public float speed = 50f;
    public bool flying = false;
    public float gravity = 1700f;

    [Header("Raycasts")]
    public Transform rayLeft;
    public Transform rayRight;
    public float rayDistance = 0.1f;
    public LayerMask playerMask;
    public LayerMask enemyMask;

    [Header("Animation")]
    public SpriteRenderer sprite;

    [Header("Edge Detection")]
    public Transform groundCheck;
    public float edgeCheckDistance = 0.4f;
    public LayerMask groundMask;
    public LayerMask platformMask;

    private Rigidbody2D rb;
    private Vector2 velocity;
    private int direction = -1;

    public Vector2 groundCheckOffset = new Vector2(2.02f, -2.48f);

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (!flying)
        {
            rb.gravityScale = 0;
        }
    }

    private void FixedUpdate()
    {
        HandleRaycasts();
        if (!GroundAhead())
        {
            direction *= -1;
        }
        HandleMovement();
        UpdateAnimation();
        UpdateGroundCheckPosition();
    }

    private void HandleRaycasts()
    {
        RaycastHit2D hitLeft = Physics2D.Raycast(rayLeft.position, Vector2.left, rayDistance, playerMask | enemyMask);
        if (hitLeft.collider != null)
        {
            if (((1 << hitLeft.collider.gameObject.layer) & playerMask) != 0)
            {
                Player p = hitLeft.collider.GetComponent<Player>();
                if (p != null)
                {
                    p.OnEnemyCollision(-1);
                }
                direction = 1;
            }
            else
            {
                direction = 1;
            }
        }
        RaycastHit2D hitRight = Physics2D.Raycast(rayRight.position, Vector2.right, rayDistance, playerMask | enemyMask);
        if (hitRight.collider != null)
        {
            if (((1 << hitRight.collider.gameObject.layer) & playerMask) != 0)
            {
                Player p = hitRight.collider.GetComponent<Player>();
                if (p != null)
                {
                    p.OnEnemyCollision(1);
                }
                direction = -1;
            }
            else
            {
                direction = -1;
            }
        }
    }

    private bool GroundAhead()
    {
        if (groundCheck == null)
        {
            return true;
        }
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, edgeCheckDistance, groundMask | platformMask);
        return hit.collider != null;
    }

    private void HandleMovement()
    {
        float dt = Time.fixedDeltaTime;
        if (!flying)
        {
            velocity.y += gravity * dt;
            velocity.y *= 0.96f;
            velocity.x = direction * speed;
            rb.linearVelocity = velocity;
        }
        else
        {
            rb.gravityScale = 0;
            rb.linearVelocity = new Vector2(direction * speed * dt, 0);
        }
    }

    private void UpdateAnimation()
    {
        if (sprite != null)
        {
            if (direction > 0)
            {
                sprite.flipX = false;
            }
            else if (direction < 0)
            {
                sprite.flipX = true;
            }
        }
    }

    private void UpdateGroundCheckPosition()
    {
        if (groundCheck == null)
        {
            return;
        }
        float offsetX = groundCheckOffset.x * direction;
        groundCheck.localPosition = new Vector3(offsetX, groundCheckOffset.y, 0f);
    }

    public void Hit(int direction)
    {
        SoundHandler.PlayEnemyHit();
        health -= 1;
        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("InvisibleCollider"))
        {
            direction *= -1;
        }
    }
}
