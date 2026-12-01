// ============================================================================
// STUB TEMPORAIRE - À REMPLACER par le vrai package Mirror.
// ============================================================================
using UnityEngine;

namespace Mirror
{
    public class NetworkBehaviour : MonoBehaviour
    {
        public bool isServer { get; internal set; }
        public bool isClient { get; internal set; }
        public bool isLocalPlayer { get; internal set; }
        public bool isServerOnly => isServer && !isClient;
        public bool isClientOnly => isClient && !isServer;
        public bool isHost => isServer && isClient;
        public NetworkIdentity netIdentity { get; internal set; }

        protected virtual void OnStartServer() { }
        protected virtual void OnStartClient() { }
        protected virtual void OnStartLocalPlayer() { }
        protected virtual void OnStopServer() { }
        protected virtual void OnStopClient() { }
        protected virtual void OnStartAuthority() { }
        protected virtual void OnStopAuthority() { }
    }
}
