using UnityEngine;

public class DampedCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 0f, -10f);
    public float smoothTime = 0.15f; // higher = camera lags more

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity,
        smoothTime, Mathf.Infinity, Time.unscaledDeltaTime);
    }

    /// <summary>Okamžitě přesune kameru na hráče bez plynulého přejezdu (používá portál).</summary>
    public void SnapToTarget()
    {
        if (target == null) return;
        transform.position = target.position + offset;
        velocity = Vector3.zero;
    }
}
