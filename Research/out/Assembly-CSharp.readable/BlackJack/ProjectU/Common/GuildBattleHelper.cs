using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class GuildBattleHelper
{
	private static int _0024ljA = 100;

	public static int _0024Yjb(GuildBattleGrade p1, int p2)
	{
		return (int)p1 * _0024ljA + p2;
	}

	public static bool _0024zjb(int p1, out GuildBattleGrade p2, out int p3)
	{
		p3 = p1 % _0024ljA;
		p2 = (GuildBattleGrade)(p1 / _0024ljA);
		if (!Enum.IsDefined(typeof(GuildBattleGrade), p2))
		{
			return false;
		}
		ConfigDataGuildBattleGradeInfo guildBattleGradeInfoByGrade = ConfigDataLoader.Instance.GetGuildBattleGradeInfoByGrade(p2);
		if (guildBattleGradeInfoByGrade == null || p3 < 0 || p3 > guildBattleGradeInfoByGrade.StarLimit)
		{
			return false;
		}
		return true;
	}

	public static ConfigDataGuildBattleInfo _0024Zjb(DateTime p1)
	{
		foreach (KeyValuePair<int, ConfigDataGuildBattleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGuildBattleInfo())
		{
			ConfigDataGuildBattleInfo value = item.Value;
			if ((p1 > value.StartTime && p1 <= value.FinishTime) || value.StartTime > p1)
			{
				return value;
			}
		}
		return null;
	}

	public static ConfigDataGuildBattleInfo _0024aJb(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataGuildBattleInfo(p1 + 1);
	}

	public static List<int> _0024AJb(List<int> p1)
	{
		List<int> list = new List<int>();
		Dictionary<GuildBattleFetterAttrType, int> dictionary = new Dictionary<GuildBattleFetterAttrType, int>();
		foreach (int item in p1)
		{
			ConfigDataGuildBattleActorFetterInfo configDataGuildBattleActorFetterInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleActorFetterInfo(item);
			if (configDataGuildBattleActorFetterInfo == null)
			{
				continue;
			}
			foreach (GuildBattleFetterAttrType fetterAttr in configDataGuildBattleActorFetterInfo.FetterAttrList)
			{
				if (!dictionary.ContainsKey(fetterAttr))
				{
					dictionary.set_Item(fetterAttr, 1);
				}
				else
				{
					dictionary.get_Item(fetterAttr)++;
				}
			}
		}
		foreach (KeyValuePair<GuildBattleFetterAttrType, List<ConfigDataGuildBattleFetterInfo>> fetterType2FetterInfo in ConfigDataLoader.Instance.GetFetterType2FetterInfoList())
		{
			List<ConfigDataGuildBattleFetterInfo> value = fetterType2FetterInfo.Value;
			if (!dictionary.TryGetValue(fetterType2FetterInfo.Key, out var value2))
			{
				continue;
			}
			foreach (ConfigDataGuildBattleFetterInfo item2 in value)
			{
				if (value2 >= item2.UnlockActorCount)
				{
					list.Add(item2.BattleEventTriggerId);
					break;
				}
			}
		}
		return list;
	}

	public static bool _0024bJb(GuildBattleStage p1)
	{
		if (p1 != GuildBattleStage.Battle_1 && p1 != GuildBattleStage.Battle_2 && p1 != GuildBattleStage.Battle_3)
		{
			return p1 == GuildBattleStage.Battle_4;
		}
		return true;
	}

	public static bool _0024BJb(int p1)
	{
		return p1 >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleRaceDistance);
	}

	private static int _0024cJb(IGuildBattleBalanceUnit p1, IGuildBattleBalanceUnit p2)
	{
		if (p1.ReachDestinationTime != p2.ReachDestinationTime)
		{
			if (!(p2.ReachDestinationTime < p1.ReachDestinationTime))
			{
				return -1;
			}
			return 1;
		}
		if (p1.Score != p2.Score)
		{
			return p2.Score - p1.Score;
		}
		if (p1.LastScoreUpdateTime != p2.LastScoreUpdateTime)
		{
			if (!(p2.LastScoreUpdateTime < p1.LastScoreUpdateTime))
			{
				return -1;
			}
			return 1;
		}
		if (p1.GuildId != p2.GuildId)
		{
			if (p2.GuildId >= p1.GuildId)
			{
				return -1;
			}
			return 1;
		}
		return 0;
	}

	private static int _0024CJb(IGuildBattleBalanceUnit p1, IGuildBattleBalanceUnit p2)
	{
		if (p1.ReachDestinationTime != p2.ReachDestinationTime)
		{
			if (!(p2.ReachDestinationTime < p1.ReachDestinationTime))
			{
				return -1;
			}
			return 1;
		}
		if (p1.Distance != p2.Distance)
		{
			return p2.Distance - p1.Distance;
		}
		if (p1.SeasonTotalScore != p2.SeasonTotalScore)
		{
			return p2.SeasonTotalScore - p1.SeasonTotalScore;
		}
		if (p1.LastScoreUpdateTime != p2.LastScoreUpdateTime)
		{
			if (!(p2.LastScoreUpdateTime < p1.LastScoreUpdateTime))
			{
				return -1;
			}
			return 1;
		}
		if (p1.GuildId != p2.GuildId)
		{
			if (p2.GuildId >= p1.GuildId)
			{
				return -1;
			}
			return 1;
		}
		return 0;
	}

	public static void _0024dJb(List<IGuildBattleBalanceUnit> p1)
	{
		p1.Sort((IGuildBattleBalanceUnit p2, IGuildBattleBalanceUnit p3) => _0024cJb(p2, p3));
	}

	public static void _0024DJb(List<IGuildBattleBalanceUnit> p1)
	{
		p1.Sort((IGuildBattleBalanceUnit p2, IGuildBattleBalanceUnit p3) => _0024CJb(p2, p3));
	}

	public static Grid2D _0024eJb(ConfigDataBattleSceneInfo p1, int p2)
	{
		ConfActorPose defendSetupPositionByIndex = p1.GetDefendSetupPositionByIndex(p2);
		if (defendSetupPositionByIndex == null)
		{
			DebugUtility._0024WDb("公会战地图防守位置索引越界 BattleSceneId:" + p1.ID + "index:" + p2);
			return Grid2D.Null;
		}
		return new Grid2D(defendSetupPositionByIndex.X, defendSetupPositionByIndex.Y);
	}

	public static List<PlayerTeamBattleFormationInfo.Item> _0024EJb(GuildBattleAttackBattleInfo p1)
	{
		List<PlayerTeamBattleFormationInfo.Item> list = new List<PlayerTeamBattleFormationInfo.Item>();
		foreach (PlayerTeamBattleFormationInfo.Item actorDetailInfo in p1.FormationInfo.ActorDetailInfos)
		{
			if (!p1.AttackIndexInfo.AttackCharacterKilledSet.Contains(actorDetailInfo.m_charIntanceInfo.m_charId))
			{
				list.Add(actorDetailInfo);
			}
		}
		return list;
	}
}
