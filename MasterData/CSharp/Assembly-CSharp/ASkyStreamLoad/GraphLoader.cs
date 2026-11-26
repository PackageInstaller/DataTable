using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AstarPathfindingProject.MjPatch;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Managers.WorldScene.Retile;
using Pathfinding;
using Pathfinding.Graphs.Navmesh;
using Pathfinding.Pooling;
using UnityEngine;

namespace ASkyStreamLoad;

public class GraphLoader
{
	public enum Stage
	{
		Invalid,
		Init,
		Idle,
		Loading,
		Cutting,
		Applying
	}

	private class DuplicateKeyComparer : IComparer<float>
	{
		public int Compare(float x, float y)
		{
			int num = x.CompareTo(y);
			if (num != 0)
			{
				return -num;
			}
			return 1;
		}
	}

	private bool _isLoading;

	public NavStreamLoader.StreamConfig Config;

	public Action onAreaLoaded;

	private bool _prevAreaLoaded;

	public readonly RecastGraph Graph;

	private readonly string _sceneName;

	public BlockMeta BlockMeta;

	public Bounds GraphBounds;

	private readonly StreamNavmeshUpdateSettings _streamNavmeshUpdateSettings;

	private readonly Dictionary<Vector2Int, BlockData> _loadedBlocks = new Dictionary<Vector2Int, BlockData>();

	private readonly HashSet<Vector2Int> _emptyBlocks = new HashSet<Vector2Int>();

	private readonly Dictionary<Vector2Int, string> _protectedBlocks = new Dictionary<Vector2Int, string>();

	private Vector2Int _currentCoord;

	private Vector2Int _lastCoord;

	private bool _protectedBlocksDirty;

	private readonly List<Vector2Int> _coordinatesToLoad = new List<Vector2Int>();

	private readonly List<Vector2Int> _coordinatesToUnload = new List<Vector2Int>();

	private readonly List<Vector2Int> _cutCoords = new List<Vector2Int>();

	private CancellationTokenSource _cts = new CancellationTokenSource();

	private Task _readTask = Task.CompletedTask;

	private Exception _readError;

	private BlockData[] _readBlocks = Array.Empty<BlockData>();

	private float _retryAfter;

	private bool _disposed;

	private bool _batchFailed;

	private bool _graphLockHeld;

	private static GraphLoader _cutOwner;

	private Task _cutTask;

	private bool _updating;

	private StreamNavmeshUpdateSettings.CutBatch _cutBatch;

	private Action _pendingApply;

	private Action _pendingComplete;

	private PathProcessor.GraphUpdateLock _applyPause;

	private readonly HashSet<Vector2Int> _applyProtectedCoords = new HashSet<Vector2Int>();

	private bool _applyIgnoreConnectionAndCutting;

	private readonly Dictionary<Vector2Int, NavmeshTile> _incomingCutTiles = new Dictionary<Vector2Int, NavmeshTile>();

	private readonly SortedList<float, Vector2Int> _coordsPending = new SortedList<float, Vector2Int>(new DuplicateKeyComparer());

	private int _lastLoadCount;

	private int _lastUnloadCount;

	private int m_LoadTileRange;

	private readonly List<Vector2Int> m_CoordToLoad = new List<Vector2Int>();

	private readonly List<Vector2Int> m_CoordToUnload = new List<Vector2Int>();

	private readonly HashSet<Vector2Int> m_LoadedCoord = new HashSet<Vector2Int>();

	private readonly List<Vector2Int> m_TileCandidates = new List<Vector2Int>();

	private readonly List<NavmeshTile> m_FrameLoadedTileCache = new List<NavmeshTile>();

	private readonly List<NavTileDataReader> m_BatchReaders = new List<NavTileDataReader>();

	private readonly HashSet<Vector2Int> m_PendingAreaCoords = new HashSet<Vector2Int>();

	private bool m_IsFrameLoadDirty;

	private Vector2Int m_CurCoord;

	private bool m_IsTileAreaChange;

	private int m_AreaRevision;

	private int m_BatchAreaRevision;

	private readonly Dictionary<Vector2Int, string> m_Coord2AreaName = new Dictionary<Vector2Int, string>();

	private NavTileDataReader m_NavTileDataReader;

	private readonly Dictionary<string, NavTileDataReader> m_AreaName2Reader = new Dictionary<string, NavTileDataReader>();

	public Stage CurrentStage { get; private set; }

	internal IntRect? OffMeshLinksDirtyBounds { get; set; }

	internal bool DetachedWorkCompleted
	{
		get
		{
			if (_readTask == null || _readTask.IsCompleted)
			{
				if (_cutTask != null)
				{
					return _cutTask.IsCompleted;
				}
				return true;
			}
			return false;
		}
	}

	public bool Ready
	{
		get
		{
			if (_batchFailed || _disposed || AstarPath.BackgroundGraphWriteInProgress)
			{
				return false;
			}
			if (BlockMeta.Version <= 1)
			{
				if (_loadedBlocks.Count > 0)
				{
					return CurrentStage != Stage.Applying;
				}
				return false;
			}
			return m_LoadedCoord.Count > 0;
		}
	}

	public bool StreamingAreaLoaded
	{
		get
		{
			if (!_batchFailed && CurrentStage == Stage.Idle)
			{
				if (BlockMeta.Version > 1)
				{
					if (!m_IsFrameLoadDirty)
					{
						return m_LoadedCoord.Count > 0;
					}
					return false;
				}
				return Ready;
			}
			return false;
		}
	}

	public bool AreaLoaded
	{
		get
		{
			if (_batchFailed || CurrentStage != Stage.Idle)
			{
				return false;
			}
			if (BlockMeta.Version <= 1 && _protectedBlocks.Count > 0)
			{
				if (_protectedBlocksDirty)
				{
					return false;
				}
				foreach (Vector2Int key in _protectedBlocks.Keys)
				{
					if (!_loadedBlocks.ContainsKey(key))
					{
						return false;
					}
				}
				return true;
			}
			if (BlockMeta.Version <= 1)
			{
				return Ready;
			}
			if (m_Coord2AreaName.Count > 0)
			{
				if (m_IsTileAreaChange)
				{
					return false;
				}
				foreach (Vector2Int key2 in m_Coord2AreaName.Keys)
				{
					if (!m_LoadedCoord.Contains(key2))
					{
						return false;
					}
				}
				return true;
			}
			if (!m_IsFrameLoadDirty)
			{
				return m_LoadedCoord.Count > 0;
			}
			return false;
		}
	}

