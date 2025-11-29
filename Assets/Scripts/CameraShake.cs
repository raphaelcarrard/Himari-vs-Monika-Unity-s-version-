using UnityEngine;

public class CameraShake : MonoBehaviour
{

    public float duration = 0.2f;
    public float magnitude = 0.25f;

    private float shakeTimer = 0f;
    private Vector3 originalPos;

    void Awake()
    {
        originalPos = transform.localPosition;
    }

    public void Shake()
    {
        shakeTimer = duration;
    }

    void LateUpdate()
    {
        if (shakeTimer > 0)
        {
           float x = Random.Range(-1f, 1f) * magnitude;
           float y = Random.Range(-1f, 1f) * magnitude;
           transform.localPosition = originalPos + new Vector3(x, y, 0f);
           shakeTimer -= Time.deltaTime;
        }
        else
        {
            transform.localPosition = originalPos;
        }
    }
}
