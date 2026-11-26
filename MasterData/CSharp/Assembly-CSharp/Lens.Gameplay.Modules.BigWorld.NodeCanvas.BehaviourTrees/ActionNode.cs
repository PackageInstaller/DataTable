using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Services;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Action", 0)]
[Description("Executes an action and returns Success or Failure when the action is finished.\nReturns Running until the action is finished.")]
[Icon("Action", false, "")]
public class ActionNode : BTNode, ITaskAssignable<ActionTask>, ITaskAssignable, IGraphElement
{
	[SerializeField]
	private ActionTask _action;

	public Task task
	{
		get
		{
			return action;
		}
		set
		{
			action = (ActionTask)value;
		}
	}

	public ActionTask action
	{
		get
		{
			return _action;
		}
		set
		{
			_action = value;
		}
	}

	public override string name => base.name.ToUpper();

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (action == null)
		{
			return Status.Optional;
		}
		if (status == Status.Resting || status == Status.Running)
		{
			return action.Execute(agent, blackboard);
		}
		return status;
	}

	protected override void OnReset()
	{
		if (action != null)
		{
			action.EndAction(null);
		}
	}

	public override void OnGraphStoped()
	{
		if (action != null)
		{
			action.OnGraphStoped();
		}
	}

	public override void OnGraphPaused()
	{
		if (action != null)
		{
			action.Pause();
		}
	}

	public override Status Error(object msg)
	{
		graph?.entity?.GetEntity<AliveEntity>();
		if (msg is Exception)
		{
			Lens.Gameplay.Modules.BigWorld.CanvasCore.Services.Logger.LogException((Exception)msg, "Execution", this);
		}
		status = Status.Error;
		return Status.Error;
	}
}
