
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float staminaDrainRate = 20f;
    public float staminaRegenRate = 15f;
    public Slider staminaSlider;

    private float currentStamina;
    private bool runHeld;
    private bool sprintExhausted;

    Vector2 moveInput;
    Rigidbody2D rb;
    Animator animator;
    InputAction runAction;
    string currentAnimation;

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

    public float currentMoveSpeed
    {
        get
        {
            if (!isMoving)
                return 0f;

            return isRunning ? runSpeed : walkSpeed;
        }
    }

    public bool isMoving
    {
        get { return _isMoving; }
        private set
        {
            _isMoving = value;
            UpdateAnimation();
        }
    }

    [SerializeField] private bool _isRunning = false;

    public bool isRunning
    {
        get { return _isRunning; }
        private set
        {
            _isRunning = value;
            UpdateAnimation();
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        runAction = GetComponent<PlayerInput>().actions["Run"];

        currentStamina = maxStamina;
        UpdateAnimation();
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
        bool wantsToSprint = runHeld && isMoving;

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

        currentStamina = Mathf.Clamp(
            currentStamina, 0f, maxStamina
        );

        if (sprintExhausted && currentStamina >= maxStamina)
        {
            sprintExhausted = false;
        }

        isRunning = wantsToSprint && !sprintExhausted;

        if (staminaSlider != null)
        {
            staminaSlider.value = currentStamina;
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveInput.x * currentMoveSpeed,
            rb.linearVelocity.y
        );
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
        {
            isFacingRight = true;
        }
        else if (input.x < 0 && isFacingRight)
        {
            isFacingRight = false;
        }
    }

    private void OnRun(InputAction.CallbackContext context)
    {
        runHeld = context.ReadValueAsButton();
    }

    private void UpdateAnimation()
    {
        if (animator == null)
            return;

        string animation = !isMoving
            ? "Player_idle"
            : isRunning
                ? "Player_run"
                : "player_walk";

        if (currentAnimation != animation)
        {
            animator.Play(animation);
            currentAnimation = animation;
        }
    }
}
