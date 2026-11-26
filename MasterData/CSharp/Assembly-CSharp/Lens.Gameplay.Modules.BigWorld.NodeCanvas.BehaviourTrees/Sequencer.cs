using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Sequencer", 10)]
[Category("Composites")]
[Description("按顺序执行所有子节点，全都成功时返回成功。一旦有一个返回失败，该节点立刻结束并且返回失败。")]
[Icon("Sequencer", false, "")]
[Color("bf7fff")]
public class Sequencer : BTComposite
{
	[Tooltip("为True时，高优先级的子节点会每帧重新执行查看是否返回失败，如果失败该节点立刻结束并且返回失败。")]
	public bool dynamic;

	[Tooltip("为True时，当前节点完成会Rest当前节点状态。")]
	public bool reset;

	[Tooltip("为True时，每次Sequencer重置时会打乱所有子节点的顺序。")]
	public bool random;

	private int lastRunningNodeIndex;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		for (int i = ((!dynamic) ? lastRunningNodeIndex : 0); i < outConnections.Count; i++)
		{
			status = outConnections.get_Item(i).Execute(agent, blackboard);
			switch (status)
			{
			case Status.Running:
				if (dynamic && i < lastRunningNodeIndex)
				{
					for (int k = i + 1; k <= lastRunningNodeIndex; k++)
					{
						outConnections.get_Item(k).Reset();
					}
				}
				lastRunningNodeIndex = i;
				return Status.Running;
			case Status.Failure:
				if (dynamic && i < lastRunningNodeIndex)
				{
					for (int j = i + 1; j <= lastRunningNodeIndex; j++)
					{
						outConnections.get_Item(j).Reset();
					}
				}
				lastRunningNodeIndex = 0;
				AutoReset();
				return Status.Failure;
			}
		}
		lastRunningNodeIndex = 0;
		AutoReset();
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

	private void AutoReset()
	{
		if (reset)
		{
			for (int i = 0; i < outConnections.Count; i++)
			{
				outConnections.get_Item(i).Reset();
			}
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
