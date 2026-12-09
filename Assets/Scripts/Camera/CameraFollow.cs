using UnityEngine;

namespace MetroPlatformZelenskaya {
    /// <summary>Плавная камера, следящая за игроком. Камера НЕ должна быть дочерним объектом игрока.</summary>
    public class CameraFollow : MonoBehaviour {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 0.56f, -10f);
        [SerializeField] private float _smoothTime = 0.15f;

        private Vector3 _velocity;

        private void Start() {
            if (_target == null) {
                var player = FindFirstObjectByType<PlayerMovement>();
                if (player != null) _target = player.transform;
            }
            if (_target != null) transform.position = _target.position + _offset;
        }

        private void LateUpdate() {
            if (_target == null) return;
            transform.position = Vector3.SmoothDamp(transform.position, _target.position + _offset, ref _velocity, _smoothTime);
        }
    }
}
