using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public sealed class CookingHomeBuilding : HomeBuilding, ICookingHomeBuilding, IHomeBuilding
{
	public List<FoodInfo> FoodInfos { get; }

	public List<int> UnlockFoodIds { get; }

	private List<HomeCookingSeasoningType> UnlockSeasoningTypes { get; }

	public int DailyCookingDeliciousCount { get; private set; }

	public DateTime LastGameCookingTime { get; private set; }

	public CookingHomeBuilding(int _1, int _1, DateTime _1)
		: base(_1, _1, _1)
	{
		FoodInfos = new List<FoodInfo>();
		UnlockFoodIds = new List<int>();
		UnlockSeasoningTypes = new List<HomeCookingSeasoningType>();
	}

	public CookingHomeBuilding()
	{
		FoodInfos = new List<FoodInfo>();
		UnlockFoodIds = new List<int>();
		new Dictionary<int, int>();
		UnlockSeasoningTypes = new List<HomeCookingSeasoningType>();
	}

	public bool IsFoodUnlock(int _1)
	{
		return UnlockFoodIds.Contains(_1);
	}

	public bool IsDeliciousFoodUnlock(int _1)
	{
		if (!IsDeliciousFood(_1))
		{
			return false;
		}
		int baseFoodId = GetBaseFoodId(_1);
		return IsPreciousUnlockedDelicious(baseFoodId);
	}

	public bool CanAutoCookFood(int _1)
	{
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == _1);
		Debug.Assert(foodInfo != null);
		int knackCount = ConfigDataLoader.Instance.GetConfigDataFoodInfo(_1).KnackCount;
		return foodInfo.KnackCount >= knackCount;
	}

	public bool CanAutoCookDeliciousFood(int _1)
	{
		if (!IsDeliciousFoodUnlock(_1))
		{
			return false;
		}
		int baseFoodId = GetBaseFoodId(_1);
		FoodInfo foodInfo = GetFoodInfo(baseFoodId);
		if (foodInfo.KnackCount < foodInfo.Conf.KnackCount)
		{
			return false;
		}
		return true;
	}

	public int GetFoodKnackCount(int _1)
	{
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == _1);
		Debug.Assert(foodInfo != null);
		return foodInfo.KnackCount;
	}

	public IEnumerable<int> GetAllUnlockFoodIds()
	{
		return UnlockFoodIds;
	}

	public int GetEnergyByChangeKnackVal(int _1, int _1)
	{
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(_1);
		int result = 0;
		foreach (Count2EnergyVal item in configDataFoodInfo.FoodQuality)
		{
			if (item.Count <= _1 && result <= item.Count)
			{
				result = item.Count;
			}
		}
		return configDataFoodInfo.FoodQuality.Find((Count2EnergyVal count2EnergyVal) => count2EnergyVal.Count == result).EnergyVal;
	}

	public void AddUnlockSeasoning(HomeCookingSeasoningType _1)
	{
		UnlockSeasoningTypes.Add(_1);
		SetDirty();
	}

	public IEnumerable<HomeCookingSeasoningType> GetAllUnlockSeasoning()
	{
		return UnlockSeasoningTypes;
	}

	public bool IsSeasoningsUnlocked(List<HomeCookingSeasoningType> _1)
	{
		return _1.Intersect(UnlockSeasoningTypes).Count() == _1.Count;
	}

	public void AddUnlockFood(int _1)
	{
		UnlockFoodIds.Add(_1);
		FoodInfos.Add(new FoodInfo
		{
			Id = _1
		});
		SetDirty();
	}

	public int GetResultFoodIdByMaterialFoodIdAndSeasonings(int _1, List<HomeCookingSeasoningType> _1 = null)
	{
		if (IsDeliciousFood(_1))
		{
			return _1;
		}
		if (_1 == null)
		{
			return _1;
		}
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(_1);
		Debug.Assert(configDataFoodInfo != null);
		int deliciousFoodId = configDataFoodInfo.DeliciousFoodId;
		if (!configDataFoodInfo.NeedSeasoningSequqnce.SequenceEqual(_1))
		{
			return _1;
		}
		return deliciousFoodId;
	}

	public bool IsPreciousUnlockedDelicious(int _1)
	{
		if (IsDeliciousFood(_1))
		{
			return true;
		}
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == _1);
		Debug.Assert(foodInfo != null);
		return foodInfo.IsPreviousUnlockedDelicious;
	}

	public void SetUnlockedDeliciousStatus(int _1, bool _1)
	{
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == _1);
		Debug.Assert(foodInfo != null);
		foodInfo.IsPreviousUnlockedDelicious = _1;
		SetDirty();
	}

	public int GetDailyCookingDeliciousCount()
	{
		return DailyCookingDeliciousCount;
	}

	public bool CanCookDeliciousFood(int _1 = 1)
	{
		return GetCookDeliciousFoodCountDailyLimit() >= DailyCookingDeliciousCount + _1;
	}

	public int GetCookDeliciousFoodCountDailyLimit()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeCookingDelicousDailyLimit);
	}

	public IEnumerable<HomeCookingSeasoningType> GetCorrectSelectSeasonings(int _1)
	{
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == _1);
		if (foodInfo != null)
		{
			return foodInfo.CorrectSelectSeasonings;
		}
		return Enumerable.Empty<HomeCookingSeasoningType>();
	}

	public bool IsFoodSeasoningsAllCorrectSelect(int _1)
	{
		return FoodInfos.Find((FoodInfo foodInfo) => foodInfo.Id == _1)?.IsFoodSeasoningsAllCorrectSelect() ?? false;
	}

	public void InitSelfData(IEnumerable<FoodInfo> _1, IEnumerable<int> _1, IEnumerable<HomeCookingSeasoningType> _1, int _1, DateTime _1)
	{
		FoodInfos.AddRange(_1);
		UnlockFoodIds.AddRange(_1);
		UnlockSeasoningTypes.AddRange(_1);
		DailyCookingDeliciousCount = _1;
		LastGameCookingTime = _1;
	}

	public void AddFoodKnack(int _1, int _1)
	{
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == _1);
		Debug.Assert(foodInfo != null);
		foodInfo.KnackCount += _1;
		SetDirty();
	}

	public void OnDailyCookingDeliciousLimitRefresh()
	{
		DailyCookingDeliciousCount = 0;
		SetDirty();
	}

	public void SetDailyCookingDeliciousCount(int _1)
	{
		DailyCookingDeliciousCount = _1;
		SetDirty();
	}

	public void TryUpdateCorrectSelectSeasonings(int _1, IList<HomeCookingSeasoningType> _1)
	{
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == _1);
		if (foodInfo != null && foodInfo.TryUpdateCorrectSelectSeasonings(_1))
		{
			SetDirty();
		}
	}

	public void SetLastGameCookingCompletedTime(DateTime _1)
	{
		if (!(_1 == LastGameCookingTime))
		{
			LastGameCookingTime = _1;
			SetDirty();
		}
	}

	public bool IsDeliciousFood(int _1)
	{
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(_1);
		if (configDataFoodInfo == null)
		{
			return false;
		}
		return configDataFoodInfo.DeliciousFoodId == 0;
	}

	public FoodInfo GetFoodInfo(int _1)
	{
		return FoodInfos.Find((FoodInfo foodInfo) => foodInfo.Id == _1);
	}

	public int GetBaseFoodId(int _1)
	{
		if (IsDeliciousFood(_1))
		{
			return ConfigDataLoader.Instance.GetConfigDataFoodInfo(_1).BaseFoodId;
		}
		return _1;
	}

	public override void InitFromConfig(HomeBuildingType _1, params object[] _1)
	{
		base.InitFromConfig(_1);
		ConfigDataHomeBuildingLevelInfo configDataHomeBuildingLevelInfo = GetConfig().BuildingLevelInfos.Find((ConfigDataHomeBuildingLevelInfo configDataHomeBuildingLevelInfo2) => configDataHomeBuildingLevelInfo2.Level == Level);
		if (configDataHomeBuildingLevelInfo == null)
		{
			DebugUtility._0024Pdb("Cooking building init from config failed, config not found");
			Debug.Assert(configDataHomeBuildingLevelInfo != null);
			return;
		}
		foreach (HomeBuildingFunctionInfo function in configDataHomeBuildingLevelInfo.Functions)
		{
			if (function.FuncType == HomeBuildingFuncType.HomeBuildingFuncType_UnlockCookingSeasoning)
			{
				if (!Enum.IsDefined(typeof(HomeCookingSeasoningType), function.P1))
				{
					DebugUtility._0024Pdb("Cooking building init from config failed, config error, HomeCookingSeasoningType not defined, HomeCookingSeasoningType = " + function.P1);
				}
				else
				{
					UnlockSeasoningTypes.Add((HomeCookingSeasoningType)function.P1);
				}
			}
		}
		SetDirty();
	}

	public override void OnHomeBuildingUpgradeCompleted()
	{
		base.OnHomeBuildingUpgradeCompleted();
		if (GetConfig().BuildingLevelInfos.Count < Level)
		{
			return;
		}
		foreach (HomeBuildingFunctionInfo item in ConfigDataLoader.Instance.GetHomeBuildingFunctionInfosByLevel(HomeBuildingType.HomeBuildingType_Cook, Level))
		{
			if (item.FuncType == HomeBuildingFuncType.HomeBuildingFuncType_UnlockCookingSeasoning)
			{
				int p = item.P1;
				UnlockSeasoningTypes.Add((HomeCookingSeasoningType)p);
			}
		}
		SetDirty();
	}
}
