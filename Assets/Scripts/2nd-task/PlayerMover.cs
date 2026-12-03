using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMover : MonoBehaviour
{
    private const float ZeroValue = 0f;
    private const float MaxDirectionSqrMagnitude = 1f;
    private const float MovementThreshold = 0.01f;
    private const float DefaultSpeedMultiplier = 1f;

    [Header("Dependencies")]
    [SerializeField] private Round _round;

    [Header("Input")]
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _dashAction;

    [Header("Movement")]
    [SerializeField] private float _moveSpeed = 6f;
    [SerializeField] private float _rotationSpeed = 15f;

    [Header("Dash")]
    [SerializeField] private float _dashSpeed = 18f;
    [SerializeField] private float _dashDuration = 0.15f;
    [SerializeField] private float _dashCooldown = 2f;

    private Rigidbody _rigidbody;
    private Vector2 _moveInput;
    private Vector3 _dashDirection;

    private float _dashTimer;
    private float _dashCooldownTimer;
    private float _speedMultiplier = DefaultSpeedMultiplier;
    private float _boostTimer;
    private bool _isControlEnabled = true;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void OnEnable()
    {
        if (_round != null)
            _round.RoundEnded += DisableControls;

        if (_moveAction != null)
            _moveAction.action.Enable();

        if (_dashAction != null)
        {
            _dashAction.action.Enable();
            _dashAction.action.performed += StartDash;
        }
    }

    private void OnDisable()
    {
        if (_round != null)
            _round.RoundEnded -= DisableControls;

        if (_moveAction != null)
            _moveAction.action.Disable();

        if (_dashAction != null)
        {
            _dashAction.action.performed -= StartDash;
            _dashAction.action.Disable();
        }
    }

    private void Update()
    {
        UpdateTimers();

        _moveInput = _isControlEnabled && _moveAction != null
            ? _moveAction.action.ReadValue<Vector2>()
            : Vector2.zero;
    }

    private void FixedUpdate()
    {
        _rigidbody.angularVelocity = Vector3.zero;

        if (_dashTimer > ZeroValue)
        {
            _dashTimer -= Time.fixedDeltaTime;
            _rigidbody.linearVelocity = new Vector3(
                _dashDirection.x * _dashSpeed,
                _rigidbody.linearVelocity.y,
                _dashDirection.z * _dashSpeed);
            return;
        }

        Vector3 moveDirection = new Vector3(_moveInput.x, ZeroValue, _moveInput.y);
        if (moveDirection.sqrMagnitude > MaxDirectionSqrMagnitude)
            moveDirection.Normalize();

        float currentSpeed = _moveSpeed * _speedMultiplier;
        _rigidbody.linearVelocity = new Vector3(
            moveDirection.x * currentSpeed,
            _rigidbody.linearVelocity.y,
            moveDirection.z * currentSpeed);

        if (moveDirection.sqrMagnitude > MovementThreshold)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            _rigidbody.MoveRotation(Quaternion.Slerp(_rigidbody.rotation, targetRotation, _rotationSpeed * Time.fixedDeltaTime));
        }
    }

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        _speedMultiplier = multiplier;
        _boostTimer = duration;
    }

    private void DisableControls()
    {
        _isControlEnabled = false;
        _moveInput = Vector2.zero;
        _dashTimer = ZeroValue;
        _rigidbody.linearVelocity = new Vector3(ZeroValue, _rigidbody.linearVelocity.y, ZeroValue);
    }

    private void UpdateTimers()
    {
        if (_dashCooldownTimer > ZeroValue)
            _dashCooldownTimer -= Time.deltaTime;

        if (_boostTimer > ZeroValue)
        {
            _boostTimer -= Time.deltaTime;
            if (_boostTimer <= ZeroValue)
            {
                _boostTimer = ZeroValue;
                _speedMultiplier = DefaultSpeedMultiplier;
            }
        }
    }

    private void StartDash(InputAction.CallbackContext context)
    {
        if (!_isControlEnabled || _dashCooldownTimer > ZeroValue)
            return;

        Vector3 inputDirection = new Vector3(_moveInput.x, ZeroValue, _moveInput.y);
        _dashDirection = inputDirection.sqrMagnitude > MovementThreshold
            ? inputDirection.normalized
            : transform.forward;

        _dashTimer = _dashDuration;
        _dashCooldownTimer = _dashCooldown;
    }
}