using System;
using System.Collections;
using UnityEngine;

public class SecurityCamera : MonoBehaviour
{
    private const string PlayerTag = "Player";
    private const float AngleTolerance = 0.1f;

    [Header("Patrol")]
    [SerializeField] private float _rotationSpeed = 30f;
    [SerializeField] private float _patrolAngle = 45f;
    [SerializeField] private float _pauseDuration = 1f;

    public event Action PlayerDetected;
    public bool IsActive { get; private set; } = true;

    private float _startRotationY;
    private Coroutine _patrolCoroutine;

    private void Awake()
    {
        _startRotationY = transform.eulerAngles.y;
    }

    private void OnEnable()
    {
        _patrolCoroutine = StartCoroutine(PatrolRoutine());
    }

    private void OnDisable()
    {
        if (_patrolCoroutine != null)
        {
            StopCoroutine(_patrolCoroutine);
            _patrolCoroutine = null;
        }
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
    }

    private IEnumerator PatrolRoutine()
    {
        while (true)
        {
            yield return RotateTo(_startRotationY - _patrolAngle);
            yield return WaitWhileActive(_pauseDuration);
            yield return RotateTo(_startRotationY + _patrolAngle);
            yield return WaitWhileActive(_pauseDuration);
        }
    }

    private IEnumerator RotateTo(float targetY)
    {
        while (Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.y, targetY)) > AngleTolerance)
        {
            if (IsActive)
            {
                float newY = Mathf.MoveTowardsAngle(
                    transform.eulerAngles.y, targetY, _rotationSpeed * Time.deltaTime);
                transform.rotation = Quaternion.Euler(0f, newY, 0f);
            }
            yield return null;
        }
    }

    private IEnumerator WaitWhileActive(float duration)
    {
        float timer = 0f;
        while (timer < duration)
        {
            if (IsActive) timer += Time.deltaTime;
            yield return null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsActive) return;
        if (!other.CompareTag(PlayerTag)) return;

        PlayerDetected?.Invoke();
    }
}