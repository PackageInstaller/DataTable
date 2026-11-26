using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Selector", 9)]
[Category("Composites")]
[Description("顺序执行所有子节点，全都失败时返回失败。一旦其中一个返回成功，Selector会停止并且返回成功。")]
[Icon("Selector", false, "")]
[Color("b3ff7f")]
public class Selector : BTComposite
{
	[Tooltip("为True时，高优先级的子节点会每帧重新执行查看是否返回成功，如果成功该节点立刻结束并且返回成功。")]
	public bool dynamic;

	[Tooltip("为True时，每次Selector重置时会打乱所有子节点的顺序。")]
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
			case Status.Success:
				if (dynamic && i < lastRunningNodeIndex)
				{
					for (int j = i + 1; j <= lastRunningNodeIndex; j++)
					{
						outConnections.get_Item(j).Reset();
					}
				}
				return Status.Success;
			}
		}
		return Status.Failure;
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
