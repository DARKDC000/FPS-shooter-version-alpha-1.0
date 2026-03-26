using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerHealth))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 6f;
    public float sprintSpeed = 12f;
    public float crouchSpeed = 3f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    [Header("Crouch")]
    public float crouchHeight = 1.2f;

    [Header("Slide")]
    public float slideSpeed = 14f;
    public float slideDuration = 0.75f;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float staminaDrainRate = 25f;
    public float staminaRegenRate = 15f;

    [Header("Fall Damage")]
    public float fallDamageThreshold = -15f;
    public float fallDamageMultiplier = 2f;

    private CharacterController controller;
    private PlayerHealth playerHealth;
    private Animator animator;

    private Vector3 velocity;
    private float currentStamina;
    private float lastYVelocity;

    private bool isCrouching;
    private bool isSliding;
    private float slideTimer;

    private float standingHeight;
    private float standingCenterY;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerHealth = GetComponent<PlayerHealth>();
        animator = GetComponentInChildren<Animator>(); // Animator on model child

        standingHeight = controller.height;
        standingCenterY = controller.center.y;

        currentStamina = maxStamina;

        if (animator == null)
            Debug.LogError("Animator not found in children!");
    }

    void Update()
    {
        HandleGroundCheck();
        HandleMovement();
        HandleJump();
        ApplyGravity();
        UpdateAnimator();
    }

    // ---------------- GROUND & FALL DAMAGE ----------------
    void HandleGroundCheck()
    {
        bool isGrounded = controller.isGrounded;
        lastYVelocity = velocity.y;

        if (isGrounded)
        {
            if (lastYVelocity < fallDamageThreshold)
            {
                float damage = Mathf.Abs(lastYVelocity) * fallDamageMultiplier;
                playerHealth.TakeDamage(damage);
            }

            if (velocity.y < 0)
                velocity.y = -2f;
        }
    }

    // ---------------- MOVEMENT ----------------
    void HandleMovement()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        bool sprintInput = Input.GetKey(KeyCode.LeftShift);
        bool crouchHeld = Input.GetKey(KeyCode.LeftControl);
        bool crouchPressed = Input.GetKeyDown(KeyCode.LeftControl);

        bool isGrounded = controller.isGrounded;
        bool isSprinting = sprintInput && currentStamina > 0 && z > 0 && !isCrouching;

        if (crouchPressed && isSprinting && isGrounded && !isSliding)
            StartSlide();

        if (isSliding)
        {
            HandleSlide();
            return;
        }

        if (crouchHeld && isGrounded)
            Crouch();
        else
            StandUp();

        float speed = walkSpeed;

        if (isCrouching)
            speed = crouchSpeed;
        else if (isSprinting)
            speed = sprintSpeed;

        if (isSprinting)
            currentStamina -= staminaDrainRate * Time.deltaTime;
        else
            currentStamina += staminaRegenRate * Time.deltaTime;

        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);
    }

    // ---------------- SLIDE ----------------
    void HandleSlide()
    {
        slideTimer -= Time.deltaTime;

        Vector3 slideMove = transform.forward * slideSpeed;
        controller.Move(slideMove * Time.deltaTime);

        if (slideTimer <= 0f)
            StopSlide();
    }

    void StartSlide()
    {
        isSliding = true;
        isCrouching = true;
        slideTimer = slideDuration;

        float heightDiff = standingHeight - crouchHeight;
        controller.height = crouchHeight;
        controller.center = new Vector3(0, standingCenterY - heightDiff / 2f, 0);
    }

    void StopSlide()
    {
        isSliding = false;
    }

    // ---------------- CROUCH ----------------
    void Crouch()
    {
        if (isCrouching) return;

        isCrouching = true;

        float heightDiff = standingHeight - crouchHeight;
        controller.height = crouchHeight;
        controller.center = new Vector3(0, standingCenterY - heightDiff / 2f, 0);
    }

    void StandUp()
    {
        if (!isCrouching || isSliding) return;

        controller.height = standingHeight;
        controller.center = new Vector3(0, standingCenterY, 0);
        isCrouching = false;
    }

    // ---------------- JUMP ----------------
    void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && controller.isGrounded && !isCrouching)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    // ---------------- GRAVITY ----------------
    void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // ---------------- ANIMATOR ----------------
    void UpdateAnimator()
    {
        if (animator == null) return;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector2 input = new Vector2(x, z);
        float inputMagnitude = Mathf.Clamp01(input.magnitude);

        bool sprintInput = Input.GetKey(KeyCode.LeftShift);
        float targetSpeed = sprintInput ? 1f : 0.5f;

        float speedPercent = inputMagnitude * targetSpeed;

        animator.SetFloat("Speed", speedPercent);
    }

    

    // ---------------- UI SUPPORT ----------------
    public float GetStaminaNormalized()
    {
        return currentStamina / maxStamina;
    }

    public void ResetVelocity()
    {
        velocity = Vector3.zero;
    }
}
