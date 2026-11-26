using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Utility")]
[Description("Switch the entire FSM of FSMTreeOwner")]
public class SwitchFSM : ActionTask<FSMOwner>
{
	[RequiredField]
	public BBParameter<FSM> fsm;

	protected override string info => $"Switch FSM {fsm}";

	protected override void OnExecute()
	{
		agent.SwitchBehaviour(fsm.value);
		EndAction();
	}
}
