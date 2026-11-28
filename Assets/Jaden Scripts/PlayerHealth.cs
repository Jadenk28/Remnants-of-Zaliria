
using UnityEngine;
<<<<<<< HEAD
using UnityEngine.InputSystem;
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public HealthBar healthBar;
<<<<<<< HEAD
    public GameOverManager gameOverManager;

    private bool isDead = false;
=======
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)

    void Start()
    {
        currentHealth = maxHealth;
<<<<<<< HEAD
        isDead = false;

        if (healthBar != null)
            healthBar.SetMaxHealth(maxHealth);
=======
        healthBar.SetMaxHealth(maxHealth);
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
    }

    void Update()
    {
<<<<<<< HEAD
        if (isDead || Keyboard.current == null)
            return;

        if (Keyboard.current.bKey.wasPressedThisFrame)
            TakeDamage(20);

        if (Keyboard.current.nKey.wasPressedThisFrame)
            Heal(20);
=======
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
>>>>>>> 6fadf2d (death animation, enemy animation, detection zone)
    }

    public void TakeDamage(int damage)
    {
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
    }

    public void Heal(int amount)
    {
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
    }
}
