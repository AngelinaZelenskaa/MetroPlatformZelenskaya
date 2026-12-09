using System.Collections.Generic;
using UnityEngine;

namespace MetroPlatformZelenskaya {

    public class PlayerMovement : MonoBehaviour {
        [Header("Movement Settings")]
        [field: SerializeField] private float _walkSpeed = 6f;

        [Header("Jump Settings")]
        [field: SerializeField] private float _jumpForce = 9f;
        [field: SerializeField] private LayerMask _jumpLayerMask;

        [field: SerializeField] private float _jumpTimeTotal = 0.15f;
        [field: SerializeField] private float _jumpFallAcceleration = 0.3f;
        
        [field: SerializeField] private float _inputBufferJumpCounter;
        [field: SerializeField] private float _imputBufferJumpTotal = 0.15f;

        [field: SerializeField] private float _coyoteTimeTotal = 0.1f;

        [Header("Inner Workings")]
        [SerializeField] private float _moveHorizontal;
        [SerializeField] private float _jumpFallForceActing;
        [SerializeField] private bool _canJump;
        [SerializeField] private bool _grounded; 
        [SerializeField] private Collider2D _groundHit; 
        [SerializeField] private float _moveVertical;

        private float _inputAxisX => _playerInput.InputAxisX; 
        private bool _inputJump => _playerInput.InputJump; 

        [SerializeField] private TimerCountdown _timerJump;
        [SerializeField] private TimerCountdown _timerFall;
        [SerializeField] private TimerCountdown _timerCoyoteTime;
        [SerializeField] private List<TimerCountdown> _timers;

        [Header("Refs")]
        [SerializeField] private Rigidbody2D _rb; 
        [SerializeField] private PlayerInput _playerInput; 
        [SerializeField] private Transform _groundCheck; 
        [SerializeField] private Animator _animator; 
        [SerializeField] private Transform _visuals; 

        private static readonly int AnimVelocityX = Animator.StringToHash("VelocityX");
        private static readonly int AnimJumping = Animator.StringToHash("Jumping");
        private static readonly int AnimFalling = Animator.StringToHash("Falling");

        private void Awake() {
            if(_rb == null) _rb = GetComponent<Rigidbody2D>();
            if(_animator == null) _animator = _visuals.GetComponent<Animator>();
            if (_playerInput == null) _playerInput = GetComponent<PlayerInput>();

            InitializeTimers(); 
        }

        private void InitializeTimers() {
            _timerJump = new TimerCountdown(_jumpTimeTotal, "_timerJump");
            _timerFall = new TimerCountdown(999f, "_timerFall");
            _timerCoyoteTime = new TimerCountdown(_coyoteTimeTotal, "_timerCoyoteTime");

            _timerJump.TimerStart += () => {
                _animator.SetBool(AnimJumping, _timerJump.IsRunning);
            };
            _timerJump.TimerStop += () => {
                _timerFall.Start();
                _animator.SetBool(AnimJumping, _timerJump.IsRunning);
                _animator.SetBool(AnimFalling, _timerFall.IsRunning);
            };
            _timerFall.TimerStart += () => _jumpFallForceActing = 0;
            _timerFall.TimerStop += () => {
                _animator.SetBool(AnimFalling, _timerFall.IsRunning);
            };

            _timers = new List<TimerCountdown>(3) { _timerJump, _timerFall, _timerCoyoteTime };
        }

        private void Update() {
            InBufferJump(_inputJump);
            OnJump(_inputJump);

            _canJump = CanJump();

            UpdateTimers();

            Animate();
            Flip(_inputAxisX);
        }

        private void UpdateTimers() {
            foreach(var timer in _timers) {
                if(timer.IsRunning) {
                    timer.Tick(Time.deltaTime);
                }
            }
        }

        private void FixedUpdate() {
            _moveHorizontal = FixedMove(_inputAxisX);

            if(_timerJump.IsRunning) {
                _moveVertical = FixedJumping();
                _rb.linearVelocity = new Vector2(_moveHorizontal, _moveVertical);
            } 
            else if(_timerFall.IsRunning) {
                _moveVertical = FixedFall();
                _rb.linearVelocity = new Vector2(_moveHorizontal, _rb.linearVelocity.y + _moveVertical);
            }
            else {
                // Когда таймеры не работают — меняем только X, Y отдаем гравитации
                
            }

            ChangeTimersState();            

            _rb.linearVelocity = new Vector2(_moveHorizontal, _rb.linearVelocity.y);
        }

        private void Animate() {
            _animator.SetFloat(AnimVelocityX, Mathf.Abs(_inputAxisX));
        }

        private void Flip(float inputAxisX) {
            if (inputAxisX != 0) {
                if (inputAxisX > 0) {
                    _visuals.localEulerAngles = Vector3.zero;
                }
                else {
                    _visuals.localEulerAngles = new Vector3(0, -180, 0);
                }
            }
        }

        private void ChangeTimersState() {
            if(_timerFall.IsRunning && _grounded) {
                _timerFall.Stop();
            }
            if(_timerFall.IsRunning && _grounded && _timerJump.Progress > 0.3f) {
                _timerFall.Stop();
            }
        }

        private void InBufferJump(bool inputJump) {
            if(inputJump) {
                _inputBufferJumpCounter = _imputBufferJumpTotal;
            } else if (_inputBufferJumpCounter > 0) {
                _inputBufferJumpCounter -= Time.deltaTime;
            }
        }

        private bool CanJump() {
            _grounded = Grounded();

            if(_grounded) {
                _timerCoyoteTime.Reset();
                _timerCoyoteTime.Start();
            }

            return _timerCoyoteTime.IsRunning && !_timerJump.IsRunning && !_timerFall.IsRunning;
        }

        private float FixedMove(float inputAxisX) {
            return inputAxisX * _walkSpeed;
        }

        private float FixedJumping() {
            return _jumpForce * _timerJump.Progress;
        }

        private float FixedFall() {
            _jumpFallForceActing -= _jumpFallAcceleration;
            return _jumpFallForceActing;
        }

        private void OnJump(bool inputJump) {
            if(inputJump && _canJump && !_timerJump.IsRunning) {
                _timerJump.Start(_jumpTimeTotal);
                _timerFall.Stop();

                _timerCoyoteTime.Stop();
            }
        }

        private bool Grounded() {
            RaycastHit2D raycastHit = Physics2D.Raycast(_groundCheck.position, Vector2.down, 0.25f, _jumpLayerMask);
            _groundHit = raycastHit.collider;
            return raycastHit.collider != null;
        }
    }
}