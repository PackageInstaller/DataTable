using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common;

public static class BattleInitFormationInfosVerifier
{
	public static bool _0024eNA(List<PlayerTeamBattleFormationInfo> p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("BattleInitFormationInfosVerifier::Verify fail m_playerInitFormations = null");
			return false;
		}
		if (p1.Exists((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo == null))
		{
			DebugUtility._0024WDb("BattleInitFormationInfosVerifier::Verify fail formation exist null");
			return false;
		}
		int num = Enumerable.Count(p1, (PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo?.IsRealPlayer ?? false);
		int num2 = (from playerTeamBattleFormationInfo in p1.FindAll((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo?.IsRealPlayer ?? false)
			select playerTeamBattleFormationInfo.m_playerCtxKey).Distinct().Count();
		if (num2 != num)
		{
			DebugUtility._0024WDb("BattleInitFormationInfosVerifier::Verify fail formationInfo.playerFormationCountDistinct:{0} realPlayerCount:{1}", num2, num);
			return false;
		}
		foreach (PlayerTeamBattleFormationInfo item in p1)
		{
			if (ControllerIdHelper._0024IEb(item.m_controllerId) != item.m_battleCamp)
			{
				DebugUtility._0024WDb("BattleInitFormationInfosVerifier::Verify fail formationInfo.m_controllerId:{0} battleCamp:{1}", item.m_controllerId, item.m_battleCamp);
				return false;
			}
		}
		return true;
	}
}
