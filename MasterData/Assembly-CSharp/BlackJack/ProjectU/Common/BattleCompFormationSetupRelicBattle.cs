using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupRelicBattle : BattleCompFormationSetup4SinglePlayer
{
	private readonly IRelicBattleEnv _0024BS;

	public BattleCompFormationSetupRelicBattle(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1, IRelicBattleEnv _1)
		: base(_1, _1, _1)
	{
		_0024BS = _1;
	}

	protected override bool _0024JXC(int _1, BattleGrid _1, out int _1)
	{
		Grid2D grid2D = _0024BS._0024yfd();
		if (Grid2D._0024bfb(_1._0024DH(), grid2D) && !_0024BS._0024Zfd(_1))
		{
			_1 = 15308;
			return false;
		}
		_1 = 0;
		return true;
	}

	public override bool _0024SXC(ControllerId _1, out int _1)
	{
		if (!base._0024SXC(_1, out _1))
		{
			return false;
		}
		Grid2D grid2D = _0024BS._0024yfd();
		BattleGrid battleGrid = m_compMap._0024AeC(grid2D);
		if (battleGrid != null)
		{
			_0024BS._0024zfd(battleGrid._0024JH());
		}
		return true;
	}

	public override bool _0024tXC(ControllerId _1, out int _1)
	{
		if (!base._0024tXC(_1, out _1))
		{
			return false;
		}
		Grid2D grid2D = _0024BS._0024yfd();
		BattleGrid battleGrid = m_compMap._0024AeC(grid2D);
		if (battleGrid == null)
		{
			_1 = 1014;
			return false;
		}
		if (battleGrid._0024JH() == null)
		{
			_1 = 15309;
			return false;
		}
		_1 = 0;
		return true;
	}
}
