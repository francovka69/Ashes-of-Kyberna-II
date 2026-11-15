using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runSpeed = 9f;

    [Header("Dash")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.6f;

    Rigidbody2D rb;
    Vector2 input;
    Vector2 dashDir;
    bool isRunning;
    bool isDashing;
    float dashTimeLeft;
    float cooldownLeft;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        // WASD + arrow keys
        float x = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f)
                - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
        float y = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1f : 0f)
                - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1f : 0f);
        input = new Vector2(x, y).normalized;

        isRunning = kb.leftShiftKey.isPressed;

        cooldownLeft -= Time.deltaTime;

        // Start dash (Space), only if moving, not already dashing, and off cooldown
        if (kb.spaceKey.wasPressedThisFrame && !isDashing && cooldownLeft <= 0f && input != Vector2.zero)
        {
            isDashing = true;
            dashTimeLeft = dashDuration;
            cooldownLeft = dashCooldown;
            dashDir = input;
        }

        // Count down the dash
        if (isDashing)
        {
            dashTimeLeft -= Time.deltaTime;
            if (dashTimeLeft <= 0f) isDashing = false;
        }
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            rb.linearVelocity = dashDir * dashSpeed;
        }
        else
        {
            float speed = isRunning ? runSpeed : walkSpeed;
            rb.linearVelocity = input * speed;
        }
    }
}