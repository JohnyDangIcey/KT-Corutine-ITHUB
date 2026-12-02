using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    private const string HorizontalAxis = "Horizontal";
    private const string VerticalAxis = "Vertical";

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 120f;

    private CharacterController _controller;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float turnInput = Input.GetAxis(HorizontalAxis);
        float moveInput = Input.GetAxis(VerticalAxis);

        Rotate(turnInput);
        Move(moveInput);
    }

    private void Rotate(float turnInput)
    {
        float turnAmount = turnInput * rotationSpeed * Time.deltaTime;
        transform.Rotate(0f, turnAmount, 0f);
    }

    private void Move(float moveInput)
    {
        Vector3 moveDirection = transform.forward * moveInput;
        _controller.Move(moveDirection * moveSpeed * Time.deltaTime);
    }
}