using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerInteraction : NetworkBehaviour
{
    public PlayerInput playerInput;
    public Camera playerCamera;
    public Transform holdPoint;

    public float pickupDistance = 3f;

    public AudioSource audioSource;
    public AudioClip pickupSound;
    public AudioClip storeSound;

    private InputAction interactAction;
    private InputAction storeAction;

    private ItemController heldItem;
    private ItemController pendingItem;

    private PlayerInventory inventory;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            enabled = false;
            return;
        }

        if (playerInput == null)
            playerInput = GetComponent<PlayerInput>();

        inventory = GetComponent<PlayerInventory>();

        if (playerInput == null)
            Debug.LogError("PlayerInput is missing!");

        if (playerCamera == null)
            Debug.LogError("PlayerCamera is missing!");

        if (holdPoint == null)
            Debug.LogError("HoldPoint is missing!");

        if (inventory == null)
            Debug.LogError("PlayerInventory is missing!");

        if (playerInput == null || playerCamera == null || holdPoint == null || inventory == null)
        {
            enabled = false;
            return;
        }

        interactAction = playerInput.actions.FindAction("Interact");
        storeAction = playerInput.actions.FindAction("Store");

        if (interactAction == null || storeAction == null)
        {
            Debug.LogError("Interact or Store action was not found!");
            enabled = false;
        }
    }

    void Update()
    {
        if (!IsOwner || interactAction == null || storeAction == null)
            return;

        CheckHeldItem();

        if (interactAction.WasPressedThisFrame())
        {
            PickUpItem();
        }

        if (storeAction.WasPressedThisFrame() && heldItem != null)
        {
            StoreItem();
        }
    }

    void CheckHeldItem()
    {
        if (pendingItem != null)
        {
            if (pendingItem.IsHeldBy(OwnerClientId))
            {
                heldItem = pendingItem;
                pendingItem = null;

                if (audioSource != null && pickupSound != null)
                    audioSource.PlayOneShot(pickupSound);
            }
            else if (!pendingItem.IsSpawned)
            {
                pendingItem = null;
            }
        }

        if (heldItem != null && !heldItem.IsHeldBy(OwnerClientId))
            heldItem = null;
    }

    void PickUpItem()
    {
        if (heldItem != null || pendingItem != null)
            return;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, pickupDistance))
        {
            ItemController item = hit.collider.GetComponentInParent<ItemController>();

            if (item == null || !item.IsSpawned)
                return;

            pendingItem = item;

            item.RequestPickupRpc(new NetworkObjectReference(NetworkObject));
        }
    }

    void StoreItem()
    {
        if (heldItem == null)
            return;

        if (!inventory.HasSpace())
        {
            Debug.Log("Inventory is full!");
            return;
        }

        heldItem.RequestStoreRpc(
            new NetworkObjectReference(NetworkObject)
        );

        heldItem = null;

        if (audioSource != null && storeSound != null)
            audioSource.PlayOneShot(storeSound);
    }
}