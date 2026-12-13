using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.UI;

public static class FarmUtility
{
	public static ConfigDataHomeSeedInfo s_firstPlantableSeedInfo;

	public static readonly int s_maxPageIndex = 1;

	public static readonly int s_numberPerPage = 5;

	public static bool FarmAnyLandSatisfyFilter(LandStateType _1)
	{
		PlantHomeBuilding plantHomeBuilding = GameStaticVar.gamePlayer._0024zAe<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		for (int i = 0; i < (s_maxPageIndex + 1) * s_numberPerPage; i++)
		{
			if (plantHomeBuilding.GetLandState(i, GameStaticVar.gamePlayer._0024NTd()) == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static void UpdateFarmRedPoint()
	{
		PlantHomeBuilding plantHomeBuilding = GameStaticVar.gamePlayer._0024zAe<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		bool flag = GameStaticVar.gamePlayer._0024lbe() != null && GameStaticVar.gamePlayer._0024lbe().IsAuto;
		bool flag2 = false;
		bool flag3 = false;
		for (int i = 0; i < (s_maxPageIndex + 1) * s_numberPerPage; i++)
		{
			switch (plantHomeBuilding.GetLandState(i, GameStaticVar.gamePlayer._0024NTd()))
			{
			case LandStateType.Unlock:
				flag2 = true;
				break;
			case LandStateType.Ripe:
				flag3 = true;
				break;
			}
		}
		Singleton<RedPointSystem>.Instance._0024ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_HOME_PLANTING_HARVEST), (flag2 && !flag) ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_HOME_PLANTING_SLOTAVAILABLE), flag3 ? 1 : 0);
	}

	public static ItemInfo FindFlowerFirstDropItem(int _1)
	{
		RepeatedField<int> constantDropIds = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(_1).ConstantDropIds;
		return ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(constantDropIds.get_Item(0)).DropRewards.get_Item(0);
	}

	public static bool IsFuncOpen(bool _1 = false)
	{
		bool flag = UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HomePlant, _1);
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomePlant, _1))
		{
			return !flag;
		}
		return false;
	}

	public static HomeBuildingBubbleInfo GetFarmBubbleState()
	{
		HomeBuildingBubbleInfo homeBuildingBubbleInfo = HomeBuildingBubbleInfo.Empty;
		homeBuildingBubbleInfo.m_buildingType = HomeBuildingType.HomeBuildingType_Plant;
		PlantHomeBuilding plantHomeBuilding = GameStaticVar.gamePlayer._0024zAe<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (plantHomeBuilding == null)
		{
			Debug.LogError("plant building is null at FarmUtility");
			return homeBuildingBubbleInfo;
		}
		UpdateLatestPlantableSeed(plantHomeBuilding);
		IEnumerable<PlantInfo> plants = plantHomeBuilding.GetPlants();
		ConfigDataHomeBuildingPlantLevelInfo configDataHomeBuildingPlantLevelInfo = ConfigDataLoader.Instance.GetConfigDataHomeBuildingPlantLevelInfo(plantHomeBuilding.GetLevel());
		if (plants.Count() == 0)
		{
			if (configDataHomeBuildingPlantLevelInfo != null && configDataHomeBuildingPlantLevelInfo.UnlockLandCount >= 1 && s_firstPlantableSeedInfo != null)
			{
				homeBuildingBubbleInfo.m_id = s_firstPlantableSeedInfo.ID;
				homeBuildingBubbleInfo.m_status = HomeBubbleStatus.CanUp;
				return homeBuildingBubbleInfo;
			}
			return homeBuildingBubbleInfo;
		}
		if (configDataHomeBuildingPlantLevelInfo == null || configDataHomeBuildingPlantLevelInfo.UnlockLandCount < 1)
		{
			return homeBuildingBubbleInfo;
		}
		foreach (PlantInfo item in plants)
		{
			HomeBuildingBubbleInfo plantBubbleState = GetPlantBubbleState(item);
			if (plantBubbleState.m_status > homeBuildingBubbleInfo.m_status)
			{
				homeBuildingBubbleInfo = plantBubbleState;
			}
			else if (plantBubbleState.m_status == homeBuildingBubbleInfo.m_status)
			{
				if (plantBubbleState.m_status == HomeBubbleStatus.LevelUp)
				{
					homeBuildingBubbleInfo = ((plantBubbleState.m_endTime < homeBuildingBubbleInfo.m_endTime) ? plantBubbleState : homeBuildingBubbleInfo);
				}
				else if (plantBubbleState.m_status == HomeBubbleStatus.Completed)
				{
					homeBuildingBubbleInfo = ((plantBubbleState.m_endTime < homeBuildingBubbleInfo.m_endTime) ? plantBubbleState : homeBuildingBubbleInfo);
				}
			}
		}
		return homeBuildingBubbleInfo;
	}

	public static HomeBuildingBubbleInfo GetPlantBubbleState(PlantInfo _1)
	{
		PlantHomeBuilding plantHomeBuilding = GameStaticVar.gamePlayer._0024zAe<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		HomeBuildingBubbleInfo empty = HomeBuildingBubbleInfo.Empty;
		empty.m_buildingType = HomeBuildingType.HomeBuildingType_Plant;
		if (_1 == null)
		{
			return empty;
		}
		bool flag = _1.IsRipe(GameStaticVar.gamePlayer._0024NTd());
		PlantSeedEventInfo currTimeSeedEvent = plantHomeBuilding.GetCurrTimeSeedEvent(_1.Index, GameStaticVar.gamePlayer._0024NTd());
		if (flag)
		{
			empty.m_status = HomeBubbleStatus.Completed;
			empty.m_endTime = _1.GetRipenTime();
			empty.m_totalTime = (float)(_1.GetRipenTime() - GameStaticVar.gamePlayer._0024NTd()).TotalSeconds;
			empty.m_id = _1.SeedId;
			return empty;
		}
		if (currTimeSeedEvent != null && !currTimeSeedEvent.IsComplete)
		{
			empty.m_status = HomeBubbleStatus.InSeedEvent;
			empty.m_endTime = _1.GetRipenTime();
			empty.m_totalTime = (float)(_1.GetRipenTime() - GameStaticVar.gamePlayer._0024NTd()).TotalSeconds;
			empty.m_id = currTimeSeedEvent.EventId;
			return empty;
		}
		empty.m_status = HomeBubbleStatus.LevelUp;
		empty.m_endTime = _1.GetRipenTime();
		empty.m_totalTime = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(_1.SeedId).CompleteTime;
		empty.m_id = _1.SeedId;
		return empty;
	}

	private static void UpdateLatestPlantableSeed(PlantHomeBuilding _1)
	{
		Dictionary<int, ConfigDataHomeBuildingPlantLevelInfo> allConfigDataHomeBuildingPlantLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingPlantLevelInfo();
		int level = _1.GetLevel();
		int num = 0;
		for (int i = 0; i <= level; i++)
		{
			ConfigDataHomeBuildingPlantLevelInfo configDataHomeBuildingPlantLevelInfo = allConfigDataHomeBuildingPlantLevelInfo.get_Item(i);
			if (configDataHomeBuildingPlantLevelInfo != null && configDataHomeBuildingPlantLevelInfo.UnlockSeeds.Count != 0)
			{
				num = configDataHomeBuildingPlantLevelInfo.UnlockSeeds.get_Item(0);
			}
		}
		s_firstPlantableSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(num);
	}
}
