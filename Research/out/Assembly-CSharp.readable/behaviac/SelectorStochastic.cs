using System.Collections.Generic;

namespace behaviac;

public class SelectorStochastic : CompositeStochastic
{
	private class SelectorStochasticTask : CompositeStochasticTask
	{
		protected override void _0024VZc(BehaviorTask p1)
		{
			base._0024VZc(p1);
		}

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

		protected override bool _0024TZc(Agent p1)
		{
			base._0024TZc(p1);
			return true;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
			base._0024uZc(p1, p2);
			base._0024uZc(p1, p2);
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			EBTStatus eBTStatus = p2;
			SelectorStochastic selectorStochastic = m_node as SelectorStochastic;
			while (true)
			{
				if (eBTStatus == EBTStatus.BT_RUNNING)
				{
					int index = m_set.get_Item(m_activeChildIndex);
					BehaviorTask behaviorTask = m_children.get_Item(index);
					if (selectorStochastic._0024je(p1))
					{
						return EBTStatus.BT_FAILURE;
					}
					eBTStatus = behaviorTask._0024KD(p1);
				}
				if (eBTStatus != EBTStatus.BT_FAILURE)
				{
					return eBTStatus;
				}
				m_activeChildIndex++;
				if (m_activeChildIndex >= m_children.Count)
				{
					break;
				}
				eBTStatus = EBTStatus.BT_RUNNING;
			}
			return EBTStatus.BT_FAILURE;
		}
	}

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is SelectorStochastic))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new SelectorStochasticTask();
	}
}
