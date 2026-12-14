using System;
using UnityEngine;

/// <summary>
/// Logika životů (0-100). Zatím na nic napojená – později ji použije enemy, hráč apod.
/// Dej ji na hráče (nebo na jakýkoli objekt, který má mít životy).
/// </summary>
public class HealthSystem : MonoBehaviour
{
    [Header("Životy")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int startHealth = 100;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    /// <summary>(aktuální, maximální) – volá se při každé změně životů.</summary>
    public event Action<int, int> OnHealthChanged;
    public event Action OnDeath;

    // Pojistka: když ve scéně není žádný HealthSystem, přidá se na objekt s tagem "Player".
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoSetup()
    {
        if (FindFirstObjectByType<HealthSystem>() != null) return;
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) player.AddComponent<HealthSystem>();
        else new GameObject("HealthSystem").AddComponent<HealthSystem>();
    }

    private void Awake()
    {
        CurrentHealth = Mathf.Clamp(startHealth, 0, maxHealth);
    }

    private void Start()
    {
        // Aby se UI hned vykreslilo se správnou hodnotou
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || IsDead) return;
        SetHealth(CurrentHealth - amount);
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead) return;
        SetHealth(CurrentHealth + amount);
    }

    public void SetHealth(int value)
    {
        int newValue = Mathf.Clamp(value, 0, maxHealth);
        if (newValue == CurrentHealth) return;

        CurrentHealth = newValue;
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth <= 0)
            OnDeath?.Invoke();
    }

    public void ResetHealth() => SetHealth(maxHealth);

#if UNITY_EDITOR
    // Rychlé testování v Inspektoru: pravý klik na komponentu -> Test Damage / Test Heal
    [ContextMenu("Test Damage (10)")] private void TestDamage() => TakeDamage(10);
    [ContextMenu("Test Heal (10)")] private void TestHeal() => Heal(10);
#endif
}
