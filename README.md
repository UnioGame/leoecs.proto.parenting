<p align="center">
    <img src="./logo.png" alt="Logo">
</p>

# Parent–child relationship for entities
Support for hierarchical dependencies between entities for LeoECS Proto.

> IMPORTANT! Requires C# 9 (or Unity >= 2021.2).

> IMPORTANT! Depends on: [Leopotam.EcsProto](https://gitverse.ru/leopotam/ecsproto), [Leopotam.EcsProto.QoL](https://gitverse.ru/leopotam/ecsproto-qol).

> IMPORTANT! Use `DEBUG` builds for development and `RELEASE` builds for production: all internal checks/exceptions work only in `DEBUG` builds and are stripped in `RELEASE` builds to maximize performance.

> IMPORTANT! Tested on Unity 2021.3 (does not depend on it) and includes asmdef definitions to compile as separate assemblies and reduce main project recompilation time.


# Social
Official blog: https://leopotam.ru


# Installation


## As a Unity package
Installable as a Unity package via a Git URL in the Package Manager or by editing `Packages/manifest.json` directly:
```
"ru.leopotam.ecsproto.parenting": "https://gitverse.ru/leopotam/ecsproto.parenting.git",
```


## As source code
You can clone the repository or download an archive from the releases page.


## Other sources
The official, working version is hosted at [https://gitverse.ru/leopotam/ecsproto.parenting](https://gitverse.ru/leopotam/ecsproto.parenting). All other sources (including *nuget*, *npm*, and other repositories) are unofficial clones or third‑party code with unknown content.


# Core types


## Parent
A special hidden component added to an entity; all interactions with it are hidden behind the API
in the module aspect. Implemented as the `ParentingParent` type.


## Child
A special hidden component added to an entity; all interactions with it are hidden behind the API
in the module aspect. Implemented as the `ParentingChild` type.


## Aspect
All relationship management APIs are located in the aspect of type `ParentingAspect`
```c#
using Leopotam.EcsProto.Parenting;

[DI] readonly ParentingAspect _parenting = default;
// Configure behavior when the parent entity is destroyed —
// whether to delete dependent entities or not. By default, related entities
// are removed automatically when the parent entity is deleted (value "false").
// With value "true", related entities will be kept after the parent is destroyed.
_parenting.KeepChildrenAfterParentDeath (parentE, true);

// Establish a "Child -> Parent" link between "childE -> parentE".
// If childE was linked to another parent, the old link will be broken.
_parenting.SetParent (childE, parentE);

// Break the link with the parent, if any.
_parenting.ClearParent (childE);

// Was there ever a link to some parent (the parent might already be deleted)?
bool isChild = _parenting.IsParented (childE);

// Get the active parent entity; the "ok" flag indicates success.
// Lack of a previously set link is considered a failure.
(ProtoEntity entity, bool ok) = _parenting.Parent (childE);

// Check that entities share the same parent.
bool ok = _parenting.IsSameParent (childE1, childE2);

// Get the list of active child entities.
// The result cache can be reused many times.
Slice<ProtoEntity> result = new ();
_parenting.Children (parentE, result);

// A variant: verify that a link existed, the parent was configured
// to keep children after death, and is now deleted.
if (_parenting.IsParented (childE)) {
    var (entity, ok) = _parenting.Parent (childE);
    if (!ok) {
        // Clear the link to the deleted parent.
        _parenting.ClearParent (childE);
        // You can perform special handling for the child entity here.
        // ...
    }
}
```

> IMPORTANT! When calling `ParentingAspect.SetParent()` in `DEBUG` builds, a cyclic hierarchy check is performed and an exception is thrown if detected.


# Connecting the module


## Manual wiring
To connect, simply add the module aspect `ParentingAspect` to the world aspect:
```c#
class Aspect1 : ProtoAspectInject {
    public readonly ParentingAspect Parenting;
    // Register other aspects here.
}
```
Also, to automatically delete hierarchies, add the system:
```c#
systems.Add (new ProcessDeadParentsSystem ());
```


## Automatic wiring of the entire module
```c#
ProtoModules modules = new ProtoModules (
    new AutoInjectModule (),
    // Connect other modules.
    // ...
    new ParentingModule ()
);
_systems = new ProtoSystems (new ProtoWorld (modules.BuildAspect ()));
_systems
    // Connect the composite module.
    .AddModule (modules.BuildModule ())
    // Remaining initialization.
    .Init ();
```


# License
This package is released under the MIT-ZARYA license, see [details here](./LICENSE.md).


# FAQ


### I want to disable automatic hierarchy deletion and call it manually — how can I do that?
To disable automatic hierarchy deletion, pass the optional flag to the module constructor:
```c#
ProtoModules modules = new ProtoModules (
    new AutoInjectModule (),
    // Connect other modules.
    // ...
    new ParentingModule (
        default, // World name for components.
        false) // Disable automatic cleanup.
);

```
When you need to perform cleanup, call the following method:
```c#
[DI] ParentingAspect _parenting;
// ...
// All child entities of deleted parents will be removed here.
_parenting.ProcessDeadParents ();
```
