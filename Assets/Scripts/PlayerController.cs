using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace Remnants.Zaliria
{
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float sprintSpeed = 9f;

    public float maxStamina = 100f;
    public float currentStamina = 100f;
    public float staminaDrain = 25f;
    public float staminaRegen = 15f;
    Vector2 movementInput;
    public float CurrentMovementSpeed { get
        {
            if (IsMoving)
            {
                if(IsRunning)
                {
                    return sprintSpeed;
                }else 
                {
                    return walkSpeed;
                }
        }else 
        {
            // Player is not moving (idle)
            return 0;
        }
    }}

   // public Slider staminaBar;
    Animator animator;

    [SerializeField] // to see in inspector
    private bool _isMoving = false;

    public bool IsMoving { get
        {
            return _isMoving;
        }  set
        {
            _isMoving = value;
            animator.SetBool("IsMoving", value);
        } 
        }

    [SerializeField] // to see in inspector
    private bool _isRunning = false;
    public bool IsRunning { get
        {
            return _isRunning;
        }  set
        {
            _isRunning = value;
            animator.SetBool("IsRunning", value);
        } }

    public bool _isFacingRight = true;
    public bool isFacingRight { get { return _isFacingRight;} private set {
        if(_isFacingRight != value)
            {
                // Flip the character's facing direction
                transform.localScale *= new Vector2(-1, 1);
            }
            _isFacingRight = value;
        } }

    Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        currentStamina = maxStamina;

        // if (staminaBar != null)
        // {
        //     staminaBar.minValue = 0;
        //     staminaBar.maxValue = maxStamina;
        //     staminaBar.value = currentStamina;
        // }
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void FixedUpdate()
    {
        // Handle movement logic here
        rb.linearVelocity = new Vector2(movementInput.x * CurrentMovementSpeed, movementInput.y);
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
        IsMoving = movementInput != Vector2.zero;

        SetFacingDirection(movementInput);
    }

    private void SetFacingDirection(Vector2 movementInput)
    {
        if (movementInput.x > 0 && !isFacingRight)
    {
        // Player is moving right
        isFacingRight = true;
    }
    else if (movementInput.x < 0 && isFacingRight)
    {
        // Player is moving left
        isFacingRight = false;
    }
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            IsRunning = true;
        }
        else if (context.canceled)
        {
            IsRunning = false;
        }
    }
}
}
