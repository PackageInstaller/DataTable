using System;

namespace Lens.Gameplay.Managers;

[AttributeUsage(AttributeTargets.Field)]
public class PriorityAttribute : Attribute
{
	public short value { get; }

	public PriorityAttribute(short value)
	{
		this.value = value;
	}
}
