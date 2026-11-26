using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Utility")]
[Description("Switch the entire Behaviour Tree of BehaviourTreeOwner")]
public class SwitchBehaviourTree : ActionTask<BehaviourTreeOwner>
{
	[RequiredField]
	public BBParameter<BehaviourTree> behaviourTree;

	protected override string info => $"Switch Behaviour {behaviourTree}";

	protected override void OnExecute()
	{
		agent.SwitchBehaviour(behaviourTree.value);
		EndAction();
	}
}
