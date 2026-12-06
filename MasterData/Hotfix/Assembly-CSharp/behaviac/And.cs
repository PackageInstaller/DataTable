using System.Collections.Generic;

namespace behaviac;

public class And : ConditionBase
{
	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is And))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	public override bool Evaluate(Agent pAgent)
	{
		bool flag = true;
		for (int i = 0; i < m_children.Count; i++)
		{
			flag = m_children.get_Item(i).Evaluate(pAgent);
			if (!flag)
			{
				break;
			}
		}
		return flag;
	}

	protected override BehaviorTask createTask()
	{
		return new AndTask();
	}
}
