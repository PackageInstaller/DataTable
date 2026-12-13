using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class GuildBattleUtil
{
	public const int GradeSettleRedPointIndex = 100;

	public const int DistanceItemId = 402011900;

	private static ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static bool IsGuildBattleOpen(bool _1 = false)
	{
		if (!PlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_GuildBattle, out var _) && _1)
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_GuildBattle);
		}
		UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_GuildBattle, _1);
		return true;
	}

	public static string GetSweepCoinIconPath()
	{
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_GuildBattleSweepShowItem);
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(num).ItemIcon;
	}

	public static ConfigDataItemInfo GetSweepCoinIconItemCnf()
	{
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_GuildBattleSweepShowItem);
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
	}

	public static int GetDeployBattleSceneId()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDeployBattleSceneId);
	}

	public static bool CanManageDefendSetting()
	{
		GuildMemberInfo guildMemberInfo = PlayerContext.GamePlayer._0024HSd()._0024Jxc(PlayerContext.GamePlayer._0024PeD());
		if (guildMemberInfo == null)
		{
			return false;
		}
		if (!CanEditDefFormation())
		{
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			return false;
		}
		return true;
	}

	public static bool CanEditDefFormation()
	{
		return PlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo().SeasonInfo.Stage == GuildBattleStage.Deploy;
	}

	public static bool IsInBattleStage()
	{
		GuildBattleStage stage = PlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo().SeasonInfo.Stage;
		if (stage >= GuildBattleStage.Battle_1)
		{
			return stage < GuildBattleStage.Balance;
		}
		return false;
	}

	public static List<GuildBattleDefFormationSimpleInfo> GetDefFormationInfo(ulong _1 = 0uL)
	{
		GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = PlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo();
		if (_1 == 0L)
		{
			return guildBattleEntityDynamicInfo.FormationInfo.ClientFormationList;
		}
		GuildBattleEntityGroupInfo.EntitySummary guildBattleEntitySummaryInfo = GetGuildBattleEntitySummaryInfo(_1);
		if (guildBattleEntitySummaryInfo == null)
		{
			return guildBattleEntityDynamicInfo.FormationInfo.ClientFormationList;
		}
		return guildBattleEntitySummaryInfo.FormationList;
	}

	public static GuildBattleAttackIndexInfo GetGuildBattleAttackIndexInfo(ulong _1 = 0uL)
	{
		GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = PlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo();
		if (_1 == 0L)
		{
			return guildBattleEntityDynamicInfo.AttackInfo.AttackIndexInfo;
		}
		GuildBattleEntityGroupInfo.EntitySummary guildBattleEntitySummaryInfo = GetGuildBattleEntitySummaryInfo(_1);
		if (guildBattleEntitySummaryInfo == null)
		{
			return guildBattleEntityDynamicInfo.AttackInfo.AttackIndexInfo;
		}
		return guildBattleEntitySummaryInfo.AttackIndexInfo;
	}

	public static GuildBattleEntityGroupInfo.EntitySummary GetGuildBattleEntitySummaryInfo(ulong _1)
	{
		foreach (GuildBattleEntityGroupInfo.EntitySummary clientEntity in PlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList)
		{
			if (clientEntity.GuildInfo.GuildId == _1)
			{
				return clientEntity;
			}
		}
		return null;
	}

	public static bool IsDefIndexLock(int _1, int _1)
	{
		List<GuildBattleDefFormationSimpleInfo> defFormationInfo = GetDefFormationInfo(0uL);
		for (int i = 0; i < _1; i++)
		{
			if (defFormationInfo.get_Item(0) != null && _1 >= _1)
			{
				return false;
			}
		}
		return true;
	}

	public static int GetGuildTalentEffectValue(GuildTalentTreeEffectType _1)
	{
		return PlayerContext.GamePlayer._0024HSd()._0024exc(_1);
	}

	public static List<ItemInfo> GetRewardItemList(int _1)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(_1);
		ConfigDataDropRewardInfo configDataDropRewardInfo = ((configDataDropGroupInfo == null || configDataDropGroupInfo.ConstantDropIds.Count <= 0) ? null : ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0)));
		if (configDataDropRewardInfo != null)
		{
			return configDataDropRewardInfo.DropRewards;
		}
		return new List<ItemInfo>();
	}

	public static DateTime GetStageStartTime(GuildBattleStage _1)
	{
		ConfigDataGuildBattleInfo configDataGuildBattleInfo = GuildBattleHelper._0024rIb(PlayerContext.GetCurrServerTime());
		if (configDataGuildBattleInfo == null)
		{
			return DateTime.MinValue;
		}
		return _1 switch
		{
			GuildBattleStage.Start => configDataGuildBattleInfo.StartTime, 
			GuildBattleStage.Match => configDataGuildBattleInfo.MatchStartTime, 
			GuildBattleStage.Deploy => configDataGuildBattleInfo.DeployStartTime, 
			GuildBattleStage.DeployFinish => configDataGuildBattleInfo.DeployFinishTime, 
			GuildBattleStage.Battle_1 => configDataGuildBattleInfo.Battle1StartTime, 
			GuildBattleStage.Battle_2 => configDataGuildBattleInfo.Battle2StartTime, 
			GuildBattleStage.Battle_3 => configDataGuildBattleInfo.Battle3StartTime, 
			GuildBattleStage.Battle_4 => configDataGuildBattleInfo.Battle4StartTime, 
			GuildBattleStage.Balance => configDataGuildBattleInfo.BalanceStartTime, 
			GuildBattleStage.Finish => configDataGuildBattleInfo.FinishTime, 
			_ => DateTime.MinValue, 
		};
	}

	public static string GetGradeIconResPath(GuildBattleGrade _1)
	{
		ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)_1);
		if (configDataGuildBattleGradeInfo == null)
		{
			return string.Empty;
		}
		return configDataGuildBattleGradeInfo.ResPath;
	}

	public static TimeSpan GetLeftTimeToTargetState(GuildBattleStage _1)
	{
		if (GuildBattleMainUIUtil.GetStage() >= _1)
		{
			return TimeSpan.MinValue;
		}
		return GetStageStartTime(_1) - PlayerContext.GetCurrServerTime();
	}

	public static int GetGradeMaxStarCount(GuildBattleGrade _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)_1)?.StarLimit ?? 0;
	}

	public static void GetStageInfo(GuildBattleStage _1, out string _1, out TimeSpan _1, out bool _1, out float _1)
	{
		switch (_1)
		{
		case GuildBattleStage.Start:
		case GuildBattleStage.Match:
		case GuildBattleStage.Deploy:
		case GuildBattleStage.DeployFinish:
			_1 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_DefendSettingStage);
			_1 = true;
			_1 = GetLeftTimeToTargetState(GuildBattleStage.Battle_1);
			_1 = 0f;
			break;
		case GuildBattleStage.Battle_1:
			_1 = GetBattleStageName(1);
			_1 = true;
			_1 = GetLeftTimeToTargetState(GuildBattleStage.Battle_2);
			_1 = 0.25f;
			break;
		case GuildBattleStage.Battle_2:
			_1 = GetBattleStageName(2);
			_1 = true;
			_1 = GetLeftTimeToTargetState(GuildBattleStage.Battle_3);
			_1 = 0.5f;
			break;
		case GuildBattleStage.Battle_3:
			_1 = GetBattleStageName(3);
			_1 = true;
			_1 = GetLeftTimeToTargetState(GuildBattleStage.Battle_4);
			_1 = 0.75f;
			break;
		case GuildBattleStage.Battle_4:
			_1 = GetBattleStageName(4);
			_1 = true;
			_1 = GetLeftTimeToTargetState(GuildBattleStage.Balance);
			_1 = 1f;
			break;
		default:
			_1 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleStageEndTip);
			_1 = false;
			_1 = TimeSpan.MinValue;
			_1 = 1f;
			break;
		}
	}

	private static string GetBattleStageName(int _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ConfigDataUtils._0024KGb(StringTableId.StringTableId_BattleStage));
		stringBuilder.Append("·");
		stringBuilder.Append(UIUtility.GetSingleChineseNumber(_1));
		return stringBuilder.ToString();
	}

	public static List<int> GetFetterIdList(List<int> _1)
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
		foreach (KeyValuePair<int, ConfigDataGuildBattleFetterInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataGuildBattleFetterInfo())
		{
			ConfigDataGuildBattleFetterInfo value = item2.Value;
			if (dictionary.TryGetValue(value.FetterAttrType, out var value2) && value2 >= value.UnlockActorCount)
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	public static int GetLeftDefCount(ulong _1)
	{
		int attackIdx = GetGuildBattleAttackIndexInfo(_1).AttackIdx;
		return GetDefFormationInfo(_1).Count - attackIdx;
	}

	public static List<GuildBattleEntityGroupInfo.EntitySummary> GetGuildBattleRankList(bool _1 = false)
	{
		List<IGuildBattleBalanceUnit> list = new List<IGuildBattleBalanceUnit>();
		foreach (GuildBattleEntityGroupInfo.EntitySummary clientEntity in PlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList)
		{
			list.Add(clientEntity);
		}
		GuildBattleEntityGroupInfo.EntitySummary entitySummary = new GuildBattleEntityGroupInfo.EntitySummary();
		GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = PlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityStaticInfo();
		GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = PlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo();
		entitySummary.GuildInfo = guildBattleEntityStaticInfo.BasicInfo.GuildInfo;
		entitySummary.GradeScore = guildBattleEntityStaticInfo.BasicInfo.GradeScore;
		entitySummary.Score = guildBattleEntityDynamicInfo.ScoreInfo.Score;
		entitySummary.Distance = guildBattleEntityDynamicInfo.ScoreInfo.Distance;
		entitySummary.LastScoreUpdateTime = guildBattleEntityDynamicInfo.ScoreInfo.LastScoreUpdateTime;
		entitySummary.ReachDestinationTime = guildBattleEntityDynamicInfo.ScoreInfo.ReachDestinationTime;
		entitySummary.SeasonTotalScore = guildBattleEntityDynamicInfo.ScoreInfo.SeasonTotalScore;
		list.Add(entitySummary);
		if (_1)
		{
			GuildBattleHelper._0024vIb(list);
		}
		else
		{
			GuildBattleHelper._0024UIb(list);
		}
		List<GuildBattleEntityGroupInfo.EntitySummary> list2 = new List<GuildBattleEntityGroupInfo.EntitySummary>();
		foreach (IGuildBattleBalanceUnit item in list)
		{
			list2.Add(item as GuildBattleEntityGroupInfo.EntitySummary);
		}
		return list2;
	}

	public static List<int> GetGradeRankRewardDropGroupIdList(GuildBattleGrade _1)
	{
		int num = (int)(_1 - 1);
		List<int> list = new List<int>();
		List<ConfigDataGuildBattleBalanceInfo> list2 = new List<ConfigDataGuildBattleBalanceInfo>(ConfigDataLoader.Instance.GetAllConfigDataGuildBattleBalanceInfo().Values);
		list2.Sort((ConfigDataGuildBattleBalanceInfo configDataGuildBattleBalanceInfo, ConfigDataGuildBattleBalanceInfo configDataGuildBattleBalanceInfo2) => configDataGuildBattleBalanceInfo.ID - configDataGuildBattleBalanceInfo2.ID);
		foreach (ConfigDataGuildBattleBalanceInfo item in list2)
		{
			if (item.FinalBalanceDropIdList != null && item.FinalBalanceDropIdList.Count > num && num >= 0)
			{
				list.Add(item.FinalBalanceDropIdList.get_Item(num));
			}
			else
			{
				list.Add(0);
			}
		}
		return list;
	}

	public static void ParseGradeScore(int _1, out GuildBattleGrade _1, out int _1)
	{
		if (!GuildBattleHelper._0024QIb(_1, out _1, out _1))
		{
			_1 = GuildBattleGrade.GuildBattleGrade_Bronze;
			_1 = 0;
		}
	}

	public static bool CanOpenGradeSettle(bool _1 = true)
	{
		if (!IsGuildBattleOpen(_1))
		{
			return false;
		}
		int configId = GameStaticVar.gamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo().SeasonInfo.ConfigId;
		int _2 = 0;
		GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_GuildBattle, 100, out _2);
		GuildBattleEntityBalanceInfo balanceInfo = GameStaticVar.gamePlayer._0024HSd().GetGuildBattleEntityStaticInfo().BalanceInfo;
		if (configId < 0 || _2 == configId || balanceInfo.GetRewardState == GuildBattleGetRewardState.GuildNotParticipate || balanceInfo.LastSeasonRank <= 0)
		{
			return false;
		}
		return true;
	}

	public static void ShowDistanceDesc(GameObject _1)
	{
		CommonUITask.Instance.ShowItemDescView(ItemType.ItemType_SpecialItem, 402011900, _1);
	}

	public static void ShowScoreItemDesc(GameObject _1)
	{
		CommonUITask.Instance.ShowItemDescView(ItemType.ItemType_SpecialItem, 402011800, _1);
	}

	public static void ReplayGuildBattleReport(GuildBattleReportInfo _1, Action<bool> _1 = null)
	{
		if (_1 == null)
		{
			if (_1 != null)
			{
				_1(obj: false);
			}
			return;
		}
		if (_1.BattleReportVersion != ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value)
		{
			if (_1 != null)
			{
				_1(obj: false);
			}
			return;
		}
		GuildBattleGetBattleRecordReqNetTask guildBattleGetBattleRecordReqNetTask = new GuildBattleGetBattleRecordReqNetTask(_1.InstanceId);
		guildBattleGetBattleRecordReqNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleGetBattleRecordReqNetTask guildBattleGetBattleRecordReqNetTask2 = task as GuildBattleGetBattleRecordReqNetTask;
			if (guildBattleGetBattleRecordReqNetTask2.IsNetworkError)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(guildBattleGetBattleRecordReqNetTask2.Result));
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else if (guildBattleGetBattleRecordReqNetTask2.Result == 0)
			{
				BattleType battleType = BattleType.BattleType_None;
				if (_1.BattleType == GuildBattleReportBattleType.GuildAttack)
				{
					battleType = BattleType.BattleType_GuildBattleAttack;
				}
				else if (_1.BattleType == GuildBattleReportBattleType.PveMonster)
				{
					battleType = BattleType.BattleType_GuildBattlePveMonster;
				}
				else if (_1.BattleType == GuildBattleReportBattleType.PveHero)
				{
					battleType = BattleType.BattleType_GuildBattlePveHero;
				}
				BattleReplayContext battleReplayContext = new BattleReplayContext
				{
					battleType = battleType,
					battleRecord = guildBattleGetBattleRecordReqNetTask2.battleRecord,
					battleSceneId = guildBattleGetBattleRecordReqNetTask2.battleRecord.m_battleSceneId,
					skipDialog = false,
					skipPreCutScene = true,
					skipPostCutScene = false,
					isReplayReport = true,
					isArena = false
				};
				Singleton<BattleManager>.Instance.StartBattle(battleReplayContext, _1: false);
			}
		};
		guildBattleGetBattleRecordReqNetTask.Start();
	}

	public static void ReplayGuildBattleReportForGuildBattleAttack(ulong _1, Action<bool> _1 = null)
	{
		GuildBattleGetBattleRecordReqNetTask guildBattleGetBattleRecordReqNetTask = new GuildBattleGetBattleRecordReqNetTask(_1);
		guildBattleGetBattleRecordReqNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleGetBattleRecordReqNetTask guildBattleGetBattleRecordReqNetTask2 = task as GuildBattleGetBattleRecordReqNetTask;
			if (guildBattleGetBattleRecordReqNetTask2.IsNetworkError)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(guildBattleGetBattleRecordReqNetTask2.Result));
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else if (guildBattleGetBattleRecordReqNetTask2.Result == 0)
			{
				BattleReplayContext battleReplayContext = new BattleReplayContext
				{
					battleType = BattleType.BattleType_GuildBattleAttack,
					battleRecord = guildBattleGetBattleRecordReqNetTask2.battleRecord,
					battleSceneId = guildBattleGetBattleRecordReqNetTask2.battleRecord.m_battleSceneId,
					skipDialog = false,
					skipPreCutScene = true,
					skipPostCutScene = false,
					isReplayReport = true,
					isArena = false
				};
				Singleton<BattleManager>.Instance.StartBattle(battleReplayContext, _1: false);
			}
		};
		guildBattleGetBattleRecordReqNetTask.Start();
	}

	public static ulong GetLastBattleReportId(ulong _1)
	{
		return GetGuildBattleAttackIndexInfo(_1)?.LastRecordInstanceId ?? 0;
	}

	public static bool HasSelfFormation()
	{
		foreach (GuildBattleDefFormationSimpleInfo item in GetDefFormationInfo(0uL))
		{
			if (item != null && item.DeployerSummary.UserId == PlayerContext.GamePlayer._0024PeD())
			{
				return true;
			}
		}
		return false;
	}
}
