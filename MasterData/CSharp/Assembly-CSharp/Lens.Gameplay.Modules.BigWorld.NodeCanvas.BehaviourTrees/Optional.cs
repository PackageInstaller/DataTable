using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Optional", 0)]
[Category("Decorators")]
[Description("执行装饰的子节点，返回Optional状态。\n这与禁用节点具有相同的效果，但是该节点会正常执行。")]
[Icon("UpwardsArrow", false, "")]
public class Optional : BTDecorator
{
	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		if (status == Status.Resting)
		{
			decoratedConnection.Reset();
		}
		status = decoratedConnection.Execute(agent, blackboard);
		if (status != Status.Running)
		{
			return Status.Optional;
		}
		return Status.Running;
	}
}
