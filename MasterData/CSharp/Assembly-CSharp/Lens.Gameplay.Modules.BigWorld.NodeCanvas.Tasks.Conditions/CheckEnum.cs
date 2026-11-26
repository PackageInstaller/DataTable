using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Conditions;

[Category("✫ Blackboard")]
public class CheckEnum : ConditionTask
{
	[BlackboardOnly]
	public BBObjectParameter valueA = new BBObjectParameter(typeof(Enum));

	public BBObjectParameter valueB = new BBObjectParameter(typeof(Enum));

	protected override string info => valueA?.ToString() + " == " + valueB;

	protected override bool OnCheck()
	{
		return object.Equals(valueA.value, valueB.value);
	}
}
