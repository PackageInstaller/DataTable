using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Repeat", 0)]
[Category("Decorators")]
[Description("重复子节点x次或直到它返回指定的状态，或者永远（永远真可爱）。")]
[Icon("Repeat", false, "")]
public class Repeater : BTDecorator
{
	public enum RepeaterMode
	{
		RepeatTimes,
		RepeatUntil,
		RepeatForever
	}

	public enum RepeatUntilStatus
	{
		Failure,
		Success
	}

	public RepeaterMode repeaterMode;

	[ShowIf("repeaterMode", 0, false)]
	public BBParameter<int> repeatTimes = 1;

	[ShowIf("repeaterMode", 1, false)]
	public RepeatUntilStatus repeatUntilStatus = RepeatUntilStatus.Success;

	private int currentIteration = 1;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		if (decoratedConnection.status != Status.Running)
		{
			decoratedConnection.Reset();
		}
		status = decoratedConnection.Execute(agent, blackboard);
		switch (status)
		{
		case Status.Resting:
			return Status.Running;
		case Status.Running:
			return Status.Running;
		default:
			switch (repeaterMode)
			{
			case RepeaterMode.RepeatTimes:
				if (currentIteration >= repeatTimes.value)
				{
					return status;
				}
				currentIteration++;
				break;
			case RepeaterMode.RepeatUntil:
				if (status == (Status)repeatUntilStatus)
				{
					return status;
				}
				break;
			}
			return Status.Running;
		}
	}

	protected override void OnReset()
	{
		currentIteration = 1;
	}
}
