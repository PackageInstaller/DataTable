using System;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

[AttributeUsage(AttributeTargets.Field)]
public class ShowIfAttribute : DrawerAttribute
{
	public readonly string fieldName;

	public readonly int checkValue;

	public readonly bool isMask;

	public override bool isDecorator => true;

	public override int priority => 1;

	public ShowIfAttribute(string fieldName, int checkValue, bool isMask = false)
	{
		this.fieldName = fieldName;
		this.checkValue = checkValue;
		this.isMask = isMask;
	}
}
