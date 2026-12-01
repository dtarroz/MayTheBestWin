// ============================================================================
// STUB TEMPORAIRE - À REMPLACER par le vrai package Mirror (Asset Store "Mirror"
// ou Assets/Mirror depuis github.com/MirrorNetworking/Mirror) avant de jouer.
// Ce stub ne sert qu'à vérifier la compilation du projet sous Unity 6000.
// ============================================================================
using System;

namespace Mirror
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SyncVarAttribute : Attribute
    {
        public string hook;
        public SyncVarAttribute() { }
        public SyncVarAttribute(string hook) { this.hook = hook; }
    }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class CommandAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ClientRpcAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class TargetRpcAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ServerAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ObserverRpcAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ClientAttribute : Attribute { }
}
