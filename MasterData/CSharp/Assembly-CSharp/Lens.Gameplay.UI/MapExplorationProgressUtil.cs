using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.worldExplore;
using Lens.Gameplay.UI.worldExplore.ServerData;
using UnityEngine;

namespace Lens.Gameplay.UI;

public static class MapExplorationProgressUtil
{
	private const int ExploreTypeBigTrans = 1;

	private const int ExploreTypeBuild = 2;

	private const int ExploreTypeBigBoss = 3;

	private const int ExploreTypePhoto = 4;

	private const int ExploreTypeCommonPet = 5;

	private const int ExploreTypeLittleTrans = 6;

	private const int ExploreTypeSummary = 7;

	private const int ExploreTypeEliteBoss = 8;

	private const int ExploreTypeBigPet = 9;

	private const int FillerSpawner = 101;

	private const int FillerSingleCount = 201;

	private const int FillerCollectionBuilding = 301;

	public static bool TryGetAreaPercentText(int areaContextId, out string percentText)
	{
		percentText = string.Empty;
		if (!TryGetAreaProgress(areaContextId, out var _, out var percent))
		{
			return false;
		}
		string arg = $"{percent}%";
		percentText = TDWordsTable.Get("ui_explore_text_01", arg);
		return !string.IsNullOrEmpty(percentText);
	}

	public static bool TryGetAreaProgress(int areaContextId, out float fill, out int percent)
	{
		fill = 0f;
		percent = 0;
		if (areaContextId <= 0 || !TryResolveMapAndAreaId(areaContextId, out var mapId, out var areaId))
		{
			return false;
		}
		List<TDExplore> exploreRows = GetExploreRows(mapId, areaId);
		if (exploreRows == null || exploreRows.Count == 0)
		{
			return false;
		}
		int currentExp = 0;
		int totalExp = 0;
		foreach (TDExplore item in exploreRows)
		{
			AccumulateExploreRowExp(mapId, areaId, item, ref currentExp, ref totalExp);
		}
		if (totalExp <= 0)
		{
			return false;
		}
		fill = Mathf.Clamp01((float)currentExp / (float)totalExp);
		percent = Mathf.FloorToInt(fill * 100f);
		return true;
	}

