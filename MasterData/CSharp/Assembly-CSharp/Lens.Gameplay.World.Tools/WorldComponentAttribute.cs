using System;

namespace Lens.Gameplay.World.Tools;

[AttributeUsage(AttributeTargets.Field)]
public class WorldComponentAttribute : Attribute
{
	public Type componentType;

	public WorldComponentAttribute(Type componentType)
	{
		this.componentType = componentType;
	}
}
