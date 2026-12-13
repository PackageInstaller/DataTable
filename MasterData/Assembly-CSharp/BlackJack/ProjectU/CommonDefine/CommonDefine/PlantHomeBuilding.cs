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

	public PlantHomeBuilding(int _1, int _1, DateTime _1)
		: base(_1, _1, _1)
	{
		InitBuildingData();
	}

	public override void InitFromConfig(HomeBuildingType _1, params object[] _1)
	{
		base.InitFromConfig(_1, _1);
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

	public void InitPlantsData(List<PlantInfo> _1)
	{
		m_plants.Clear();
		m_plants.AddRange(_1);
	}

	public List<int> GetUnlockSeedIds()
	{
		return m_unlockSeedIds;
	}

	public bool IsLandUnlock(int _1)
	{
		if (_1 < GetUnlockLandCount())
		{
			return _1 >= 0;
		}
		return false;
	}

	public LandStateType GetLandState(int _1, DateTime _1)
	{
		if (!IsLandUnlock(_1))
		{
			return LandStateType.Lock;
		}
		PlantInfo plant = GetPlant(_1);
		if (plant == null)
		{
			return LandStateType.Unlock;
		}
		if (plant.IsRipe(_1))
		{
			return LandStateType.Ripe;
		}
		return LandStateType.Planting;
	}

	public IEnumerable<PlantInfo> GetPlants()
	{
		return m_plants;
	}

	public PlantInfo GetPlant(int _1)
	{
		foreach (PlantInfo plant in m_plants)
		{
			if (plant.Index == _1)
			{
				return plant;
			}
		}
		return null;
	}

	public void AddPlantInfo(PlantInfo _1)
	{
		if (_1 != null)
		{
			m_plants.Add(_1);
			SetDirty();
		}
	}

	public void RemovePlant(int _1)
	{
		for (int i = 0; i < m_plants.Count; i++)
		{
			if (m_plants.get_Item(i).Index == _1)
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

	public PlantSeedEventInfo GetCurrTimeSeedEvent(int _1, DateTime _1)
	{
		foreach (PlantSeedEventInfo seedEvent in m_seedEvents)
		{
			if (seedEvent.Index == _1 && _1 >= seedEvent.StartTime && _1 < seedEvent.EndTime)
			{
				return seedEvent;
			}
		}
		return null;
	}

	public void AddSeedEvent(IEnumerable<PlantSeedEventInfo> _1)
	{
		m_seedEvents.AddRange(_1);
		SetDirty();
	}

	public PlantSeedEventInfo GetSeedEvent(int _1, int _1)
	{
		foreach (PlantSeedEventInfo seedEvent in m_seedEvents)
		{
			if (seedEvent.Index == _1 && seedEvent.EventId == _1)
			{
				return seedEvent;
			}
		}
		return null;
	}

	public void SetSeedEventComplete(int _1, int _1)
	{
		foreach (PlantSeedEventInfo seedEvent in m_seedEvents)
		{
			if (seedEvent.Index == _1 && seedEvent.EventId == _1)
			{
				seedEvent.IsComplete = true;
				SetDirty();
				break;
			}
		}
	}

	public void RemoveSeedEvent(int _1)
	{
		for (int num = m_seedEvents.Count - 1; num >= 0; num--)
		{
			if (m_seedEvents.get_Item(num).Index == _1)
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
