using System.Collections.Generic;

namespace behaviac;

public abstract class DecoratorNode : BehaviorNode
{
	public bool m_bDecorateWhenChildEnds;

	public DecoratorNode()
	{
		m_bDecorateWhenChildEnds = false;
	}

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
			if (property_t2.name == "DecorateWhenChildEnds" && property_t2.value == "true")
			{
				m_bDecorateWhenChildEnds = true;
			}
		}
	}

	public override bool _0024jZc()
	{
		return true;
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is DecoratorNode))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}
}
