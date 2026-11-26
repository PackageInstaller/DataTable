using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Category("Decorators")]
[Description("返回Running直到Condition变为真，然后执行装饰的子项。")]
[Icon("Halt", false, "")]
public class WaitUntil : BTDecorator, ITaskAssignable<ConditionTask>, ITaskAssignable, IGraphElement
{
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
			if (condition != null)
			{
				if (status == Status.Resting)
				{
					condition.Enable(agent, blackboard);
				}
				if (!condition.Check(agent, blackboard))
				{
					return Status.Running;
				}
				return Status.Success;
			}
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
		if (accessed)
		{
			return decoratedConnection.Execute(agent, blackboard);
		}
		if (condition.Check(agent, blackboard))
		{
			accessed = true;
		}
		if (!accessed)
		{
			return Status.Running;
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
