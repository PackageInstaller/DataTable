using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Services;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Condition", 0)]
[Description("Checks a condition and returns Success or Failure.")]
[Icon("Condition", false, "")]
public class ConditionNode : BTNode, ITaskAssignable<ConditionTask>, ITaskAssignable, IGraphElement
{
	[SerializeField]
	private ConditionTask _condition;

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

	public override string name => base.name.ToUpper();

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (condition == null)
		{
			return Status.Optional;
		}
		if (status == Status.Resting)
		{
			condition.Enable(agent, blackboard);
		}
		if (!condition.Check(agent, blackboard))
		{
			return Status.Failure;
		}
		return Status.Success;
	}

	protected override void OnReset()
	{
		if (condition != null)
		{
			condition.Disable();
		}
	}

	public override Status Error(object msg)
	{
		graph.entity.GetEntity<AliveEntity>();
		if (msg is Exception)
		{
			Lens.Gameplay.Modules.BigWorld.CanvasCore.Services.Logger.LogException((Exception)msg, "Execution", this);
		}
		status = Status.Error;
		return Status.Error;
	}
}
