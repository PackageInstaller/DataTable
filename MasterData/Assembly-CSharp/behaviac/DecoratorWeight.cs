using System.Collections.Generic;

namespace behaviac;

public class DecoratorWeight : DecoratorNode
{
	public class DecoratorWeightTask : DecoratorTask
	{
		public int _0024Se(Agent p1)
		{
			return ((DecoratorWeight)_0024rD())?._0024baC(p1) ?? 0;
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

		protected override EBTStatus _0024wZc(EBTStatus p1)
		{
			return p1;
		}
	}

	protected IInstanceMember m_weight;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
			if (property_t2.name == "Weight")
			{
				m_weight = AgentMeta._0024vB(property_t2.value);
			}
		}
	}

	protected virtual int _0024baC(Agent p1)
	{
		if (m_weight != null)
		{
			return ((CInstanceMember<int>)m_weight)._0024Ozc(p1);
		}
		return 0;
	}

	public override bool _0024jZc()
	{
		return false;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new DecoratorWeightTask();
	}
}
