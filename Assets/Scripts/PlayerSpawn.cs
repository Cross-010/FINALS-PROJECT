using UnityEngine;
using Unity.Netcode;

public class PlayerSpawn : NetworkBehaviour
{
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            SpawnAtAssignedPoint();
        }
    }

    public void SpawnAtAssignedPoint()
    {
        if (!IsServer)
            return;

        if (PlayerSpawnManager.Instance == null)
        {
            Debug.LogError("PlayerSpawnManager not found!");
            return;
        }

        Transform spawnPoint =
            PlayerSpawnManager.Instance.GetSpawnPoint(OwnerClientId);

        if (spawnPoint == null)
            return;

        ClientRpcParams clientRpcParams = new ClientRpcParams
        {
            Send = new ClientRpcSendParams
            {
                TargetClientIds = new ulong[] { OwnerClientId }
            }
        };

        ApplySpawnClientRpc(spawnPoint.position, spawnPoint.rotation, clientRpcParams);
    }

    [ClientRpc]
    void ApplySpawnClientRpc(Vector3 position, Quaternion rotation, ClientRpcParams clientRpcParams = default)
    {
        if (!IsOwner)
            return;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = position;
            rb.rotation = rotation;
        }
        else
        {
            transform.SetPositionAndRotation(position, rotation);
        }
    }
}