using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompFormationSetup4MultiPlayerPVE : BattleCompFormationSetup4MultiPlayer
{
	private bool _0024UR;

	public BattleCompFormationSetup4MultiPlayerPVE(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, bool _1)
		: base(_1, _1, 0u)
	{
		_0024UR = _1;
	}

	protected override List<BattleTeamPlayer> _0024PxC()
	{
		if (m_curWorkingTeamList.Count == 0)
		{
			if (m_attackPlayerTeamList.Count == 0)
			{
				DebugUtility._0024rdb("m_attackPlayerTeamList.Count is zero");
				return null;
			}
			if (m_defendPlayerTeamList.Count == 0)
			{
				DebugUtility._0024rdb("m_defendPlayerTeamList.Count is zero");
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

	protected override void _0024QxC(BattleTeamPlayer _1)
	{
		base._0024QxC(_1);
		if (_0024UR && _1._0024hHA()._0024iyA())
		{
			_1._0024kIA();
		}
		if (_1._0024hHA()._0024IyA())
		{
			_0024SXC(_1._0024oHA(), out var _);
			_1._0024kIA();
		}
	}
}
