using System;

namespace Lens.Gameplay.World.Tools;

[AttributeUsage(AttributeTargets.Field)]
public class WorldDataTypeAttribute : Attribute
{
	public EWorldNode eWorldNode;

	public Type dataType;

	public WorldDataTypeAttribute(EWorldNode eWorldNode, Type dataType)
	{
		this.eWorldNode = eWorldNode;
		this.dataType = dataType;
	}
}
