// ----------------------------------------------------------------------------
// Лицензия MIT-ZARYA
// (c) 2025 Leopotam <leopotam@yandex.ru>
// ----------------------------------------------------------------------------

#if ENABLE_IL2CPP
using System;
using Unity.IL2CPP.CompilerServices;
#endif

using Leopotam.EcsProto.QoL;

namespace Leopotam.EcsProto.Parenting {
#if ENABLE_IL2CPP
    [Il2CppSetOption (Option.NullChecks, false)]
    [Il2CppSetOption (Option.ArrayBoundsChecks, false)]
#endif
    public sealed class ProcessDeadParentsSystem : IProtoRunSystem {
        [DI] ParentingAspect _aspect;
        public void Run () {
            _aspect.ProcessDeadParents ();
        }
    }
}
