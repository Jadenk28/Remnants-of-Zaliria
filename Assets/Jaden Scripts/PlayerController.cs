using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput), typeof(TouchingDirections))]
public class PlayerController : MonoBehaviour
{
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
            animator.SetBool(AnimationStrings.isMoving, value);
        }
    }

    public float currentMoveSpeed
    {
        get
        {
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



    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        runAction = GetComponent<PlayerInput>().actions["Run"];
        touchingDirections = GetComponent<TouchingDirections>();
        animator.ResetTrigger(AnimationStrings.attackTrigger);
        animator.SetBool(AnimationStrings.canMove, true);
    }

    private void Update()
    {
        if (_attackRequested)
        {
            bool attackIsPlaying = animator.GetCurrentAnimatorStateInfo(0).IsName("PlayerAttack_1")
                || (animator.IsInTransition(0) && animator.GetNextAnimatorStateInfo(0).IsName("PlayerAttack_1"));
            if (attackIsPlaying)
                _attackAnimationStarted = true;
            else if (_attackAnimationStarted)
            {
                _attackRequested = false;
                _attackAnimationStarted = false;
            }
        }

        animator.SetBool(AnimationStrings.canMove, !_attackRequested);
    }


    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * currentMoveSpeed, rb.linearVelocity.y);
        
        //Switches player between falling and rising
        animator.SetFloat(AnimationStrings.yVelocity, rb.linearVelocity.y);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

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
    }

    public void OnRun(InputAction.CallbackContext context)
    {
       if(context.started)
        {
            isRunning = true;

        }else if(context.canceled)
        isRunning = false;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        //TODO Check if alive as well
        if (context.started && touchingDirections.IsGrounded && canMove) 
        {
            animator.SetTrigger(AnimationStrings.jumpTrigger);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpImpulse);
        }
    }

    //Press J to attack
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
    
