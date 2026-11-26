using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Conditions;

[Category("✫ Blackboard")]
public class CheckInt : ConditionTask
{
	[BlackboardOnly]
	public BBParameter<int> valueA;

	public CompareMethod checkType;

	public BBParameter<int> valueB;

	protected override string info => valueA?.ToString() + OperationTools.GetCompareString(checkType) + valueB;

	protected override bool OnCheck()
	{
		return OperationTools.Compare(valueA.value, valueB.value, checkType);
	}
}
