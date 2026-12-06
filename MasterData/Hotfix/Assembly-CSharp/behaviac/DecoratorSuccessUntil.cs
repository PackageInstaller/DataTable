using System.Collections.Generic;

namespace behaviac;

public class DecoratorSuccessUntil : DecoratorCount
{
	private class DecoratorSuccessUntilTask : DecoratorCountTask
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

		public override void onreset(Agent pAgent)
		{
			m_n = 0;
		}

		protected override bool onenter(Agent pAgent)
		{
			if (m_n == 0)
			{
				int count = GetCount(pAgent);
				if (count == 0)
				{
					return false;
				}
				m_n = count;
			}
			return true;
		}

		protected override EBTStatus decorate(EBTStatus status)
		{
			if (m_n > 0)
			{
				m_n--;
				if (m_n == 0)
				{
					return EBTStatus.BT_FAILURE;
				}
				return EBTStatus.BT_SUCCESS;
			}
			if (m_n == -1)
			{
				return EBTStatus.BT_SUCCESS;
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
		if (!(pTask.GetNode() is DecoratorSuccessUntil))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new DecoratorSuccessUntilTask();
	}
}
