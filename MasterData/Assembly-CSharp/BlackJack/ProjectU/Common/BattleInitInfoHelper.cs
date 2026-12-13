using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class BattleInitInfoHelper
{
	public static BattleInitInfo _0024jYA(BattleRecord _1, ConfigDataBattleSceneInfo _1, List<int> _1, List<int> _1, BattleBeginInfo _1, bool _1 = true, bool _1 = true)
	{
		BattleInitInfo battleInitInfo = new BattleInitInfo
		{
			m_battleSceneInfo = _1,
			m_playerInitFormations = _1.m_playerFormationList,
			m_completedAchievementIds = _1,
			m_gainedTreasureBoxIds = _1,
			m_beginInfo = _1,
			m_skipPreCutScene = _1,
			m_skipPostCutScene = _1,
			m_attackCampParticularBufInfos = _1.m_attackCampParticularBufInfos,
			m_defendCampParticularBufInfos = _1.m_defendCampParticularBufInfos,
			m_eventTriggerIds = _1.m_eventTriggerIds,
			m_ctxParams = _1.m_ctxParams,
			m_battleType = _1.m_battleType
		};
		if (_1.m_attackCampBattleAssist.Count > 0)
		{
			battleInitInfo.m_attackCampBattleAssist.AddRange(_1.m_attackCampBattleAssist);
		}
		if (_1.m_defendCampBattleAssist.Count > 0)
		{
			battleInitInfo.m_defendCampBattleAssist.AddRange(_1.m_defendCampBattleAssist);
		}
		foreach (PlayerEnvironmentInfo playerEnvironmentInfo in _1.m_playerEnvironmentInfos)
		{
			battleInitInfo.m_playerEnvironmentInfos.Add(playerEnvironmentInfo._0024neb());
		}
		battleInitInfo._0024HYA(_1.m_actorId2HpRemainPercent, _1.m_charId2HpRemainPercent, _1.m_actorId2HpRemainValue, _1.m_charId2HpRemainValue);
		return battleInitInfo;
	}

	public static BattleInitInfo _0024JYA(ConfigDataBattleSceneInfo _1, List<PlayerTeamBattleFormationInfo> _1, BattleBeginInfo _1, List<int> _1, List<int> _1, List<PlayerEnvironmentInfo> _1, List<ParticularBufInfo> _1, List<ParticularBufInfo> _1, List<int> _1, List<int> _1, IEnumerable<int> _1, Dictionary<int, int> _1, Dictionary<int, int> _1, Dictionary<int, int> _1, Dictionary<int, int> _1, bool _1 = true, bool _1 = true)
	{
		BattleInitInfo battleInitInfo = new BattleInitInfo
		{
			m_battleSceneInfo = _1,
			m_beginInfo = _1._0024aeb(),
			m_skipPreCutScene = _1,
			m_skipPostCutScene = _1
		};
		battleInitInfo.m_playerInitFormations.AddRange(_1);
		if (_1 != null && _1.Count > 0)
		{
			battleInitInfo.m_completedAchievementIds = _1;
		}
		if (_1 != null && _1.Count > 0)
		{
			battleInitInfo.m_gainedTreasureBoxIds = _1;
		}
		if (_1 != null && _1.Count > 0)
		{
			battleInitInfo.m_attackCampParticularBufInfos.AddRange(_1);
		}
		if (_1 != null && _1.Count > 0)
		{
			battleInitInfo.m_defendCampParticularBufInfos.AddRange(_1);
		}
		if (_1 != null && _1.Count > 0)
		{
			battleInitInfo.m_attackCampBattleAssist.AddRange(_1);
		}
		if (_1 != null && _1.Count > 0)
		{
			battleInitInfo.m_defendCampBattleAssist.AddRange(_1);
		}
		foreach (PlayerTeamBattleFormationInfo item in _1)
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
		if (_1 != null)
		{
			foreach (PlayerEnvironmentInfo item2 in _1)
			{
				battleInitInfo.m_playerEnvironmentInfos.Add(item2._0024neb());
			}
		}
		if (_1 != null)
		{
			battleInitInfo.m_eventTriggerIds.AddRange(_1);
		}
		battleInitInfo._0024HYA(_1, _1, _1, _1);
		return battleInitInfo;
	}
}
