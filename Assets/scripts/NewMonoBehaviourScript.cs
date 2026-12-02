using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float crouchSpeedMultiplier = 0.5f;

    [Header("Salto")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Agacharse (Opcional: ajusta Collider)")]
    [SerializeField] private BoxCollider2D standingCollider;
    [SerializeField] private Vector2 standingSize = new Vector2(0.8f, 1.6f);
    [SerializeField] private Vector2 standingOffset = Vector2.zero;
    [SerializeField] private Vector2 crouchingSize = new Vector2(0.8f, 0.9f);
    [SerializeField] private Vector2 crouchingOffset = new Vector2(0f, -0.35f);

    [Header("Componentes (Opcional)")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;
    private bool isCrouching;
    private bool jumpRequested;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (standingCollider == null)
            standingCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        // 1. Entrada horizontal (A/D o Flechas Izquierda/Derecha)
        moveInput = Input.GetAxisRaw("Horizontal");

        // Voltear sprite según dirección
        if (moveInput > 0.01f && spriteRenderer != null)
            spriteRenderer.flipX = false;
        else if (moveInput < -0.01f && spriteRenderer != null)
            spriteRenderer.flipX = true;

        // Comprobar si está en el suelo
        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // 2. Agacharse (S, Flecha Abajo o Control Izquierdo)
        bool wantsToCrouch = Input.GetKey(KeyCode.S) ||
                              Input.GetKey(KeyCode.DownArrow) ||
                              Input.GetKey(KeyCode.LeftControl);

        bool newCrouchState = wantsToCrouch && isGrounded;
        if (newCrouchState != isCrouching)
        {
            isCrouching = newCrouchState;
            ApplyCrouchCollider();
        }

        // 3. Salto (Espacio o W) — solo si está en el suelo y no está agachado
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) && isGrounded && !isCrouching)
        {
            jumpRequested = true;
        }

        // 4. Parámetros del Animator (si asignaste uno)
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(moveInput));
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetBool("IsCrouching", isCrouching);
        }
    }

    private void FixedUpdate()
    {
        float currentSpeed = isCrouching ? moveSpeed * crouchSpeedMultiplier : moveSpeed;
        rb.linearVelocity = new Vector2(moveInput * currentSpeed, rb.linearVelocity.y);

        if (jumpRequested)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpRequested = false;
        }
    }

    private void ApplyCrouchCollider()
    {
        if (standingCollider == null) return;

        if (isCrouching)
        {
            standingCollider.size = crouchingSize;
            standingCollider.offset = crouchingOffset;
        }
        else
        {
            standingCollider.size = standingSize;
            standingCollider.offset = standingOffset;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}