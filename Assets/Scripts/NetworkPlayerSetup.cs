using Unity.Netcode;
using UnityEngine;

public class NetworkPlayerSetup : NetworkBehaviour
{
    public GameObject localXRRig;
    public Camera playerCamera;
    public AudioListener playerAudioListener;

    public override void OnNetworkSpawn()
    {
        bool local = IsOwner;
        if (localXRRig) localXRRig.SetActive(local);
        if (playerCamera) playerCamera.enabled = local;
        if (playerAudioListener) playerAudioListener.enabled = local;
        if (IsServer) gameObject.tag = "Player";
    }
}
