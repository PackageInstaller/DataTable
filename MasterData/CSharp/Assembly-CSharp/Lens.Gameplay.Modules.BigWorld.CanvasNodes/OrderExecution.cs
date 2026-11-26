using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("OrderExecution", 10)]
[Category("Composites")]
[Description("按顺序执行所有子节点，无论子节点成功或失败，都会继续执行，最终返回成功。")]
[Icon("List", false, "")]
[Color("bf7fff")]
public class OrderExecution : BTComposite
{
	[Tooltip("为True时，每次Sequencer重置时会打乱所有子节点的顺序。")]
	public bool random;

	private int lastRunningNodeIndex;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		for (int i = lastRunningNodeIndex; i < outConnections.Count; i++)
		{
			status = outConnections.get_Item(i).Execute(agent, blackboard);
			if (status == Status.Running)
			{
				lastRunningNodeIndex = i;
				return Status.Running;
			}
		}
		return Status.Success;
	}

	protected override void OnReset()
	{
		lastRunningNodeIndex = 0;
		if (random)
		{
			outConnections = outConnections.Shuffle();
		}
	}

	public override void OnChildDisconnected(int index)
	{
		if (index != 0 && index == lastRunningNodeIndex)
		{
			lastRunningNodeIndex--;
		}
	}

	public override void OnGraphStarted()
	{
		OnReset();
	}
}
