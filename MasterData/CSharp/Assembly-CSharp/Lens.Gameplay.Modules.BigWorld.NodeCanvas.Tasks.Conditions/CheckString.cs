using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Conditions;

[Category("✫ Blackboard")]
public class CheckString : ConditionTask
{
	[BlackboardOnly]
	public BBParameter<string> valueA;

	public BBParameter<string> valueB;

	protected override string info => valueA?.ToString() + " == " + valueB;

	protected override bool OnCheck()
	{
		return valueA.value == valueB.value;
	}
}
