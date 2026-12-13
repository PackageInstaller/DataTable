using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class GuildBattleHelper
{
	private static int _0024qIA = 100;

	public static int _0024qIb(GuildBattleGrade _1, int _1)
	{
		return (int)_1 * _0024qIA + _1;
	}

	public static bool _0024QIb(int _1, out GuildBattleGrade _1, out int _1)
	{
		_1 %= _0024qIA;
		_1 = (GuildBattleGrade)(_1 / _0024qIA);
		if (!Enum.IsDefined(typeof(GuildBattleGrade), _1))
		{
			return false;
		}
		ConfigDataGuildBattleGradeInfo guildBattleGradeInfoByGrade = ConfigDataLoader.Instance.GetGuildBattleGradeInfoByGrade(_1);
		if (guildBattleGradeInfoByGrade == null || _1 < 0 || _1 > guildBattleGradeInfoByGrade.StarLimit)
		{
			return false;
		}
		return true;
	}

	public static ConfigDataGuildBattleInfo _0024rIb(DateTime _1)
	{
		foreach (KeyValuePair<int, ConfigDataGuildBattleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGuildBattleInfo())
		{
			ConfigDataGuildBattleInfo value = item.Value;
			if ((_1 > value.StartTime && _1 <= value.FinishTime) || value.StartTime > _1)
			{
				return value;
			}
		}
		return null;
	}

	public static ConfigDataGuildBattleInfo _0024RIb(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataGuildBattleInfo(_1 + 1);
	}

	public static List<int> _0024sIb(List<int> _1)
	{
		List<int> list = new List<int>();
		Dictionary<GuildBattleFetterAttrType, int> dictionary = new Dictionary<GuildBattleFetterAttrType, int>();
		foreach (int item in _1)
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

	public static bool _0024SIb(GuildBattleStage _1)
	{
		if (_1 != GuildBattleStage.Battle_1 && _1 != GuildBattleStage.Battle_2 && _1 != GuildBattleStage.Battle_3)
		{
			return _1 == GuildBattleStage.Battle_4;
		}
		return true;
	}

	public static bool _0024tIb(int _1)
	{
		return _1 >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleRaceDistance);
	}

	private static int _0024TIb(IGuildBattleBalanceUnit _1, IGuildBattleBalanceUnit _1)
	{
		if (_1.ReachDestinationTime != _1.ReachDestinationTime)
		{
			if (!(_1.ReachDestinationTime < _1.ReachDestinationTime))
			{
				return -1;
			}
			return 1;
		}
		if (_1.Score != _1.Score)
		{
			return _1.Score - _1.Score;
		}
		if (_1.LastScoreUpdateTime != _1.LastScoreUpdateTime)
		{
			if (!(_1.LastScoreUpdateTime < _1.LastScoreUpdateTime))
			{
				return -1;
			}
			return 1;
		}
		if (_1.GuildId != _1.GuildId)
		{
			if (_1.GuildId >= _1.GuildId)
			{
				return -1;
			}
			return 1;
		}
		return 0;
	}

	private static int _0024uIb(IGuildBattleBalanceUnit _1, IGuildBattleBalanceUnit _1)
	{
		if (_1.ReachDestinationTime != _1.ReachDestinationTime)
		{
			if (!(_1.ReachDestinationTime < _1.ReachDestinationTime))
			{
				return -1;
			}
			return 1;
		}
		if (_1.Distance != _1.Distance)
		{
			return _1.Distance - _1.Distance;
		}
		if (_1.SeasonTotalScore != _1.SeasonTotalScore)
		{
			return _1.SeasonTotalScore - _1.SeasonTotalScore;
		}
		if (_1.LastScoreUpdateTime != _1.LastScoreUpdateTime)
		{
			if (!(_1.LastScoreUpdateTime < _1.LastScoreUpdateTime))
			{
				return -1;
			}
			return 1;
		}
		if (_1.GuildId != _1.GuildId)
		{
			if (_1.GuildId >= _1.GuildId)
			{
				return -1;
			}
			return 1;
		}
		return 0;
	}

	public static void _0024UIb(List<IGuildBattleBalanceUnit> _1)
	{
		_1.Sort((IGuildBattleBalanceUnit guildBattleBalanceUnit, IGuildBattleBalanceUnit guildBattleBalanceUnit2) => _0024TIb(guildBattleBalanceUnit, guildBattleBalanceUnit2));
	}

	public static void _0024vIb(List<IGuildBattleBalanceUnit> _1)
	{
		_1.Sort((IGuildBattleBalanceUnit guildBattleBalanceUnit, IGuildBattleBalanceUnit guildBattleBalanceUnit2) => _0024uIb(guildBattleBalanceUnit, guildBattleBalanceUnit2));
	}

	public static Grid2D _0024VIb(ConfigDataBattleSceneInfo _1, int _1)
	{
		ConfActorPose defendSetupPositionByIndex = _1.GetDefendSetupPositionByIndex(_1);
		if (defendSetupPositionByIndex == null)
		{
			DebugUtility._0024Pdb("公会战地图防守位置索引越界 BattleSceneId:" + _1.ID + "index:" + _1);
			return Grid2D.Null;
		}
		return new Grid2D(defendSetupPositionByIndex.X, defendSetupPositionByIndex.Y);
	}

	public static List<PlayerTeamBattleFormationInfo.Item> _0024wIb(GuildBattleAttackBattleInfo _1)
	{
		List<PlayerTeamBattleFormationInfo.Item> list = new List<PlayerTeamBattleFormationInfo.Item>();
		foreach (PlayerTeamBattleFormationInfo.Item actorDetailInfo in _1.FormationInfo.ActorDetailInfos)
		{
			if (!_1.AttackIndexInfo.AttackCharacterKilledSet.Contains(actorDetailInfo.m_charIntanceInfo.m_charId))
			{
				list.Add(actorDetailInfo);
			}
		}
		return list;
	}
}
