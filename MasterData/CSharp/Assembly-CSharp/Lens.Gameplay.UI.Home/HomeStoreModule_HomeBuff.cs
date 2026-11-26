using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeStoreModule_HomeBuff : HomeStoreModuleBase
{
	private struct HomeTestBuff
	{
		public int buffId;

		public List<List<int>> conditions;

		public List<int> @params;
	}

	private enum LaborEfficiencyField
	{
		None,
		TimeReduct,
		SeedRecycle,
		SeedHarvest,
		WaterTimeReduct,
		AccessoryTimeReduct,
		GatherTimeReduct,
		EggTimeReduct,
		PastureTimeReduct
	}

	private struct LaborBuildContext
	{
		public bool hasValue;

		public int singleLaborType;

		public List<int> laborTypeList;
	}

	private Dictionary<int, Dictionary<int, int>> _petEggConfigId2PetEggHatchCondition;

	private readonly List<HomeTestBuff> _testBuffs = new List<HomeTestBuff>();

	private static readonly Dictionary<int, LaborEfficiencyField> LaborBuffId2ValueGetFunc = new Dictionary<int, LaborEfficiencyField>
	{
		{
			2011,
			LaborEfficiencyField.TimeReduct
		},
		{
			1011,
			LaborEfficiencyField.SeedRecycle
		},
		{
			1037,
			LaborEfficiencyField.SeedHarvest
		},
		{
			1013,
			LaborEfficiencyField.WaterTimeReduct
		},
		{
			2027,
			LaborEfficiencyField.AccessoryTimeReduct
		},
		{
			2001,
			LaborEfficiencyField.GatherTimeReduct
		},
		{
			4002,
			LaborEfficiencyField.EggTimeReduct
		},
		{
			3001,
			LaborEfficiencyField.PastureTimeReduct
		}
	};

	private static readonly Dictionary<int, string> BuildType2ValueGetFunc = new Dictionary<int, string>
	{
		{ 2, "timeReduct" },
		{ 8, "accessoryTimeReduct" },
		{ 10, "timeReduct" },
		{ 24, "gatherTimeReduct" },
		{ 55, "gatherTimeReduct" },
		{ 12, "eggTimeReduct" },
		{ 53, "pastureTimeReduct" }
	};

	private static readonly Dictionary<int, string> BuildType2ValueDecreaseKey = new Dictionary<int, string>
	{
		{ 2, "HOME_LABOR_PROCESS_DECREASE" },
		{ 8, "HOME_LABOR_PROCESS_DECREASE" },
		{ 10, "HOME_LABOR_PROCESS_DECREASE" },
		{ 24, "HOME_LABOR_GATHER_DECREASE" },
		{ 55, "HOME_LABOR_GATHER_DECREASE" },
		{ 12, "HOME_LABOR_EGG_DECREASE" },
		{ 53, "HOME_LABOR_PASTURE_DECREASE" }
	};

	private static readonly Dictionary<int, int> s_emptyConditions = new Dictionary<int, int>(0);

	private static readonly List<int> s_emptyIntList = new List<int>(0);

	private static readonly List<List<int>> s_emptyIntListList = new List<List<int>>(0);

	private readonly HomeBuffData _scratchBuffData = new HomeBuffData();

	private readonly List<List<int>> _scratchValueList = new List<List<int>>(8);

	private readonly List<int> _scratchSingleIntParam = new List<int>(1) { 0 };

	private readonly List<List<int>> _scratchSingleParamWrapper = new List<List<int>>(1);

	private readonly List<int> _scratchLaborRawValues = new List<int>(4);

	private readonly List<HomeBuildingBuffWorldItem> _scratchWildBuffItems = new List<HomeBuildingBuffWorldItem>(8);

	public override void OnInit()
	{
		InitPerfScratch();
	}

	public override void OnSyncHomeStore(SCHomeSync data)
	{
	}

	public float GetHomeCollectionTimeReduct(int homeCollectionId, ulong petGuid, int originTime, int productCollectionId = 0, uint planId = 0u)
	{
		float num = originTime;
		TDHomeBuildingHomecollection data = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(homeCollectionId);
		HomeStore store = StoreManager.GetStore<HomeStore>();
		List<RelatedWildCollectionInfo> list = store?.HomeCollectModule?.GetAllRelatedWildCollections(homeCollectionId);
		if (list != null)
		{
			int num2 = 0;
			for (int i = 0; i < list.Count; i++)
			{
				RelatedWildCollectionInfo relatedWildCollectionInfo = list.get_Item(i);
				if (!relatedWildCollectionInfo.isUnlocked)
				{
					continue;
				}
				WorldCollectBuildData worldCollectBuildData = store.WorldCollectModule.OnGetDataByCollectBuildId(relatedWildCollectionInfo.worldData.id);
				if (worldCollectBuildData == null)
				{
					continue;
				}
				TDHomeBuildingCollection data2 = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(worldCollectBuildData.BuildCollectionId);
				if (data2.id == 0 || data2.buffParamsId == null)
				{
					continue;
				}
				foreach (int item in data2.buffParamsId)
				{
					TDHomeBuffParams data3 = TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetData(item);
					if (data3.id == 0 || data3.buffId == null)
					{
						continue;
					}
					bool flag = false;
					foreach (int item2 in data3.buffId)
					{
						if (item2 == 2001)
						{
							flag = true;
							break;
						}
					}
					if (!flag || data3.buffCondition == null)
					{
						continue;
					}
					bool flag2 = false;
					bool flag3 = false;
					foreach (List<int> item3 in data3.buffCondition)
					{
						if (item3 != null && item3.Count >= 2 && item3.get_Item(0) == 2036)
						{
							flag2 = true;
							if (planId != 0 && item3.get_Item(1) == (int)planId)
							{
								flag3 = true;
								break;
							}
						}
					}
					if (flag2 && !flag3)
					{
						continue;
					}
					bool flag4 = false;
					foreach (List<int> item4 in data3.buffCondition)
					{
						if (item4 == null || item4.Count < 2)
						{
							continue;
						}
						if (item4.get_Item(0) == 2034)
						{
							if (TDHomeBuildingHomecollectionTable.GetDefaultHomeCollectionIdByGroupId(item4.get_Item(1)) == homeCollectionId)
							{
								flag4 = true;
								break;
							}
						}
						else if (item4.get_Item(0) == 2012)
						{
							if (productCollectionId != 0 && item4.get_Item(1) == productCollectionId)
							{
								flag4 = true;
								break;
							}
						}
						else if (item4.get_Item(0) == 2036 && planId != 0 && item4.get_Item(1) == (int)planId)
						{
							flag4 = true;
							break;
						}
					}
					if (!flag4 || data3.buffParams == null)
					{
						continue;
					}
					foreach (List<int> buffParam in data3.buffParams)
					{
						if (buffParam != null && buffParam.Count != 0)
						{
							num2 += buffParam.get_Item(0);
						}
					}
				}
			}
			if (num2 > 0)
			{
				num = Math.Max(num * (1f - (float)num2 / 10000f), 1f);
			}
		}
		if (petGuid != 0L)
		{
			int laborType = data.laborType;
			PetData pet = StoreManager.GetStore<PetStore>().GetPet(petGuid);
			List<laborInfo> laborInfoList = pet.GetLaborInfoList();
			bool flag5 = false;
			uint key = 0u;
			for (int j = 0; j < laborInfoList.Count; j++)
			{
				laborInfo laborInfo2 = laborInfoList.get_Item(j);
				if (laborInfo2.laborId == laborType)
				{
					flag5 = true;
					key = laborInfo2.laborGrade;
					break;
				}
			}
			if (flag5)
			{
				int num3 = TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetData((int)key).gatherTimeReduct;
				if (pet.satietyVal < TDGameTable.GetDataByDefaultInt("PET_HOME_TIRED_SATIETY", 0))
				{
					int intVal = TDGameTable.GetData("HOME_LABOR_GATHER_DECREASE").intVal;
					num3 -= intVal;
				}
				if (num3 < 0)
				{
					num3 = 0;
				}
				int num4 = num3 / 10000;
				num *= (float)(1 - num4);
			}
		}
		return num;
	}

	public HomeCollectionBuffContext PrepareBuffContext(int homeCollectionId, ulong petGuid, uint planId = 0u)
	{
		HomeCollectionBuffContext result = new HomeCollectionBuffContext
		{
			petTimeFactor = 1f
		};
		TDHomeBuildingHomecollection data = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(homeCollectionId);
		HomeStore store = StoreManager.GetStore<HomeStore>();
		List<RelatedWildCollectionInfo> list = store?.HomeCollectModule?.GetAllRelatedWildCollections(homeCollectionId);
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				RelatedWildCollectionInfo relatedWildCollectionInfo = list.get_Item(i);
				if (!relatedWildCollectionInfo.isUnlocked)
				{
					continue;
				}
				WorldCollectBuildData worldCollectBuildData = store.WorldCollectModule.OnGetDataByCollectBuildId(relatedWildCollectionInfo.worldData.id);
				if (worldCollectBuildData == null)
				{
					continue;
				}
				TDHomeBuildingCollection data2 = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(worldCollectBuildData.BuildCollectionId);
				if (data2.id == 0 || data2.buffParamsId == null)
				{
					continue;
				}
				foreach (int item in data2.buffParamsId)
				{
					TDHomeBuffParams data3 = TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetData(item);
					if (data3.id == 0 || data3.buffId == null)
					{
						continue;
					}
					bool flag = false;
					foreach (int item2 in data3.buffId)
					{
						if (item2 == 2001)
						{
							flag = true;
							break;
						}
					}
					if (!flag || data3.buffCondition == null)
					{
						continue;
					}
					bool flag2 = false;
					bool flag3 = false;
					foreach (List<int> item3 in data3.buffCondition)
					{
						if (item3 != null && item3.Count >= 2 && item3.get_Item(0) == 2036)
						{
							flag2 = true;
							if (planId != 0 && item3.get_Item(1) == (int)planId)
							{
								flag3 = true;
								break;
							}
						}
					}
					if (flag2 && !flag3)
					{
						continue;
					}
					int num = 0;
					if (data3.buffParams != null)
					{
						foreach (List<int> buffParam in data3.buffParams)
						{
							if (buffParam != null && buffParam.Count != 0)
							{
								num += buffParam.get_Item(0);
							}
						}
					}
					if (num == 0)
					{
						continue;
					}
					foreach (List<int> item4 in data3.buffCondition)
					{
						if (item4 == null || item4.Count < 2)
						{
							continue;
						}
						if (item4.get_Item(0) == 2034)
						{
							if (TDHomeBuildingHomecollectionTable.GetDefaultHomeCollectionIdByGroupId(item4.get_Item(1)) == homeCollectionId)
							{
								result.buildingWideWildBuffSum += num;
								break;
							}
							continue;
						}
						if (item4.get_Item(0) == 2012)
						{
							int key = item4.get_Item(1);
							if (result.productWildBuffSums == null)
							{
								result.productWildBuffSums = new Dictionary<int, int>();
							}
							if (result.productWildBuffSums.TryGetValue(key, out var value))
							{
								result.productWildBuffSums.set_Item(key, value + num);
							}
							else
							{
								result.productWildBuffSums.set_Item(key, num);
							}
							break;
						}
						if (item4.get_Item(0) == 2036)
						{
							result.buildingWideWildBuffSum += num;
							break;
						}
					}
				}
			}
		}
		if (petGuid != 0L)
		{
			int laborType = data.laborType;
			PetData pet = StoreManager.GetStore<PetStore>().GetPet(petGuid);
			List<laborInfo> laborInfoList = pet.GetLaborInfoList();
			bool flag4 = false;
			uint key2 = 0u;
			for (int j = 0; j < laborInfoList.Count; j++)
			{
				laborInfo laborInfo2 = laborInfoList.get_Item(j);
				if (laborInfo2.laborId == laborType)
				{
					flag4 = true;
					key2 = laborInfo2.laborGrade;
					break;
				}
			}
			if (flag4)
			{
				int num2 = TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetData((int)key2).gatherTimeReduct;
				if (pet.satietyVal < TDGameTable.GetDataByDefaultInt("PET_HOME_TIRED_SATIETY", 0))
				{
					int intVal = TDGameTable.GetData("HOME_LABOR_GATHER_DECREASE").intVal;
					num2 -= intVal;
				}
				if (num2 < 0)
				{
					num2 = 0;
				}
				int num3 = num2 / 10000;
				result.petTimeFactor = 1 - num3;
			}
		}
		return result;
	}

	public static float CalcTimeWithContext(int originTime, int productCollectionId, in HomeCollectionBuffContext ctx)
	{
		float num = originTime;
		int num2 = ctx.buildingWideWildBuffSum;
		if (ctx.productWildBuffSums != null && ctx.productWildBuffSums.TryGetValue(productCollectionId, out var value))
		{
			num2 += value;
		}
		if (num2 > 0)
		{
			num = Math.Max(num * (1f - (float)num2 / 10000f), 1f);
		}
		return num * ctx.petTimeFactor;
	}

	public string GetConditionTargetName(int conditionId, int targetId)
	{
		switch (conditionId)
		{
		case 1021:
		{
			TDHomeCropType data2 = TDBaseTable<TDHomeCropTypeTable, TDHomeCropType, int>.GetData(targetId);
			if (data2.id == 0)
			{
				return string.Empty;
			}
			return data2.cropType.value;
		}
		case 2011:
			foreach (KeyValuePair<int, TDHomeCollectionWorld> item in TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance())
			{
				TDHomeCollectionWorld value3 = item.Value;
				if (value3.groupId == targetId)
				{
					return value3.name.value;
				}
			}
			break;
		case 2021:
			foreach (KeyValuePair<int, TDHomeBuildingProduction> item2 in TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetInstance())
			{
				TDHomeBuildingProduction value = item2.Value;
				if (value.type == targetId)
				{
					TDHomeBuildingGroup data3 = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(value.id).groupId);
					string value2 = data3.homeBuffType.value;
					return (!string.IsNullOrEmpty(value2)) ? value2 : data3.name.value;
				}
			}
			break;
		case 2023:
		case 2024:
		case 2026:
		{
			TDElementType data4 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(targetId);
			if (data4.id == 0)
			{
				return string.Empty;
			}
			return data4.abbrName.value;
		}
		case 2025:
		{
			TDPetRace data = TDBaseTable<TDPetRaceTable, TDPetRace, int>.GetData(targetId);
			if (data.iD == 0)
			{
				return string.Empty;
			}
			return data.raceType.value;
		}
		}
		return string.Empty;
	}

	public Dictionary<int, int> GetCropCondition(int seedId)
	{
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(seedId);
		int value = 0;
		if (data.fieldType != null && data.fieldType.Count > 0)
		{
			value = data.fieldType.get_Item(0);
		}
		return new Dictionary<int, int>
		{
			{ 1011, value },
			{ 1021, data.cropType },
			{ 1022, seedId }
		};
	}

	public Dictionary<int, int> GetFieldCondition(int fieldType)
	{
		return new Dictionary<int, int> { { 1011, fieldType } };
	}

	public Dictionary<int, int> GetPetEggHatchCondition(int petEggConfigId)
	{
		if (_petEggConfigId2PetEggHatchCondition == null)
		{
			_petEggConfigId2PetEggHatchCondition = new Dictionary<int, Dictionary<int, int>>();
		}
		if (!_petEggConfigId2PetEggHatchCondition.TryGetValue(petEggConfigId, out var value))
		{
			TDPetEgg data = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData(petEggConfigId);
			value = new Dictionary<int, int> { { 2023, data.element } };
			_petEggConfigId2PetEggHatchCondition.set_Item(petEggConfigId, value);
		}
		return value;
	}

	public string GetDisplayValue(int buffId, float buffParsedValue, bool noDecimal = false)
	{
		switch ((HomeBuffValueType)TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetData(buffId).type)
		{
		case HomeBuffValueType.Normal:
			return buffParsedValue.ToString();
		case HomeBuffValueType.Percent:
			if (noDecimal)
			{
				float num = buffParsedValue * 100f;
				float num2 = (float)Math.Ceiling(num - num % 1f);
				float num3 = num % 1f - num % 1f % 0.1f;
				num = num2 + num3;
				return $"{num}%";
			}
			return $"{buffParsedValue * 100f}%";
		case HomeBuffValueType.Time:
			return TimeUtility.SecondToString(buffParsedValue);
		case HomeBuffValueType.PetCapture:
		{
			IReadOnlyList<IReadOnlyList<int>> readOnlyList = TDGameExtend.listListVal(TDGameTable.GetData("KIBO_CAPTURE_COEFFICIENT_POINT"));
			if (readOnlyList != null && readOnlyList.Count >= 2 && readOnlyList.get_Item(0).Count > 0 && readOnlyList.get_Item(1).Count > 0)
			{
				if (buffParsedValue < (float)readOnlyList.get_Item(0).get_Item(0))
				{
					return TDWordsTable.Get("KIBO_CAPTURE_COEFFICIENT_LOW_TEXT");
				}
				if (buffParsedValue < (float)readOnlyList.get_Item(1).get_Item(0))
				{
					return TDWordsTable.Get("KIBO_CAPTURE_COEFFICIENT_MEDIUM_TEXT");
				}
			}
			return TDWordsTable.Get("KIBO_CAPTURE_COEFFICIENT_HIGH_TEXT");
		}
		default:
			return buffParsedValue.ToString();
		}
	}

	public override void OnClear()
	{
		_petEggConfigId2PetEggHatchCondition?.Clear();
		ClearPerfScratch();
	}

	public float GetBuffValue(int buffId, Dictionary<int, int> conditions = null, in HomeGetBuffParam param = default(HomeGetBuffParam))
	{
		ResetScratchBuffData(buffId, conditions);
		ComputeBuffInto(_scratchBuffData, buffId, conditions, in param);
		return _scratchBuffData.buffValue;
	}

	public HomeBuffData GetBuff(int buffId, Dictionary<int, int> conditions = null, HomeGetBuffParam param = default(HomeGetBuffParam))
	{
		ResetScratchBuffData(buffId, conditions);
		ComputeBuffInto(_scratchBuffData, buffId, conditions, in param);
		if (TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetData(buffId).id == 0)
		{
			MJLog.LogError("配了不存在的buff{0}", buffId, ELogModule.Home);
		}
		return CloneBuffData(_scratchBuffData);
	}

	public float GetLaborBuffValue(int laborId, int laborGrade, int buffId)
	{
		if (LaborBuffId2ValueGetFunc.TryGetValue(buffId, out var value))
		{
			TDHomeLaborEfficiency data = TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetData(laborGrade);
			if (data.id == 0)
			{
				MJLog.LogError("[家园工种buff] homeLaborEfficiencyTpl没有此评分配置: {0}", laborGrade, ELogModule.Home);
				return 0f;
			}
			return GetLaborEfficiencyField(data, value);
		}
		return (float)Math.Floor(2.05 * ((double)((float)laborGrade / 100f) - 0.01) * ((double)((float)laborGrade / 100f) - 0.01) * 2000.0 + 2000.0);
	}

	private bool CheckIsLaborIdMatchBuild(int laborId, in LaborBuildContext laborTypeOfBuild)
	{
		if (!laborTypeOfBuild.hasValue)
		{
			return false;
		}
		if (laborTypeOfBuild.laborTypeList == null)
		{
			return laborId == laborTypeOfBuild.singleLaborType;
		}
		List<int> laborTypeList = laborTypeOfBuild.laborTypeList;
		for (int i = 0; i < laborTypeList.Count; i++)
		{
			if (laborId == laborTypeList.get_Item(i))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIsLaborIdMatchBuild(int laborId, object laborTypeOfBuild)
	{
		if (laborTypeOfBuild is int num)
		{
			return laborId == num;
		}
		if (laborTypeOfBuild is List<int> laborTypeList)
		{
			LaborBuildContext laborTypeOfBuild2 = new LaborBuildContext
			{
				hasValue = true,
				laborTypeList = laborTypeList
			};
			return CheckIsLaborIdMatchBuild(laborId, in laborTypeOfBuild2);
		}
		return false;
	}

	public List<HomeBuffData> GetWildBuffBuildList()
	{
		List<HomeBuffData> list = new List<HomeBuffData>();
		List<int> list2 = AzurWorld.HomeMgr.GetWildBuffBuildStore().OnGetHadBuildBuffBuildIdList();
		for (int i = 0; i < list2.Count; i++)
		{
			TDHomeBuildingBuffWorldTable.GetCurBuffList(TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetData(list2.get_Item(i)), _scratchWildBuffItems);
			for (int j = 0; j < _scratchWildBuffItems.Count; j++)
			{
				HomeBuildingBuffWorldItem homeBuildingBuffWorldItem = _scratchWildBuffItems.get_Item(j);
				bool flag = false;
				for (int k = 0; k < list.Count; k++)
				{
					HomeBuffData homeBuffData = list.get_Item(k);
					if (homeBuffData.buffId == homeBuildingBuffWorldItem.buffId && AreFlatConditionsEqual(homeBuffData.conditions, homeBuildingBuffWorldItem.buffCondition))
					{
						flag = true;
						MergeSingleParam(homeBuffData, homeBuildingBuffWorldItem.buffParam);
						break;
					}
				}
				if (!flag)
				{
					HomeBuffData homeBuffData2 = CreateInitBuffFromFlat(homeBuildingBuffWorldItem.buffId, homeBuildingBuffWorldItem.buffCondition);
					homeBuffData2.desc = homeBuildingBuffWorldItem.desc;
					MergeSingleParam(homeBuffData2, homeBuildingBuffWorldItem.buffParam);
					list.Add(homeBuffData2);
				}
			}
		}
		_scratchWildBuffItems.Clear();
		return list;
	}

	public HomeBuffData GetWildBuffBuildDataByBuffId(int buffId, Dictionary<int, int> buffCondition)
	{
		if (TryGetWildBuffValue(buffId, buffCondition, out var buffValue, out var matchedConditions))
		{
			HomeBuffData homeBuffData = CreateInitBuffFromDict(buffId, matchedConditions);
			homeBuffData.buffValue = buffValue;
			return homeBuffData;
		}
		return null;
	}

	public bool TryGetWildBuffValue(int buffId, Dictionary<int, int> buffCondition, out float buffValue, out Dictionary<int, int> matchedConditions)
	{
		buffValue = 0f;
		matchedConditions = null;
		if (buffCondition == null)
		{
			buffCondition = s_emptyConditions;
		}
		List<int> list = AzurWorld.HomeMgr.GetWildBuffBuildStore().OnGetHadBuildBuffBuildIdList();
		ResetScratchBuffData(buffId, buffCondition);
		for (int i = 0; i < list.Count; i++)
		{
			TDHomeBuildingBuffWorldTable.GetCurBuffList(TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetData(list.get_Item(i)), _scratchWildBuffItems);
			for (int j = 0; j < _scratchWildBuffItems.Count; j++)
			{
				HomeBuildingBuffWorldItem homeBuildingBuffWorldItem = _scratchWildBuffItems.get_Item(j);
				if (homeBuildingBuffWorldItem.buffId == buffId && AreFlatConditionsEqual(buffCondition, homeBuildingBuffWorldItem.buffCondition))
				{
					MergeSingleParam(_scratchBuffData, homeBuildingBuffWorldItem.buffParam);
					if (matchedConditions == null && homeBuildingBuffWorldItem.buffCondition != null && homeBuildingBuffWorldItem.buffCondition.Count > 0)
					{
						matchedConditions = ParseConditionFlatList(homeBuildingBuffWorldItem.buffCondition);
					}
				}
			}
		}
		_scratchWildBuffItems.Clear();
		buffValue = _scratchBuffData.buffValue;
		if (buffValue == 0f)
		{
			return matchedConditions != null;
		}
		return true;
	}

	public (bool isHadBuild, int buildId) GetIsHadWildBuffBuild(int collectionId, bool needDefaultBuffBuildId)
	{
		WildBuffBuildStore wildBuffBuildStore = AzurWorld.HomeMgr.GetWildBuffBuildStore();
		bool flag = wildBuffBuildStore.OnIsHadBuildByCollectId(collectionId);
		int item = 0;
		if (flag)
		{
			item = wildBuffBuildStore.OnGetBuffBuildIdByCollectId(collectionId);
		}
		else if (needDefaultBuffBuildId)
		{
			item = wildBuffBuildStore.OnGetInitBuffBuildIdByCollectId(collectionId);
		}
		return (isHadBuild: flag, buildId: item);
	}

	private static HomeBuffData CreateInitBuffFromDict(int buffId, Dictionary<int, int> conditions)
	{
		HomeBuffData homeBuffData = new HomeBuffData
		{
			buffId = buffId
		};
		if (conditions != null && conditions.Count > 0)
		{
			foreach (KeyValuePair<int, int> condition in conditions)
			{
				homeBuffData.conditions.set_Item(condition.Key, condition.Value);
			}
		}
		return homeBuffData;
	}

	private static HomeBuffData CreateInitBuffFromFlat(int buffId, List<int> flatCondition)
	{
		return CreateInitBuffFromDict(buffId, ParseConditionFlatList(flatCondition));
	}

	private void CollectAndMergeTest(HomeBuffData buffData, int buffId, Dictionary<int, int> conditions)
	{
		ClearScratchValueList();
		for (int i = 0; i < _testBuffs.Count; i++)
		{
			HomeTestBuff homeTestBuff = _testBuffs.get_Item(i);
			if (homeTestBuff.buffId == buffId && CheckBuffCondition(conditions, homeTestBuff.conditions, isOr: false))
			{
				_scratchValueList.Add(homeTestBuff.@params);
			}
		}
		MergeCollectedValues(buffData);
	}

	private void CollectAndMergePet(HomeBuffData buffData, int buffId, Dictionary<int, int> conditions, ulong petGuid)
	{
		ClearScratchValueList();
		_scratchLaborRawValues.Clear();
		CollectPetBuffValues(buffId, conditions, petGuid, out var sourceTalentId, out var sourcePetGuid, out var sourceLaborId);
		MergeCollectedValues(buffData);
		MergeLaborRawValues(buffData);
		AddPetSourceIfNeeded(buffData, sourceTalentId, sourcePetGuid, sourceLaborId);
	}

	private void CollectAndMergePetList(HomeBuffData buffData, int buffId, Dictionary<int, int> conditions, List<ulong> petGuids)
	{
		ClearScratchValueList();
		_scratchLaborRawValues.Clear();
		int sourceTalentId = 0;
		ulong sourcePetGuid = 0uL;
		int sourceLaborId = 0;
		for (int i = 0; i < petGuids.Count; i++)
		{
			CollectPetBuffValues(buffId, conditions, petGuids.get_Item(i), out var sourceTalentId2, out var sourcePetGuid2, out var sourceLaborId2);
			if (sourcePetGuid2 != 0L)
			{
				sourcePetGuid = sourcePetGuid2;
				sourceTalentId = sourceTalentId2;
				sourceLaborId = sourceLaborId2;
			}
		}
		MergeCollectedValues(buffData);
		MergeLaborRawValues(buffData);
		AddPetSourceIfNeeded(buffData, sourceTalentId, sourcePetGuid, sourceLaborId);
	}

	private static void AddPetSourceIfNeeded(HomeBuffData buffData, int sourceTalentId, ulong sourcePetGuid, int sourceLaborId)
	{
		if (sourcePetGuid != 0L || sourceTalentId != 0 || sourceLaborId != 0)
		{
			buffData.buffSource.Add(new HomeBuffSource
			{
				petGuid = sourcePetGuid,
				talentId = sourceTalentId,
				laborId = sourceLaborId
			});
		}
	}

	private void CollectPetBuffValues(int buffId, Dictionary<int, int> conditions, ulong petGuid, out int sourceTalentId, out ulong sourcePetGuid, out int sourceLaborId)
	{
		sourceTalentId = 0;
		sourcePetGuid = 0uL;
		sourceLaborId = 0;
		PetStore store = StoreManager.GetStore<PetStore>();
		HomeStore store2 = StoreManager.GetStore<HomeStore>();
		PetData pet = store.GetPet(petGuid);
		if (pet == null)
		{
			return;
		}
		for (int i = 0; i < pet.talentIds.Count; i++)
		{
			int num = (int)pet.talentIds.get_Item(i);
			TDHomeTalent data = TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetData(num);
			if (data.talentId == 0)
			{
				continue;
			}
			GetTalentBuffInfo(data, out var buffIds, out var buffParams, out var buffCondition, out var isOr);
			for (int j = 0; j < buffIds.Count; j++)
			{
				if (buffIds.get_Item(j) == buffId && CheckBuffCondition(conditions, buffCondition, isOr))
				{
					if (j < buffParams.Count)
					{
						_scratchValueList.Add(buffParams.get_Item(j));
					}
					sourceTalentId = num;
					sourcePetGuid = petGuid;
				}
			}
		}
		LaborBuildContext laborTypeOfBuild = ResolveLaborTypeOfBuild(petGuid, pet, store2);
		if (!laborTypeOfBuild.hasValue)
		{
			return;
		}
		List<laborInfo> laborInfoList = pet.GetLaborInfoList();
		for (int k = 0; k < laborInfoList.Count; k++)
		{
			laborInfo laborInfo2 = laborInfoList.get_Item(k);
			int laborId = (int)laborInfo2.laborId;
			if (!CheckIsLaborIdMatchBuild(laborId, in laborTypeOfBuild))
			{
				continue;
			}
			TDHomeLaborType data2 = TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetData(laborId);
			if (data2.id == 0 || data2.homeBuffId == null)
			{
				continue;
			}
			for (int l = 0; l < data2.homeBuffId.Count; l++)
			{
				int num2 = data2.homeBuffId.get_Item(l);
				if (num2 == buffId)
				{
					int laborGrade = (int)laborInfo2.laborGrade;
					_scratchLaborRawValues.Add((int)GetLaborBuffValue(laborId, laborGrade, num2));
					sourcePetGuid = petGuid;
					sourceLaborId = laborId;
				}
			}
		}
	}

	private static LaborBuildContext ResolveLaborTypeOfBuild(ulong petGuid, PetData petData, HomeStore homeStore)
	{
		uint workBuild = petData.workBuild;
		HomeBuildData buildData = homeStore.GetBuildData(workBuild);
		if (buildData != null)
		{
			int buildId = (int)buildData.buildId;
			if (buildData.GetBuildGroupId() == 2017)
			{
				HomeBuildAutoData auto = buildData.auto;
				if (auto != null)
				{
					if (auto.plantPetGuid == petGuid)
					{
						return new LaborBuildContext
						{
							hasValue = true,
							singleLaborType = 5
						};
					}
					if (auto.waterPetGuid == petGuid)
					{
						return new LaborBuildContext
						{
							hasValue = true,
							singleLaborType = 6
						};
					}
					if (auto.harvestPetGuid == petGuid)
					{
						return new LaborBuildContext
						{
							hasValue = true,
							singleLaborType = 5
						};
					}
				}
			}
			else
			{
				TDHomeBuildingProduction data = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData(buildId);
				if (data.id != 0)
				{
					return new LaborBuildContext
					{
						hasValue = true,
						laborTypeList = data.laborType
					};
				}
			}
		}
		else if (homeStore.HomeRanchDataDic != null)
		{
			foreach (KeyValuePair<uint, HomeRanchData> item in homeStore.HomeRanchDataDic)
			{
				if (item.Value.harvestPetGuid == petGuid)
				{
					return new LaborBuildContext
					{
						hasValue = true,
						singleLaborType = 9
					};
				}
			}
		}
		return default;
	}

	private void CollectAndMergePetTalent(HomeBuffData buffData, int buffId, Dictionary<int, int> conditions, List<int> talentIds)
	{
		ClearScratchValueList();
		for (int i = 0; i < talentIds.Count; i++)
		{
			TDHomeTalent data = TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetData(talentIds.get_Item(i));
			if (data.talentId == 0)
			{
				continue;
			}
			GetTalentBuffInfo(data, out var buffIds, out var buffParams, out var buffCondition, out var isOr);
			for (int j = 0; j < buffIds.Count; j++)
			{
				if (buffIds.get_Item(j) == buffId && CheckBuffCondition(conditions, buffCondition, isOr) && j < buffParams.Count)
				{
					_scratchValueList.Add(buffParams.get_Item(j));
				}
			}
		}
		MergeCollectedValues(buffData);
	}

	private void CollectAndMergeScience(HomeBuffData buffData, int buffId, Dictionary<int, int> conditions)
	{
		ClearScratchValueList();
		int num = 0;
		List<int> list = TechnologyStore.GetStore()?.getAllCurTechnologyList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				int num2 = list.get_Item(i);
				TDHomeTechnology data = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(num2);
				if (data.id == 0)
				{
					continue;
				}
				GetTechnologyBuffInfo(data, out var buffIds, out var buffParams, out var buffCondition, out var isOr);
				if (!CheckBuffCondition(conditions, buffCondition, isOr))
				{
					continue;
				}
				for (int j = 0; j < buffIds.Count; j++)
				{
					if (buffIds.get_Item(j) == buffId)
					{
						if (j < buffParams.Count)
						{
							_scratchValueList.Add(buffParams.get_Item(j));
						}
						if (num2 > num)
						{
							num = num2;
						}
					}
				}
			}
		}
		MergeCollectedValues(buffData);
		if (num != 0)
		{
			buffData.buffSource.Add(new HomeBuffSource
			{
				techId = num
			});
		}
	}

	private static void GetTalentBuffInfo(TDHomeTalent tpl, out List<int> buffIds, out List<List<int>> buffParams, out List<List<int>> buffCondition, out bool isOr)
	{
		buffIds = tpl.buffId ?? s_emptyIntList;
		buffParams = tpl.buffParams ?? s_emptyIntListList;
		buffCondition = tpl.buffCondition ?? s_emptyIntListList;
		isOr = tpl.buffConditionLogic == 2;
	}

	private static void GetTechnologyBuffInfo(TDHomeTechnology tpl, out List<int> buffIds, out List<List<int>> buffParams, out List<List<int>> buffCondition, out bool isOr)
	{
		buffIds = tpl.buffId ?? s_emptyIntList;
		buffParams = tpl.buffParams ?? s_emptyIntListList;
		buffCondition = tpl.buffCondition ?? s_emptyIntListList;
		isOr = tpl.buffConditionLogic == 2;
	}

	private void MergeBuffValue(HomeBuffData buffData, List<List<int>> valueList, HomeBuffMergeType? mergeTypeOverride, HomeBuffSource source)
	{
		if (valueList == null || valueList.Count == 0)
		{
			if (source != null)
			{
				buffData.buffSource.Add(source);
			}
			return;
		}
		TDHomeBuff data = TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetData(buffData.buffId);
		HomeBuffMergeType homeBuffMergeType = (HomeBuffMergeType)(((int?)mergeTypeOverride) ?? data.algorithmType);
		bool flag = data.type == 2;
		switch (homeBuffMergeType)
		{
		case HomeBuffMergeType.Bool:
		case HomeBuffMergeType.Add:
		case HomeBuffMergeType.Replace:
		{
			for (int j = 0; j < valueList.Count; j++)
			{
				List<int> list2 = valueList.get_Item(j);
				if (list2 != null && list2.Count != 0)
				{
					buffData.buffValue += (flag ? ((float)list2.get_Item(0) / 10000f) : ((float)list2.get_Item(0)));
				}
			}
			break;
		}
		case HomeBuffMergeType.Skill:
		{
			for (int l = 0; l < valueList.Count; l++)
			{
				List<int> list4 = valueList.get_Item(l);
				if (list4 != null)
				{
					if (flag && list4.Count > 0)
					{
						_scratchSingleIntParam.set_Item(0, (int)Math.Round((float)list4.get_Item(0) / 10000f));
						List<int> item = new List<int>(_scratchSingleIntParam);
						buffData.buffParams.Add(item);
					}
					else
					{
						buffData.buffParams.Add(list4);
					}
				}
			}
			break;
		}
		case HomeBuffMergeType.AddMul:
		{
			for (int m = 0; m < valueList.Count; m++)
			{
				List<int> list5 = valueList.get_Item(m);
				if (list5 != null && list5.Count != 0)
				{
					float num3 = (flag ? ((float)list5.get_Item(0) / 10000f) : ((float)list5.get_Item(0)));
					buffData.buffValue = (1f + buffData.buffValue) * (1f + num3) - 1f;
				}
			}
			break;
		}
		case HomeBuffMergeType.MinusMul:
		{
			for (int k = 0; k < valueList.Count; k++)
			{
				List<int> list3 = valueList.get_Item(k);
				if (list3 != null && list3.Count != 0)
				{
					float num2 = (flag ? ((float)list3.get_Item(0) / 10000f) : ((float)list3.get_Item(0)));
					buffData.buffValue = 1f - (1f - buffData.buffValue) * (1f - num2);
				}
			}
			break;
		}
		case HomeBuffMergeType.Min:
		{
			for (int i = 0; i < valueList.Count; i++)
			{
				List<int> list = valueList.get_Item(i);
				if (list != null && list.Count != 0)
				{
					float num = (flag ? ((float)list.get_Item(0) / 10000f) : ((float)list.get_Item(0)));
					if (buffData.buffValue == 0f)
					{
						buffData.buffValue = num;
					}
					else
					{
						buffData.buffValue = Math.Min(buffData.buffValue, num);
					}
				}
			}
			break;
		}
		}
		if (source != null)
		{
			buffData.buffSource.Add(source);
		}
	}

	private static bool CheckBuffCondition(Dictionary<int, int> conditions, List<List<int>> tplConditions, bool isOr)
	{
		if (tplConditions == null || tplConditions.Count == 0)
		{
			return true;
		}
		if (isOr)
		{
			for (int i = 0; i < tplConditions.Count; i++)
			{
				List<int> list = tplConditions.get_Item(i);
				if (list != null && list.Count >= 2 && list.get_Item(0) != 0 && conditions.TryGetValue(list.get_Item(0), out var value) && value == list.get_Item(1))
				{
					return true;
				}
			}
			return false;
		}
		for (int j = 0; j < tplConditions.Count; j++)
		{
			List<int> list2 = tplConditions.get_Item(j);
			if (list2 != null && list2.Count >= 2 && list2.get_Item(0) != 0 && (!conditions.TryGetValue(list2.get_Item(0), out var value2) || value2 != list2.get_Item(1)))
			{
				return false;
			}
		}
		return true;
	}

	private static Dictionary<int, int> ParseConditionFlatList(List<int> flatCondition)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (flatCondition == null)
		{
			return dictionary;
		}
		for (int i = 0; i + 1 < flatCondition.Count; i += 2)
		{
			dictionary.set_Item(flatCondition.get_Item(i), flatCondition.get_Item(i + 1));
		}
		return dictionary;
	}

	private static bool AreFlatConditionsEqual(Dictionary<int, int> dict, List<int> flatCondition)
	{
		if (flatCondition == null || flatCondition.Count == 0)
		{
			if (dict != null)
			{
				return dict.Count == 0;
			}
			return true;
		}
		if (dict == null)
		{
			return false;
		}
		if (dict.Count * 2 != flatCondition.Count)
		{
			return false;
		}
		for (int i = 0; i + 1 < flatCondition.Count; i += 2)
		{
			if (!dict.TryGetValue(flatCondition.get_Item(i), out var value) || value != flatCondition.get_Item(i + 1))
			{
				return false;
			}
		}
		return true;
	}

	private static float GetLaborEfficiencyField(TDHomeLaborEfficiency tpl, LaborEfficiencyField field)
	{
		return field switch
		{
			LaborEfficiencyField.TimeReduct => tpl.timeReduct, 
			LaborEfficiencyField.SeedRecycle => tpl.seedRecycle, 
			LaborEfficiencyField.SeedHarvest => tpl.seedHarvest, 
			LaborEfficiencyField.WaterTimeReduct => tpl.waterTimeReduct, 
			LaborEfficiencyField.AccessoryTimeReduct => tpl.accessoryTimeReduct, 
			LaborEfficiencyField.GatherTimeReduct => tpl.gatherTimeReduct, 
			LaborEfficiencyField.EggTimeReduct => tpl.eggTimeReduct, 
			LaborEfficiencyField.PastureTimeReduct => tpl.pastureTimeReduct, 
			_ => 0, 
		};
	}

	private static float GetLaborEfficiencyField(TDHomeLaborEfficiency tpl, string fieldName)
	{
		return fieldName switch
		{
			"timeReduct" => tpl.timeReduct, 
			"seedRecycle" => tpl.seedRecycle, 
			"seedHarvest" => tpl.seedHarvest, 
			"waterTimeReduct" => tpl.waterTimeReduct, 
			"accessoryTimeReduct" => tpl.accessoryTimeReduct, 
			"gatherTimeReduct" => tpl.gatherTimeReduct, 
			"eggTimeReduct" => tpl.eggTimeReduct, 
			"pastureTimeReduct" => tpl.pastureTimeReduct, 
			_ => 0, 
		};
	}

	public (int growTime, int preHarTime) GetCropGrowParam(int seedId, Dictionary<int, int> conditions, HomeGetBuffParam param = default(HomeGetBuffParam))
	{
		HomeCropGrowParamResult cropGrowParamTable = GetCropGrowParamTable(seedId, conditions, param);
		return (growTime: cropGrowParamTable.growTime, preHarTime: cropGrowParamTable.preHarTime);
	}

	public HomeCropGrowParamResult GetCropGrowParamTable(int seedId, Dictionary<int, int> conditions, HomeGetBuffParam param = default(HomeGetBuffParam))
	{
		float buffValue = GetBuffValue(1013, conditions, in param);
		int growTime = TDHomeSeedsTable.GetGrowTime(seedId);
		int harvestTime = TDHomeSeedsTable.GetHarvestTime(seedId);
		growTime = (int)Math.Floor((float)growTime * (1f - buffValue));
		harvestTime = (int)Math.Floor((float)harvestTime * (1f - buffValue));
		return new HomeCropGrowParamResult
		{
			growTime = growTime,
			preHarTime = harvestTime
		};
	}

	public int GetProductTplTime(int productId)
	{
		TDAccessoryProduct data = TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetData(productId);
		if (data.id != 0)
		{
			return data.time * 60;
		}
		TDProducts data2 = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId);
		if (data2.id != 0)
		{
			return data2.time;
		}
		return 0;
	}

	public int GetProductProduceTime(int productId, Dictionary<int, int> conditions, HomeGetBuffParam param = default(HomeGetBuffParam))
	{
		float buffValue = GetBuffValue(5007, conditions, in param);
		if (buffValue != 0f)
		{
			return (int)buffValue;
		}
		float num = GetBuffValue(2011, conditions, in param);
		int productTplTime = GetProductTplTime(productId);
		if (TryGetWildBuffValue(2011, conditions, out var buffValue2, out var _))
		{
			num += buffValue2;
		}
		float num2 = 0f;
		if (param.isProduct && productTplTime != 0)
		{
			float qualityTimeReduct = GetQualityTimeReduct(param, productTplTime);
			num2 = ((float)productTplTime - qualityTimeReduct) / (float)productTplTime;
		}
		float num3 = (float)productTplTime * (1f - num) * (1f - num2);
		int intVal = TDGameTable.GetData("HOME_PROCESS_PRODUCT_TIME").intVal;
		if (num3 <= (float)intVal)
		{
			num3 = intVal;
		}
		if (num3 < 1f && num3 > 0f)
		{
			num3 = 1f;
		}
		return (int)Math.Floor(num3);
	}

	public float GetPetEggHatchTimeValue(int petEggId, Dictionary<int, int> conditions, HomeGetBuffParam param = default(HomeGetBuffParam))
	{
		float num = GetBuffValue(4001, conditions, in param);
		if (TryGetWildBuffValue(4001, conditions, out var buffValue, out var _))
		{
			num += buffValue;
		}
		return num;
	}

	public float GetPetEggHatchTimePercent(int petEggId, Dictionary<int, int> conditions, HomeGetBuffParam param = default(HomeGetBuffParam))
	{
		float num = GetBuffValue(4002, conditions, in param);
		if (TryGetWildBuffValue(4002, conditions, out var buffValue, out var _))
		{
			num += buffValue;
		}
		return num;
	}

	public float GetPetEggHatchTimeReduct(HomeGetBuffParam param)
	{
		if (param.petGuid == 0L)
		{
			return 0f;
		}
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(param.petGuid);
		if (pet == null)
		{
			return 0f;
		}
		TDHomeLaborEfficiency data = TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetData(ResolveMatchedLaborGrade(pet, param.laborType, param.laborTypes));
		if (data.id == 0)
		{
			return 0f;
		}
		return (float)data.timeReduct / 10000f;
	}

	public int GetBuildingLaborBuffValue(int buildType, int laborGrade)
	{
		if (BuildType2ValueGetFunc.TryGetValue(buildType, out var value))
		{
			TDHomeLaborEfficiency data = TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetData(laborGrade);
			if (data.id == 0)
			{
				return 0;
			}
			float num = GetLaborEfficiencyField(data, value);
			if (value != "seedRecycle" && value != "seedHarvest")
			{
				num = (10000f / (10000f - num) - 1f) * 10000f;
			}
			return (int)Math.Floor(num);
		}
		return 0;
	}

	public int GetLaborBuffValueWithFunc(string funcName, int laborGrade)
	{
		if (string.IsNullOrEmpty(funcName))
		{
			return 0;
		}
		TDHomeLaborEfficiency data = TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetData(laborGrade);
		if (data.id == 0)
		{
			return 0;
		}
		return funcName switch
		{
			"TimeReduct" => data.timeReduct, 
			"SeedRecycle" => data.seedRecycle, 
			"SeedHarvest" => data.seedHarvest, 
			"WaterTimeReduct" => data.waterTimeReduct, 
			"AccessoryTimeReduct" => data.accessoryTimeReduct, 
			"GatherTimeReduct" => data.gatherTimeReduct, 
			"EggTimeReduct" => data.eggTimeReduct, 
			"PastureTimeReduct" => data.pastureTimeReduct, 
			_ => 0, 
		};
	}

	public float GetQualityTimeReduct(HomeGetBuffParam param, float finalTime)
	{
		if (param.petGuid == 0L)
		{
			return finalTime;
		}
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(param.petGuid);
		if (pet == null)
		{
			return finalTime;
		}
		int key = ResolveMatchedLaborGrade(pet, param.laborType, param.laborTypes);
		int buildType = param.buildType;
		if (buildType == 0 || !BuildType2ValueGetFunc.TryGetValue(buildType, out var value))
		{
			return finalTime;
		}
		TDHomeLaborEfficiency data = TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetData(key);
		if (data.id == 0)
		{
			return finalTime;
		}
		float num = GetLaborEfficiencyField(data, value);
		if (pet.satietyVal < (uint)TDGameTable.GetDataByDefaultInt("PET_HOME_TIRED_SATIETY", 0) && BuildType2ValueDecreaseKey.TryGetValue(buildType, out var value2))
		{
			num = num * (float)TDGameTable.GetData(value2).intVal / 10000f;
		}
		if (num < 0f)
		{
			num = 0f;
		}
		float num2 = num / 10000f;
		return finalTime - finalTime * num2;
	}

	private static int ResolveMatchedLaborGrade(PetData petData, int needLaborType, List<int> needLaborTypes)
	{
		int result = 0;
		List<laborInfo> laborInfoList = petData.GetLaborInfoList();
		for (int i = 0; i < laborInfoList.Count; i++)
		{
			laborInfo laborInfo2 = laborInfoList.get_Item(i);
			int laborId = (int)laborInfo2.laborId;
			bool flag = false;
			if (needLaborTypes != null && needLaborTypes.Count > 0)
			{
				for (int j = 0; j < needLaborTypes.Count; j++)
				{
					if (needLaborTypes.get_Item(j) == laborId)
					{
						flag = true;
						break;
					}
				}
			}
			else if (needLaborType != 0)
			{
				flag = laborId == needLaborType;
			}
			if (flag)
			{
				result = (int)laborInfo2.laborGrade;
			}
		}
		return result;
	}

	private void InitPerfScratch()
	{
		if (_scratchSingleParamWrapper.Count == 0)
		{
			_scratchSingleParamWrapper.Add(_scratchSingleIntParam);
		}
	}

	private void ResetScratchBuffData(int buffId, Dictionary<int, int> conditions)
	{
		_scratchBuffData.buffId = buffId;
		_scratchBuffData.buffValue = 0f;
		_scratchBuffData.desc = string.Empty;
		_scratchBuffData.conditions.Clear();
		if (conditions != null && conditions.Count > 0)
		{
			foreach (KeyValuePair<int, int> condition in conditions)
			{
				_scratchBuffData.conditions.set_Item(condition.Key, condition.Value);
			}
		}
		_scratchBuffData.buffParams.Clear();
		_scratchBuffData.buffSource.Clear();
	}

	private HomeBuffData CloneBuffData(HomeBuffData source)
	{
		HomeBuffData homeBuffData = new HomeBuffData
		{
			buffId = source.buffId,
			buffValue = source.buffValue,
			desc = source.desc
		};
		if (source.conditions.Count > 0)
		{
			foreach (KeyValuePair<int, int> condition in source.conditions)
			{
				homeBuffData.conditions.set_Item(condition.Key, condition.Value);
			}
		}
		for (int i = 0; i < source.buffParams.Count; i++)
		{
			homeBuffData.buffParams.Add(source.buffParams.get_Item(i));
		}
		for (int j = 0; j < source.buffSource.Count; j++)
		{
			homeBuffData.buffSource.Add(source.buffSource.get_Item(j));
		}
		return homeBuffData;
	}

	private void ComputeBuffInto(HomeBuffData buffData, int buffId, Dictionary<int, int> conditions, in HomeGetBuffParam param)
	{
		if (conditions == null)
		{
			conditions = s_emptyConditions;
		}
		if (TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetData(buffId).id == 0)
		{
			return;
		}
		CollectAndMergeTest(buffData, buffId, conditions);
		if (!param.isProduct)
		{
			if (param.petGuid != 0L)
			{
				CollectAndMergePet(buffData, buffId, conditions, param.petGuid);
			}
			else if (param.petGuids != null && param.petGuids.Count > 0)
			{
				CollectAndMergePetList(buffData, buffId, conditions, param.petGuids);
			}
		}
		if (param.talentIds != null && param.talentIds.Count > 0)
		{
			CollectAndMergePetTalent(buffData, buffId, conditions, param.talentIds);
		}
		CollectAndMergeScience(buffData, buffId, conditions);
	}

	private void ClearScratchValueList()
	{
		_scratchValueList.Clear();
	}

	private void MergeCollectedValues(HomeBuffData buffData)
	{
		if (_scratchValueList.Count != 0)
		{
			MergeBuffValue(buffData, _scratchValueList, null, null);
			_scratchValueList.Clear();
		}
	}

	private void MergeSingleParam(HomeBuffData buffData, List<int> param)
	{
		if (param != null && param.Count != 0)
		{
			_scratchValueList.Clear();
			_scratchValueList.Add(param);
			MergeBuffValue(buffData, _scratchValueList, null, null);
			_scratchValueList.Clear();
		}
	}

	private void MergeSingleRawValue(HomeBuffData buffData, int rawValue)
	{
		InitPerfScratch();
		_scratchSingleIntParam.set_Item(0, rawValue);
		MergeBuffValue(buffData, _scratchSingleParamWrapper, null, null);
	}

	private void MergeLaborRawValues(HomeBuffData buffData)
	{
		for (int i = 0; i < _scratchLaborRawValues.Count; i++)
		{
			MergeSingleRawValue(buffData, _scratchLaborRawValues.get_Item(i));
		}
		_scratchLaborRawValues.Clear();
	}

	private void ClearPerfScratch()
	{
		_scratchValueList.Clear();
		_scratchLaborRawValues.Clear();
		_scratchWildBuffItems.Clear();
		_scratchBuffData.conditions.Clear();
		_scratchBuffData.buffParams.Clear();
		_scratchBuffData.buffSource.Clear();
	}
}
