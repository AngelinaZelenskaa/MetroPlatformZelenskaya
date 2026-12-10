using UnityEngine;
using UnityEngine.UI;

namespace MetroPlatformZelenskaya {
    public class HealthBarUI : MonoBehaviour {
        [SerializeField] private PlayerHealth _health;
        [SerializeField] private Slider hpSlider;

        void Update() {
            hpSlider.value = _health.CurrentHealthPercent;
        }

    }
}
