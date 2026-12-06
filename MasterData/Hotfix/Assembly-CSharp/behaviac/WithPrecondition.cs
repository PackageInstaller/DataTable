using System.Collections.Generic;

namespace behaviac;

public class WithPrecondition : BehaviorNode
{
	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is WithPrecondition))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new WithPreconditionTask();
	}
}