	private bool HasBlockBudget
	{
		get
		{
			if (Config.LoadBlockCountPerFrame > 0)
			{
				return _coordinatesToLoad.Count < Config.LoadBlockCountPerFrame;
			}
			return true;
		}
	}

	private bool HasTileBudget
	{
		get
		{
			if (Config.LoadBlockCountPerFrame > 0)
			{
				return m_CoordToLoad.Count < Config.LoadBlockCountPerFrame;
			}
			return true;
		}
	}

	public bool TryGetStreamingLoadCounts(Vector3 position, out int loaded, out int total)
	{
		loaded = (total = 0);
		if (BlockMeta.Version < 2 || _disposed || AstarPath.BackgroundGraphWriteInProgress || CurrentStage == Stage.Applying || BlockMeta.TileCountX <= 0 || BlockMeta.TileCountZ <= 0 || BlockMeta.TileSizeX <= 0f || BlockMeta.TileSizeZ <= 0f)
		{
			return false;
		}
		Vector2Int blockCoordinate = NavBlockData.GetBlockCoordinate(Graph, position, BlockMeta.TileSizeX, BlockMeta.TileSizeZ);
		int num = ((Config.Mode != NavStreamLoader.StreamMode.Full) ? Mathf.Max(0, blockCoordinate.x - m_LoadTileRange) : 0);
		int num2 = ((Config.Mode == NavStreamLoader.StreamMode.Full) ? (BlockMeta.TileCountX - 1) : Mathf.Min(BlockMeta.TileCountX - 1, blockCoordinate.x + m_LoadTileRange));
		int num3 = ((Config.Mode != NavStreamLoader.StreamMode.Full) ? Mathf.Max(0, blockCoordinate.y - m_LoadTileRange) : 0);
		int num4 = ((Config.Mode == NavStreamLoader.StreamMode.Full) ? (BlockMeta.TileCountZ - 1) : Mathf.Min(BlockMeta.TileCountZ - 1, blockCoordinate.y + m_LoadTileRange));
		if (num > num2 || num3 > num4)
		{
			return false;
		}
		long num5 = (long)(num2 - num + 1) * (long)(num4 - num3 + 1);
		if (num5 > int.MaxValue)
		{
			return false;
		}
		total = (int)num5;
		if (Config.Mode == NavStreamLoader.StreamMode.Full)
		{
			loaded = Mathf.Min(m_LoadedCoord.Count, total);
		}
		else
		{
			foreach (Vector2Int item in m_LoadedCoord)
			{
				if (item.x >= num && item.x <= num2 && item.y >= num3 && item.y <= num4)
				{
					loaded++;
				}
			}
		}
		return true;
	}

	public GraphLoader(string sceneName, RecastGraph graph, BlockMeta blockMeta, NavStreamLoader.StreamConfig config, string areaName = null)
	{
		Graph = graph;
		BlockMeta = blockMeta;
		Config = config;
		_sceneName = sceneName;
		GraphBounds = graph.bounds;
		_streamNavmeshUpdateSettings = new StreamNavmeshUpdateSettings(graph);
		_streamNavmeshUpdateSettings.AttachToGraph();
		_lastCoord = new Vector2Int(int.MaxValue, int.MaxValue);
		if (blockMeta.Version >= 2)
		{
			_ = PathfindingArrayPoolHandler<Connection>.Instance;
			m_NavTileDataReader = new NavTileDataReader();
			m_NavTileDataReader.Init(blockMeta, sceneName, graph.graphIndex, areaName);
			if (!RetileByGlobalConfig())
			{
				Retile(60f);
			}
		}
		CurrentStage = Stage.Init;
	}

	private void StartRead(Action<CancellationToken> read)
	{
		_cts.Dispose();
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		_readError = null;
		m_BatchAreaRevision = m_AreaRevision;
		CurrentStage = Stage.Loading;
		_readTask = Task.Run(() =>
		{
			try
			{
				read(token);
			}
			catch (Exception readError)
			{
				_readError = readError;
			}
		});
	}

	private void InvalidatePlan()
	{
		_lastCoord = new Vector2Int(int.MaxValue, int.MaxValue);
		_protectedBlocksDirty = m_PendingAreaCoords.Count > 0;
		m_IsFrameLoadDirty = true;
	}

	private void CommitRead(Action apply, Action complete = null)
	{
		_pendingApply = apply;
		_pendingComplete = complete;
		CurrentStage = Stage.Cutting;
	}

	private void PrepareCut()
	{
		_incomingCutTiles.Clear();
		if (BlockMeta.Version <= 1)
		{
			BlockData[] readBlocks = _readBlocks;
			for (int i = 0; i < readBlocks.Length; i++)
			{
				BlockData blockData = readBlocks[i];
				if (blockData.NavmeshTiles != null)
				{
					NavmeshTile[] navmeshTiles = blockData.NavmeshTiles;
					foreach (NavmeshTile navmeshTile in navmeshTiles)
					{
						_incomingCutTiles.set_Item(new Vector2Int(navmeshTile.x, navmeshTile.z), navmeshTile);
					}
				}
			}
		}
		else
		{
			foreach (NavmeshTile item in m_FrameLoadedTileCache)
			{
				_incomingCutTiles.set_Item(new Vector2Int(item.x, item.z), item);
			}
		}
		_streamNavmeshUpdateSettings.Take(_cutCoords);
		if (BlockMeta.Version <= 1 || !Config.IgnoreConnectionAndCutting)
		{
			foreach (Vector2Int key in _incomingCutTiles.Keys)
			{
				_streamNavmeshUpdateSettings.UpdateDirtyTile(key.x, key.y, _cutCoords);
			}
			_cutBatch = _streamNavmeshUpdateSettings.PrepareDirtyTiles(_cutCoords, _incomingCutTiles);
		}
		_incomingCutTiles.Clear();
		StreamNavmeshUpdateSettings.CutBatch cutBatch = _cutBatch;
		_cutTask = ((cutBatch == null) ? Task.CompletedTask : Task.Run((Action)cutBatch.Execute));
	}

