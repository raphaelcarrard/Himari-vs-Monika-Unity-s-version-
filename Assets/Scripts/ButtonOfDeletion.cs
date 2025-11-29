using UnityEngine;

public class ButtonOfDeletion : MonoBehaviour
{
    [Header("References")]
    public SpriteRenderer spriteRenderer;
    public Sprite buttonDownSprite;
    public ParticleSystem buttonParticles;
    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (activated)
        {
            return;
        }
        if (collision.CompareTag("Player"))
        {
            ActivateButton();
        }
    }

    private void ActivateButton()
    {
        activated = true;
        if (spriteRenderer != null && buttonDownSprite != null)
        {
            spriteRenderer.sprite = buttonDownSprite;
        }
        if (buttonParticles != null)
        {
            buttonParticles.Play();
        }
        Global.hasWon = true;
        Global.goodEnding = true;
        Global.SaveToFile();
    }
}
