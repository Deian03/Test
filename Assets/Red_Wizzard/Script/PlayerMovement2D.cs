using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("Double Jump")]
    public int maxJumps = 2;          // 1 săritură de pe sol + 1 în aer (DJump)
    public float doubleJumpForce = 11f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;

    private float moveInput;
    private bool facingRight = true;
    private bool isGrounded;
    private int jumpsRemaining;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        jumpsRemaining = maxJumps;
    }

    void Update()
    {
        moveInput = ReadHorizontalInput();
        HandleFlip();
        CheckGround();
        HandleJump();
        UpdateAnimator();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    float ReadHorizontalInput()
    {
        float x = 0f;
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
        }
        return x;
    }

    bool JumpPressedThisFrame()
    {
        var kb = Keyboard.current;
        return kb != null && kb.spaceKey.wasPressedThisFrame;
    }

    void CheckGround()
    {
        bool wasGrounded = isGrounded;

        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        if (isGrounded && rb.linearVelocity.y <= 0.1f)
        {
            jumpsRemaining = maxJumps;
        }
        else if (wasGrounded && !isGrounded && jumpsRemaining == maxJumps)
        {
            jumpsRemaining = maxJumps - 1;
        }
    }

    void HandleJump()
    {
        if (JumpPressedThisFrame() && jumpsRemaining > 0)
        {
            bool isDJump = !isGrounded;
            float force = isDJump ? doubleJumpForce : jumpForce;

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, force);
            jumpsRemaining--;

            if (isDJump && anim != null)
            {
                anim.ResetTrigger("DJump");
                anim.SetTrigger("DJump");
            }
        }
    }

    void HandleFlip()
    {
        if (moveInput > 0 && !facingRight)
        {
            Flip();
        }
        else if (moveInput < 0 && facingRight)
        {
            Flip();
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }

    void UpdateAnimator()
    {
        if (anim == null) return;
        anim.SetFloat("Speed", Mathf.Abs(moveInput));
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}