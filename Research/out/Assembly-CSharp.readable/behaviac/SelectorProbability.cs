using System.Collections.Generic;

namespace behaviac;

public class SelectorProbability : BehaviorNode
{
	private class SelectorProbabilityTask : CompositeTask
	{
		private List<int> _0024IE = new List<int>();

		private int _0024jE;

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
			m_activeChildIndex = -1;
			_0024IE.Clear();
			_0024jE = 0;
			for (int i = 0; i < m_children.Count; i++)
			{
				int num = ((DecoratorWeight.DecoratorWeightTask)m_children.get_Item(i))._0024Se(p1);
				_0024IE.Add(num);
				_0024jE += num;
			}
			return true;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
			m_activeChildIndex = -1;
			base._0024uZc(p1, p2);
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			SelectorProbability selectorProbability = (SelectorProbability)_0024rD();
			if (p2 != EBTStatus.BT_RUNNING)
			{
				return p2;
			}
			if (m_activeChildIndex != -1)
			{
				return m_children.get_Item(m_activeChildIndex)._0024KD(p1);
			}
			float num = (float)_0024jE * CompositeStochastic.CompositeStochasticTask._0024Je(selectorProbability.m_method, p1);
			float num2 = 0f;
			for (int i = 0; i < m_children.Count; i++)
			{
				int num3 = _0024IE.get_Item(i);
				num2 += (float)num3;
				if (num3 > 0 && num2 >= num)
				{
					EBTStatus eBTStatus = m_children.get_Item(i)._0024KD(p1);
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

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
			if (property_t2.name == "RandomGenerator")
			{
				m_method = AgentMeta._0024wB(property_t2.value);
			}
		}
	}

	public override void _0024lZc(BehaviorNode p1)
	{
		if ((DecoratorWeight)p1 != null)
		{
			base._0024lZc(p1);
		}
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is SelectorProbability))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new SelectorProbabilityTask();
	}
}
