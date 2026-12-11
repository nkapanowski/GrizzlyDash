using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;
    public float coyoteTime = 0.1f;

    [Header("Ground Check")]
    public Transform groundCheck;          
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Damage")]
    public float invincibleTime = 1.5f;
    public float fallLimitY = -10f;        

    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private float coyoteTimer;
    private float invincibleTimer;
    private Vector3 respawnPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        respawnPoint = transform.position;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Horizontal movement
        float x = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(x * moveSpeed, rb.linearVelocity.y);
        if (x != 0 && sprite != null) sprite.flipX = x < 0;

        // Ground check + coyote time
        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        coyoteTimer = grounded ? coyoteTime : coyoteTimer - Time.deltaTime;

        // Jump
        if ((Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            && coyoteTimer > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            coyoteTimer = 0f;
        }

        // Invincibility flashing
        if (invincibleTimer > 0f)
        {
            invincibleTimer -= Time.deltaTime;
            if (sprite != null) sprite.enabled = Mathf.FloorToInt(invincibleTimer * 10f) % 2 == 0;
        }
        else if (sprite != null) sprite.enabled = true;

        // Fell off the level
        if (transform.position.y < fallLimitY)
        {
            GameManager.Instance.LoseLife();
            Respawn();
        }
    }

    public void TakeDamage()
    {
        if (invincibleTimer > 0f) return;
        invincibleTimer = invincibleTime;
        GameManager.Instance.LoseLife();
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 0.5f); 
    }

    public void Bounce()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 0.7f);
    }

    public void SetCheckpoint(Vector3 point) => respawnPoint = point;

    private void Respawn()
    {
        transform.position = respawnPoint;
        rb.linearVelocity = Vector2.zero;
        invincibleTimer = invincibleTime;
    }
}
