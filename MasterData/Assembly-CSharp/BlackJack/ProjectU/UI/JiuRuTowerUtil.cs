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
using BlackJack.ProjectU.WorldMap;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.UI;

public static class JiuRuTowerUtil
{
	private static ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static bool IsJiuRuTowerOpen(bool p1 = false)
	{
		bool result = true;
		if (!PlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_JiuruTower, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_JiuruTower);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_JiuruTower, p1))
		{
			result = false;
		}
		return result;
	}

	public static bool IsTowerNewOpen()
	{
		return PlayerContext.GamePlayer._0024fBe();
	}

	public static bool IsTowerClear(JiuruTowerType p1)
	{
		List<ConfigDataJiuruTowerLevelInfo> towerLevelInfoByTowerType = GetTowerLevelInfoByTowerType(p1);
		int num = PlayerContext.GamePlayer._0024iBe(p1);
		if (towerLevelInfoByTowerType != null && towerLevelInfoByTowerType.get_Item(towerLevelInfoByTowerType.Count - 1).Level <= num)
		{
			return true;
		}
		return false;
	}

	public static void SendBattleStartNetTask(JiuruTowerType p1, int p2, int p3, int p4)
	{
		int p5 = 0;
		if (!PlayerContext.GamePlayer._0024gBe(p1, p2, p3, out p5))
		{
			WorldMapUtil.HanleEnterLevelError(p5);
			return;
		}
		if (IsLevelClear(p2))
		{
			BattleStaticVar.SetReviewBattle();
			GameStaticVar.gamePlayer._0024LKd(BattleType.BattleType_JiuruTower, (int)p1, p2, p3, p4);
			Singleton<BattleManager>.Instance.StartBattle(p4);
			return;
		}
		JiuRuTowerStartBattleNetTask jiuRuTowerStartBattleNetTask = new JiuRuTowerStartBattleNetTask(p1, p2, p3);
		jiuRuTowerStartBattleNetTask.EventOnStop += (Task task) =>
		{
			if (task is JiuRuTowerStartBattleNetTask jiuRuTowerStartBattleNetTask2)
			{
				if (jiuRuTowerStartBattleNetTask2.Result != 0)
				{
					WorldMapUtil.HanleEnterLevelError(jiuRuTowerStartBattleNetTask2.Result);
				}
				else
				{
					Singleton<BattleManager>.Instance.StartBattle(p4);
				}
			}
		};
		jiuRuTowerStartBattleNetTask.Start();
	}

	public static bool IsLevelClear(int p1)
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p1);
		int num = GameStaticVar.gamePlayer._0024iBe(configDataJiuruTowerLevelInfo.TowerType);
		List<ConfigDataJiuruTowerLevelInfo> towerLevelInfoByTowerType = GetTowerLevelInfoByTowerType(configDataJiuruTowerLevelInfo.TowerType);
		int num2 = ((num >= towerLevelInfoByTowerType.get_Item(towerLevelInfoByTowerType.Count - 1).Level) ? num : (num + 1));
		if (configDataJiuruTowerLevelInfo.Level >= num2)
		{
			return IsTowerClear(configDataJiuruTowerLevelInfo.TowerType);
		}
		return true;
	}

	public static string GetTipStrByUnlockType(JiuruTowerUnlockType p1)
	{
		return p1 switch
		{
			JiuruTowerUnlockType.JiuruTowerUnlockType_MainTowerPass => $"{ConfigDataUtils._0024thb(StringTableId.StringTableId_JiuRuTowerMainTowerTip)}{ConfigDataUtils._0024thb(StringTableId.StringTableId_ChallengeUnlockTip)}", 
			JiuruTowerUnlockType.JiuruTowerUnlockType_PropertyTowerTotalPass => $"{ConfigDataUtils._0024thb(StringTableId.StringTableId_JiuRuTowerPropertyTowerTip)}{ConfigDataUtils._0024thb(StringTableId.StringTableId_ChallengeUnlockTip)}", 
			_ => ConfigDataUtils._0024thb(StringTableId.StringTableId_ChallengeUnlockTip), 
		};
	}

	public static List<int> GetVisibleAffixIdList(List<int> p1)
	{
		List<int> list = new List<int>();
		foreach (int item in p1)
		{
			ConfigDataJiuruAffixInfo configDataJiuruAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruAffixInfo(item);
			if (configDataJiuruAffixInfo != null && configDataJiuruAffixInfo.ParamList != null && configDataJiuruAffixInfo.ParamList.Count > 0 && configDataJiuruAffixInfo.Visible)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static int GetTowerClearLevel(JiuruTowerUnlockType p1)
	{
		switch (p1)
		{
		case JiuruTowerUnlockType.JiuruTowerUnlockType_MainTowerPass:
			return PlayerContext.GamePlayer._0024iBe(JiuruTowerType.JiuruTowerType_Main);
		case JiuruTowerUnlockType.JiuruTowerUnlockType_PropertyTowerTotalPass:
		{
			int num = 0;
			{
				foreach (ConfigDataJiuruTowerInfo value in ConfigDataLoader.Instance.GetAllConfigDataJiuruTowerInfo().Values)
				{
					if (value.TowerType != JiuruTowerType.JiuruTowerType_Main)
					{
						num += PlayerContext.GamePlayer._0024iBe(value.TowerType);
					}
				}
				return num;
			}
		}
		default:
			return 0;
		}
	}

	public static bool CheckTowerTypeUnlock(JiuruTowerType p1)
	{
		List<ConfigDataJiuruTowerLevelInfo> towerLevelInfoByTowerType = GetTowerLevelInfoByTowerType(p1);
		if (towerLevelInfoByTowerType == null || towerLevelInfoByTowerType.Count <= 0)
		{
			return false;
		}
		if (!PlayerContext.GamePlayer._0024HBe(towerLevelInfoByTowerType.get_Item(0).ID))
		{
			return false;
		}
		return true;
	}

	public static bool CheckTowerOpen(JiuruTowerType p1)
	{
		return PlayerContext.GamePlayer._0024FBe(p1);
	}

	public static bool CanEnterTower(JiuruTowerType p1)
	{
		if (CheckTowerTypeUnlock(p1))
		{
			return CheckTowerOpen(p1);
		}
		return false;
	}

	public static bool CheckPropertyTowerUnlock()
	{
		foreach (ConfigDataJiuruTowerInfo value in ConfigDataLoader.Instance.GetAllConfigDataJiuruTowerInfo().Values)
		{
			if (!CheckTowerTypeUnlock(value.TowerType))
			{
				return false;
			}
		}
		return true;
	}

	public static int GetTowerChallengeRemainCount()
	{
		foreach (ConfigDataJiuruTowerInfo value in ConfigDataLoader.Instance.GetAllConfigDataJiuruTowerInfo().Values)
		{
			if (value.TowerType != JiuruTowerType.JiuruTowerType_Main && !CheckTowerTypeUnlock(value.TowerType))
			{
				return PlayerContext.GamePlayer._0024IBe(JiuruTowerType.JiuruTowerType_Main);
			}
		}
		return PlayerContext.GamePlayer._0024SYd();
	}

	public static List<int> GetLockedCharacterIdListBySubLevelId(int p1)
	{
		Dictionary<int, JiuruTowerFormationInfo> dictionary = PlayerContext.GamePlayer._0024jBe();
		List<int> list = new List<int>();
		if (dictionary.ContainsKey(p1))
		{
			list.AddRange(dictionary.get_Item(p1).Formations);
		}
		return list;
	}

	public static string GetTowerCloseTipString(JiuruTowerType p1)
	{
		ConfigDataJiuruTowerInfo towerInfoByTowerType = GetTowerInfoByTowerType(p1);
		StringBuilder stringBuilder = new StringBuilder();
		RepeatedField<int> startTimeList = towerInfoByTowerType.StartTimeList;
		for (int i = 0; i < startTimeList.Count; i++)
		{
			stringBuilder.Append(ConvertNumToWeekStr(startTimeList.get_Item(i)));
			if (i < startTimeList.Count - 1)
			{
				stringBuilder.Append("、");
			}
		}
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_JiuRuTowerOpenTip), stringBuilder.ToString());
	}

	public static string GetTowerLockTip(JiuruTowerType p1)
	{
		string arg = string.Empty;
		List<ConfigDataJiuruTowerLevelInfo> towerLevelInfoByTowerType = GetTowerLevelInfoByTowerType(p1);
		if (towerLevelInfoByTowerType == null || towerLevelInfoByTowerType.Count <= 0)
		{
			return "Invalid TowerType";
		}
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = towerLevelInfoByTowerType.get_Item(0);
		if (configDataJiuruTowerLevelInfo.UnlockType == JiuruTowerUnlockType.JiuruTowerUnlockType_MainTowerPass)
		{
			arg = ConfigDataUtils._0024Shb(GetTowerInfoByTowerType(JiuruTowerType.JiuruTowerType_Main).NameStrKey);
		}
		else if (configDataJiuruTowerLevelInfo.UnlockType == JiuruTowerUnlockType.JiuruTowerUnlockType_PropertyTowerTotalPass)
		{
			arg = ConfigDataUtils._0024thb(StringTableId.StringTableId_JiuRuTowerPropertyTowerTip);
		}
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_JiuRuTowerTowerUnlockTip), arg, configDataJiuruTowerLevelInfo.UnlockParam);
	}

	private static string ConvertNumToWeekStr(int p1)
	{
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_WeeklyUnit);
		if (p1 < 7 && p1 > 0)
		{
			return string.Format(format, UIUtility.GetSingleChineseNumber(p1));
		}
		return ConfigDataUtils._0024thb(StringTableId.StringTableId_SundayTip);
	}

	public static List<ItemInfo> GetLevelReward(int p1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p1);
		if (configDataJiuruTowerLevelInfo != null)
		{
			ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataJiuruTowerLevelInfo.DropId);
			if (configDataDropGroupInfo != null && configDataDropGroupInfo.ConstantDropIds.Count > 0)
			{
				ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0));
				if (configDataDropRewardInfo != null)
				{
					list.AddRange(configDataDropRewardInfo.DropRewards);
				}
			}
		}
		return list;
	}

	public static List<ItemInfo> GetLevelRandomReward(int p1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p1);
		if (configDataJiuruTowerLevelInfo != null)
		{
			ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataJiuruTowerLevelInfo.DropId);
			if (configDataDropGroupInfo != null && configDataDropGroupInfo.RandomDropIds.Count > 0)
			{
				ConfigDataRandomDropRewardInfo configDataRandomDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataRandomDropRewardInfo(configDataDropGroupInfo.RandomDropIds.get_Item(0));
				if (configDataRandomDropRewardInfo != null)
				{
					foreach (ItemInfo showItem in configDataRandomDropRewardInfo.ShowItems)
					{
						list.Add(showItem);
					}
				}
			}
		}
		return list;
	}

	public static ConfigDataJiuruTowerInfo GetTowerInfoByTowerType(JiuruTowerType p1)
	{
		foreach (ConfigDataJiuruTowerInfo value in ConfigDataLoader.Instance.GetAllConfigDataJiuruTowerInfo().Values)
		{
			if (value.TowerType == p1)
			{
				return value;
			}
		}
		return null;
	}

	public static List<ConfigDataJiuruTowerLevelInfo> GetTowerLevelInfoByTowerType(JiuruTowerType p1)
	{
		List<ConfigDataJiuruTowerLevelInfo> list = new List<ConfigDataJiuruTowerLevelInfo>();
		foreach (ConfigDataJiuruTowerLevelInfo value in ConfigDataLoader.Instance.GetAllConfigDataJiuruTowerLevelInfo().Values)
		{
			if (value.TowerType == p1)
			{
				list.Add(value);
			}
		}
		list.Sort(LevelInfoComparer);
		return list;
	}

	private static int LevelInfoComparer(ConfigDataJiuruTowerLevelInfo p1, ConfigDataJiuruTowerLevelInfo p2)
	{
		return p1.Level - p2.Level;
	}

	public static ItemInfo GetItemInfoByGroupId(int p1)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(p1);
		if (configDataDropGroupInfo != null && configDataDropGroupInfo.ConstantDropIds.Count > 0)
		{
			ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0));
			if (configDataDropRewardInfo != null && configDataDropRewardInfo.DropRewards.Count > 0)
			{
				return configDataDropRewardInfo.DropRewards.get_Item(0);
			}
		}
		return null;
	}

	public static List<ItemInfo> GetSweepItemByLevelId(int p1)
	{
		Dictionary<int, ItemInfo> dictionary = new Dictionary<int, ItemInfo>();
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p1);
		if (configDataJiuruTowerLevelInfo != null)
		{
			foreach (int sweepDrop in configDataJiuruTowerLevelInfo.SweepDropList)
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

	public static List<ConfigDataCondBufInfo> GetFormationFetterInfoListByTowerType(JiuruTowerType p1)
	{
		List<ConfigDataCondBufInfo> list = new List<ConfigDataCondBufInfo>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (ConfigDataJiuruTowerLevelInfo item in GetTowerLevelInfoByTowerType(p1))
		{
			foreach (int condBuf in item.CondBufList)
			{
				hashSet.Add(condBuf);
			}
		}
		foreach (int item2 in hashSet)
		{
			list.Add(ConfigDataLoader.Instance.GetConfigDataCondBufInfo(item2));
		}
		list.Sort((ConfigDataCondBufInfo configDataCondBufInfo, ConfigDataCondBufInfo configDataCondBufInfo2) => configDataCondBufInfo.Param3 - configDataCondBufInfo2.Param3);
		return list;
	}

	public static ConfigDataItemInfo GetAddChallengeTimeItem(bool p1)
	{
		ConfigDataItemInfo configDataItemInfo = null;
		ConfigDataItemInfo result = null;
		foreach (KeyValuePair<int, ConfigDataItemInfo> item in ConfigDataLoader.Instance.GetAllConfigDataItemInfo())
		{
			if (item.Value.FunType == ItemFunType.ItemFunType_AddJiuruTowerLeftTimes && item.Value.ItemType == ItemType.ItemType_Item && !item.Value.DirectUse)
			{
				RepeatedField<int> funParams = item.Value.FunParams;
				if (funParams.Count > 0 && !((funParams.get_Item(0) == 1) ^ p1))
				{
					result = item.Value;
					break;
				}
			}
		}
		foreach (KeyValuePair<int, ConfigDataItemInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataItemInfo())
		{
			if (item2.Value.FunType == ItemFunType.ItemFunType_AddJiuruTowerLeftTimes && item2.Value.ItemType == ItemType.ItemType_Item)
			{
				int num = PlayerContext.GamePlayer._0024Sud(item2.Value.ID, ItemType.ItemType_Item);
				RepeatedField<int> funParams2 = item2.Value.FunParams;
				if (funParams2.Count > 0 && num > 0 && !((funParams2.get_Item(0) == 1) ^ p1))
				{
					configDataItemInfo = item2.Value;
					break;
				}
			}
		}
		if (configDataItemInfo != null)
		{
			return configDataItemInfo;
		}
		return result;
	}

	public static bool CanAddTime(JiuruTowerType p1)
	{
		ConfigDataItemInfo addChallengeTimeItem = GetAddChallengeTimeItem(p1 == JiuruTowerType.JiuruTowerType_Main);
		if (addChallengeTimeItem != null && PlayerContext.GamePlayer._0024Sud(addChallengeTimeItem.ID, addChallengeTimeItem.ItemType) > 0)
		{
			return true;
		}
		return false;
	}

	public static int GetJiuRuTowerSweepMaterialIndex(JiuruTowerType p1, int p2)
	{
		List<ConfigDataJiuruTowerLevelInfo> towerLevelInfoByTowerType = GetTowerLevelInfoByTowerType(p1);
		int clearLevel = GameStaticVar.gamePlayer._0024iBe(p1);
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = towerLevelInfoByTowerType.Find((ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo2) => configDataJiuruTowerLevelInfo2.Level == clearLevel);
		if (configDataJiuruTowerLevelInfo == null)
		{
			return -1;
		}
		int num = 0;
		foreach (int sweepDrop in configDataJiuruTowerLevelInfo.SweepDropList)
		{
			if (GetItemInfoByGroupId(sweepDrop).ItemId == p2)
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	public static void SweepJiuRuTower(JiuruTowerType p1, int p2, ItemGetApproachData p3, Action<int> p4, Action p5)
	{
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		JiuRuTowerSweepNetTask jiuRuTowerSweepNetTask = new JiuRuTowerSweepNetTask(p1, p2);
		jiuRuTowerSweepNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is JiuRuTowerSweepNetTask jiuRuTowerSweepNetTask2))
			{
				Debug.LogError($"JiuRuTowerSweepNetTask networkError {task.GetType().Name}");
			}
			else if (jiuRuTowerSweepNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(jiuRuTowerSweepNetTask2.Result);
			}
			else
			{
				collection.CollectFromTaskAfterReceive(task);
				SweepResultUITask.StartTaskJiuRuTower(p1, p2, collection, p3, null, p4);
				if (p5 != null)
				{
					p5();
				}
			}
		};
		jiuRuTowerSweepNetTask.Start();
	}
}
