using UnityEngine;
using UnityEngine.InputSystem; // Nutné pro nový Input System

public class Portal2D : MonoBehaviour
{
    [Header("Cílový bod (najde se automaticky)")]
    [SerializeField] private Transform targetPoint;

    [Header("Ovládání")]
    [Tooltip("Klávesa, kterou se hráč portuje.")]
    [SerializeField] private Key toggleKey = Key.E;

    private bool isPlayerInside = false;
    private GameObject player;
    private DampedCamera cam;
    private static bool isTeleporting = false;

    private void Start()
    {
        // Najdeme cíl mezi sourozenci pod společným Parentem
        if (targetPoint == null && transform.parent != null)
        {
            Portal2D[] points = transform.parent.GetComponentsInChildren<Portal2D>();
            foreach (var p in points)
            {
                if (p != this)
                {
                    targetPoint = p.transform;
                    break;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInside = true;
            player = collision.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInside = false;
            player = null;
        }
    }

    private void Update()
    {
        // Klávesa se nastavuje v Inspektoru (proměnná Toggle Key)
        bool keyPressed = Keyboard.current != null && Keyboard.current[toggleKey].wasPressedThisFrame;

        if (isPlayerInside && keyPressed && !isTeleporting && targetPoint != null)
        {
            StartCoroutine(TeleportRoutine());
        }
    }

    private System.Collections.IEnumerator TeleportRoutine()
    {
        isTeleporting = true;
        player.transform.position = targetPoint.position;

        // Kamera skočí s hráčem, aby nepřejížděla prostor mezi portály
        if (cam == null) cam = FindFirstObjectByType<DampedCamera>();
        if (cam != null) cam.SnapToTarget();

        yield return new WaitForSeconds(0.2f);

        isTeleporting = false;
    }
}