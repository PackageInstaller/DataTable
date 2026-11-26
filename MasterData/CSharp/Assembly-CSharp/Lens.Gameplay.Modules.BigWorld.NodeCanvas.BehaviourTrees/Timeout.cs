using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Category("Decorators")]
[Description("当子节点在超时时间内仍在运行时，中断装饰的子节点并返回失败。")]
[Icon("Timeout", false, "")]
public class Timeout : BTDecorator
{
	[Tooltip("The timeout period in seconds.")]
	[Name("超时时间（秒）", 0)]
	public BBParameter<float> timeout = 1f;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		status = decoratedConnection.Execute(agent, blackboard);
		if (status == Status.Running && elapsedTime >= timeout.value)
		{
			decoratedConnection.Reset();
			return Status.Failure;
		}
		return status;
	}
}
