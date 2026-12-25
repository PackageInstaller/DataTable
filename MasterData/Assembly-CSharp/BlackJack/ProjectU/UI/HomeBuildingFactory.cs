using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class HomeBuildingFactory
{
	public static HomeBuildingActorBase CreateBuildByType(HomeBuildingType p1, BuildingSlotSetting p2)
	{
		switch (p1)
		{
		case HomeBuildingType.HomeBuildingType_MusicChange:
			return CreateBuildingActorForMusicGame(p2);
		case HomeBuildingType.HomeBuildingType_MusicGame:
			return CreateBuildingActorForBGM(p2);
		default:
		{
			HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024bce<HomeBuilding>(p1);
			if (homeBuilding == null)
			{
				Debug.LogError("CreateBuildByType  info is null, type is : " + p1);
				return null;
			}
			return CreateBuild(homeBuilding, p2);
		}
		}
	}

	public static HomeBuildingActorBase CreateBuildById(int p1, BuildingSlotSetting p2)
	{
		return CreateBuildByType(ConfigDataLoader.Instance.GetConfigDataHomeBuildingInfo(p1).BuildingType, p2);
	}

	public static HomeBuildingActorBase CreateBuild(HomeBuilding p1, BuildingSlotSetting p2)
	{
		HomeBuildingActorBase homeBuildingActorBase = null;
		if (p1.GetConfig().BuildingType == HomeBuildingType.HomeBuildingType_Plant)
		{
			return HomeBuildingActorBase.Create<HomeBuildingFarm>(p1 as PlantHomeBuilding, p2);
		}
		if (p1.GetConfig().BuildingType == HomeBuildingType.HomeBuildingType_FlowerPool)
		{
			return HomeBuildingActorBase.Create<HomeBuildingFlowerPool>(p1 as FlowerPoolHomeBuilding, p2);
		}
		return HomeBuildingActorBase.Create<HomeBuildingActorNormal>(p1, p2);
	}

	public static HomeBuildingActorNormal CreateBuildingActorForMusicGame(BuildingSlotSetting p1)
	{
		string p2 = "Assets/GameProject/RuntimeAssets/Scenes/JiaYuan01Series/Props_ABS/Prefabs/JiaYuan01_Statue_Camp_01_Stc.prefab";
		HomeBuildingActorNormal homeBuildingActorNormal = HomeBuildingActorBase.Create<HomeBuildingActorNormal>(HomeUtility.GetHomeBuildingCfgByType(p1.BuildType), p2, p1);
		if (homeBuildingActorNormal.gameObject.GetComponent<Collider>() == null)
		{
			homeBuildingActorNormal.gameObject.AddComponent<BoxCollider>();
		}
		return homeBuildingActorNormal;
	}

	public static HomeBuildingActorNormal CreateBuildingActorForBGM(BuildingSlotSetting p1)
	{
		string p2 = "Assets/GameProject/RuntimeAssets/Scenes/JiaYuan01Series/Props_ABS/Prefabs/JiaYuan01_Statue_Camp_04_Stc.prefab";
		HomeBuildingActorNormal homeBuildingActorNormal = HomeBuildingActorBase.Create<HomeBuildingActorNormal>(HomeUtility.GetHomeBuildingCfgByType(p1.BuildType), p2, p1);
		if (homeBuildingActorNormal.gameObject.GetComponent<Collider>() == null)
		{
			homeBuildingActorNormal.gameObject.AddComponent<BoxCollider>();
		}
		return homeBuildingActorNormal;
	}
}
