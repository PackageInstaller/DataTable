using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Conditional", 0)]
[Category("Decorators")]
[Description("仅当Condition为true时，执行子节点并且返回其状态。Condition为false时返回指定状态。")]
[Icon("Accessor", false, "")]
public class ConditionalEvaluator : BTDecorator, ITaskAssignable<ConditionTask>, ITaskAssignable, IGraphElement
{
	[Name("Dynamic", 0)]
	[Tooltip("为True时，每帧重新评估condition，condition为false时中断子节点。")]
	public bool isDynamic;

	[Tooltip("附加的condition为false时返回的状态。")]
	public CompactStatus conditionFailReturn;

	[SerializeField]
	private ConditionTask _condition;

	private bool accessed;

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

	private ConditionTask condition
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
		if (isDynamic)
		{
			if (condition.Check(agent, blackboard))
			{
				return decoratedConnection.Execute(agent, blackboard);
			}
			decoratedConnection.Reset();
			return (Status)conditionFailReturn;
		}
		if (status != Status.Running)
		{
			accessed = condition.Check(agent, blackboard);
		}
		if (!accessed)
		{
			return (Status)conditionFailReturn;
		}
		return decoratedConnection.Execute(agent, blackboard);
	}

	protected override void OnReset()
	{
		if (condition != null)
		{
			condition.Disable();
		}
		accessed = false;
	}
}
