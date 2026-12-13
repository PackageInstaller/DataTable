using System.Collections.Generic;
using _0024a;

namespace behaviac;

public class And : ConditionBase
{
	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is And))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	public override bool _0024Puc(Agent _1)
	{
		bool flag = true;
		for (int i = 0; i < m_children.Count; i++)
		{
			flag = m_children.get_Item(i)._0024Puc(_1);
			if (!flag)
			{
				break;
			}
		}
		return flag;
	}

	protected override BehaviorTask _0024Quc()
	{
		return new _0024c();
	}
}
