using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class HomeUtility
{
	private static List<ItemInfo> m_itemInfos = new List<ItemInfo>();

	public static bool IsEntryBuildingType(HomeBuildingType p1)
	{
		if (p1 != HomeBuildingType.HomeBuildingType_Travel && p1 != HomeBuildingType.HomeBuildingType_MusicGame)
		{
			return p1 == HomeBuildingType.HomeBuildingType_MusicChange;
		}
		return true;
	}

	public static bool IsFuncBuildingType(HomeBuildingType p1)
	{
		if (p1 != HomeBuildingType.HomeBuildingType_Regret && p1 != HomeBuildingType.HomeBuildingType_SecretsDailySweep && p1 != HomeBuildingType.HomeBuildingType_DelegateMission && p1 != HomeBuildingType.HomeBuildingType_Prestige)
		{
			return p1 == HomeBuildingType.HomeBuildingType_Mountain;
		}
		return true;
	}

	public static bool CanShowBuildSign(HomeBuildingType p1)
	{
		if (IsEntryBuildingType(p1))
		{
			return true;
		}
		int p2 = 0;
		HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024bce<HomeBuilding>(p1);
		if (homeBuilding == null)
		{
			return false;
		}
		ConfigDataHomeBuildingLevelInfo levelConfInfo = homeBuilding.GetConfig().GetLevelConfInfo(homeBuilding.GetLevel());
		if (levelConfInfo == null)
		{
			return false;
		}
		if (homeBuilding.GetLevel() == 0 && !GameStaticVar.gamePlayer._0024cQD(levelConfInfo.Conditions, out p2))
		{
			return false;
		}
		return true;
	}

	public static ConfigDataHomeBuildingInfo GetHomeBuildingCfgByType(HomeBuildingType p1)
	{
		return ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingInfo().Values.FirstOrDefault((ConfigDataHomeBuildingInfo configDataHomeBuildingInfo) => configDataHomeBuildingInfo.BuildingType == p1);
	}

	public static string GetGoOnBuildingSingImageByType(HomeBuildingType p1, HomeBuildingBubbleInfo p2)
	{
		string result = string.Empty;
		switch (p1)
		{
		case HomeBuildingType.HomeBuildingType_FlowerPool:
			return ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_HomeFlowerBubbleImg);
		case HomeBuildingType.HomeBuildingType_Plant:
		{
			ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(p2.m_id);
			if (configDataHomeSeedInfo == null)
			{
				return result;
			}
			ConfigDataItemInfo configDataItemInfo;
			if (configDataHomeSeedInfo.Produce.Count == 0)
			{
				ItemInfo itemInfo = FarmUtility.FindFlowerFirstDropItem(configDataHomeSeedInfo.Produce2);
				configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
			}
			else
			{
				configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataHomeSeedInfo.Produce.get_Item(0).ItemId);
			}
			switch (p2.m_status)
			{
			case HomeBubbleStatus.CanUp:
				result = configDataHomeSeedInfo.SeedIcon;
				break;
			case HomeBubbleStatus.LevelUp:
				result = configDataItemInfo.ItemIcon;
				break;
			case HomeBubbleStatus.Completed:
				result = configDataItemInfo.ItemIcon;
				break;
			}
			break;
		}
		case HomeBuildingType.HomeBuildingType_Travel:
			switch (p2.m_status)
			{
			case HomeBubbleStatus.CanUp:
			case HomeBubbleStatus.LevelUp:
				result = "Assets/GameProject/RuntimeAssets/UI/UIImage/Home_ABS/Bubble_Travel1.png@Bubble_Travel1";
				break;
			case HomeBubbleStatus.Completed:
				result = "Assets/GameProject/RuntimeAssets/UI/UIImage/Home_ABS/Bubble_Travel2.png@Bubble_Travel2";
				break;
			}
			break;
		case HomeBuildingType.HomeBuildingType_Cook:
			if (p2.m_status != HomeBubbleStatus.CanUp)
			{
				return result;
			}
			result = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2.m_id).ItemIcon;
			break;
		default:
			result = ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_HomeTipBubbleDefault);
			break;
		}
		return result;
	}

	public static HomeBuildingBubbleInfo GetHomeBubbleByType(HomeBuildingType p1)
	{
		return p1 switch
		{
			HomeBuildingType.HomeBuildingType_FlowerPool => GetFlowerPoolInfo(), 
			HomeBuildingType.HomeBuildingType_Plant => FarmUtility.GetFarmBubbleState(), 
			HomeBuildingType.HomeBuildingType_Travel => TravelUIUtility.GetHomeBubbleForTravel(), 
			HomeBuildingType.HomeBuildingType_Cook => MiniGameUtility.GetCookingBubbleStatus(), 
			_ => HomeBuildingBubbleInfo.Empty, 
		};
	}

	public static HomeBuildingBubbleInfo GetFlowerPoolInfo()
	{
		HomeBuildingBubbleInfo empty = HomeBuildingBubbleInfo.Empty;
		empty.m_status = HomeBubbleStatus.None;
		empty.m_buildingType = HomeBuildingType.HomeBuildingType_FlowerPool;
		FlowerPoolHomeBuilding flowerPoolHomeBuilding = GameStaticVar.gamePlayer._0024bce<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding == null)
		{
			return empty;
		}
		int processingUnlockNode = flowerPoolHomeBuilding.GetProcessingUnlockNode();
		if (processingUnlockNode != 0 && ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(processingUnlockNode) != null)
		{
			DateTime dateTime = GameStaticVar.gamePlayer._0024PUd();
			Mathf.Max(0f, (float)(flowerPoolHomeBuilding.GetProcessingUnlockNodeEndTime() - dateTime).TotalSeconds);
			empty.m_totalTime = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(processingUnlockNode).NeedTime;
			empty.m_endTime = flowerPoolHomeBuilding.GetProcessingUnlockNodeEndTime();
			empty.m_id = processingUnlockNode;
			empty.m_status = HomeBubbleStatus.LevelUp;
		}
		else
		{
			IEnumerable<int> allUnlockedNodeIds = flowerPoolHomeBuilding.GetAllUnlockedNodeIds();
			foreach (KeyValuePair<int, ConfigDataFlowerPoolNodeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFlowerPoolNodeInfo())
			{
				int key = item.Key;
				if (!allUnlockedNodeIds.Contains(key) && GameStaticVar.gamePlayer._0024Tce(key, out var _))
				{
					empty.m_id = key;
					empty.m_status = HomeBubbleStatus.CanUp;
					return empty;
				}
			}
		}
		return empty;
	}

	public static void SetSeedEventSpine(int p1, Transform p2)
	{
		if (p2.childCount >= 1)
		{
			GameObjectUtility.DestroyChildren(p2.gameObject);
		}
		GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConfigDataLoader.Instance.GetConfigDataHomeSeedEventInfo(p1).EventSpinePath), p2).GetComponent<SpineActor>().Init();
	}

	public static bool IsHomeReputationOpen()
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomeReputation, p2: false))
		{
			return !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HomeReputation, p2: false);
		}
		return false;
	}

	public static int GetHomeReputationLeftCount()
	{
		return ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HomeDailyMissionCountLimit) - GameStaticVar.gamePlayer._0024pce();
	}

	public static bool HasMission(int p1)
	{
		StaticActor obj = GameStaticVar.gamePlayer._0024snD(p1) as StaticActor;
		int dailyMission = GameStaticVar.gamePlayer._0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(p1).DailyMission;
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = obj._0024mLd(dailyMission);
		if (iLBStaticActorProcessingAchievement == null || (iLBStaticActorProcessingAchievement._0024GLd() && iLBStaticActorProcessingAchievement._0024hLd()))
		{
			return false;
		}
		return true;
	}

	public static bool CanFirstUpgrade(HomeBuilding p1)
	{
		ConfigDataHomeBuildingLevelInfo levelConfInfo = p1.GetConfig().GetLevelConfInfo(p1.GetLevel());
		DateTime p2 = GameStaticVar.gamePlayer._0024PUd();
		int p3 = 0;
		if (p1.GetLevel() == 0 && p1.GetState(p2) != HomeBuildingState.LevelUpTimeEnd && GameStaticVar.gamePlayer._0024cQD(levelConfInfo.Conditions, out p3))
		{
			return true;
		}
		return false;
	}

	public static void GetNewStoreItem()
	{
	}

	public static void UpdateHomeRedPoint()
	{
		UpdatePoolRedPoint();
		UpdateHomeTravel();
		UpdateLevelUpRedPoint();
		UpdateReputationRedPoint();
		MiniGameUtility.UpdateCookingMenuRedPoint();
		FarmUtility.UpdateFarmRedPoint();
	}

	public static bool IsBuildHasRedPoint(HomeBuildingType p1)
	{
		int num = 0;
		switch (p1)
		{
		case HomeBuildingType.HomeBuildingType_FlowerPool:
			num = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_Home_FlowerPool);
			break;
		case HomeBuildingType.HomeBuildingType_Travel:
			num = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_HOME_Travel);
			break;
		case HomeBuildingType.HomeBuildingType_Cook:
			num = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_HOME_COOKING);
			break;
		case HomeBuildingType.HomeBuildingType_Plant:
			num = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_HOME_PLANTING);
			break;
		}
		return num > 0;
	}

	public static void UpdatePoolRedPoint()
	{
		FlowerPoolHomeBuilding flowerPoolHomeBuilding = GameStaticVar.gamePlayer._0024bce<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding == null)
		{
			return;
		}
		IEnumerable<int> allUnlockedNodeIds = flowerPoolHomeBuilding.GetAllUnlockedNodeIds();
		int processingUnlockNode = flowerPoolHomeBuilding.ProcessingUnlockNode;
		foreach (KeyValuePair<int, ConfigDataFlowerPoolNodeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFlowerPoolNodeInfo())
		{
			bool flag = false;
			int p = 0;
			ConfigDataFlowerPoolNodeInfo value = item.Value;
			if (processingUnlockNode > 0)
			{
				flag = false;
			}
			else if (!allUnlockedNodeIds.Contains(value.ID) && GameStaticVar.gamePlayer._0024Tce(value.ID, out p) && GameStaticVar.gamePlayer._0024UiD(value.Materials))
			{
				flag = true;
			}
			string p2 = Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_Home_FlowerPool_Node, value.ID);
			Singleton<RedPointSystem>.Instance._0024WPb(p2, flag ? 1 : 0);
		}
	}

	public static void UpdateHomeTravel()
	{
		bool flag = TravelUIUtility.HasRedPointForAnyCity(GameStaticVar.gamePlayer._0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel), p2: true);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_HOME_Travel, flag ? 1 : 0);
	}

	public static void UpdateLevelUpRedPoint()
	{
		int p = 0;
		bool flag = false;
		foreach (KeyValuePair<int, ConfigDataHomeBuildingInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingInfo())
		{
			IHomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024bce<IHomeBuilding>(item.Value.BuildingType);
			if (homeBuilding != null && homeBuilding.GetState(GameStaticVar.playerContext.GetCurrServerTime()) == HomeBuildingState.LevelUpTimeEnd)
			{
				flag = true;
			}
			if (GameStaticVar.gamePlayer._0024cce(item.Value.ID, out p) | flag)
			{
				break;
			}
		}
	}

	public static void UpdateReputationRedPoint()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomeReputation, p2: false) || UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HomeReputation, p2: false))
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_HOME_REPUTATION, 0);
			return;
		}
		IEnumerable<IStaticActor> enumerable = GameStaticVar.gamePlayer._0024SnD();
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_HOME_REPUTATION_Mission, (GetHomeReputationLeftCount() > 0) ? 1 : 0);
		TravelHomeBuilding travelHomeBuilding = GameStaticVar.gamePlayer._0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			return;
		}
		bool flag = false;
		foreach (IStaticActor item in enumerable)
		{
			flag = false;
			int num = item._0024IJC();
			HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(num);
			if (characterInfo != null)
			{
				flag = GameStaticVar.gamePlayer._0024Sce(num, out var _);
				int dailyMission = characterInfo.DailyMission;
				ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = ((ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(dailyMission) != null) ? item._0024mLd(dailyMission) : null);
				bool flag2 = iLBStaticActorProcessingAchievement != null && iLBStaticActorProcessingAchievement._0024GLd() && !iLBStaticActorProcessingAchievement._0024hLd() && GetHomeReputationLeftCount() > 0;
				string p2 = Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_HOME_REPUTATION_ID, num);
				Singleton<RedPointSystem>.Instance._0024WPb(p2, (flag | flag2) ? 1 : 0);
			}
		}
	}

	public static bool IsAutoDataFull(this HomeAutoData p1)
	{
		if (p1 == null || p1.StartTime == DateTime.MinValue || p1.StartTime == DateTime.MaxValue)
		{
			return false;
		}
		DateTime dateTime = p1.StartTime.AddHours(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HomeAutoFullHours));
		if (p1.IsAuto)
		{
			return GameStaticVar.playerContext.GetCurrServerTime() >= dateTime;
		}
		return false;
	}

	public static DateTime GetEndTime(this HomeAutoData p1)
	{
		if (p1 == null || p1.StartTime == DateTime.MinValue || p1.StartTime == DateTime.MaxValue)
		{
			return DateTime.MinValue;
		}
		return p1.StartTime.AddHours(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HomeAutoFullHours));
	}

	public static void GetAutoReward(this HomeAutoData p1, ref List<ItemInfo> p2)
	{
		p2.Clear();
		DateTime endTime = p1.GetEndTime();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		currServerTime = ((GameStaticVar.playerContext.GetCurrServerTime() >= endTime) ? endTime : currServerTime);
		double num = (currServerTime - p1.StartTime).TotalSeconds / 3600.0;
		foreach (ItemInfo item in GameStaticVar.gamePlayer._0024CYd())
		{
			ItemInfo itemInfo = item.Clone();
			itemInfo.Count = (int)((double)itemInfo.Count * num);
			p2.Add(itemInfo);
		}
	}

	public static void CheckAutoReward(Action p1)
	{
		m_itemInfos.Clear();
		GameStaticVar.gamePlayer._0024nce().GetAutoReward(ref m_itemInfos);
		bool flag = false;
		foreach (ItemInfo itemInfo in m_itemInfos)
		{
			if (itemInfo.ItemId != ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HomeXianLinIgnoreId))
			{
				int num = GameStaticVar.gamePlayer._0024tud(itemInfo.ItemType, itemInfo.ItemId);
				int num2 = GameStaticVar.gamePlayer._0024IID(itemInfo.ItemType, itemInfo.ItemId);
				if (itemInfo.ItemType != ItemType.ItemType_Currency && num + itemInfo.Count > num2)
				{
					flag = true;
					break;
				}
			}
		}
		m_itemInfos.Clear();
		if (flag && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.HomeXianLianBagFull))
		{
			MessageBox.Show(StringTableId.StringTableId_HomeTravelSetTip9.GetString(), p1, null, (bool flag2) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.HomeXianLianBagFull, !flag2);
			}, ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNotHint));
		}
		else
		{
			p1();
		}
	}

	public static bool IsAutoOpen(bool p1 = true)
	{
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomeAuto, p2: false) && GameStaticVar.gamePlayer._0024oce();
		if (p1 && !flag)
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_HomeAuto);
		}
		return flag;
	}

	public static string GetAutoTravelTip()
	{
		HomeAutoData homeAutoData = GameStaticVar.gamePlayer._0024nce();
		if (homeAutoData == null || homeAutoData.StartTime == DateTime.MaxValue || homeAutoData.StartTime == DateTime.MinValue)
		{
			return string.Empty;
		}
		DateTime startTime = homeAutoData.StartTime;
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		int num = GameStaticVar.gamePlayer._0024DYd(homeAutoData.TravelDatas);
		if (num < 0)
		{
			return string.Empty;
		}
		DateTime dateTime = startTime.AddSeconds(num);
		if (dateTime <= currServerTime)
		{
			return StringTableId.StringTableId_HomeTravelSetTip3.GetString();
		}
		TimeSpan p = dateTime - currServerTime;
		return string.Format(StringTableId.StringTableId_HomeTravelSetTip.GetString(), UIUtility.TimeSpanToString4(p));
	}

	public static bool IsAutoTravalEnd()
	{
		HomeAutoData homeAutoData = GameStaticVar.gamePlayer._0024nce();
		if (homeAutoData == null || homeAutoData.StartTime == DateTime.MaxValue || homeAutoData.StartTime == DateTime.MinValue)
		{
			return false;
		}
		DateTime startTime = homeAutoData.StartTime;
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		int num = GameStaticVar.gamePlayer._0024DYd(homeAutoData.TravelDatas);
		if (num < 0)
		{
			return false;
		}
		if (startTime.AddSeconds(num) <= currServerTime)
		{
			return true;
		}
		return false;
	}

	public static void CopyFrom(this HomeAutoTravelData p1, HomeAutoTravelData p2)
	{
		if (p2 != null)
		{
			p1.CityId = p2.CityId;
			p1.CharacterIds.Clear();
			p1.CharacterIds.AddRange(p2.CharacterIds);
		}
	}

	public static bool Equal(this HomeAutoTravelData p1, HomeAutoTravelData p2)
	{
		if (p1 == null || p2 == null)
		{
			return false;
		}
		if (p1.CityId != p2.CityId)
		{
			return false;
		}
		if (p1.CharacterIds.Count != p2.CharacterIds.Count)
		{
			return false;
		}
		for (int i = 0; i < p1.CharacterIds.Count; i++)
		{
			if (p1.CharacterIds.get_Item(i) != p2.CharacterIds.get_Item(i))
			{
				return false;
			}
		}
		return true;
	}

	public static void SetHomeAutoDishIds(List<int> p1)
	{
		string key = GameStaticVar.gamePlayer._0024qkD() + "HomeAutoDish";
		string text = p1.Aggregate("", (string text2, int num) => text2 + num + ",");
		if (!(PlayerPrefs.GetString(key) == text))
		{
			PlayerPrefs.SetString(key, text);
			PlayerPrefs.Save();
		}
	}

	public static List<int> GetHomeAutoDishIds()
	{
		string text = PlayerPrefs.GetString(GameStaticVar.gamePlayer._0024qkD() + "HomeAutoDish");
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		string[] array = text.Split(',');
		List<int> list = new List<int>();
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				list.Add(int.Parse(text2));
			}
		}
		return list;
	}

	public static bool HasHomeAutoDishNew()
	{
		List<int> homeAutoDishIds = GetHomeAutoDishIds();
		if (homeAutoDishIds == null || homeAutoDishIds.Count == 0)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024Nce().Count > homeAutoDishIds.Count;
	}
}
