using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompFormationSetupPVPBase : BattleCompFormationSetupBase
{
	protected BattleCompFormationSetupPVPBase(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024OxC(BattleTeamPlayer _1)
	{
		if (_1._0024hHA()._0024iyA())
		{
			return _0024dMA(_1) >= _0024zXC();
		}
		if (_1._0024hHA()._0024IyA())
		{
			return _0024dMA(_1) >= _0024ZXC();
		}
		return false;
	}
}
