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
		IEnumerable<SBSectCityInfo> enumerable = GameStaticVar.gamePlayer._0024iVd();
		SBSectDefenceInfo sBSectDefenceInfo = GameStaticVar.gamePlayer._0024JVd();
		foreach (SBSectCityInfo item in enumerable)
		{
			if (!SBSectHomeUIUtil.IsOnSeason() || SBSectHomeUIUtil.IsInReward())
			{
				Singleton<RedPointSystem>.Instance._0024Npb(RedPointSystem.E_UIList.E_MAIN_SBSECT_DEFENSE_CITY, 0, item.Id);
			}
			else if (sBSectDefenceInfo == null || sBSectDefenceInfo.CityDefenceInfos == null || !sBSectDefenceInfo.CityDefenceInfos.ContainsKey(item.Id) || sBSectDefenceInfo.CityDefenceInfos.get_Item(item.Id).CharInfos.Count == 0)
			{
				Singleton<RedPointSystem>.Instance._0024Npb(RedPointSystem.E_UIList.E_MAIN_SBSECT_DEFENSE_CITY, 1, item.Id);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024Npb(RedPointSystem.E_UIList.E_MAIN_SBSECT_DEFENSE_CITY, 0, item.Id);
			}
		}
	}

	public static DateTime GetSBSectSeasonEndTime()
	{
		int num = GameStaticVar.gamePlayer._0024SyD();
		if (!DateTime.TryParse(ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(num).SeasonFinishTime, out var result))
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

	public static ConfigDataSelfBuildSectCityLevelInfo GetCityLevelInfo(int _1, int _1)
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectCityLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectCityLevelInfo())
		{
			if (item.Value.CityId == _1 && item.Value.Level == _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static BagItem GetSBSectDefenseRewardItem()
	{
		List<BagItem>  = null;
		int num = GameStaticVar.gamePlayer._0024SyD();
		ConfigDataSelfBuildSectSeasonInfo configDataSelfBuildSectSeasonInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(num);
		if (configDataSelfBuildSectSeasonInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataSelfBuildSectSeasonInfo.EmbattleDropId, out );
		}
		if ( == null || .Count <= 0)
		{
			return null;
		}
		return .get_Item(0);
	}

	public static SBSectChallengeInfo GetMatchedValidChallenge()
	{
		SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024BYD();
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

	public static void StartSBSectPVPMatch(UIIntent _1, Action<bool, int> _1)
	{
		SBSectPVPMatchNetTask netTask = new SBSectPVPMatchNetTask();
		netTask.EventOnStop += (Task task) =>
		{
			SBSectPVPMatchNetTask sBSectPVPMatchNetTask = task as SBSectPVPMatchNetTask;
			if (sBSectPVPMatchNetTask == null || sBSectPVPMatchNetTask.Result != 0)
			{
				if (_1 != null)
				{
					_1(arg1: false, sBSectPVPMatchNetTask?.Result ?? (-99));
				}
			}
			else
			{
				SBSectMatchUserSummary sBSectMatchUserSummary = new SBSectMatchUserSummary(sBSectPVPMatchNetTask.DefenseInfo.PlayerInfo, sBSectPVPMatchNetTask.DefenseSummaryInfo);
				SBSectPVPMatchUITask.StartUITask(netTask.MatchInstanceId, sBSectPVPMatchNetTask.MatchEndTime, sBSectMatchUserSummary, _1, () =>
				{
					UIManager.Instance.FindUITaskWithName(typeof(SBSectPVPMatchUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
					if (_1 != null)
					{
						_1(arg1: true, 0);
					}
				});
			}
		};
		netTask.Start();
	}

	public static void RequestSBSectUserRank(string _1, Action<int> _1, Action<int> _1)
	{
		SBSectUserRankNetTask sBSectUserRankNetTask = new SBSectUserRankNetTask(_1);
		sBSectUserRankNetTask.EventOnStop += (Task task) =>
		{
			SBSectUserRankNetTask sBSectUserRankNetTask2 = task as SBSectUserRankNetTask;
			if (sBSectUserRankNetTask2 != null && sBSectUserRankNetTask2.Result == 0)
			{
				if (_1 != null)
				{
					_1(sBSectUserRankNetTask2.CurRank);
				}
			}
			else if (_1 != null)
			{
				_1(sBSectUserRankNetTask2?.Result ?? (-99));
			}
		};
		sBSectUserRankNetTask.Start();
	}

	public static void StartSBSectAttackRevenge(ulong _1, UIIntent _1, Action<int> _1 = null)
	{
		if (!GameStaticVar.gamePlayer._0024tyD(out var _2, out var _))
		{
			if (_1 != null)
			{
				_1(_2);
			}
			return;
		}
		SBSectBattleRevengeNetTask netTask = new SBSectBattleRevengeNetTask(_1);
		netTask.EventOnStop += (Task task) =>
		{
			SBSectBattleRevengeNetTask sBSectBattleRevengeNetTask = task as SBSectBattleRevengeNetTask;
			if (sBSectBattleRevengeNetTask == null || sBSectBattleRevengeNetTask.Result != 0)
			{
				if (_1 != null)
				{
					_1(sBSectBattleRevengeNetTask?.Result ?? (-99));
				}
			}
			else
			{
				SBSectMatchUserSummary sBSectMatchUserSummary = new SBSectMatchUserSummary(sBSectBattleRevengeNetTask.DefenseInfo.PlayerInfo, sBSectBattleRevengeNetTask.DefenseSummaryInfo);
				SBSectPVPMatchUITask.StartUITask(netTask.MatchInstanceId, sBSectBattleRevengeNetTask.MatchEndTime, sBSectMatchUserSummary, _1, () =>
				{
					UIManager.Instance.FindUITaskWithName(typeof(SBSectPVPMatchUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
					if (_1 != null)
					{
						_1(0);
					}
				});
			}
		};
		netTask.Start();
	}

	public static Dictionary<int, int> GetDefenseCityCharMapping()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		SBSectDefenceInfo sBSectDefenceInfo = GameStaticVar.gamePlayer._0024JVd();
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

	public static SBSectOwnerCharOrganState GetMyCharState(int _1, SBSectDenfenseCharInfo4Export _1, Dictionary<int, int> _1)
	{
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ayD(_1.CharId);
		if (staticActor == null || staticActor._0024OGD() == null)
		{
			return SBSectOwnerCharOrganState.NotGet;
		}
		if (_1 == null)
		{
			_1 = GetDefenseCityCharMapping();
		}
		if (_1.ContainsKey(_1.CharId) && _1.get_Item(_1.CharId) != _1)
		{
			return SBSectOwnerCharOrganState.Occupy;
		}
		return SBSectOwnerCharOrganState.Ok;
	}

	public static string GetSBSectCityDefenseTarget(int _1)
	{
		string empty = string.Empty;
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(_1);
		if (configDataSelfBuildSectCityInfo == null)
		{
			Debug.LogError("cityCfg == null:" + _1);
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

	public static Dictionary<int, string> GetSBSectCityAchievement(int _1)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(_1);
		if (configDataSelfBuildSectCityInfo == null)
		{
			Debug.LogError("cityCfg == null:" + _1);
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

	public static ConfigDataSBSectReputationInfo GetUnlockGateConfig(int _1)
	{
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(GameStaticVar.gamePlayer._0024SyD());
		if (sBSectReputationSeasonInfo == null)
		{
			return null;
		}
		foreach (KeyValuePair<int, ConfigDataSBSectReputationInfo> item in sBSectReputationSeasonInfo.ReputationLevelInfoMap)
		{
			if (item.Value.UnlockFunction.Count > 0 && item.Value.UnlockFunction.get_Item(0).UnlockType == SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_City && item.Value.UnlockFunction.get_Item(0).Param1 == _1)
			{
				return item.Value;
			}
		}
		return null;
	}
}
