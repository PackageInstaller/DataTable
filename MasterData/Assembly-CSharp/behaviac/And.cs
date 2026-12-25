using System.Collections.Generic;
using _0024a;

namespace behaviac;

public class And : ConditionBase
{
	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is And))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	public override bool _0024GZc(Agent p1)
	{
		bool flag = true;
		for (int i = 0; i < m_children.Count; i++)
		{
			flag = m_children.get_Item(i)._0024GZc(p1);
			if (!flag)
			{
				break;
			}
		}
		return flag;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new _0024c();
	}
}
