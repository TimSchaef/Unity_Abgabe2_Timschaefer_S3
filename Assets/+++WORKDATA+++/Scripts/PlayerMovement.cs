using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Bewegung")]
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public Rigidbody2D rb;

    [Header("Boden-Check")]
    public Transform groundCheck;
    public LayerMask whatIsGround;
    public float groundCheckRadius = 0.2f;

    private Vector2 movementInput;
    private bool isGrounded;

    
    private Vector3 originalScale;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

       
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        originalScale = transform.localScale;
    }

    private void Update()
    {
        
        float moveX = Input.GetAxisRaw("Horizontal");
        movementInput = new Vector2(moveX, 0f);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private void FixedUpdate()
    {
        
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                whatIsGround
            );
        }

       
        rb.linearVelocity = new Vector2(movementInput.x * moveSpeed, rb.linearVelocity.y);

        
        HandleFlip(rb.linearVelocity.x);
    }

    private void HandleFlip(float velocityX)
    {
       
        if (Mathf.Abs(velocityX) < 0.01f)
            return;

        float dir = Mathf.Sign(velocityX); 

        
        transform.localScale = new Vector3(
            Mathf.Abs(originalScale.x) * dir,
            originalScale.y,
            originalScale.z
        );
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}










