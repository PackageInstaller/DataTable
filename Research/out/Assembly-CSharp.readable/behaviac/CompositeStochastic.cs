using System.Collections.Generic;
using _0024a;

namespace behaviac;

public abstract class CompositeStochastic : BehaviorNode
{
	public class CompositeStochasticTask : CompositeTask
	{
		protected List<int> m_set = new List<int>();

		public static float _0024Je(IMethod p1, Agent p2)
		{
			float num = 0f;
			if (p1 != null)
			{
				return ((CInstanceMember<float>)p1)._0024Ozc(p2);
			}
			return _0024a._0024A._0024uc()._0024Uc();
		}

		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
			((CompositeStochasticTask)p1).m_set = m_set;
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
			CSerializationID p2 = new CSerializationID("set");
			p1._0024bZc(p2, m_set);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			_0024ke(p1);
			m_activeChildIndex = 0;
			return true;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
			base._0024uZc(p1, p2);
		}

		private void _0024ke(Agent p1)
		{
			CompositeStochastic compositeStochastic = (CompositeStochastic)_0024rD();
			int count = m_children.Count;
			if (m_set.Count != count)
			{
				m_set.Clear();
				for (int i = 0; i < count; i++)
				{
					m_set.Add(i);
				}
			}
			for (int j = 0; j < count; j++)
			{
				int num = (int)((float)count * _0024Je(compositeStochastic?.m_method, p1));
				int num2 = (int)((float)count * _0024Je(compositeStochastic?.m_method, p1));
				if (num != num2)
				{
					int value = m_set.get_Item(num);
					m_set.set_Item(num, m_set.get_Item(num2));
					m_set.set_Item(num2, value);
				}
			}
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

	public bool _0024je(Agent p1)
	{
		return _0024eD(p1);
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is CompositeStochastic))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}
}
