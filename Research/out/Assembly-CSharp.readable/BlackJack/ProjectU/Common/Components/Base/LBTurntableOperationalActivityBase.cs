using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBTurntableOperationalActivityBase : LBOperationalActivityBase, ILBTurntableOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly TurntableOperationalActivityInfo _0024Cob;

	public LBTurntableOperationalActivityBase(TurntableOperationalActivityInfo p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		_0024Cob = p1;
	}

	public int _0024pke()
	{
		return _0024Cob.AccLotteryTimes;
	}

	public IEnumerable<int> _0024Pke()
	{
		return _0024Cob.RewardIds;
	}

	public int _0024qke()
	{
		if (_0024Fke().OperationalActivityParms.Count == 0)
		{
			return 0;
		}
		return _0024Fke().OperationalActivityParms.get_Item(0).P1;
	}
}
