using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float mouseSensitivity = 100f; // Adjust in Inspector
    public Transform playerCamera;        // Drag PlayerCamera here

    float xRotation = 0f;

    void Start()
    {
        // Lock and hide the cursor for FPS
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Read mouse input
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Calculate vertical rotation (clamped)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Apply rotation to camera (X axis)
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Apply horizontal rotation to player (Y axis)
        transform.Rotate(Vector3.up * mouseX);
    }
}