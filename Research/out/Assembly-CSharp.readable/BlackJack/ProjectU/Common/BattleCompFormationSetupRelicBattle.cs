using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupRelicBattle : BattleCompFormationSetup4SinglePlayer
{
	private readonly IRelicBattleEnv _0024LS;

	public BattleCompFormationSetupRelicBattle(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, uint p3, IRelicBattleEnv p4)
		: base(p1, p2, p3)
	{
		_0024LS = p4;
	}

	protected override bool _0024kYC(int p1, BattleGrid p2, out int p3)
	{
		Grid2D p4 = _0024LS._0024aGd();
		if (Grid2D._0024hFb(p2._0024DH(), p4) && !_0024LS._0024BGd(p1))
		{
			p3 = 15308;
			return false;
		}
		p3 = 0;
		return true;
	}

	public override bool _0024tYC(ControllerId p1, out int p2)
	{
		if (!base._0024tYC(p1, out p2))
		{
			return false;
		}
		Grid2D p3 = _0024LS._0024aGd();
		BattleGrid battleGrid = m_compMap._0024wEC(p3);
		if (battleGrid != null)
		{
			_0024LS._0024bGd(battleGrid._0024JH());
		}
		return true;
	}

	public override bool _0024TYC(ControllerId p1, out int p2)
	{
		if (!base._0024TYC(p1, out p2))
		{
			return false;
		}
		Grid2D p3 = _0024LS._0024aGd();
		BattleGrid battleGrid = m_compMap._0024wEC(p3);
		if (battleGrid == null)
		{
			p2 = 1014;
			return false;
		}
		if (battleGrid._0024JH() == null)
		{
			p2 = 15309;
			return false;
		}
		p2 = 0;
		return true;
	}
}