	private void PumpCutAndCommit()
	{
		if (AstarPath.BackgroundGraphWriteInProgress || (_cutOwner != null && _cutOwner != this))
		{
			return;
		}
		_cutOwner = this;
		if (_cutTask != null && !_cutTask.IsCompleted)
		{
			return;
		}
		bool flag = false;
		try
		{
			AstarPath active = AstarPath.active;
			if ((UnityEngine.Object)(object)active == null)
			{
				throw new InvalidOperationException("AstarPath was destroyed before the loader.");
			}
			if (active.isScanning || active.IsAnyWorkItemInProgress)
			{
				return;
			}
			Graph.RequestLockWorkItem();
			_graphLockHeld = true;
			if (!Graph.SafeToUpdate() || _disposed || AstarPath.BackgroundGraphWriteInProgress || !active.GraphDataJobsCompleted)
			{
				return;
			}
			flag = true;
			using (active.PausePathfinding())
			{
				if (_cutTask == null)
				{
					_readTask.GetAwaiter().GetResult();
					if (_readError != null)
					{
						throw _readError;
					}
					PrepareCut();
				}
				else
				{
					_cutTask.GetAwaiter().GetResult();
					if (_cutBatch != null && !_cutBatch.IsCurrent())
					{
						DisposeCutBatch();
					}
					else
					{
						ApplyRead(_pendingApply);
					}
				}
			}
		}
		catch (Exception arg)
		{
			Debug.LogError($"NavStreamLoader {Graph.name}: cut preparation failed: {arg}");
			_batchFailed = true;
			_retryAfter = Time.realtimeSinceStartup + 1f;
			InvalidatePlan();
			try
			{
				DisposePendingTiles();
			}
			finally
			{
				FinishCutBatch();
				if (!_disposed)
				{
					CurrentStage = Stage.Idle;
				}
			}
		}
		finally
		{
			if (CurrentStage != Stage.Applying && (flag || CurrentStage != Stage.Cutting))
			{
				ReleaseGraphLock();
			}
		}
	}

	private void DisposeCutBatch()
	{
		_cutBatch?.Dispose();
		_cutBatch = null;
		_cutTask = null;
		_incomingCutTiles.Clear();
	}

	private void FinishCutBatch()
	{
		try
		{
			DisposeCutBatch();
		}
		finally
		{
			_pendingApply = null;
			_pendingComplete = null;
			if (_cutOwner == this)
			{
				_cutOwner = null;
			}
		}
	}

	private void ApplyRead(Action apply)
	{
		if (_disposed)
		{
			return;
		}
		AstarPath active = AstarPath.active;
		_applyProtectedCoords.Clear();
		foreach (Vector2Int key in _protectedBlocks.Keys)
		{
			_applyProtectedCoords.Add(key);
		}
		foreach (Vector2Int key2 in m_Coord2AreaName.Keys)
		{
			_applyProtectedCoords.Add(key2);
		}
		_applyIgnoreConnectionAndCutting = Config.IgnoreConnectionAndCutting;
		_applyPause = active.PausePathfinding();
		CurrentStage = Stage.Applying;
		Graph.BeginOffMeshLinkDirtyDeferral();
		PathFinder.BeginApplying();
		try
		{
			active.BeginBackgroundGraphWrite(apply, CompleteApply);
		}
		catch (Exception error)
		{
			CompleteApply(error);
		}
	}

	private void CompleteApply(Exception error)
	{
		try
		{
			try
			{
				DisposePendingTiles();
			}
			finally
			{
				Graph.EndOffMeshLinkDirtyDeferral();
				AstarPath active = AstarPath.active;
				if (OffMeshLinksDirtyBounds.HasValue || active.offMeshLinks.HasPendingUpdates)
				{
					IntRect? offMeshLinksDirtyBounds = OffMeshLinksDirtyBounds;
					if (offMeshLinksDirtyBounds.HasValue)
					{
						IntRect valueOrDefault = offMeshLinksDirtyBounds.GetValueOrDefault();
						Graph.EnsureDirtyBounds(valueOrDefault);
					}
					Graph.RefreshOffMeshLinks(returnPaths: false);
					OffMeshLinksDirtyBounds = null;
				}
			}
			if (error != null)
			{
				throw error;
			}
			if (!_disposed)
			{
				_pendingComplete?.Invoke();
			}
			if (BlockMeta.Version <= 1)
			{
				UpdateCutSystemRect();
			}
			_batchFailed = false;
		}
		catch (Exception arg)
		{
			Debug.LogError($"NavStreamLoader {Graph.name}: batch failed: {arg}");
			_batchFailed = true;
			_retryAfter = Time.realtimeSinceStartup + 1f;
			InvalidatePlan();
		}
		finally
		{
			try
			{
				FlushAndReleaseGraphLock();
			}
			finally
			{
				try
				{
					FinishCutBatch();
				}
				finally
				{
					PathFinder.EndApplying();
					_applyPause.Release();
					if (!_disposed)
					{
						CurrentStage = Stage.Idle;
					}
				}
			}
		}
	}

	private void DisposePendingTile(NavmeshTile tile)
	{
		if (tile == null)
		{
			return;
		}
		NavmeshTile[] tiles = Graph.GetTiles();
		int num = tile.x + tile.z * Graph.tileXCount;
		if (tiles != null && num >= 0 && num < tiles.Length && tiles[num] == tile)
		{
			return;
		}
		if (tile.nodes != null)
		{
			TriangleMeshNode[] nodes = tile.nodes;
			foreach (TriangleMeshNode triangleMeshNode in nodes)
			{
				if (triangleMeshNode != null)
				{
					if (triangleMeshNode.NodeIndex != 0 && !triangleMeshNode.Destroyed)
					{
						triangleMeshNode.Destroy();
					}
					else
					{
						ArrayPool<Connection>.Release(ref triangleMeshNode.connections, allowNonPowerOfTwo: true);
					}
				}
			}
		}
		tile.nodes = null;
		tile.Dispose();
	}

	private void DisposePendingTiles()
	{
		BlockData[] readBlocks = _readBlocks;
		for (int i = 0; i < readBlocks.Length; i++)
		{
			BlockData blockData = readBlocks[i];
			if (blockData.NavmeshTiles != null)
			{
				NavmeshTile[] navmeshTiles = blockData.NavmeshTiles;
				foreach (NavmeshTile tile in navmeshTiles)
				{
					DisposePendingTile(tile);
				}
			}
		}
		_readBlocks = Array.Empty<BlockData>();
		foreach (NavmeshTile item in m_FrameLoadedTileCache)
		{
			DisposePendingTile(item);
		}
		m_FrameLoadedTileCache.Clear();
	}

