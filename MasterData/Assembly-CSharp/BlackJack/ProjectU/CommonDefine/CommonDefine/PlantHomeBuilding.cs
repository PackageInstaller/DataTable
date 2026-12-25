using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class PlantHomeBuilding : HomeBuilding, IPlantHomeBuilding, IHomeBuilding
{
	private List<PlantInfo> m_plants = new List<PlantInfo>();

	private List<int> m_unlockSeedIds = new List<int>();

	private List<PlantSeedEventInfo> m_seedEvents = new List<PlantSeedEventInfo>();

	public PlantHomeBuilding()
	{
	}

	public PlantHomeBuilding(int p1, int p2, DateTime p3)
		: base(p1, p2, p3)
	{
		InitBuildingData();
	}

	public override void InitFromConfig(HomeBuildingType p1, params object[] p2)
	{
		base.InitFromConfig(p1, p2);
		InitBuildingData();
	}

	public void InitBuildingData()
	{
		foreach (KeyValuePair<int, ConfigDataHomeBuildingPlantLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingPlantLevelInfo())
		{
			if (item.Key > Level)
			{
				continue;
			}
			foreach (int unlockSeed in item.Value.UnlockSeeds)
			{
				if (!m_unlockSeedIds.Contains(unlockSeed))
				{
					m_unlockSeedIds.Add(unlockSeed);
				}
			}
		}
	}

	public void InitPlantsData(List<PlantInfo> p1)
	{
		m_plants.Clear();
		m_plants.AddRange(p1);
	}

	public List<int> GetUnlockSeedIds()
	{
		return m_unlockSeedIds;
	}

	public bool IsLandUnlock(int p1)
	{
		if (p1 < GetUnlockLandCount())
		{
			return p1 >= 0;
		}
		return false;
	}

	public LandStateType GetLandState(int p1, DateTime p2)
	{
		if (!IsLandUnlock(p1))
		{
			return LandStateType.Lock;
		}
		PlantInfo plant = GetPlant(p1);
		if (plant == null)
		{
			return LandStateType.Unlock;
		}
		if (plant.IsRipe(p2))
		{
			return LandStateType.Ripe;
		}
		return LandStateType.Planting;
	}

	public IEnumerable<PlantInfo> GetPlants()
	{
		return m_plants;
	}

	public PlantInfo GetPlant(int p1)
	{
		foreach (PlantInfo plant in m_plants)
		{
			if (plant.Index == p1)
			{
				return plant;
			}
		}
		return null;
	}

	public void AddPlantInfo(PlantInfo p1)
	{
		if (p1 != null)
		{
			m_plants.Add(p1);
			SetDirty();
		}
	}

	public void RemovePlant(int p1)
	{
		for (int i = 0; i < m_plants.Count; i++)
		{
			if (m_plants.get_Item(i).Index == p1)
			{
				m_plants.RemoveAt(i);
				SetDirty();
				break;
			}
		}
	}

	public List<PlantSeedEventInfo> GetSeedEventInfos()
	{
		return m_seedEvents;
	}

	public PlantSeedEventInfo GetCurrTimeSeedEvent(int p1, DateTime p2)
	{
		foreach (PlantSeedEventInfo seedEvent in m_seedEvents)
		{
			if (seedEvent.Index == p1 && p2 >= seedEvent.StartTime && p2 < seedEvent.EndTime)
			{
				return seedEvent;
			}
		}
		return null;
	}

	public void AddSeedEvent(IEnumerable<PlantSeedEventInfo> p1)
	{
		m_seedEvents.AddRange(p1);
		SetDirty();
	}

	public PlantSeedEventInfo GetSeedEvent(int p1, int p2)
	{
		foreach (PlantSeedEventInfo seedEvent in m_seedEvents)
		{
			if (seedEvent.Index == p1 && seedEvent.EventId == p2)
			{
				return seedEvent;
			}
		}
		return null;
	}

	public void SetSeedEventComplete(int p1, int p2)
	{
		foreach (PlantSeedEventInfo seedEvent in m_seedEvents)
		{
			if (seedEvent.Index == p1 && seedEvent.EventId == p2)
			{
				seedEvent.IsComplete = true;
				SetDirty();
				break;
			}
		}
	}

	public void RemoveSeedEvent(int p1)
	{
		for (int num = m_seedEvents.Count - 1; num >= 0; num--)
		{
			if (m_seedEvents.get_Item(num).Index == p1)
			{
				m_seedEvents.RemoveAt(num);
			}
		}
		SetDirty();
	}

	public int GetUnlockLandCount()
	{
		return ConfigDataLoader.Instance.GetConfigDataHomeBuildingPlantLevelInfo(Level)?.UnlockLandCount ?? 0;
	}

	public override void OnHomeBuildingUpgradeCompleted()
	{
		base.OnHomeBuildingUpgradeCompleted();
		ConfigDataHomeBuildingPlantLevelInfo configDataHomeBuildingPlantLevelInfo = ConfigDataLoader.Instance.GetConfigDataHomeBuildingPlantLevelInfo(Level);
		if (configDataHomeBuildingPlantLevelInfo != null)
		{
			m_unlockSeedIds.AddRange(configDataHomeBuildingPlantLevelInfo.UnlockSeeds);
			SetDirty();
		}
	}
}
