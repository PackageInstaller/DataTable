using System.Collections.Generic;

namespace behaviac;

public class Or : ConditionBase
{
	private class OrTask : Selector.SelectorTask
	{
		public override void copyto(BehaviorTask target)
		{
			base.copyto(target);
		}

		public override void save(ISerializableNode node)
		{
			base.save(node);
		}

		public override void load(ISerializableNode node)
		{
			base.load(node);
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			for (int i = 0; i < m_children.Count; i++)
			{
				EBTStatus eBTStatus = m_children.get_Item(i).exec(pAgent);
				if (eBTStatus == EBTStatus.BT_SUCCESS)
				{
					return eBTStatus;
				}
			}
			return EBTStatus.BT_FAILURE;
		}
	}

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is Or))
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
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	protected override BehaviorTask createTask()
	{
		return new OrTask();
	}
}
