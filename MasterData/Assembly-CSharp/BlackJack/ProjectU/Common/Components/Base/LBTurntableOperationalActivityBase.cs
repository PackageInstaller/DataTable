using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBTurntableOperationalActivityBase : LBOperationalActivityBase, ILBTurntableOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly TurntableOperationalActivityInfo _0024Elb;

	public LBTurntableOperationalActivityBase(TurntableOperationalActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024Elb = _1;
	}

	public int _0024oCe()
	{
		return _0024Elb.AccLotteryTimes;
	}

	public IEnumerable<int> _0024OCe()
	{
		return _0024Elb.RewardIds;
	}

	public int _0024pCe()
	{
		if (_0024ECe().OperationalActivityParms.Count == 0)
		{
			return 0;
		}
		return _0024ECe().OperationalActivityParms.get_Item(0).P1;
	}
}