	public static bool HasExploreConfig(int areaContextId)
	{
		if (areaContextId <= 0)
		{
			return false;
		}
		if (TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaContextId, showErrorTips: false).rowOffset == 0)
		{
			return false;
		}
		if (!TryResolveMapAndAreaId(areaContextId, out var mapId, out var areaId))
		{
			return false;
		}
		List<TDExplore> dataByMapId = TDExploreTable.GetDataByMapId(mapId);
		if (dataByMapId == null || dataByMapId.Count == 0)
		{
			return false;
		}
		foreach (TDExplore item in dataByMapId)
		{
			if (item.areaid == areaId)
			{
				return true;
			}
		}
		return false;
	}

	private static bool TryResolveMapAndAreaId(int areaContextId, out int mapId, out int areaId)
	{
		mapId = 0;
		areaId = 0;
		if (areaContextId <= 0)
		{
			return false;
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaContextId, showErrorTips: false);
		if (data.rowOffset == 0 || data.mainArea == 0)
		{
			return false;
		}
		TDWorldArea data2 = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(data.mainArea, showErrorTips: false);
		if (data2.rowOffset == 0 || data2.mainArea != 0)
		{
			return false;
		}
		mapId = ((data.sceneId > 0) ? data.sceneId : areaContextId);
		areaId = areaContextId;
		return mapId > 0;
	}

	private static List<TDExplore> GetExploreRows(int mapId, int areaId)
	{
		List<TDExplore> dataByMapId = TDExploreTable.GetDataByMapId(mapId);
		if (areaId <= 0)
		{
			return dataByMapId;
		}
		List<TDExplore> list = new List<TDExplore>();
		if (dataByMapId == null)
		{
			return list;
		}
		foreach (TDExplore item in dataByMapId)
		{
			if (item.areaid == areaId)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static void AccumulateExploreRowExp(int mapId, int areaId, TDExplore explore, ref int currentExp, ref int totalExp)
	{
		int exploreexp = explore.exploreexp;
		if (exploreexp > 0)
		{
			switch (explore.exploreType)
			{
			case 1:
			case 2:
			case 3:
			case 5:
			case 6:
			case 8:
			case 9:
				AccumulateExploreMissionRowExp(explore, exploreexp, ref currentExp, ref totalExp);
				break;
			case 7:
				AccumulateSummaryRowExp(mapId, areaId, explore, exploreexp, ref currentExp, ref totalExp);
				break;
			default:
				AccumulateMissionCountRowExp(mapId, areaId, explore, exploreexp, ref currentExp, ref totalExp);
				break;
			}
		}
	}

	private static void AccumulateExploreMissionRowExp(TDExplore explore, int expPerUnit, ref int currentExp, ref int totalExp)
	{
		totalExp += expPerUnit;
		if (TryGetMissionNum(explore.id, out var num, out var complete) && (complete || num > 0))
		{
			currentExp += expPerUnit;
		}
	}

	private static void AccumulateSummaryRowExp(int mapId, int areaId, TDExplore explore, int expPerUnit, ref int currentExp, ref int totalExp)
	{
		if (explore.filler == 101)
		{
			int num = CalculateTargetNum(mapId, explore, areaId);
			if (num > 0)
			{
				totalExp += num * expPerUnit;
				TryGetMissionNum(explore.id, out var num2);
				currentExp += Mathf.Clamp(num2, 0, num) * expPerUnit;
			}
		}
	}

	private static void AccumulateMissionCountRowExp(int mapId, int areaId, TDExplore explore, int expPerUnit, ref int currentExp, ref int totalExp)
	{
		int safeTargetNum = GetSafeTargetNum(mapId, explore, areaId);
		if (safeTargetNum > 0)
		{
			totalExp += safeTargetNum * expPerUnit;
			TryGetMissionNum(explore.id, out var num);
			currentExp += Mathf.Clamp(num, 0, safeTargetNum) * expPerUnit;
		}
	}

	private static bool TryGetMissionNum(int exploreId, out int num)
	{
		bool complete;
		return TryGetMissionNum(exploreId, out num, out complete);
	}

	private static bool TryGetMissionNum(int exploreId, out int num, out bool complete)
	{
		num = 0;
		complete = false;
		ExplorationMissionInfoData explorationMissionInfoData = StoreManager.GetStore<WorldExploreStore>()?.GetMissionInfoById(exploreId);
		if (explorationMissionInfoData == null)
		{
			return false;
		}
		num = explorationMissionInfoData.num;
		complete = explorationMissionInfoData.complete;
		return true;
	}

	private static int GetSafeTargetNum(int mapId, TDExplore explore, int areaId)
	{
		int num = CalculateTargetNum(mapId, explore, areaId);
		if (num > 0)
		{
			return num;
		}
		return Mathf.Max(1, explore.fillercount);
	}

	private static int CalculateTargetNum(int mapId, TDExplore explore, int areaId)
	{
		return explore.filler switch
		{
			101 => CalculateSpawnerTargetNum(mapId, explore.fillerspawner, areaId), 
			301 => CalculateCollectionBuildingTargetNum(mapId, explore.fillerspawner), 
			_ => explore.fillercount, 
		};
	}

	internal static int CountSpawnerTargetNum(int mapId, IReadOnlyList<int> objectTypeIds, int areaId)
	{
		if (mapId <= 0 || objectTypeIds == null || objectTypeIds.Count == 0)
		{
			return 0;
		}
		int[] array = null;
		if (areaId > 0)
		{
			List<int> list = TDWorldAreaTable.CollectFirstLevelSubAreaWithChildren(mapId, areaId);
			if (list.Count > 0)
			{
				array = list.ToArray();
			}
		}
		int num = 0;
		foreach (int objectTypeId in objectTypeIds)
		{
			List<int> list2 = ((array != null) ? AzurWorld.service.map.GetObjectsIdByType(mapId, (EWorldObjectType)objectTypeId, array) : AzurWorld.service.map.GetObjectsIdByType(mapId, (EWorldObjectType)objectTypeId));
			if (list2 != null)
			{
				num += list2.Count;
			}
		}
		return num;
	}

	private static int CalculateSpawnerTargetNum(int mapId, List<int> objectTypeIds, int areaId)
	{
		return CountSpawnerTargetNum(mapId, objectTypeIds, areaId);
	}

	private static int CalculateCollectionBuildingTargetNum(int mapId, List<int> filterData)
	{
		if (filterData == null || filterData.Count == 0)
		{
			return 0;
		}
		int num = filterData.get_Item(0);
		int num2 = 0;
		foreach (KeyValuePair<int, TDHomeCollectionWorld> item in TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance())
		{
			TDHomeCollectionWorld value = item.Value;
			if (value.collectionType == num)
			{
				TDDomain data = TDBaseTable<TDDomainTable, TDDomain, int>.GetData(value.domainId);
				if (data.rowOffset != 0 && data.sceneId == mapId)
				{
					num2++;
				}
			}
		}
		return num2;
	}
}
