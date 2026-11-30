
using UnityEngine;
<<<<<<< HEAD
=======
<<<<<<< HEAD
using UnityEngine.InputSystem;
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public HealthBar healthBar;
<<<<<<< HEAD
=======
<<<<<<< HEAD
    public GameOverManager gameOverManager;

    private bool isDead = false;
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work

    void Start()
    {
        currentHealth = maxHealth;
<<<<<<< HEAD
        healthBar.SetMaxHealth(maxHealth);
=======
<<<<<<< HEAD
        isDead = false;

        if (healthBar != null)
            healthBar.SetMaxHealth(maxHealth);
=======
        healthBar.SetMaxHealth(maxHealth);
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
    }

    void Update()
    {
<<<<<<< HEAD
=======
<<<<<<< HEAD
        if (isDead || Keyboard.current == null)
            return;

        if (Keyboard.current.bKey.wasPressedThisFrame)
            TakeDamage(20);

        if (Keyboard.current.nKey.wasPressedThisFrame)
            Heal(20);
=======
>>>>>>> rescue-work
        // Press H to take damage
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(20);
        }

        // Press J to heal
        if (Input.GetKeyDown(KeyCode.J))
        {
            Heal(20);
        }
<<<<<<< HEAD
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
    }

    public void TakeDamage(int damage)
    {
<<<<<<< HEAD
        currentHealth = Mathf.Max(0, currentHealth - damage);
        healthBar.SetHealth(currentHealth);
=======
<<<<<<< HEAD
        if (isDead) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (healthBar != null)
            healthBar.SetHealth(currentHealth);

        if (currentHealth <= 0)
            Die();
=======
        currentHealth = Mathf.Max(0, currentHealth - damage);
        healthBar.SetHealth(currentHealth);
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
    }

    public void Heal(int amount)
    {
<<<<<<< HEAD
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        healthBar.SetHealth(currentHealth);
=======
<<<<<<< HEAD
        if (isDead) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);

        if (healthBar != null)
            healthBar.SetHealth(currentHealth);
    }

    void Die()
    {
        isDead = true;

        Debug.Log("PLAYER DIED - GAME OVER");

        if (gameOverManager != null)
        {
            gameOverManager.GameOver();
        }
        else
        {
            Debug.LogError("GameOverManager not assigned!");
        }
=======
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        healthBar.SetHealth(currentHealth);
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
>>>>>>> rescue-work
    }
}
