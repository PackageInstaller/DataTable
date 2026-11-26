using System;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

[AttributeUsage(AttributeTargets.All)]
public class DescriptionAttribute : Attribute
{
	public readonly string description;

	public DescriptionAttribute(string description)
	{
		this.description = description;
	}
}
