using UnityEngine;

/// <summary>
/// FPS Player Controller.
/// Handles movement, jumping, crouching, sprinting, and mouse-look camera.
/// Requires: CharacterController component on same GameObject.
/// Camera should be a child named "PlayerCamera" at eye level.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 9f;
    public float crouchSpeed = 2.5f;
    public float jumpHeight = 1.2f;
    public float gravity = -20f;

    [Header("Camera / Look")]
    public Camera playerCamera;
    [Tooltip("Mouse sensitivity")]
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 85f;

    [Header("Crouch")]
    public float standHeight = 1.8f;
    public float crouchHeight = 1f;
    public float crouchTransitionSpeed = 10f;

    [Header("Head Bob")]
    public bool enableHeadBob = true;
    public float bobFrequency = 2.5f;
    public float bobAmplitude = 0.04f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.3f;
    public LayerMask groundMask = ~0;

    // State
    private CharacterController cc;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isCrouching;
    private float cameraOriginalY;
    private float bobTimer;
    private float xRotation = 0f;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();

        cameraOriginalY = playerCamera.transform.localPosition.y;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        // Don't process movement input when inventory is open
        bool inventoryOpen = InventoryUI.Instance != null && InventoryUI.Instance.IsOpen;

        if (!inventoryOpen)
        {
            HandleLook();
            HandleMovement();
            HandleCrouch();
            HandleItemInput();
        }
        else
        {
            // Unlock cursor for UI
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Gravity always applies
        ApplyGravity();

        if (enableHeadBob && !inventoryOpen)
            HandleHeadBob();
    }

    private void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    private void HandleMovement()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        bool sprinting = Input.GetKey(KeyCode.LeftShift) && !isCrouching;
        float speed = isCrouching ? crouchSpeed : (sprinting ? sprintSpeed : walkSpeed);

        Vector3 move = transform.right * h + transform.forward * v;
        cc.Move(move * speed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded && !isCrouching)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    private void HandleCrouch()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl))
            isCrouching = !isCrouching;

        float targetHeight = isCrouching ? crouchHeight : standHeight;
        cc.height = Mathf.Lerp(cc.height, targetHeight, crouchTransitionSpeed * Time.deltaTime);

        // Adjust camera height
        float camY = isCrouching ? crouchHeight * 0.85f : standHeight * 0.85f;
        Vector3 camPos = playerCamera.transform.localPosition;
        camPos.y = Mathf.Lerp(camPos.y, camY, crouchTransitionSpeed * Time.deltaTime);
        playerCamera.transform.localPosition = camPos;
    }

    private void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        cc.Move(velocity * Time.deltaTime);
    }

    private void HandleHeadBob()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        bool isMoving = (Mathf.Abs(h) + Mathf.Abs(v)) > 0.1f && isGrounded;

        if (isMoving)
        {
            bobTimer += Time.deltaTime * bobFrequency;
            float bobY = Mathf.Sin(bobTimer) * bobAmplitude;
            float bobX = Mathf.Cos(bobTimer * 0.5f) * bobAmplitude * 0.5f;

            Vector3 camPos = playerCamera.transform.localPosition;
            camPos.y = Mathf.Lerp(camPos.y, (isCrouching ? crouchHeight * 0.85f : standHeight * 0.85f) + bobY, 10f * Time.deltaTime);
            camPos.x = Mathf.Lerp(camPos.x, bobX, 10f * Time.deltaTime);
            playerCamera.transform.localPosition = camPos;
        }
        else
        {
            bobTimer = 0;
        }
    }

    private void HandleItemInput()
    {
        if (HotbarController.Instance == null) return;

        // Left click = use/attack
        if (Input.GetMouseButtonDown(0))
            HotbarController.Instance.UseEquipped();

        // Q = drop equipped item
        if (Input.GetKeyDown(KeyCode.Q))
            HotbarController.Instance.DropEquipped();
    }

    public bool IsCrouching => isCrouching;
    public bool IsGrounded => isGrounded;
}
