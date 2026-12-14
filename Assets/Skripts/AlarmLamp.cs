using System.Collections;
using UnityEngine;

public class AlarmLamp : MonoBehaviour
{
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField] private SecurityCamera _securityCamera;
    [SerializeField] private Renderer _lampRenderer;
    [SerializeField] private Color _idleColor = Color.green;
    [SerializeField] private Color _alarmColor = Color.red;
    [SerializeField] private float _alarmDuration = 3f;
    [SerializeField] private float _blinkInterval = 0.2f;

    private Material _lampMaterial;
    private Coroutine _alarmCoroutine;

    private void Awake()
    {
        _lampMaterial = _lampRenderer.material;
        _lampMaterial.EnableKeyword("_EMISSION");
        SetColor(_idleColor);
    }

    private void OnEnable()
    {
        if (_securityCamera != null)
            _securityCamera.PlayerDetected += StartAlarm;
    }

    private void OnDisable()
    {
        if (_securityCamera != null)
            _securityCamera.PlayerDetected -= StartAlarm;
    }

    private void StartAlarm()
    {
        if (_alarmCoroutine != null)
            StopCoroutine(_alarmCoroutine);
        _alarmCoroutine = StartCoroutine(AlarmRoutine());
    }

    private IEnumerator AlarmRoutine()
    {
        float elapsed = 0f;
        float blinkTimer = 0f;
        bool isRed = true;

        while (elapsed < _alarmDuration)
        {
            elapsed += Time.deltaTime;
            blinkTimer += Time.deltaTime;

            if (blinkTimer >= _blinkInterval)
            {
                blinkTimer -= _blinkInterval;
                isRed = !isRed;
                SetColor(isRed ? _alarmColor : _idleColor);
            }

            yield return null;
        }

        SetColor(_idleColor);
        _alarmCoroutine = null;
    }

    private void SetColor(Color color)
    {
        _lampMaterial.SetColor(BaseColorId, color);
        _lampMaterial.SetColor(EmissionColorId, color);
    }
}