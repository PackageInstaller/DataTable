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

	public CookingHomeBuilding(int p1, int p2, DateTime p3)
		: base(p1, p2, p3)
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

	public bool IsFoodUnlock(int p1)
	{
		return UnlockFoodIds.Contains(p1);
	}

	public bool IsDeliciousFoodUnlock(int p1)
	{
		if (!IsDeliciousFood(p1))
		{
			return false;
		}
		int baseFoodId = GetBaseFoodId(p1);
		return IsPreciousUnlockedDelicious(baseFoodId);
	}

	public bool CanAutoCookFood(int p1)
	{
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == p1);
		Debug.Assert(foodInfo != null);
		int knackCount = ConfigDataLoader.Instance.GetConfigDataFoodInfo(p1).KnackCount;
		return foodInfo.KnackCount >= knackCount;
	}

	public bool CanAutoCookDeliciousFood(int p1)
	{
		if (!IsDeliciousFoodUnlock(p1))
		{
			return false;
		}
		int baseFoodId = GetBaseFoodId(p1);
		FoodInfo foodInfo = GetFoodInfo(baseFoodId);
		if (foodInfo.KnackCount < foodInfo.Conf.KnackCount)
		{
			return false;
		}
		return true;
	}

	public int GetFoodKnackCount(int p1)
	{
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == p1);
		Debug.Assert(foodInfo != null);
		return foodInfo.KnackCount;
	}

	public IEnumerable<int> GetAllUnlockFoodIds()
	{
		return UnlockFoodIds;
	}

	public int GetEnergyByChangeKnackVal(int p1, int p2)
	{
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(p1);
		int result = 0;
		foreach (Count2EnergyVal item in configDataFoodInfo.FoodQuality)
		{
			if (item.Count <= p2 && result <= item.Count)
			{
				result = item.Count;
			}
		}
		return configDataFoodInfo.FoodQuality.Find((Count2EnergyVal count2EnergyVal) => count2EnergyVal.Count == result).EnergyVal;
	}

	public void AddUnlockSeasoning(HomeCookingSeasoningType p1)
	{
		UnlockSeasoningTypes.Add(p1);
		SetDirty();
	}

	public IEnumerable<HomeCookingSeasoningType> GetAllUnlockSeasoning()
	{
		return UnlockSeasoningTypes;
	}

	public bool IsSeasoningsUnlocked(List<HomeCookingSeasoningType> p1)
	{
		return p1.Intersect(UnlockSeasoningTypes).Count() == p1.Count;
	}

	public void AddUnlockFood(int p1)
	{
		UnlockFoodIds.Add(p1);
		FoodInfos.Add(new FoodInfo
		{
			Id = p1
		});
		SetDirty();
	}

	public int GetResultFoodIdByMaterialFoodIdAndSeasonings(int p1, List<HomeCookingSeasoningType> p2 = null)
	{
		if (IsDeliciousFood(p1))
		{
			return p1;
		}
		if (p2 == null)
		{
			return p1;
		}
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(p1);
		Debug.Assert(configDataFoodInfo != null);
		int deliciousFoodId = configDataFoodInfo.DeliciousFoodId;
		if (!configDataFoodInfo.NeedSeasoningSequqnce.SequenceEqual(p2))
		{
			return p1;
		}
		return deliciousFoodId;
	}

	public bool IsPreciousUnlockedDelicious(int p1)
	{
		if (IsDeliciousFood(p1))
		{
			return true;
		}
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == p1);
		Debug.Assert(foodInfo != null);
		return foodInfo.IsPreviousUnlockedDelicious;
	}

	public void SetUnlockedDeliciousStatus(int p1, bool p2)
	{
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == p1);
		Debug.Assert(foodInfo != null);
		foodInfo.IsPreviousUnlockedDelicious = p2;
		SetDirty();
	}

	public int GetDailyCookingDeliciousCount()
	{
		return DailyCookingDeliciousCount;
	}

	public bool CanCookDeliciousFood(int p1 = 1)
	{
		return GetCookDeliciousFoodCountDailyLimit() >= DailyCookingDeliciousCount + p1;
	}

	public int GetCookDeliciousFoodCountDailyLimit()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeCookingDelicousDailyLimit);
	}

	public IEnumerable<HomeCookingSeasoningType> GetCorrectSelectSeasonings(int p1)
	{
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == p1);
		if (foodInfo != null)
		{
			return foodInfo.CorrectSelectSeasonings;
		}
		return Enumerable.Empty<HomeCookingSeasoningType>();
	}

	public bool IsFoodSeasoningsAllCorrectSelect(int p1)
	{
		return FoodInfos.Find((FoodInfo foodInfo) => foodInfo.Id == p1)?.IsFoodSeasoningsAllCorrectSelect() ?? false;
	}

	public void InitSelfData(IEnumerable<FoodInfo> p1, IEnumerable<int> p2, IEnumerable<HomeCookingSeasoningType> p3, int p4, DateTime p5)
	{
		FoodInfos.AddRange(p1);
		UnlockFoodIds.AddRange(p2);
		UnlockSeasoningTypes.AddRange(p3);
		DailyCookingDeliciousCount = p4;
		LastGameCookingTime = p5;
	}

	public void AddFoodKnack(int p1, int p2)
	{
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == p1);
		Debug.Assert(foodInfo != null);
		foodInfo.KnackCount += p2;
		SetDirty();
	}

	public void OnDailyCookingDeliciousLimitRefresh()
	{
		DailyCookingDeliciousCount = 0;
		SetDirty();
	}

	public void SetDailyCookingDeliciousCount(int p1)
	{
		DailyCookingDeliciousCount = p1;
		SetDirty();
	}

	public void TryUpdateCorrectSelectSeasonings(int p1, IList<HomeCookingSeasoningType> p2)
	{
		FoodInfo foodInfo = FoodInfos.Find((FoodInfo foodInfo2) => foodInfo2.Id == p1);
		if (foodInfo != null && foodInfo.TryUpdateCorrectSelectSeasonings(p2))
		{
			SetDirty();
		}
	}

	public void SetLastGameCookingCompletedTime(DateTime p1)
	{
		if (!(p1 == LastGameCookingTime))
		{
			LastGameCookingTime = p1;
			SetDirty();
		}
	}

	public bool IsDeliciousFood(int p1)
	{
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(p1);
		if (configDataFoodInfo == null)
		{
			return false;
		}
		return configDataFoodInfo.DeliciousFoodId == 0;
	}

	public FoodInfo GetFoodInfo(int p1)
	{
		return FoodInfos.Find((FoodInfo foodInfo) => foodInfo.Id == p1);
	}

	public int GetBaseFoodId(int p1)
	{
		if (IsDeliciousFood(p1))
		{
			return ConfigDataLoader.Instance.GetConfigDataFoodInfo(p1).BaseFoodId;
		}
		return p1;
	}

	public override void InitFromConfig(HomeBuildingType p1, params object[] p2)
	{
		base.InitFromConfig(p1);
		ConfigDataHomeBuildingLevelInfo configDataHomeBuildingLevelInfo = GetConfig().BuildingLevelInfos.Find((ConfigDataHomeBuildingLevelInfo configDataHomeBuildingLevelInfo2) => configDataHomeBuildingLevelInfo2.Level == Level);
		if (configDataHomeBuildingLevelInfo == null)
		{
			DebugUtility._0024WDb("Cooking building init from config failed, config not found");
			Debug.Assert(configDataHomeBuildingLevelInfo != null);
			return;
		}
		foreach (HomeBuildingFunctionInfo function in configDataHomeBuildingLevelInfo.Functions)
		{
			if (function.FuncType == HomeBuildingFuncType.HomeBuildingFuncType_UnlockCookingSeasoning)
			{
				if (!Enum.IsDefined(typeof(HomeCookingSeasoningType), function.P1))
				{
					DebugUtility._0024WDb("Cooking building init from config failed, config error, HomeCookingSeasoningType not defined, HomeCookingSeasoningType = " + function.P1);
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
