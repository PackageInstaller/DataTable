using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompFormationSetup4MultiPlayerPVE : BattleCompFormationSetup4MultiPlayer
{
	private bool _0024Es;

	public BattleCompFormationSetup4MultiPlayerPVE(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, bool p3)
		: base(p1, p2, 0u)
	{
		_0024Es = p3;
	}

	protected override List<BattleTeamPlayer> _0024qyC()
	{
		if (m_curWorkingTeamList.Count == 0)
		{
			if (m_attackPlayerTeamList.Count == 0)
			{
				DebugUtility._0024WDb("m_attackPlayerTeamList.Count is zero");
				return null;
			}
			if (m_defendPlayerTeamList.Count == 0)
			{
				DebugUtility._0024WDb("m_defendPlayerTeamList.Count is zero");
				return null;
			}
			if (m_attackPlayerTeamList.Count > 0)
			{
				return new List<BattleTeamPlayer>
				{
					m_attackPlayerTeamList.get_Item(0),
					m_defendPlayerTeamList.get_Item(0)
				};
			}
		}
		return null;
	}

	protected override void _0024ryC(BattleTeamPlayer p1)
	{
		base._0024ryC(p1);
		if (_0024Es && p1._0024VHA()._0024cYA())
		{
			p1._0024ZIA();
		}
		if (p1._0024VHA()._0024CYA())
		{
			_0024tYC(p1._0024CiA(), out var _);
			p1._0024ZIA();
		}
	}
}
