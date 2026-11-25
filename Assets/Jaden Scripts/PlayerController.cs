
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

    private bool _attackRequested;
    private bool _attackAnimationStarted;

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

    public bool canMove
    {
        get
        {
            return animator != null &&
                   animator.GetBool(AnimationStrings.canMove);
        }
    }

    public float currentMoveSpeed
    {
        get
        {
            if (!canMove || !isMoving || touchingDirections.IsOnWall)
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

        if (animator != null)
        {
            animator.ResetTrigger(AnimationStrings.attackTrigger);
            animator.SetBool(AnimationStrings.canMove, true);
        }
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
        // Teammate's attack animation logic
        if (_attackRequested && animator != null)
        {
            bool attackIsPlaying =
                animator.GetCurrentAnimatorStateInfo(0).IsName("PlayerAttack_1") ||
                (animator.IsInTransition(0) &&
                 animator.GetNextAnimatorStateInfo(0).IsName("PlayerAttack_1"));

            if (attackIsPlaying)
                _attackAnimationStarted = true;
            else if (_attackAnimationStarted)
            {
                _attackRequested = false;
                _attackAnimationStarted = false;
            }
        }

        if (animator != null)
            animator.SetBool(AnimationStrings.canMove, !_attackRequested);

        // Your stamina system
        bool wantsToSprint =
            runHeld && isMoving && canMove &&
            touchingDirections.IsGrounded &&
            !touchingDirections.IsOnWall;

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
        if (context.started && touchingDirections.IsGrounded && canMove)
        {
            if (animator != null)
                animator.SetTrigger(AnimationStrings.jumpTrigger);

            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpImpulse
            );
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started && touchingDirections.IsGrounded && canMove)
        {
            _attackRequested = true;
            _attackAnimationStarted = false;

            animator.SetBool(AnimationStrings.canMove, false);
            animator.SetTrigger(AnimationStrings.attackTrigger);
        }
    }
}
