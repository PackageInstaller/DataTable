using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Conditions;

[Category("✫ Utility")]
[Description("Check the parent state status. This condition is only meant to be used along with an FSM system.")]
public class CheckStateStatus : ConditionTask
{
	public CompactStatus status = CompactStatus.Success;

	protected override string info => $"State == {status}";

	protected override bool OnCheck()
	{
		FSM fSM = ownerSystem as FSM;
		if (fSM != null)
		{
			return fSM.currentState.status == (Status)status;
		}
		return false;
	}
}
