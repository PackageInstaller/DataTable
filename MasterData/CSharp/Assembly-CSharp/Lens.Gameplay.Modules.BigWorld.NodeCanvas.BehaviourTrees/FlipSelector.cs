using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Category("Composites")]
[Description("和Selector类似,但是当子节点返回Success时，该子节点的运行顺序会被移动至队尾\n。As a result, 最近一个失败的子节点会首先运行，最近一个成功的子节点会最后运行")]
[Icon("FlipSelector", false, "")]
[Color("b3ff7f")]
public class FlipSelector : BTComposite
{
	private int current;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		for (int i = current; i < outConnections.Count; i++)
		{
			status = outConnections.get_Item(i).Execute(agent, blackboard);
			if (status == Status.Running)
			{
				current = i;
				return Status.Running;
			}
			if (status == Status.Success)
			{
				SendToBack(i);
				return Status.Success;
			}
		}
		return Status.Failure;
	}

	private void SendToBack(int i)
	{
		Connection item = outConnections.get_Item(i);
		outConnections.RemoveAt(i);
		outConnections.Add(item);
	}

	protected override void OnReset()
	{
		current = 0;
	}
}
