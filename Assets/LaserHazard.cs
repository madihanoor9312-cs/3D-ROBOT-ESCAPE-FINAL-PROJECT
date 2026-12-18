using UnityEngine;

public class LaserHazard : MonoBehaviour
{
    [Header("Cooldown Settings")]
    public float hitCooldown = 1.0f;

    private float lastHitTime = -10f;

    private void OnTriggerEnter(Collider other)
    {
        HandlePlayerHit(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision != null)
            HandlePlayerHit(collision.collider);
    }

    private void HandlePlayerHit(Collider other)
    {
        if (other == null || Time.timeScale == 0f) return;
        if (Time.unscaledTime - lastHitTime < hitCooldown) return;

        bool isPlayer =
            other.CompareTag("Player") ||
            other.GetComponentInParent<EscapeGameManager>() != null ||
            other.transform.root.name.ToLower().Contains("robert") ||
            other.transform.root.name.ToLower().Contains("player");

        if (!isPlayer) return;

        lastHitTime = Time.unscaledTime;

        EscapeGameManager gm = other.GetComponentInParent<EscapeGameManager>();
        if (gm == null)
            gm = FindFirstObjectByType<EscapeGameManager>();

        if (gm != null)
        {
            gm.HandleLaserHit(other);
        }
    }
}