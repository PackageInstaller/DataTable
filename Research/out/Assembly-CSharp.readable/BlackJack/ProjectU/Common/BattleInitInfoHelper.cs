using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class BattleInitInfoHelper
{
	public static BattleInitInfo _0024DzA(BattleRecord p1, ConfigDataBattleSceneInfo p2, List<int> p3, List<int> p4, BattleBeginInfo p5, bool p6 = true, bool p7 = true)
	{
		BattleInitInfo battleInitInfo = new BattleInitInfo
		{
			m_battleSceneInfo = p2,
			m_playerInitFormations = p1.m_playerFormationList,
			m_completedAchievementIds = p3,
			m_gainedTreasureBoxIds = p4,
			m_beginInfo = p5,
			m_skipPreCutScene = p6,
			m_skipPostCutScene = p7,
			m_attackCampParticularBufInfos = p1.m_attackCampParticularBufInfos,
			m_defendCampParticularBufInfos = p1.m_defendCampParticularBufInfos,
			m_eventTriggerIds = p1.m_eventTriggerIds,
			m_ctxParams = p1.m_ctxParams,
			m_battleType = p1.m_battleType
		};
		if (p1.m_extraInfo is BattleRecordMajorBattleFieldExtraInfo battleRecordMajorBattleFieldExtraInfo)
		{
			battleInitInfo.m_defendNpcInfos.AddRange(battleRecordMajorBattleFieldExtraInfo.m_defendNpcInfos.Select((BattleNpcInitInfo battleNpcInitInfo) => battleNpcInitInfo._0024tEb()));
		}
		if (p1.m_attackCampBattleAssist.Count > 0)
		{
			battleInitInfo.m_attackCampBattleAssist.AddRange(p1.m_attackCampBattleAssist);
		}
		if (p1.m_defendCampBattleAssist.Count > 0)
		{
			battleInitInfo.m_defendCampBattleAssist.AddRange(p1.m_defendCampBattleAssist);
		}
		foreach (PlayerEnvironmentInfo playerEnvironmentInfo in p1.m_playerEnvironmentInfos)
		{
			battleInitInfo.m_playerEnvironmentInfos.Add(playerEnvironmentInfo._0024SEb());
		}
		battleInitInfo._0024czA(p1.m_actorId2HpRemainPercent, p1.m_charId2HpRemainPercent, p1.m_actorId2HpRemainValue, p1.m_charId2HpRemainValue);
		return battleInitInfo;
	}

	public static BattleInitInfo _0024ezA(ConfigDataBattleSceneInfo p1, List<PlayerTeamBattleFormationInfo> p2, BattleBeginInfo p3, List<int> p4, List<int> p5, List<PlayerEnvironmentInfo> p6, List<ParticularBufInfo> p7, List<ParticularBufInfo> p8, List<int> p9, List<int> p10, IEnumerable<int> p11, Dictionary<int, int> p12, Dictionary<int, int> p13, Dictionary<int, int> p14, Dictionary<int, int> p15, bool p16 = true, bool p17 = true)
	{
		BattleInitInfo battleInitInfo = new BattleInitInfo
		{
			m_battleSceneInfo = p1,
			m_beginInfo = p3._0024FEb(),
			m_skipPreCutScene = p16,
			m_skipPostCutScene = p17
		};
		battleInitInfo.m_playerInitFormations.AddRange(p2);
		if (p4 != null && p4.Count > 0)
		{
			battleInitInfo.m_completedAchievementIds = p4;
		}
		if (p5 != null && p5.Count > 0)
		{
			battleInitInfo.m_gainedTreasureBoxIds = p5;
		}
		if (p7 != null && p7.Count > 0)
		{
			battleInitInfo.m_attackCampParticularBufInfos.AddRange(p7);
		}
		if (p8 != null && p8.Count > 0)
		{
			battleInitInfo.m_defendCampParticularBufInfos.AddRange(p8);
		}
		if (p9 != null && p9.Count > 0)
		{
			battleInitInfo.m_attackCampBattleAssist.AddRange(p9);
		}
		if (p10 != null && p10.Count > 0)
		{
			battleInitInfo.m_defendCampBattleAssist.AddRange(p10);
		}
		foreach (PlayerTeamBattleFormationInfo item in p2)
		{
			if (item.m_initBattleAssist > 0)
			{
				if (item.m_battleCamp == BattleCamp.Attack)
				{
					battleInitInfo.m_attackCampBattleAssist.Add(item.m_initBattleAssist);
				}
				else if (item.m_battleCamp == BattleCamp.Defend)
				{
					battleInitInfo.m_defendCampBattleAssist.Add(item.m_initBattleAssist);
				}
			}
		}
		if (p6 != null)
		{
			foreach (PlayerEnvironmentInfo item2 in p6)
			{
				battleInitInfo.m_playerEnvironmentInfos.Add(item2._0024SEb());
			}
		}
		if (p11 != null)
		{
			battleInitInfo.m_eventTriggerIds.AddRange(p11);
		}
		battleInitInfo._0024czA(p12, p13, p14, p15);
		return battleInitInfo;
	}
}
