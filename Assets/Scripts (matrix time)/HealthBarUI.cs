using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Propojí HealthSystem s tvým health barem ve scéně (slider + číslo). Nic nevytváří.
/// Přidej tuto komponentu na objekt HealthBar (ten, co má Slider). Slider a text
/// si najde sám mezi sebou a potomky; HealthSystem najde ve scéně (nebo ho přetáhni do pole Health).
/// </summary>
public class HealthBarUI : MonoBehaviour
{
    [Header("Zdroj životů (nechat prázdné = najde se sám)")]
    [SerializeField] private HealthSystem health;

    [Header("UI prvky (nechat prázdné = najdou se sami)")]
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text valueText;

    private bool subscribed;

    private void Reset()
    {
        FindReferences();
    }

    private void Awake()
    {
        FindReferences();
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void Start()
    {
        // HealthSystem se mohl vytvořit až po OnEnable
        Subscribe();
    }

    private void OnDisable()
    {
        if (health != null && subscribed) health.OnHealthChanged -= Refresh;
        subscribed = false;
    }

    private void FindReferences()
    {
        if (slider == null) slider = GetComponentInChildren<Slider>(true);
        if (valueText == null) valueText = GetComponentInChildren<TMP_Text>(true);
    }

    private void Subscribe()
    {
        if (subscribed) return;
        if (health == null) health = FindFirstObjectByType<HealthSystem>();
        if (health == null) return;

        health.OnHealthChanged += Refresh;
        subscribed = true;
        Refresh(health.CurrentHealth, health.MaxHealth);
    }

    private void Refresh(int current, int max)
    {
        if (slider != null)
        {
            slider.maxValue = max;
            slider.value = current;
        }
        if (valueText != null) valueText.text = current.ToString();
    }
}
