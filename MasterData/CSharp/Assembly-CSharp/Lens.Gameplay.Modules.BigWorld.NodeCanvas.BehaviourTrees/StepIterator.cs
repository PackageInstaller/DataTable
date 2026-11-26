using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Step Sequencer", 0)]
[Category("Composites")]
[Description("和Sequencer运行方式相同，只是StepIterator每次仅会运行一个节点并且返回其状态。")]
[Icon("StepIterator", false, "")]
[Color("bf7fff")]
public class StepIterator : BTComposite
{
	private int current;

	public override void OnGraphStarted()
	{
		current = 0;
	}

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		current %= outConnections.Count;
		return outConnections.get_Item(current).Execute(agent, blackboard);
	}

	protected override void OnReset()
	{
		current++;
	}
}
