using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Category("Decorators")]
[Icon("Eye", false, "")]
[Description("监视子节点的返回状态，并在指定情况下执行一个Action。\n最终返回给父节点的状态可以是装饰子节点的状态，也可以是该节点上Action的状态。")]
public class Monitor : BTDecorator, ITaskAssignable<ActionTask>, ITaskAssignable, IGraphElement
{
	public enum MonitorMode
	{
		Failure = 0,
		Success = 1,
		AnyStatus = 10
	}

	public enum ReturnStatusMode
	{
		[InspectorName("子节点状态")]
		OriginalDecoratedChildStatus,
		[InspectorName("Action状态")]
		NewDecoratorActionStatus
	}

	[Name("Monitor", 0)]
	[Tooltip("The Status to monitor for.")]
	public MonitorMode monitorMode;

	[Name("Return", 0)]
	[Tooltip("The Status to return after (and if) the Action is executed.")]
	public ReturnStatusMode returnMode;

	private Status decoratorActionStatus;

	[SerializeField]
	private ActionTask _action;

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

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		Status status = decoratedConnection.Execute(agent, blackboard);
		if (action == null)
		{
			return status;
		}
		if (base.status != status && (0u | ((status == Status.Success && monitorMode == MonitorMode.Success) ? 1u : 0u) | ((status == Status.Failure && monitorMode == MonitorMode.Failure) ? 1u : 0u) | ((monitorMode == MonitorMode.AnyStatus && status != Status.Running) ? 1u : 0u)) != 0)
		{
			decoratorActionStatus = action.Execute(agent, blackboard);
			if (decoratorActionStatus == Status.Running)
			{
				return Status.Running;
			}
		}
		if (returnMode != ReturnStatusMode.NewDecoratorActionStatus || decoratorActionStatus == Status.Resting)
		{
			return status;
		}
		return decoratorActionStatus;
	}

	protected override void OnReset()
	{
		if (action != null)
		{
			action.EndAction(null);
			decoratorActionStatus = Status.Resting;
		}
	}
}
