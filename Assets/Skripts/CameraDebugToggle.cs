using UnityEngine;

public class CameraDebugToggle : MonoBehaviour
{
    [SerializeField] private SecurityCamera _securityCamera;
    [SerializeField] private KeyCode _toggleKey = KeyCode.F;

    private void Update()
    {
        if (Input.GetKeyDown(_toggleKey))
            _securityCamera.SetActive(!_securityCamera.IsActive);
    }
}