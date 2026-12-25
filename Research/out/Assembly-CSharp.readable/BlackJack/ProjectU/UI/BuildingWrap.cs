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

	public void Init(List<BuildingSlotSetting> p1)
	{
		m_buildingSlotSettings.Clear();
		m_buildingSlotSettings.AddRange(p1);
		foreach (BuildingSlotSetting item in p1)
		{
			AddBuilding(item);
		}
	}

	public void AddBuilding(HomeBuildingType p1)
	{
		BuildingSlotSetting buildingSlotSetting = m_buildingSlotSettings.Find((BuildingSlotSetting buildingSlotSetting2) => buildingSlotSetting2.BuildType == p1);
		if (buildingSlotSetting == null)
		{
			Debug.LogError("AddBuilding buildingType error !!! ");
		}
		else
		{
			AddBuilding(buildingSlotSetting);
		}
	}

	public void AddBuilding(BuildingSlotSetting p1)
	{
		if (p1.BuildType == HomeBuildingType.HomeBuildingType_FlowerPool)
		{
			m_homeBuildingFlower = HomeBuildingFactory.CreateBuildByType(HomeBuildingType.HomeBuildingType_FlowerPool, p1) as HomeBuildingFlowerPool;
			return;
		}
		if (p1.BuildType == HomeBuildingType.HomeBuildingType_Plant)
		{
			m_homeBuildingFarm = HomeBuildingFactory.CreateBuildByType(HomeBuildingType.HomeBuildingType_Plant, p1) as HomeBuildingFarm;
			return;
		}
		HomeBuildingActorNormal homeBuildingActorNormal = HomeBuildingFactory.CreateBuildByType(p1.BuildType, p1) as HomeBuildingActorNormal;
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

	public bool RemoveBuildingByType(HomeBuildingType p1)
	{
		HomeBuilding p2 = GameStaticVar.gamePlayer._0024bce<HomeBuilding>(p1);
		return RemoveBuilding(p2);
	}

	public bool RemoveBuildingById(int p1)
	{
		HomeBuilding p2 = GameStaticVar.gamePlayer._0024Bce<HomeBuilding>(p1);
		return RemoveBuilding(p2);
	}

	public bool RemoveBuilding(HomeBuilding p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.BuildingType == HomeBuildingType.HomeBuildingType_FlowerPool)
		{
			m_homeBuildingFlower.Stop();
			m_homeBuildingFlower = null;
		}
		else if (p1.BuildingType == HomeBuildingType.HomeBuildingType_Plant)
		{
			m_homeBuildingFarm.Stop();
			m_homeBuildingFarm = null;
		}
		else
		{
			HomeBuildingActorNormal homeBuildingActorNormal = m_homeBuildingNor.Find((HomeBuildingActorNormal homeBuildingActorNormal2) => homeBuildingActorNormal2.BuildingType == p1.BuildingType);
			if (homeBuildingActorNormal == null)
			{
				return false;
			}
			m_homeBuildingNor.Remove(homeBuildingActorNormal);
			homeBuildingActorNormal.Stop();
		}
		return true;
	}

	public HomeBuildingActorBase GetBuildingByType(HomeBuildingType p1)
	{
		switch (p1)
		{
		case HomeBuildingType.HomeBuildingType_FlowerPool:
			return m_homeBuildingFlower;
		case HomeBuildingType.HomeBuildingType_Plant:
			return m_homeBuildingFarm;
		default:
			foreach (HomeBuildingActorNormal item in m_homeBuildingNor)
			{
				if (item.BuildingType == p1)
				{
					return item;
				}
			}
			return null;
		}
	}
}
