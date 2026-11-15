using UnityEngine;
using UnityEngine.Rendering.Universal;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class FlashlightAim : MonoBehaviour
{
    public Camera cam;
    public bool startOn = true;

    private Light2D light2D;

    void Start()
    {
        if (cam == null) cam = Camera.main;
        light2D = GetComponent<Light2D>();
        light2D.enabled = startOn;
    }

    void LateUpdate()
    {
        if (cam == null) return;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
            light2D.enabled = !light2D.enabled;
        if (Mouse.current == null) return;
        Vector2 screenPos = Mouse.current.position.ReadValue();
#else
        if (Input.GetKeyDown(KeyCode.F))
            light2D.enabled = !light2D.enabled;
        Vector2 screenPos = Input.mousePosition;
#endif

        Vector3 mouseWorld = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, Mathf.Abs(cam.transform.position.z)));
        Vector2 dir = mouseWorld - transform.position;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }
}