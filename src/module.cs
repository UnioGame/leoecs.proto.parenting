// ----------------------------------------------------------------------------
// Лицензия MIT-ZARYA
// (c) 2025 Leopotam <leopotam@yandex.ru>
// ----------------------------------------------------------------------------

using System;
using Leopotam.EcsProto.QoL;
#if ENABLE_IL2CPP
using Unity.IL2CPP.CompilerServices;
#endif

namespace Leopotam.EcsProto.Parenting {
#if ENABLE_IL2CPP
    [Il2CppSetOption (Option.NullChecks, false)]
    [Il2CppSetOption (Option.ArrayBoundsChecks, false)]
#endif
    public sealed class ParentingModule : IProtoModule {
        readonly string _worldName;
        readonly bool _processKilledParents;
        readonly int _processPointWeight;

        public ParentingModule (string worldName = default, bool processKilledParents = true, int processPointWeight = default) {
            _worldName = worldName;
            _processKilledParents = processKilledParents;
            _processPointWeight = processPointWeight;
        }

        public void Init (IProtoSystems systems) {
            if (_processKilledParents) {
                systems.AddSystem (new ProcessDeadParentsSystem (), _processPointWeight);
            }
        }

        public IProtoAspect[] Aspects () {
            return _worldName != null ? null : new IProtoAspect[] { new ParentingAspect () };
        }

        public Type[] Dependencies () => new Type[] { typeof (AutoInjectModule) };
    }
}

#if ENABLE_IL2CPP
// Unity IL2CPP performance optimization attribute.
namespace Unity.IL2CPP.CompilerServices {
    enum Option {
        NullChecks = 1,
        ArrayBoundsChecks = 2
    }

    [AttributeUsage (AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
    class Il2CppSetOptionAttribute : Attribute {
        public Option Option { get; private set; }
        public object Value { get; private set; }

        public Il2CppSetOptionAttribute (Option option, object value) { Option = option; Value = value; }
    }
}
#endif
