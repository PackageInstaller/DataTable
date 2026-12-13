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
	private static ICliqueChallenge CliqueChallengeInfo => GameStaticVar.gamePlayer._0024wjD();

	public static bool UpdateRedMask()
	{
		bool flag = GetMaxCollectTime() < GetCollectTime() + GameStaticVar.gamePlayer._0024tqd() && (IsSweepTypeShow(2) || IsSweepTypeShow(3));
		bool flag2 = GetMaxSweepTime() < GetSweepTime() + GameStaticVar.gamePlayer._0024Sqd() && IsSweepTypeShow(1);
		string text = string.Format(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_JIANGHU_SWEEP));
		Singleton<RedPointSystem>.Instance._0024Lpb(text, flag2 ? 1 : 0);
		text = string.Format(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_JIANGHU_COLLECT));
		Singleton<RedPointSystem>.Instance._0024Lpb(text, flag ? 1 : 0);
		return flag | flag2;
	}

	public static bool IsFuncOpen(bool _1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_CliqueChallenge, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CliqueChallenge);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_JianghuPractice, _1))
		{
			result = false;
		}
		return result;
	}

	public static bool IsNewJianghu()
	{
		int  = 0;
		GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_CliqueChallenge, 0, out );
		return  <= 0;
	}

	public static void PlayFirstEnterPv(Action _1 = null)
	{
		if (!IsNewJianghu() || !IsFuncOpen(_1: true))
		{
			return;
		}
		Action action = () =>
		{
			GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_CliqueChallenge, 0);
			GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_CliqueChallenge, 0, 1);
			if (_1 != null)
			{
				_1();
			}
		};
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CliqueChallengePVID));
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, action);
		}
		else
		{
			action();
		}
	}

	public static void EnterStoryTask(int _1, UIIntent _1, Action _1 = null, int _1 = 0)
	{
		if (!IsUIIndexUnlock(_1, _1: true))
		{
			return;
		}
		List<int> cliqueChallengeIdsByUIIndex = GetCliqueChallengeIdsByUIIndex(_1, _1: false);
		if (cliqueChallengeIdsByUIIndex == null || cliqueChallengeIdsByUIIndex.Count == 0)
		{
			return;
		}
		if (cliqueChallengeIdsByUIIndex.Count == 1)
		{
			JianghuPracticeStoryUITask.StartUITask(_1, cliqueChallengeIdsByUIIndex.get_Item(0), CliqueChallengeMode.CliqueChallengeMode_Normal, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(JianghuPracticeStoryUITask));
				if (_1 != null)
				{
					_1();
				}
			});
			return;
		}
		_1 = (cliqueChallengeIdsByUIIndex.Contains(_1) ? _1 : GetDefaultEnterId(_1));
		JianghuPracticeStoryExUITask.StartUITask(_1, cliqueChallengeIdsByUIIndex, CliqueChallengeMode.CliqueChallengeMode_Normal, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(JianghuPracticeStoryExUITask));
			if (_1 != null)
			{
				_1();
			}
		}, _1);
	}

	public static bool IsSweepTypeShow(int _1)
	{
		foreach (int curCliqueChallengeId in GetCurCliqueChallengeIdList())
		{
			ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(curCliqueChallengeId);
			if (GameStaticVar.gamePlayer._0024LpD(configDataCliqueChallengeCliqueInfo.UnlockFuncType) && (configDataCliqueChallengeCliqueInfo.HideCond == null || configDataCliqueChallengeCliqueInfo.HideCond.Count == 0 || !GameStaticVar.gamePlayer._0024kkD(configDataCliqueChallengeCliqueInfo.HideCond, out var _)) && configDataCliqueChallengeCliqueInfo.SweepType == _1)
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

	public static UITaskBase EnterSweepTask(int _1, UIIntent _1, ItemGetApproachData _1 = null)
	{
		List<int> curCliqueChallengeIdList = GetCurCliqueChallengeIdList();
		List<int> list = new List<int>();
		foreach (int item in curCliqueChallengeIdList)
		{
			if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(item).SweepType == _1)
			{
				list.Add(item);
			}
		}
		return _1 switch
		{
			1 => JianghuPracticeSweepUITask.StartUITask(_1, list), 
			2 => JianghuPracticeCollectUITask.StartUITask(_1, list, _1?.NeedItemId ?? 0), 
			_ => null, 
		};
	}

	public static bool IsShowChallengeTime(CliqueChallengeMode _1)
	{
		return false;
	}

	public static string GetSweepItemUnlockTip(int _1, int _1)
	{
		return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_JianghuSweepUnlockTip), GetStoryName(_1), _1);
	}

	public static string GetStoryName(int _1)
	{
		return ConfigDataUtils._0024kGb(ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(_1).NameStrKey);
	}

	public static ConfigDataCliqueChallengeLevelInfo GetLevelInfoByLevel(int _1, int _1, CliqueChallengeMode _1)
	{
		foreach (int item in GetLevelListByStoryId(_1, _1))
		{
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(item);
			if (configDataCliqueChallengeLevelInfo.Level == _1)
			{
				return configDataCliqueChallengeLevelInfo;
			}
		}
		return null;
	}

	public static List<int> GetCurCliqueChallengeIdList()
	{
		List<ConfigDataCliqueChallengeCliqueInfo> list = new List<ConfigDataCliqueChallengeCliqueInfo>(ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeCliqueInfo().Values);
		list.Sort((ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo, ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo2) => (configDataCliqueChallengeCliqueInfo.UIIndex == configDataCliqueChallengeCliqueInfo2.UIIndex) ? (configDataCliqueChallengeCliqueInfo.SortWeight - configDataCliqueChallengeCliqueInfo2.SortWeight) : (configDataCliqueChallengeCliqueInfo.UIIndex - configDataCliqueChallengeCliqueInfo2.UIIndex));
		List<int> list2 = new List<int>();
		foreach (ConfigDataCliqueChallengeCliqueInfo item in list)
		{
			list2.Add(item.ID);
		}
		return list2;
	}

	public static List<int> GetCliqueChallengeIdsByUIIndex(int _1, bool _1 = true)
	{
		List<int> list = new List<int>();
		List<ConfigDataCliqueChallengeCliqueInfo> list2 = new List<ConfigDataCliqueChallengeCliqueInfo>();
		foreach (ConfigDataCliqueChallengeCliqueInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeCliqueInfo().Values)
		{
			int _2 = 0;
			bool flag = GameStaticVar.gamePlayer._0024lpD(value.UnlockFuncType, out _2) && (value.HideCond == null || value.HideCond.Count == 0 || !GameStaticVar.gamePlayer._0024kkD(value.HideCond, out _2));
			if (_1 == value.UIIndex && (flag | _1))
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

	public static bool IsUIIndexUnlock(int _1, bool _1 = false)
	{
		List<int> cliqueChallengeIdsByUIIndex = GetCliqueChallengeIdsByUIIndex(_1);
		bool flag = false;
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_None;
		if (cliqueChallengeIdsByUIIndex.Count == 0)
		{
			return false;
		}
		foreach (int item in cliqueChallengeIdsByUIIndex)
		{
			ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(item);
			if (configDataCliqueChallengeCliqueInfo.HideCond == null || configDataCliqueChallengeCliqueInfo.HideCond.Count == 0 || !GameStaticVar.gamePlayer._0024kkD(configDataCliqueChallengeCliqueInfo.HideCond, out var _2))
			{
				gameFunctionType = configDataCliqueChallengeCliqueInfo.UnlockFuncType;
				if (GameStaticVar.gamePlayer._0024lpD(gameFunctionType, out _2))
				{
					flag = true;
				}
			}
		}
		if (!flag & _1)
		{
			CommonUtility.ShoGameFunctionOpenMessage(gameFunctionType);
		}
		return flag;
	}

	public static int SwitchRankTypeToCliqueChallengeType(RankingListType _1)
	{
		foreach (ConfigDataCliqueChallengeCliqueInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeCliqueInfo().Values)
		{
			if (value.RankType == _1)
			{
				return value.ID;
			}
		}
		return 0;
	}

	public static RankingListType SwitchCliqueChallengeTypeToRankType(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(_1)?.RankType ?? RankingListType.RankingListType_None;
	}

	public static List<int> GetLevelListByStoryId(int _1, CliqueChallengeMode _1)
	{
		List<int> list = new List<int>();
		foreach (ConfigDataCliqueChallengeLevelInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLevelInfo().Values)
		{
			if (value.CliqueType == (CliqueChallengeCliqueType)_1 && _1 == CliqueChallengeHelper.GetModeByLevelType(value.LevelType))
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	public static List<ItemInfo> GetSweepItemByLevelId(int _1)
	{
		Dictionary<int, ItemInfo> dictionary = new Dictionary<int, ItemInfo>();
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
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

	public static List<ItemInfo> GetCollectItemByLevelId(int _1)
	{
		Dictionary<int, ItemInfo> dictionary = new Dictionary<int, ItemInfo>();
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		if (configDataCliqueChallengeLevelInfo != null)
		{
			bool flag = GameStaticVar.gamePlayer._0024CJD(configDataCliqueChallengeLevelInfo.CliqueType);
			bool flag2 = GameStaticVar.gamePlayer._0024cJD(configDataCliqueChallengeLevelInfo.CliqueType);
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

	public static bool IsLevelPass(int _1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return true;
		}
		int curStoryLevelId = GetCurStoryLevelId((int)configDataCliqueChallengeLevelInfo.CliqueType, CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType));
		return _1 <= curStoryLevelId;
	}

	public static bool IsPassedEvent(int _1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return false;
		}
		int curStoryLevelId = GetCurStoryLevelId((int)configDataCliqueChallengeLevelInfo.CliqueType, CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType));
		if (_1 <= curStoryLevelId)
		{
			return configDataCliqueChallengeLevelInfo.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent;
		}
		return false;
	}

	public static int GetCurStoryLevelId(int _1, CliqueChallengeMode _1)
	{
		return CliqueChallengeInfo.GetCurLevelInfo((CliqueChallengeCliqueType)_1, _1)?.ID ?? 0;
	}

	public static int GetNextLevelId(int _1, CliqueChallengeMode _1)
	{
		int curStoryLevelId = GetCurStoryLevelId(_1, _1);
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = CliqueChallengeInfo.GetNextLevelInfo((CliqueChallengeCliqueType)_1, _1);
		if (configDataCliqueChallengeLevelInfo == null && curStoryLevelId == 0)
		{
			configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetCliqueChallengeNextLevelInfo(_1, (CliqueChallengeCliqueType)_1, 0);
		}
		return configDataCliqueChallengeLevelInfo?.ID ?? int.MaxValue;
	}

	public static int GetSweepTime()
	{
		return GameStaticVar.gamePlayer._0024WjD();
	}

	public static int GetMaxSweepTime()
	{
		return GameStaticVar.gamePlayer._0024xjD();
	}

	public static int GetCollectTime()
	{
		return GameStaticVar.gamePlayer._0024XjD();
	}

	public static int GetMaxCollectTime()
	{
		return GameStaticVar.gamePlayer._0024yjD();
	}

	public static bool IsChallengeModeUnlock(int _1, bool _1 = false)
	{
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_CliqueChallengeHard, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CliqueChallengeHard);
			}
			return false;
		}
		List<int> levelListByStoryId = GetLevelListByStoryId(_1, CliqueChallengeMode.CliqueChallengeMode_Challenge);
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
		int curStoryLevelId = GetCurStoryLevelId(_1, CliqueChallengeMode.CliqueChallengeMode_Normal);
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(_1);
		if (curStoryLevelId < configDataCliqueChallengeCliqueInfo.ChallengeModeUnlockLevelId)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JianghuChallengeModeLockTip);
			}
			return false;
		}
		return true;
	}

	public static bool IsRankShow(int _1)
	{
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_CliqueChallengeHard, out var _))
		{
			return false;
		}
		if (GetLevelListByStoryId(_1, CliqueChallengeMode.CliqueChallengeMode_Challenge).Count == 0)
		{
			return false;
		}
		return true;
	}

	public static bool HasEventPass(int _1)
	{
		List<int> levelListByStoryId = GetLevelListByStoryId(_1, CliqueChallengeMode.CliqueChallengeMode_Normal);
		if (levelListByStoryId == null || levelListByStoryId.Count == 0)
		{
			return false;
		}
		int curStoryLevelId = GetCurStoryLevelId(_1, CliqueChallengeMode.CliqueChallengeMode_Normal);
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

	private static int GetDefaultEnterId(int _1)
	{
		int num = 0;
		foreach (ConfigDataCliqueChallengeCliqueInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeCliqueInfo().Values)
		{
			if (_1 == value.UIIndex && (num == 0 || value.DefaultEnter != 0))
			{
				num = value.ID;
			}
		}
		return num;
	}

	public static bool HasChallengeMode(int _1)
	{
		if (CliqueChallengeInfo.GetCurLevelInfo((CliqueChallengeCliqueType)_1, CliqueChallengeMode.CliqueChallengeMode_Challenge) == null)
		{
			return CliqueChallengeInfo.GetNextLevelInfo((CliqueChallengeCliqueType)_1, CliqueChallengeMode.CliqueChallengeMode_Challenge) != null;
		}
		return true;
	}

	public static CommonResourceGroupUIController.EType GetResourceType(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(_1).SweepType switch
		{
			1 => CommonResourceGroupUIController.EType.JianghuSweep, 
			2 => CommonResourceGroupUIController.EType.JianghuCollect, 
			3 => CommonResourceGroupUIController.EType.JianghuPreCollect, 
			_ => CommonResourceGroupUIController.EType.Gold, 
		};
	}

	public static int GetFaBaoEnergyActivityId(CliqueChallengeMode _1, int _1)
	{
		return GetFaBaoEnergyActivityId(_1, new List<int> { _1 });
	}

	public static int GetFaBaoEnergyActivityId(CliqueChallengeMode _1 = CliqueChallengeMode.CliqueChallengeMode_Unknow, List<int> _1 = null)
	{
		if (_1 == null)
		{
			_1 = ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeCliqueInfo().Keys.ToList();
		}
		List<ConfigDataFaBaoAttachEnergyActivityInfo> _2 = new List<ConfigDataFaBaoAttachEnergyActivityInfo>();
		int _3 = 0;
		if ((_1 == CliqueChallengeMode.CliqueChallengeMode_Unknow || _1 == CliqueChallengeMode.CliqueChallengeMode_Normal) && GameStaticVar.gamePlayer._0024bRd(BattleType.BattleType_CliqueChallengeNormal, _1, out _2, out _3))
		{
			return _3;
		}
		if ((_1 == CliqueChallengeMode.CliqueChallengeMode_Unknow || _1 == CliqueChallengeMode.CliqueChallengeMode_Challenge) && GameStaticVar.gamePlayer._0024bRd(BattleType.BattleType_CliqueChallengeChallenge, _1, out _2, out _3))
		{
			return _3;
		}
		return 0;
	}

	public static int GetFaBaoEnergyIdByStoryId(CliqueChallengeMode _1, int _1)
	{
		if (_1 == CliqueChallengeMode.CliqueChallengeMode_Unknow)
		{
			return 0;
		}
		List<int> list = new List<int> { _1 };
		List<ConfigDataFaBaoAttachEnergyActivityInfo> _2 = new List<ConfigDataFaBaoAttachEnergyActivityInfo>();
		int _3 = 0;
		if (_1 == CliqueChallengeMode.CliqueChallengeMode_Normal && GameStaticVar.gamePlayer._0024bRd(BattleType.BattleType_CliqueChallengeNormal, list, out _2, out _3))
		{
			return _2.get_Item(0).AttachEnergyId;
		}
		if (_1 == CliqueChallengeMode.CliqueChallengeMode_Challenge && GameStaticVar.gamePlayer._0024bRd(BattleType.BattleType_CliqueChallengeChallenge, list, out _2, out _3))
		{
			return _2.get_Item(0).AttachEnergyId;
		}
		return 0;
	}

	public static int GetSMatchActivityId(int _1 = 0)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return 0;
		}
		int num = iLBOperationalActivityBase._0024dCe();
		if (_1 == 0)
		{
			return num;
		}
		foreach (ConfigDataCliqueChallengeSMatchInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeSMatchInfo().Values)
		{
			if (value.ActivityId == num && _1 == (int)value.RacingCliqueType)
			{
				return num;
			}
		}
		return 0;
	}

	public static int GetSMatchChallengeActivityId(int _1 = 0)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchChallenge);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return 0;
		}
		int num = iLBOperationalActivityBase._0024dCe();
		if (_1 == 0)
		{
			return num;
		}
		foreach (ConfigDataCliqueChallengeSMatchChallengeInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeSMatchChallengeInfo().Values)
		{
			if (value.ActivityId == num)
			{
				DateTime dateTime = iLBOperationalActivityBase._0024FCe().AddHours(value.StartHours);
				DateTime dateTime2 = iLBOperationalActivityBase._0024FCe().AddHours(value.EndHours);
				DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
				if (dateTime <= currServerTime && currServerTime < dateTime2 && _1 == (int)value.ChallengeCliqueType)
				{
					return num;
				}
			}
		}
		return 0;
	}

	public static bool IsStoryCanShow(int _1)
	{
		int _2 = 0;
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(_1);
		if (configDataCliqueChallengeCliqueInfo.HideCond == null || configDataCliqueChallengeCliqueInfo.HideCond.Count == 0 || !GameStaticVar.gamePlayer._0024kkD(configDataCliqueChallengeCliqueInfo.HideCond, out _2))
		{
			GameFunctionType unlockFuncType = configDataCliqueChallengeCliqueInfo.UnlockFuncType;
			if (GameStaticVar.gamePlayer._0024lpD(unlockFuncType, out _2))
			{
				return true;
			}
		}
		return false;
	}

	public static bool UpdateSMatchActivityRedPoint(Action _1, bool _1 = false, bool _1 = true)
	{
		if (!UpdateSMatchRedPoint(_1, _1, _1))
		{
			return UpdateSMatchChallengeRedPoint(_1, _1);
		}
		return true;
	}

	public static bool UpdateSMatchRedPoint(Action _1, bool _1 = false, bool _1 = true)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return false;
		}
		ConfigDataCliqueChallengeSMatchInfo matchInfo = null;
		foreach (ConfigDataCliqueChallengeSMatchInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeSMatchInfo().Values)
		{
			if (iLBOperationalActivityBase._0024dCe() == value.ActivityId)
			{
				matchInfo = value;
				break;
			}
		}
		if (matchInfo == null)
		{
			return false;
		}
		string text = RankingListHelper._0024vkb(RankingListType.RankingListType_CliqueChallengeSMatchDaXia, (int)matchInfo.RacingCliqueType);
		if (GameStaticVar.gamePlayer._0024BUd(text) != null)
		{
			if (UpdateSMatchDaXiaRedPoint(matchInfo, _1 ? null : _1))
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
					UpdateSMatchDaXiaRedPoint(matchInfo, _1);
				}
			}, _1);
		}
		RepeatedField<int> racingTaskIds = matchInfo.RacingTaskIds;
		for (int num = 0; num < racingTaskIds.Count; num++)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024URD(racingTaskIds.get_Item(num));
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024hBe())
			{
				if (_1 != null && !_1)
				{
					_1();
				}
				return true;
			}
		}
		return false;
	}

	private static bool UpdateSMatchDaXiaRedPoint(ConfigDataCliqueChallengeSMatchInfo _1, Action _1)
	{
		if (_1 == null)
		{
			return false;
		}
		RankingListInfo rankingListInfo = null;
		string text = RankingListHelper._0024vkb(RankingListType.RankingListType_CliqueChallengeSMatchDaXia, (int)_1.RacingCliqueType);
		rankingListInfo = GameStaticVar.gamePlayer._0024BUd(text);
		if (rankingListInfo == null)
		{
			return false;
		}
		for (int i = 0; i < _1.RacingRewards.Count; i++)
		{
			int _2 = 0;
			if (GameStaticVar.gamePlayer._0024aJD(_1.ID, i + 1, rankingListInfo.RankCount, out _2))
			{
				_1?.Invoke();
				return true;
			}
		}
		return false;
	}

	public static bool UpdateSMatchChallengeRedPoint(Action _1, bool _1 = false)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchChallenge);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return false;
		}
		foreach (ConfigDataCliqueChallengeSMatchChallengeInfo item in GameStaticVar.gamePlayer._0024AJD())
		{
			for (int i = 0; i < item.ChallengeRewards.Count; i++)
			{
				int _2 = 0;
				if (GameStaticVar.gamePlayer._0024bJD(item.ID, i + 1, out _2))
				{
					if (_1 != null && !_1)
					{
						_1();
					}
					return true;
				}
			}
		}
		return false;
	}

	public static RankingListType GetFastRankType(CliqueChallengeCliqueType _1)
	{
		return _1 switch
		{
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_MoJu => RankingListType.RankingListType_CliqueChallengeFastPassMoJu, 
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_JinGuo => RankingListType.RankingListType_CliqueChallengeFastPassJinGuo, 
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_DiTing => RankingListType.RankingListType_CliqueChallengeFastPassDiTing, 
			_ => RankingListType.RankingListType_None, 
		};
	}

	public static bool IsCollectLimitOpen(int _1)
	{
		foreach (int curCliqueChallengeId in GetCurCliqueChallengeIdList())
		{
			if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(curCliqueChallengeId).SweepType == _1 && (GameStaticVar.gamePlayer._0024CJD((CliqueChallengeCliqueType)curCliqueChallengeId) || GameStaticVar.gamePlayer._0024cJD((CliqueChallengeCliqueType)curCliqueChallengeId)))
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
			if (GameStaticVar.gamePlayer._0024CJD((CliqueChallengeCliqueType)curCliqueChallengeId))
			{
				return GameStaticVar.gamePlayer._0024Tqd((CliqueChallengeCliqueType)curCliqueChallengeId);
			}
		}
		return null;
	}

	public static int GetCollectExtraCount()
	{
		int num = 0;
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_JiangHuShouJi);
		foreach (int curCliqueChallengeId in GetCurCliqueChallengeIdList())
		{
			int num2 = 0;
			if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(curCliqueChallengeId).SweepType != 2)
			{
				continue;
			}
			bool flag = GameStaticVar.gamePlayer._0024CJD((CliqueChallengeCliqueType)curCliqueChallengeId);
			bool flag2 = GameStaticVar.gamePlayer._0024cJD((CliqueChallengeCliqueType)curCliqueChallengeId);
			if (flag)
			{
				CliqueChallengeCollectLimitOpenInfo cliqueChallengeCollectLimitOpenInfo = GameStaticVar.gamePlayer._0024Tqd((CliqueChallengeCliqueType)curCliqueChallengeId);
				ConfigDataCliqueChallengeCollectLimitOpenInfo configDataCliqueChallengeCollectLimitOpenInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCollectLimitOpenInfo(cliqueChallengeCollectLimitOpenInfo.Source);
				num2 += configDataCliqueChallengeCollectLimitOpenInfo.ShowCollectNum;
			}
			if (flag2 && iLBOperationalActivityBase != null)
			{
				ConfigDataCliqueChallengeCollectActivityExtInfo configDataCliqueChallengeCollectActivityExtInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCollectActivityExtInfo(iLBOperationalActivityBase._0024ECe().OperationalActivityParms.get_Item(0).P1);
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

	public static List<JianghuSweepItemInfo> GetSweepItemInfoList(int _1)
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
					if (item3.ItemId != _1)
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

	public static void SweepJiangHu(JianghuSweepItemInfo _1, bool _1, BattleResultDataCollection _1 = null, Action<int> _1 = null)
	{
		if (_1 == null)
		{
			return;
		}
		JianghuSweepNetTask jianghuSweepNetTask = new JianghuSweepNetTask(_1.StoryList.get_Item(0), _1.SweepGroupIndex);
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
					if (_1 != null)
					{
						_1.CollectFromTaskAfterReceive(jianghuSweepNetTask2);
					}
					if (_1 != null)
					{
						_1(jianghuSweepNetTask2.Result);
					}
					if (_1)
					{
						BattleResultDataCollection battleResultDataCollection = new BattleResultDataCollection();
						battleResultDataCollection.Init();
						battleResultDataCollection.CollectFromGamePlayer();
						battleResultDataCollection.CollectFromTaskAfterReceive(jianghuSweepNetTask2);
						SweepResultUITask.StartSweepTask(SweepResultUITask.ESweepType.JiangHu, _1.ItemId, battleResultDataCollection, null, null);
					}
				}
			}
		};
		jianghuSweepNetTask.Start();
	}
}
