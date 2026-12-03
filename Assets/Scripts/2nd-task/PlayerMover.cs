using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMover : MonoBehaviour
{
    private const float MovementThreshold = 0.01f;
    private const float DefaultSpeedMultiplier = 1f;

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
        _rigidbody.freezeRotation = true;
    }

    private void OnEnable()
    {
        if (_moveAction != null)
            _moveAction.action.Enable();

        if (_dashAction != null)
        {
            _dashAction.action.Enable();
            _dashAction.action.performed += HandleDashPerformed;
        }
    }

    private void OnDisable()
    {
        if (_moveAction != null)
            _moveAction.action.Disable();

        if (_dashAction != null)
        {
            _dashAction.action.performed -= HandleDashPerformed;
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
        if (_dashTimer > 0f)
        {
            _dashTimer -= Time.fixedDeltaTime;
            _rigidbody.linearVelocity = new Vector3(
                _dashDirection.x * _dashSpeed,
                _rigidbody.linearVelocity.y,
                _dashDirection.z * _dashSpeed);
            return;
        }

        Vector3 moveDirection = new Vector3(_moveInput.x, 0f, _moveInput.y);
        if (moveDirection.sqrMagnitude > 1f)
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

    public void DisableControls()
    {
        _isControlEnabled = false;
        _moveInput = Vector2.zero;
        _dashTimer = 0f;
        _rigidbody.linearVelocity = new Vector3(0f, _rigidbody.linearVelocity.y, 0f);
    }

    private void UpdateTimers()
    {
        if (_dashCooldownTimer > 0f)
            _dashCooldownTimer -= Time.deltaTime;

        if (_boostTimer > 0f)
        {
            _boostTimer -= Time.deltaTime;
            if (_boostTimer <= 0f)
            {
                _boostTimer = 0f;
                _speedMultiplier = DefaultSpeedMultiplier;
            }
        }
    }

    private void HandleDashPerformed(InputAction.CallbackContext context)
    {
        if (!_isControlEnabled || _dashCooldownTimer > 0f)
            return;

        Vector3 inputDirection = new Vector3(_moveInput.x, 0f, _moveInput.y);
        _dashDirection = inputDirection.sqrMagnitude > MovementThreshold
            ? inputDirection.normalized
            : transform.forward;

        _dashTimer = _dashDuration;
        _dashCooldownTimer = _dashCooldown;
    }
}