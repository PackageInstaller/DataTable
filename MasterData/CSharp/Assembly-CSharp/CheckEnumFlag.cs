using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;

[Category("✫ Blackboard")]
public class CheckEnumFlag : ConditionTask
{
	[BlackboardOnly]
	[RequiredField]
	public readonly BBObjectParameter Variable = new BBObjectParameter(typeof(Enum));

	public readonly BBObjectParameter Flag = new BBObjectParameter(typeof(Enum));

	protected override string info => $"{Variable} has {Flag} flag";

	protected override bool OnCheck()
	{
		return ((Enum)Variable.value).HasFlag((Enum)Flag.value);
	}
}
