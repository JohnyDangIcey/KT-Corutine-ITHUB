using System;
using System.Collections;
using UnityEngine;

public class Round : MonoBehaviour
{
    private const float TickIntervalSeconds = 1f;
    private const int ZeroSeconds = 0;

    [Header("Settings")]
    [SerializeField] private int _durationSeconds = 60;

    [Header("Dependencies")]
    [SerializeField] private CrystalCollector _crystalCollector;

    private Coroutine _timerCoroutine;
    private int _score;
    private bool _isEnded;

    public event Action RoundEnded;

    private void OnEnable()
    {
        if (_crystalCollector != null)
            _crystalCollector.CrystalCollected += AddScore;
    }

    private void OnDisable()
    {
        if (_crystalCollector != null)
            _crystalCollector.CrystalCollected -= AddScore;

        if (_timerCoroutine != null)
        {
            StopCoroutine(_timerCoroutine);
            _timerCoroutine = null;
        }
    }

    private void Start()
    {
        _timerCoroutine = StartCoroutine(RunTimer());
    }

    private void AddScore(int points)
    {
        if (_isEnded)
            return;

        _score += points;
        Debug.Log($"Счёт: {_score} (+{points})");
    }

    private IEnumerator RunTimer()
    {
        WaitForSeconds waitSecond = new WaitForSeconds(TickIntervalSeconds);
        int remainingSeconds = _durationSeconds;

        while (remainingSeconds > ZeroSeconds)
        {
            Debug.Log($"Осталось времени: {remainingSeconds} сек.");
            yield return waitSecond;
            remainingSeconds--;
        }

        _timerCoroutine = null;
        FinishRound();
    }

    private void FinishRound()
    {
        if (_isEnded)
            return;

        _isEnded = true;
        Debug.Log($"Раунд окончен! Итоговый счёт: {_score}");
        RoundEnded?.Invoke();
    }
}