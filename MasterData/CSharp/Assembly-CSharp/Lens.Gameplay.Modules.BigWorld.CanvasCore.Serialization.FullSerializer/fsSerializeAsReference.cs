using System;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Field)]
public sealed class fsSerializeAsReference : Attribute
{
}
