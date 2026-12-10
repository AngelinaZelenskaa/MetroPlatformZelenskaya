using UnityEngine;

namespace MetroPlatformZelenskaya {
    public class Box : MonoBehaviour, IDamageable {
        void Start() {
            
        }

        public void ReceiveDamage(float damage) {
            Destroy(gameObject);
        }
    }
}