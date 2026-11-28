using System.Runtime.CompilerServices;
using NUnit.Framework;
using UnityEngine;

public class TouchingDirections : MonoBehaviour
{

    CapsuleCollider2D touchingCol;
    Animator animator;

    public ContactFilter2D castFilter;
    public float groundDistance = 0.10f;
    public float wallDistance = 0.2f;
    public float ceilingDistance = 0.05f;
    

    RaycastHit2D[] groundHits = new RaycastHit2D[5];
    RaycastHit2D[] wallHits= new RaycastHit2D[5];
    RaycastHit2D[] ceilingHits = new RaycastHit2D[5];

    [SerializeField]
    private bool _isGrounded;

    public bool IsGrounded {get
        {
            return _isGrounded;
        }
        private set
        {
            _isGrounded = value;
            animator.SetBool(AnimationStrings.isGrounded,value);
        }
    }

    public bool _isOnWall;

    public bool IsOnWall
    {
        get
        {
            return _isOnWall;
        }private set
        {
            _isOnWall = value;
            animator.SetBool(AnimationStrings.isOnWall, value);
        }
    }

//Checka if the wall direction is left/right
    public Vector2 wallCheckDirection => gameObject.transform.localScale.x > 0 ? Vector2.right : Vector2.left;

    [SerializeField]
    public bool _isOnCeiling;

    public bool IsOnCeiling
    {
        get
        {
            return _isOnCeiling;
        }private set
        {
            _isOnCeiling = value;
            animator.SetBool(AnimationStrings.isOnCeil, value);
        }
    }

    private void Awake()
    {
        touchingCol = GetComponent<CapsuleCollider2D>();
        animator = GetComponent<Animator>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

   

    void FixedUpdate()
    {
        //Determines if an object is on teh gorund
        IsGrounded = touchingCol.Cast(Vector2.down, castFilter, groundHits, groundDistance ) > 0;
        IsOnWall = touchingCol.Cast(wallCheckDirection, castFilter, wallHits, wallDistance) > 0;
        IsOnCeiling = touchingCol.Cast(Vector2.up, castFilter, ceilingHits, ceilingDistance) > 0;
    }
}
