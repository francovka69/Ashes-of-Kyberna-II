using UnityEngine;

// Krátké zatřesení kamerou (např. při dashi).
// Dej na Main Camera. Kamera musí být POTOMKEM objektu, který sleduje hráče
// (CameraRig, nebo přímo Player). Script mění jen lokální pozici kamery
// vůči rodiči, takže se nehádá s tím, co hýbe rodičem.
public class CameraShake : MonoBehaviour
{
    [Header("Pixel art")]
    [Tooltip("Pixels Per Unit tvých spritů (stejné číslo jako v importu spritů).")]
    public float pixelsPerUnit = 32f;

    [Tooltip("Zaokrouhlí posun na celé pixely, aby pixel art zůstal ostrý.")]
    public bool snapToPixels = true;

    float duration;
    float magnitude;
    float timeLeft;
    Vector3 baseLocalPos;

    void Awake()
    {
        // Pozice kamery vůči rodiči v klidu. Po třesení se na ni vrátíme.
        baseLocalPos = transform.localPosition;
    }

    // Zavolej odkudkoli: cameraShake.Shake(0.15f, 0.1f);
    // shakeDuration = jak dlouho (s), shakeMagnitude = jak silně (v jednotkách světa)
    public void Shake(float shakeDuration, float shakeMagnitude)
    {
        // Pokud už třesení běží a je silnější než nové, necháme to běžet
        float currentStrength = timeLeft > 0f ? magnitude * (timeLeft / duration) : 0f;
        if (shakeMagnitude < currentStrength) return;

        duration = shakeDuration;
        magnitude = shakeMagnitude;
        timeLeft = shakeDuration;
    }

    void LateUpdate()
    {
        if (timeLeft <= 0f) return;

        timeLeft -= Time.unscaledDeltaTime; // unscaled, aby Sandevistan (timeScale) netahal třesení

        if (timeLeft <= 0f)
        {
            // Konec třesení: vrátit kameru přesně na původní místo
            transform.localPosition = baseLocalPos;
            return;
        }

        // Síla postupně klesá z plné na nulu
        float strength = magnitude * Mathf.Clamp01(timeLeft / duration);

        // Náhodný bod v kruhu o poloměru "strength"
        Vector2 offset = Random.insideUnitCircle * strength;

        if (snapToPixels && pixelsPerUnit > 0f)
        {
            float pixel = 1f / pixelsPerUnit;
            offset.x = Mathf.Round(offset.x / pixel) * pixel;
            offset.y = Mathf.Round(offset.y / pixel) * pixel;
        }

        transform.localPosition = baseLocalPos + (Vector3)offset;
    }
}
