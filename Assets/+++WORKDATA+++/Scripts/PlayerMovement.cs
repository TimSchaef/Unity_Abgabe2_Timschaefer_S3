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

    // Original-Skalierung merken (damit Flip nicht die Größe ändert)
    private Vector3 originalScale;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        // Für flüssigere Bewegung im Game-View
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        originalScale = transform.localScale;
    }

    private void Update()
    {
        // Nur Input hier holen – KEINE Physik!
        float moveX = Input.GetAxisRaw("Horizontal");
        movementInput = new Vector2(moveX, 0f);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // Sprung: erst Y-Geschwindigkeit nullen, dann Impuls
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private void FixedUpdate()
    {
        // Boden-Check im Physik-Takt
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                whatIsGround
            );
        }

        // Physikalische Bewegung
        rb.linearVelocity = new Vector2(movementInput.x * moveSpeed, rb.linearVelocity.y);

        // Flip an die aktuelle Physik-Geschwindigkeit koppeln
        HandleFlip(rb.linearVelocity.x);
    }

    private void HandleFlip(float velocityX)
    {
        // Wenn fast 0 → nicht flippen (kein Flackern beim Stehen)
        if (Mathf.Abs(velocityX) < 0.01f)
            return;

        float dir = Mathf.Sign(velocityX); // -1 links, 1 rechts

        // Nur das Vorzeichen der X-Skala ändern, Y/Z bleiben gleich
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










