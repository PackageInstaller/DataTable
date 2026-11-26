using System;
using System.Collections.Generic;
using System.IO;
using Lens.Framework;
using Pathfinding;
using Pathfinding.Graphs.Navmesh;
using UnityEngine;
using WorldPartition;
using YooAsset;

namespace ASkyStreamLoad;

public class NavStreamModuleRuntime : ICellModuleRuntime
{
	private class CellNavData
	{
		public RecastGraph Graph;

		public NavStreamCellData Config;

		public CellStatus Status;
	}

	private readonly Dictionary<int, CellNavData> _gridCells = new Dictionary<int, CellNavData>();

	private readonly Dictionary<int, int> _cellToGridMap = new Dictionary<int, int>();

	private readonly HashSet<int> _loadedCellIndices = new HashSet<int>();

	private readonly HashSet<long> _crossCellLinks = new HashSet<long>();

	private readonly List<(GraphNode, GraphNode)> _crossCellConnections = new List<(GraphNode, GraphNode)>();

	private readonly string _sceneName;

	private readonly string _platformName;

	private readonly string _navDataRoot;

	private readonly string _legacyNavRoot;

	private readonly Dictionary<int, string> _gridCellSceneNames = new Dictionary<int, string>();

	private bool _mapLoaded;

	private bool _disposed;

	public NavStreamModuleRuntime(string sceneName, string platformName)
	{
		_sceneName = sceneName;
		_platformName = platformName;
		_navDataRoot = WorldPartitionConstants.GetNavDataFolder(sceneName, platformName);
		_legacyNavRoot = "NewNavData/" + sceneName;
	}

	public void OnRuntimeContextInit(RuntimeContext context)
	{
	}

	public void Dispose()
	{
		_disposed = true;
		AstarPath.CompleteBackgroundGraphWrite(wait: true);
		foreach (int item in new List<int>(_gridCells.Keys))
		{
			UnloadGrid(item);
		}
	}

	public CellStatus GetCurrentState(int cellIndex)
	{
		int gridId = GetGridId(cellIndex);
		if (_gridCells.TryGetValue(gridId, out var value))
		{
			return value.Status;
		}
		if (!_cellToGridMap.ContainsKey(cellIndex))
		{
			return CellStatus.NoData;
		}
		return CellStatus.Unloaded;
	}

	public void SetCellState(int cellIndex, CellStatus targetState)
	{
		if (!_disposed && !AstarPath.DeferGraphAction(() =>
		{
			SetCellState(cellIndex, targetState);
		}, (targetState == CellStatus.Unloaded) ? ((Func<bool>)(() => CanUnloadCell(cellIndex))) : null))
		{
			switch (targetState)
			{
			case CellStatus.Loaded:
				LoadCell(cellIndex);
				break;
			case CellStatus.Activated:
				ActivateCell(cellIndex);
				break;
			case CellStatus.Unloaded:
				UnloadCell(cellIndex);
				break;
			}
		}
	}

	private bool CanUnloadCell(int cellIndex)
	{
		if (_disposed || !_gridCells.TryGetValue(GetGridId(cellIndex), out var value))
		{
			return true;
		}
		return PathFinder.Loader.GetGraphLoader((int)value.Graph.graphIndex)?.DetachedWorkCompleted ?? true;
	}

	public CellModuleMemoryReport GetCellMemoryReport(int cellIndex)
	{
		int gridId = GetGridId(cellIndex);
		if (!_gridCells.TryGetValue(gridId, out var value))
		{
			return default;
		}
		int num = value.Config.TileCountX * value.Config.TileCountZ;
		return new CellModuleMemoryReport
		{
			ModuleName = "NavStream",
			BakeDataBytes = (long)num * 8192L,
			UnityObjectBytes = 0L,
			RuntimeOverheadBytes = 4096L
		};
	}

	private int GetGridId(int cellIndex)
	{
		EnsureMapLoaded();
		if (!_cellToGridMap.TryGetValue(cellIndex, out var value))
		{
			return cellIndex;
		}
		return value;
	}

