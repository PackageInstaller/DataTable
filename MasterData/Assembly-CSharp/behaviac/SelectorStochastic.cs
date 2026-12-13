using System.Collections.Generic;

namespace behaviac;

public class SelectorStochastic : CompositeStochastic
{
	private class SelectorStochasticTask : CompositeStochasticTask
	{
		protected override void _0024EUc(BehaviorTask _1)
		{
			base._0024EUc(_1);
		}

		public override void _0024Xuc(BehaviorTask _1)
		{
			base._0024Xuc(_1);
		}

		public override void _0024yuc(ISerializableNode _1)
		{
			base._0024yuc(_1);
		}

		public override void _0024Yuc(ISerializableNode _1)
		{
			base._0024Yuc(_1);
		}

		protected override bool _0024CUc(Agent _1)
		{
			base._0024CUc(_1);
			return true;
		}

		protected override void _0024dUc(Agent _1, EBTStatus _1)
		{
			base._0024dUc(_1, _1);
			base._0024dUc(_1, _1);
		}

		protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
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

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is SelectorStochastic))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	protected override BehaviorTask _0024Quc()
	{
		return new SelectorStochasticTask();
	}
}
