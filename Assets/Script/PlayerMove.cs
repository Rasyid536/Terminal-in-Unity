using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Mouse Look Settings")]
    public float mouseSensitivity = 150f;

    public Transform cameraHolder; // Drag Camera (child) ke sini di Inspector

    private float rotationY = 0f; // Rotasi badan (horizontal)
    private float rotationX = 0f; // Rotasi kamera (vertikal)

    void Start()
    {
        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;
    }

    void Update()
    {
        // === MOVEMENT WASD ===
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 moveDir = (transform.forward * v + transform.right * h).normalized;
        transform.position += moveDir * moveSpeed * Time.deltaTime;

        // === MOUSE LOOK ===
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Rotasi horizontal player (Y)
        rotationY += mouseX;
        transform.rotation = Quaternion.Euler(0f, rotationY, 0f);

        // Rotasi vertikal kamera (X) — dibatasi agar tidak muter 360 derajat
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -80f, 80f);
        cameraHolder.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
    }
}
