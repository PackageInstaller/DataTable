using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class PrefabStreamingDebugAdapor : ITileModuleDebugInterface
{
	private readonly Dictionary<string, string> prefabDisplayNameCache = new Dictionary<string, string>();

	private HashSet<int> allVisiblePrefabs = new HashSet<int>();

	private PrefabStreaming prefabStreaming;

	public override string Name => "Prefab";

	public override bool Enabled
	{
		get
		{
			if (prefabStreaming.Enabled)
			{
				return Container != null;
			}
			return false;
		}
	}

	public PrefabTileGridContainer Container => (prefabStreaming.VisibilityProvider as TileGridVisibilityProvider)?.Container;

	public override int LoadMode
	{
		get
		{
			if (!prefabStreaming.Enabled)
			{
				return 2;
			}
			if (!prefabStreaming.EnableStreamixCulling)
			{
				return 0;
			}
			return 1;
		}
		set
		{
			prefabStreaming.Enabled = value != 2;
			prefabStreaming.EnableStreamixCulling = value == 1;
		}
	}

	public PrefabStreamingDebugAdapor(PrefabStreaming _prefabStreaming)
	{
		prefabStreaming = _prefabStreaming;
	}

	public override bool HasTileGrid()
	{
		return true;
	}

	public override Transform GetTraceTransform()
	{
		return Camera.main?.transform;
	}

	public override List<(string name, bool visible)> GetLevels()
	{
		if (Container == null)
		{
			return new List<(string, bool)>();
		}
		List<(string, bool)> list = new List<(string, bool)>(Container.prefabLevelInfos.Count);
		for (int i = 0; i < Container.prefabLevelInfos.Count; i++)
		{
			PrefabTileGridContainer.PrefabLevelInfo prefabLevelInfo = Container.prefabLevelInfos.get_Item(i);
			list.Add((prefabLevelInfo.levelName, Container.GetLevelVisible(i)));
		}
		return list;
	}

	public override void SetLevelVisible(int idx, bool visible)
	{
		(prefabStreaming.VisibilityProvider as TileGridVisibilityProvider)?.SetLevelVisible(idx, visible);
	}

	public override List<string> GetLoadModeOptions()
	{
		return new List<string> { "Enabled", "Enabled && Streamix", "Disabled" };
	}

	public override void RetileByRatio(float tileSizeRatio, int rangeBias)
	{
		(prefabStreaming.VisibilityProvider as TileGridVisibilityProvider)?.RetileAllLevel(tileSizeRatio, rangeBias);
	}

	public override void DrawModuleStats(Vector3 cameraPos)
	{
		if (Container == null)
		{
			return;
		}
		allVisiblePrefabs.Clear();
		Container.QueryAllVisiblePrefabs(cameraPos, allVisiblePrefabs);
		LinkedList<PrefabStreaming.PoolEntry> prefabPool = prefabStreaming.GetPrefabPool();
		int count = prefabPool.Count;
		int num = 0;
		foreach (PrefabStreaming.PoolEntry item in prefabPool)
		{
			num += item.objects.Count;
		}
		GUILayout.BeginHorizontal();
		GUILayout.Label("Prefab Inatance  <color=#27F549>Visible</color>/<color=#F5F527>Cached</color>/<color=#FFFFFF>Total</color>");
		GUILayout.Label($"<color=#27F549>{allVisiblePrefabs.Count}</color>/<color=#F5F527>{num}</color>/<color=#FFFFFF>{prefabStreaming.prefabInfoList?.Count}</color>");
		GUILayout.EndHorizontal();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (int allVisiblePrefab in allVisiblePrefabs)
		{
			hashSet.Add(prefabStreaming.GetPrefabName(allVisiblePrefab));
		}
		foreach (PrefabStreaming.PoolEntry item2 in prefabPool)
		{
			hashSet.Add(item2.prefabName);
		}
		int count2 = hashSet.Count;
		GUILayout.BeginHorizontal();
		GUILayout.Label("Prefab <color=#27F549>Load(<color=#F5F527>Cached</color>)</color>/<color=#FFFFFF>Total</color>");
		GUILayout.Label($"<color=#27F549>{count2}(<color=#F5F527>{count}</color>)</color>/<color=#FFFFFF>{prefabStreaming.PrefabNames?.Count}</color>");
		GUILayout.EndHorizontal();
	}

	public override void DrawLevelStats(Vector3 cameraPos, int levelIdx)
	{
		PrefabTileGridContainer.TileMap valueOrDefault = Container.tileMapByLevel.GetValueOrDefault(levelIdx, new PrefabTileGridContainer.TileMap());
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<Vector2Int, int> smallTile in valueOrDefault.smallTiles)
		{
			PrefabTileGridContainer.Tile tile = Container.tiles.get_Item(smallTile.Value);
			num += tile.prefabIndices.Count;
			foreach (int prefabIndex in tile.prefabIndices)
			{
				if (allVisiblePrefabs.Contains(prefabIndex))
				{
					num2++;
				}
			}
		}
		if (valueOrDefault.largeTileQuadtree != null)
		{
			foreach (PrefabTileGridContainer.RangeTileQuadNode node in valueOrDefault.largeTileQuadtree.nodes)
			{
				foreach (int tileIndex in node.tileIndices)
				{
					PrefabTileGridContainer.Tile tile2 = Container.rangeTiles.get_Item(tileIndex);
					num += tile2.prefabIndices.Count;
					foreach (int prefabIndex2 in tile2.prefabIndices)
					{
						if (allVisiblePrefabs.Contains(prefabIndex2))
						{
							num2++;
						}
					}
				}
			}
		}
		GUILayout.BeginHorizontal();
		GUILayout.Label("Prefab Inatance  <color=#27F549>Visible</color>/<color=#FFFFFF>Total</color>");
		GUILayout.Label($"<color=#27F549>{num2}</color>/<color=#FFFFFF>{num}</color>");
		GUILayout.EndHorizontal();
	}

	public override int GetRuntimeTileSize(int levelIdx)
	{
		return Container.prefabLevelInfos.get_Item(levelIdx).GetRuntimeTileSize();
	}

	public override int GetRuntimeLoadingRange(int levelIdx)
	{
		return Container.prefabLevelInfos.get_Item(levelIdx).GetRuntimeLoadingRange();
	}

	public override List<TileDebugItem> GetDebugItemsPerTile(int levelIdx, Vector2Int tileCoord)
	{
		PrefabTileGridContainer.TileMap valueOrDefault = Container.tileMapByLevel.GetValueOrDefault(levelIdx, new PrefabTileGridContainer.TileMap());
		List<TileDebugItem> list = new List<TileDebugItem>();
		if (valueOrDefault.smallTiles.TryGetValue(tileCoord, out var value))
		{
			PrefabTileGridContainer.Tile tile = Container.tiles.get_Item(value);
			int count = tile.prefabIndices.Count;
			for (int i = 0; i < count; i++)
			{
				int num = tile.prefabIndices.get_Item(i);
				string prefabDisplayName = GetPrefabDisplayName(num);
				PrefabInfo prefabInfo = prefabStreaming.prefabInfoList.get_Item(num);
				list.Add(new TileDebugItem
				{
					Id = num,
					Name = prefabDisplayName,
					Position = prefabInfo.position + prefabInfo.centerBias,
					Status = GetItemStatus(num)
				});
			}
		}
		if (valueOrDefault.largeTileQuadtree != null)
		{
			HashSet<int> hashSet = new HashSet<int>();
			PrefabTileGridContainer.CoordRange queryRange = new PrefabTileGridContainer.CoordRange
			{
				coord = tileCoord,
				extent = Vector2Int.zero
			};
			valueOrDefault.largeTileQuadtree.QueryIntersectingPrefab(ref queryRange, Container.rangeTiles, hashSet);
			foreach (int item in hashSet)
			{
				string prefabDisplayName2 = GetPrefabDisplayName(item);
				PrefabInfo prefabInfo2 = prefabStreaming.prefabInfoList.get_Item(item);
				list.Add(new TileDebugItem
				{
					Id = item,
					Name = prefabDisplayName2,
					Position = prefabInfo2.position + prefabInfo2.centerBias,
					Status = GetItemStatus(item)
				});
			}
		}
		return list;
	}

	private string GetPrefabDisplayName(int prefabIndex)
	{
		string prefabName = prefabStreaming.GetPrefabName(prefabIndex);
		if (string.IsNullOrEmpty(prefabName))
		{
			return prefabName;
		}
		if (prefabDisplayNameCache.TryGetValue(prefabName, out var value))
		{
			return value;
		}
		int num = prefabName.LastIndexOf('/');
		value = ((num >= 0) ? prefabName.Substring(num + 1) : prefabName);
		prefabDisplayNameCache.Add(prefabName, value);
		return value;
	}

	public override void DrawHoveredItem(TileDebugItem item, Func<Vector3, Vector2> worldPos2PixelFunc)
	{
		PrefabInfo prefabInfo = prefabStreaming.GetPrefabInfo(item.Id);
		Bounds bounds = new Bounds(prefabInfo.position + prefabInfo.centerBias, prefabInfo.size);
		PrefabStreamingDebugUI.DrawBounds(bounds.min, bounds.max, Color.yellow, worldPos2PixelFunc);
	}

	public override string Dump()
	{
		if (!Enabled)
		{
			return "Prefab streaming is disabled";
		}
		return PrefabStreamingDumper.DumpToJson(PrefabStreamingDumper.GenerateDump(Container, prefabStreaming.prefabInfoList, prefabStreaming.PrefabNames, allVisiblePrefabs));
	}

	private DebugItemStatus GetItemStatus(int pidx)
	{
		if (!allVisiblePrefabs.Contains(pidx))
		{
			return DebugItemStatus.Unload;
		}
		prefabStreaming.DebugGetVisible(pidx, out var viewportVisible, out var shadowcastingVisible);
		if (viewportVisible & shadowcastingVisible)
		{
			return DebugItemStatus.Loaded;
		}
		if (!viewportVisible && !shadowcastingVisible)
		{
			return DebugItemStatus.Unload;
		}
		return DebugItemStatus.Cached;
	}
}
