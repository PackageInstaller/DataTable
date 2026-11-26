using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Merge", -1)]
[Description("【实验功能】合并可以接受多个输入连接，因此可以从多个父节点重用叶节点。可能会导致神奇的事情发生。")]
[Category("Decorators")]
public class Merge : BTDecorator
{
	public override int maxInConnections => -1;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (status != Status.Running)
		{
			decoratedConnection.Reset();
		}
		return decoratedConnection.Execute(agent, blackboard);
	}
}
