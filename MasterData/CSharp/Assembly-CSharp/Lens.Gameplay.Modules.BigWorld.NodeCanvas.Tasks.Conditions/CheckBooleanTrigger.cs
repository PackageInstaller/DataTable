using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Conditions;

[Category("✫ Blackboard")]
[Description("Check if a boolean variable is true and if so, it is immediately reset to false.")]
public class CheckBooleanTrigger : ConditionTask
{
	[BlackboardOnly]
	public BBParameter<bool> trigger;

	protected override string info => $"Trigger {trigger}";

	protected override bool OnCheck()
	{
		if (trigger.value)
		{
			trigger.value = false;
			return true;
		}
		return false;
	}
}
