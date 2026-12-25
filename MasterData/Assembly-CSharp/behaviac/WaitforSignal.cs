using System.Collections.Generic;
using _0024a;

namespace behaviac;

public class WaitforSignal : BehaviorNode
{
	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is WaitforSignal))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	public bool _0024ie(Agent p1)
	{
		return _0024eD(p1);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new _0024a._0024b();
	}
}
