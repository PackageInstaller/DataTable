using System.Collections.Generic;

namespace behaviac;

public class DecoratorIterator : DecoratorNode
{
	protected IInstanceMember m_opl;

	protected IInstanceMember m_opr;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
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

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is DecoratorIterator))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	public bool _0024Oe(Agent p1, int p2, ref int p3)
	{
		if (m_opl != null && m_opr != null)
		{
			p3 = m_opr._0024Hzc(p1);
			if (p2 >= 0 && p2 < p3)
			{
				m_opl._0024izc(p1, m_opr, p2);
				return true;
			}
		}
		return false;
	}

	protected override BehaviorTask _0024HZc()
	{
		return null;
	}
}
