using System.Collections.Generic;

namespace behaviac;

public abstract class DecoratorCount : DecoratorNode
{
	protected abstract class DecoratorCountTask : DecoratorTask
	{
		protected int m_n;

		public override void _0024TYc(BehaviorTask _1)
		{
			base._0024TYc(_1);
			((DecoratorCountTask)_1).m_n = m_n;
		}

		public override void _0024uYc(ISerializableNode _1)
		{
			base._0024uYc(_1);
			CSerializationID cSerializationID = new CSerializationID("count");
			_1._0024gYc(cSerializationID, m_n);
		}

		public override void _0024UYc(ISerializableNode _1)
		{
			base._0024UYc(_1);
		}

		protected override bool _0024YYc(Agent _1)
		{
			base._0024YYc(_1);
			int num = _0024pe(_1);
			if (num == 0)
			{
				return false;
			}
			m_n = num;
			return true;
		}

		public int _0024pe(Agent _1)
		{
			return ((DecoratorCount)_0024rD())?._0024ezc(_1) ?? 0;
		}
	}

	protected IInstanceMember m_count;

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "Count")
			{
				m_count = AgentMeta._0024vB(property_t2.value);
			}
		}
	}

	protected virtual int _0024ezc(Agent _1)
	{
		if (m_count != null)
		{
			return ((CInstanceMember<int>)m_count)._0024Tyc(_1);
		}
		return 0;
	}
}
