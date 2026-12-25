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

	public static bool IsGuildBattleOpen(bool p1 = false)
	{
		if (!PlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_GuildBattle, out var _) && p1)
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_GuildBattle);
		}
		UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_GuildBattle, p1);
		return true;
	}

	public static string GetSweepCoinIconPath()
	{
		int p = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GuildBattleSweepShowItem);
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(p).ItemIcon;
	}

	public static ConfigDataItemInfo GetSweepCoinIconItemCnf()
	{
		int p = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GuildBattleSweepShowItem);
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(p);
	}

	public static int GetDeployBattleSceneId()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDeployBattleSceneId);
	}

	public static bool CanManageDefendSetting()
	{
		GuildMemberInfo guildMemberInfo = PlayerContext.GamePlayer._0024oyd()._0024ACC(PlayerContext.GamePlayer._0024qkD());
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
		return PlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo().SeasonInfo.Stage == GuildBattleStage.Deploy;
	}

	public static bool IsInBattleStage()
	{
		GuildBattleStage stage = PlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo().SeasonInfo.Stage;
		if (stage >= GuildBattleStage.Battle_1)
		{
			return stage < GuildBattleStage.Balance;
		}
		return false;
	}

	public static List<GuildBattleDefFormationSimpleInfo> GetDefFormationInfo(ulong p1 = 0uL)
	{
		GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = PlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo();
		if (p1 == 0L)
		{
			return guildBattleEntityDynamicInfo.FormationInfo.ClientFormationList;
		}
		GuildBattleEntityGroupInfo.EntitySummary guildBattleEntitySummaryInfo = GetGuildBattleEntitySummaryInfo(p1);
		if (guildBattleEntitySummaryInfo == null)
		{
			return guildBattleEntityDynamicInfo.FormationInfo.ClientFormationList;
		}
		return guildBattleEntitySummaryInfo.FormationList;
	}

	public static GuildBattleAttackIndexInfo GetGuildBattleAttackIndexInfo(ulong p1 = 0uL)
	{
		GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = PlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo();
		if (p1 == 0L)
		{
			return guildBattleEntityDynamicInfo.AttackInfo.AttackIndexInfo;
		}
		GuildBattleEntityGroupInfo.EntitySummary guildBattleEntitySummaryInfo = GetGuildBattleEntitySummaryInfo(p1);
		if (guildBattleEntitySummaryInfo == null)
		{
			return guildBattleEntityDynamicInfo.AttackInfo.AttackIndexInfo;
		}
		return guildBattleEntitySummaryInfo.AttackIndexInfo;
	}

	public static GuildBattleEntityGroupInfo.EntitySummary GetGuildBattleEntitySummaryInfo(ulong p1)
	{
		foreach (GuildBattleEntityGroupInfo.EntitySummary clientEntity in PlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList)
		{
			if (clientEntity.GuildInfo.GuildId == p1)
			{
				return clientEntity;
			}
		}
		return null;
	}

	public static bool IsDefIndexLock(int p1, int p2)
	{
		List<GuildBattleDefFormationSimpleInfo> defFormationInfo = GetDefFormationInfo(0uL);
		for (int i = 0; i < p1; i++)
		{
			if (defFormationInfo.get_Item(0) != null && p1 >= p2)
			{
				return false;
			}
		}
		return true;
	}

	public static int GetGuildTalentEffectValue(GuildTalentTreeEffectType p1)
	{
		return PlayerContext.GamePlayer._0024oyd()._0024vcC(p1);
	}

	public static List<ItemInfo> GetRewardItemList(int p1)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(p1);
		ConfigDataDropRewardInfo configDataDropRewardInfo = ((configDataDropGroupInfo == null || configDataDropGroupInfo.ConstantDropIds.Count <= 0) ? null : ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0)));
		if (configDataDropRewardInfo != null)
		{
			return configDataDropRewardInfo.DropRewards;
		}
		return new List<ItemInfo>();
	}

	public static DateTime GetStageStartTime(GuildBattleStage p1)
	{
		ConfigDataGuildBattleInfo configDataGuildBattleInfo = GuildBattleHelper._0024Zjb(PlayerContext.GetCurrServerTime());
		if (configDataGuildBattleInfo == null)
		{
			return DateTime.MinValue;
		}
		return p1 switch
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

	public static string GetGradeIconResPath(GuildBattleGrade p1)
	{
		ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)p1);
		if (configDataGuildBattleGradeInfo == null)
		{
			return string.Empty;
		}
		return configDataGuildBattleGradeInfo.ResPath;
	}

	public static TimeSpan GetLeftTimeToTargetState(GuildBattleStage p1)
	{
		if (GuildBattleMainUIUtil.GetStage() >= p1)
		{
			return TimeSpan.MinValue;
		}
		return GetStageStartTime(p1) - PlayerContext.GetCurrServerTime();
	}

	public static int GetGradeMaxStarCount(GuildBattleGrade p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)p1)?.StarLimit ?? 0;
	}

	public static void GetStageInfo(GuildBattleStage p1, out string p2, out TimeSpan p3, out bool p4, out float p5)
	{
		switch (p1)
		{
		case GuildBattleStage.Start:
		case GuildBattleStage.Match:
		case GuildBattleStage.Deploy:
		case GuildBattleStage.DeployFinish:
			p2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_DefendSettingStage);
			p4 = true;
			p3 = GetLeftTimeToTargetState(GuildBattleStage.Battle_1);
			p5 = 0f;
			break;
		case GuildBattleStage.Battle_1:
			p2 = GetBattleStageName(1);
			p4 = true;
			p3 = GetLeftTimeToTargetState(GuildBattleStage.Battle_2);
			p5 = 0.25f;
			break;
		case GuildBattleStage.Battle_2:
			p2 = GetBattleStageName(2);
			p4 = true;
			p3 = GetLeftTimeToTargetState(GuildBattleStage.Battle_3);
			p5 = 0.5f;
			break;
		case GuildBattleStage.Battle_3:
			p2 = GetBattleStageName(3);
			p4 = true;
			p3 = GetLeftTimeToTargetState(GuildBattleStage.Battle_4);
			p5 = 0.75f;
			break;
		case GuildBattleStage.Battle_4:
			p2 = GetBattleStageName(4);
			p4 = true;
			p3 = GetLeftTimeToTargetState(GuildBattleStage.Balance);
			p5 = 1f;
			break;
		default:
			p2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleStageEndTip);
			p4 = false;
			p3 = TimeSpan.MinValue;
			p5 = 1f;
			break;
		}
	}

	private static string GetBattleStageName(int p1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ConfigDataUtils._0024thb(StringTableId.StringTableId_BattleStage));
		stringBuilder.Append("·");
		stringBuilder.Append(UIUtility.GetSingleChineseNumber(p1));
		return stringBuilder.ToString();
	}

	public static List<int> GetFetterIdList(List<int> p1)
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

	public static int GetLeftDefCount(ulong p1)
	{
		int attackIdx = GetGuildBattleAttackIndexInfo(p1).AttackIdx;
		return GetDefFormationInfo(p1).Count - attackIdx;
	}

	public static List<GuildBattleEntityGroupInfo.EntitySummary> GetGuildBattleRankList(bool p1 = false)
	{
		List<IGuildBattleBalanceUnit> list = new List<IGuildBattleBalanceUnit>();
		foreach (GuildBattleEntityGroupInfo.EntitySummary clientEntity in PlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList)
		{
			list.Add(clientEntity);
		}
		GuildBattleEntityGroupInfo.EntitySummary entitySummary = new GuildBattleEntityGroupInfo.EntitySummary();
		GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = PlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityStaticInfo();
		GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = PlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo();
		entitySummary.GuildInfo = guildBattleEntityStaticInfo.BasicInfo.GuildInfo;
		entitySummary.GradeScore = guildBattleEntityStaticInfo.BasicInfo.GradeScore;
		entitySummary.Score = guildBattleEntityDynamicInfo.ScoreInfo.Score;
		entitySummary.Distance = guildBattleEntityDynamicInfo.ScoreInfo.Distance;
		entitySummary.LastScoreUpdateTime = guildBattleEntityDynamicInfo.ScoreInfo.LastScoreUpdateTime;
		entitySummary.ReachDestinationTime = guildBattleEntityDynamicInfo.ScoreInfo.ReachDestinationTime;
		entitySummary.SeasonTotalScore = guildBattleEntityDynamicInfo.ScoreInfo.SeasonTotalScore;
		list.Add(entitySummary);
		if (p1)
		{
			GuildBattleHelper._0024DJb(list);
		}
		else
		{
			GuildBattleHelper._0024dJb(list);
		}
		List<GuildBattleEntityGroupInfo.EntitySummary> list2 = new List<GuildBattleEntityGroupInfo.EntitySummary>();
		foreach (IGuildBattleBalanceUnit item in list)
		{
			list2.Add(item as GuildBattleEntityGroupInfo.EntitySummary);
		}
		return list2;
	}

	public static List<int> GetGradeRankRewardDropGroupIdList(GuildBattleGrade p1)
	{
		int num = (int)(p1 - 1);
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

	public static void ParseGradeScore(int p1, out GuildBattleGrade p2, out int p3)
	{
		if (!GuildBattleHelper._0024zjb(p1, out p2, out p3))
		{
			p2 = GuildBattleGrade.GuildBattleGrade_Bronze;
			p3 = 0;
		}
	}

	public static bool CanOpenGradeSettle(bool p1 = true)
	{
		if (!IsGuildBattleOpen(p1))
		{
			return false;
		}
		int configId = GameStaticVar.gamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo().SeasonInfo.ConfigId;
		int p2 = 0;
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_GuildBattle, 100, out p2);
		GuildBattleEntityBalanceInfo balanceInfo = GameStaticVar.gamePlayer._0024oyd().GetGuildBattleEntityStaticInfo().BalanceInfo;
		if (configId < 0 || p2 == configId || balanceInfo.GetRewardState == GuildBattleGetRewardState.GuildNotParticipate || balanceInfo.LastSeasonRank <= 0)
		{
			return false;
		}
		return true;
	}

	public static void ShowDistanceDesc(GameObject p1)
	{
		CommonUITask.Instance.ShowItemDescView(ItemType.ItemType_SpecialItem, 402011900, p1);
	}

	public static void ShowScoreItemDesc(GameObject p1)
	{
		CommonUITask.Instance.ShowItemDescView(ItemType.ItemType_SpecialItem, 402011800, p1);
	}

	public static void ReplayGuildBattleReport(GuildBattleReportInfo p1, Action<bool> p2 = null)
	{
		if (p1 == null)
		{
			if (p2 != null)
			{
				p2(obj: false);
			}
			return;
		}
		if (p1.BattleReportVersion != ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value)
		{
			if (p2 != null)
			{
				p2(obj: false);
			}
			return;
		}
		GuildBattleGetBattleRecordReqNetTask guildBattleGetBattleRecordReqNetTask = new GuildBattleGetBattleRecordReqNetTask(p1.InstanceId);
		guildBattleGetBattleRecordReqNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleGetBattleRecordReqNetTask guildBattleGetBattleRecordReqNetTask2 = task as GuildBattleGetBattleRecordReqNetTask;
			if (guildBattleGetBattleRecordReqNetTask2.IsNetworkError)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(guildBattleGetBattleRecordReqNetTask2.Result));
				if (p2 != null)
				{
					p2(obj: false);
				}
			}
			else if (guildBattleGetBattleRecordReqNetTask2.Result == 0)
			{
				BattleType battleType = BattleType.BattleType_None;
				if (p1.BattleType == GuildBattleReportBattleType.GuildAttack)
				{
					battleType = BattleType.BattleType_GuildBattleAttack;
				}
				else if (p1.BattleType == GuildBattleReportBattleType.PveMonster)
				{
					battleType = BattleType.BattleType_GuildBattlePveMonster;
				}
				else if (p1.BattleType == GuildBattleReportBattleType.PveHero)
				{
					battleType = BattleType.BattleType_GuildBattlePveHero;
				}
				BattleReplayContext p3 = new BattleReplayContext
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
				Singleton<BattleManager>.Instance.StartBattle(p3, p2: false);
			}
		};
		guildBattleGetBattleRecordReqNetTask.Start();
	}

	public static void ReplayGuildBattleReportForGuildBattleAttack(ulong p1, Action<bool> p2 = null)
	{
		GuildBattleGetBattleRecordReqNetTask guildBattleGetBattleRecordReqNetTask = new GuildBattleGetBattleRecordReqNetTask(p1);
		guildBattleGetBattleRecordReqNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleGetBattleRecordReqNetTask guildBattleGetBattleRecordReqNetTask2 = task as GuildBattleGetBattleRecordReqNetTask;
			if (guildBattleGetBattleRecordReqNetTask2.IsNetworkError)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(guildBattleGetBattleRecordReqNetTask2.Result));
				if (p2 != null)
				{
					p2(obj: false);
				}
			}
			else if (guildBattleGetBattleRecordReqNetTask2.Result == 0)
			{
				BattleReplayContext p3 = new BattleReplayContext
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
				Singleton<BattleManager>.Instance.StartBattle(p3, p2: false);
			}
		};
		guildBattleGetBattleRecordReqNetTask.Start();
	}

	public static ulong GetLastBattleReportId(ulong p1)
	{
		return GetGuildBattleAttackIndexInfo(p1)?.LastRecordInstanceId ?? 0;
	}

	public static bool HasSelfFormation()
	{
		foreach (GuildBattleDefFormationSimpleInfo item in GetDefFormationInfo(0uL))
		{
			if (item != null && item.DeployerSummary.UserId == PlayerContext.GamePlayer._0024qkD())
			{
				return true;
			}
		}
		return false;
	}
}
