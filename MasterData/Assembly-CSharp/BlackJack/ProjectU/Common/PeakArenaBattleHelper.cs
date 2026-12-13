using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class PeakArenaBattleHelper
{
	private class MvpCandidate
	{
		public string UserId;

		public int CharId;

		public StatsAggregate Stats;
	}

	private class StatsAggregate
	{
		public int Damage;

		public int Defend;

		public int Heal;

		public int KillNum;

		public int SkinId;

		public int Star;

		public int Level;
	}

	private static Dictionary<PeakArenaCharCategoryType, Dictionary<PeakArenaStaticsQueryType, PACharStatisticSeasonSaveType>> _0024MnA = new Dictionary<PeakArenaCharCategoryType, Dictionary<PeakArenaStaticsQueryType, PACharStatisticSeasonSaveType>>
	{
		{
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_AttackChar,
			new Dictionary<PeakArenaStaticsQueryType, PACharStatisticSeasonSaveType>
			{
				{
					PeakArenaStaticsQueryType.Statistic_BattleTotal,
					PACharStatisticSeasonSaveType.Statistic_Battles
				},
				{
					PeakArenaStaticsQueryType.Statistic_WinTotal,
					PACharStatisticSeasonSaveType.Statistic_Wins
				},
				{
					PeakArenaStaticsQueryType.Statistic_AttackDamageMax,
					PACharStatisticSeasonSaveType.Statistic_Attack
				},
				{
					PeakArenaStaticsQueryType.Statistic_DefendDamageMax,
					PACharStatisticSeasonSaveType.Statistic_Defend
				},
				{
					PeakArenaStaticsQueryType.Statistic_HpMax,
					PACharStatisticSeasonSaveType.Statistic_Hp
				},
				{
					PeakArenaStaticsQueryType.Statistic_KillMax,
					PACharStatisticSeasonSaveType.Statistic_P1
				},
				{
					PeakArenaStaticsQueryType.Statistic_KillTotal,
					PACharStatisticSeasonSaveType.Statistic_P2
				}
			}
		},
		{
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_DefendChar,
			new Dictionary<PeakArenaStaticsQueryType, PACharStatisticSeasonSaveType>
			{
				{
					PeakArenaStaticsQueryType.Statistic_BattleTotal,
					PACharStatisticSeasonSaveType.Statistic_Battles
				},
				{
					PeakArenaStaticsQueryType.Statistic_WinTotal,
					PACharStatisticSeasonSaveType.Statistic_Wins
				},
				{
					PeakArenaStaticsQueryType.Statistic_AttackDamageMax,
					PACharStatisticSeasonSaveType.Statistic_Attack
				},
				{
					PeakArenaStaticsQueryType.Statistic_DefendDamageMax,
					PACharStatisticSeasonSaveType.Statistic_Defend
				},
				{
					PeakArenaStaticsQueryType.Statistic_HpMax,
					PACharStatisticSeasonSaveType.Statistic_Hp
				},
				{
					PeakArenaStaticsQueryType.Statistic_DefendMax,
					PACharStatisticSeasonSaveType.Statistic_P1
				},
				{
					PeakArenaStaticsQueryType.Statistic_DefendTotal,
					PACharStatisticSeasonSaveType.Statistic_P2
				}
			}
		},
		{
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_HpChar,
			new Dictionary<PeakArenaStaticsQueryType, PACharStatisticSeasonSaveType>
			{
				{
					PeakArenaStaticsQueryType.Statistic_BattleTotal,
					PACharStatisticSeasonSaveType.Statistic_Battles
				},
				{
					PeakArenaStaticsQueryType.Statistic_WinTotal,
					PACharStatisticSeasonSaveType.Statistic_Wins
				},
				{
					PeakArenaStaticsQueryType.Statistic_AttackDamageMax,
					PACharStatisticSeasonSaveType.Statistic_Attack
				},
				{
					PeakArenaStaticsQueryType.Statistic_DefendDamageMax,
					PACharStatisticSeasonSaveType.Statistic_Defend
				},
				{
					PeakArenaStaticsQueryType.Statistic_HpMax,
					PACharStatisticSeasonSaveType.Statistic_Hp
				},
				{
					PeakArenaStaticsQueryType.Statistic_HealMax,
					PACharStatisticSeasonSaveType.Statistic_P1
				},
				{
					PeakArenaStaticsQueryType.Statistic_HealTotal,
					PACharStatisticSeasonSaveType.Statistic_P2
				}
			}
		},
		{
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_WarriorChar,
			new Dictionary<PeakArenaStaticsQueryType, PACharStatisticSeasonSaveType>
			{
				{
					PeakArenaStaticsQueryType.Statistic_BattleTotal,
					PACharStatisticSeasonSaveType.Statistic_Battles
				},
				{
					PeakArenaStaticsQueryType.Statistic_WinTotal,
					PACharStatisticSeasonSaveType.Statistic_Wins
				},
				{
					PeakArenaStaticsQueryType.Statistic_AttackDamageMax,
					PACharStatisticSeasonSaveType.Statistic_Attack
				},
				{
					PeakArenaStaticsQueryType.Statistic_DefendDamageMax,
					PACharStatisticSeasonSaveType.Statistic_Defend
				},
				{
					PeakArenaStaticsQueryType.Statistic_HpMax,
					PACharStatisticSeasonSaveType.Statistic_Hp
				},
				{
					PeakArenaStaticsQueryType.Statistic_KillMax,
					PACharStatisticSeasonSaveType.Statistic_P1
				},
				{
					PeakArenaStaticsQueryType.Statistic_KillTotal,
					PACharStatisticSeasonSaveType.Statistic_P2
				}
			}
		}
	};

	private static Dictionary<PeakArenaCharCategoryType, Dictionary<PeakArenaCharEliteTaskType, PACharStatisticTotalSaveType>> _0024nnA = new Dictionary<PeakArenaCharCategoryType, Dictionary<PeakArenaCharEliteTaskType, PACharStatisticTotalSaveType>>
	{
		{
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_AttackChar,
			new Dictionary<PeakArenaCharEliteTaskType, PACharStatisticTotalSaveType>
			{
				{
					PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_BattleNum,
					PACharStatisticTotalSaveType.Statistic_Battles
				},
				{
					PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_BattleWinNum,
					PACharStatisticTotalSaveType.Statistic_Wins
				},
				{
					PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_TotalKillNum,
					PACharStatisticTotalSaveType.Statistic_P1
				}
			}
		},
		{
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_DefendChar,
			new Dictionary<PeakArenaCharEliteTaskType, PACharStatisticTotalSaveType>
			{
				{
					PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_BattleNum,
					PACharStatisticTotalSaveType.Statistic_Battles
				},
				{
					PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_BattleWinNum,
					PACharStatisticTotalSaveType.Statistic_Wins
				},
				{
					PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_TotalDefendNum,
					PACharStatisticTotalSaveType.Statistic_P1
				}
			}
		},
		{
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_HpChar,
			new Dictionary<PeakArenaCharEliteTaskType, PACharStatisticTotalSaveType>
			{
				{
					PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_BattleNum,
					PACharStatisticTotalSaveType.Statistic_Battles
				},
				{
					PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_BattleWinNum,
					PACharStatisticTotalSaveType.Statistic_Wins
				},
				{
					PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_TotalHealNum,
					PACharStatisticTotalSaveType.Statistic_P1
				}
			}
		},
		{
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_WarriorChar,
			new Dictionary<PeakArenaCharEliteTaskType, PACharStatisticTotalSaveType>
			{
				{
					PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_BattleNum,
					PACharStatisticTotalSaveType.Statistic_Battles
				},
				{
					PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_BattleWinNum,
					PACharStatisticTotalSaveType.Statistic_Wins
				},
				{
					PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_TotalKillNum,
					PACharStatisticTotalSaveType.Statistic_P1
				}
			}
		}
	};

	public static PeakArenaBattleDataInfo _0024bkb(int _1, string _1, int _1, bool _1, bool _1, int _1, BattleStatisticsInfo _1, ulong _1)
	{
		if (_1 <= 0)
		{
			DebugUtility._0024rdb("GetDataFromStatistic seaonId:{0} reportId:{1}", _1, _1);
			return null;
		}
		PeakArenaBattleDataInfo peakArenaBattleDataInfo = new PeakArenaBattleDataInfo();
		peakArenaBattleDataInfo.SeasonId = _1;
		peakArenaBattleDataInfo.IsWin = _1;
		peakArenaBattleDataInfo.IsPlayOff = _1;
		peakArenaBattleDataInfo.OldGrade = _1;
		peakArenaBattleDataInfo.MapId = _1;
		peakArenaBattleDataInfo.ReportId = _1;
		if (_1 != null)
		{
			PlayerBattleStatistics playerBattleStatistics = _1._0024Ueb(_1);
			if (playerBattleStatistics != null && playerBattleStatistics.ChacterBattleStatisticsInfos != null)
			{
				foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in playerBattleStatistics.ChacterBattleStatisticsInfos)
				{
					if (!chacterBattleStatisticsInfo._0024tEb())
					{
						int aliveChars = peakArenaBattleDataInfo.AliveChars + 1;
						peakArenaBattleDataInfo.AliveChars = aliveChars;
					}
					PeakArenaCharCategoryType peakArenaCharCategory = ConfigDataLoader.Instance.GetPeakArenaCharCategory(chacterBattleStatisticsInfo.CharId);
					if (peakArenaCharCategory != PeakArenaCharCategoryType.PeakArenaCharCategoryType_None)
					{
						Dictionary<PeakArenaBattleCharStatisticType, int> item = _0024fkb(peakArenaCharCategory, chacterBattleStatisticsInfo);
						peakArenaBattleDataInfo.CharDatas.Add(item);
					}
				}
			}
			peakArenaBattleDataInfo.TurnRound = _1.BattleTurnCount;
		}
		else
		{
			peakArenaBattleDataInfo.TurnRound = 0;
		}
		return peakArenaBattleDataInfo;
	}

	private static Dictionary<int, StatsAggregate> _0024Bkb(BattleStatisticsInfo _1, string _1)
	{
		Dictionary<int, StatsAggregate> dictionary = new Dictionary<int, StatsAggregate>();
		if (_1 == null || string.IsNullOrEmpty(_1))
		{
			return dictionary;
		}
		PlayerBattleStatistics playerBattleStatistics = _1._0024Ueb(_1);
		if (playerBattleStatistics == null || playerBattleStatistics.ChacterBattleStatisticsInfos == null)
		{
			return dictionary;
		}
		Dictionary<int, CharacterBattleStatistics> dictionary2 = new Dictionary<int, CharacterBattleStatistics>();
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in playerBattleStatistics.ChacterBattleStatisticsInfos)
		{
			if (chacterBattleStatisticsInfo.MasterCharId == 0 && !dictionary2.ContainsKey(chacterBattleStatisticsInfo.CharId))
			{
				dictionary2.Add(chacterBattleStatisticsInfo.CharId, chacterBattleStatisticsInfo);
			}
		}
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo2 in playerBattleStatistics.ChacterBattleStatisticsInfos)
		{
			int key = ((chacterBattleStatisticsInfo2.MasterCharId > 0) ? chacterBattleStatisticsInfo2.MasterCharId : chacterBattleStatisticsInfo2.CharId);
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = new StatsAggregate();
				dictionary.set_Item(key, value);
			}
			value.Damage += chacterBattleStatisticsInfo2.Damage;
			value.Defend += chacterBattleStatisticsInfo2.BeDamaged;
			value.Heal += chacterBattleStatisticsInfo2.Heal;
			value.KillNum += chacterBattleStatisticsInfo2.KillCharacterEnemies;
			CharacterBattleStatistics value2 = null;
			if (chacterBattleStatisticsInfo2.MasterCharId > 0)
			{
				dictionary2.TryGetValue(chacterBattleStatisticsInfo2.MasterCharId, out value2);
			}
			if (value2 == null)
			{
				value2 = chacterBattleStatisticsInfo2;
			}
			value.SkinId = value2.SkinId;
			value.Star = value2.Star;
			value.Level = value2.Level;
		}
		return dictionary;
	}

	public static void _0024ckb(PeakArenaBattleDataInfo _1, BattleStatisticsInfo _1, string _1)
	{
		if (_1 == null || _1 == null || _1.IsPlayOff || string.IsNullOrEmpty(_1))
		{
			return;
		}
		List<MvpCandidate> list = new List<MvpCandidate>();
		foreach (KeyValuePair<string, PlayerBattleStatistics> playerStatisticsInfo in _1.PlayerStatisticsInfos)
		{
			foreach (KeyValuePair<int, StatsAggregate> item in _0024Bkb(_1, playerStatisticsInfo.Key))
			{
				list.Add(new MvpCandidate
				{
					UserId = playerStatisticsInfo.Key,
					CharId = item.Key,
					Stats = item.Value
				});
			}
		}
		if (list.Count == 0)
		{
			DebugUtility._0024Qdb("[CalcMvpInfo] allEntries为空，无法计算MVP");
			return;
		}
		DebugUtility._0024qdb("[CalcMvpInfo] ========== MVP计算开始 ==========");
		DebugUtility._0024qdb("[CalcMvpInfo] 胜利方UserId={0}, 候选角色总数={1}", _1, list.Count);
		int num = 0;
		int num2 = 0;
		List<MvpCandidate> list2 = new List<MvpCandidate>();
		foreach (MvpCandidate item2 in list)
		{
			DebugUtility._0024qdb("[CalcMvpInfo] 候选角色 UserId={0}, CharId={1}, Damage={2}, Defend={3}, Heal={4}, KillNum={5}, Star={6}", item2.UserId, item2.CharId, item2.Stats.Damage, item2.Stats.Defend, item2.Stats.Heal, item2.Stats.KillNum, item2.Stats.Star);
			if (item2.UserId == _1)
			{
				list2.Add(item2);
				num += item2.Stats.Damage;
				num2 += item2.Stats.Defend;
			}
		}
		if (list2.Count == 0)
		{
			DebugUtility._0024Qdb("[CalcMvpInfo] 胜利方没有候选角色，无法计算MVP");
			return;
		}
		DebugUtility._0024qdb("[CalcMvpInfo] 胜利方总计 totalDamage={0}, totalDefend={1}", num, num2);
		if (num == 0 && num2 == 0)
		{
			DebugUtility._0024Qdb("[CalcMvpInfo] 胜利方totalDamage和totalDefend均为0，无法计算MVP");
			return;
		}
		string text = null;
		int num3 = 0;
		PeakArenaMvpType peakArenaMvpType = PeakArenaMvpType.DamageMvp;
		double num4 = -1.0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int mvpSkinId = 0;
		int num8 = 0;
		DebugUtility._0024qdb("[CalcMvpInfo] ------ 开始遍历胜利方角色 ------");
		foreach (MvpCandidate item3 in list2)
		{
			int damage = item3.Stats.Damage;
			int defend = item3.Stats.Defend;
			int killNum = item3.Stats.KillNum;
			double num9 = ((num > 0) ? ((double)damage / (double)num * 100.0 + (double)(killNum * 10)) : ((double)(killNum * 10)));
			double num10 = ((num2 > 0) ? ((double)defend / (double)num2 * 100.0 + (double)(killNum * 10)) : ((double)(killNum * 10)));
			int num11 = ((num > 0) ? ((int)Math.Ceiling((double)damage / (double)num * 100.0)) : 0);
			int num12 = ((num2 > 0) ? ((int)Math.Ceiling((double)defend / (double)num2 * 100.0)) : 0);
			DebugUtility._0024qdb("[CalcMvpInfo] [评估] UserId={0}, CharId={1}, Damage={2}, Defend={3}, KillNum={4}, damageRatio={5}%, defendRatio={6}%, damageScore={7:F4}, defendScore={8:F4}, 当前bestScore={9:F4}, 当前bestType={10}", item3.UserId, item3.CharId, damage, defend, killNum, num11, num12, num9, num10, num4, peakArenaMvpType);
			if (num9 > 0.0 && num9 >= num10 && num9 >= num4)
			{
				DebugUtility._0024qdb("[CalcMvpInfo] [命中DamageMvp] CharId={0}, damageScore={1:F4} >= defendScore={2:F4}, damageScore={1:F4} > 旧bestScore={3:F4}, 更新为DamageMvp", item3.CharId, num9, num10, num4);
				num4 = num9;
				peakArenaMvpType = PeakArenaMvpType.DamageMvp;
				text = item3.UserId;
				num3 = item3.CharId;
				num5 = damage;
				num6 = defend;
				num7 = killNum;
				mvpSkinId = item3.Stats.SkinId;
				num8 = item3.Stats.Star;
			}
			else if (num10 > 0.0 && num10 > num9 && num10 > num4)
			{
				DebugUtility._0024qdb("[CalcMvpInfo] [命中DefendMvp] CharId={0}, defendScore={1:F4} > damageScore={2:F4}, defendScore={1:F4} > 旧bestScore={3:F4}, 更新为DefendMvp", item3.CharId, num10, num9, num4);
				num4 = num10;
				peakArenaMvpType = PeakArenaMvpType.DefendMvp;
				text = item3.UserId;
				num3 = item3.CharId;
				num5 = damage;
				num6 = defend;
				num7 = killNum;
				mvpSkinId = item3.Stats.SkinId;
				num8 = item3.Stats.Star;
			}
			else
			{
				DebugUtility._0024qdb("[CalcMvpInfo] [未命中] CharId={0}, damageScore={1:F4}, defendScore={2:F4}, bestScore={3:F4}, 条件不满足: damageScore>=defendScore={4}, defendScore>damageScore={5}, damageScore>bestScore={6}, defendScore>bestScore={7}", item3.CharId, num9, num10, num4, num9 >= num10, num10 > num9, num9 > num4, num10 > num4);
			}
		}
		DebugUtility._0024qdb("[CalcMvpInfo] ------ 遍历结束 ------");
		if (num3 == 0)
		{
			DebugUtility._0024Qdb("[CalcMvpInfo] 未找到有效MVP角色");
			return;
		}
		int num13 = ((num > 0) ? ((int)Math.Ceiling((double)num5 / (double)num * 100.0)) : 0);
		int num14 = ((num2 > 0) ? ((int)Math.Ceiling((double)num6 / (double)num2 * 100.0)) : 0);
		DebugUtility._0024qdb("[CalcMvpInfo] ========== MVP最终结果 ==========");
		DebugUtility._0024qdb("[CalcMvpInfo] UserId={0}, CharId={1}, MvpType={2}, bestScore={3:F4}, DamageRatio={4}%, DefendRatio={5}%, KillNum={6}, Star={7}", text, num3, peakArenaMvpType, num4, num13, num14, num7, num8);
		_1.MvpInfo = new PeakArenaMvpInfo
		{
			UserId = text,
			MvpCharId = num3,
			MvpSkinId = mvpSkinId,
			MvpType = peakArenaMvpType,
			MvpScore = (int)Math.Ceiling(num4),
			DamageRatio = num13,
			DefendRatio = num14,
			KillNum = num7,
			KilledCharIds = new List<int>(),
			Star = num8,
			AchievementIds = new List<int>()
		};
	}

	public static void _0024Ckb(PeakArenaBattleDataInfo _1, BattleStatisticsInfo _1)
	{
		if (_1 == null || _1.MvpInfo == null || _1 == null)
		{
			return;
		}
		int mvpCharId = _1.MvpInfo.MvpCharId;
		string userId = _1.MvpInfo.UserId;
		foreach (KeyValuePair<string, PlayerBattleStatistics> playerStatisticsInfo in _1.PlayerStatisticsInfos)
		{
			if (playerStatisticsInfo.Key == userId)
			{
				continue;
			}
			PlayerBattleStatistics value = playerStatisticsInfo.Value;
			if (value == null || value.ChacterBattleStatisticsInfos == null)
			{
				continue;
			}
			foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value.ChacterBattleStatisticsInfos)
			{
				if (chacterBattleStatisticsInfo.MasterCharId <= 0 && chacterBattleStatisticsInfo.KillerId == mvpCharId)
				{
					_1.MvpInfo.KilledCharIds.Add(chacterBattleStatisticsInfo.CharId);
				}
			}
		}
	}

	public static void _0024dkb(PeakArenaBattleDataInfo _1, PeakArenaPlayerSimpleInfo _1, PeakArenaPlayerSimpleInfo _1)
	{
		if (_1 == null || _1.MvpInfo == null)
		{
			return;
		}
		string userId = _1.MvpInfo.UserId;
		PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo = null;
		if (_1 != null && _1.UserId == userId)
		{
			peakArenaPlayerSimpleInfo = _1;
		}
		else if (_1 != null && _1.UserId == userId)
		{
			peakArenaPlayerSimpleInfo = _1;
		}
		if (peakArenaPlayerSimpleInfo != null)
		{
			_1.MvpInfo.UserName = peakArenaPlayerSimpleInfo.Name;
			_1.MvpInfo.HeadIcon = peakArenaPlayerSimpleInfo.HeadIcon;
			_1.MvpInfo.Level = peakArenaPlayerSimpleInfo.Level;
			_1.MvpInfo.Nameplate = peakArenaPlayerSimpleInfo.EquipTitle;
			if (peakArenaPlayerSimpleInfo.AchieveTagIds != null)
			{
				_1.MvpInfo.AchievementIds.AddRange(peakArenaPlayerSimpleInfo.AchieveTagIds);
			}
		}
	}

	public static void _0024Dkb(PeakArenaBattleDataInfo _1, BattleStatisticsInfo _1, string _1)
	{
		if (_1 == null || _1 == null || string.IsNullOrEmpty(_1) || _1.IsPlayOff)
		{
			return;
		}
		_1.TeamCharInfos.Clear();
		Dictionary<int, StatsAggregate> dictionary = _0024Bkb(_1, _1);
		if (dictionary.Count == 0)
		{
			return;
		}
		int num = ((_1.MvpInfo != null) ? _1.MvpInfo.MvpCharId : 0);
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		foreach (KeyValuePair<int, StatsAggregate> item in dictionary)
		{
			int key = item.Key;
			StatsAggregate value = item.Value;
			if (value.Damage > num5)
			{
				num5 = value.Damage;
				num2 = key;
			}
			if (value.Defend > num6)
			{
				num6 = value.Defend;
				num3 = key;
			}
			if (value.Heal > num7)
			{
				num7 = value.Heal;
				num4 = key;
			}
		}
		foreach (KeyValuePair<int, StatsAggregate> item2 in dictionary)
		{
			int key2 = item2.Key;
			StatsAggregate value2 = item2.Value;
			PeakArenaSpecialTag specialTag = PeakArenaSpecialTag.None;
			if (key2 == num && _1.MvpInfo.UserId == _1)
			{
				specialTag = PeakArenaSpecialTag.MVP;
			}
			else if (key2 == num2)
			{
				specialTag = PeakArenaSpecialTag.TopDamage;
			}
			else if (key2 == num3)
			{
				specialTag = PeakArenaSpecialTag.TopDefend;
			}
			else if (key2 == num4)
			{
				specialTag = PeakArenaSpecialTag.TopHeal;
			}
			_1.TeamCharInfos.Add(new PeakArenaTeamCharInfo
			{
				CharId = key2,
				SkinId = value2.SkinId,
				KillNum = value2.KillNum,
				SpecialTag = specialTag
			});
		}
	}

	public static void _0024ekb(PeakArenaBattleDataInfo _1, BattleStatisticsInfo _1, PeakArenaPlayerSimpleInfo _1, PeakArenaPlayerSimpleInfo _1)
	{
		if (_1 != null && _1 != null && !_1.IsPlayOff)
		{
			_1.SideDetailInfos.Clear();
			if (_1 != null && !string.IsNullOrEmpty(_1.UserId))
			{
				_1.SideDetailInfos.Add(_0024Ekb(_1, _1));
			}
			if (_1 != null && !string.IsNullOrEmpty(_1.UserId))
			{
				_1.SideDetailInfos.Add(_0024Ekb(_1, _1));
			}
		}
	}

	private static PeakArenaSideDetailInfo _0024Ekb(BattleStatisticsInfo _1, PeakArenaPlayerSimpleInfo _1)
	{
		PeakArenaSideDetailInfo peakArenaSideDetailInfo = new PeakArenaSideDetailInfo
		{
			UserId = _1.UserId,
			UserName = _1.Name,
			HeadIcon = _1.HeadIcon,
			Level = _1.Level,
			Nameplate = _1.EquipTitle
		};
		foreach (KeyValuePair<int, StatsAggregate> item in _0024Bkb(_1, _1.UserId))
		{
			StatsAggregate value = item.Value;
			peakArenaSideDetailInfo.CharInfos.Add(new PeakArenaSideCharInfo
			{
				CharId = item.Key,
				SkinId = value.SkinId,
				Level = value.Level,
				Star = value.Star,
				Damage = value.Damage,
				Heal = value.Heal,
				DefendDamage = value.Defend,
				KillNum = value.KillNum
			});
		}
		return peakArenaSideDetailInfo;
	}

	private static Dictionary<PeakArenaBattleCharStatisticType, int> _0024fkb(PeakArenaCharCategoryType _1, CharacterBattleStatistics _1)
	{
		Dictionary<PeakArenaBattleCharStatisticType, int> dictionary = new Dictionary<PeakArenaBattleCharStatisticType, int>();
		dictionary.set_Item(PeakArenaBattleCharStatisticType.CharId, _1.CharId);
		dictionary.set_Item(PeakArenaBattleCharStatisticType.Category, (int)_1);
		dictionary.set_Item(PeakArenaBattleCharStatisticType.AttackDamage, _1.Damage);
		dictionary.set_Item(PeakArenaBattleCharStatisticType.DefendDamage, _1.BeDamaged);
		dictionary.set_Item(PeakArenaBattleCharStatisticType.Hp, _1.Heal);
		switch (_1)
		{
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_AttackChar:
			dictionary.set_Item(PeakArenaBattleCharStatisticType.KillNum, _1.KillEnemies);
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_DefendChar:
			dictionary.set_Item(PeakArenaBattleCharStatisticType.DefendNum, _1.Guard);
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_HpChar:
			dictionary.set_Item(PeakArenaBattleCharStatisticType.HealNum, _1.HealNum);
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_WarriorChar:
			dictionary.set_Item(PeakArenaBattleCharStatisticType.KillNum, _1.KillEnemies);
			break;
		}
		dictionary.set_Item(PeakArenaBattleCharStatisticType.KillOneRound, _1._0024TEb());
		return dictionary;
	}

	public static void _0024Fkb(PeakArenaCharCategoryType _1, PeakArenaStaticsQueryType _1, int _1, Dictionary<PACharStatisticSeasonSaveType, int> _1)
	{
		if (_0024MnA.get_Item(_1).TryGetValue(_1, out var value))
		{
			int value2 = 0;
			if (!_1.TryGetValue(value, out value2))
			{
				value2 = 0;
			}
			if (_1 > value2)
			{
				_1.set_Item(value, _1);
			}
		}
	}

	public static void _0024gkb(PeakArenaCharCategoryType _1, PeakArenaStaticsQueryType _1, int _1, Dictionary<PACharStatisticSeasonSaveType, int> _1)
	{
		if (_0024MnA.get_Item(_1).TryGetValue(_1, out var value))
		{
			int value2 = 0;
			if (!_1.TryGetValue(value, out value2))
			{
				value2 = 0;
			}
			_1.set_Item(value, _1 + value2);
		}
	}

	public static int _0024Gkb(PeakArenaCharCategoryType _1, PeakArenaStaticsQueryType _1, Dictionary<PACharStatisticSeasonSaveType, int> _1)
	{
		if (!_0024MnA.ContainsKey(_1))
		{
			return 0;
		}
		if (!_0024MnA.get_Item(_1).TryGetValue(_1, out var value))
		{
			return 0;
		}
		int value2 = 0;
		if (!_1.TryGetValue(value, out value2))
		{
			value2 = 0;
		}
		return value2;
	}

	public static void _0024hkb(PeakArenaCharCategoryType _1, PeakArenaCharEliteTaskType _1, int _1, Dictionary<PACharStatisticTotalSaveType, int> _1)
	{
		if (_0024nnA.get_Item(_1).TryGetValue(_1, out var value))
		{
			int value2 = 0;
			if (!_1.TryGetValue(value, out value2))
			{
				value2 = 0;
			}
			_1.set_Item(value, _1 + value2);
		}
	}

	public static int _0024Hkb(PeakArenaCharCategoryType _1, PeakArenaCharEliteTaskType _1, Dictionary<PACharStatisticTotalSaveType, int> _1)
	{
		if (!_0024nnA.get_Item(_1).TryGetValue(_1, out var value))
		{
			return 0;
		}
		int value2 = 0;
		if (!_1.TryGetValue(value, out value2))
		{
			value2 = 0;
		}
		return value2;
	}
}
