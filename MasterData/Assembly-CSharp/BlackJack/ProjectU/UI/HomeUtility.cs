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

	public static bool IsEntryBuildingType(HomeBuildingType _1)
	{
		if (_1 != HomeBuildingType.HomeBuildingType_Travel && _1 != HomeBuildingType.HomeBuildingType_MusicGame)
		{
			return _1 == HomeBuildingType.HomeBuildingType_MusicChange;
		}
		return true;
	}

	public static bool IsFuncBuildingType(HomeBuildingType _1)
	{
		if (_1 != HomeBuildingType.HomeBuildingType_Regret && _1 != HomeBuildingType.HomeBuildingType_SecretsDailySweep && _1 != HomeBuildingType.HomeBuildingType_DelegateMission && _1 != HomeBuildingType.HomeBuildingType_Prestige)
		{
			return _1 == HomeBuildingType.HomeBuildingType_Mountain;
		}
		return true;
	}

	public static bool CanShowBuildSign(HomeBuildingType _1)
	{
		if (IsEntryBuildingType(_1))
		{
			return true;
		}
		int _2 = 0;
		HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024HVD<HomeBuilding>(_1);
		if (homeBuilding == null)
		{
			return false;
		}
		ConfigDataHomeBuildingLevelInfo levelConfInfo = homeBuilding.GetConfig().GetLevelConfInfo(homeBuilding.GetLevel());
		if (levelConfInfo == null)
		{
			return false;
		}
		if (homeBuilding.GetLevel() == 0 && !GameStaticVar.gamePlayer._0024kkD(levelConfInfo.Conditions, out _2))
		{
			return false;
		}
		return true;
	}

	public static ConfigDataHomeBuildingInfo GetHomeBuildingCfgByType(HomeBuildingType _1)
	{
		return ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingInfo().Values.FirstOrDefault((ConfigDataHomeBuildingInfo configDataHomeBuildingInfo) => configDataHomeBuildingInfo.BuildingType == _1);
	}

	public static string GetGoOnBuildingSingImageByType(HomeBuildingType _1, HomeBuildingBubbleInfo _1)
	{
		string result = string.Empty;
		switch (_1)
		{
		case HomeBuildingType.HomeBuildingType_FlowerPool:
			return ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_HomeFlowerBubbleImg);
		case HomeBuildingType.HomeBuildingType_Plant:
		{
			ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(_1.m_id);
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
			switch (_1.m_status)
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
			switch (_1.m_status)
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
			if (_1.m_status != HomeBubbleStatus.CanUp)
			{
				return result;
			}
			result = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_id).ItemIcon;
			break;
		default:
			result = ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_HomeTipBubbleDefault);
			break;
		}
		return result;
	}

	public static HomeBuildingBubbleInfo GetHomeBubbleByType(HomeBuildingType _1)
	{
		return _1 switch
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
		FlowerPoolHomeBuilding flowerPoolHomeBuilding = GameStaticVar.gamePlayer._0024HVD<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding == null)
		{
			return empty;
		}
		int processingUnlockNode = flowerPoolHomeBuilding.GetProcessingUnlockNode();
		if (processingUnlockNode != 0 && ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(processingUnlockNode) != null)
		{
			DateTime dateTime = GameStaticVar.gamePlayer._0024Jpd();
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
				if (!allUnlockedNodeIds.Contains(key) && GameStaticVar.gamePlayer._0024awD(key, out var _))
				{
					empty.m_id = key;
					empty.m_status = HomeBubbleStatus.CanUp;
					return empty;
				}
			}
		}
		return empty;
	}

	public static void SetSeedEventSpine(int _1, Transform _1)
	{
		if (_1.childCount >= 1)
		{
			GameObjectUtility.DestroyChildren(_1.gameObject);
		}
		GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConfigDataLoader.Instance.GetConfigDataHomeSeedEventInfo(_1).EventSpinePath), _1).GetComponent<SpineActor>().Init();
	}

	public static bool IsHomeReputationOpen()
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomeReputation, _1: false))
		{
			return !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HomeReputation, _1: false);
		}
		return false;
	}

	public static int GetHomeReputationLeftCount()
	{
		return ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_HomeDailyMissionCountLimit) - GameStaticVar.gamePlayer._0024VVD();
	}

	public static bool HasMission(int _1)
	{
		StaticActor obj = GameStaticVar.gamePlayer._0024ahD(_1) as StaticActor;
		int dailyMission = GameStaticVar.gamePlayer._0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(_1).DailyMission;
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = obj._0024Hgd(dailyMission);
		if (iLBStaticActorProcessingAchievement == null || (iLBStaticActorProcessingAchievement._0024cgd() && iLBStaticActorProcessingAchievement._0024Cgd()))
		{
			return false;
		}
		return true;
	}

	public static bool CanFirstUpgrade(HomeBuilding _1)
	{
		ConfigDataHomeBuildingLevelInfo levelConfInfo = _1.GetConfig().GetLevelConfInfo(_1.GetLevel());
		DateTime dateTime = GameStaticVar.gamePlayer._0024Jpd();
		int _2 = 0;
		if (_1.GetLevel() == 0 && _1.GetState(dateTime) != HomeBuildingState.LevelUpTimeEnd && GameStaticVar.gamePlayer._0024kkD(levelConfInfo.Conditions, out _2))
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

	public static bool IsBuildHasRedPoint(HomeBuildingType _1)
	{
		int num = 0;
		switch (_1)
		{
		case HomeBuildingType.HomeBuildingType_FlowerPool:
			num = Singleton<RedPointSystem>.Instance._0024Mpb(RedPointSystem.E_UIList.E_MAIN_Home_FlowerPool);
			break;
		case HomeBuildingType.HomeBuildingType_Travel:
			num = Singleton<RedPointSystem>.Instance._0024Mpb(RedPointSystem.E_UIList.E_MAIN_HOME_Travel);
			break;
		case HomeBuildingType.HomeBuildingType_Cook:
			num = Singleton<RedPointSystem>.Instance._0024Mpb(RedPointSystem.E_UIList.E_MAIN_HOME_COOKING);
			break;
		case HomeBuildingType.HomeBuildingType_Plant:
			num = Singleton<RedPointSystem>.Instance._0024Mpb(RedPointSystem.E_UIList.E_MAIN_HOME_PLANTING);
			break;
		}
		return num > 0;
	}

	public static void UpdatePoolRedPoint()
	{
		FlowerPoolHomeBuilding flowerPoolHomeBuilding = GameStaticVar.gamePlayer._0024HVD<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding == null)
		{
			return;
		}
		IEnumerable<int> allUnlockedNodeIds = flowerPoolHomeBuilding.GetAllUnlockedNodeIds();
		int processingUnlockNode = flowerPoolHomeBuilding.ProcessingUnlockNode;
		foreach (KeyValuePair<int, ConfigDataFlowerPoolNodeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFlowerPoolNodeInfo())
		{
			bool flag = false;
			int  = 0;
			ConfigDataFlowerPoolNodeInfo value = item.Value;
			if (processingUnlockNode > 0)
			{
				flag = false;
			}
			else if (!allUnlockedNodeIds.Contains(value.ID) && GameStaticVar.gamePlayer._0024awD(value.ID, out ) && GameStaticVar.gamePlayer._0024ucD(value.Materials))
			{
				flag = true;
			}
			string text = Singleton<RedPointSystem>.Instance._0024Opb(RedPointSystem.E_UIList.E_MAIN_Home_FlowerPool_Node, value.ID);
			Singleton<RedPointSystem>.Instance._0024Lpb(text, flag ? 1 : 0);
		}
	}

	public static void UpdateHomeTravel()
	{
		bool flag = TravelUIUtility.HasRedPointForAnyCity(GameStaticVar.gamePlayer._0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel), _1: true);
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_HOME_Travel, flag ? 1 : 0);
	}

	public static void UpdateLevelUpRedPoint()
	{
		int  = 0;
		bool flag = false;
		foreach (KeyValuePair<int, ConfigDataHomeBuildingInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingInfo())
		{
			IHomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024HVD<IHomeBuilding>(item.Value.BuildingType);
			if (homeBuilding != null && homeBuilding.GetState(GameStaticVar.playerContext.GetCurrServerTime()) == HomeBuildingState.LevelUpTimeEnd)
			{
				flag = true;
			}
			if (GameStaticVar.gamePlayer._0024IVD(item.Value.ID, out ) | flag)
			{
				break;
			}
		}
	}

	public static void UpdateReputationRedPoint()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomeReputation, _1: false) || UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HomeReputation, _1: false))
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_HOME_REPUTATION, 0);
			return;
		}
		IEnumerable<IStaticActor> enumerable = GameStaticVar.gamePlayer._0024AhD();
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_HOME_REPUTATION_Mission, (GetHomeReputationLeftCount() > 0) ? 1 : 0);
		TravelHomeBuilding travelHomeBuilding = GameStaticVar.gamePlayer._0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			return;
		}
		bool flag = false;
		foreach (IStaticActor item in enumerable)
		{
			flag = false;
			int num = item._0024QeC();
			HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(num);
			if (characterInfo != null)
			{
				flag = GameStaticVar.gamePlayer._0024zVD(num, out var _);
				int dailyMission = characterInfo.DailyMission;
				ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = ((ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(dailyMission) != null) ? item._0024Hgd(dailyMission) : null);
				bool flag2 = iLBStaticActorProcessingAchievement != null && iLBStaticActorProcessingAchievement._0024cgd() && !iLBStaticActorProcessingAchievement._0024Cgd() && GetHomeReputationLeftCount() > 0;
				string text = Singleton<RedPointSystem>.Instance._0024Opb(RedPointSystem.E_UIList.E_MAIN_HOME_REPUTATION_ID, num);
				Singleton<RedPointSystem>.Instance._0024Lpb(text, (flag | flag2) ? 1 : 0);
			}
		}
	}

	public static bool IsAutoDataFull(this HomeAutoData _1)
	{
		if (_1 == null || _1.StartTime == DateTime.MinValue || _1.StartTime == DateTime.MaxValue)
		{
			return false;
		}
		DateTime dateTime = _1.StartTime.AddHours(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_HomeAutoFullHours));
		if (_1.IsAuto)
		{
			return GameStaticVar.playerContext.GetCurrServerTime() >= dateTime;
		}
		return false;
	}

	public static DateTime GetEndTime(this HomeAutoData _1)
	{
		if (_1 == null || _1.StartTime == DateTime.MinValue || _1.StartTime == DateTime.MaxValue)
		{
			return DateTime.MinValue;
		}
		return _1.StartTime.AddHours(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_HomeAutoFullHours));
	}

	public static void GetAutoReward(this HomeAutoData _1, ref List<ItemInfo> _1)
	{
		_1.Clear();
		DateTime endTime = _1.GetEndTime();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		currServerTime = ((GameStaticVar.playerContext.GetCurrServerTime() >= endTime) ? endTime : currServerTime);
		double num = (currServerTime - _1.StartTime).TotalSeconds / 3600.0;
		foreach (ItemInfo item in GameStaticVar.gamePlayer._0024wSd())
		{
			ItemInfo itemInfo = item.Clone();
			itemInfo.Count = (int)((double)itemInfo.Count * num);
			_1.Add(itemInfo);
		}
	}

	public static void CheckAutoReward(Action _1)
	{
		m_itemInfos.Clear();
		GameStaticVar.gamePlayer._0024TVD().GetAutoReward(ref m_itemInfos);
		bool flag = false;
		foreach (ItemInfo itemInfo in m_itemInfos)
		{
			if (itemInfo.ItemId != ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_HomeXianLinIgnoreId))
			{
				int num = GameStaticVar.gamePlayer._0024nOd(itemInfo.ItemType, itemInfo.ItemId);
				int num2 = GameStaticVar.gamePlayer._0024iCD(itemInfo.ItemType, itemInfo.ItemId);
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
			MessageBox.Show(StringTableId.StringTableId_HomeTravelSetTip9.GetString(), _1, null, (bool flag2) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.HomeXianLianBagFull, !flag2);
			}, ConfigDataUtils._0024KGb(StringTableId.StringTableId_InnerNotHint));
		}
		else
		{
			_1();
		}
	}

	public static bool IsAutoOpen(bool _1 = true)
	{
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomeAuto, _1: false) && GameStaticVar.gamePlayer._0024UVD();
		if (_1 && !flag)
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_HomeAuto);
		}
		return flag;
	}

	public static string GetAutoTravelTip()
	{
		HomeAutoData homeAutoData = GameStaticVar.gamePlayer._0024TVD();
		if (homeAutoData == null || homeAutoData.StartTime == DateTime.MaxValue || homeAutoData.StartTime == DateTime.MinValue)
		{
			return string.Empty;
		}
		DateTime startTime = homeAutoData.StartTime;
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		int num = GameStaticVar.gamePlayer._0024xSd(homeAutoData.TravelDatas);
		if (num < 0)
		{
			return string.Empty;
		}
		DateTime dateTime = startTime.AddSeconds(num);
		if (dateTime <= currServerTime)
		{
			return StringTableId.StringTableId_HomeTravelSetTip3.GetString();
		}
		TimeSpan timeSpan = dateTime - currServerTime;
		return string.Format(StringTableId.StringTableId_HomeTravelSetTip.GetString(), UIUtility.TimeSpanToString4(timeSpan));
	}

	public static bool IsAutoTravalEnd()
	{
		HomeAutoData homeAutoData = GameStaticVar.gamePlayer._0024TVD();
		if (homeAutoData == null || homeAutoData.StartTime == DateTime.MaxValue || homeAutoData.StartTime == DateTime.MinValue)
		{
			return false;
		}
		DateTime startTime = homeAutoData.StartTime;
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		int num = GameStaticVar.gamePlayer._0024xSd(homeAutoData.TravelDatas);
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

	public static void CopyFrom(this HomeAutoTravelData _1, HomeAutoTravelData _1)
	{
		if (_1 != null)
		{
			_1.CityId = _1.CityId;
			_1.CharacterIds.Clear();
			_1.CharacterIds.AddRange(_1.CharacterIds);
		}
	}

	public static bool Equal(this HomeAutoTravelData _1, HomeAutoTravelData _1)
	{
		if (_1 == null || _1 == null)
		{
			return false;
		}
		if (_1.CityId != _1.CityId)
		{
			return false;
		}
		if (_1.CharacterIds.Count != _1.CharacterIds.Count)
		{
			return false;
		}
		for (int i = 0; i < _1.CharacterIds.Count; i++)
		{
			if (_1.CharacterIds.get_Item(i) != _1.CharacterIds.get_Item(i))
			{
				return false;
			}
		}
		return true;
	}

	public static void SetHomeAutoDishIds(List<int> _1)
	{
		string key = GameStaticVar.gamePlayer._0024PeD() + "HomeAutoDish";
		string text = _1.Aggregate("", (string text2, int num) => text2 + num + ",");
		if (!(PlayerPrefs.GetString(key) == text))
		{
			PlayerPrefs.SetString(key, text);
			PlayerPrefs.Save();
		}
	}

	public static List<int> GetHomeAutoDishIds()
	{
		string text = PlayerPrefs.GetString(GameStaticVar.gamePlayer._0024PeD() + "HomeAutoDish");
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
		return GameStaticVar.gamePlayer._0024uVD().Count > homeAutoDishIds.Count;
	}
}
