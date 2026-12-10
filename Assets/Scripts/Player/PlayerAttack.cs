using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MetroPlatformZelenskaya {
    public class PlayerAttack : MonoBehaviour {
        [SerializeField] private float _distance = 0.5f;

        [Header("Refs")]
        [SerializeField] private Collider2D _collider;
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private Animator _animator;
        [SerializeField] private AttackLogicMelee _attackLogicMelee;

        // Input
        private bool _inputAttack => _playerInput.InputAttack;

        private ContactFilter2D _contactFilter = new ContactFilter2D();

        private void Awake() {
            if (_playerInput == null)
                _playerInput = GetComponentInParent<PlayerInput>();
            
            if (_animator == null)
                _animator = GetComponentInChildren<Animator>();

            if (_collider == null)
                _collider = GetComponent<Collider2D>();

            _contactFilter.useTriggers = true;
            
            // if (_attackLogicMelee == null)
            // if (_animator == null)
        }

        private void Update() {
            if (_inputAttack) {
                if (_animator != null && _attackLogicMelee != null)
                    _animator.SetTrigger(_attackLogicMelee.AnimAttackParamHash);
            }
        }

        public void Attack() {
            if (_attackLogicMelee != null)
                _attackLogicMelee.Attack(_collider, _contactFilter, _distance);
        }
    }
}