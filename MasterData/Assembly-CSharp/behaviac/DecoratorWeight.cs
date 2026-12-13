using System.Collections.Generic;

namespace behaviac;

public class DecoratorWeight : DecoratorNode
{
	public class DecoratorWeightTask : DecoratorTask
	{
		public int _0024Se(Agent _1)
		{
			return ((DecoratorWeight)_0024rD())?._0024kUc(_1) ?? 0;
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

		protected override EBTStatus _0024fUc(EBTStatus _1)
		{
			return _1;
		}
	}

	protected IInstanceMember m_weight;

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "Weight")
			{
				m_weight = AgentMeta._0024vB(property_t2.value);
			}
		}
	}

	protected virtual int _0024kUc(Agent _1)
	{
		if (m_weight != null)
		{
			return ((CInstanceMember<int>)m_weight)._0024XTc(_1);
		}
		return 0;
	}

	public override bool _0024suc()
	{
		return false;
	}

	protected override BehaviorTask _0024Quc()
	{
		return new DecoratorWeightTask();
	}
}
