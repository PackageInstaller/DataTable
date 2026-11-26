using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Guard", 0)]
[Category("Decorators")]
[Icon("Shield", false, "")]
[Description("如果已经有了同样的Token的节点处于被Guard且处于Running，阻止子节点进入Running状态.\nGuard为整个游戏内全局共享.")]
public class Guard : BTDecorator
{
	public enum GuardMode
	{
		ReturnFailure,
		WaitUntilReleased
	}

	[Tooltip("A unique Token to use for guarding.")]
	public BBParameter<string> token;

	[Tooltip("该Token被Guard时返回的状态.")]
	public GuardMode ifGuarded;

	private bool isGuarding;

	private static readonly Dictionary<GameObject, List<Guard>> guards = new Dictionary<GameObject, List<Guard>>();

	private static List<Guard> AgentGuards(Component agent)
	{
		return guards.get_Item(agent.gameObject);
	}

	public override void OnGraphStarted()
	{
		SetGuards(graphAgent);
	}

	public override void OnGraphStoped()
	{
		foreach (Graph runningGraph in Graph.runningGraphs)
		{
			if (runningGraph.agent != null && runningGraph.agent.gameObject == graphAgent.gameObject)
			{
				return;
			}
		}
		guards.Remove(graphAgent.gameObject);
	}

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		if (agent != graphAgent)
		{
			SetGuards(agent);
		}
		for (int i = 0; i < AgentGuards(agent).Count; i++)
		{
			Guard guard = AgentGuards(agent).get_Item(i);
			if (guard != this && guard.isGuarding && guard.token.value == token.value)
			{
				if (ifGuarded != GuardMode.ReturnFailure)
				{
					return Status.Running;
				}
				return Status.Failure;
			}
		}
		status = decoratedConnection.Execute(agent, blackboard);
		if (status == Status.Running)
		{
			isGuarding = true;
			return Status.Running;
		}
		isGuarding = false;
		return status;
	}

	protected override void OnReset()
	{
		isGuarding = false;
	}

	private void SetGuards(Component guardAgent)
	{
		if (!guards.ContainsKey(guardAgent.gameObject))
		{
			guards.set_Item(guardAgent.gameObject, new List<Guard>());
		}
		if (!AgentGuards(guardAgent).Contains(this) && !string.IsNullOrEmpty(token.value))
		{
			AgentGuards(guardAgent).Add(this);
		}
	}
}
