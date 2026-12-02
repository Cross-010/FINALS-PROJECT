using UnityEngine;
using Unity.Netcode;

public class ItemController : NetworkBehaviour
{
    private const ulong NoHolder = ulong.MaxValue;

    [Header("Item Settings")]
    public int itemID = -1;

    private NetworkVariable<ulong> holderClientId = new NetworkVariable<ulong>(NoHolder, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public bool IsHeldBy(ulong clientId)
    {
        return holderClientId.Value == clientId;
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer)
            return;

        switch (gameObject.name)
        {
            case "Sword":
                itemID = 0;
                break;

            case "Axe":
                itemID = 1;
                break;

            case "Spear":
                itemID = 2;
                break;

            case "Shield":
                itemID = 3;
                break;

            case "Armor":
                itemID = 4;
                break;

            default:
                Debug.LogError("Unknown item name: " + gameObject.name);
                break;
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void RequestPickupRpc(NetworkObjectReference playerReference, RpcParams rpcParams = default)
    {
        if (!IsServer || holderClientId.Value != NoHolder)
            return;

        if (itemID < 0 || itemID > 4)
            return;

        if (!playerReference.TryGet(out NetworkObject playerObject))
            return;

        ulong senderID = rpcParams.Receive.SenderClientId;

        if (playerObject.OwnerClientId != senderID)
            return;

        PlayerInteraction interaction =
            playerObject.GetComponent<PlayerInteraction>();

        if (interaction == null || interaction.holdPoint == null)
            return;

        float distance = Vector3.Distance(
            playerObject.transform.position,
            transform.position
        );

        if (distance > interaction.pickupDistance + 1f)
            return;

        holderClientId.Value = senderID;

        if (!NetworkObject.TrySetParent(playerObject, false))
        {
            holderClientId.Value = NoHolder;
            return;
        }

        transform.localPosition = playerObject.transform.InverseTransformPoint(interaction.holdPoint.position);

        transform.localRotation =
            Quaternion.Inverse(playerObject.transform.rotation) *
            interaction.holdPoint.rotation;

        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void RequestStoreRpc(NetworkObjectReference playerReference, RpcParams rpcParams = default)
    {
        if (!IsServer)
            return;

        if (!playerReference.TryGet(out NetworkObject playerObject))
            return;

        ulong senderID = rpcParams.Receive.SenderClientId;

        if (playerObject.OwnerClientId != senderID)
            return;

        if (holderClientId.Value != senderID)
            return;

        PlayerInventory inventory =
            playerObject.GetComponent<PlayerInventory>();

        if (inventory == null || !inventory.HasSpace())
            return;

        inventory.AddItemServer(itemID);

        NetworkObject.Despawn(true);
    }
}
