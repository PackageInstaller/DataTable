using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Conditions;

[Category("✫ Blackboard")]
[Description("Check whether or not a variable is null")]
public class CheckNull : ConditionTask
{
	[BlackboardOnly]
	public BBParameter<object> variable;

	protected override string info => variable?.ToString() + " == null";

	protected override bool OnCheck()
	{
		if (variable.value is EntityWrap entityWrap)
		{
			return entityWrap.entity == null;
		}
		return variable.value == null;
	}
}
