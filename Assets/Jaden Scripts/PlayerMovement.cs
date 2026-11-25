using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float sprintSpeed = 9f;

    public float maxStamina = 100f;
    public float currentStamina = 100f;
    public float staminaDrain = 25f;
    public float staminaRegen = 15f;

    public Slider staminaBar;

    private Rigidbody2D rb;
    private Vector2 movement;
    private bool isSprinting;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        currentStamina = maxStamina;

        if (staminaBar != null)
        {
            staminaBar.minValue = 0;
            staminaBar.maxValue = maxStamina;
            staminaBar.value = currentStamina;
        }
    }

    void Update()
    {
        movement = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;

        bool moving = movement.sqrMagnitude > 0f;
        bool wantsToSprint = Input.GetKey(KeyCode.LeftShift);

        isSprinting = wantsToSprint && moving && currentStamina > 0f;

        if (isSprinting)
        {
            currentStamina -= staminaDrain * Time.deltaTime;
            currentStamina = Mathf.Max(0f, currentStamina);

            if (currentStamina <= 0f)
                isSprinting = false;
        }
        else
        {
            currentStamina += staminaRegen * Time.deltaTime;
            currentStamina = Mathf.Min(maxStamina, currentStamina);
        }

        if (staminaBar != null)
            staminaBar.value = currentStamina;
    }

    void FixedUpdate()
    {
        float speed = isSprinting ? sprintSpeed : moveSpeed;

        rb.MovePosition(
            rb.position + movement * speed * Time.fixedDeltaTime
        );
    }
}