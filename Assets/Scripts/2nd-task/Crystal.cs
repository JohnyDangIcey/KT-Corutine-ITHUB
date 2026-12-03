using System;
using System.Collections;
using UnityEngine;

public class Crystal : MonoBehaviour
{
    private const float ZeroDuration = 0f;

    [Header("Rewards")]
    [SerializeField] private int _points = 1;
    [SerializeField] private bool _givesSpeedBoost;
    [SerializeField] private float _speedBoostMultiplier = 1.6f;
    [SerializeField] private float _speedBoostDuration = 5f;

    [Header("Animation")]
    [SerializeField] private float _growDuration = 0.5f;
    [SerializeField] private float _rotationSpeed = 90f;

    [Header("Lifetime")]
    [SerializeField] private float _lifetime = 8f;
    [SerializeField] private float _blinkDuration = 2f;
    [SerializeField] private float _blinkInterval = 0.15f;

    private Renderer _renderer;
    private Vector3 _targetScale;
    private Coroutine _lifecycleCoroutine;
    private bool _isDisappeared;

    public event Action<Crystal> Disappeared;

    public int Points => _points;
    public bool GivesSpeedBoost => _givesSpeedBoost;
    public float SpeedBoostMultiplier => _speedBoostMultiplier;
    public float SpeedBoostDuration => _speedBoostDuration;
    public bool IsDisappeared => _isDisappeared;

    private void Awake()
    {
        _renderer = GetComponentInChildren<Renderer>();
        _targetScale = transform.localScale;
    }

    private void Start()
    {
        _lifecycleCoroutine = StartCoroutine(RunLifecycle());
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, _rotationSpeed * Time.deltaTime, Space.World);
    }

    private void OnDisable()
    {
        if (_lifecycleCoroutine != null)
        {
            StopCoroutine(_lifecycleCoroutine);
            _lifecycleCoroutine = null;
        }
    }

    public void Collect()
    {
        Disappear();
    }

    private IEnumerator RunLifecycle()
    {
        yield return Grow();

        float waitBeforeBlink = Mathf.Max(ZeroDuration, _lifetime - _growDuration - _blinkDuration);
        if (waitBeforeBlink > ZeroDuration)
            yield return new WaitForSeconds(waitBeforeBlink);

        yield return Blink();

        _lifecycleCoroutine = null;
        Disappear();
    }

    private IEnumerator Grow()
    {
        transform.localScale = Vector3.zero;
        float elapsedTime = ZeroDuration;

        while (elapsedTime < _growDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / _growDuration);
            transform.localScale = Vector3.Lerp(Vector3.zero, _targetScale, progress);
            yield return null;
        }

        transform.localScale = _targetScale;
    }

    private IEnumerator Blink()
    {
        if (_renderer == null || _blinkInterval <= ZeroDuration)
            yield break;

        float elapsedTime = ZeroDuration;
        bool isVisible = true;

        while (elapsedTime < _blinkDuration)
        {
            isVisible = !isVisible;
            _renderer.enabled = isVisible;
            yield return new WaitForSeconds(_blinkInterval);
            elapsedTime += _blinkInterval;
        }

        _renderer.enabled = false;
    }

    private void Disappear()
    {
        if (_isDisappeared)
            return;

        _isDisappeared = true;

        if (_lifecycleCoroutine != null)
        {
            StopCoroutine(_lifecycleCoroutine);
            _lifecycleCoroutine = null;
        }

        Disappeared?.Invoke(this);
        Destroy(gameObject);
    }
}