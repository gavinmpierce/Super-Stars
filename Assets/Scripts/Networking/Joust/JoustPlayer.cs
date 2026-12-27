using Unity.Netcode;
using UnityEngine;

public class JoustPlayer : NetworkBehaviour
{
    [SerializeField] ButtonMashingController mash;
    [SerializeField] LanceController lance;
    [SerializeField] ChargeController charge;

    [SerializeField] GameObject visuals;

    public NetworkVariable<int> Presses = new();
    public NetworkVariable<bool> CanMash = new();
    const int MaxPresses = 100; // 20 per second for 5 seconds

    public bool Accepting; // host only

    

    public override void OnNetworkSpawn()
    {
        Presses.OnValueChanged += OnPressesChanged;
        mash.Pressed += OnPressed;
    }

    public override void OnNetworkDespawn()
    {
        Presses.OnValueChanged -= OnPressesChanged;
        mash.Pressed -= OnPressed;
    }

    void OnPressed()
    {
        if (IsOwner && CanMash.Value) AddPressRpc();
    }

    [Rpc(SendTo.Server)]
    void AddPressRpc()
    {
        if (Accepting && Presses.Value < MaxPresses) 
        {
            Presses.Value++;
        } 
    }

    [Rpc(SendTo.Everyone)]
    public void ChargeRpc(Vector3 start, Vector3 end)
    {
        transform.rotation = Quaternion.LookRotation(end - start);
        charge.Charge(start, end);
    }

    void OnPressesChanged(int oldValue, int newValue)
    {
        lance.SetSize(newValue);
    }

    [Rpc(SendTo.Everyone)]
    public void FallRpc()
    {
        transform.Rotate(0, 0, 90);
    }

    [Rpc(SendTo.Everyone)]
    public void SetupRpc(Vector3 pos, Vector3 lookAt, bool visible)
    {
        transform.SetPositionAndRotation(pos, Quaternion.LookRotation(lookAt - pos));
        visuals.SetActive(visible);
    }

    [Rpc(SendTo.Everyone)]
    public void HideRpc()
    {
        visuals.SetActive(false);
    }
}