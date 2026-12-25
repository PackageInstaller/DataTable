using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public abstract class HomeBuilding : IHomeBuilding, IRectificationFuncParamProvider
{
	private ConfigDataHomeBuildingInfo m_config;

	private DateTime m_levelUpEndTime = DateTime.MinValue;

	public int Level { get; private set; }

	public int Id { get; private set; }

	public HomeBuildingType BuildingType => m_config.BuildingType;

	public DateTime LevelUpEndTime
	{
		get
		{
			return m_levelUpEndTime;
		}
		private set
		{
			m_levelUpEndTime = value;
		}
	}

	private event Action EventOnUpdate;

	protected HomeBuilding()
	{
	}

	protected HomeBuilding(int p1, int p2, DateTime p3)
	{
		Id = p1;
		Level = p2;
		m_levelUpEndTime = p3;
		m_config = ConfigDataLoader.Instance.GetConfigDataHomeBuildingInfo(p1);
	}

	public virtual void InitFromConfig(HomeBuildingType p1, params object[] p2)
	{
		int confIdByType = GetConfIdByType(p1);
		if (confIdByType != -1)
		{
			Id = confIdByType;
			m_config = ConfigDataLoader.Instance.GetConfigDataHomeBuildingInfo(confIdByType);
			if (GetConfig() != null)
			{
				Level = GetConfig().InitLevel;
			}
		}
	}

	public void InitFromGenerics(int p1, int p2, DateTime p3)
	{
		Id = p1;
		Level = p2;
		LevelUpEndTime = p3;
		m_config = ConfigDataLoader.Instance.GetConfigDataHomeBuildingInfo(p1);
	}

	public int GetId()
	{
		return Id;
	}

	public HomeBuildingType GetBuildingType()
	{
		return m_config.BuildingType;
	}

	public HomeBuildingState GetState(DateTime p1)
	{
		if (IsLevelUpTimeEnd(p1))
		{
			return HomeBuildingState.LevelUpTimeEnd;
		}
		if (IsInLevelUp())
		{
			return HomeBuildingState.InLevelUp;
		}
		if (Level == 0)
		{
			return HomeBuildingState.Unlock;
		}
		return HomeBuildingState.Normal;
	}

	public bool IsBuildingLevelMax()
	{
		return Level >= GetMaxLevel();
	}

	public bool IsAutoLevelMax()
	{
		ConfigDataHomeBuildingInfo config = GetConfig();
		if (config == null)
		{
			return false;
		}
		return config.InitLevel >= config.BuildingLevelInfos.Last().Level;
	}

	public ConfigDataHomeBuildingInfo GetConfig()
	{
		return ConfigDataLoader.Instance.GetConfigDataHomeBuildingInfo(GetId());
	}

	public int GetLevel()
	{
		return Level;
	}

	public bool IsInLevelUp()
	{
		return m_levelUpEndTime != DateTime.MinValue;
	}

	public DateTime GetLevelUpEndTime()
	{
		return m_levelUpEndTime;
	}

	public bool IsLevelUpTimeEnd(DateTime p1)
	{
		if (!IsInLevelUp())
		{
			return false;
		}
		return p1 >= GetLevelUpEndTime();
	}

	public void StartUpgrade(DateTime p1)
	{
		m_levelUpEndTime = p1;
		SetDirty();
	}

	public void UpgradeComplete()
	{
		Level++;
		m_levelUpEndTime = DateTime.MinValue;
		OnHomeBuildingUpgradeCompleted();
		SetDirty();
	}

	public void CancelUpgrade()
	{
		m_levelUpEndTime = DateTime.MinValue;
		SetDirty();
	}

	public void UpgradeToMax()
	{
		int maxLevel = GetMaxLevel();
		if (Level < maxLevel)
		{
			Level = maxLevel;
			m_levelUpEndTime = DateTime.MinValue;
			SetDirty();
		}
	}

	public void GmSetLevel(int p1)
	{
		if (p1 != Level)
		{
			Level = p1;
			m_levelUpEndTime = DateTime.MinValue;
			OnHomeBuildingUpgradeCompleted();
			SetDirty();
		}
	}

	public int GetMaxLevel()
	{
		return GetConfig().BuildingLevelInfos.Last().Level;
	}

	public virtual void OnHomeBuildingUpgradeCompleted()
	{
	}

	public virtual IEnumerable<RectificationParam> GetRectificationParams()
	{
		int level = Level;
		List<ConfigDataHomeBuildingLevelInfo> buildingLevelInfos = GetConfig().BuildingLevelInfos;
		if (level > buildingLevelInfos.Count || level < 1)
		{
			return ComponentConstDefine.Home.EmptyRectificationParams;
		}
		IEnumerable<HomeBuildingFunctionInfo> homeBuildingFunctionInfosByLevel = ConfigDataLoader.Instance.GetHomeBuildingFunctionInfosByLevel(GetBuildingType(), level);
		if (homeBuildingFunctionInfosByLevel == null)
		{
			DebugUtility._0024WDb("GetConfigDataBuildingLevelFuncInfo failed, ID={0}", Id);
			return ComponentConstDefine.Home.EmptyRectificationParams;
		}
		List<RectificationParam> p = null;
		foreach (HomeBuildingFunctionInfo item in homeBuildingFunctionInfosByLevel)
		{
			switch (item.FuncType)
			{
			case HomeBuildingFuncType.HomeBuildingFuncType_Regret:
				LogicTools._0024vhb(ref p);
				p.Add(new RectificationParam
				{
					Type = RectificationFunctionType.AddRegretChess,
					P1 = item.P1
				});
				break;
			case HomeBuildingFuncType.HomeBuildingFuncType_DelegateMission:
				LogicTools._0024vhb(ref p);
				p.Add(new RectificationParam
				{
					Type = RectificationFunctionType.AddDelegateSlotCount,
					P1 = item.P1
				});
				break;
			case HomeBuildingFuncType.HomeBuildingFuncType_SecretsDailySweep:
				LogicTools._0024vhb(ref p);
				p.Add(new RectificationParam
				{
					Type = RectificationFunctionType.AddSecretsSweepCount,
					P1 = item.P1
				});
				break;
			case HomeBuildingFuncType.HomeBuildingFuncType_Prestige:
				LogicTools._0024vhb(ref p);
				p.Add(new RectificationParam
				{
					Type = RectificationFunctionType.AddCurrencyDailyLimit,
					P1 = 6,
					P2 = item.P1
				});
				break;
			case HomeBuildingFuncType.HomeBuildingFuncType_Mountain:
				LogicTools._0024vhb(ref p);
				p.Add(new RectificationParam
				{
					Type = RectificationFunctionType.AddMountainBossFree,
					P1 = item.P1
				});
				break;
			case HomeBuildingFuncType.HomeBuildingFuncType_OldWorldCoin2:
				LogicTools._0024vhb(ref p);
				p.Add(new RectificationParam
				{
					Type = RectificationFunctionType.AddCurrencyDailyLimit,
					P1 = 34,
					P2 = item.P1
				});
				break;
			case HomeBuildingFuncType.HomeBuildingFuncType_EnergyBoxIncMaxLimit:
				LogicTools._0024vhb(ref p);
				p.Add(new RectificationParam
				{
					Type = RectificationFunctionType.AddEnergyBoxLimit,
					P1 = item.P1
				});
				break;
			}
		}
		if (p != null)
		{
			return p;
		}
		return ComponentConstDefine.Home.EmptyRectificationParams;
	}

	private int GetConfIdByType(HomeBuildingType p1)
	{
		if (p1 == HomeBuildingType.HomeBuildingType_None)
		{
			return 0;
		}
		foreach (KeyValuePair<int, ConfigDataHomeBuildingInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingInfo())
		{
			if (item.Value.BuildingType == p1)
			{
				return item.Value.ID;
			}
		}
		return -1;
	}

	protected void SetDirty()
	{
		if (EventOnUpdate != null)
		{
			EventOnUpdate();
		}
	}

	public void RegisterUpdateEvent(Action p1)
	{
		EventOnUpdate += p1;
	}
}
