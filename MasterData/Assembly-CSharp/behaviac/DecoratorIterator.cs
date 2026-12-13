using System.Collections.Generic;

namespace behaviac;

public class DecoratorIterator : DecoratorNode
{
	protected IInstanceMember m_opl;

	protected IInstanceMember m_opr;

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "Opl")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_opl = AgentMeta._0024vB(property_t2.value);
				}
			}
			else if (property_t2.name == "Opr")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_opr = AgentMeta._0024vB(property_t2.value);
				}
				else
				{
					m_opr = AgentMeta._0024wB(property_t2.value);
				}
			}
		}
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is DecoratorIterator))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	public bool _0024Oe(Agent _1, int _1, ref int _1)
	{
		if (m_opl != null && m_opr != null)
		{
			_1 = m_opr._0024Myc(_1);
			if (_1 >= 0 && _1 < _1)
			{
				m_opl._0024nyc(_1, m_opr, _1);
				return true;
			}
		}
		return false;
	}

	protected override BehaviorTask _0024MYc()
	{
		return null;
	}
}
