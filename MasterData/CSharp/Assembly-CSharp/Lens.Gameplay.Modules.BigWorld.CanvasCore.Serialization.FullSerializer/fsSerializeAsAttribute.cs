using System;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;

[AttributeUsage(AttributeTargets.Field)]
public sealed class fsSerializeAsAttribute : Attribute
{
	public readonly string Name;

	public fsSerializeAsAttribute()
	{
	}

	public fsSerializeAsAttribute(string name)
	{
		Name = name;
	}
}
