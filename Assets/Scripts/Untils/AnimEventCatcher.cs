using UnityEngine;

namespace MetroPlatformZelenskaya {
    public class AnimEventCatcher : MonoBehaviour {
        [SerializeField] private PlayerAttack _playerAttack;

        void Start() {

        }

        public void AnimEvent() {
            _playerAttack.Attack();
        }

        public void AnimFinished() {
        }
    }
}