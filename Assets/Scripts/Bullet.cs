using UnityEngine;

public class Bullet : MonoBehaviour
{

    public float speed = 1000f;
    public int direction = 1;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void Start()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = direction < 0;
        }
        rb.linearVelocity = new Vector2(direction * speed * Time.fixedDeltaTime, 0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var hitObject = collision.GetComponent<IHittable>();
        if (hitObject != null)
        {
            hitObject.Hit(direction);
        }
        else
        {
            var method = collision.GetComponent<MonoBehaviour>();
            if (method != null)
            {
                var hitMethod = method.GetType().GetMethod("Hit");
                if (hitMethod != null)
                {
                    hitMethod.Invoke(method, new object[] { direction });
                }
            }
        }
        Destroy(gameObject);
    }
}
