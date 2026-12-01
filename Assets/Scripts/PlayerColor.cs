using UnityEngine;
using Unity.Netcode;

public class PlayerColor : NetworkBehaviour
{
    [Header("Headband Renderer")]
    public Renderer headbandRenderer;

    [Header("Headband Materials")]
    public Material blueMaterial;
    public Material purpleMaterial;
    public Material greenMaterial;
    public Material yellowMaterial;

    private NetworkVariable<int> colorIndex = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        colorIndex.OnValueChanged += OnColorChanged;

        if (IsServer)
        {
            colorIndex.Value = (int)(OwnerClientId % 4);
        }

        ApplyColor();
    }

    void OnColorChanged(int oldValue, int newValue)
    {
        ApplyColor();
    }

    void ApplyColor()
    {
        if (headbandRenderer == null)
            return;

        switch (colorIndex.Value)
        {
            case 0:
                headbandRenderer.material = blueMaterial;
                break;

            case 1:
                headbandRenderer.material = purpleMaterial;
                break;

            case 2:
                headbandRenderer.material = greenMaterial;
                break;

            case 3:
                headbandRenderer.material = yellowMaterial;
                break;
        }
    }

    public override void OnNetworkDespawn()
    {
        colorIndex.OnValueChanged -= OnColorChanged;
    }
}