<<<<<<< HEAD
=======
<<<<<<< HEAD

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
=======
>>>>>>> rescue-work
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem;
<<<<<<< HEAD
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput), typeof(TouchingDirections))]
public class PlayerController : MonoBehaviour
{
<<<<<<< HEAD
=======
<<<<<<< HEAD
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

=======
>>>>>>> rescue-work
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float airWalkSpeed = 10f;
    Vector2 moveInput;
    Rigidbody2D rb;
    Animator animator;
    InputAction runAction;
    [SerializeField] public float jumpImpulse =  10f;
    TouchingDirections touchingDirections;
    private bool _attackRequested;
    private bool _attackAnimationStarted;

  
    
    public bool _isFacingRight = true;
    //Determines if player faces right
<<<<<<< HEAD
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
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

<<<<<<< HEAD
=======
<<<<<<< HEAD
    [SerializeField] private bool _isMoving = false;

    public bool isMoving
=======
>>>>>>> rescue-work


    [SerializeField] private bool _isMoving = false;
     public bool isMoving
<<<<<<< HEAD
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
    {
        get { return _isMoving; }
        private set
        {
            _isMoving = value;
<<<<<<< HEAD
            animator.SetBool(AnimationStrings.isMoving, value);
=======
<<<<<<< HEAD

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
=======
            animator.SetBool(AnimationStrings.isMoving, value);
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
        }
    }

    public float currentMoveSpeed
    {
        get
        {
<<<<<<< HEAD
=======
<<<<<<< HEAD
            if (!canMove || !isMoving || touchingDirections.IsOnWall)
                return 0f;

            if (!touchingDirections.IsGrounded)
                return airWalkSpeed;

            return isRunning ? runSpeed : walkSpeed;
        }
    }

=======
>>>>>>> rescue-work
            if (canMove)
            {
                if (isMoving && !touchingDirections.IsOnWall)
            {
                if (touchingDirections.IsGrounded)
                {
                    if (isRunning)
                    {
                         return runSpeed;
                    }
                    else
                    {
                         return walkSpeed;
                    }
                   
                }else
                {
                    return airWalkSpeed;
                }
            }
            else
            {
                //idle speed is 0
                return 0;
            }
            }
            else
            {
                //MovementLocked
                return 0;
            }
            
           
        }
    }

   

    public bool canMove
    {
        get
        {
            return animator.GetBool(AnimationStrings.canMove);
        } 
    }
    public bool IsAlive
    {
        get
        {
            return animator.GetBool(AnimationStrings.isAlive);
        }
    }

    [SerializeField] private bool _isRunning = false;
    
    
    public bool isRunning
    {
        get 
        { 
            return _isRunning; 
        }
        set
        {
            _isRunning = value;
            animator.SetBool(AnimationStrings.isRunning, value);
        }
    }



<<<<<<< HEAD
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
<<<<<<< HEAD
=======
<<<<<<< HEAD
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
=======
>>>>>>> rescue-work
        runAction = GetComponent<PlayerInput>().actions["Run"];
        touchingDirections = GetComponent<TouchingDirections>();
        animator.ResetTrigger(AnimationStrings.attackTrigger);
        animator.SetBool(AnimationStrings.canMove, true);
<<<<<<< HEAD
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
    }

    private void Update()
    {
<<<<<<< HEAD
=======
<<<<<<< HEAD
        // Teammate's attack animation logic
        if (_attackRequested && animator != null)
        {
            bool attackIsPlaying =
                animator.GetCurrentAnimatorStateInfo(0).IsName("PlayerAttack_1") ||
                (animator.IsInTransition(0) &&
                 animator.GetNextAnimatorStateInfo(0).IsName("PlayerAttack_1"));

=======
>>>>>>> rescue-work
        if (_attackRequested)
        {
            bool attackIsPlaying = animator.GetCurrentAnimatorStateInfo(0).IsName("PlayerAttack_1")
                || (animator.IsInTransition(0) && animator.GetNextAnimatorStateInfo(0).IsName("PlayerAttack_1"));
<<<<<<< HEAD
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
            if (attackIsPlaying)
                _attackAnimationStarted = true;
            else if (_attackAnimationStarted)
            {
                _attackRequested = false;
                _attackAnimationStarted = false;
            }
        }

<<<<<<< HEAD
=======
<<<<<<< HEAD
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
=======
>>>>>>> rescue-work
        animator.SetBool(AnimationStrings.canMove, !_attackRequested);
    }


    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * currentMoveSpeed, rb.linearVelocity.y);
        
        //Switches player between falling and rising
        animator.SetFloat(AnimationStrings.yVelocity, rb.linearVelocity.y);
<<<<<<< HEAD
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
<<<<<<< HEAD
=======
<<<<<<< HEAD
        isMoving = moveInput != Vector2.zero;
        SetFacingDirection(moveInput);
    }

    private void SetFacingDirection(Vector2 input)
    {
        if (input.x > 0 && !isFacingRight)
            isFacingRight = true;
        else if (input.x < 0 && isFacingRight)
            isFacingRight = false;
=======
>>>>>>> rescue-work

        if(IsAlive)
        {
            isMoving = moveInput != Vector2.zero;
            SetFacingDirection(moveInput);
        }else
        {
            isMoving = false;
        }
        
    }
    //Changes direction on player on input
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
<<<<<<< HEAD
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
    }

    public void OnRun(InputAction.CallbackContext context)
    {
<<<<<<< HEAD
=======
<<<<<<< HEAD
        runHeld = context.ReadValueAsButton();
=======
>>>>>>> rescue-work
       if(context.started)
        {
            isRunning = true;

        }else if(context.canceled)
        isRunning = false;
<<<<<<< HEAD
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
    }

    public void OnJump(InputAction.CallbackContext context)
    {
<<<<<<< HEAD
=======
<<<<<<< HEAD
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

=======
>>>>>>> rescue-work
        //TODO Check if alive as well
        if (context.started && touchingDirections.IsGrounded && canMove) 
        {
            animator.SetTrigger(AnimationStrings.jumpTrigger);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpImpulse);
        }
    }

    //Press J to attack
<<<<<<< HEAD
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started && touchingDirections.IsGrounded && canMove)
        {
            _attackRequested = true;
            _attackAnimationStarted = false;
<<<<<<< HEAD
=======
<<<<<<< HEAD

=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
            animator.SetBool(AnimationStrings.canMove, false);
            animator.SetTrigger(AnimationStrings.attackTrigger);
        }
    }
<<<<<<< HEAD
    }
    
=======
<<<<<<< HEAD
}
=======
    }
    
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
