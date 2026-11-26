using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Name("Set Integer", 0)]
[Category("✫ Blackboard")]
[Description("Set a blackboard integer variable")]
public class SetInt : ActionTask
{
	[BlackboardOnly]
	public BBParameter<int> valueA;

	public OperationMethod Operation;

	public BBParameter<int> valueB;

	protected override string info => valueA?.ToString() + OperationTools.GetOperationString(Operation) + valueB;

	protected override void OnExecute()
	{
		valueA.value = OperationTools.Operate(valueA.value, valueB.value, Operation);
		EndAction();
	}
}
