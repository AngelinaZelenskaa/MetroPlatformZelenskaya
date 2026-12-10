using System;
using UnityEngine;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MetroPlatformZelenskaya {
    public class PlayerHealth : MonoBehaviour, IDamageable {
        [SerializeField] private float _maxHealth = 100f;
        [SerializeField] private float _currentHealth;
        [Tooltip("Перезапуск сцены через N секунд после смерти. 0 = не перезапускать")]
        [SerializeField] private float _restartDelay = 1.5f;

        public float MaxHealth => _maxHealth;
        public float CurrentHealth => _currentHealth;
        public float CurrentHealthPercent => _currentHealth / MaxHealth;
        public bool IsDead { get; private set; }

        public event Action<float, float> HealthChanged;
        public event Action Died;

        private void Awake() {
            _currentHealth = _maxHealth;
        }

        private void Start() {
            HealthChanged?.Invoke(_currentHealth, _maxHealth);
        }

        public void ReceiveDamage(float damage) {
            if (IsDead || damage <= 0f) return;
            SetHealth(_currentHealth - damage);
            if (_currentHealth <= 0f) Die();

        }

        public void Heal(float amount) {
            if (IsDead || amount <= 0f) return;
            SetHealth(_currentHealth + amount);
        }

        private void SetHealth(float value) {
            _currentHealth = Mathf.Clamp(value, 0f, _maxHealth);
            HealthChanged?.Invoke(_currentHealth, _maxHealth);
        }

        private void Die() {
            IsDead = true;
            Died?.Invoke();
            if (TryGetComponent<PlayerMovement>(out var movement)) movement.enabled = false;
            if (TryGetComponent<PlayerAttack>(out var attack)) attack.enabled = false;
            if (_restartDelay > 0f) Invoke(nameof(Restart), _restartDelay);
        }

        private void Restart() {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
