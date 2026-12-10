using UnityEngine;

namespace DiegoFdez.HealthRespawn
{
    /// <summary>2D trigger checkpoint. The entering object must have the configured tag.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class RespawnPoint : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";

        private void Reset()
        {
            Collider2D trigger = GetComponent<Collider2D>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(playerTag))
                return;

            RespawnController respawn = other.GetComponent<RespawnController>();
            if (respawn == null)
                respawn = other.GetComponentInParent<RespawnController>();

            if (respawn != null)
                respawn.SetRespawnPoint(transform);
        }
    }
}
