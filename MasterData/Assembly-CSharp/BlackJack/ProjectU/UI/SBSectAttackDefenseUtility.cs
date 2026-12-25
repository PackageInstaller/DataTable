using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectAttackDefenseUtility
{
	public enum SBSectOwnerCharOrganState
	{
		NotGet,
		Occupy,
		NotSatisfy,
		Ok
	}

	public static void UpdateCityDefenseRedPoint()
	{
		IEnumerable<SBSectCityInfo> enumerable = GameStaticVar.gamePlayer._0024ubD();
		SBSectDefenceInfo sBSectDefenceInfo = GameStaticVar.gamePlayer._0024VbD();
		foreach (SBSectCityInfo item in enumerable)
		{
			if (!SBSectHomeUIUtil.IsOnSeason() || SBSectHomeUIUtil.IsInReward())
			{
				Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_SBSECT_DEFENSE_CITY, 0, item.Id);
			}
			else if (sBSectDefenceInfo == null || sBSectDefenceInfo.CityDefenceInfos == null || !sBSectDefenceInfo.CityDefenceInfos.ContainsKey(item.Id) || sBSectDefenceInfo.CityDefenceInfos.get_Item(item.Id).CharInfos.Count == 0)
			{
				Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_SBSECT_DEFENSE_CITY, 1, item.Id);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_SBSECT_DEFENSE_CITY, 0, item.Id);
			}
		}
	}

	public static DateTime GetSBSectSeasonEndTime()
	{
		int p = GameStaticVar.gamePlayer._0024zEe();
		if (!DateTime.TryParse(ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(p).SeasonFinishTime, out var result))
		{
			return DateTime.MinValue;
		}
		return result;
	}

	public static TimeSpan GetSBSectSeasonFinishTimeSpan()
	{
		TimeSpan timeSpan = GetSBSectSeasonEndTime() - GameStaticVar.playerContext.GetCurrServerTime();
		if (!(timeSpan < TimeSpan.Zero))
		{
			return timeSpan;
		}
		return TimeSpan.Zero;
	}

	public static ConfigDataSelfBuildSectCityLevelInfo GetCityLevelInfo(int p1, int p2)
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectCityLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectCityLevelInfo())
		{
			if (item.Value.CityId == p1 && item.Value.Level == p2)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static BagItem GetSBSectDefenseRewardItem()
	{
		List<BagItem> p = null;
		int p2 = GameStaticVar.gamePlayer._0024zEe();
		ConfigDataSelfBuildSectSeasonInfo configDataSelfBuildSectSeasonInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(p2);
		if (configDataSelfBuildSectSeasonInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataSelfBuildSectSeasonInfo.EmbattleDropId, out p);
		}
		if (p == null || p.Count <= 0)
		{
			return null;
		}
		return p.get_Item(0);
	}

	public static SBSectChallengeInfo GetMatchedValidChallenge()
	{
		SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024ife();
		if (sBSectChallengeInfo != null)
		{
			AttackResultData result = Singleton<SBSectAttackResultLocalDataManager>.Instance.GetResult();
			if (result != null && result.ChallengeInstanceId == sBSectChallengeInfo.InstanceId)
			{
				return sBSectChallengeInfo;
			}
			if (sBSectChallengeInfo.Status == SBSectChallengeStatus.Challenging && sBSectChallengeInfo.StatusTimeoutTime > GameStaticVar.playerContext.GetCurrServerTime())
			{
				return sBSectChallengeInfo;
			}
		}
		return null;
	}

	public static void StartSBSectPVPMatch(UIIntent p1, Action<bool, int> p2)
	{
		SBSectPVPMatchNetTask netTask = new SBSectPVPMatchNetTask();
		netTask.EventOnStop += (Task task) =>
		{
			SBSectPVPMatchNetTask sBSectPVPMatchNetTask = task as SBSectPVPMatchNetTask;
			if (sBSectPVPMatchNetTask == null || sBSectPVPMatchNetTask.Result != 0)
			{
				if (p2 != null)
				{
					p2(arg1: false, sBSectPVPMatchNetTask?.Result ?? (-99));
				}
			}
			else
			{
				SBSectMatchUserSummary p3 = new SBSectMatchUserSummary(sBSectPVPMatchNetTask.DefenseInfo.PlayerInfo, sBSectPVPMatchNetTask.DefenseSummaryInfo);
				SBSectPVPMatchUITask.StartUITask(netTask.MatchInstanceId, sBSectPVPMatchNetTask.MatchEndTime, p3, p1, () =>
				{
					UIManager.Instance.FindUITaskWithName(typeof(SBSectPVPMatchUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
					if (p2 != null)
					{
						p2(arg1: true, 0);
					}
				});
			}
		};
		netTask.Start();
	}

	public static void RequestSBSectUserRank(string p1, Action<int> p2, Action<int> p3)
	{
		SBSectUserRankNetTask sBSectUserRankNetTask = new SBSectUserRankNetTask(p1);
		sBSectUserRankNetTask.EventOnStop += (Task task) =>
		{
			SBSectUserRankNetTask sBSectUserRankNetTask2 = task as SBSectUserRankNetTask;
			if (sBSectUserRankNetTask2 != null && sBSectUserRankNetTask2.Result == 0)
			{
				if (p2 != null)
				{
					p2(sBSectUserRankNetTask2.CurRank);
				}
			}
			else if (p3 != null)
			{
				p3(sBSectUserRankNetTask2?.Result ?? (-99));
			}
		};
		sBSectUserRankNetTask.Start();
	}

	public static void StartSBSectAttackRevenge(ulong p1, UIIntent p2, Action<int> p3 = null)
	{
		if (!GameStaticVar.gamePlayer._0024ZEe(out var p4, out var _))
		{
			if (p3 != null)
			{
				p3(p4);
			}
			return;
		}
		SBSectBattleRevengeNetTask netTask = new SBSectBattleRevengeNetTask(p1);
		netTask.EventOnStop += (Task task) =>
		{
			SBSectBattleRevengeNetTask sBSectBattleRevengeNetTask = task as SBSectBattleRevengeNetTask;
			if (sBSectBattleRevengeNetTask == null || sBSectBattleRevengeNetTask.Result != 0)
			{
				if (p3 != null)
				{
					p3(sBSectBattleRevengeNetTask?.Result ?? (-99));
				}
			}
			else
			{
				SBSectMatchUserSummary p6 = new SBSectMatchUserSummary(sBSectBattleRevengeNetTask.DefenseInfo.PlayerInfo, sBSectBattleRevengeNetTask.DefenseSummaryInfo);
				SBSectPVPMatchUITask.StartUITask(netTask.MatchInstanceId, sBSectBattleRevengeNetTask.MatchEndTime, p6, p2, () =>
				{
					UIManager.Instance.FindUITaskWithName(typeof(SBSectPVPMatchUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
					if (p3 != null)
					{
						p3(0);
					}
				});
			}
		};
		netTask.Start();
	}

	public static Dictionary<int, int> GetDefenseCityCharMapping()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		SBSectDefenceInfo sBSectDefenceInfo = GameStaticVar.gamePlayer._0024VbD();
		if (sBSectDefenceInfo != null && sBSectDefenceInfo.CityDefenceInfos != null)
		{
			foreach (KeyValuePair<int, SBSectCityDefenceInfo> cityDefenceInfo in sBSectDefenceInfo.CityDefenceInfos)
			{
				if (cityDefenceInfo.Value.CharInfos == null)
				{
					continue;
				}
				foreach (SBSectDefenceCharInfo charInfo in cityDefenceInfo.Value.CharInfos)
				{
					if (!dictionary.ContainsKey(charInfo.InstanceInfo.m_charId))
					{
						dictionary.Add(charInfo.InstanceInfo.m_charId, cityDefenceInfo.Key);
					}
				}
			}
		}
		return dictionary;
	}

	public static SBSectOwnerCharOrganState GetMyCharState(int p1, SBSectDenfenseCharInfo4Export p2, Dictionary<int, int> p3)
	{
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024GEe(p2.CharId);
		if (staticActor == null || staticActor._0024pMD() == null)
		{
			return SBSectOwnerCharOrganState.NotGet;
		}
		if (p3 == null)
		{
			p3 = GetDefenseCityCharMapping();
		}
		if (p3.ContainsKey(p2.CharId) && p3.get_Item(p2.CharId) != p1)
		{
			return SBSectOwnerCharOrganState.Occupy;
		}
		return SBSectOwnerCharOrganState.Ok;
	}

	public static string GetSBSectCityDefenseTarget(int p1)
	{
		string empty = string.Empty;
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p1);
		if (configDataSelfBuildSectCityInfo == null)
		{
			Debug.LogError("cityCfg == null:" + p1);
			return empty;
		}
		ConfigDataSelfBuildSectBattleInfo configDataSelfBuildSectBattleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectBattleInfo(configDataSelfBuildSectCityInfo.BattleSceneId);
		if (configDataSelfBuildSectBattleInfo == null)
		{
			Debug.LogError("battleSceneCfg == null:" + configDataSelfBuildSectCityInfo.BattleSceneId);
			return empty;
		}
		return configDataSelfBuildSectBattleInfo.DefendWinDesc;
	}

	public static Dictionary<int, string> GetSBSectCityAchievement(int p1)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p1);
		if (configDataSelfBuildSectCityInfo == null)
		{
			Debug.LogError("cityCfg == null:" + p1);
			return dictionary;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataSelfBuildSectCityInfo.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			Debug.LogError("battleSceneCfg == null:" + configDataSelfBuildSectCityInfo.BattleSceneId);
			return dictionary;
		}
		foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(battleAchievementId);
			if (configDataBattleAchievementInfo == null)
			{
				Debug.LogError("achieveCfg == null:" + battleAchievementId);
			}
			else
			{
				dictionary.set_Item(battleAchievementId, configDataBattleAchievementInfo.Desc);
			}
		}
		return dictionary;
	}

	public static ConfigDataSBSectReputationInfo GetUnlockGateConfig(int p1)
	{
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(GameStaticVar.gamePlayer._0024zEe());
		if (sBSectReputationSeasonInfo == null)
		{
			return null;
		}
		foreach (KeyValuePair<int, ConfigDataSBSectReputationInfo> item in sBSectReputationSeasonInfo.ReputationLevelInfoMap)
		{
			if (item.Value.UnlockFunction.Count > 0 && item.Value.UnlockFunction.get_Item(0).UnlockType == SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_City && item.Value.UnlockFunction.get_Item(0).Param1 == p1)
			{
				return item.Value;
			}
		}
		return null;
	}
}
