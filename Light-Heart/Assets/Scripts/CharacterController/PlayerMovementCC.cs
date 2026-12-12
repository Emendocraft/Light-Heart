using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementCC : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference sprintAction;
    private const float mouseDeltaScale = 0.1f;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float staminaDrainRate = 20f;
    public float staminaRegenRate = 15f;
    public float staminaRegenDelay = 1.5f;
    public float staminaPercent => currentStamina / maxStamina;

    private float currentStamina;
    private float regenDelayTimer;

    public float walkspeed = 6f;
    public float sprintspeed = 10f;
    public float mouseSensitivity = 2.5f;
    public float minPitch = -10f;
    public float maxPitch = 60f;
    public float rotationSpeed = 720f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;

    public Camera playerCamera;
    public float normalFOV = 60f;
    public float sprintFOV = 70f;
    public float fovSpeed = 8f;

    public Transform cameraTransform;
    public Transform groundCheck;
    public LayerMask groundMask;

    public float groundDistance = 0.4f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    float xRotation = 0f;
    float yRotation = 0f;

    private void OnEnable()
    {
        moveAction.action.Enable();
        lookAction.action.Enable();
        jumpAction.action.Enable();
        sprintAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        lookAction.action.Disable();
        jumpAction.action.Disable();
        sprintAction.action.Disable();
    }
    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;

        currentStamina = maxStamina;
    }

    void Update()
    {
        HandleMovement();
        HandleMouseLook();
    }

    void HandleMouseLook()
    {
        Vector2 lookInput = lookAction.action.ReadValue<Vector2>();
        float mouseX = lookInput.x * mouseSensitivity * mouseDeltaScale;
        float mouseY = lookInput.y * mouseSensitivity * mouseDeltaScale;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);

        cameraTransform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }

    void HandleMovement()
    {
        // Ground check
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
        float x = moveInput.x;
        float z = moveInput.y;

        // Check if sprint key is held
        bool hasMoveInput = moveInput.sqrMagnitude > 0.01f;
        bool wantsToSprint = sprintAction.action.IsPressed() && hasMoveInput && isGrounded;
        bool isSprinting = wantsToSprint && currentStamina > 0f;
        HandleStamina(isSprinting);
        HandleFOV(isSprinting);

        float currentSpeed = isSprinting ? sprintspeed : walkspeed;

        // Make sure that when moving the player follows the camera
        Quaternion yawRotation = Quaternion.Euler(0f, yRotation, 0f);
        Vector3 camForward = yawRotation * Vector3.forward;
        Vector3 camRight = yawRotation * Vector3.right;

        Vector3 move = camRight * x + camForward * z;
        move = Vector3.ClampMagnitude(move, 1f); // Diagonal movement is not faster than normal movement anymore
        controller.Move(move * currentSpeed * Time.deltaTime);

        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
        
        // Jump
        if (jumpAction.action.WasPressedThisFrame() && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // Change FOV while sprinting

    void HandleFOV(bool isSprinting)
    {
        float targetFOV = isSprinting ? sprintFOV : normalFOV;

        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, fovSpeed * Time.deltaTime);
    }

    // Handle Stamina while sprinting

    void HandleStamina(bool isSprinting)
    {
        if (isSprinting)
        {
            currentStamina -= staminaDrainRate * Time.deltaTime;
            currentStamina = Mathf.Max(currentStamina, 0f);
            regenDelayTimer = staminaRegenDelay;
        }
        else
        {
            if (regenDelayTimer > 0f)
            {
                regenDelayTimer -= Time.deltaTime;
            }
            else
            {
                currentStamina += staminaRegenRate * Time.deltaTime;
                currentStamina = Mathf.Min(currentStamina, maxStamina);
            }
        }
    }
}

