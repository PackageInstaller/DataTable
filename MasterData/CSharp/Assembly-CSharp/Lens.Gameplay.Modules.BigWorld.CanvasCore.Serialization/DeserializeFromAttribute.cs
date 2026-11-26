using System;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;

public class DeserializeFromAttribute : Attribute
{
	public readonly string previousTypeFullName;

	public DeserializeFromAttribute(string previousTypeFullName)
	{
		this.previousTypeFullName = previousTypeFullName;
	}
}
