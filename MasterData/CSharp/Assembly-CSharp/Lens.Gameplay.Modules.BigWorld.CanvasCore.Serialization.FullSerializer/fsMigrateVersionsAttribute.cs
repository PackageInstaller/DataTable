using System;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;

[AttributeUsage(AttributeTargets.Class)]
public class fsMigrateVersionsAttribute : Attribute
{
	public readonly Type[] previousTypes;

	public fsMigrateVersionsAttribute(params Type[] previousTypes)
	{
		this.previousTypes = previousTypes;
	}
}
