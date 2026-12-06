using System.Collections.Generic;

namespace behaviac;

internal class WaitTransition : Transition
{
	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is WaitTransition))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return null;
	}

	public override bool Evaluate(Agent pAgent, EBTStatus status)
	{
		return true;
	}
}
