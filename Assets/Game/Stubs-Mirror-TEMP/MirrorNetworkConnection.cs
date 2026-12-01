// ============================================================================
// STUB TEMPORAIRE - À REMPLACER par le vrai package Mirror.
// ============================================================================
using UnityEngine;

namespace Mirror
{
    public abstract class NetworkConnection
    {
        public NetworkIdentity identity;
        public bool isAuthenticated;
        public bool isReady;
        public abstract void Disconnect();
    }

    public class NetworkConnectionToClient : NetworkConnection
    {
        public override void Disconnect() { }
    }
}
