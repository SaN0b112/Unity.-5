using System;
using System.Collections;
using UnityEngine;

public class GameRound : MonoBehaviour
{
    [SerializeField] private float _roundDuration = 60f;
    [SerializeField] private CrystalSpawner _crystalSpawner;
    [SerializeField] private PlayerController _player;

    public event Action RoundEnded;
    public int Score { get; private set; }

    private Coroutine _roundCoroutine;

    private void OnEnable()
    {
        Crystal.AnyCollected += AddScore;
        if (_crystalSpawner != null) RoundEnded += _crystalSpawner.StopSpawning;
        if (_player != null) RoundEnded += OnRoundEndedForPlayer;
        _roundCoroutine = StartCoroutine(RoundRoutine());
    }

    private void OnDisable()
    {
        Crystal.AnyCollected -= AddScore;
        if (_crystalSpawner != null) RoundEnded -= _crystalSpawner.StopSpawning;
        if (_player != null) RoundEnded -= OnRoundEndedForPlayer;

        if (_roundCoroutine != null)
        {
            StopCoroutine(_roundCoroutine);
            _roundCoroutine = null;
        }
    }

    private void OnRoundEndedForPlayer() => _player.SetControlEnabled(false);

    public void AddScore(int points)
    {
        Score += points;
        Debug.Log($"Score: {Score}");
    }

    private IEnumerator RoundRoutine()
    {
        float remaining = _roundDuration;
        while (remaining > 0f)
        {
            Debug.Log($"Time remaining: {Mathf.CeilToInt(remaining)}");
            yield return new WaitForSeconds(1f);
            remaining -= 1f;
        }

        Debug.Log($"Round ended. Final score: {Score}");
        RoundEnded?.Invoke();
        _roundCoroutine = null;
    }
}