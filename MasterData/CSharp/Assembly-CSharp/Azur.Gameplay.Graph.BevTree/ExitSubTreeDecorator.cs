using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Decorators")]
[Name("装饰器：退出子树时执行子节点", 0)]
[Description("子树正常运行时不执行子节点，当退出子树时才执行子节点")]
[Icon("Running", false, "")]
public class ExitSubTreeDecorator : BTDecorator
{
	private bool m_HasStarted;

	private bool m_ChildExecuted;

	private Component m_Agent;

	private IBlackboard m_Blackboard;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		m_HasStarted = true;
		m_ChildExecuted = false;
		m_Agent = agent;
		m_Blackboard = blackboard;
		return Status.Running;
	}

	protected override void OnReset()
	{
		if (m_HasStarted && !m_ChildExecuted && decoratedConnection != null)
		{
			m_ChildExecuted = true;
			decoratedConnection.Execute(m_Agent, m_Blackboard);
		}
		m_HasStarted = false;
		m_ChildExecuted = false;
		m_Agent = null;
		m_Blackboard = null;
	}
}
