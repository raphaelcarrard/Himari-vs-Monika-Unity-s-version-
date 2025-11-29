using UnityEngine;

public class Knife : MonoBehaviour
{

    [Header("Stats")]
    public float speed = 5f;
    public int damage = 1;

    [Header("Movement")]
    public int direction = 1;

    [Header("Detection")]
    public LayerMask groundMask;
    public float rayDistance = 0.2f;

    [Header("References")]
    public Transform wallCheck;
    public SpriteRenderer sprite;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    
    private void FixedUpdate()
    {
        Move();
        CheckWall();
    }

    private void Move()
    {
        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
        if (sprite != null)
        {
            sprite.flipX = (direction < 0);
        }
    }

    private void CheckWall()
    {
        RaycastHit2D hit = Physics2D.Raycast(wallCheck.position, Vector2.right * direction, rayDistance, groundMask);
        if (hit.collider != null)
        {
            direction *= -1;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if(player != null)
        {
            player.OnEnemyCollision(direction);
        }
        if (collision.CompareTag("InvisibleCollider"))
        {
            direction *= -1;
        }
    }
}
