// ============================================================================
// STUB TEMPORAIRE - À REMPLACER par le vrai package Mirror.
// ============================================================================
using UnityEngine;

namespace Mirror
{
    public class NetworkIdentity : MonoBehaviour
    {
        public bool isServer { get; internal set; }
        public bool isClient { get; internal set; }
        public bool isLocalPlayer { get; internal set; }
        public NetworkConnectionToClient connectionToClient { get; internal set; }
        public NetworkConnection connectionToServer { get; internal set; }
        public uint netId { get; internal set; }
    }
}
