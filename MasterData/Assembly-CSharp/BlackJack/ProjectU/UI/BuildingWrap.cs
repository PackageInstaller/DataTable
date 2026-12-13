using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public class BuildingWrap
{
	private List<BuildingSlotSetting> m_buildingSlotSettings = new List<BuildingSlotSetting>();

	private HomeBuildingFlowerPool m_homeBuildingFlower;

	private HomeBuildingFarm m_homeBuildingFarm;

	private List<HomeBuildingActorNormal> m_homeBuildingNor = new List<HomeBuildingActorNormal>();

	public void Init(List<BuildingSlotSetting> _1)
	{
		m_buildingSlotSettings.Clear();
		m_buildingSlotSettings.AddRange(_1);
		foreach (BuildingSlotSetting item in _1)
		{
			AddBuilding(item);
		}
	}

	public void AddBuilding(HomeBuildingType _1)
	{
		BuildingSlotSetting buildingSlotSetting = m_buildingSlotSettings.Find((BuildingSlotSetting buildingSlotSetting2) => buildingSlotSetting2.BuildType == _1);
		if (buildingSlotSetting == null)
		{
			Debug.LogError("AddBuilding buildingType error !!! ");
		}
		else
		{
			AddBuilding(buildingSlotSetting);
		}
	}

	public void AddBuilding(BuildingSlotSetting _1)
	{
		if (_1.BuildType == HomeBuildingType.HomeBuildingType_FlowerPool)
		{
			m_homeBuildingFlower = HomeBuildingFactory.CreateBuildByType(HomeBuildingType.HomeBuildingType_FlowerPool, _1) as HomeBuildingFlowerPool;
			return;
		}
		if (_1.BuildType == HomeBuildingType.HomeBuildingType_Plant)
		{
			m_homeBuildingFarm = HomeBuildingFactory.CreateBuildByType(HomeBuildingType.HomeBuildingType_Plant, _1) as HomeBuildingFarm;
			return;
		}
		HomeBuildingActorNormal homeBuildingActorNormal = HomeBuildingFactory.CreateBuildByType(_1.BuildType, _1) as HomeBuildingActorNormal;
		if (homeBuildingActorNormal != null)
		{
			m_homeBuildingNor.Add(homeBuildingActorNormal);
		}
	}

	public void Tick()
	{
		if (m_homeBuildingFlower != null)
		{
			m_homeBuildingFlower.Tick();
		}
		if (m_homeBuildingFarm != null)
		{
			m_homeBuildingFarm.Tick();
		}
		foreach (HomeBuildingActorNormal item in m_homeBuildingNor)
		{
			item.Tick();
		}
	}

	public void Clear()
	{
		foreach (HomeBuildingActorNormal item in m_homeBuildingNor)
		{
			item.Stop();
		}
		m_homeBuildingNor.Clear();
		if (m_homeBuildingFlower != null)
		{
			m_homeBuildingFlower.Stop();
			m_homeBuildingFlower = null;
		}
		if (m_homeBuildingFarm != null)
		{
			m_homeBuildingFarm.Stop();
			m_homeBuildingFarm = null;
		}
	}

	public bool RemoveBuildingByType(HomeBuildingType _1)
	{
		HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024HVD<HomeBuilding>(_1);
		return RemoveBuilding(homeBuilding);
	}

	public bool RemoveBuildingById(int _1)
	{
		HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024iVD<HomeBuilding>(_1);
		return RemoveBuilding(homeBuilding);
	}

	public bool RemoveBuilding(HomeBuilding _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.BuildingType == HomeBuildingType.HomeBuildingType_FlowerPool)
		{
			m_homeBuildingFlower.Stop();
			m_homeBuildingFlower = null;
		}
		else if (_1.BuildingType == HomeBuildingType.HomeBuildingType_Plant)
		{
			m_homeBuildingFarm.Stop();
			m_homeBuildingFarm = null;
		}
		else
		{
			HomeBuildingActorNormal homeBuildingActorNormal = m_homeBuildingNor.Find((HomeBuildingActorNormal homeBuildingActorNormal2) => homeBuildingActorNormal2.BuildingType == _1.BuildingType);
			if (homeBuildingActorNormal == null)
			{
				return false;
			}
			m_homeBuildingNor.Remove(homeBuildingActorNormal);
			homeBuildingActorNormal.Stop();
		}
		return true;
	}

	public HomeBuildingActorBase GetBuildingByType(HomeBuildingType _1)
	{
		switch (_1)
		{
		case HomeBuildingType.HomeBuildingType_FlowerPool:
			return m_homeBuildingFlower;
		case HomeBuildingType.HomeBuildingType_Plant:
			return m_homeBuildingFarm;
		default:
			foreach (HomeBuildingActorNormal item in m_homeBuildingNor)
			{
				if (item.BuildingType == _1)
				{
					return item;
				}
			}
			return null;
		}
	}
}
