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

    [Header("Camera shake při dashi")]
    public CameraShake cameraShake;
    public float shakeDuration = 0.15f;
    public float shakeMagnitude = 0.1f;

    Rigidbody2D rb;
    Animator anim;

    Vector2 input;
    Vector2 lastInput = Vector2.down;   // na začátku hry kouká postava dolů
    Vector2 dashDir;
    bool isRunning;
    bool isDashing;
    float dashTimeLeft;
    float cooldownLeft;

    // Názvy musí přesně sedět s parametry v Animatoru
    static readonly int InputXHash = Animator.StringToHash("InputX");
    static readonly int InputYHash = Animator.StringToHash("InputY");
    static readonly int LastInputXHash = Animator.StringToHash("LastInputX");
    static readonly int LastInputYHash = Animator.StringToHash("LastInputY");
    static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");

    static readonly int IsDashingHash = Animator.StringToHash("IsDashing");
    static readonly int IsRunningHash = Animator.StringToHash("IsRunning");

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();

        if (anim == null)
            Debug.LogWarning("PlayerMovement2D: Na hráči ani jeho potomcích není Animator!");
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        // WASD + šipky
        float x = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f)
                - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
        float y = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1f : 0f)
                - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1f : 0f);
        input = new Vector2(x, y).normalized;

        isRunning = kb.leftShiftKey.isPressed;
        cooldownLeft -= Time.deltaTime;

        // Dash (mezerník) – jen když se hýbe, nedashuje a nemá cooldown
        if (kb.spaceKey.wasPressedThisFrame && !isDashing && cooldownLeft <= 0f && input != Vector2.zero)
        {
            isDashing = true;
            dashTimeLeft = dashDuration;    
            cooldownLeft = dashCooldown;
            dashDir = input;

            if (cameraShake != null) cameraShake.Shake(shakeDuration, shakeMagnitude);
        }

        if (isDashing)
        {
            dashTimeLeft -= Time.deltaTime;
            if (dashTimeLeft <= 0f) isDashing = false;
        }

        UpdateAnimation();
    }

    void UpdateAnimation()
    {
        if (anim == null) return;

        Vector2 moveDir = isDashing ? dashDir : input;
        bool isWalking = moveDir != Vector2.zero;

        // Běží jen když drží Shift A ZÁROVEŇ se hýbe (samotný Shift nestačí)
        bool isRunningAnim = isRunning && input != Vector2.zero;

        if (isWalking) lastInput = moveDir;

        anim.SetFloat(InputXHash, moveDir.x);
        anim.SetFloat(InputYHash, moveDir.y);
        anim.SetFloat(LastInputXHash, lastInput.x);
        anim.SetFloat(LastInputYHash, lastInput.y);
        anim.SetBool(IsWalkingHash, isWalking);
        anim.SetBool(IsDashingHash, isDashing);
        anim.SetBool(IsRunningHash, isRunningAnim);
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