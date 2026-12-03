using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerInteraction : NetworkBehaviour
{
    public PlayerInput playerInput;
    public Camera playerCamera;
    public Transform holdPoint;

    public float pickupDistance = 3f;
    public float throwForce = 10f;

    public AudioSource audioSource;
    public AudioClip pickupSound;
    public AudioClip throwSound;

    private InputAction interactAction;
    private InputAction throwAction;

    private ItemController heldItem;
    private ItemController pendingItem;

    private float pendingPickupTime;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            enabled = false;
            return;
        }

        interactAction = playerInput.actions["Interact"];
        throwAction = playerInput.actions["Throw"];
    }

    void Update()
    {
        if (!IsOwner)
            return;

        CheckPickupStatus();

        if (interactAction.WasPressedThisFrame())
        {
            PickUpItem();
        }

        if (throwAction.WasPressedThisFrame() && heldItem != null)
        {
            ThrowItem();
        }
    }

    void CheckPickupStatus()
    {
        if (pendingItem == null)
            return;

        if (pendingItem.IsHeldBy(OwnerClientId))
        {
            heldItem = pendingItem;
            pendingItem = null;

            if (audioSource != null && pickupSound != null)
            {
                audioSource.PlayOneShot(pickupSound);
            }
        }
        else if (Time.time - pendingPickupTime > 1f)
        {
            pendingItem = null;
        }

        if (heldItem != null && !heldItem.IsHeldBy(OwnerClientId))
        {
            heldItem = null;
        }
    }

    void PickUpItem()
    {
        if (heldItem != null || pendingItem != null)
            return;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, pickupDistance))
        {
            ItemController item = hit.collider.GetComponentInParent<ItemController>();

            if (item != null && !item.isHeld)
            {
                pendingItem = item;
                pendingPickupTime = Time.time;

                item.RequestPickupRpc(new NetworkObjectReference(NetworkObject));
            }
        }
    }

    void ThrowItem()
    {
        if (heldItem == null)
            return;

        Vector3 throwDirection = playerCamera.transform.forward;

        heldItem.RequestThrowRpc(throwDirection, throwForce);

        heldItem = null;

        if (audioSource != null && throwSound != null)
        {
            audioSource.PlayOneShot(throwSound);
        }
    }
}
