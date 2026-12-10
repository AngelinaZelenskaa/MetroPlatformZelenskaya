using UnityEngine;

namespace MetroPlatformZelenskaya {
public class Lava : MonoBehaviour {
        [SerializeField] public float damage = 5f;

        void OnTriggerEnter2D(Collider2D other) {
            var damageable = other.GetComponent<IDamageable>();
            if(damageable != null) {
                damageable.ReceiveDamage(damage);
            }
        }
    }
}