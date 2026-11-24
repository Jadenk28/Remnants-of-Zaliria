
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput), typeof(TouchingDirections))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float airWalkSpeed = 10f;
    public float jumpImpulse = 10f;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float staminaDrainRate = 20f;
    public float staminaRegenRate = 15f;
    public Slider staminaSlider;

    private float currentStamina;
    private bool runHeld;
    private bool sprintExhausted;

    private Vector2 moveInput;
    private Rigidbody2D rb;
    private Animator animator;
    private TouchingDirections touchingDirections;
    private InputAction runAction;

    public bool _isFacingRight = true;

    public bool isFacingRight
    {
        get { return _isFacingRight; }
        private set
        {
            if (_isFacingRight != value)
            {
                Vector3 scale = transform.localScale;
                scale.x = -scale.x;
                transform.localScale = scale;
            }

            _isFacingRight = value;
        }
    }

    [SerializeField] private bool _isMoving = false;

    public bool isMoving
    {
        get { return _isMoving; }
        private set
        {
            _isMoving = value;

            if (animator != null)
                animator.SetBool(AnimationStrings.isMoving, value);
        }
    }

    [SerializeField] private bool _isRunning = false;

    public bool isRunning
    {
        get { return _isRunning; }
        private set
        {
            _isRunning = value;

            if (animator != null)
                animator.SetBool(AnimationStrings.isRunning, value);
        }
    }

    public float currentMoveSpeed
    {
        get
        {
            if (!isMoving || touchingDirections.IsOnWall)
                return 0f;

            if (!touchingDirections.IsGrounded)
                return airWalkSpeed;

            return isRunning ? runSpeed : walkSpeed;
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        touchingDirections = GetComponent<TouchingDirections>();

        runAction = GetComponent<PlayerInput>().actions["Run"];

        currentStamina = maxStamina;
    }

    private void Start()
    {
        if (staminaSlider != null)
        {
            staminaSlider.maxValue = maxStamina;
            staminaSlider.value = currentStamina;
        }
    }

    private void OnEnable()
    {
        if (runAction != null)
        {
            runAction.started += OnRun;
            runAction.performed += OnRun;
            runAction.canceled += OnRun;
        }
    }

    private void OnDisable()
    {
        if (runAction != null)
        {
            runAction.started -= OnRun;
            runAction.performed -= OnRun;
            runAction.canceled -= OnRun;
        }
    }

    private void Update()
    {
        bool wantsToSprint =
            runHeld && isMoving && touchingDirections.IsGrounded
            && !touchingDirections.IsOnWall;

        if (wantsToSprint && !sprintExhausted)
        {
            currentStamina -= staminaDrainRate * Time.deltaTime;

            if (currentStamina <= 0f)
            {
                currentStamina = 0f;
                sprintExhausted = true;
            }
        }
        else
        {
            currentStamina += staminaRegenRate * Time.deltaTime;
        }

        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);

        if (sprintExhausted && currentStamina >= maxStamina)
            sprintExhausted = false;

        isRunning = wantsToSprint && !sprintExhausted;

        if (staminaSlider != null)
            staminaSlider.value = currentStamina;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveInput.x * currentMoveSpeed,
            rb.linearVelocity.y
        );

        if (animator != null)
            animator.SetFloat(AnimationStrings.yVelocity, rb.linearVelocity.y);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        isMoving = moveInput != Vector2.zero;
        SetFacingDirection(moveInput);
    }

    private void SetFacingDirection(Vector2 input)
    {
        if (input.x > 0 && !isFacingRight)
            isFacingRight = true;
        else if (input.x < 0 && isFacingRight)
            isFacingRight = false;
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        runHeld = context.ReadValueAsButton();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started && touchingDirections.IsGrounded)
        {
            if (animator != null)
                animator.SetTrigger(AnimationStrings.jump);

            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpImpulse
            );
        }
    }
}
