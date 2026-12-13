using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupRelicBattle : BattleCompFormationSetup4SinglePlayer
{
	private readonly IRelicBattleEnv _0024Xs;

	public BattleCompFormationSetupRelicBattle(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1, IRelicBattleEnv _1)
		: base(_1, _1, _1)
	{
		_0024Xs = _1;
	}

	protected override bool _0024htC(int _1, BattleGrid _1, out int _1)
	{
		Grid2D grid2D = _0024Xs._0024wAd();
		if (Grid2D._0024ZEb(_1._0024dH(), grid2D) && !_0024Xs._0024XAd(_1))
		{
			_1 = 15308;
			return false;
		}
		_1 = 0;
		return true;
	}

	public override bool _0024qtC(ControllerId _1, out int _1)
	{
		if (!base._0024qtC(_1, out _1))
		{
			return false;
		}
		Grid2D grid2D = _0024Xs._0024wAd();
		BattleGrid battleGrid = m_compMap._0024fZc(grid2D);
		if (battleGrid != null)
		{
			_0024Xs._0024xAd(battleGrid._0024jH());
		}
		return true;
	}

	public override bool _0024QtC(ControllerId _1, out int _1)
	{
		if (!base._0024QtC(_1, out _1))
		{
			return false;
		}
		Grid2D grid2D = _0024Xs._0024wAd();
		BattleGrid battleGrid = m_compMap._0024fZc(grid2D);
		if (battleGrid == null)
		{
			_1 = 1014;
			return false;
		}
		if (battleGrid._0024jH() == null)
		{
			_1 = 15309;
			return false;
		}
		_1 = 0;
		return true;
	}
}
