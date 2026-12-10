using UnityEngine;
using UnityEngine.Events;

namespace DiegoFdez.HealthRespawn
{
    [System.Serializable]
    public class HealthChangedEvent : UnityEvent<int, int> { }

    /// <summary>Reusable health, damage, healing, invulnerability and death component.</summary>
    public class HealthComponent : MonoBehaviour
    {
        [Header("Health")]
        [SerializeField, Min(1)] private int maxHealth = 100;
        [SerializeField] private bool startAtFullHealth = true;
        [SerializeField, Min(0)] private int startingHealth = 100;

        [Header("Damage protection")]
        [SerializeField, Min(0f)] private float invulnerabilityDuration = 0f;

        [Header("Events")]
        public HealthChangedEvent onHealthChanged = new HealthChangedEvent();
        public UnityEvent<int> onDamaged = new UnityEvent<int>();
        public UnityEvent<int> onHealed = new UnityEvent<int>();
        public UnityEvent onDeath = new UnityEvent();

        public int MaxHealth => maxHealth;
        public int CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }

        private float invulnerableUntil;

        private void Awake()
        {
            maxHealth = Mathf.Max(1, maxHealth);
            CurrentHealth = startAtFullHealth ? maxHealth : Mathf.Clamp(startingHealth, 0, maxHealth);
            IsDead = CurrentHealth <= 0;
            onHealthChanged.Invoke(CurrentHealth, maxHealth);
        }

        /// <summary>Apply damage. Returns true when health was reduced.</summary>
        public bool TakeDamage(int amount)
        {
            if (amount <= 0 || IsDead || Time.time < invulnerableUntil)
                return false;

            int previousHealth = CurrentHealth;
            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
            int appliedDamage = previousHealth - CurrentHealth;

            if (appliedDamage <= 0)
                return false;

            if (invulnerabilityDuration > 0f)
                invulnerableUntil = Time.time + invulnerabilityDuration;

            onDamaged.Invoke(appliedDamage);
            onHealthChanged.Invoke(CurrentHealth, maxHealth);

            if (CurrentHealth == 0)
            {
                IsDead = true;
                onDeath.Invoke();
            }

            return true;
        }

        /// <summary>Restore health, up to MaxHealth. Returns the amount restored.</summary>
        public int Heal(int amount)
        {
            if (amount <= 0 || IsDead)
                return 0;

            int previousHealth = CurrentHealth;
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            int healedAmount = CurrentHealth - previousHealth;

            if (healedAmount > 0)
            {
                onHealed.Invoke(healedAmount);
                onHealthChanged.Invoke(CurrentHealth, maxHealth);
            }

            return healedAmount;
        }

        /// <summary>Restore full health and clear the dead state.</summary>
        public void ResetHealth()
        {
            IsDead = false;
            CurrentHealth = maxHealth;
            invulnerableUntil = 0f;
            onHealthChanged.Invoke(CurrentHealth, maxHealth);
        }

        /// <summary>Set maximum health and optionally refill current health.</summary>
        public void SetMaxHealth(int value, bool refill = true)
        {
            maxHealth = Mathf.Max(1, value);
            CurrentHealth = refill ? maxHealth : Mathf.Clamp(CurrentHealth, 0, maxHealth);
            IsDead = CurrentHealth <= 0;
            onHealthChanged.Invoke(CurrentHealth, maxHealth);
        }
    }
}
