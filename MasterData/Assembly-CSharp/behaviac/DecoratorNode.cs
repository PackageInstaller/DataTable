using System.Collections.Generic;

namespace behaviac;

public abstract class DecoratorNode : BehaviorNode
{
	public bool m_bDecorateWhenChildEnds;

	public DecoratorNode()
	{
		m_bDecorateWhenChildEnds = false;
	}

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "DecorateWhenChildEnds" && property_t2.value == "true")
			{
				m_bDecorateWhenChildEnds = true;
			}
		}
	}

	public override bool _0024oYc()
	{
		return true;
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is DecoratorNode))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}
}
