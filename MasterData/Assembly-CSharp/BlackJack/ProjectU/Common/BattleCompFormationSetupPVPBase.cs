using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompFormationSetupPVPBase : BattleCompFormationSetupBase
{
	protected BattleCompFormationSetupPVPBase(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024mSC(BattleTeamPlayer _1)
	{
		if (_1._0024kHA()._0024GyA())
		{
			return _0024YmA(_1) >= _0024WtC();
		}
		if (_1._0024kHA()._0024hyA())
		{
			return _0024YmA(_1) >= _0024xtC();
		}
		return false;
	}
}
