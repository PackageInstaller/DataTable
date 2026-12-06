using System.Collections.Generic;

namespace behaviac;

public class DecoratorLoopUntil : DecoratorCount
{
	private class DecoratorLoopUntilTask : DecoratorCountTask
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

		protected override EBTStatus decorate(EBTStatus status)
		{
			if (m_n > 0)
			{
				m_n--;
			}
			if (m_n == 0)
			{
				return EBTStatus.BT_SUCCESS;
			}
			if (((DecoratorLoopUntil)GetNode()).m_until)
			{
				if (status == EBTStatus.BT_SUCCESS)
				{
					return EBTStatus.BT_SUCCESS;
				}
			}
			else if (status == EBTStatus.BT_FAILURE)
			{
				return EBTStatus.BT_FAILURE;
			}
			return EBTStatus.BT_RUNNING;
		}
	}

	protected bool m_until;

	public DecoratorLoopUntil()
	{
		m_until = true;
	}

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "Until")
			{
				if (property_t2.value == "true")
				{
					m_until = true;
				}
				else if (property_t2.value == "false")
				{
					m_until = false;
				}
			}
		}
	}

	protected override BehaviorTask createTask()
	{
		return new DecoratorLoopUntilTask();
	}
}
