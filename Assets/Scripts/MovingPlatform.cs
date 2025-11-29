using System;
using System.Collections;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Positions")]
    public Transform pos1;
    public Transform pos2;

    [Header("Movement Settings")]
    public float speed = 7.5f;
    public float pauseAmount = 2f;
    public float arriveThreshold = 0.05f;

    public Rigidbody2D platformRb;
    private Transform target;
    private float pauseTimer = 0f;

    private Vector2 previousPosition;
    public Vector2 movementDelta {  get; private set; }

    void Start()
    {
        platformRb = GetComponentInChildren<Rigidbody2D>();
        platformRb.bodyType = RigidbodyType2D.Kinematic;
        target = pos1;
        previousPosition = platformRb.position;
    }

    
    void FixedUpdate()
    {
        Vector2 newPos = Vector2.MoveTowards(platformRb.position, target.position, speed * Time.fixedDeltaTime);
        platformRb.MovePosition(newPos);
        movementDelta = newPos - previousPosition;
        previousPosition = newPos;
        if (Vector2.Distance(newPos, target.position) <= arriveThreshold)
        {
            pauseTimer += Time.fixedDeltaTime;
            if (pauseTimer >= pauseAmount)
            {
                pauseTimer = 0f;
                target = (target == pos1) ? pos2 : pos1;
            }
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player player = collision.gameObject.GetComponent<Player>();
            if (player != null)
            {
                player.SetOnMovingPlatform(transform, true);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player player = collision.gameObject.GetComponent<Player>();
            if (player != null)
            {
                player.SetOnMovingPlatform(null, false);
            }
        }
    }
}
