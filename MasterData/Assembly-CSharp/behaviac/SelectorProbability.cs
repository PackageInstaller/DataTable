using System.Collections.Generic;

namespace behaviac;

public class SelectorProbability : BehaviorNode
{
	private class SelectorProbabilityTask : CompositeTask
	{
		private List<int> _0024IE = new List<int>();

		private int _0024jE;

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
			m_activeChildIndex = -1;
			_0024IE.Clear();
			_0024jE = 0;
			for (int i = 0; i < m_children.Count; i++)
			{
				int num = ((DecoratorWeight.DecoratorWeightTask)m_children.get_Item(i))._0024Se(_1);
				_0024IE.Add(num);
				_0024jE += num;
			}
			return true;
		}

		protected override void _0024dUc(Agent _1, EBTStatus _1)
		{
			m_activeChildIndex = -1;
			base._0024dUc(_1, _1);
		}

		protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
		{
			SelectorProbability selectorProbability = (SelectorProbability)_0024rD();
			if (_1 != EBTStatus.BT_RUNNING)
			{
				return _1;
			}
			if (m_activeChildIndex != -1)
			{
				return m_children.get_Item(m_activeChildIndex)._0024KD(_1);
			}
			float num = (float)_0024jE * CompositeStochastic.CompositeStochasticTask._0024Je(selectorProbability.m_method, _1);
			float num2 = 0f;
			for (int i = 0; i < m_children.Count; i++)
			{
				int num3 = _0024IE.get_Item(i);
				num2 += (float)num3;
				if (num3 > 0 && num2 >= num)
				{
					EBTStatus eBTStatus = m_children.get_Item(i)._0024KD(_1);
					if (eBTStatus == EBTStatus.BT_RUNNING)
					{
						m_activeChildIndex = i;
						return eBTStatus;
					}
					m_activeChildIndex = -1;
					return eBTStatus;
				}
			}
			return EBTStatus.BT_FAILURE;
		}
	}

	protected IMethod m_method;

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "RandomGenerator")
			{
				m_method = AgentMeta._0024wB(property_t2.value);
			}
		}
	}

	public override void _0024uuc(BehaviorNode _1)
	{
		if ((DecoratorWeight)_1 != null)
		{
			base._0024uuc(_1);
		}
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is SelectorProbability))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	protected override BehaviorTask _0024Quc()
	{
		return new SelectorProbabilityTask();
	}
}
