
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float gravity = -20f;
    public float jumpHeight = 1.5f;

    [Header("Camera")]
    public Transform playerCamera;
    public float mouseSensitivity = 200f;

    [Header("Camera Zoom")]
    public float normalFOV = 60f;
    public float zoomFOV = 40f;
    public float zoomSpeed = 8f;

    [Header("Sounds")]
    public AudioSource runAudioSource;
    public AudioSource jumpAudioSource;

    private CharacterController controller;
    private Vector3 velocity;
    private float xRotation = 0f;

    private float jumpBuffer = 0f;
    private float jumpBufferTime = 0.15f;

    private Camera cameraComponent;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (playerCamera != null)
        {
            cameraComponent = playerCamera.GetComponent<Camera>();

            if (cameraComponent != null)
                normalFOV = cameraComponent.fieldOfView;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Move();
        Look();
        UpdateCameraZoom();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        move = Vector3.ClampMagnitude(move, 1f);

        // Запоминание нажатия прыжка
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpBuffer = jumpBufferTime;
        }
        else
        {
            jumpBuffer -= Time.deltaTime;
        }

        // Проверка земли
        bool grounded = controller.isGrounded;

        if (grounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Прыжок
        if (jumpBuffer > 0f && grounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpBuffer = 0f;

            // Звук прыжка
            if (jumpAudioSource != null)
            {
                jumpAudioSource.PlayOneShot(
                    jumpAudioSource.clip
                );
            }
        }

        // Гравитация
        velocity.y += gravity * Time.deltaTime;

        // Движение
        Vector3 finalMove = move * speed;
        finalMove.y = velocity.y;

        controller.Move(finalMove * Time.deltaTime);

        // Звук бега
        bool isMoving = move.sqrMagnitude > 0.01f;
        bool shouldPlayRunSound = grounded && isMoving;

        if (runAudioSource != null)
        {
            if (shouldPlayRunSound && !runAudioSource.isPlaying)
            {
                runAudioSource.Play();
            }
            else if (!shouldPlayRunSound && runAudioSource.isPlaying)
            {
                runAudioSource.Stop();
            }
        }
    }

    void Look()
    {
        if (playerCamera == null) return;

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        float mouseX = Input.GetAxisRaw("Mouse X")
            * mouseSensitivity * Time.deltaTime;

        float mouseY = Input.GetAxisRaw("Mouse Y")
            * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.localRotation =
            Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);
    }

    void UpdateCameraZoom()
    {
        if (cameraComponent == null)
            return;

        float targetFOV = Input.GetMouseButton(1)
            ? zoomFOV
            : normalFOV;

        cameraComponent.fieldOfView = Mathf.Lerp(
            cameraComponent.fieldOfView,
            targetFOV,
            zoomSpeed * Time.deltaTime
        );
    }
}
