using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompFormationSetup4MultiPlayerPVE : BattleCompFormationSetup4MultiPlayer
{
	private bool _0024QR;

	public BattleCompFormationSetup4MultiPlayerPVE(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, bool _1)
		: base(_1, _1, 0u)
	{
		_0024QR = _1;
	}

	protected override List<BattleTeamPlayer> _0024nSC()
	{
		if (m_curWorkingTeamList.Count == 0)
		{
			if (m_attackPlayerTeamList.Count == 0)
			{
				DebugUtility._0024Pdb("m_attackPlayerTeamList.Count is zero");
				return null;
			}
			if (m_defendPlayerTeamList.Count == 0)
			{
				DebugUtility._0024Pdb("m_defendPlayerTeamList.Count is zero");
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

	protected override void _0024oSC(BattleTeamPlayer _1)
	{
		base._0024oSC(_1);
		if (_0024QR && _1._0024kHA()._0024GyA())
		{
			_1._0024oIA();
		}
		if (_1._0024kHA()._0024hyA())
		{
			_0024qtC(_1._0024rHA(), out var _);
			_1._0024oIA();
		}
	}
}
