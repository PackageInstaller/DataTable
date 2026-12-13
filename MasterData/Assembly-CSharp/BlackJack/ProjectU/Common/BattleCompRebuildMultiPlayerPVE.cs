namespace BlackJack.ProjectU.Common;

public abstract class BattleCompRebuildMultiPlayerPVE : BattleCompRebuild
{
	private bool _0024NU;

	protected BattleCompRebuildMultiPlayerPVE(bool _1, IBattleCompOwner _1, BattleRecord _1, bool _1, bool _1, bool _1, bool _1)
		: base(_1, _1, _1, _1, _1, _1)
	{
		_0024NU = _1;
	}

	protected override void _0024WBd(bool _1)
	{
		base._0024WBd(_1);
		foreach (BattleTeamBase item in m_owner._0024rCd()._0024JUC())
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				battleTeamPlayer._0024KIA();
			}
		}
	}

	protected override void _0024Acd(BattleTeamBase _1)
	{
		if (!_0024xBd())
		{
			_0024yUA();
		}
	}

	protected override void _0024Bcd()
	{
		base._0024Bcd();
		foreach (BattleTeamBase item in m_owner._0024rCd()._0024JUC())
		{
			BattleTeamPlayer battleTeamPlayer = item as BattleTeamPlayer;
			if (battleTeamPlayer != null && battleTeamPlayer._0024hHA()._0024iyA())
			{
				if (_0024NU)
				{
					m_compFight._0024hQA(battleTeamPlayer, _1: true);
				}
			}
			else if (battleTeamPlayer != null && battleTeamPlayer._0024hHA()._0024IyA())
			{
				m_compFight._0024hQA(battleTeamPlayer, _1: true);
			}
		}
	}

	protected override void _0024ccd()
	{
		base._0024ccd();
		foreach (BattleTeamBase item in m_owner._0024rCd()._0024JUC())
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				battleTeamPlayer._0024KIA();
			}
		}
	}
}
