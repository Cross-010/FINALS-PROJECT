
using UnityEngine;
using Unity.Netcode;

public class ItemController : NetworkBehaviour
{
    private const ulong NoHolder = ulong.MaxValue;

    private NetworkVariable<ulong> holderClientId = new NetworkVariable<ulong>(NoHolder, 
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private Transform currentHoldPoint;

    public bool IsHeldBy(ulong clientId)
    {
        return holderClientId.Value == clientId;
    }

    public override void OnNetworkSpawn()
    {
        holderClientId.OnValueChanged += OnHolderChanged;
    }

    public override void OnNetworkDespawn()
    {
        holderClientId.OnValueChanged -= OnHolderChanged;
    }

    void OnHolderChanged(ulong oldValue, ulong newValue)
    {
        if (newValue == NoHolder)
        {
            currentHoldPoint = null;

            if (TryGetComponent(out Rigidbody rb))
            {
                rb.isKinematic = false;
                rb.useGravity = true;
            }

            return;
        }

        if (NetworkManager.Singleton.LocalClientId == newValue)
        {
            NetworkObject playerObject =
                NetworkManager.Singleton.SpawnManager.GetLocalPlayerObject();

            if (playerObject == null)
                return;

            PlayerInteraction interaction =
                playerObject.GetComponent<PlayerInteraction>();

            if (interaction != null)
                currentHoldPoint = interaction.holdPoint;
        }

        if (TryGetComponent(out Rigidbody body))
        {
            body.isKinematic = true;
            body.useGravity = false;
        }
    }

    void LateUpdate()
    {
        if (currentHoldPoint != null && holderClientId.Value != NoHolder)
        {
            transform.position = currentHoldPoint.position;
            transform.rotation = currentHoldPoint.rotation;
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void RequestPickupRpc(NetworkObjectReference playerReference, RpcParams rpcParams = default)
    {
        if (!IsServer || holderClientId.Value != NoHolder)
            return;

        if (!playerReference.TryGet(out NetworkObject playerObject))
            return;

        ulong senderID = rpcParams.Receive.SenderClientId;

        if (playerObject.OwnerClientId != senderID)
            return;

        PlayerInteraction interaction =
            playerObject.GetComponent<PlayerInteraction>();

        if (interaction == null)
            return;

        float distance = Vector3.Distance(playerObject.transform.position, transform.position);

        if (distance > interaction.pickupDistance + 1f)
            return;

        holderClientId.Value = senderID;

        if (TryGetComponent(out Rigidbody rb))
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void RequestThrowRpc(Vector3 direction, float force, RpcParams rpcParams = default)
    {
        if (!IsServer || !IsHeldBy(rpcParams.Receive.SenderClientId))
            return;

        holderClientId.Value = NoHolder;

        if (TryGetComponent(out Rigidbody rb))
        {
            rb.isKinematic = false;
            rb.useGravity = true;

            rb.linearVelocity = Vector3.zero;
            rb.AddForce(direction.normalized * force, ForceMode.Impulse);
        }
    }
}
