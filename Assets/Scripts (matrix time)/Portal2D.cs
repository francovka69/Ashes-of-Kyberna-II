using UnityEngine;
using UnityEngine.InputSystem; // Nutné pro nový Input System

public class Portal2D : MonoBehaviour
{
    [Header("Cílový bod (najde se automaticky)")]
    [SerializeField] private Transform targetPoint;

    private bool isPlayerInside = false;
    private GameObject player;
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
        // =================================================================================================
        // Kontrola stisknutí klávesy 'E' pomocí nového Input Systému (LZE ZDE ZMĚNIT NA JINOU KLÁVESU)
        // =================================================================================================
        bool ePressed = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;

        if (isPlayerInside && ePressed && !isTeleporting && targetPoint != null)
        {
            StartCoroutine(TeleportRoutine());
        }
    }

    private System.Collections.IEnumerator TeleportRoutine()
    {
        isTeleporting = true;
        player.transform.position = targetPoint.position;

        yield return new WaitForSeconds(0.2f);

        isTeleporting = false;
    }
}