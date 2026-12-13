using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common;

public static class BattleInitFormationInfosVerifier
{
	public static bool _0024onA(List<PlayerTeamBattleFormationInfo> _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024rdb("BattleInitFormationInfosVerifier::Verify fail m_playerInitFormations = null");
			return false;
		}
		if (_1.Exists((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo == null))
		{
			DebugUtility._0024rdb("BattleInitFormationInfosVerifier::Verify fail formation exist null");
			return false;
		}
		int num = Enumerable.Count(_1, (PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo?.IsRealPlayer ?? false);
		int num2 = (from playerTeamBattleFormationInfo in _1.FindAll((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo?.IsRealPlayer ?? false)
			select playerTeamBattleFormationInfo.m_playerCtxKey).Distinct().Count();
		if (num2 != num)
		{
			DebugUtility._0024rdb("BattleInitFormationInfosVerifier::Verify fail formationInfo.playerFormationCountDistinct:{0} realPlayerCount:{1}", num2, num);
			return false;
		}
		foreach (PlayerTeamBattleFormationInfo item in _1)
		{
			if (ControllerIdHelper._0024deb(item.m_controllerId) != item.m_battleCamp)
			{
				DebugUtility._0024rdb("BattleInitFormationInfosVerifier::Verify fail formationInfo.m_controllerId:{0} battleCamp:{1}", item.m_controllerId, item.m_battleCamp);
				return false;
			}
		}
		return true;
	}
}
