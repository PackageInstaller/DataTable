using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Decorators")]
[Name("装饰器：Repeat下仅执行一次", 0)]
[Description("Repeat下所有子节点仅执行一次(无视成功/失败)，之后保持Running状态")]
[Icon("Golf", false, "")]
public class EnterOnceDecorator : BTDecorator
{
	private bool m_HasExecuted;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		if (!m_HasExecuted)
		{
			m_HasExecuted = true;
			decoratedConnection.Execute(agent, blackboard);
		}
		return Status.Running;
	}

	protected override void OnReset()
	{
		m_HasExecuted = false;
	}
}
