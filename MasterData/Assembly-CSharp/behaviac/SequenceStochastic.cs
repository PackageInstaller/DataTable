using System.Collections.Generic;

namespace behaviac;

public class SequenceStochastic : CompositeStochastic
{
	private class SequenceStochasticTask : CompositeStochasticTask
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
		}

		protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
		{
			SequenceStochastic sequenceStochastic = m_node as SequenceStochastic;
			EBTStatus eBTStatus = _1;
			while (true)
			{
				if (eBTStatus == EBTStatus.BT_RUNNING)
				{
					int index = m_set.get_Item(m_activeChildIndex);
					BehaviorTask behaviorTask = m_children.get_Item(index);
					if (sequenceStochastic._0024je(_1))
					{
						return EBTStatus.BT_FAILURE;
					}
					eBTStatus = behaviorTask._0024KD(_1);
				}
				if (eBTStatus != EBTStatus.BT_SUCCESS)
				{
					return eBTStatus;
				}
				m_activeChildIndex++;
				if (m_activeChildIndex >= m_children.Count)
				{
					break;
				}
				eBTStatus = _1;
			}
			return EBTStatus.BT_SUCCESS;
		}
	}

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is SequenceStochastic))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	protected override BehaviorTask _0024Quc()
	{
		return new SequenceStochasticTask();
	}
}
