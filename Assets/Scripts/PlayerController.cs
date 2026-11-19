using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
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
            {
                return 0f;
            }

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
        UpdateAnimation();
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

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * currentMoveSpeed * Time.fixedDeltaTime, rb.linearVelocity.y);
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
        isRunning = context.started || context.performed;
    }

    private void UpdateAnimation()
    {
        if (animator == null)
        {
            return;
        }

        string animation = !isMoving ? "Player_idle" : isRunning ? "Player_run" : "player_walk";
        if (currentAnimation != animation)
        {
            animator.Play(animation);
            currentAnimation = animation;
        }
    }
}
