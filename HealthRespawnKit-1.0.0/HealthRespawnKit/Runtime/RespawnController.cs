using System.Collections;
using UnityEngine;

namespace DiegoFdez.HealthRespawn
{
    /// <summary>Respawns this GameObject when its HealthComponent raises the death event.</summary>
    [RequireComponent(typeof(HealthComponent))]
    public class RespawnController : MonoBehaviour
    {
        [SerializeField] private HealthComponent health;
        [SerializeField, Min(0f)] private float respawnDelay = 1.5f;
        [SerializeField] private Transform initialSpawnPoint;

        private Vector3 spawnPosition;
        private Quaternion spawnRotation;
        private Coroutine respawnRoutine;

        private void Awake()
        {
            if (health == null)
                health = GetComponent<HealthComponent>();

            Transform point = initialSpawnPoint != null ? initialSpawnPoint : transform;
            spawnPosition = point.position;
            spawnRotation = point.rotation;
        }

        private void OnEnable()
        {
            if (health != null)
                health.onDeath.AddListener(HandleDeath);
        }

        private void OnDisable()
        {
            if (health != null)
                health.onDeath.RemoveListener(HandleDeath);

            if (respawnRoutine != null)
            {
                StopCoroutine(respawnRoutine);
                respawnRoutine = null;
            }
        }

        /// <summary>Updates the position and rotation used for the next respawn.</summary>
        public void SetRespawnPoint(Transform point)
        {
            if (point == null)
                return;

            spawnPosition = point.position;
            spawnRotation = point.rotation;
        }

        private void HandleDeath()
        {
            if (respawnRoutine == null)
                respawnRoutine = StartCoroutine(RespawnAfterDelay());
        }

        private IEnumerator RespawnAfterDelay()
        {
            yield return new WaitForSeconds(respawnDelay);
            Respawn();
            respawnRoutine = null;
        }

        /// <summary>Respawn immediately and restore health.</summary>
        public void Respawn()
        {
            transform.SetPositionAndRotation(spawnPosition, spawnRotation);

            if (health == null)
                health = GetComponent<HealthComponent>();

            if (health != null)
                health.ResetHealth();
        }
    }
}
