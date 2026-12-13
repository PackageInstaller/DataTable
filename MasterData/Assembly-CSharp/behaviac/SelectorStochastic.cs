using System.Collections.Generic;

namespace behaviac;

public class SelectorStochastic : CompositeStochastic
{
	private class SelectorStochasticTask : CompositeStochasticTask
	{
		protected override void _0024Azc(BehaviorTask _1)
		{
			base._0024Azc(_1);
		}

		public override void _0024TYc(BehaviorTask _1)
		{
			base._0024TYc(_1);
		}

		public override void _0024uYc(ISerializableNode _1)
		{
			base._0024uYc(_1);
		}

		public override void _0024UYc(ISerializableNode _1)
		{
			base._0024UYc(_1);
		}

		protected override bool _0024YYc(Agent _1)
		{
			base._0024YYc(_1);
			return true;
		}

		protected override void _0024zYc(Agent _1, EBTStatus _1)
		{
			base._0024zYc(_1, _1);
			base._0024zYc(_1, _1);
		}

		protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
		{
			EBTStatus eBTStatus = _1;
			SelectorStochastic selectorStochastic = m_node as SelectorStochastic;
			while (true)
			{
				if (eBTStatus == EBTStatus.BT_RUNNING)
				{
					int index = m_set.get_Item(m_activeChildIndex);
					BehaviorTask behaviorTask = m_children.get_Item(index);
					if (selectorStochastic._0024je(_1))
					{
						return EBTStatus.BT_FAILURE;
					}
					eBTStatus = behaviorTask._0024KD(_1);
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

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is SelectorStochastic))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	protected override BehaviorTask _0024MYc()
	{
		return new SelectorStochasticTask();
	}
}
