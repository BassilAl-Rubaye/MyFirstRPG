
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;
    public float jumpBufferTime = 0.2f;
    public float coyoteTime = 0.15f;
    public int maxJumps = 2;
    public float dashSpeed = 18f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 0.8f;
    public Transform wallCheck;
    public float wallCheckRadius = 0.2f;
    public float hoverSpeed = 4f;
    public float maxHoverDuration = 0.5f;
    public GameObject meleeEffect;

    private bool isMeleeAttacking;
    private bool hasUsedHover;
    private bool isHovering;
    private float hoverTimer;
    private bool isDashing;
    private float dashTimeCounter;
    private float dashCooldownCounter;
    private float dashDirection;
    private int jumpsRemaining;
    private float coyoteTimeCounter;
    private Rigidbody2D rb;
    private Animator animator;
    private float horizontalInput;
    private SpriteRenderer spriteRenderer;
    private bool isGrounded;
    private float jumpBufferCounter;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        jumpsRemaining = maxJumps;
        hoverTimer = maxHoverDuration;
        if (meleeEffect != null)
        {
            meleeEffect.SetActive(false);
        }
    }

    private void Update()
    {
        HandleMovement();
        HandleDashInput();
        HandleDashTimer();
        HandleSpriteDirection();
        HandleJumpInput();
        HandleGroundCheck();
        HandleAnimations();
        HandleJump();
        HandleJumpRelease();
        HandleHoverInput();
        HandleMeleeAttackInput();
        
    }

    private void FixedUpdate()
    {
        HandlePhysicsMovement();
    }

    private void HandleMovement()
    {
        horizontalInput = 0;

        if(Keyboard.current == null)
            return;
        
        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            horizontalInput = 1;
        }

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            horizontalInput = -1;
        }
        
    }

    private void HandleSpriteDirection()
    {
        if (spriteRenderer == null)
            return;
        if (horizontalInput > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontalInput < 0)
        {
            spriteRenderer.flipX = true;
        } 
    }

    private void HandleDashInput()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.leftShiftKey.wasPressedThisFrame &&
            dashCooldownCounter <= 0f &&
            !isDashing)
        {
            isDashing = true;
            dashTimeCounter = dashDuration;
            dashCooldownCounter = dashCooldown;

            if (horizontalInput != 0)
            {
                dashDirection = horizontalInput;
            }
            else
            {
                dashDirection = spriteRenderer != null && spriteRenderer.flipX ? -1f : 1f;
            }
        }
    }

    private void HandleDashTimer()
    {
        if (isDashing)
        {
            dashTimeCounter -= Time.deltaTime;

            if (dashTimeCounter <= 0f)
            {
                isDashing = false;
            }
        }

        if (dashCooldownCounter > 0f)
        {
            dashCooldownCounter -= Time.deltaTime;
        }
    }

    private void HandleJumpInput()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame ||
            Keyboard.current.wKey.wasPressedThisFrame)
        {
            jumpBufferCounter = jumpBufferTime;
        }

        if (jumpBufferCounter > 0f)
        {
            jumpBufferCounter -= Time.deltaTime;
        }
    }

    private void HandleJumpRelease()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.upArrowKey.wasReleasedThisFrame ||
            Keyboard.current.wKey.wasReleasedThisFrame)
        {
            if (rb.linearVelocity.y > 0 && !isDashing)
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    rb.linearVelocity.y * 0.5f
                );
            }
        }
    }
    private void HandleGroundCheck()
    {
        Collider2D groundHit = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        isGrounded = groundHit != null;

        if (isGrounded && rb.linearVelocity.y <= 0.01f && !isDashing)
        {
            coyoteTimeCounter = coyoteTime;
            jumpsRemaining = maxJumps;
            hoverTimer = maxHoverDuration;
            hasUsedHover = false;
        }
        else
        {
            coyoteTimeCounter = Mathf.Max(
                0f,
                coyoteTimeCounter - Time.deltaTime
            );
        }  
    }   

    private void HandleJump()
    {
        if (jumpBufferCounter > 0f && (coyoteTimeCounter > 0f || jumpsRemaining > 0) && !isDashing)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
            jumpsRemaining--;
        }
    } 

    private void HandleHoverInput()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.isPressed && !isGrounded && !isDashing && (!hasUsedHover || isHovering) &&hoverTimer > 0f)
        {
            isHovering = true;
            hasUsedHover = true;
            hoverTimer -= Time.deltaTime;
        }
        else
        {
            isHovering = false;
        }
    }

    private void HandleMeleeAttackInput()
    {
        if (Keyboard.current == null || animator == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame && !isMeleeAttacking)
        {
            isMeleeAttacking = true;
            animator.SetBool("IsMeleeAttacking", true);
        }
        else
        {
            isMeleeAttacking = false;
        }
    }

    public void FinishMeleeAttack()
    {
        isMeleeAttacking = false;
        animator.SetBool("IsMeleeAttacking", false);
    }

    public void ShowMeleeEffect()
    {
        if (meleeEffect == null)
            return;

        meleeEffect.transform.localPosition = new Vector3(
            spriteRenderer.flipX ? -0.75f : 0.75f,
            0f,
            0f
        );

        meleeEffect.SetActive(true);
    }

    public void HideMeleeEffect()
    {
        if (meleeEffect != null)
            meleeEffect.SetActive(false);
    }

    private void HandlePhysicsMovement()
    {
        if (isDashing)
        {
            rb.linearVelocity = new Vector2(
                dashDirection * dashSpeed,
                0f
            );
        }
        else if (isHovering)
        {
            rb.linearVelocity = new Vector2(
                horizontalInput * moveSpeed,
                hoverSpeed
            );
        }
        else
        {
            rb.linearVelocity = new Vector2(
                horizontalInput * moveSpeed,
                rb.linearVelocity.y
            );
        }
    }

    private void HandleAnimations()
    {
        if (animator == null)
            return;

        animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
        animator.SetBool("IsGrounded", isGrounded);
    }


    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(
                groundCheck.position,
                groundCheckRadius
            );
        }
        if (wallCheck != null)
        {
            Gizmos.color = Color.blue;

            Gizmos.DrawWireSphere(
                wallCheck.position,
                wallCheckRadius
            );
        }
    }
}

