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
        isMoving = moveInput != Vector2.zero;
        SetFacingDirection(moveInput);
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
        if (context.started && touchingDirections.IsGrounded) 
        {
            animator.SetTrigger(AnimationStrings.jump);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpImpulse);
        }
        else
        {
            
        }
    }
    }
    
