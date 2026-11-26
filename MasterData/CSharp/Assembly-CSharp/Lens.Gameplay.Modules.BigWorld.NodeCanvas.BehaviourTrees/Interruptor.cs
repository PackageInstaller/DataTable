using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Interrupt", 0)]
[Category("Decorators")]
[Description("执行子节点并返回子节点的状态。如果条件为真或变为真，则中断子节点并返回失败。")]
[Icon("Interruptor", false, "")]
public class Interruptor : BTDecorator, ITaskAssignable<ConditionTask>, ITaskAssignable, IGraphElement
{
	[SerializeField]
	private ConditionTask _condition;

	public ConditionTask condition
	{
		get
		{
			return _condition;
		}
		set
		{
			_condition = value;
		}
	}

	public Task task
	{
		get
		{
			return condition;
		}
		set
		{
			condition = (ConditionTask)value;
		}
	}

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		if (condition == null)
		{
			return decoratedConnection.Execute(agent, blackboard);
		}
		if (status == Status.Resting)
		{
			condition.Enable(agent, blackboard);
		}
		if (!condition.Check(agent, blackboard))
		{
			return decoratedConnection.Execute(agent, blackboard);
		}
		if (decoratedConnection.status == Status.Running)
		{
			decoratedConnection.Reset();
		}
		return Status.Failure;
	}

	protected override void OnReset()
	{
		if (condition != null)
		{
			condition.Disable();
		}
	}
}
