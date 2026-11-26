using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Remap", 0)]
[Category("Decorators")]
[Description("映射子节点状态到另一个状态。用于反转子节点的其中一个返回状态或始终返回特定状态。")]
[Icon("Route", false, "")]
public class Remapper : BTDecorator
{
	public enum RemapStatus
	{
		Failure,
		Success
	}

	public RemapStatus successRemap = RemapStatus.Success;

	public RemapStatus failureRemap;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		status = decoratedConnection.Execute(agent, blackboard);
		return status switch
		{
			Status.Success => (Status)successRemap, 
			Status.Failure => (Status)failureRemap, 
			_ => status, 
		};
	}
}
