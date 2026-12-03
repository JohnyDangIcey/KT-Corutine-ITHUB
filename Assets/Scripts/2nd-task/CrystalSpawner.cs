using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrystalSpawner : MonoBehaviour
{
    private const float HalfFactor = 0.5f;
    private const float GizmoHeight = 0.1f;

    [Header("Dependencies")]
    [SerializeField] private Round _round;

    [Header("Prefabs")]
    [SerializeField] private Crystal _regularCrystalPrefab;
    [SerializeField] private Crystal _goldenCrystalPrefab;
    [SerializeField] [Range(0f, 1f)] private float _goldenCrystalChance = 0.2f;

    [Header("Spawn Settings")]
    [SerializeField] private float _spawnInterval = 1.5f;
    [SerializeField] private int _maxCrystalCount = 6;
    [SerializeField] private Vector2 _spawnAreaSize = new Vector2(12f, 12f);
    [SerializeField] private float _spawnHeight = 1f;

    private readonly List<Crystal> _activeCrystals = new List<Crystal>();
    private Coroutine _spawnCoroutine;
    private int _crystalCount;
    private bool _isSpawning = true;

    private void OnEnable()
    {
        if (_round != null)
            _round.RoundEnded += StopSpawning;
    }

    private void Start()
    {
        _spawnCoroutine = StartCoroutine(SpawnLoop());
    }

    private void OnDisable()
    {
        if (_round != null)
            _round.RoundEnded -= StopSpawning;

        StopSpawning();

        for (int index = _activeCrystals.Count - 1; index >= 0; index--)
        {
            if (_activeCrystals[index] != null)
                _activeCrystals[index].Disappeared -= UnregisterCrystal;
        }

        _activeCrystals.Clear();
        _crystalCount = 0;
    }

    private void StopSpawning()
    {
        _isSpawning = false;

        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = null;
        }
    }

    private IEnumerator SpawnLoop()
    {
        WaitForSeconds waitInterval = new WaitForSeconds(_spawnInterval);

        while (_isSpawning)
        {
            yield return waitInterval;

            if (_crystalCount < _maxCrystalCount)
                SpawnCrystal();
        }

        _spawnCoroutine = null;
    }

    private void SpawnCrystal()
    {
        Crystal prefab = Random.value < _goldenCrystalChance
            ? _goldenCrystalPrefab
            : _regularCrystalPrefab;

        if (prefab == null)
            return;

        float halfWidth = _spawnAreaSize.x * HalfFactor;
        float halfDepth = _spawnAreaSize.y * HalfFactor;

        Vector3 localPosition = new Vector3(
            Random.Range(-halfWidth, halfWidth),
            _spawnHeight,
            Random.Range(-halfDepth, halfDepth));

        Vector3 worldPosition = transform.TransformPoint(localPosition);
        Quaternion worldRotation = transform.rotation * prefab.transform.rotation;

        Crystal crystal = Instantiate(prefab, worldPosition, worldRotation);
        _activeCrystals.Add(crystal);
        _crystalCount++;
        crystal.Disappeared += UnregisterCrystal;
    }

    private void UnregisterCrystal(Crystal crystal)
    {
        crystal.Disappeared -= UnregisterCrystal;
        _activeCrystals.Remove(crystal);
        _crystalCount--;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(
            new Vector3(0f, _spawnHeight, 0f),
            new Vector3(_spawnAreaSize.x, GizmoHeight, _spawnAreaSize.y));
    }
}