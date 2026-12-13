using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBRechargeBenefitOperationalActivityBase : LBOperationalActivityBase, ILBRechargeBenefitOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly RechargeBenefitOperationActivityInfo _0024dNb;

	public LBRechargeBenefitOperationalActivityBase(RechargeBenefitOperationActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024dNb = _1;
	}

	public IEnumerable<ItemInfo> _0024zIe()
	{
		return _0024dNb.LinkInfo.Rewards;
	}
}
