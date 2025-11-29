using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityStandardAssets.CrossPlatformInput;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    
    [Header("Movement")]
    public float moveSpeedReg = 7.5f;       
    public float moveSpeedRun = 15f;
    public float friction = 0.5f;           
    public float airSpeedReg = 2.5f;
    public float airSpeedRun = 5f;
    public float jumpSpeed = 7.5f;
    public float airResistance = 0.8f;
    public float gravityScale = 1f;         

    [Header("Timing (seconds)")]
    public float invincibilityDuration = 1.25f;
    public float timeBetweenInvincibilityBlinks = 0.08f; 
    public float jumpContinueLimit = 0.25f;  
    public float coyoteTime = 0.075f;        

    [Header("Bounce")]
    public float xHurtBounceSpeed = 6.5f;
    public float yHurtBounceSpeed = 5f;
    public float xAttackBounceSpeed = 0f;
    public float yAttackBounceSpeed = 5f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform bulletSpawn;
    public float timeBetweenShots = 0.25f;
    public Vector2 bulletSpawnOffset = new Vector2(1f, 0);

    [Header("Health / UI")]
    public int maxHealth = 3;
    [Tooltip("Image components for hearts, order: 1,2,3")]
    public Image heart1;
    public Image heart2;
    public Image heart3;
    public Sprite fullHeart;
    public Sprite emptyHeart;
    public TextMeshProUGUI powerDropCountText;

    [Header("Raycasts (assign Transforms)")]
    public Transform downLeft;
    public Transform downRight;
    public Transform upLeft;
    public Transform upRight;
    public Transform groundCheck;
    public float raycastDistance = 0.1f;

    [Header("Misc")]
    public Animator playerAnimator;
    public CameraShake cameraShake;
    public LayerMask groundMask;
    public LayerMask platformMask;
    public Collider2D mainCollider;


    private Rigidbody2D rb;
    private Vector2 velocity;
    private Vector2 bounce = Vector2.zero;
    private float lastGroundedTime = -999f;
    private float lastJumpPressedTime = -999f;
    private float jumpContinueTimer = 0f;
    private bool hasLanded = false;
    private bool isDead = false;
    private float invincibleUntil = -1f;
    private float nextShootTime = -1f;
    private int health;
    private int powerCount = 0;
    private bool facingRight = true;
    private Transform platformParent;
    private Vector3 lastPlatformPosition;
    private bool onMovingPlatform = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.freezeRotation = true;
        rb.gravityScale = gravityScale;
        if (mainCollider == null)
        {
            mainCollider = GetComponent<Collider2D>();
        }
        health = maxHealth;
        powerCount = Global.powerCount;
        UpdatePowerCountUI();
        UpdateHeartsUI();
        SoundHandler.UpdateVolume();
    }

    void Update()
    {
        if (isDead)
        {
            return;
        }

        float h = Input.GetAxisRaw("Horizontal");
        if (h > 0.1f)
        {
            GetComponentInChildren<SpriteRenderer>().flipX = false;
            facingRight = true;
        }
        else if (h < -0.1f)
        {
            GetComponentInChildren<SpriteRenderer>().flipX = true;
            facingRight = false;
        }
        UpdateBulletSpawnPosition();
        bool runPressed = CrossPlatformInputManager.GetButton("Run") || Input.GetKey(KeyCode.LeftShift);
        bool jumpPressed = CrossPlatformInputManager.GetButtonDown("Jump");
        bool shootPressed = CrossPlatformInputManager.GetButton("Shoot");
        if (jumpPressed)
        {
            lastJumpPressedTime = Time.time;
        }
        if (shootPressed && Time.time >= nextShootTime && powerCount > 0)
        {
            DoShoot();
        }
        playerAnimator?.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        playerAnimator?.SetFloat("VerticalSpeed", rb.linearVelocity.y);
        playerAnimator?.SetBool("IsOnFloor", IsGrounded());
        if (Time.time < invincibleUntil)
        {
            float t = (Time.time * (1f / timeBetweenInvincibilityBlinks));
            bool visible = ((int)t % 2) == 0;
            SetSpriteVisible(visible);
        }
        else
        {
            SetSpriteVisible(true);
        }
    }

    void FixedUpdate()
    {
        if (isDead)
        {
            return;
        }
        HandleMovingPlatform();
        float dt = Time.fixedDeltaTime;
        float inputH = CrossPlatformInputManager.GetAxisRaw("Horizontal");
	if (inputH > 0.1f)
        {
            GetComponentInChildren<SpriteRenderer>().flipX = false;
            facingRight = true;
        }
        else if (inputH < -0.1f)
        {
            GetComponentInChildren<SpriteRenderer>().flipX = true;
            facingRight = false;
        }
        bool running = CrossPlatformInputManager.GetButton("Run") || Input.GetKey(KeyCode.LeftShift);
        float targetMoveSpeed = running ? moveSpeedRun : moveSpeedReg;
        float targetAirSpeed = running ? airSpeedRun : airSpeedReg;
        if (IsGrounded())
        {
            lastGroundedTime = Time.time;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * (1f - friction * dt * 60f), rb.linearVelocity.y);
            float inputSpeed = inputH * targetMoveSpeed;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x + inputSpeed * dt, rb.linearVelocity.y);
            if (Mathf.Abs(inputSpeed) > 0.01f)
            {
                SoundHandler.PlayWalk();
            }
        }
        else
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * airResistance, rb.linearVelocity.y);
            float inputSpeed = inputH * targetAirSpeed;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x + inputSpeed * dt, rb.linearVelocity.y);
        }
        TrySnapToGround();
        bool bufferedJump = (Time.time - lastJumpPressedTime) <= 0.12f;
        bool canJump = (Time.time - lastGroundedTime) <= coyoteTime;
        if (bufferedJump && canJump)
        {
            DoJump();
            lastJumpPressedTime = -999f;
            jumpContinueTimer = Time.time;
        }
        if (CrossPlatformInputManager.GetButton("Jump") && (Time.time - jumpContinueTimer) <= jumpContinueLimit)
        {
            if (rb.linearVelocity.y < jumpSpeed)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
            }
        }
        if (bounce.sqrMagnitude > 0.001f)
        {
            rb.linearVelocity += bounce;
            bounce = Vector2.zero;
        }
    }

    private void HandleMovingPlatform()
    {
        if (onMovingPlatform && platformParent != null)
        {
            Vector3 platformDelta = platformParent.position - lastPlatformPosition;
            if (platformDelta != Vector3.zero)
            {
                rb.MovePosition(rb.position + (Vector2)platformDelta);
            }
            lastPlatformPosition = platformParent.position;
        }
    }

    public void SetOnMovingPlatform(Transform platform, bool isOnPlatform)
    {
        if (isOnPlatform)
        {
            platformParent = platform;
            lastPlatformPosition = platform.position;
            onMovingPlatform = true;
            rb.gravityScale = 34f;
        }
        else
        {
            platformParent = null;
            onMovingPlatform = false;
            rb.gravityScale = gravityScale;
        }
    }

    private void UpdateBulletSpawnPosition()
    {
        if (bulletSpawn == null)
        { 
            return;
        }
        float offsetX = bulletSpawnOffset.x * (facingRight ? 1 : -1); 
        bulletSpawn.localPosition = new Vector3(offsetX, bulletSpawnOffset.y, 0f); }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, raycastDistance, groundMask | platformMask);
    }

    private void TrySnapToGround()
    {
        
        if (rb.linearVelocity.y <= 0.5f)
        {
            Vector2 originL = downLeft.position;
            Vector2 originR = downRight.position;
            RaycastHit2D hit = Physics2D.Raycast(originL, Vector2.down, raycastDistance * 2f, groundMask | platformMask);
            if (!hit)
            {
                hit = Physics2D.Raycast(originR, Vector2.down, raycastDistance * 2f, groundMask | platformMask);
            }
            if (hit)
            {
                float currentBottom = transform.position.y;
                float targetY = hit.point.y + (mainCollider.bounds.extents.y - 0.01f);
                float delta = targetY - currentBottom;
                if (delta < 0.1f && delta > -0.5f)
                {
                    transform.position = new Vector3(transform.position.x, transform.position.y + delta, transform.position.z);
                    if (rb.linearVelocity.y < 0f) rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                }
            }
        }
    }

    private void DoJump()
    {
        SoundHandler.PlayJump();
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
    }

    private void DoShoot()
    {
        SoundHandler.PlayShoot();
        powerCount = Mathf.Max(0, powerCount - 1);
        UpdatePowerCountUI();
        nextShootTime = Time.time + timeBetweenShots;
        if (bulletPrefab != null && bulletSpawn != null)
        {
            GameObject b = Instantiate(bulletPrefab, bulletSpawn.position, Quaternion.identity);
            Bullet bulletScript = b.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                int dir = facingRight ? 1 : -1;
                bulletScript.direction = dir;
            }
        }
    }

    public void Hit(int direction)
    {
        if (Time.time > invincibleUntil)
        {
            SoundHandler.PlayPlayerHit();
            invincibleUntil = Time.time + invincibilityDuration;
            health -= 1;
            if (health <= 0)
            {
                Die();
            }
            bounce = new Vector2(direction * xHurtBounceSpeed, -yHurtBounceSpeed);
            cameraShake?.Shake();
            UpdateHeartsUI();
            StartCoroutine(InvincibilityBlinkCoroutine());
        }
    }

    public void CollectDrop()
    {
        SoundHandler.PlayDrop();
        powerCount++;
        UpdatePowerCountUI();
        Global.powerCount = powerCount;
    }

    private void Die(int cause = 0)
    {
        if (isDead)
        {
            return;
        }
        isDead = true;
        if (cause == 1)
        {
            SoundHandler.PlayGreenLiquidLose();
        }
        else
        {
            SoundHandler.PlayLose();
        }
        Destroy(gameObject);
        Global.powerCount = 0;
        Global.SaveToFile();
        FindFirstObjectByType<WinLoseUI>().OnLose();
    }

    private void UpdateHeartsUI()
    {
        if (heart1) heart1.sprite = (health >= 1) ? fullHeart : emptyHeart;
        if (heart2) heart2.sprite = (health >= 2) ? fullHeart : emptyHeart;
        if (heart3) heart3.sprite = (health >= 3) ? fullHeart : emptyHeart;
    }

    private void UpdatePowerCountUI()
    {
        if (powerDropCountText)
        {
            powerDropCountText.text = powerCount.ToString();
        }
        Global.powerCount = powerCount;
    }

    private IEnumerator InvincibilityBlinkCoroutine()
    {
        float tEnd = Time.time + invincibilityDuration;
        while (Time.time < tEnd)
        {
            SetSpriteVisible(false);
            yield return new WaitForSeconds(timeBetweenInvincibilityBlinks);
            SetSpriteVisible(true);
            yield return new WaitForSeconds(timeBetweenInvincibilityBlinks);
        }
        SetSpriteVisible(true);
    }

    private void SetSpriteVisible(bool visible)
    {
        if (playerAnimator != null)
        {
            playerAnimator.enabled = true;
        }
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.enabled = visible;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("GreenLiquid"))
        {
            health = 0;
            UpdateHeartsUI();
            Die(1);
        }

        if (collision.CompareTag("DeathPlane"))
        {
            health = 0;
            UpdateHeartsUI();
            Die(0);
        }
    }

    public void OnEnemyCollision(int direction)
    {
        Hit(direction);
    }
}
