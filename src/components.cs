// ----------------------------------------------------------------------------
// Лицензия MIT-ZARYA
// (c) 2025 Leopotam <leopotam@yandex.ru>
// ----------------------------------------------------------------------------

using Leopotam.EcsProto.QoL;
#if ENABLE_IL2CPP
using Unity.IL2CPP.CompilerServices;
#endif

namespace Leopotam.EcsProto.Parenting {
#if ENABLE_IL2CPP
    [Il2CppSetOption (Option.NullChecks, false)]
    [Il2CppSetOption (Option.ArrayBoundsChecks, false)]
#endif
    struct ParentingParent : IProtoHandlers<ParentingParent> {
        public Slice<ProtoPackedEntity> Children;
        public ProtoPool<ParentingChild> ChildrenPool;
        public ProtoPool<ParentingParentDead> ParentDeadPool;
        public bool KeepChildrenAfterParentDeath;

        public void SetHandlers (IProtoPool<ParentingParent> pool) => pool.SetResetHandler (OnReset);

        static void OnReset (ref ParentingParent c) {
            c.Children ??= new (8);
            if (c.ChildrenPool != null) {
                var w = c.ChildrenPool.World ();
                for (var i = c.Children.Len () - 1; i >= 0; i--) {
                    if (c.Children.Get (i).TryUnpack (w, out var childE)) {
                        if (c.ParentDeadPool.Has (childE)) {
                            c.ParentDeadPool.Get (childE).KeepChild = c.KeepChildrenAfterParentDeath;
                        } else {
                            c.ParentDeadPool.Add (childE).KeepChild = c.KeepChildrenAfterParentDeath;
                        }
                    }
                }
                c.ChildrenPool = default;
                c.ParentDeadPool = default;
            }
            c.Children.Clear (false);
            c.KeepChildrenAfterParentDeath = false;
        }
    }

    struct ParentingChild {
        public ProtoPackedEntity Parent;
    }

    struct ParentingParentDead {
        public bool KeepChild;
    }
}
