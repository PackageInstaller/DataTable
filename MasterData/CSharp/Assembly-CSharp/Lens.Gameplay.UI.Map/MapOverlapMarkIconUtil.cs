using System.Collections.Generic;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.UI.Map;

public static class MapOverlapMarkIconUtil
{
	private static bool IsExcludedFromOverlapMarkLogic(MapNodeBase node)
	{
		if (node == null)
		{
			return true;
		}
		mapSievingType type = (mapSievingType)node.type;
		if (type != mapSievingType.task && type != mapSievingType.taskNpc)
		{
			return type == mapSievingType.target;
		}
		return true;
	}

	public static void ApplyAndRefreshVisuals(Dictionary<mapSievingType, List<MapNodeBase>> nodeDic, MapBuilderData mapData)
	{
		if (nodeDic == null)
		{
			return;
		}
		List<MapNodeBase> list = new List<MapNodeBase>(256);
		foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item in nodeDic)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (MapNodeBase item2 in item.Value)
			{
				if (item2 != null)
				{
					list.Add(item2);
				}
			}
		}
		ApplySuppressionAndRefreshVisualsCore(list, mapData);
	}

	public static void ApplyAndRefreshVisualsForRadarNodes(IReadOnlyList<MapNodeBase> radarNodes, MapBuilderData mapData)
	{
		if (radarNodes != null && radarNodes.Count != 0)
		{
			ApplySuppressionAndRefreshVisualsCore(radarNodes, mapData);
		}
	}

	public static void ApplySuppressionFlags(Dictionary<mapSievingType, List<MapNodeBase>> nodeDic, MapBuilderData mapData)
	{
		if (nodeDic == null)
		{
			return;
		}
		List<MapNodeBase> list = new List<MapNodeBase>(256);
		foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item in nodeDic)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (MapNodeBase item2 in item.Value)
			{
				if (item2 != null)
				{
					list.Add(item2);
				}
			}
		}
		ApplySuppressionAndRefreshVisualsCore(list, mapData);
	}

	private static void ApplySuppressionAndRefreshVisualsCore(IReadOnlyList<MapNodeBase> allNodes, MapBuilderData mapData)
	{
		for (int i = 0; i < allNodes.Count; i++)
		{
			MapNodeBase mapNodeBase = allNodes.get_Item(i);
			if (mapNodeBase != null)
			{
				mapNodeBase.overlapIconSuppressed = false;
			}
		}
		if (mapData == null)
		{
			for (int j = 0; j < allNodes.Count; j++)
			{
				allNodes.get_Item(j)?.RefreshOverlapMarkIconVisual();
			}
			return;
		}
		int sceneId = mapData.sceneId;
		Dictionary<(int, int), List<MapNodeBase>> dictionary = new Dictionary<(int, int), List<MapNodeBase>>(64);
		for (int k = 0; k < allNodes.Count; k++)
		{
			MapNodeBase mapNodeBase2 = allNodes.get_Item(k);
			if (mapNodeBase2 != null && !(mapNodeBase2.go == null) && !IsExcludedFromOverlapMarkLogic(mapNodeBase2) && mapNodeBase2.type != 101 && mapNodeBase2.CheckShow(mapData) && mapNodeBase2.TryGetFilterMarkAssociateGroupKey(out var worldId, out var associateObjectId) && associateObjectId != 0 && worldId == sceneId)
			{
				(int, int) key = (worldId, associateObjectId);
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = new List<MapNodeBase>(4);
					dictionary.set_Item(key, value);
				}
				value.Add(mapNodeBase2);
			}
		}
		foreach (List<MapNodeBase> value2 in dictionary.Values)
		{
			if (value2.Count >= 2)
			{
				MapNodeBase mapNodeBase3 = SelectWinnerBySort(value2);
				for (int l = 0; l < value2.Count; l++)
				{
					MapNodeBase mapNodeBase4 = value2.get_Item(l);
					mapNodeBase4.overlapIconSuppressed = mapNodeBase4 != mapNodeBase3;
				}
			}
		}
		for (int m = 0; m < allNodes.Count; m++)
		{
			allNodes.get_Item(m)?.RefreshOverlapMarkIconVisual();
		}
	}

	private static int GetFilterSort(MapNodeBase node)
	{
		if (node == null)
		{
			return 0;
		}
		TDWorldFilter data = TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetData(node.type);
		if (!(data != null) || data.id == 0)
		{
			return 0;
		}
		return data.sort;
	}

	private static MapNodeBase SelectWinnerBySort(List<MapNodeBase> g)
	{
		MapNodeBase mapNodeBase = g.get_Item(0);
		int num = GetFilterSort(mapNodeBase);
		for (int i = 1; i < g.Count; i++)
		{
			MapNodeBase mapNodeBase2 = g.get_Item(i);
			int filterSort = GetFilterSort(mapNodeBase2);
			if (filterSort > num)
			{
				mapNodeBase = mapNodeBase2;
				num = filterSort;
			}
			else if (filterSort == num && (mapNodeBase2.type > mapNodeBase.type || (mapNodeBase2.type == mapNodeBase.type && mapNodeBase2.filterMarkId > mapNodeBase.filterMarkId)))
			{
				mapNodeBase = mapNodeBase2;
			}
		}
		return mapNodeBase;
	}
}
