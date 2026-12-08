using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class NetworkMenu : MonoBehaviour
{
    public string hostAddress = "127.0.0.1";
    public ushort port = 7777;

    public void StartHost()
    {
        var manager = NetworkManager.Singleton;
        if (!manager) return;
        manager.GetComponent<UnityTransport>().SetConnectionData("0.0.0.0", port);
        manager.StartHost();
    }

    public void StartClient()
    {
        var manager = NetworkManager.Singleton;
        if (!manager) return;
        manager.GetComponent<UnityTransport>().SetConnectionData(hostAddress, port);
        manager.StartClient();
    }

    public void StopSession()
    {
        var manager = NetworkManager.Singleton;
        if (manager && manager.IsListening) manager.Shutdown();
    }
}
