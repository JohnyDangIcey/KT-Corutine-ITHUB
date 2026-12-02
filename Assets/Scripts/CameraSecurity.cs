using System;
using UnityEngine;

public class SecurityCamera : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private float rotationSpeed = 20f;
    [SerializeField] private float patrolAngle = 35f;
    [SerializeField] private float pauseDuration = 1f;

    public event Action OnPlayerDetected;

    public bool IsWorking { get; private set; } = true;

    private Quaternion _initialLocalRotation;
    private float _currentAngle;
    private float _direction = 1f;
    private float _pauseTimer;

    private void Awake()
    {
        _initialLocalRotation = transform.localRotation;
    }

    private void Update()
    {
        if (!IsWorking)
            return;

        if (_pauseTimer > 0f)
        {
            _pauseTimer -= Time.deltaTime;
            return;
        }

        _currentAngle += _direction * rotationSpeed * Time.deltaTime;

        if (_currentAngle >= patrolAngle)
        {
            _currentAngle = patrolAngle;
            _direction = -1f;
            _pauseTimer = pauseDuration;
        }
        else if (_currentAngle <= -patrolAngle)
        {
            _currentAngle = -patrolAngle;
            _direction = 1f;
            _pauseTimer = pauseDuration;
        }

        transform.localRotation = _initialLocalRotation * Quaternion.Euler(0f, _currentAngle, 0f);
    }

    public void TogglePower()
    {
        IsWorking = !IsWorking;
    }

    public void NotifyPlayerDetected()
    {
        if (!IsWorking)
            return;

        OnPlayerDetected?.Invoke();
    }
}