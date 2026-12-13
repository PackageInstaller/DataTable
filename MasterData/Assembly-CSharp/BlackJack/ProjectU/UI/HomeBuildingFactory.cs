using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class HomeBuildingFactory
{
	public static HomeBuildingActorBase CreateBuildByType(HomeBuildingType _1, BuildingSlotSetting _1)
	{
		switch (_1)
		{
		case HomeBuildingType.HomeBuildingType_MusicChange:
			return CreateBuildingActorForMusicGame(_1);
		case HomeBuildingType.HomeBuildingType_MusicGame:
			return CreateBuildingActorForBGM(_1);
		default:
		{
			HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024HVD<HomeBuilding>(_1);
			if (homeBuilding == null)
			{
				Debug.LogError("CreateBuildByType  info is null, type is : " + _1);
				return null;
			}
			return CreateBuild(homeBuilding, _1);
		}
		}
	}

	public static HomeBuildingActorBase CreateBuildById(int _1, BuildingSlotSetting _1)
	{
		return CreateBuildByType(ConfigDataLoader.Instance.GetConfigDataHomeBuildingInfo(_1).BuildingType, _1);
	}

	public static HomeBuildingActorBase CreateBuild(HomeBuilding _1, BuildingSlotSetting _1)
	{
		HomeBuildingActorBase homeBuildingActorBase = null;
		if (_1.GetConfig().BuildingType == HomeBuildingType.HomeBuildingType_Plant)
		{
			return HomeBuildingActorBase.Create<HomeBuildingFarm>(_1 as PlantHomeBuilding, _1);
		}
		if (_1.GetConfig().BuildingType == HomeBuildingType.HomeBuildingType_FlowerPool)
		{
			return HomeBuildingActorBase.Create<HomeBuildingFlowerPool>(_1 as FlowerPoolHomeBuilding, _1);
		}
		return HomeBuildingActorBase.Create<HomeBuildingActorNormal>(_1, _1);
	}

	public static HomeBuildingActorNormal CreateBuildingActorForMusicGame(BuildingSlotSetting _1)
	{
		string text = "Assets/GameProject/RuntimeAssets/Scenes/JiaYuan01Series/Props_ABS/Prefabs/JiaYuan01_Statue_Camp_01_Stc.prefab";
		HomeBuildingActorNormal homeBuildingActorNormal = HomeBuildingActorBase.Create<HomeBuildingActorNormal>(HomeUtility.GetHomeBuildingCfgByType(_1.BuildType), text, _1);
		if (homeBuildingActorNormal.gameObject.GetComponent<Collider>() == null)
		{
			homeBuildingActorNormal.gameObject.AddComponent<BoxCollider>();
		}
		return homeBuildingActorNormal;
	}

	public static HomeBuildingActorNormal CreateBuildingActorForBGM(BuildingSlotSetting _1)
	{
		string text = "Assets/GameProject/RuntimeAssets/Scenes/JiaYuan01Series/Props_ABS/Prefabs/JiaYuan01_Statue_Camp_04_Stc.prefab";
		HomeBuildingActorNormal homeBuildingActorNormal = HomeBuildingActorBase.Create<HomeBuildingActorNormal>(HomeUtility.GetHomeBuildingCfgByType(_1.BuildType), text, _1);
		if (homeBuildingActorNormal.gameObject.GetComponent<Collider>() == null)
		{
			homeBuildingActorNormal.gameObject.AddComponent<BoxCollider>();
		}
		return homeBuildingActorNormal;
	}
}
