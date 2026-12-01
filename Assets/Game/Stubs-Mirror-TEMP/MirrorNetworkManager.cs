// ============================================================================
// STUB TEMPORAIRE - À REMPLACER par le vrai package Mirror.
// ============================================================================
using UnityEngine;

namespace Mirror
{
    public class NetworkManager : MonoBehaviour
    {
        public string networkAddress = "localhost";
        public static NetworkManager singleton;

        public virtual void OnServerConnect(NetworkConnectionToClient conn) { }
        public virtual void OnServerDisconnect(NetworkConnectionToClient conn) { }
        public virtual void OnClientDisconnect() { }

        public void StartHost() { }
        public void StartClient() { }
        public void StopHost() { }
        public void StopClient() { }
    }
}
