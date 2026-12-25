namespace BlackJack.ProjectU.Common;

public abstract class BattleCompRebuildMultiPlayerPVE : BattleCompRebuild
{
	private bool _0024zU;

	protected BattleCompRebuildMultiPlayerPVE(bool p1, IBattleCompOwner p2, BattleRecord p3, bool p4, bool p5, bool p6, bool p7)
		: base(p2, p3, p4, p5, p6, p7)
	{
		_0024zU = p1;
	}

	protected override void _0024XCd(bool p1)
	{
		base._0024XCd(p1);
		foreach (BattleTeamBase item in m_owner._0024tDd()._0024kVC())
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				battleTeamPlayer._0024ajA();
			}
		}
	}

	protected override void _0024Bdd(BattleTeamBase p1)
	{
		if (!_0024yCd())
		{
			_0024svA();
		}
	}

	protected override void _0024Cdd()
	{
		base._0024Cdd();
		foreach (BattleTeamBase item in m_owner._0024tDd()._0024kVC())
		{
			BattleTeamPlayer battleTeamPlayer = item as BattleTeamPlayer;
			if (battleTeamPlayer != null && battleTeamPlayer._0024VHA()._0024cYA())
			{
				if (_0024zU)
				{
					m_compFight._0024arA(battleTeamPlayer, p2: true);
				}
			}
			else if (battleTeamPlayer != null && battleTeamPlayer._0024VHA()._0024CYA())
			{
				m_compFight._0024arA(battleTeamPlayer, p2: true);
			}
		}
	}

	protected override void _0024ddd()
	{
		base._0024ddd();
		foreach (BattleTeamBase item in m_owner._0024tDd()._0024kVC())
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				battleTeamPlayer._0024ajA();
			}
		}
	}
}
