using Unity.VisualScripting;
using UnityEngine;

public class Zombie : Enemy
{
    [Header("PitJumping")]
    [SerializeField] private float edgeCheckDist = 0.1f;
    [SerializeField] private float edgeCheckDepth = 1.0f;
    [SerializeField] private float landingCheckDepth = 2.0f;
    [SerializeField] private float jumpUpVelocity = 7f;
    [SerializeField] private float jumpAcrossVelocity = 3.5f;
    [SerializeField] private float fallCheckDepth = 20f;

    private GroundCheck groundCheck;
    private Collider2D collider;
    private bool isJumping = false;

    protected override void Awake()
    {
        base.Awake();
        groundCheck = GetComponent<GroundCheck>();
        collider = GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        if (isDead || player == null)
        {
            return;
        }
        
        groundCheck.GetIsGrounded(isJumping);
        anim.SetBool("isGrounded", groundCheck.IsGrounded);

        if (isJumping && rb.linearVelocity.y <= 0f && groundCheck.IsGrounded)
        {
            isJumping = false;
        }

        if (isStunned)
        {
            groundCheck.GetIsGrounded(false);

            if (groundCheck.IsGrounded)
            {
                rb.gravityScale = 0f;
                rb.linearVelocity = Vector2.zero;
            }
            else
            {
                rb.gravityScale = normalGravity;
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
            return;
        }

        float dx = player.position.x - rb.position.x;
        float direction = Mathf.Abs(dx) > 0.1f ? Mathf.Sign(dx) : 0f;
        FaceTowards(-dx);

        bool grounded = groundCheck.IsGrounded && !isJumping;

        if (grounded && AtEdge(direction))
        {
            if (CanLandAcross(direction))
            {
                Jump(direction);
                return;
            }

            if (!HasGroundBelow(direction))
            {
                rb.gravityScale = 0f;
                rb.linearVelocity = Vector2.zero;
                return;
            }
        } 
        
        if (grounded)
        {
            rb.gravityScale = 0f;
            Vector2 slopeDir = -Vector2.Perpendicular(groundCheck.GroundNormal).normalized;
            rb.linearVelocity = slopeDir * direction * speed;
        }
        else
        {
            rb.gravityScale = normalGravity;

        if (!isJumping)
        {
            rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
        }
        }
    }

    private Vector2 FeetPosition => new Vector2(collider.bounds.center.x, collider.bounds.min.y + 0.05f);

    private bool AtEdge(float direction)
    {
        Vector2 posCheckOrigin = FeetPosition + Vector2.right * direction * (collider.bounds.extents.x + edgeCheckDist);
        return !Physics2D.Raycast(posCheckOrigin, Vector2.down, edgeCheckDepth, groundLayer);
    }

    private bool CanLandAcross(float direction)
    {
        Vector2 posCheckOrigin = FeetPosition + Vector2.right * direction * (collider.bounds.extents.x + edgeCheckDist + landingCheckDepth);
        return Physics2D.Raycast(posCheckOrigin, Vector2.down, edgeCheckDepth, groundLayer);
    }

    private bool HasGroundBelow(float direction)
    {
        Vector2 origin = FeetPosition + Vector2.right * direction * (collider.bounds.extents.x + edgeCheckDist);
        return Physics2D.Raycast(origin, Vector2.down, fallCheckDepth, groundLayer);
    }

    private void Jump(float direction)
    {
        isJumping = true;
        rb.gravityScale = normalGravity;
        rb.linearVelocity = new Vector2(direction * jumpAcrossVelocity, jumpUpVelocity);
        anim.SetTrigger("JumpTrigger");
    }
}
