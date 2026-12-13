using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBTurntableOperationalActivityBase : LBOperationalActivityBase, ILBTurntableOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly TurntableOperationalActivityInfo _0024fNb;

	public LBTurntableOperationalActivityBase(TurntableOperationalActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024fNb = _1;
	}

	public int _0024aje()
	{
		return _0024fNb.AccLotteryTimes;
	}

	public IEnumerable<int> _0024Aje()
	{
		return _0024fNb.RewardIds;
	}

	public int _0024bje()
	{
		if (_0024QIe().OperationalActivityParms.Count == 0)
		{
			return 0;
		}
		return _0024QIe().OperationalActivityParms.get_Item(0).P1;
	}
}
