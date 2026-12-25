using System.Collections.Generic;

namespace behaviac;

public abstract class DecoratorCount : DecoratorNode
{
	protected abstract class DecoratorCountTask : DecoratorTask
	{
		protected int m_n;

		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
			((DecoratorCountTask)p1).m_n = m_n;
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
			CSerializationID p2 = new CSerializationID("count");
			p1._0024bZc(p2, m_n);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			base._0024TZc(p1);
			int num = _0024pe(p1);
			if (num == 0)
			{
				return false;
			}
			m_n = num;
			return true;
		}

		public int _0024pe(Agent p1)
		{
			return ((DecoratorCount)_0024rD())?._0024zZc(p1) ?? 0;
		}
	}

	protected IInstanceMember m_count;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
			if (property_t2.name == "Count")
			{
				m_count = AgentMeta._0024vB(property_t2.value);
			}
		}
	}

	protected virtual int _0024zZc(Agent p1)
	{
		if (m_count != null)
		{
			return ((CInstanceMember<int>)m_count)._0024Ozc(p1);
		}
		return 0;
	}
}
