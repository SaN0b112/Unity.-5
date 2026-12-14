using System;
using System.Collections;
using UnityEngine;

public class Crystal : MonoBehaviour
{
    public static event Action<int> AnyCollected;

    [SerializeField] private int _points = 10;
    [SerializeField] private float _lifetime = 6f;
    [SerializeField] private float _blinkDuration = 2f;
    [SerializeField] private float _blinkInterval = 0.15f;
    [SerializeField] private float _growDuration = 0.5f;
    [SerializeField] private float _rotationSpeed = 90f;
    [SerializeField] private Transform _visualTransform;

    [Header("Golden Variant")]
    [SerializeField] private float _speedBoostMultiplier = 1f;
    [SerializeField] private float _speedBoostDuration = 0f;

    public event Action<Crystal> Expired;

    private Vector3 _targetScale;
    private Renderer _renderer;
    private Coroutine _lifecycleCoroutine;
    private bool _isRemoved;

    private void Awake()
    {
        _targetScale = _visualTransform.localScale;
        _visualTransform.localScale = Vector3.zero;
        _renderer = _visualTransform.GetComponentInChildren<Renderer>();
    }

    private void OnEnable()
    {
        _lifecycleCoroutine = StartCoroutine(LifecycleRoutine());
    }

    private void OnDisable()
    {
        if (_lifecycleCoroutine != null)
        {
            StopCoroutine(_lifecycleCoroutine);
            _lifecycleCoroutine = null;
        }
    }

    private void Update()
    {
        _visualTransform.Rotate(0f, _rotationSpeed * Time.deltaTime, 0f);
    }

    private IEnumerator LifecycleRoutine()
    {
        float growTimer = 0f;
        while (growTimer < _growDuration)
        {
            growTimer += Time.deltaTime;
            _visualTransform.localScale = Vector3.Lerp(Vector3.zero, _targetScale, growTimer / _growDuration);
            yield return null;
        }
        _visualTransform.localScale = _targetScale;

        yield return new WaitForSeconds(_lifetime - _blinkDuration);

        float blinkTimer = 0f;
        bool isVisible = true;
        while (blinkTimer < _blinkDuration)
        {
            blinkTimer += Time.deltaTime;
            if (blinkTimer >= _blinkInterval)
            {
                blinkTimer -= _blinkInterval;
                isVisible = !isVisible;
                if (_renderer != null) _renderer.enabled = isVisible;
            }
            yield return null;
        }

        Remove(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_isRemoved) return;
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null && _speedBoostMultiplier > 1f)
            player.ApplySpeedBoost(_speedBoostMultiplier, _speedBoostDuration);

        Remove(true);
    }

    private void Remove(bool wasCollected)
    {
        if (_isRemoved) return;
        _isRemoved = true;

        if (wasCollected)
            AnyCollected?.Invoke(_points);
        else
            Expired?.Invoke(this);

        Destroy(gameObject);
    }
}