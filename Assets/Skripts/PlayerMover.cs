using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    private const string TurnAxisName = "Horizontal";
    private const string MoveAxisName = "Vertical";

    [SerializeField] private float _turnSpeed = 120f;
    [SerializeField] private float _moveSpeed = 3f;

    private void Update()
    {
        float turnInput = Input.GetAxis(TurnAxisName);
        float moveInput = Input.GetAxis(MoveAxisName);

        transform.Rotate(0f, turnInput * _turnSpeed * Time.deltaTime, 0f);
        transform.Translate(Vector3.forward * (moveInput * _moveSpeed * Time.deltaTime));
    }
}