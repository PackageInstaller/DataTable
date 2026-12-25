using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBRechargeBenefitOperationalActivityBase : LBOperationalActivityBase, ILBRechargeBenefitOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly RechargeBenefitOperationActivityInfo _0024Aob;

	public LBRechargeBenefitOperationalActivityBase(RechargeBenefitOperationActivityInfo p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		_0024Aob = p1;
	}

	public IEnumerable<ItemInfo> _0024oke()
	{
		return _0024Aob.LinkInfo.Rewards;
	}
}
