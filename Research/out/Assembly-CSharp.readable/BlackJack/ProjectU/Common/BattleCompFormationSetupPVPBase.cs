using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompFormationSetupPVPBase : BattleCompFormationSetupBase
{
	protected BattleCompFormationSetupPVPBase(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, uint p3)
		: base(p1, p2, p3)
	{
	}

	public override bool _0024pyC(BattleTeamPlayer p1)
	{
		if (p1._0024VHA()._0024cYA())
		{
			return _0024tMA(p1) >= _0024ZYC();
		}
		if (p1._0024VHA()._0024CYA())
		{
			return _0024tMA(p1) >= _0024azC();
		}
		return false;
	}
}
