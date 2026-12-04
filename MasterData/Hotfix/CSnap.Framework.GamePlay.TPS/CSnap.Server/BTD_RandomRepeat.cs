using NodeCanvas.BehaviourTrees;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("随机重复执行", 0)]
[Category("Decorators")]
public class BTD_RandomRepeat : BTDecorator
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

	[Name("重复模式", 0)]
	public Repeater.RepeaterMode repeaterMode;

	[ShowIf("repeaterMode", "0")]
	[Name("最大重复次数", 0)]
	public BBParameter<int> maxRepeatTimes = 1;

	[ShowIf("repeaterMode", "0")]
	[Name("最小重复次数", 0)]
	public BBParameter<int> minRepeatTimes = 0;

	[ShowIf("repeaterMode", "1")]
	public Repeater.RepeatUntilStatus repeatUntilStatus = Repeater.RepeatUntilStatus.Success;

	private int currentIteration = 1;

	private int actualRepeatTimes;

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
		actualRepeatTimes = Random.Range(minRepeatTimes.value, maxRepeatTimes.value);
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
			case Repeater.RepeaterMode.RepeatTimes:
				if (currentIteration >= actualRepeatTimes)
				{
					return status;
				}
				currentIteration++;
				break;
			case Repeater.RepeaterMode.RepeatUntil:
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
