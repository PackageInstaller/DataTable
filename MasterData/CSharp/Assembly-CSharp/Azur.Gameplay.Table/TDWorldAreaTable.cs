using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDWorldAreaTable : TDBaseTable<TDWorldAreaTable, TDWorldArea, int>
{
	private Dictionary<int, List<int>> sceneDatas;

	private Dictionary<int, List<int>> sceneDatasNoMainArea;

	protected override string tableName => "world_area";

	protected override string fingerprint => "abb71d484d230b9bf621764f4c887cad";

	protected override void ClearExtend()
	{
		TDWorldAreaExtend.ClearCache();
	}

	private void InintSceneDatas()
	{
		if (TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().sceneDatas != null)
		{
			return;
		}
		TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().sceneDatas = new Dictionary<int, List<int>>();
		Dictionary<int, List<int>> dictionary = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().sceneDatas;
		foreach (KeyValuePair<int, TDWorldArea> item in TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance())
		{
			TDWorldArea value = item.Value;
			if (!dictionary.TryGetValue(value.sceneId, out var value2))
			{
				dictionary.set_Item(value.sceneId, value2 = new List<int>());
			}
			if (!value2.Contains(value.id))
			{
				value2.Add(value.id);
			}
		}
	}

	public static List<int> GetAllArea(int sceneId)
	{
		TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().InintSceneDatas();
		TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().sceneDatas.TryGetValue(sceneId, out var value);
		return value;
	}

	public static int GetAreaIdByWorldFilterMarkId(int sceneId, int worldFilterMarkId)
	{
		if (sceneId <= 0 || worldFilterMarkId <= 0)
		{
			return 0;
		}
		List<int> allArea = GetAllArea(sceneId);
		if (allArea == null)
		{
			return 0;
		}
		foreach (int item in allArea)
		{
			TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(item);
			if (data.rowOffset != 0 && data.worldfiltermarkid == worldFilterMarkId)
			{
				return data.id;
			}
		}
		return 0;
	}

	private void InintSceneDatasNoMainArea()
	{
		if (TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().sceneDatasNoMainArea != null)
		{
			return;
		}
		TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().sceneDatasNoMainArea = new Dictionary<int, List<int>>();
		Dictionary<int, List<int>> dictionary = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().sceneDatasNoMainArea;
		foreach (KeyValuePair<int, TDWorldArea> item in TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance())
		{
			TDWorldArea value = item.Value;
			if (value.mainArea == 0)
			{
				if (!dictionary.TryGetValue(value.sceneId, out var value2))
				{
					dictionary.set_Item(value.sceneId, value2 = new List<int>());
				}
				if (!value2.Contains(value.id))
				{
					value2.Add(value.id);
				}
			}
		}
	}

	public static List<int> GetAllAreaNoMainArea(int sceneId)
	{
		TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().InintSceneDatasNoMainArea();
		if (TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().sceneDatasNoMainArea == null)
		{
			MJLog.LogError("[TDWorldArea] 场景字典为空, 需要重新处理!", ELogModule.WorldArea);
			TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().sceneDatasNoMainArea = new Dictionary<int, List<int>>();
		}
		if (TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().sceneDatasNoMainArea.TryGetValue(sceneId, out var value))
		{
			if (value == null)
			{
				MJLog.LogError("[TDWorldArea] 场景列表数据为空, 获取列表为空, 需要检查数据!", ELogModule.WorldArea);
			}
			else
			{
				value.Sort();
			}
		}
		return value;
	}

	public static Vector2 GetMapOffset(TDWorldArea areaData)
	{
		List<float> mapOffset = areaData.mapOffset;
		return new Vector2(mapOffset.get_Item(0), mapOffset.get_Item(1));
	}

	public static Vector2 GetMapSizeV3(TDWorldArea areaData)
	{
		List<float> mapSize = areaData.mapSize;
		return new Vector2(mapSize.get_Item(0), mapSize.get_Item(1));
	}

	public static List<float> GetMapSize(TDWorldArea areaData)
	{
		return areaData.mapSize;
	}

	public static bool GetIsCut(TDWorldArea areaData)
	{
		return areaData.cellInfo.Count > 0;
	}

	public static Vector2 GetMiniMapResolution(TDWorldArea areaData)
	{
		List<int> miniMapResolution = areaData.miniMapResolution;
		return new Vector2(miniMapResolution.get_Item(0), miniMapResolution.get_Item(1));
	}

	public static float GetSceneToMapScale(TDWorldArea areaData)
	{
		return GetMapSize(areaData).get_Item(0) / areaData.sceneSize.get_Item(0);
	}

	public static float GetSceneToMiniMapScale(TDWorldArea areaData)
	{
		return GetMiniMapResolution(areaData).get_Item(0) / areaData.sceneSize.get_Item(0);
	}

	public static float GetMapMaxScale(float scale)
	{
		float num = 5f / 54f;
		float num2 = 1f / (num * scale);
		if (num2 < 1.5f)
		{
			num2 = 1.5f;
		}
		return num2;
	}

	public static Vector2 GetRowAndColumn(TDWorldArea areaData)
	{
		float x = areaData.cellInfo.get_Item(0);
		float y = areaData.cellInfo.get_Item(1);
		return new Vector2(x, y);
	}

	public static float GetDefaultScale(TDWorldArea areaData)
	{
		List<float> mapSize = GetMapSize(areaData);
		float num = Mathf.Min(mapSize.get_Item(0), mapSize.get_Item(1));
		return Mathf.Min(1f, 2048f / num);
	}

	public static int CalculateBelongArea(int sceneId, Vector3 position, bool needHeightCheck = false, bool needMainArea = true)
	{
		return CalculateBelongAreaInternal(sceneId, position, needHeightCheck, needMainArea, ignoreMultiPlayerCityArea: false);
	}

	public static int CalculateBelongAreaIgnoreMultiPlayerCity(int sceneId, Vector3 position, bool needHeightCheck = false, bool needMainArea = true)
	{
		return CalculateBelongAreaInternal(sceneId, position, needHeightCheck, needMainArea, ignoreMultiPlayerCityArea: true);
	}

	private static int CalculateBelongAreaInternal(int sceneId, Vector3 position, bool needHeightCheck, bool needMainArea, bool ignoreMultiPlayerCityArea)
	{
		List<int> allArea = GetAllArea(sceneId);
		if (allArea == null)
		{
			return -1;
		}
		float num = float.MaxValue;
		int num2 = -1;
		for (int i = 0; i < allArea.Count; i++)
		{
			int num3 = allArea.get_Item(i);
			TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(num3);
			if ((!ignoreMultiPlayerCityArea || data.isMultiPlayerCity != 1) && data.IsInArea(position, needHeightCheck))
			{
				float num4 = data.AABBArea();
				if (!(num4 >= num))
				{
					num = num4;
					num2 = num3;
				}
			}
		}
		if (needMainArea)
		{
			TDWorldArea data2 = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(num2);
			if (data2.mainArea <= 0)
			{
				return num2;
			}
			return data2.mainArea;
		}
		return num2;
	}

	public static List<int> GetMainAndFirstLevelSubAreaIds(int sceneId)
	{
		List<int> list = new List<int>();
		List<int> allArea = GetAllArea(sceneId);
		if (allArea == null || allArea.Count == 0)
		{
			return list;
		}
		foreach (int item in allArea)
		{
			if (TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(item).mainArea <= 0)
			{
				list.Add(item);
			}
			else if (IsFirstLevelSubArea(item))
			{
				list.Add(item);
			}
		}
		list.Sort();
		return list;
	}

	public static List<int> GetMarkAreaShowIds(int sceneId)
	{
		List<int> list = new List<int>();
		List<int> allArea = GetAllArea(sceneId);
		if (allArea == null || allArea.Count == 0)
		{
			return list;
		}
		foreach (int item in allArea)
		{
			if (TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(item).markAreaShow == 1)
			{
				list.Add(item);
			}
		}
		list.Sort();
		return list;
	}

	public static bool IsFirstLevelSubArea(int areaId)
	{
		if (areaId <= 0)
		{
			return false;
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId);
		if (data.mainArea <= 0)
		{
			return false;
		}
		return TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(data.mainArea).mainArea <= 0;
	}

	public static bool IsSecondLevelSubArea(int areaId)
	{
		if (areaId <= 0)
		{
			return false;
		}
		return IsFirstLevelSubArea(TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId).mainArea);
	}

	public static List<int> CollectFirstLevelSubAreaWithChildren(int sceneId, int firstLevelSubAreaId)
	{
		List<int> list = new List<int>();
		if (firstLevelSubAreaId <= 0)
		{
			return list;
		}
		list.Add(firstLevelSubAreaId);
		if (!IsFirstLevelSubArea(firstLevelSubAreaId))
		{
			return list;
		}
		List<int> allArea = GetAllArea(sceneId);
		if (allArea == null)
		{
			return list;
		}
		foreach (int item in allArea)
		{
			TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(item, showErrorTips: false);
			if (data.rowOffset != 0 && data.mainArea == firstLevelSubAreaId)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static int GetRootMainAreaId(int areaId)
	{
		if (areaId <= 0)
		{
			return areaId;
		}
		int num = areaId;
		while (true)
		{
			TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(num);
			if (data.mainArea <= 0)
			{
				break;
			}
			num = data.mainArea;
		}
		return num;
	}

	public static int NormalizeToFirstLevelSubArea(int areaId, int whichLevel = 1)
	{
		int num = areaId;
		int num2 = 0;
		while (num > 0)
		{
			num2++;
			num = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(num).mainArea;
		}
		int num3 = num2 - whichLevel - 1;
		if (num3 <= 0)
		{
			return areaId;
		}
		num = areaId;
		for (int i = 0; i < num3; i++)
		{
			num = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(num).mainArea;
		}
		return num;
	}

	public static int QueryFirstLevelSubAreaId(int sceneId, int mainAreaId, Vector3 position, bool needHeightCheck = false)
	{
		if (mainAreaId <= 0 || sceneId <= 0)
		{
			return mainAreaId;
		}
		int num = CalculateBelongArea(sceneId, position, needHeightCheck, needMainArea: false);
		if (num <= 0)
		{
			return mainAreaId;
		}
		if (GetRootMainAreaId(num) != mainAreaId)
		{
			return mainAreaId;
		}
		if (num == mainAreaId)
		{
			return mainAreaId;
		}
		return NormalizeToFirstLevelSubArea(num);
	}

	public static int QuerySecondLevelSubAreaId(int sceneId, int mainAreaId, Vector3 position, bool needHeightCheck = false)
	{
		if (mainAreaId <= 0 || sceneId <= 0)
		{
			return mainAreaId;
		}
		int num = CalculateBelongArea(sceneId, position, needHeightCheck, needMainArea: false);
		if (num <= 0)
		{
			return mainAreaId;
		}
		if (GetRootMainAreaId(num) != mainAreaId)
		{
			return mainAreaId;
		}
		if (num == mainAreaId)
		{
			return mainAreaId;
		}
		return NormalizeToFirstLevelSubArea(num, 2);
	}

	public static int QuerySecondLevelSubAreaIdForFlymsg(int sceneId, int mainAreaId, Vector3 position, bool needHeightCheck = false)
	{
		if (mainAreaId <= 0 || sceneId <= 0)
		{
			return -1;
		}
		int num = CalculateBelongArea(sceneId, position, needHeightCheck, needMainArea: false);
		if (num <= 0)
		{
			return -1;
		}
		if (GetRootMainAreaId(num) != mainAreaId)
		{
			return -1;
		}
		if (num == mainAreaId)
		{
			return -1;
		}
		int num2 = NormalizeToFirstLevelSubArea(num, 2);
		if (!IsSecondLevelSubArea(num2))
		{
			return -1;
		}
		return num2;
	}

	public static bool IsPOI(int areaId)
	{
		return TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId).poi == 1;
	}

	public static bool GetUseMap(in TDWorldArea areaData)
	{
		return !areaData.areaMapVStr.IsNullOrEmpty();
	}

	public static bool GetHasMainArea(in TDWorldArea areaData)
	{
		return areaData.mainArea > 0;
	}

	public static float GetAreaHeight(in TDWorldArea areaData)
	{
		float num = areaData.height;
		if (num <= 0f)
		{
			num = 50f;
		}
		return num;
	}

	public static int GetCurSceneAreaListFirstId(int sceneId)
	{
		List<int> allArea = GetAllArea(sceneId);
		if (allArea == null || allArea.Count == 0)
		{
			return -1;
		}
		allArea.Sort();
		return allArea.get_Item(0);
	}

	protected override TDWorldArea OnGenData(TDWorldArea data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(29)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "sceneId", 2 },
			{ "teleportation", 3 },
			{ "type", 4 },
			{ "areaPos", 5 },
			{ "enterFocusPoint", 6 },
			{ "enterScale", 7 },
			{ "areaMap", 8 },
			{ "mapSize", 9 },
			{ "mapOffset", 10 },
			{ "mapRotation", 11 },
			{ "sceneSize", 12 },
			{ "vertices", 13 },
			{ "height", 14 },
			{ "cellInfo", 15 },
			{ "areaLevelCollectId", 16 },
			{ "northAngle", 17 },
			{ "miniMapResolution", 18 },
			{ "mapMaskIcon", 19 },
			{ "miniMapInitScale", 20 },
			{ "mainArea", 21 },
			{ "exp", 22 },
			{ "areaBorderLine", 23 },
			{ "isMultiPlayerCity", 24 },
			{ "markAreaShow", 25 },
			{ "poi", 26 },
			{ "multiPlayerCityName", 27 },
			{ "worldfiltermarkid", 28 }
		};
	}
}