	public void Dispose(bool disposeUnmanaged = true)
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		_isLoading = false;
		CurrentStage = Stage.Invalid;
		_cts.Cancel();
		AstarPath.CompleteBackgroundGraphWrite(wait: true);
		_readTask.GetAwaiter().GetResult();
		try
		{
			_cutTask?.GetAwaiter().GetResult();
		}
		catch (Exception)
		{
		}
		FinishCutBatch();
		DisposePendingTiles();
		ReleaseGraphLock();
		_cts.Dispose();
		onAreaLoaded = null;
		if (disposeUnmanaged)
		{
			AstarPath.active?.data.RemoveGraph(Graph);
		}
		_loadedBlocks.Clear();
		_emptyBlocks.Clear();
		_protectedBlocks.Clear();
		_coordinatesToLoad.Clear();
		_coordinatesToUnload.Clear();
		_cutCoords.Clear();
		m_NavTileDataReader?.Dispose();
		m_NavTileDataReader = null;
		foreach (NavTileDataReader value in m_AreaName2Reader.Values)
		{
			value.Dispose();
		}
		m_AreaName2Reader.Clear();
		m_Coord2AreaName.Clear();
		m_PendingAreaCoords.Clear();
		m_LoadedCoord.Clear();
		m_CoordToLoad.Clear();
		m_CoordToUnload.Clear();
		m_CurCoord = Vector2Int.one * int.MaxValue;
	}

	public void Update(Vector3 pos)
	{
		if (_disposed || _updating || Time.realtimeSinceStartup < _retryAfter)
		{
			return;
		}
		_updating = true;
		try
		{
			AstarPath.CompleteBackgroundGraphWrite();
			if (!_disposed && !AstarPath.BackgroundGraphWriteInProgress)
			{
				if (CurrentStage == Stage.Cutting)
				{
					PumpCutAndCommit();
				}
				else if (m_NavTileDataReader != null)
				{
					UpdateTile(pos);
				}
				else
				{
					UpdateLegacy(pos);
				}
				bool areaLoaded = AreaLoaded;
				bool num = areaLoaded && !_prevAreaLoaded;
				_prevAreaLoaded = areaLoaded;
				if (num)
				{
					Action action = onAreaLoaded;
					onAreaLoaded = null;
					action?.Invoke();
				}
			}
		}
		finally
		{
			_updating = false;
		}
	}

	private void UpdateLegacy(Vector3 pos)
	{
		switch (CurrentStage)
		{
		case Stage.Init:
			using (AstarPath.active.PausePathfinding())
			{
				Graph.EnsureInitializedButNotFill();
			}
			CurrentStage = Stage.Idle;
			break;
		case Stage.Idle:
		{
			UpdateBlock(pos);
			_isLoading = _coordinatesToLoad.Count + _coordinatesToUnload.Count > 0;
			if (!_isLoading)
			{
				if (_cutCoords.Count > 0 || _streamNavmeshUpdateSettings.anyTilesDirty)
				{
					_readTask = Task.CompletedTask;
					_readError = null;
					CommitRead(PostCutNavmesh);
				}
				break;
			}
			string[] loadPaths = new string[_coordinatesToLoad.Count];
			for (int num = 0; num < loadPaths.Length; num++)
			{
				Vector2Int vector2Int = _coordinatesToLoad.get_Item(num);
				loadPaths[num] = (_protectedBlocks.TryGetValue(vector2Int, out var value) ? NavFileHelper.GetAreaBlockFilePath(_sceneName, value, Graph.graphIndex, vector2Int) : NavFileHelper.GetBlockFilePath(_sceneName, Graph.graphIndex, vector2Int));
			}
			StartRead((CancellationToken token) =>
			{
				_readBlocks = GetBlocksToLoad(_coordinatesToLoad, loadPaths, token);
			});
			break;
		}
		case Stage.Loading:
			if (!_readTask.IsCompleted)
			{
				break;
			}
			CommitRead(() =>
			{
				Apply(_readBlocks, GetBlocksToUnload(_coordinatesToUnload));
				_readBlocks = Array.Empty<BlockData>();
				PostCutNavmesh();
			}, () =>
			{
				if (m_BatchAreaRevision == m_AreaRevision)
				{
					foreach (Vector2Int item in _coordinatesToLoad)
					{
						m_PendingAreaCoords.Remove(item);
					}
				}
				_protectedBlocksDirty = m_PendingAreaCoords.Count > 0;
			});
			break;
		}
	}

	public void AddProtectedBlock(Vector2Int coord, string areaName = "")
	{
		if (_disposed || string.IsNullOrEmpty(areaName))
		{
			return;
		}
		_prevAreaLoaded = false;
		if (BlockMeta.Version <= 1)
		{
			_protectedBlocks.set_Item(coord, areaName);
			_protectedBlocksDirty = true;
		}
		else
		{
			if (coord.x < 0 || coord.y < 0 || coord.x >= BlockMeta.TileCountX || coord.y >= BlockMeta.TileCountZ)
			{
				throw new ArgumentOutOfRangeException("coord");
			}
			GenTileReader(areaName);
			m_Coord2AreaName.set_Item(coord, areaName);
			m_IsTileAreaChange = true;
			m_IsFrameLoadDirty = true;
		}
		m_PendingAreaCoords.Add(coord);
		m_AreaRevision++;
	}

	private void UpdateBlock(Vector3 pos)
	{
		_coordinatesToLoad.Clear();
		_coordinatesToUnload.Clear();
		if (_protectedBlocksDirty)
		{
			foreach (Vector2Int pendingAreaCoord in m_PendingAreaCoords)
			{
				if (!HasBlockBudget)
				{
					break;
				}
				_coordinatesToLoad.Add(pendingAreaCoord);
			}
		}
		if (Config.Mode == NavStreamLoader.StreamMode.Full)
		{
			if (BlockMeta.Version > 0)
			{
				int num = ((BlockMeta.BlockMaxTiles != 0) ? (Graph.tileXCount / BlockMeta.BlockMaxTiles) : 0);
				int num2 = ((BlockMeta.BlockMaxTiles != 0) ? (Graph.tileZCount / BlockMeta.BlockMaxTiles) : 0);
				for (int i = 0; i <= num; i++)
				{
					if (!HasBlockBudget)
					{
						break;
					}
					for (int j = 0; j <= num2; j++)
					{
						if (!HasBlockBudget)
						{
							break;
						}
						Vector2Int vector2Int = new Vector2Int(i, j);
						if (BlockMeta.ValidBlocks.Contains(vector2Int) && !_loadedBlocks.ContainsKey(vector2Int) && !_emptyBlocks.Contains(vector2Int) && !_coordinatesToLoad.Contains(vector2Int))
						{
							_coordinatesToLoad.Add(vector2Int);
						}
					}
				}
			}
			else
			{
				Vector2Int blockCoordinate = NavBlockData.GetBlockCoordinate(GraphBounds, GraphBounds.min, BlockMeta.BlockMaxSizeX, BlockMeta.BlockMaxSizeZ);
				Vector2Int blockCoordinate2 = NavBlockData.GetBlockCoordinate(GraphBounds, GraphBounds.max, BlockMeta.BlockMaxSizeX, BlockMeta.BlockMaxSizeZ);
				for (int k = blockCoordinate.x; k <= blockCoordinate2.x; k++)
				{
					if (!HasBlockBudget)
					{
						break;
					}
					for (int l = blockCoordinate.y; l <= blockCoordinate2.y; l++)
					{
						if (!HasBlockBudget)
						{
							break;
						}
						Vector2Int vector2Int2 = new Vector2Int(k, l);
						if (!_loadedBlocks.ContainsKey(vector2Int2) && !_emptyBlocks.Contains(vector2Int2) && !_coordinatesToLoad.Contains(vector2Int2))
						{
							_coordinatesToLoad.Add(vector2Int2);
						}
					}
				}
			}
			_lastLoadCount = _coordinatesToLoad.Count;
			_lastUnloadCount = 0;
			return;
		}
		if (BlockMeta.Version > 0)
		{
			_currentCoord = NavBlockData.GetBlockCoordinate(Graph, pos, BlockMeta.BlockMaxSizeX, BlockMeta.BlockMaxSizeZ);
		}
		else
		{
			_currentCoord = NavBlockData.GetBlockCoordinate(GraphBounds, pos, BlockMeta.BlockMaxSizeX, BlockMeta.BlockMaxSizeZ);
		}
		bool flag = _currentCoord != _lastCoord;
		if (flag)
		{
			_lastCoord = _currentCoord;
			_coordsPending.Clear();
			switch (Config.Mode)
			{
			case NavStreamLoader.StreamMode.Square:
			{
				for (int num3 = -Config.LoadDistance; num3 <= Config.LoadDistance; num3++)
				{
					for (int num4 = -Config.LoadDistance; num4 <= Config.LoadDistance; num4++)
					{
						Vector2Int vector2Int4 = new Vector2Int(_currentCoord.x + num3, _currentCoord.y + num4);
						if (!_protectedBlocks.ContainsKey(vector2Int4) && !_loadedBlocks.ContainsKey(vector2Int4) && !_emptyBlocks.Contains(vector2Int4) && (BlockMeta.Version <= 0 || BlockMeta.ValidBlocks.Contains(vector2Int4)))
						{
							_coordsPending.Add(Vector2Int.Distance(vector2Int4, _currentCoord), vector2Int4);
						}
					}
				}
				break;
			}
			case NavStreamLoader.StreamMode.Diamond:
			{
				for (int m = -Config.LoadDistance; m <= Config.LoadDistance; m++)
				{
					for (int n = -Config.LoadDistance; n <= Config.LoadDistance; n++)
					{
						if (Mathf.Abs(m) + Mathf.Abs(n) <= Config.LoadDistance)
						{
							Vector2Int vector2Int3 = new Vector2Int(_currentCoord.x + m, _currentCoord.y + n);
							if (!_protectedBlocks.ContainsKey(vector2Int3) && !_loadedBlocks.ContainsKey(vector2Int3) && !_emptyBlocks.Contains(vector2Int3) && (BlockMeta.Version <= 0 || BlockMeta.ValidBlocks.Contains(vector2Int3)))
							{
								_coordsPending.Add(Vector2Int.Distance(vector2Int3, _currentCoord), vector2Int3);
							}
						}
					}
				}
				break;
			}
			}
		}
		while (_coordsPending.Count > 0 && (Config.LoadBlockCountPerFrame <= 0 || _coordinatesToLoad.Count < Config.LoadBlockCountPerFrame))
		{
			Vector2Int vector2Int5 = _coordsPending.Values.get_Item(0);
			_coordsPending.RemoveAt(0);
			if (!_protectedBlocks.ContainsKey(vector2Int5) && !_coordinatesToLoad.Contains(vector2Int5))
			{
				_coordinatesToLoad.Add(vector2Int5);
				if (Config.LoadBlockCountPerFrame != 0 && _coordinatesToLoad.Count >= Config.LoadBlockCountPerFrame)
				{
					break;
				}
			}
		}
		if (flag || _lastLoadCount != 0 || _lastUnloadCount != 0)
		{
			Config.UnloadDistance = Mathf.Max(Config.UnloadDistance, Config.LoadDistance);
			float num5 = Config.UnloadDistance;
			if (Config.Mode == NavStreamLoader.StreamMode.Square)
			{
				num5 *= 1.4143f;
			}
			foreach (KeyValuePair<Vector2Int, BlockData> loadedBlock in _loadedBlocks)
			{
				if (!_protectedBlocks.ContainsKey(loadedBlock.Key) && !(Vector2Int.Distance(loadedBlock.Key, _currentCoord) <= num5))
				{
					_coordinatesToUnload.Add(loadedBlock.Key);
					_coordinatesToLoad.Remove(loadedBlock.Key);
					if (Config.UnloadBlockCountPerFrame != 0 && _coordinatesToUnload.Count >= Config.UnloadBlockCountPerFrame)
					{
						break;
					}
				}
			}
		}
		_lastLoadCount = _coordinatesToLoad.Count;
		_lastUnloadCount = _coordinatesToUnload.Count;
	}

	public BlockData[] GetBlocksToLoad(List<Vector2Int> coordinates, string[] loadPaths)
	{
		return GetBlocksToLoad(coordinates, loadPaths, CancellationToken.None);
	}

	public BlockData[] GetBlocksToLoad(List<Vector2Int> coordinates, string[] loadPaths, CancellationToken cancellationToken)
	{
		BlockData[] array = new BlockData[coordinates.Count];
		float tileWorldSizeX = Graph.TileWorldSizeX;
		Dictionary<uint, TriangleMeshNode> nodeRef = new Dictionary<uint, TriangleMeshNode>();
		bool flag = false;
		try
		{
			for (int i = 0; i < coordinates.Count; i++)
			{
				Vector2Int vector2Int = coordinates.get_Item(i);
				string text = loadPaths[i];
				if (text == null)
				{
					throw new InvalidDataException($"Missing block path: {vector2Int}");
				}
				if (BlockMeta.Version == 0)
				{
					float x = (float)vector2Int.x * BlockMeta.BlockMaxSizeX + GraphBounds.center.x;
					float z = (float)vector2Int.y * BlockMeta.BlockMaxSizeZ + GraphBounds.center.z;
					float y = GraphBounds.center.y;
					float y2 = GraphBounds.size.y;
					Bounds bounds = new Bounds(new Vector3(x, y, z), new Vector3(BlockMeta.BlockMaxSizeX - tileWorldSizeX, y2, BlockMeta.BlockMaxSizeZ - tileWorldSizeX));
					if (!GraphBounds.Intersects(bounds))
					{
						array[i] = new BlockData
						{
							Coord = vector2Int,
							NavmeshTiles = Array.Empty<NavmeshTile>()
						};
						continue;
					}
				}
				if (cancellationToken.IsCancellationRequested)
				{
					flag = true;
					break;
				}
				byte[] bytes = NavFileHelper.Load(text);
				BlockData? blockData = ((BlockMeta.Version > 0) ? NavBlockDataReader.DeserializeAndBuildBlock(bytes, Graph, vector2Int, nodeRef) : NavBlockDataReader.DeserializeAndBuildBlockLegacy(bytes, Graph, vector2Int, nodeRef));
				if (!blockData.HasValue)
				{
					throw new InvalidDataException($"Cannot read nav block {Graph.name}: {vector2Int}");
				}
				BlockData value = blockData.Value;
				array[i] = value;
			}
			if (flag)
			{
				BlockData[] array2 = array;
				for (int j = 0; j < array2.Length; j++)
				{
					BlockData blockData2 = array2[j];
					if (blockData2.NavmeshTiles != null)
					{
						NavmeshTile[] navmeshTiles = blockData2.NavmeshTiles;
						for (int k = 0; k < navmeshTiles.Length; k++)
						{
							DisposeDetachedTile(navmeshTiles[k]);
						}
					}
				}
				return Array.Empty<BlockData>();
			}
			return array;
		}
		catch
		{
			BlockData[] array3 = array;
			for (int j = 0; j < array3.Length; j++)
			{
				BlockData blockData3 = array3[j];
				if (blockData3.NavmeshTiles != null)
				{
					NavmeshTile[] navmeshTiles = blockData3.NavmeshTiles;
					for (int k = 0; k < navmeshTiles.Length; k++)
					{
						DisposeDetachedTile(navmeshTiles[k]);
					}
				}
			}
			throw;
		}
	}

	private static void DisposeDetachedTile(NavmeshTile tile)
	{
		NavTileDataReader.DisposeUncommittedTile(tile);
	}

	public BlockData[] GetBlocksToUnload(List<Vector2Int> coordinates)
	{
		BlockData[] array = new BlockData[coordinates.Count];
		for (int i = 0; i < coordinates.Count; i++)
		{
			Vector2Int vector2Int = coordinates.get_Item(i);
			if (!((CurrentStage == Stage.Applying) ? _applyProtectedCoords.Contains(vector2Int) : _protectedBlocks.ContainsKey(vector2Int)))
			{
				BlockData blockData = _loadedBlocks.get_Item(vector2Int);
				array[i] = blockData;
			}
		}
		return array;
	}

	public void Apply(BlockData[] blocksToLoad, BlockData[] blocksToUnload)
	{
		if (Graph.GetTiles() == null)
		{
			throw new InvalidOperationException("Graph tiles are not initialized.");
		}
		Graph.StartBatchTileUpdate();
		BlockData[] array;
		try
		{
			array = blocksToUnload;
			for (int i = 0; i < array.Length; i++)
			{
				BlockData blockData = array[i];
				if (blockData.NavmeshTiles != null)
				{
					if (blockData.NavmeshTiles.Length != 0)
					{
						MarkOffMeshLinksDirty(blockData.Rect);
						Graph.ResetTiles(blockData.Rect);
					}
					_loadedBlocks.Remove(blockData.Coord);
				}
			}
			array = blocksToLoad;
			for (int i = 0; i < array.Length; i++)
			{
				BlockData blockData2 = array[i];
				if (blockData2.NavmeshTiles == null)
				{
					continue;
				}
				if (blockData2.NavmeshTiles.Length != 0)
				{
					MarkOffMeshLinksDirty(blockData2.Rect);
					Graph.ResetTiles(blockData2.Rect);
				}
				if (_loadedBlocks.TryGetValue(blockData2.Coord, out var value))
				{
					if (value.NavmeshTiles.Length != 0)
					{
						MarkOffMeshLinksDirty(value.Rect);
						Graph.ResetTiles(value.Rect);
					}
					_loadedBlocks.Remove(blockData2.Coord);
				}
			}
		}
		finally
		{
			Graph.EndBatchTileUpdate(dirtyBounds: false);
		}
		array = blocksToLoad;
		for (int i = 0; i < array.Length; i++)
		{
			BlockData blockData3 = array[i];
			if (blockData3.NavmeshTiles != null)
			{
				NavmeshTile[] navmeshTiles = blockData3.NavmeshTiles;
				for (int j = 0; j < navmeshTiles.Length; j++)
				{
					RecastGraph.InitNodes(navmeshTiles[j].nodes);
				}
			}
		}
		array = blocksToLoad;
		for (int i = 0; i < array.Length; i++)
		{
			BlockData blockData4 = array[i];
			if (blockData4.NavmeshTiles != null)
			{
				PaveBlock(blockData4);
				_loadedBlocks.Add(blockData4.Coord, blockData4);
				if (blockData4.NavmeshTiles.Length == 0)
				{
					_emptyBlocks.Add(blockData4.Coord);
				}
				else
				{
					_emptyBlocks.Remove(blockData4.Coord);
				}
			}
		}
	}

	private void PaveBlock(BlockData block)
	{
		NavmeshTile[] navmeshTiles = block.NavmeshTiles;
		foreach (NavmeshTile navmeshTile in navmeshTiles)
		{
			Graph.PaveTile(navmeshTile);
			if (RecastGraph.RemoveInvalidConnections(navmeshTile.nodes))
			{
				Graph.ConnectBlockEdgeTiles(navmeshTile, block.Rect);
			}
		}
	}

	private void UpdateCutSystemRect()
	{
		if (_loadedBlocks.Count != 0)
		{
			Dictionary<Vector2Int, BlockData>.Enumerator enumerator = _loadedBlocks.GetEnumerator();
			enumerator.MoveNext();
			IntRect intRect = enumerator.Current.Value.Rect;
			while (enumerator.MoveNext())
			{
				intRect = IntRect.Union(intRect, enumerator.Current.Value.Rect);
			}
			_streamNavmeshUpdateSettings.UpdateRect(intRect);
		}
	}

	private void PostCutNavmesh()
	{
		if (_cutCoords.Count == 0)
		{
			return;
		}
		foreach (Vector2Int cutCoord in _cutCoords)
		{
			MarkOffMeshLinksDirty(new IntRect(cutCoord.x, cutCoord.y, cutCoord.x, cutCoord.y));
		}
		try
		{
			_cutBatch?.Apply();
		}
		finally
		{
		}
		_cutCoords.Clear();
	}

	private void ReleaseGraphLock()
	{
		if (_graphLockHeld)
		{
			_graphLockHeld = false;
			Graph.UnLockWorkItem();
		}
	}

	private void MarkOffMeshLinksDirty(IntRect bounds)
	{
		OffMeshLinksDirtyBounds = (OffMeshLinksDirtyBounds.HasValue ? IntRect.Union(OffMeshLinksDirtyBounds.Value, bounds) : bounds);
	}

	private void FlushAndReleaseGraphLock()
	{
		if (!_graphLockHeld)
		{
			return;
		}
		try
		{
			Graph.FlushDeferredDispose();
		}
		catch (Exception arg)
		{
			Debug.LogError($"NavStreamLoader: FlushDeferredDispose failed: {arg}");
		}
		finally
		{
			ReleaseGraphLock();
		}
	}

	public bool RetileByGlobalConfig()
	{
		if (BlockMeta.Version < 2)
		{
			return false;
		}
		if (Config.Mode == NavStreamLoader.StreamMode.Full)
		{
			m_IsFrameLoadDirty = true;
			return true;
		}
		RetileConfigs config = RetileGlobalConfig.Config;
		if (config?.Nav == null || !config.Nav.IsValid)
		{
			return false;
		}
		Retile(config.Nav.TileSize);
		return true;
	}

	public void Retile(float range)
	{
		if (BlockMeta.Version >= 2)
		{
			if (range < 0f || float.IsNaN(range) || float.IsInfinity(range) || BlockMeta.TileSizeX <= 0f || BlockMeta.TileSizeZ <= 0f)
			{
				throw new ArgumentOutOfRangeException("range");
			}
			m_LoadTileRange = Mathf.Max(Mathf.CeilToInt(range / BlockMeta.TileSizeX), Mathf.CeilToInt(range / BlockMeta.TileSizeZ));
			m_IsFrameLoadDirty = true;
		}
	}

	private void UpdateTile(Vector3 pos)
	{
		switch (CurrentStage)
		{
		case Stage.Init:
			using (AstarPath.active.PausePathfinding())
			{
				Graph.EnsureInitializedButNotFill();
			}
			CurrentStage = Stage.Idle;
			break;
		case Stage.Idle:
			UpdateTileOnIdleState(pos);
			break;
		case Stage.Loading:
			if (_readTask.IsCompleted)
			{
				CommitTileRead();
			}
			break;
		}
	}

	private void CommitTileRead()
	{
		CommitRead(() =>
		{
			InternalApplyNavmeshTile(_cutCoords);
		}, () =>
		{
			if (m_BatchAreaRevision == m_AreaRevision)
			{
				foreach (Vector2Int item in m_CoordToLoad)
				{
					m_PendingAreaCoords.Remove(item);
				}
			}
			m_IsTileAreaChange = m_PendingAreaCoords.Count > 0;
		});
		m_IsFrameLoadDirty = true;
	}

	private void QueueTile(Vector2Int coord)
	{
		if (HasTileBudget && coord.x >= 0 && coord.y >= 0 && coord.x < BlockMeta.TileCountX && coord.y < BlockMeta.TileCountZ && !m_CoordToLoad.Contains(coord) && (!m_LoadedCoord.Contains(coord) || m_PendingAreaCoords.Contains(coord)))
		{
			m_CoordToLoad.Add(coord);
		}
	}

	private void PlanTileBatch(Vector2Int tileCoord)
	{
		m_CurCoord = tileCoord;
		m_CoordToLoad.Clear();
		m_CoordToUnload.Clear();
		if (m_PendingAreaCoords.Count > 0)
		{
			m_TileCandidates.Clear();
			m_TileCandidates.AddRange(m_PendingAreaCoords);
			m_TileCandidates.Sort(CompareTileDistance);
			foreach (Vector2Int tileCandidate in m_TileCandidates)
			{
				QueueTile(tileCandidate);
				if (!HasTileBudget)
				{
					break;
				}
			}
		}
		if (Config.Mode == NavStreamLoader.StreamMode.Full)
		{
			for (int i = 0; i < BlockMeta.TileCountZ; i++)
			{
				if (!HasTileBudget)
				{
					break;
				}
				for (int j = 0; j < BlockMeta.TileCountX; j++)
				{
					if (!HasTileBudget)
					{
						break;
					}
					QueueTile(new Vector2Int(j, i));
				}
			}
			return;
		}
		int num = Mathf.Max(0, tileCoord.x - m_LoadTileRange);
		int num2 = Mathf.Min(BlockMeta.TileCountX - 1, tileCoord.x + m_LoadTileRange);
		int num3 = Mathf.Max(0, tileCoord.y - m_LoadTileRange);
		int num4 = Mathf.Min(BlockMeta.TileCountZ - 1, tileCoord.y + m_LoadTileRange);
		m_TileCandidates.Clear();
		if (HasTileBudget)
		{
			for (int k = num3; k <= num4; k++)
			{
				for (int l = num; l <= num2; l++)
				{
					Vector2Int item = new Vector2Int(l, k);
					if (!m_LoadedCoord.Contains(item))
					{
						m_TileCandidates.Add(item);
					}
				}
			}
			m_TileCandidates.Sort(CompareTileDistance);
			foreach (Vector2Int tileCandidate2 in m_TileCandidates)
			{
				QueueTile(tileCandidate2);
				if (!HasTileBudget)
				{
					break;
				}
			}
		}
		int num5 = m_LoadTileRange + 1;
		foreach (Vector2Int item2 in m_LoadedCoord)
		{
			if (!m_Coord2AreaName.ContainsKey(item2) && (Mathf.Abs(item2.x - tileCoord.x) > num5 || Mathf.Abs(item2.y - tileCoord.y) > num5))
			{
				m_CoordToUnload.Add(item2);
				if (Config.UnloadBlockCountPerFrame > 0 && m_CoordToUnload.Count >= Config.UnloadBlockCountPerFrame)
				{
					break;
				}
			}
		}
	}

	private void UpdateTileOnIdleState(Vector3 pos)
	{
		Vector2Int blockCoordinate = NavBlockData.GetBlockCoordinate(Graph, pos, BlockMeta.TileSizeX, BlockMeta.TileSizeZ);
		if (m_IsFrameLoadDirty || (Config.Mode != NavStreamLoader.StreamMode.Full && blockCoordinate != m_CurCoord))
		{
			m_IsFrameLoadDirty = false;
			PlanTileBatch(blockCoordinate);
			if (m_CoordToLoad.Count > 0 || m_CoordToUnload.Count > 0)
			{
				StartTileRead();
				return;
			}
		}
		if (_cutCoords.Count > 0 || (_streamNavmeshUpdateSettings.anyTilesDirty && _streamNavmeshUpdateSettings.ValidateDirtyTile() > 0))
		{
			m_CoordToLoad.Clear();
			m_CoordToUnload.Clear();
			StartTileRead();
		}
	}

	private int CompareTileDistance(Vector2Int a, Vector2Int b)
	{
		int num = (a - m_CurCoord).sqrMagnitude.CompareTo((b - m_CurCoord).sqrMagnitude);
		if (num != 0)
		{
			return num;
		}
		num = a.y.CompareTo(b.y);
		if (num == 0)
		{
			return a.x.CompareTo(b.x);
		}
		return num;
	}

	private void StartTileRead()
	{
		_streamNavmeshUpdateSettings.Take(_cutCoords);
		foreach (Vector2Int item in m_CoordToLoad)
		{
			_streamNavmeshUpdateSettings.UpdateDirtyTile(item.x, item.y, _cutCoords);
		}
		m_BatchAreaRevision = m_AreaRevision;
		m_BatchReaders.Clear();
		foreach (Vector2Int item2 in m_CoordToLoad)
		{
			m_BatchReaders.Add(m_Coord2AreaName.TryGetValue(item2, out var value) ? m_AreaName2Reader.get_Item(value) : m_NavTileDataReader);
		}
		if (m_CoordToLoad.Count == 0)
		{
			_readTask = Task.CompletedTask;
			_readError = null;
			CommitTileRead();
		}
		else
		{
			StartRead(ReadTiles);
		}
	}

	private void ReadTiles(CancellationToken token)
	{
		for (int i = 0; i < m_CoordToLoad.Count; i++)
		{
			token.ThrowIfCancellationRequested();
			Vector2Int vector2Int = m_CoordToLoad.get_Item(i);
			NavmeshTile navmeshTile = m_BatchReaders.get_Item(i).Read(Graph, vector2Int.x, vector2Int.y);
			if (navmeshTile == null)
			{
				throw new InvalidDataException($"Cannot read nav tile {Graph.name}: {vector2Int}");
			}
			m_FrameLoadedTileCache.Add(navmeshTile);
		}
	}

	private NavTileDataReader GenTileReader(string areaName = null)
	{
		if (string.IsNullOrEmpty(areaName))
		{
			return m_NavTileDataReader;
		}
		if (!m_AreaName2Reader.TryGetValue(areaName, out var value))
		{
			value = new NavTileDataReader();
			value.Init(BlockMeta, _sceneName, Graph.graphIndex, areaName);
			m_AreaName2Reader.Add(areaName, value);
		}
		return value;
	}

	private void InternalApplyNavmeshTile(List<Vector2Int> cutCoords)
	{
		if (Graph.GetTiles() == null)
		{
			throw new InvalidOperationException("Graph tiles are not initialized.");
		}
		bool flag = ((CurrentStage == Stage.Applying) ? _applyIgnoreConnectionAndCutting : Config.IgnoreConnectionAndCutting);
		Graph.StartBatchTileUpdate();
		try
		{
			foreach (Vector2Int item in m_CoordToUnload)
			{
				if (!((CurrentStage == Stage.Applying) ? _applyProtectedCoords.Contains(item) : m_Coord2AreaName.ContainsKey(item)))
				{
					MarkOffMeshLinksDirty(new IntRect(item.x, item.y, item.x, item.y));
					Graph.ResetTile(item.x, item.y);
					m_LoadedCoord.Remove(item);
				}
			}
			foreach (NavmeshTile item2 in m_FrameLoadedTileCache)
			{
				MarkOffMeshLinksDirty(new IntRect(item2.x, item2.z, item2.x, item2.z));
				Graph.ResetTile(item2.x, item2.z);
				m_LoadedCoord.Remove(new Vector2Int(item2.x, item2.z));
			}
		}
		finally
		{
			Graph.EndBatchTileUpdate(dirtyBounds: false);
		}
		foreach (NavmeshTile item3 in m_FrameLoadedTileCache)
		{
			if (!flag)
			{
				RecastGraph.InitNodes(item3.nodes);
			}
			Graph.PaveTile(item3);
			if (!flag && RecastGraph.RemoveInvalidConnections(item3.nodes))
			{
				Graph.ConnectBlockEdgeTiles(item3);
			}
			m_LoadedCoord.Add(new Vector2Int(item3.x, item3.z));
		}
		m_FrameLoadedTileCache.Clear();
		if (!flag)
		{
			foreach (Vector2Int cutCoord in cutCoords)
			{
				MarkOffMeshLinksDirty(new IntRect(cutCoord.x, cutCoord.y, cutCoord.x, cutCoord.y));
			}
			_cutBatch?.Apply();
		}
		cutCoords.Clear();
	}
}
