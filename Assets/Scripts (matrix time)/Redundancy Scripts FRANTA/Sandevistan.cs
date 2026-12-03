using UnityEngine;
using UnityEngine.InputSystem;

public class Sandevistan : MonoBehaviour
{
    [Header("Input")]
    public Key toggleKey = Key.Q;

    [Header("Time")]
    [Range(0.05f, 1f)] public float slowScale = 0.2f;
    public float transitionSpeed = 6f;

    [Header("Energy")]
    public float maxDuration = 10f;
    public float fullRechargeTime = 40f;
    [Range(0f, 0.5f)] public float minChargeToActivate = 0.05f;

    [Header("Flash")]
    public float flashDecay = 3.5f;   // higher = shorter flash

    public static float PlayerTimeMultiplier { get; private set; } = 1f;

    public bool IsActive { get; private set; }
    public float Charge01 { get; private set; } = 1f;

    static readonly int IntensityId = Shader.PropertyToID("_SandIntensity");
    static readonly int FlashId = Shader.PropertyToID("_SandFlash");
    static readonly int TimeId = Shader.PropertyToID("_SandTime");

    float currentScale = 1f;
    float baseFixedDelta;
    float flash;

    void Awake()
    {
        baseFixedDelta = Time.fixedDeltaTime;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        Keyboard kb = Keyboard.current;

        if (kb != null && kb[toggleKey].wasPressedThisFrame)
        {
            if (IsActive)
            {
                IsActive = false;
            }
            else if (Charge01 >= minChargeToActivate)
            {
                IsActive = true;
                flash = 1f;
            }
        }

        if (IsActive)
        {
            Charge01 -= dt / maxDuration;
            if (Charge01 <= 0f)
            {
                Charge01 = 0f;
                IsActive = false;
            }
        }
        else
        {
            Charge01 = Mathf.Min(1f, Charge01 + dt / fullRechargeTime);
        }

        float target = IsActive ? slowScale : 1f;
        if (!Mathf.Approximately(currentScale, target))
        {
            currentScale = Mathf.MoveTowards(currentScale, target, transitionSpeed * dt);
            Time.timeScale = currentScale;
            Time.fixedDeltaTime = baseFixedDelta * currentScale;
        }
        PlayerTimeMultiplier = 1f / currentScale;

        flash = Mathf.MoveTowards(flash, 0f, flashDecay * dt);

        Shader.SetGlobalFloat(IntensityId, Mathf.InverseLerp(1f, slowScale, currentScale));
        Shader.SetGlobalFloat(FlashId, flash);
        Shader.SetGlobalFloat(TimeId, Time.unscaledTime);
    }

    void OnDisable()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = baseFixedDelta;
        PlayerTimeMultiplier = 1f;
        Shader.SetGlobalFloat(IntensityId, 0f);
        Shader.SetGlobalFloat(FlashId, 0f);
    }
}