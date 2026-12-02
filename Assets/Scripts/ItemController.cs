
using UnityEngine;
using Unity.Netcode;

public class ItemController : NetworkBehaviour
{
    private Rigidbody rb;
    private Collider itemCollider;

    private NetworkVariable<bool> held = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private NetworkVariable<ulong> holderClientId = new NetworkVariable<ulong>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private Transform currentHoldPoint;

    public bool isHeld
    {
        get { return held.Value; }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        itemCollider = GetComponent<Collider>();
    }

    public override void OnNetworkSpawn()
    {
        held.OnValueChanged += OnHeldChanged;
        ApplyHeldState(held.Value);
    }

    public override void OnNetworkDespawn()
    {
        held.OnValueChanged -= OnHeldChanged;
    }

    void OnHeldChanged(bool oldValue, bool newValue)
    {
        ApplyHeldState(newValue);
    }

    void ApplyHeldState(bool value)
    {
        if (itemCollider != null)
        {
            itemCollider.enabled = !value;
        }

        if (IsServer && rb != null)
        {
            rb.isKinematic = value;
        }
    }

    public bool IsHeldBy(ulong clientId)
    {
        return held.Value && holderClientId.Value == clientId;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void RequestPickupRpc(NetworkObjectReference playerReference, RpcParams rpcParams = default)
    {
        if (held.Value)
            return;

        if (!playerReference.TryGet(out NetworkObject playerObject))
            return;

        ulong senderId = rpcParams.Receive.SenderClientId;

        if (playerObject.OwnerClientId != senderId)
            return;

        PlayerInteraction interaction = playerObject.GetComponent<PlayerInteraction>();

        if (interaction == null || interaction.holdPoint == null)
            return;

        float distance = Vector3.Distance(playerObject.transform.position, transform.position);

        if (distance > interaction.pickupDistance + 1f)
            return;

        holderClientId.Value = senderId;
        currentHoldPoint = interaction.holdPoint;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        held.Value = true;

        transform.SetPositionAndRotation(currentHoldPoint.position, currentHoldPoint.rotation);
    }

    void Update()
    {
        if (!IsServer || !held.Value)
            return;

        if (currentHoldPoint == null)
        {
            if (NetworkManager.Singleton == null)
                return;

            NetworkObject playerObject = NetworkManager.Singleton.SpawnManager.GetPlayerNetworkObject(holderClientId.Value);

            if (playerObject == null)
                return;

            PlayerInteraction interaction =
                playerObject.GetComponent<PlayerInteraction>();

            if (interaction == null)
                return;

            currentHoldPoint = interaction.holdPoint;
        }

        if (currentHoldPoint != null)
        {
            transform.SetPositionAndRotation(currentHoldPoint.position, currentHoldPoint.rotation);
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void RequestThrowRpc(Vector3 direction, float force, RpcParams rpcParams = default)
    {
        if (!held.Value)
            return;

        ulong senderId = rpcParams.Receive.SenderClientId;

        if (senderId != holderClientId.Value)
            return;

        currentHoldPoint = null;
        held.Value = false;

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.AddForce(direction.normalized * force, ForceMode.Impulse);
        }

        holderClientId.Value = 0;
    }
}
