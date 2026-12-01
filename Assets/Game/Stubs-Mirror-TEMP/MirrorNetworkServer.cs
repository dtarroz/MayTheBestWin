// ============================================================================
// STUB TEMPORAIRE - À REMPLACER par le vrai package Mirror.
// ============================================================================
using System.Collections.Generic;
using UnityEngine;

namespace Mirror
{
    public static class NetworkServer
    {
        public static bool active;
        public static readonly Dictionary<uint, NetworkIdentity> spawned = new Dictionary<uint, NetworkIdentity>();

        public static void Spawn(GameObject obj, NetworkConnectionToClient ownerConnection = null) { }
        public static void DestroyPlayerForConnection(NetworkConnectionToClient conn) { }
    }
}
