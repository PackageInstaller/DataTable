using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleResultStatInfo
{
	public int m_grade;

	public List<int> m_completedAchievementIds = new List<int>();

	public List<int> m_gainedTreasureBoxIds = new List<int>();

	public Dictionary<string, List<int>> m_userId2FormationCharIds = new Dictionary<string, List<int>>();

	public List<int> m_attackerKillEnemyList = new List<int>();

	public Dictionary<string, PlayerBattleStatistics> m_userId2BattleStatistics = new Dictionary<string, PlayerBattleStatistics>();

	public Dictionary<int, NpcBattleStatistics> m_npcCharId2BattleStatistics = new Dictionary<int, NpcBattleStatistics>();

	public List<int> m_deadAttackerCharIds = new List<int>();

	public int m_battleTurnCount;

	public int m_actionCount;

	public int m_battleSceneId;

	public List<ActorHpRemainWhenBattleEnd> m_actorHpRemainWhenBattleEndInfos = new List<ActorHpRemainWhenBattleEnd>();

	public List<IBattleStatWithCondInfo> m_statWithCondInfos = new List<IBattleStatWithCondInfo>();

	public Dictionary<string, PlayerSouShenCardStatistics> m_souShenCardStat = new Dictionary<string, PlayerSouShenCardStatistics>();

	public List<BattleActorSnapshotStatistics> m_actorSnapshotInfos = new List<BattleActorSnapshotStatistics>();

	public CTriditionalStyleStatisticsInfo m_cTriditionalStyleStatisticsInfo;

	public int m_sixXuanXuMaxBattleRate;

	public int m_majorBattleFieldRemainingSupply;

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("grade:{0}", m_grade).AppendLine();
		stringBuilder.AppendFormat("completedAchievementIds:{0}", m_completedAchievementIds.ToString('|')).AppendLine();
		stringBuilder.AppendFormat("gainedTreasureBoxIds:{0}", m_gainedTreasureBoxIds.ToString('|')).AppendLine();
		foreach (KeyValuePair<string, List<int>> userId2FormationCharId in m_userId2FormationCharIds)
		{
			stringBuilder.AppendFormat("userId2FormationCharIds:{0},{1}", userId2FormationCharId.Key, userId2FormationCharId.Value.ToString('|')).AppendLine();
		}
		stringBuilder.AppendFormat("attackerKillEnemyList:{0}", m_attackerKillEnemyList.ToString('|')).AppendLine();
		foreach (KeyValuePair<string, PlayerBattleStatistics> userId2BattleStatistic in m_userId2BattleStatistics)
		{
			stringBuilder.AppendFormat("userId2BattleStatistics:{0},{1}", userId2BattleStatistic.Key, userId2BattleStatistic.Value.ToString()).AppendLine();
		}
		foreach (KeyValuePair<int, NpcBattleStatistics> npcCharId2BattleStatistic in m_npcCharId2BattleStatistics)
		{
			stringBuilder.AppendFormat("npcCharId2BattleStatistics:{0},{1}", npcCharId2BattleStatistic.Key, npcCharId2BattleStatistic.Value.ToString()).AppendLine();
		}
		stringBuilder.AppendFormat("deadAttackerCharIds:{0}", m_deadAttackerCharIds.ToString('|')).AppendLine();
		stringBuilder.AppendFormat("battleTurnCount:{0}", m_battleTurnCount).AppendLine();
		stringBuilder.AppendFormat("actionCount:{0}", m_actionCount).AppendLine();
		stringBuilder.AppendFormat("battleSceneId:{0}", m_battleSceneId).AppendLine();
		stringBuilder.AppendFormat("sixXuanXuMaxBattleRate:{0}", m_sixXuanXuMaxBattleRate).AppendLine();
		stringBuilder.AppendFormat("m_actorHpRemainWhenBattleEndInfos:").AppendLine();
		foreach (ActorHpRemainWhenBattleEnd actorHpRemainWhenBattleEndInfo in m_actorHpRemainWhenBattleEndInfos)
		{
			stringBuilder.AppendFormat("ActorId:{0},CharId:{1},HpRemainPercent:{2},SourceType:{3},BattleTeamType:{4},HpRemainValue:{5}", actorHpRemainWhenBattleEndInfo.ActorId, actorHpRemainWhenBattleEndInfo.CharId, actorHpRemainWhenBattleEndInfo.HpRemainPercent, actorHpRemainWhenBattleEndInfo.SourceType, actorHpRemainWhenBattleEndInfo.BattleTeamType, actorHpRemainWhenBattleEndInfo.HpRemainValue).AppendLine();
		}
		foreach (IBattleStatWithCondInfo statWithCondInfo in m_statWithCondInfos)
		{
			stringBuilder.AppendFormat("statWithCondInfo:{0}", statWithCondInfo.ToString()).AppendLine();
		}
		return stringBuilder.ToString();
	}

	public static int _0024qfb(BattleRecord p1, BattleTeamType p2)
	{
		int num = 0;
		int num2 = 0;
		if (p1 == null)
		{
			return 0;
		}
		List<FightCmd> fightCmdList = p1.m_fightCmdList;
		for (int i = 0; i < fightCmdList.Count; i++)
		{
			FightCmd fightCmd = fightCmdList.get_Item(i);
			if (fightCmd.m_cmdType != FightCmdType.Choose && fightCmd.m_cmdType != FightCmdType.GiveUp && fightCmd.m_extraInfo.m_battleTeamType == p2)
			{
				if (fightCmd.m_extraInfo.m_curTurn != num2)
				{
					num2 = fightCmd.m_extraInfo.m_curTurn;
					num = 0;
				}
				num++;
			}
		}
		return num;
	}

	public int _0024Qfb()
	{
		return m_deadAttackerCharIds.Count;
	}

	public List<int> _0024rfb(string p1)
	{
		List<int> list = new List<int>();
		if (m_userId2FormationCharIds.TryGetValue(p1, out var value))
		{
			foreach (int item in value)
			{
				if (!m_deadAttackerCharIds.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public IEnumerable<int> _0024Rfb(string p1)
	{
		if (!m_userId2FormationCharIds.TryGetValue(p1, out var value))
		{
			yield break;
		}
		foreach (int item in value)
		{
			yield return item;
		}
	}

	public int _0024sfb(string p1)
	{
		if (m_userId2FormationCharIds.TryGetValue(p1, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	public BattleStatisticsInfo _0024Sfb()
	{
		BattleStatisticsInfo battleStatisticsInfo = new BattleStatisticsInfo
		{
			BattleTurnCount = m_battleTurnCount,
			MajorBattleFieldRemainingSupply = m_majorBattleFieldRemainingSupply
		};
		foreach (KeyValuePair<string, PlayerBattleStatistics> userId2BattleStatistic in m_userId2BattleStatistics)
		{
			battleStatisticsInfo.PlayerStatisticsInfos.Add(userId2BattleStatistic.Key, userId2BattleStatistic.Value);
		}
		foreach (KeyValuePair<int, NpcBattleStatistics> npcCharId2BattleStatistic in m_npcCharId2BattleStatistics)
		{
			battleStatisticsInfo.NpcStatisticsInfos.Add(npcCharId2BattleStatistic.Key, npcCharId2BattleStatistic.Value);
		}
		foreach (KeyValuePair<string, PlayerSouShenCardStatistics> item in m_souShenCardStat)
		{
			battleStatisticsInfo.SouShenCardStats.Add(item.Key, item.Value);
		}
		foreach (BattleActorSnapshotStatistics actorSnapshotInfo in m_actorSnapshotInfos)
		{
			battleStatisticsInfo.ActorSnapshotInfos.set_Item(actorSnapshotInfo.ActorId, actorSnapshotInfo);
		}
		if (m_cTriditionalStyleStatisticsInfo != null)
		{
			battleStatisticsInfo.CTriditionalStyleStatisticsInfo = m_cTriditionalStyleStatisticsInfo._0024Cfb();
		}
		return battleStatisticsInfo;
	}

	public int _0024tfb(string p1)
	{
		return m_userId2BattleStatistics._0024YEb(p1);
	}

	public int _0024Tfb(string p1)
	{
		return m_userId2BattleStatistics._0024zEb(p1);
	}

	public bool _0024ufb(out int p1)
	{
		foreach (ActorHpRemainWhenBattleEnd actorHpRemainWhenBattleEndInfo in m_actorHpRemainWhenBattleEndInfos)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(actorHpRemainWhenBattleEndInfo.CharId);
			if (configDataCharacterInfo.Career == CareerType.CareerType_Boss)
			{
				DebugUtility._0024VDb("BattleResultStateInfo::TryGetBossRemainHpPercent from m_actorHpRemainWhenBattleEndInfos BossID:{0}, HpRemainPercent:{1}", configDataCharacterInfo.ID, actorHpRemainWhenBattleEndInfo.HpRemainPercent);
				p1 = actorHpRemainWhenBattleEndInfo.HpRemainPercent;
				return true;
			}
		}
		foreach (int attackerKillEnemy in m_attackerKillEnemyList)
		{
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(attackerKillEnemy);
			if (configDataCharacterInfo2.Career == CareerType.CareerType_Boss)
			{
				DebugUtility._0024VDb("BattleResultStateInfo::TryGetBossRemainHpPercent from m_attackerKillEnemyList BossID:{0}", configDataCharacterInfo2.ID);
				p1 = 0;
				return true;
			}
		}
		p1 = 0;
		return false;
	}

	public int _0024Ufb(string p1)
	{
		if (!m_userId2BattleStatistics.TryGetValue(p1, out var value))
		{
			return 0;
		}
		int num = 0;
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value.ChacterBattleStatisticsInfos)
		{
			if (chacterBattleStatisticsInfo._0024zfb())
			{
				num++;
			}
		}
		return num;
	}

	public int _0024vfb(string p1)
	{
		if (!m_userId2BattleStatistics.TryGetValue(p1, out var value))
		{
			return 0;
		}
		int num = 0;
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value.ChacterBattleStatisticsInfos)
		{
			int num2 = chacterBattleStatisticsInfo._0024Zfb();
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}
}
