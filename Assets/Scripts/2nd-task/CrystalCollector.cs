using System;
using UnityEngine;

[RequireComponent(typeof(PlayerMover))]
public class CrystalCollector : MonoBehaviour
{
    private PlayerMover _playerMover;

    public event Action<int> CrystalCollected;

    private void Awake()
    {
        _playerMover = GetComponent<PlayerMover>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out Crystal crystal) || crystal.IsDisappeared)
            return;

        if (crystal.GivesSpeedBoost)
            _playerMover.ApplySpeedBoost(crystal.SpeedBoostMultiplier, crystal.SpeedBoostDuration);

        int points = crystal.Points;
        crystal.Collect();
        CrystalCollected?.Invoke(points);
    }
}