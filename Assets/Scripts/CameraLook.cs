using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class CameraLook : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Rigidbody playerRigidbody;

    [Header("Camera Settings")]
    public float mouseSensitivity = 0.15f;
    public float eyeHeight = 1.6f;
    public float minPitch = -80f;
    public float maxPitch = 80f;

    private float horizontalRotation;
    private float verticalRotation;

    private NetworkObject playerNetworkObject;
    private Camera playerCamera;
    private AudioListener audioListener;
    private bool initialized;

    void Awake()
    {
        playerNetworkObject = GetComponentInParent<NetworkObject>();
        playerCamera = GetComponent<Camera>();
        audioListener = GetComponent<AudioListener>();
    }

    void Update()
    {
        if (!initialized)
        {
            InitializeCamera();
            return;
        }

        if (Mouse.current == null)
            return;

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 mouseInput = Mouse.current.delta.ReadValue();

            horizontalRotation += mouseInput.x * mouseSensitivity;
            verticalRotation -= mouseInput.y * mouseSensitivity;

            verticalRotation = Mathf.Clamp(
                verticalRotation,
                minPitch,
                maxPitch
            );
        }

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void InitializeCamera()
    {
        if (playerNetworkObject == null)
            return;

        if (!playerNetworkObject.IsSpawned)
            return;

        if (!playerNetworkObject.IsOwner)
        {
            if (playerCamera != null)
                playerCamera.enabled = false;

            if (audioListener != null)
                audioListener.enabled = false;

            enabled = false;
            return;
        }

        if (player == null)
            player = playerNetworkObject.transform;

        if (playerRigidbody == null)
            playerRigidbody = playerNetworkObject.GetComponent<Rigidbody>();

        horizontalRotation = player.eulerAngles.y;

        if (playerCamera != null)
            playerCamera.enabled = true;

        if (audioListener != null)
            audioListener.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        initialized = true;
    }

    void FixedUpdate()
    {
        if (!initialized || playerRigidbody == null)
            return;

        playerRigidbody.MoveRotation(
            Quaternion.Euler(0f, horizontalRotation, 0f)
        );
    }

    void LateUpdate()
    {
        if (!initialized || player == null)
            return;

        transform.position = player.position + Vector3.up * eyeHeight;

        transform.rotation = Quaternion.Euler(
            verticalRotation,
            horizontalRotation,
            0f
        );
    }

    void OnDisable()
    {
        if (initialized)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
