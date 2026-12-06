using System.Collections.Generic;

namespace behaviac;

public class WaitforSignal : BehaviorNode
{
	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is WaitforSignal))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	public bool CheckIfSignaled(Agent pAgent)
	{
		return EvaluteCustomCondition(pAgent);
	}

	protected override BehaviorTask createTask()
	{
		return new WaitforSignalTask();
	}
}
