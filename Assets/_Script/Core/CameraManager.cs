using Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] InputReader inputReader;
    [SerializeField] CinemachineFreeLook cinemachineFreeLook;

    [SerializeField, Range(0.1f, 10f)] float rotationSpeed = 1f;

    void OnEnable()
    {
        inputReader.Look += OnLook;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void OnDisable()
    {
        inputReader.Look -= OnLook;
    }

    public void OnLook(Vector2 lookInput)
    {
        cinemachineFreeLook.m_XAxis.m_InputAxisValue = lookInput.x * rotationSpeed * Time.fixedDeltaTime;
        cinemachineFreeLook.m_YAxis.m_InputAxisValue = lookInput.y * rotationSpeed * Time.fixedDeltaTime;
    }
}
