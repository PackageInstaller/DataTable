using System.Collections.Generic;

namespace behaviac;

public class DecoratorLoopUntil : DecoratorCount
{
	private class DecoratorLoopUntilTask : DecoratorCountTask
	{
		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		protected override EBTStatus _0024wZc(EBTStatus p1)
		{
			if (m_n > 0)
			{
				m_n--;
			}
			if (m_n == 0)
			{
				return EBTStatus.BT_SUCCESS;
			}
			if (((DecoratorLoopUntil)_0024rD()).m_until)
			{
				if (p1 == EBTStatus.BT_SUCCESS)
				{
					return EBTStatus.BT_SUCCESS;
				}
			}
			else if (p1 == EBTStatus.BT_FAILURE)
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

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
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

	protected override BehaviorTask _0024HZc()
	{
		return new DecoratorLoopUntilTask();
	}
}
