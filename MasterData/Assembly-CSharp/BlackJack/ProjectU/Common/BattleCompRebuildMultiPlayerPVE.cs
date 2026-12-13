namespace BlackJack.ProjectU.Common;

public abstract class BattleCompRebuildMultiPlayerPVE : BattleCompRebuild
{
	private bool _0024kU;

	protected BattleCompRebuildMultiPlayerPVE(bool _1, IBattleCompOwner _1, BattleRecord _1, bool _1, bool _1, bool _1, bool _1)
		: base(_1, _1, _1, _1, _1, _1)
	{
		_0024kU = _1;
	}

	protected override void _0024UxC(bool _1)
	{
		base._0024UxC(_1);
		foreach (BattleTeamBase item in m_owner._0024pyC()._0024hqC())
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				battleTeamPlayer._0024OIA();
			}
		}
	}

	protected override void _0024YxC(BattleTeamBase _1)
	{
		if (!_0024vxC())
		{
			_0024WUA();
		}
	}

	protected override void _0024ZxC()
	{
		base._0024ZxC();
		foreach (BattleTeamBase item in m_owner._0024pyC()._0024hqC())
		{
			BattleTeamPlayer battleTeamPlayer = item as BattleTeamPlayer;
			if (battleTeamPlayer != null && battleTeamPlayer._0024kHA()._0024GyA())
			{
				if (_0024kU)
				{
					m_compFight._0024EQA(battleTeamPlayer, _1: true);
				}
			}
			else if (battleTeamPlayer != null && battleTeamPlayer._0024kHA()._0024hyA())
			{
				m_compFight._0024EQA(battleTeamPlayer, _1: true);
			}
		}
	}

	protected override void _0024aXC()
	{
		base._0024aXC();
		foreach (BattleTeamBase item in m_owner._0024pyC()._0024hqC())
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				battleTeamPlayer._0024OIA();
			}
		}
	}
}
