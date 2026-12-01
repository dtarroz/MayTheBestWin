// ============================================================================
// STUB TEMPORAIRE - À REMPLACER par le vrai package Mirror.
// ============================================================================
using System;
using System.Collections;
using System.Collections.Generic;

namespace Mirror
{
    public abstract class SyncList<T> : IEnumerable<T>
    {
        public enum Operation { OP_ADD, OP_CLEAR, OP_REMOVE_AT, OP_DIRTY, OP_ADD_RANGE, OP_INSERT, OP_REMOVE }
        public delegate void SyncListChangedCallback(Operation op, int itemIndex);

        public SyncListChangedCallback Callback { get; set; }

        private readonly List<T> inner = new List<T>();

        public int Count => inner.Count;
        public T this[int index] { get => inner[index]; set => inner[index] = value; }

        public void Add(T item) { inner.Add(item); Callback?.Invoke(Operation.OP_ADD, Count - 1); }
        public void Clear() { inner.Clear(); Callback?.Invoke(Operation.OP_CLEAR, -1); }
        public bool Remove(T item) { var ok = inner.Remove(item); if (ok) Callback?.Invoke(Operation.OP_REMOVE, -1); return ok; }
        public int IndexOf(T item) => inner.IndexOf(item);
        public void Dirty(int index) { Callback?.Invoke(Operation.OP_DIRTY, index); }

        public IEnumerator<T> GetEnumerator() => inner.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => inner.GetEnumerator();
    }

    public class SyncListStruct<T> : SyncList<T> where T : struct { }
}