	private void EnsureMapLoaded()
	{
		if (_mapLoaded)
		{
			return;
		}
		_mapLoaded = true;
		string mapFilePath = GetMapFilePath();
		if (mapFilePath == null)
		{
			return;
		}
		try
		{
			byte[] array = NavFileHelper.Load(mapFilePath);
			if (array == null || array.Length < 4)
			{
				return;
			}
			using BinaryReader binaryReader = new BinaryReader(new MemoryStream(array));
			int num = binaryReader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				int key = binaryReader.ReadInt32();
				int value = binaryReader.ReadInt32();
				_cellToGridMap.set_Item(key, value);
			}
		}
		catch (Exception)
		{
		}
	}

	private string GetMapFilePath()
	{
		string sceneKeyRoot;
		return ResolveNavPath("wp/nav_cell_grid_map.bytes", out sceneKeyRoot);
	}

	private string ResolveNavPath(string relativeSubPath, out string sceneKeyRoot)
	{
		sceneKeyRoot = null;
		string location = (_navDataRoot + "/" + relativeSubPath).Replace('\\', '/');
		if (AzurAssets.CheckRawLocationValid(location))
		{
			RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(location);
			if (rawFileHandle.Status == EOperationStatus.Succeed)
			{
				sceneKeyRoot = _navDataRoot;
				string rawFilePath = rawFileHandle.GetRawFilePath();
				rawFileHandle.Release();
				return rawFilePath;
			}
			rawFileHandle.Release();
		}
		string location2 = (_legacyNavRoot + "/" + relativeSubPath).Replace('\\', '/');
		if (AzurAssets.CheckRawLocationValid(location2))
		{
			RawFileHandle rawFileHandle2 = AzurAssets.LoadRawFileSync(location2);
			if (rawFileHandle2.Status == EOperationStatus.Succeed)
			{
				sceneKeyRoot = _sceneName;
				string rawFilePath2 = rawFileHandle2.GetRawFilePath();
				rawFileHandle2.Release();
				return rawFilePath2;
			}
			rawFileHandle2.Release();
		}
		return null;
	}

	private void LoadCell(int cellIndex)
	{
		int gridId = GetGridId(cellIndex);
		if (!_loadedCellIndices.Add(cellIndex) || _gridCells.ContainsKey(gridId))
		{
			return;
		}
		NavStreamCellData navStreamCellData = LoadCellData(gridId);
		if (navStreamCellData == null)
		{
			return;
		}
		if ((UnityEngine.Object)(object)AstarPath.active == null)
		{
			Debug.LogError("[NavStreamModule] AstarPath.active is null");
			return;
		}
		RecastGraph recastGraph = AstarPath.active.data.AddGraph<RecastGraph>();
		recastGraph.forcedBoundsCenter = navStreamCellData.BoundsCenter;
		recastGraph.forcedBoundsSize = navStreamCellData.BoundsSize;
		recastGraph.cellSize = navStreamCellData.CellSize;
		recastGraph.editorTileSize = navStreamCellData.EditorTileSize;
		recastGraph.walkableHeight = navStreamCellData.WalkableHeight;
		recastGraph.walkableClimb = navStreamCellData.WalkableClimb;
		recastGraph.maxSlope = navStreamCellData.MaxSlope;
		recastGraph.characterRadius = navStreamCellData.CharacterRadius;
		recastGraph.enableNavmeshCutting = false;
		recastGraph.name = $"wp_cell{gridId}";
		BlockMeta meta = navStreamCellData.ToBlockMeta();
		NavStreamLoader.StreamConfig config = new NavStreamLoader.StreamConfig
		{
			Mode = NavStreamLoader.StreamMode.Full,
			LoadDistance = 0,
			UnloadDistance = 0f,
			LoadBlockCountPerFrame = 0,
			UnloadBlockCountPerFrame = 0
		};
		string cellSceneName = GetCellSceneName(gridId);
		if (PathFinder.Loader.AddGraph(recastGraph.graphIndex, config, meta, cellSceneName) == null)
		{
			Debug.LogError($"[NavStreamModule] Failed to add graph loader for grid {gridId}");
			AstarPath.active.data.RemoveGraph(recastGraph);
			return;
		}
		_gridCells.set_Item(gridId, new CellNavData
		{
			Graph = recastGraph,
			Config = navStreamCellData,
			Status = CellStatus.Loaded
		});
		PathFinder.RefreshGraphTypes();
	}

	private void ActivateCell(int cellIndex)
	{
		int gridId = GetGridId(cellIndex);
		if (!_gridCells.TryGetValue(gridId, out var value))
		{
			LoadCell(cellIndex);
			if (!_gridCells.TryGetValue(gridId, out value))
			{
				return;
			}
		}
		if (value.Status == CellStatus.Activated)
		{
			return;
		}
		GraphLoader graphLoader = PathFinder.Loader.GetGraphLoader((int)value.Graph.graphIndex);
		if (graphLoader != null && !graphLoader.Ready)
		{
			return;
		}
		Bounds bounds = new Bounds(value.Config.BoundsCenter, value.Config.BoundsSize);
		foreach (KeyValuePair<int, CellNavData> gridCell in _gridCells)
		{
			int key = gridCell.Key;
			if (key == gridId)
			{
				continue;
			}
			CellNavData value2 = gridCell.Value;
			if (value2.Status < CellStatus.Activated)
			{
				continue;
			}
			Bounds bounds2 = new Bounds(value2.Config.BoundsCenter, value2.Config.BoundsSize);
			float num = Mathf.Max(bounds.min.x, bounds2.min.x);
			float num2 = Mathf.Min(bounds.max.x, bounds2.max.x);
			float num3 = Mathf.Max(bounds.min.z, bounds2.min.z);
			float num4 = Mathf.Min(bounds.max.z, bounds2.max.z);
			if (!(num > num2) && !(num3 > num4))
			{
				long item = MakeLinkKey(gridId, key);
				if (!_crossCellLinks.Contains(item))
				{
					ConnectAdjacentCellGraphs(value, value2);
					_crossCellLinks.Add(item);
				}
			}
		}
		value.Status = CellStatus.Activated;
	}

	private void UnloadCell(int cellIndex)
	{
		if (!_loadedCellIndices.Remove(cellIndex))
		{
			return;
		}
		int gridId = GetGridId(cellIndex);
		if (!_gridCells.ContainsKey(gridId))
		{
			return;
		}
		foreach (int loadedCellIndex in _loadedCellIndices)
		{
			if (GetGridId(loadedCellIndex) == gridId)
			{
				return;
			}
		}
		UnloadGrid(gridId);
	}

	private void UnloadGrid(int gridId)
	{
		if (_gridCells.TryGetValue(gridId, out var value))
		{
			DisconnectGridLinks(gridId);
			if ((UnityEngine.Object)(object)AstarPath.active != null && value.Graph != null)
			{
				PathFinder.Loader.RemoveGraph(value.Graph);
				PathFinder.RefreshGraphTypes();
			}
			_gridCells.Remove(gridId);
		}
	}

	private void DisconnectGridLinks(int gridId)
	{
		List<long> list = new List<long>();
		foreach (long crossCellLink in _crossCellLinks)
		{
			DecodeLinkKey(crossCellLink, out var a, out var b);
			if (a == gridId || b == gridId)
			{
				list.Add(crossCellLink);
			}
		}
		foreach (long item in list)
		{
			_crossCellLinks.Remove(item);
		}
		if (!_gridCells.TryGetValue(gridId, out var value))
		{
			return;
		}
		uint graphIndex = value.Graph.graphIndex;
		using (AstarPath.active?.PausePathfinding())
		{
			for (int num = _crossCellConnections.Count - 1; num >= 0; num--)
			{
				var (graphNode, graphNode2) = _crossCellConnections.get_Item(num);
				if (graphNode.GraphIndex == graphIndex || graphNode2.GraphIndex == graphIndex)
				{
					graphNode.RemovePartialConnection(graphNode2);
					graphNode2.RemovePartialConnection(graphNode);
					_crossCellConnections.RemoveAt(num);
				}
			}
		}
	}

	private void ConnectAdjacentCellGraphs(CellNavData cellA, CellNavData cellB)
	{
		RecastGraph graph = cellA.Graph;
		RecastGraph graph2 = cellB.Graph;
		Bounds bounds = new Bounds(cellA.Config.BoundsCenter, cellA.Config.BoundsSize);
		Bounds bounds2 = new Bounds(cellB.Config.BoundsCenter, cellB.Config.BoundsSize);
		Vector3 vector = Vector3.Max(bounds.min, bounds2.min);
		Vector3 vector2 = Vector3.Min(bounds.max, bounds2.max);
		if (vector.x > vector2.x || vector.z > vector2.z)
		{
			return;
		}
		Bounds worldBounds = new Bounds((vector + vector2) * 0.5f, vector2 - vector);
		worldBounds.Expand(graph.TileWorldSizeX * 0.5f);
		List<TriangleMeshNode> list = CollectBorderNodes(graph, worldBounds);
		List<TriangleMeshNode> list2 = CollectBorderNodes(graph2, worldBounds);
		if (list.Count == 0 || list2.Count == 0)
		{
			return;
		}
		float num = graph.MaxTileConnectionEdgeDistance * graph.MaxTileConnectionEdgeDistance;
		using (AstarPath.active?.PausePathfinding())
		{
			foreach (TriangleMeshNode item in list)
			{
				TriangleMeshNode triangleMeshNode = null;
				float num2 = num;
				foreach (TriangleMeshNode item2 in list2)
				{
					float sqrMagnitude = ((Vector3)item.position - (Vector3)item2.position).sqrMagnitude;
					if (sqrMagnitude < num2)
					{
						num2 = sqrMagnitude;
						triangleMeshNode = item2;
					}
				}
				if (triangleMeshNode != null && !item.ContainsOutgoingConnection(triangleMeshNode))
				{
					uint cost = (uint)(Mathf.Sqrt(num2) * 1000f);
					item.AddPartialConnection(triangleMeshNode, cost, isOutgoing: true, isIncoming: true);
					triangleMeshNode.AddPartialConnection(item, cost, isOutgoing: true, isIncoming: true);
					_crossCellConnections.Add((item, triangleMeshNode));
				}
			}
		}
	}

	private static List<TriangleMeshNode> CollectBorderNodes(RecastGraph graph, Bounds worldBounds)
	{
		List<TriangleMeshNode> list = new List<TriangleMeshNode>();
		NavmeshTile[] tiles = graph.GetTiles();
		if (tiles == null)
		{
			return list;
		}
		foreach (NavmeshTile navmeshTile in tiles)
		{
			if (navmeshTile?.nodes == null)
			{
				continue;
			}
			TriangleMeshNode[] nodes = navmeshTile.nodes;
			foreach (TriangleMeshNode triangleMeshNode in nodes)
			{
				Vector3 point = (Vector3)triangleMeshNode.position;
				if (worldBounds.Contains(point))
				{
					list.Add(triangleMeshNode);
				}
			}
		}
		return list;
	}

	private NavStreamCellData LoadCellData(int gridId)
	{
		string cellDataPath = GetCellDataPath(gridId, out var sceneKeyRoot);
		if (cellDataPath == null)
		{
			return null;
		}
		_gridCellSceneNames.set_Item(gridId, (sceneKeyRoot == _navDataRoot) ? $"{_navDataRoot}/wp/cell{gridId}" : $"{_sceneName}/wp/cell{gridId}");
		return NavStreamCellData.Deserialize(NavFileHelper.Load(cellDataPath));
	}

	private string GetCellDataPath(int gridId, out string sceneKeyRoot)
	{
		return ResolveNavPath($"wp/cell{gridId}/celldata.bytes", out sceneKeyRoot);
	}

	private string GetCellSceneName(int gridId)
	{
		if (_gridCellSceneNames.TryGetValue(gridId, out var value))
		{
			return value;
		}
		return $"{_navDataRoot}/wp/cell{gridId}";
	}

	public GraphMask GetAllCellGraphMask()
	{
		GraphMask result = new GraphMask(0u);
		foreach (CellNavData value in _gridCells.Values)
		{
			if (value.Graph != null)
			{
				result |= GraphMask.FromGraphIndex(value.Graph.graphIndex);
			}
		}
		return result;
	}

	private static long MakeLinkKey(int a, int b)
	{
		int num = Math.Min(a, b);
		int num2 = Math.Max(a, b);
		return ((long)num << 32) | (uint)num2;
	}

	private static void DecodeLinkKey(long key, out int a, out int b)
	{
		a = (int)(key >> 32);
		b = (int)(key & 0xFFFFFFFFu);
	}
}
