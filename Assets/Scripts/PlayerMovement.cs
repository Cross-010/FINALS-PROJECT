using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerMovement : NetworkBehaviour
{
    [Header("References")]
    public PlayerInput playerInput;
    public CameraController cameraController;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 13f;
    public float jumpForce = 8f;

    public bool isGrounded;

    private InputAction moveAction;
    private InputAction jumpAction;

    private bool isSprinting;
    private Rigidbody rb;
    private Vector2 moveInput;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            if (playerInput != null)
                playerInput.enabled = false;

            enabled = false;
            return;
        }

        rb = GetComponent<Rigidbody>();

        if (playerInput == null)
            playerInput = GetComponent<PlayerInput>();

        if (playerInput == null || cameraController == null || rb == null)
        {
            Debug.LogError("PlayerMovement is missing a required reference!");
            enabled = false;
            return;
        }

        moveAction = playerInput.actions.FindAction("Move");
        jumpAction = playerInput.actions.FindAction("Jump");

        if (moveAction == null || jumpAction == null)
        {
            Debug.LogError("Move or Jump action was not found!");
            enabled = false;
        }
    }

    void Update()
    {
        if (!IsOwner || moveAction == null || jumpAction == null)
            return;

        moveInput = moveAction.ReadValue<Vector2>();

        if (Keyboard.current != null)
        {
            isSprinting = Keyboard.current.leftCtrlKey.isPressed;
        }

        if (jumpAction.WasPressedThisFrame() && isGrounded)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                jumpForce,
                rb.linearVelocity.z
            );

            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        if (!IsOwner || rb == null || cameraController == null)
            return;

        Vector3 forward = cameraController.Forward;
        Vector3 right = cameraController.Right;

        Vector3 move = forward * moveInput.y + right * moveInput.x;

        if (move.sqrMagnitude > 1f)
            move.Normalize();

        float currentSpeed;

        if (isSprinting)
            currentSpeed = sprintSpeed;
        else
            currentSpeed = moveSpeed;

        rb.linearVelocity = new Vector3(
            move.x * currentSpeed,
            rb.linearVelocity.y,
            move.z * currentSpeed
        );
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }
}
