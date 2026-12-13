using System.Collections.Generic;
using _0024a;

namespace behaviac;

public class WaitforSignal : BehaviorNode
{
	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is WaitforSignal))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	public bool _0024ie(Agent _1)
	{
		return _0024eD(_1);
	}

	protected override BehaviorTask _0024Quc()
	{
		return new _0024a._0024b();
	}
}
