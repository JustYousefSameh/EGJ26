using Cinemachine;
using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class RobotCharacterController : MonoBehaviour
{
    [SerializeField] AnimationCurve accelerationCurve;
    [SerializeField] AnimationCurve decelerationCurve;
    private float currentAccelerationTime = 0f;

    private CharacterController controller;

    [Header("References")]
    [SerializeField] private InputReader inputReader;
    [SerializeField] private CinemachineFreeLook cinemachineFreeLook;


    [Header("Settings")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float rotationSpeed = 5f;

    Transform mainCam;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -9.81f;

    private float currentSpeed = 0f;
    private float velocity;
    private float velocityY;

    const float Threashold = 0.1f;
    private Vector3 lastAdjustedDirection;

    private MovementState movementState = MovementState.Idle;
    private MovementState GetMovementState(float speed, float inputMagnitude)
    {
        if (inputMagnitude < Threashold && speed < 0.1f)
            return MovementState.Idle;
        else if (speed < moveSpeed && inputMagnitude > Threashold)
            return MovementState.Acceleration;
        else if (speed > 9.9f && inputMagnitude > Threashold)
            return MovementState.Moving;
        else
            return MovementState.Deacceleration;
    }


    void Awake()
    {
        mainCam = Camera.main.transform;
        controller = GetComponent<CharacterController>();

        inputReader.Jump += OnJump;
    }

    void Update()
    {
        HandleMovement();
        HandleGravity();
    }

    void HandleMovement()
    {

        var movDir = new Vector3(inputReader.Direction.x, 0, inputReader.Direction.y).normalized;
        var adjustedDirection = Quaternion.AngleAxis(mainCam.eulerAngles.y, Vector3.up) * movDir;

        movementState = GetMovementState(currentSpeed, adjustedDirection.magnitude);

        float acdelerationFactor;

        Quaternion targetRotation = Quaternion.LookRotation(movDir);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        switch (movementState)
        {
            case MovementState.Idle:
                currentAccelerationTime = 0f;
                break;
            case MovementState.Acceleration:
                currentAccelerationTime += Time.deltaTime;
                currentAccelerationTime = Mathf.Clamp01(currentAccelerationTime);

                acdelerationFactor = accelerationCurve.Evaluate(currentAccelerationTime);
                Move(acdelerationFactor * adjustedDirection);
                break;
            case MovementState.Moving:
                Move(adjustedDirection);
                lastAdjustedDirection = adjustedDirection;
                break;
            case MovementState.Deacceleration:
                currentAccelerationTime -= Time.deltaTime;
                currentAccelerationTime = Mathf.Clamp01(currentAccelerationTime);

                acdelerationFactor = decelerationCurve.Evaluate(1 - currentAccelerationTime);
                Move(acdelerationFactor * lastAdjustedDirection);
                break;
        }

        currentSpeed = new Vector2(controller.velocity.x, controller.velocity.z).magnitude;
    }

    void HandleGravity()
    {
        velocityY += gravity * Time.deltaTime;

        if (controller.isGrounded && velocityY < 0)
        {
            velocityY = -2f;
        }

        controller.Move(new Vector3(0, velocityY * Time.deltaTime * moveSpeed, 0));
    }

    void OnJump()
    {
        if (controller.isGrounded)
        {
            velocityY = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    void SmoothSpeed(float value)
    {
        currentSpeed = Mathf.SmoothDamp(currentSpeed, value, ref velocity, 0.1f);
    }

    void Move(Vector3 mag)
    {
        var move = moveSpeed * Time.deltaTime * mag;
        controller.Move(move);

    }


}

public enum MovementState
{
    Idle,
    Acceleration,
    Moving,
    Deacceleration
}
