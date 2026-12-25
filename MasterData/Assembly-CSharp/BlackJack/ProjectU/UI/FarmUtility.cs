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

	public static bool FarmAnyLandSatisfyFilter(LandStateType p1)
	{
		PlantHomeBuilding plantHomeBuilding = GameStaticVar.gamePlayer._0024bce<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		for (int i = 0; i < (s_maxPageIndex + 1) * s_numberPerPage; i++)
		{
			if (plantHomeBuilding.GetLandState(i, GameStaticVar.gamePlayer._0024PUd()) == p1)
			{
				return true;
			}
		}
		return false;
	}

	public static void UpdateFarmRedPoint()
	{
		PlantHomeBuilding plantHomeBuilding = GameStaticVar.gamePlayer._0024bce<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		bool flag = GameStaticVar.gamePlayer._0024nce() != null && GameStaticVar.gamePlayer._0024nce().IsAuto;
		bool flag2 = false;
		bool flag3 = false;
		for (int i = 0; i < (s_maxPageIndex + 1) * s_numberPerPage; i++)
		{
			switch (plantHomeBuilding.GetLandState(i, GameStaticVar.gamePlayer._0024PUd()))
			{
			case LandStateType.Unlock:
				flag2 = true;
				break;
			case LandStateType.Ripe:
				flag3 = true;
				break;
			}
		}
		Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_HOME_PLANTING_HARVEST), (flag2 && !flag) ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_HOME_PLANTING_SLOTAVAILABLE), flag3 ? 1 : 0);
	}

	public static ItemInfo FindFlowerFirstDropItem(int p1)
	{
		RepeatedField<int> constantDropIds = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(p1).ConstantDropIds;
		return ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(constantDropIds.get_Item(0)).DropRewards.get_Item(0);
	}

	public static bool IsFuncOpen(bool p1 = false)
	{
		bool flag = UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HomePlant, p1);
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomePlant, p1))
		{
			return !flag;
		}
		return false;
	}

	public static HomeBuildingBubbleInfo GetFarmBubbleState()
	{
		HomeBuildingBubbleInfo homeBuildingBubbleInfo = HomeBuildingBubbleInfo.Empty;
		homeBuildingBubbleInfo.m_buildingType = HomeBuildingType.HomeBuildingType_Plant;
		PlantHomeBuilding plantHomeBuilding = GameStaticVar.gamePlayer._0024bce<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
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

	public static HomeBuildingBubbleInfo GetPlantBubbleState(PlantInfo p1)
	{
		PlantHomeBuilding plantHomeBuilding = GameStaticVar.gamePlayer._0024bce<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		HomeBuildingBubbleInfo empty = HomeBuildingBubbleInfo.Empty;
		empty.m_buildingType = HomeBuildingType.HomeBuildingType_Plant;
		if (p1 == null)
		{
			return empty;
		}
		bool flag = p1.IsRipe(GameStaticVar.gamePlayer._0024PUd());
		PlantSeedEventInfo currTimeSeedEvent = plantHomeBuilding.GetCurrTimeSeedEvent(p1.Index, GameStaticVar.gamePlayer._0024PUd());
		if (flag)
		{
			empty.m_status = HomeBubbleStatus.Completed;
			empty.m_endTime = p1.GetRipenTime();
			empty.m_totalTime = (float)(p1.GetRipenTime() - GameStaticVar.gamePlayer._0024PUd()).TotalSeconds;
			empty.m_id = p1.SeedId;
			return empty;
		}
		if (currTimeSeedEvent != null && !currTimeSeedEvent.IsComplete)
		{
			empty.m_status = HomeBubbleStatus.InSeedEvent;
			empty.m_endTime = p1.GetRipenTime();
			empty.m_totalTime = (float)(p1.GetRipenTime() - GameStaticVar.gamePlayer._0024PUd()).TotalSeconds;
			empty.m_id = currTimeSeedEvent.EventId;
			return empty;
		}
		empty.m_status = HomeBubbleStatus.LevelUp;
		empty.m_endTime = p1.GetRipenTime();
		empty.m_totalTime = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(p1.SeedId).CompleteTime;
		empty.m_id = p1.SeedId;
		return empty;
	}

	private static void UpdateLatestPlantableSeed(PlantHomeBuilding p1)
	{
		Dictionary<int, ConfigDataHomeBuildingPlantLevelInfo> allConfigDataHomeBuildingPlantLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingPlantLevelInfo();
		int level = p1.GetLevel();
		int p2 = 0;
		for (int i = 0; i <= level; i++)
		{
			ConfigDataHomeBuildingPlantLevelInfo configDataHomeBuildingPlantLevelInfo = allConfigDataHomeBuildingPlantLevelInfo.get_Item(i);
			if (configDataHomeBuildingPlantLevelInfo != null && configDataHomeBuildingPlantLevelInfo.UnlockSeeds.Count != 0)
			{
				p2 = configDataHomeBuildingPlantLevelInfo.UnlockSeeds.get_Item(0);
			}
		}
		s_firstPlantableSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(p2);
	}
}
