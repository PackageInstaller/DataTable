using System;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;

[AttributeUsage(AttributeTargets.Class)]
public sealed class fsAutoInstance : Attribute
{
	public readonly bool makeInstance;

	public fsAutoInstance(bool makeInstance = true)
	{
		this.makeInstance = makeInstance;
	}
}
