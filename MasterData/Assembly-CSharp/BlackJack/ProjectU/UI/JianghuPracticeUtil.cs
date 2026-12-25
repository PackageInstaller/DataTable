using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.UI;

public static class JianghuPracticeUtil
{
	private static ICliqueChallenge CliqueChallengeInfo => GameStaticVar.gamePlayer._0024oPD();

	public static bool UpdateRedMask()
	{
		bool flag = GetMaxCollectTime() < GetCollectTime() + GameStaticVar.gamePlayer._0024zVd() && (IsSweepTypeShow(2) || IsSweepTypeShow(3));
		bool flag2 = GetMaxSweepTime() < GetSweepTime() + GameStaticVar.gamePlayer._0024YVd() && IsSweepTypeShow(1);
		string p = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_JIANGHU_SWEEP));
		Singleton<RedPointSystem>.Instance._0024WPb(p, flag2 ? 1 : 0);
		p = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_JIANGHU_COLLECT));
		Singleton<RedPointSystem>.Instance._0024WPb(p, flag ? 1 : 0);
		return flag | flag2;
	}

	public static bool IsFuncOpen(bool p1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_CliqueChallenge, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CliqueChallenge);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_JianghuPractice, p1))
		{
			result = false;
		}
		return result;
	}

	public static bool IsNewJianghu()
	{
		int p = 0;
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_CliqueChallenge, 0, out p);
		return p <= 0;
	}

	public static void PlayFirstEnterPv(Action p1 = null)
	{
		if (!IsNewJianghu() || !IsFuncOpen(p1: true))
		{
			return;
		}
		Action action = () =>
		{
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_CliqueChallenge, 0);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_CliqueChallenge, 0, 1);
			if (p1 != null)
			{
				p1();
			}
		};
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CliqueChallengePVID));
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, action);
		}
		else
		{
			action();
		}
	}

	public static void EnterStoryTask(int p1, UIIntent p2, Action p3 = null, int p4 = 0)
	{
		if (!IsUIIndexUnlock(p1, p2: true))
		{
			return;
		}
		List<int> cliqueChallengeIdsByUIIndex = GetCliqueChallengeIdsByUIIndex(p1, p2: false);
		if (cliqueChallengeIdsByUIIndex == null || cliqueChallengeIdsByUIIndex.Count == 0)
		{
			return;
		}
		if (cliqueChallengeIdsByUIIndex.Count == 1)
		{
			JianghuPracticeStoryUITask.StartUITask(p2, cliqueChallengeIdsByUIIndex.get_Item(0), CliqueChallengeMode.CliqueChallengeMode_Normal, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(JianghuPracticeStoryUITask));
				if (p3 != null)
				{
					p3();
				}
			});
			return;
		}
		p4 = (cliqueChallengeIdsByUIIndex.Contains(p4) ? p4 : GetDefaultEnterId(p1));
		JianghuPracticeStoryExUITask.StartUITask(p2, cliqueChallengeIdsByUIIndex, CliqueChallengeMode.CliqueChallengeMode_Normal, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(JianghuPracticeStoryExUITask));
			if (p3 != null)
			{
				p3();
			}
		}, p4);
	}

	public static bool IsSweepTypeShow(int p1)
	{
		foreach (int curCliqueChallengeId in GetCurCliqueChallengeIdList())
		{
			ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(curCliqueChallengeId);
			if (GameStaticVar.gamePlayer._0024DVD(configDataCliqueChallengeCliqueInfo.UnlockFuncType) && (configDataCliqueChallengeCliqueInfo.HideCond == null || configDataCliqueChallengeCliqueInfo.HideCond.Count == 0 || !GameStaticVar.gamePlayer._0024cQD(configDataCliqueChallengeCliqueInfo.HideCond, out var _)) && configDataCliqueChallengeCliqueInfo.SweepType == p1)
			{
				if (GetCurStoryLevelId(curCliqueChallengeId, CliqueChallengeMode.CliqueChallengeMode_Normal) > 0)
				{
					return true;
				}
				if (configDataCliqueChallengeCliqueInfo.CanPassFirstLevel)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static UITaskBase EnterSweepTask(int p1, UIIntent p2, ItemGetApproachData p3 = null)
	{
		List<int> curCliqueChallengeIdList = GetCurCliqueChallengeIdList();
		List<int> list = new List<int>();
		foreach (int item in curCliqueChallengeIdList)
		{
			if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(item).SweepType == p1)
			{
				list.Add(item);
			}
		}
		return p1 switch
		{
			1 => JianghuPracticeSweepUITask.StartUITask(p2, list), 
			2 => JianghuPracticeCollectUITask.StartUITask(p2, list, p3?.NeedItemId ?? 0), 
			_ => null, 
		};
	}

	public static bool IsShowChallengeTime(CliqueChallengeMode p1)
	{
		return false;
	}

	public static string GetSweepItemUnlockTip(int p1, int p2)
	{
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_JianghuSweepUnlockTip), GetStoryName(p1), p2);
	}

	public static string GetStoryName(int p1)
	{
		return ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p1).NameStrKey);
	}

	public static ConfigDataCliqueChallengeLevelInfo GetLevelInfoByLevel(int p1, int p2, CliqueChallengeMode p3)
	{
		foreach (int item in GetLevelListByStoryId(p2, p3))
		{
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(item);
			if (configDataCliqueChallengeLevelInfo.Level == p1)
			{
				return configDataCliqueChallengeLevelInfo;
			}
		}
		return null;
	}

	public static List<int> GetCurCliqueChallengeIdList()
	{
		List<ConfigDataCliqueChallengeCliqueInfo> list = new List<ConfigDataCliqueChallengeCliqueInfo>(ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeCliqueInfo().Values);
		list.Sort((ConfigDataCliqueChallengeCliqueInfo p1, ConfigDataCliqueChallengeCliqueInfo p2) => (p1.UIIndex == p2.UIIndex) ? (p1.SortWeight - p2.SortWeight) : (p1.UIIndex - p2.UIIndex));
		List<int> list2 = new List<int>();
		foreach (ConfigDataCliqueChallengeCliqueInfo item in list)
		{
			list2.Add(item.ID);
		}
		return list2;
	}

	public static List<int> GetCliqueChallengeIdsByUIIndex(int p1, bool p2 = true)
	{
		List<int> list = new List<int>();
		List<ConfigDataCliqueChallengeCliqueInfo> list2 = new List<ConfigDataCliqueChallengeCliqueInfo>();
		foreach (ConfigDataCliqueChallengeCliqueInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeCliqueInfo().Values)
		{
			int p3 = 0;
			bool flag = GameStaticVar.gamePlayer._0024dVD(value.UnlockFuncType, out p3) && (value.HideCond == null || value.HideCond.Count == 0 || !GameStaticVar.gamePlayer._0024cQD(value.HideCond, out p3));
			if (p1 == value.UIIndex && (flag | p2))
			{
				list2.Add(value);
			}
		}
		list2.Sort((ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo, ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo2) => configDataCliqueChallengeCliqueInfo.SortWeight - configDataCliqueChallengeCliqueInfo2.SortWeight);
		foreach (ConfigDataCliqueChallengeCliqueInfo item in list2)
		{
			list.Add(item.ID);
		}
		return list;
	}

	public static bool IsUIIndexUnlock(int p1, bool p2 = false)
	{
		List<int> cliqueChallengeIdsByUIIndex = GetCliqueChallengeIdsByUIIndex(p1);
		bool flag = false;
		GameFunctionType p3 = GameFunctionType.GameFunctionType_None;
		if (cliqueChallengeIdsByUIIndex.Count == 0)
		{
			return false;
		}
		foreach (int item in cliqueChallengeIdsByUIIndex)
		{
			ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(item);
			if (configDataCliqueChallengeCliqueInfo.HideCond == null || configDataCliqueChallengeCliqueInfo.HideCond.Count == 0 || !GameStaticVar.gamePlayer._0024cQD(configDataCliqueChallengeCliqueInfo.HideCond, out var p4))
			{
				p3 = configDataCliqueChallengeCliqueInfo.UnlockFuncType;
				if (GameStaticVar.gamePlayer._0024dVD(p3, out p4))
				{
					flag = true;
				}
			}
		}
		if (!flag & p2)
		{
			CommonUtility.ShoGameFunctionOpenMessage(p3);
		}
		return flag;
	}

	public static int SwitchRankTypeToCliqueChallengeType(RankingListType p1)
	{
		foreach (ConfigDataCliqueChallengeCliqueInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeCliqueInfo().Values)
		{
			if (value.RankType == p1)
			{
				return value.ID;
			}
		}
		return 0;
	}

	public static RankingListType SwitchCliqueChallengeTypeToRankType(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p1)?.RankType ?? RankingListType.RankingListType_None;
	}

	public static List<int> GetLevelListByStoryId(int p1, CliqueChallengeMode p2)
	{
		List<int> list = new List<int>();
		foreach (ConfigDataCliqueChallengeLevelInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLevelInfo().Values)
		{
			if (value.CliqueType == (CliqueChallengeCliqueType)p1 && p2 == CliqueChallengeHelper.GetModeByLevelType(value.LevelType))
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	public static List<ItemInfo> GetSweepItemByLevelId(int p1)
	{
		Dictionary<int, ItemInfo> dictionary = new Dictionary<int, ItemInfo>();
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		if (configDataCliqueChallengeLevelInfo != null)
		{
			foreach (int sweepDrop in configDataCliqueChallengeLevelInfo.SweepDropList)
			{
				ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(sweepDrop);
				if (configDataDropGroupInfo == null || configDataDropGroupInfo.ConstantDropIds.Count <= 0)
				{
					continue;
				}
				ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0));
				if (configDataDropRewardInfo == null || configDataDropRewardInfo.DropRewards.Count <= 0)
				{
					continue;
				}
				foreach (ItemInfo dropReward in configDataDropRewardInfo.DropRewards)
				{
					if (dictionary.ContainsKey(dropReward.ItemId))
					{
						dictionary.get_Item(dropReward.ItemId).Count += dropReward.Count;
					}
					else
					{
						dictionary.set_Item(dropReward.ItemId, new ItemInfo(dropReward));
					}
				}
			}
		}
		return new List<ItemInfo>(dictionary.Values);
	}

	public static List<ItemInfo> GetCollectItemByLevelId(int p1)
	{
		Dictionary<int, ItemInfo> dictionary = new Dictionary<int, ItemInfo>();
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		if (configDataCliqueChallengeLevelInfo != null)
		{
			bool flag = GameStaticVar.gamePlayer._0024UPD(configDataCliqueChallengeLevelInfo.CliqueType);
			bool flag2 = GameStaticVar.gamePlayer._0024uPD(configDataCliqueChallengeLevelInfo.CliqueType);
			foreach (int collectDrop in configDataCliqueChallengeLevelInfo.CollectDropList)
			{
				ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(collectDrop);
				if (configDataDropGroupInfo == null || configDataDropGroupInfo.ConstantDropIds.Count <= 0)
				{
					continue;
				}
				ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0));
				if (configDataDropRewardInfo == null || configDataDropRewardInfo.DropRewards.Count <= 0)
				{
					continue;
				}
				foreach (ItemInfo dropReward in configDataDropRewardInfo.DropRewards)
				{
					if (dictionary.ContainsKey(dropReward.ItemId))
					{
						dictionary.get_Item(dropReward.ItemId).Count += dropReward.Count;
					}
					else
					{
						dictionary.set_Item(dropReward.ItemId, new ItemInfo(dropReward));
					}
				}
			}
			if (flag | flag2)
			{
				List<int> list = new List<int>();
				if (flag)
				{
					list.AddRange(configDataCliqueChallengeLevelInfo.LimitOpenDropId);
				}
				if (flag2)
				{
					list.AddRange(configDataCliqueChallengeLevelInfo.ActivityDropId);
				}
				foreach (int item in list)
				{
					ConfigDataDropGroupInfo configDataDropGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(item);
					if (configDataDropGroupInfo2 == null || configDataDropGroupInfo2.ConstantDropIds.Count <= 0)
					{
						continue;
					}
					ConfigDataDropRewardInfo configDataDropRewardInfo2 = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo2.ConstantDropIds.get_Item(0));
					if (configDataDropRewardInfo2 == null || configDataDropRewardInfo2.DropRewards.Count <= 0)
					{
						continue;
					}
					foreach (ItemInfo dropReward2 in configDataDropRewardInfo2.DropRewards)
					{
						if (dictionary.ContainsKey(dropReward2.ItemId))
						{
							dictionary.get_Item(dropReward2.ItemId).Count += dropReward2.Count;
						}
					}
				}
			}
		}
		return new List<ItemInfo>(dictionary.Values);
	}

	public static bool IsLevelPass(int p1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return true;
		}
		int curStoryLevelId = GetCurStoryLevelId((int)configDataCliqueChallengeLevelInfo.CliqueType, CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType));
		return p1 <= curStoryLevelId;
	}

	public static bool IsPassedEvent(int p1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return false;
		}
		int curStoryLevelId = GetCurStoryLevelId((int)configDataCliqueChallengeLevelInfo.CliqueType, CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType));
		if (p1 <= curStoryLevelId)
		{
			return configDataCliqueChallengeLevelInfo.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent;
		}
		return false;
	}

	public static int GetCurStoryLevelId(int p1, CliqueChallengeMode p2)
	{
		return CliqueChallengeInfo.GetCurLevelInfo((CliqueChallengeCliqueType)p1, p2)?.ID ?? 0;
	}

	public static int GetNextLevelId(int p1, CliqueChallengeMode p2)
	{
		int curStoryLevelId = GetCurStoryLevelId(p1, p2);
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = CliqueChallengeInfo.GetNextLevelInfo((CliqueChallengeCliqueType)p1, p2);
		if (configDataCliqueChallengeLevelInfo == null && curStoryLevelId == 0)
		{
			configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetCliqueChallengeNextLevelInfo(p2, (CliqueChallengeCliqueType)p1, 0);
		}
		return configDataCliqueChallengeLevelInfo?.ID ?? int.MaxValue;
	}

	public static int GetSweepTime()
	{
		return GameStaticVar.gamePlayer._0024OPD();
	}

	public static int GetMaxSweepTime()
	{
		return GameStaticVar.gamePlayer._0024pPD();
	}

	public static int GetCollectTime()
	{
		return GameStaticVar.gamePlayer._0024PPD();
	}

	public static int GetMaxCollectTime()
	{
		return GameStaticVar.gamePlayer._0024qPD();
	}

	public static bool IsChallengeModeUnlock(int p1, bool p2 = false)
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_CliqueChallengeHard, out var _))
		{
			if (p2)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CliqueChallengeHard);
			}
			return false;
		}
		List<int> levelListByStoryId = GetLevelListByStoryId(p1, CliqueChallengeMode.CliqueChallengeMode_Challenge);
		if (levelListByStoryId.Count == 0)
		{
			return false;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(levelListByStoryId.get_Item(0));
		if (GameStaticVar.playerContext.GetCurrServerTime() < configDataCliqueChallengeLevelInfo.StartTime)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JianghuCallengeModeLockTip2);
			return false;
		}
		int curStoryLevelId = GetCurStoryLevelId(p1, CliqueChallengeMode.CliqueChallengeMode_Normal);
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p1);
		if (curStoryLevelId < configDataCliqueChallengeCliqueInfo.ChallengeModeUnlockLevelId)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JianghuChallengeModeLockTip);
			}
			return false;
		}
		return true;
	}

	public static bool IsRankShow(int p1)
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_CliqueChallengeHard, out var _))
		{
			return false;
		}
		if (GetLevelListByStoryId(p1, CliqueChallengeMode.CliqueChallengeMode_Challenge).Count == 0)
		{
			return false;
		}
		return true;
	}

	public static bool HasEventPass(int p1)
	{
		List<int> levelListByStoryId = GetLevelListByStoryId(p1, CliqueChallengeMode.CliqueChallengeMode_Normal);
		if (levelListByStoryId == null || levelListByStoryId.Count == 0)
		{
			return false;
		}
		int curStoryLevelId = GetCurStoryLevelId(p1, CliqueChallengeMode.CliqueChallengeMode_Normal);
		for (int i = 0; i < levelListByStoryId.Count; i++)
		{
			if (levelListByStoryId.get_Item(i) > curStoryLevelId)
			{
				return false;
			}
			if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(levelListByStoryId.get_Item(i)).LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent)
			{
				return true;
			}
		}
		return false;
	}

	public static int GetAccumulateSweepTimes()
	{
		if (!(CliqueChallengeInfo is CliqueChallenge cliqueChallenge))
		{
			return 0;
		}
		return cliqueChallenge.AccumulateSweepTimes;
	}

	public static int GetAccumulateCollectTimes()
	{
		if (!(CliqueChallengeInfo is CliqueChallenge cliqueChallenge))
		{
			return 0;
		}
		return cliqueChallenge.AccumulateCollectTimes;
	}

	private static int GetDefaultEnterId(int p1)
	{
		int num = 0;
		foreach (ConfigDataCliqueChallengeCliqueInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeCliqueInfo().Values)
		{
			if (p1 == value.UIIndex && (num == 0 || value.DefaultEnter != 0))
			{
				num = value.ID;
			}
		}
		return num;
	}

	public static bool HasChallengeMode(int p1)
	{
		if (CliqueChallengeInfo.GetCurLevelInfo((CliqueChallengeCliqueType)p1, CliqueChallengeMode.CliqueChallengeMode_Challenge) == null)
		{
			return CliqueChallengeInfo.GetNextLevelInfo((CliqueChallengeCliqueType)p1, CliqueChallengeMode.CliqueChallengeMode_Challenge) != null;
		}
		return true;
	}

	public static CommonResourceGroupUIController.EType GetResourceType(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p1).SweepType switch
		{
			1 => CommonResourceGroupUIController.EType.JianghuSweep, 
			2 => CommonResourceGroupUIController.EType.JianghuCollect, 
			3 => CommonResourceGroupUIController.EType.JianghuPreCollect, 
			_ => CommonResourceGroupUIController.EType.Gold, 
		};
	}

	public static int GetFaBaoEnergyActivityId(CliqueChallengeMode p1, int p2)
	{
		return GetFaBaoEnergyActivityId(p1, new List<int> { p2 });
	}

	public static int GetFaBaoEnergyActivityId(CliqueChallengeMode p1 = CliqueChallengeMode.CliqueChallengeMode_Unknow, List<int> p2 = null)
	{
		if (p2 == null)
		{
			p2 = ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeCliqueInfo().Keys.ToList();
		}
		List<ConfigDataFaBaoAttachEnergyActivityInfo> p3 = new List<ConfigDataFaBaoAttachEnergyActivityInfo>();
		int p4 = 0;
		if ((p1 == CliqueChallengeMode.CliqueChallengeMode_Unknow || p1 == CliqueChallengeMode.CliqueChallengeMode_Normal) && GameStaticVar.gamePlayer._0024hxd(BattleType.BattleType_CliqueChallengeNormal, p2, out p3, out p4))
		{
			return p4;
		}
		if ((p1 == CliqueChallengeMode.CliqueChallengeMode_Unknow || p1 == CliqueChallengeMode.CliqueChallengeMode_Challenge) && GameStaticVar.gamePlayer._0024hxd(BattleType.BattleType_CliqueChallengeChallenge, p2, out p3, out p4))
		{
			return p4;
		}
		return 0;
	}

	public static int GetFaBaoEnergyIdByStoryId(CliqueChallengeMode p1, int p2)
	{
		if (p1 == CliqueChallengeMode.CliqueChallengeMode_Unknow)
		{
			return 0;
		}
		List<int> p3 = new List<int> { p2 };
		List<ConfigDataFaBaoAttachEnergyActivityInfo> p4 = new List<ConfigDataFaBaoAttachEnergyActivityInfo>();
		int p5 = 0;
		if (p1 == CliqueChallengeMode.CliqueChallengeMode_Normal && GameStaticVar.gamePlayer._0024hxd(BattleType.BattleType_CliqueChallengeNormal, p3, out p4, out p5))
		{
			return p4.get_Item(0).AttachEnergyId;
		}
		if (p1 == CliqueChallengeMode.CliqueChallengeMode_Challenge && GameStaticVar.gamePlayer._0024hxd(BattleType.BattleType_CliqueChallengeChallenge, p3, out p4, out p5))
		{
			return p4.get_Item(0).AttachEnergyId;
		}
		return 0;
	}

	public static int GetSMatchActivityId(int p1 = 0)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return 0;
		}
		int num = iLBOperationalActivityBase._0024eke();
		if (p1 == 0)
		{
			return num;
		}
		foreach (ConfigDataCliqueChallengeSMatchInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeSMatchInfo().Values)
		{
			if (value.ActivityId == num && p1 == (int)value.RacingCliqueType)
			{
				return num;
			}
		}
		return 0;
	}

	public static int GetSMatchChallengeActivityId(int p1 = 0)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchChallenge);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return 0;
		}
		int num = iLBOperationalActivityBase._0024eke();
		if (p1 == 0)
		{
			return num;
		}
		foreach (ConfigDataCliqueChallengeSMatchChallengeInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeSMatchChallengeInfo().Values)
		{
			if (value.ActivityId == num)
			{
				DateTime dateTime = iLBOperationalActivityBase._0024Gke().AddHours(value.StartHours);
				DateTime dateTime2 = iLBOperationalActivityBase._0024Gke().AddHours(value.EndHours);
				DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
				if (dateTime <= currServerTime && currServerTime < dateTime2 && p1 == (int)value.ChallengeCliqueType)
				{
					return num;
				}
			}
		}
		return 0;
	}

	public static bool IsStoryCanShow(int p1)
	{
		int p2 = 0;
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p1);
		if (configDataCliqueChallengeCliqueInfo.HideCond == null || configDataCliqueChallengeCliqueInfo.HideCond.Count == 0 || !GameStaticVar.gamePlayer._0024cQD(configDataCliqueChallengeCliqueInfo.HideCond, out p2))
		{
			GameFunctionType unlockFuncType = configDataCliqueChallengeCliqueInfo.UnlockFuncType;
			if (GameStaticVar.gamePlayer._0024dVD(unlockFuncType, out p2))
			{
				return true;
			}
		}
		return false;
	}

	public static bool UpdateSMatchActivityRedPoint(Action p1, bool p2 = false, bool p3 = true)
	{
		if (!UpdateSMatchRedPoint(p1, p2, p3))
		{
			return UpdateSMatchChallengeRedPoint(p1, p2);
		}
		return true;
	}

	public static bool UpdateSMatchRedPoint(Action p1, bool p2 = false, bool p3 = true)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return false;
		}
		ConfigDataCliqueChallengeSMatchInfo matchInfo = null;
		foreach (ConfigDataCliqueChallengeSMatchInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeSMatchInfo().Values)
		{
			if (iLBOperationalActivityBase._0024eke() == value.ActivityId)
			{
				matchInfo = value;
				break;
			}
		}
		if (matchInfo == null)
		{
			return false;
		}
		string p4 = RankingListHelper._0024Elb(RankingListType.RankingListType_CliqueChallengeSMatchDaXia, (int)matchInfo.RacingCliqueType);
		if (GameStaticVar.gamePlayer._0024NaD(p4) != null)
		{
			if (UpdateSMatchDaXiaRedPoint(matchInfo, p2 ? null : p1))
			{
				return true;
			}
		}
		else
		{
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_CliqueChallengeSMatchDaXia, (int)matchInfo.RacingCliqueType, (bool flag) =>
			{
				if (flag)
				{
					UpdateSMatchDaXiaRedPoint(matchInfo, p1);
				}
			}, p3);
		}
		RepeatedField<int> racingTaskIds = matchInfo.RacingTaskIds;
		for (int num = 0; num < racingTaskIds.Count; num++)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024oyD(racingTaskIds.get_Item(num));
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
			{
				if (p1 != null && !p2)
				{
					p1();
				}
				return true;
			}
		}
		return false;
	}

	private static bool UpdateSMatchDaXiaRedPoint(ConfigDataCliqueChallengeSMatchInfo p1, Action p2)
	{
		if (p1 == null)
		{
			return false;
		}
		RankingListInfo rankingListInfo = null;
		string p3 = RankingListHelper._0024Elb(RankingListType.RankingListType_CliqueChallengeSMatchDaXia, (int)p1.RacingCliqueType);
		rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p3);
		if (rankingListInfo == null)
		{
			return false;
		}
		for (int i = 0; i < p1.RacingRewards.Count; i++)
		{
			int p4 = 0;
			if (GameStaticVar.gamePlayer._0024sPD(p1.ID, i + 1, rankingListInfo.RankCount, out p4))
			{
				p2?.Invoke();
				return true;
			}
		}
		return false;
	}

	public static bool UpdateSMatchChallengeRedPoint(Action p1, bool p2 = false)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchChallenge);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return false;
		}
		foreach (ConfigDataCliqueChallengeSMatchChallengeInfo item in GameStaticVar.gamePlayer._0024SPD())
		{
			for (int i = 0; i < item.ChallengeRewards.Count; i++)
			{
				int p3 = 0;
				if (GameStaticVar.gamePlayer._0024tPD(item.ID, i + 1, out p3))
				{
					if (p1 != null && !p2)
					{
						p1();
					}
					return true;
				}
			}
		}
		return false;
	}

	public static RankingListType GetFastRankType(CliqueChallengeCliqueType p1)
	{
		return p1 switch
		{
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_MoJu => RankingListType.RankingListType_CliqueChallengeFastPassMoJu, 
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_JinGuo => RankingListType.RankingListType_CliqueChallengeFastPassJinGuo, 
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_DiTing => RankingListType.RankingListType_CliqueChallengeFastPassDiTing, 
			_ => RankingListType.RankingListType_None, 
		};
	}

	public static bool IsCollectLimitOpen(int p1)
	{
		foreach (int curCliqueChallengeId in GetCurCliqueChallengeIdList())
		{
			if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(curCliqueChallengeId).SweepType == p1 && (GameStaticVar.gamePlayer._0024UPD((CliqueChallengeCliqueType)curCliqueChallengeId) || GameStaticVar.gamePlayer._0024uPD((CliqueChallengeCliqueType)curCliqueChallengeId)))
			{
				return true;
			}
		}
		return false;
	}

	public static CliqueChallengeCollectLimitOpenInfo GetLimitOpenInfo()
	{
		foreach (int curCliqueChallengeId in GetCurCliqueChallengeIdList())
		{
			if (GameStaticVar.gamePlayer._0024UPD((CliqueChallengeCliqueType)curCliqueChallengeId))
			{
				return GameStaticVar.gamePlayer._0024ZVd((CliqueChallengeCliqueType)curCliqueChallengeId);
			}
		}
		return null;
	}

	public static int GetCollectExtraCount()
	{
		int num = 0;
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_JiangHuShouJi);
		foreach (int curCliqueChallengeId in GetCurCliqueChallengeIdList())
		{
			int num2 = 0;
			if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(curCliqueChallengeId).SweepType != 2)
			{
				continue;
			}
			bool flag = GameStaticVar.gamePlayer._0024UPD((CliqueChallengeCliqueType)curCliqueChallengeId);
			bool flag2 = GameStaticVar.gamePlayer._0024uPD((CliqueChallengeCliqueType)curCliqueChallengeId);
			if (flag)
			{
				CliqueChallengeCollectLimitOpenInfo cliqueChallengeCollectLimitOpenInfo = GameStaticVar.gamePlayer._0024ZVd((CliqueChallengeCliqueType)curCliqueChallengeId);
				ConfigDataCliqueChallengeCollectLimitOpenInfo configDataCliqueChallengeCollectLimitOpenInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCollectLimitOpenInfo(cliqueChallengeCollectLimitOpenInfo.Source);
				num2 += configDataCliqueChallengeCollectLimitOpenInfo.ShowCollectNum;
			}
			if (flag2 && iLBOperationalActivityBase != null)
			{
				ConfigDataCliqueChallengeCollectActivityExtInfo configDataCliqueChallengeCollectActivityExtInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCollectActivityExtInfo(iLBOperationalActivityBase._0024Fke().OperationalActivityParms.get_Item(0).P1);
				if (configDataCliqueChallengeCollectActivityExtInfo != null)
				{
					num2 += configDataCliqueChallengeCollectActivityExtInfo.ShowCollectNum;
				}
			}
			if (num < num2)
			{
				num = num2;
			}
		}
		return num;
	}

	public static List<JianghuSweepItemInfo> GetSweepItemInfoList(int p1)
	{
		List<int> curCliqueChallengeIdList = GetCurCliqueChallengeIdList();
		List<JianghuSweepItemInfo> list = new List<JianghuSweepItemInfo>();
		Dictionary<int, JianghuSweepItemInfo> dictionary = new Dictionary<int, JianghuSweepItemInfo>();
		foreach (int item in curCliqueChallengeIdList)
		{
			if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(item).SweepType != 1)
			{
				continue;
			}
			foreach (int item2 in GetLevelListByStoryId(item, CliqueChallengeMode.CliqueChallengeMode_Normal))
			{
				ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(item2);
				int num = 0;
				foreach (ItemInfo item3 in GetSweepItemByLevelId(item2))
				{
					if (item3.ItemId != p1)
					{
						num++;
						continue;
					}
					if (!dictionary.TryGetValue(item3.ItemId, out var value))
					{
						JianghuSweepItemInfo jianghuSweepItemInfo = new JianghuSweepItemInfo(item, item3);
						dictionary.Add(item3.ItemId, jianghuSweepItemInfo);
						list.Add(jianghuSweepItemInfo);
						jianghuSweepItemInfo.AddUnlockLevel(item, configDataCliqueChallengeLevelInfo.ID);
						jianghuSweepItemInfo.SweepGroupIndex = num;
					}
					else if (value.ContainStoryId(item))
					{
						if (value.GetItemCount(item) < item3.Count)
						{
							value.RepalceItemInfo(item, item3);
							value.AddUnlockLevel(item, configDataCliqueChallengeLevelInfo.ID);
						}
					}
					else
					{
						value.AddSweepInfo(item, item3);
					}
					num++;
				}
			}
		}
		return list;
	}

	public static void SweepJiangHu(JianghuSweepItemInfo p1, bool p2, BattleResultDataCollection p3 = null, Action<int> p4 = null)
	{
		if (p1 == null)
		{
			return;
		}
		JianghuSweepNetTask jianghuSweepNetTask = new JianghuSweepNetTask(p1.StoryList.get_Item(0), p1.SweepGroupIndex);
		jianghuSweepNetTask.EventOnStop += (Task task) =>
		{
			if (task is JianghuSweepNetTask jianghuSweepNetTask2)
			{
				if (jianghuSweepNetTask2.Result != 0)
				{
					WorldMapUtil.HanleEnterLevelError(jianghuSweepNetTask2.Result);
				}
				else
				{
					if (p3 != null)
					{
						p3.CollectFromTaskAfterReceive(jianghuSweepNetTask2);
					}
					if (p4 != null)
					{
						p4(jianghuSweepNetTask2.Result);
					}
					if (p2)
					{
						BattleResultDataCollection battleResultDataCollection = new BattleResultDataCollection();
						battleResultDataCollection.Init();
						battleResultDataCollection.CollectFromGamePlayer();
						battleResultDataCollection.CollectFromTaskAfterReceive(jianghuSweepNetTask2);
						SweepResultUITask.StartSweepTask(SweepResultUITask.ESweepType.JiangHu, p1.ItemId, battleResultDataCollection, null, null);
					}
				}
			}
		};
		jianghuSweepNetTask.Start();
	}
}
