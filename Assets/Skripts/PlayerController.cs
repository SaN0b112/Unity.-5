using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    private const string ActionMapName = "Player";
    private const string MoveActionName = "Move";
    private const string DashActionName = "Dash";

    [SerializeField] private InputActionAsset _inputActions;
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _dashForce = 12f;
    [SerializeField] private float _dashCooldown = 2f;

    private InputAction _moveAction;
    private InputAction _dashAction;
    private Rigidbody _rigidbody;
    private bool _isControlEnabled = true;
    private float _dashAvailableTime;
    private float _speedBoostEndTime;
    private float _currentSpeedMultiplier = 1f;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        InputActionMap map = _inputActions.FindActionMap(ActionMapName);
        _moveAction = map.FindAction(MoveActionName);
        _dashAction = map.FindAction(DashActionName);
    }

    private void OnEnable()
    {
        _moveAction.Enable();
        _dashAction.Enable();
        _dashAction.performed += OnDashPerformed;
    }

    private void OnDisable()
    {
        _dashAction.performed -= OnDashPerformed;
        _moveAction.Disable();
        _dashAction.Disable();
    }

    public void SetControlEnabled(bool isEnabled) => _isControlEnabled = isEnabled;

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        _currentSpeedMultiplier = multiplier;
        _speedBoostEndTime = Time.time + duration;
    }

    private void FixedUpdate()
    {
        if (!_isControlEnabled) return;

        float currentSpeed = Time.time < _speedBoostEndTime
            ? _moveSpeed * _currentSpeedMultiplier
            : _moveSpeed;

        Vector2 input = _moveAction.ReadValue<Vector2>();
        Vector3 direction = new Vector3(input.x, 0f, input.y);
        Vector3 horizontalVelocity = direction * currentSpeed;

        _rigidbody.linearVelocity = new Vector3(
            horizontalVelocity.x,
            _rigidbody.linearVelocity.y,
            horizontalVelocity.z);

        if (direction.sqrMagnitude > 0.01f)
            _rigidbody.MoveRotation(Quaternion.LookRotation(direction));
    }

    private void OnDashPerformed(InputAction.CallbackContext context)
    {
        if (!_isControlEnabled) return;
        if (Time.time < _dashAvailableTime) return;

        _dashAvailableTime = Time.time + _dashCooldown;
        _rigidbody.AddForce(transform.forward * _dashForce, ForceMode.Impulse);
    }
}