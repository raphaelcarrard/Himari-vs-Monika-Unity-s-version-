using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("References")]
    public SpriteRenderer spriteRenderer;
    public ParticleSystem particles;

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected)
        {
            return;
        }
        if (collision.CompareTag("Player") && spriteRenderer.enabled)
        {
            Player player = collision.GetComponent<Player>();
            if (player != null)
            {
                collected = true;
                player.CollectDrop();
                if (particles != null)
                {
                    particles.Play();
                }
                spriteRenderer.enabled = false;
                Invoke(nameof(DeleteSelf), 2f);
            }
        }
    }

    private void DeleteSelf()
    {
        Destroy(gameObject);
    }
}
