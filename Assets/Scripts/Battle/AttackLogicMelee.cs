    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.InputSystem;

    namespace MetroPlatformZelenskaya
    {
        [CreateAssetMenu(fileName = "NewAttackLogic", menuName = "MetroPlatform/Attack Logic Melee")]
        public class AttackLogicMelee : ScriptableObject {
            [SerializeField] public float Damage = 5f;

            [HideInInspector] public int AnimAttackParamHash;
            [SerializeField] protected string AnimAttackName;

            private void OnValidate() {
                AnimAttackParamHash = Animator.StringToHash(AnimAttackName);
            }

            public void Attack(Collider2D collider, ContactFilter2D contactFilter, float distance) {
                Vector2 castDir = collider.transform.TransformDirection(Vector2.right);
                List<RaycastHit2D> raycastHits = new List<RaycastHit2D>();

                // Используем объявленный _contactFilter
                collider.Cast(castDir, contactFilter, raycastHits, distance);

                foreach (var hit in raycastHits) {
                    Debug.Log($"PlayerAttack.Attack hit: {hit.transform.name}");
                    // Используем hit.collider.TryGetComponent вместо hit.transform.TryGetComponent (надежнее)
                    if (hit.collider.TryGetComponent<IDamageable>(out IDamageable dmgTarget)) {
                        dmgTarget.ReceiveDamage(Damage);
                    }
                }
            }
        }
    }