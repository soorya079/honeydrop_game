using UnityEngine;

public class PandaController : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator animator;
    private bool isGrounded = false;
    private Vector3 originalScale;

    public float moveSpeed = 3f;
    public float jumpForce = 5f;

    // Movement control flags
    private bool moveLeft = false;
    private bool moveRight = false;
    private bool jump = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        originalScale = transform.localScale;
    }

    void Update()
    {
        float movex = 0f;

        if (moveLeft)
            movex = -1f;
        else if (moveRight)
            movex = 1f;

        // Move panda
        rb.velocity = new Vector2(movex * moveSpeed, rb.velocity.y);

        // Set animation
        animator.SetFloat("speed", Mathf.Abs(movex));

        // Flip sprite
        if (movex > 0)
            transform.localScale = new Vector3(originalScale.x, originalScale.y, originalScale.z);
        else if (movex < 0)
            transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);

        // Jump trigger
        if (jump && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isGrounded = false;
            jump = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }

    // ======= UI Button Methods =======

    public void OnLeftButtonDown() => moveLeft = true;
    public void OnLeftButtonUp() => moveLeft = false;

    public void OnRightButtonDown() => moveRight = true;
    public void OnRightButtonUp() => moveRight = false;

    public void OnJumpButtonDown()
    {
        if (isGrounded)
            jump = true;
    }
}
