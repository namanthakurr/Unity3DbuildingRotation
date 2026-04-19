using UnityEngine;

public class SimpleFPSController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float smoothTime = 0.1f;

    [Header("Mouse")]
    public float mouseSensitivity = 200f;
    public float mouseSmoothTime = 0.05f;
    public Transform cameraHolder;

    [Header("Gravity")]
    public float gravity = -9.81f;

    float xRotation = 0f;
    float yVelocity = 0f;

    Vector2 currentMouseDelta;
    Vector2 currentMouseDeltaVelocity;

    Vector3 currentVelocity;

    CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Look();
        Move();
    }

    void Look()
    {
        // 🔥 RAW INPUT
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        Vector2 targetMouseDelta = new Vector2(mouseX, mouseY);

        // 🔥 SMOOTH MOUSE
        currentMouseDelta = Vector2.SmoothDamp(
            currentMouseDelta,
            targetMouseDelta,
            ref currentMouseDeltaVelocity,
            mouseSmoothTime
        );

        // 🔥 VERTICAL LOOK
        xRotation -= currentMouseDelta.y;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 🔥 HORIZONTAL LOOK
        transform.Rotate(Vector3.up * currentMouseDelta.x);
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 targetMove = transform.right * x + transform.forward * z;
        targetMove *= speed;

        // 🔥 SMOOTH MOVEMENT
        currentVelocity = Vector3.Lerp(currentVelocity, targetMove, smoothTime);

        // 🔥 GRAVITY
        if (controller.isGrounded && yVelocity < 0)
        {
            yVelocity = -2f;
        }

        yVelocity += gravity * Time.deltaTime;

        Vector3 finalMove = currentVelocity + Vector3.up * yVelocity;

        controller.Move(finalMove * Time.deltaTime);
    }
}