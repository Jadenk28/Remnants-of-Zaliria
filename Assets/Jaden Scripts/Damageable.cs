using UnityEngine;

public class Damageable : MonoBehaviour
{
    Animator animator;

    [SerializeField]
    private int _maxHealth = 100;
    public int MaxHealth { get
        {
            return _maxHealth;
        } set
        {
            _maxHealth = value;
        } 
        } 

    [SerializeField]
    private int _health = 100;

    public int Health { get
        {
            return _health;
        } set
        {
            _health = value;

            if (_health <= 0)
            {
                IsAlive = false;
            }
        } 
        }

    [SerializeField]
    private bool _isAlive = true;
    [SerializeField]
    private bool isInvincible;
    private float timeSinceHit = 0f;
    public float invincibilityDuration = 0.25f; // Duration of invincibility in seconds

    public bool IsAlive { get
        {
            return _isAlive;
        } set
        {
            _isAlive = value;
            animator.SetBool(AnimationStrings.isAlive, value);
            Debug.Log("IsAlive set to: " + value);
        } 
        }

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

private void Update()
    {
        if (isInvincible)
        {
            // Handle invincibility duration and logic here
            if(timeSinceHit > invincibilityDuration)
            {
                isInvincible = false;
                timeSinceHit = 0;
            }

            timeSinceHit += Time.deltaTime;
            
        }
        Hit(10);
    }
public void Hit(int damage)
    {
        if (IsAlive && !isInvincible)
        {
            Health -= damage;
            isInvincible = true;
        }
    }
}
