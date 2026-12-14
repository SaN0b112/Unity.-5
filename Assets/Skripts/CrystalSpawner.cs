using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrystalSpawner : MonoBehaviour
{
    [SerializeField] private Crystal _crystalPrefab;
    [SerializeField] private Crystal _goldenCrystalPrefab;
    [SerializeField] private float _spawnInterval = 2f;
    [SerializeField] private int _maxCrystalCount = 5;
    [SerializeField, Range(0f, 1f)] private float _goldenChance = 0.15f;
    [SerializeField] private Vector3 _spawnAreaSize = new Vector3(10f, 1f, 10f);
    [SerializeField] private float _spawnHeight = 0.6f;

    private readonly List<Crystal> _activeCrystals = new();
    private Coroutine _spawnCoroutine;
    private bool _isSpawning = true;

    private void OnEnable()
    {
        _spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    private void OnDisable()
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = null;
        }
    }

    public void StopSpawning() => _isSpawning = false;

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            if (_isSpawning && _activeCrystals.Count < _maxCrystalCount)
                SpawnCrystal();
            yield return new WaitForSeconds(_spawnInterval);
        }
    }

    private void SpawnCrystal()
    {
        Vector3 halfSize = _spawnAreaSize * 0.5f;
        Vector3 localPos = new Vector3(
            Random.Range(-halfSize.x, halfSize.x),
            _spawnHeight,
            Random.Range(-halfSize.z, halfSize.z));
        Vector3 worldPos = transform.TransformPoint(localPos);

        Crystal prefab = Random.value < _goldenChance ? _goldenCrystalPrefab : _crystalPrefab;
        Crystal crystal = Instantiate(prefab, worldPos, Quaternion.identity, transform);

        _activeCrystals.Add(crystal);
        crystal.Expired += OnCrystalExpired;
    }

    private void OnCrystalExpired(Crystal crystal)
    {
        crystal.Expired -= OnCrystalExpired;
        _activeCrystals.Remove(crystal);
    }
}