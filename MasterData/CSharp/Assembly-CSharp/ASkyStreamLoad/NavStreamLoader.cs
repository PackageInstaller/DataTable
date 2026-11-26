using System;
using AstarPathfindingProject.MjPatch;
using Azur.Gameplay.Log;
using Pathfinding;
using UnityEngine;

namespace ASkyStreamLoad;

public class NavStreamLoader
{
	public enum StreamMode
	{
		Diamond,
		Square,
		Full
	}

	public struct StreamConfig
	{
		public StreamMode Mode;

		public int LoadDistance;

		public float UnloadDistance;

		public int LoadBlockCountPerFrame;

		public int UnloadBlockCountPerFrame;

		public bool IgnoreConnectionAndCutting;

		public static StreamConfig Default => new StreamConfig
		{
			Mode = StreamMode.Diamond,
			LoadDistance = 2,
			UnloadDistance = 3f,
			LoadBlockCountPerFrame = 1,
			UnloadBlockCountPerFrame = 1
		};
	}

	private string _sceneName;

	private GraphLoader[] _graphLoaders;

	public string SceneName => _sceneName;

	public int GraphCount => _graphLoaders?.Length ?? 0;

	public void Init(string sceneName)
	{
		if ((UnityEngine.Object)(object)AstarPath.active == null)
		{
			return;
		}
		_sceneName = sceneName;
		byte[] array = NavFileHelper.Load(NavFileHelper.GetSettingsPath(sceneName));
		if (array != null)
		{
			ClearAll();
			AstarPath.active.data.DeserializeGraphs(array);
			ManjuuABPath.WaterDepths.Clear();
			WaterDepthGrid waterDepthGrid = NavTileDataReader.DeserializeWaterDepthData(NavFileHelper.GetWaterDepthFilePath(sceneName));
			if (waterDepthGrid != null)
			{
				ManjuuABPath.WaterDepths = waterDepthGrid;
			}
			NavGraph[] graphs = AstarPath.active.graphs;
			_graphLoaders = new GraphLoader[graphs.Length];
			if (graphs.Length == 0)
			{
				MJLog.LogError("NavStreamLoader: No Graphs Found In Scene {0}", sceneName);
			}
		}
	}

	public void InitAllGraphs(StreamConfig config)
	{
		if (_graphLoaders != null)
		{
			for (uint num = 0u; num < _graphLoaders.Length; num++)
			{
				InitGraph(num, config);
			}
		}
	}

	public void InitGraph(uint graphIndex)
	{
		InitGraph(graphIndex, StreamConfig.Default);
	}

	public void InitGraph(uint graphIndex, StreamConfig config)
	{
		NavGraph[] graphs = AstarPath.active.graphs;
		if (graphs.Length <= graphIndex)
		{
			MJLog.LogError("Graph {0}:{1} Is Out of Range", _sceneName, graphIndex);
			return;
		}
		if (_graphLoaders == null || _graphLoaders.Length <= graphIndex)
		{
			Array.Resize(ref _graphLoaders, graphs.Length);
		}
		if (!(graphs[graphIndex] is RecastGraph recastGraph))
		{
			_graphLoaders[graphIndex] = null;
			return;
		}
		GraphLoader graphLoader = _graphLoaders[graphIndex];
		if (graphLoader == null || graphLoader.Graph != recastGraph)
		{
			BlockMeta? blockMeta = LoadMeta(_sceneName, recastGraph);
			if (blockMeta.HasValue)
			{
				_graphLoaders[graphIndex] = new GraphLoader(_sceneName, recastGraph, blockMeta.Value, config);
			}
		}
	}

	public GraphLoader AddGraph(uint graphIndex, StreamConfig config, BlockMeta meta, string sceneName, string areaName = null)
	{
		NavGraph[] graphs = AstarPath.active.graphs;
		if (graphIndex >= graphs.Length)
		{
			MJLog.LogError("New graph index {0} out of range, graphs count {1}", graphIndex, graphs.Length);
			return null;
		}
		if (_graphLoaders == null)
		{
			_graphLoaders = new GraphLoader[graphs.Length];
		}
		if (graphIndex >= _graphLoaders.Length)
		{
			Array.Resize(ref _graphLoaders, graphs.Length);
		}
		if (_graphLoaders[graphIndex] != null)
		{
			MJLog.LogError("Graph loader already exists at index {0}", graphIndex);
			return null;
		}
		if (!(graphs[graphIndex] is RecastGraph graph))
		{
			return null;
		}
		if (!IsMetaSupported(sceneName, graph, meta))
		{
			return null;
		}
		_graphLoaders[graphIndex] = new GraphLoader(sceneName, graph, meta, config, areaName);
		return _graphLoaders[graphIndex];
	}

	public void RemoveGraph(RecastGraph graph)
	{
		if (graph == null)
		{
			return;
		}
		AstarPath.CompleteBackgroundGraphWrite(wait: true);
		for (int i = 0; i < (_graphLoaders?.Length ?? 0); i++)
		{
			GraphLoader graphLoader = _graphLoaders[i];
			if (graphLoader != null && graphLoader.Graph == graph)
			{
				ClearGraph((uint)i);
				return;
			}
		}
		AstarPath active = AstarPath.active;
		if ((UnityEngine.Object)(object)active != null && Array.IndexOf(active.graphs, graph) >= 0)
		{
			active.data.RemoveGraph(graph);
		}
	}

	private static BlockMeta? LoadMeta(string sceneName, RecastGraph graph)
	{
		BlockMeta? blockMeta = NavBlockDataReader.DeserializeBlockMeta(NavFileHelper.Load(NavFileHelper.GetGraphMetaPath(sceneName, graph.graphIndex)));
		if (!blockMeta.HasValue)
		{
			MJLog.LogError("Failed To Deserialize Block Meta");
			return null;
		}
		BlockMeta value = blockMeta.Value;
		if (!IsMetaSupported(sceneName, graph, value))
		{
			return null;
		}
		if (value.BlockMaxTiles == 0)
		{
			return value;
		}
		float num = (float)(value.BlockMaxTiles * graph.editorTileSize) * graph.cellSize;
		if (!Mathf.Approximately(num, value.BlockMaxSizeX))
		{
			MJLog.LogError("Mismatched block meta data, expected {0}, but got {1}", num, value.BlockMaxSizeX);
		}
		return value;
	}

	private static bool IsMetaSupported(string sceneName, RecastGraph graph, BlockMeta meta)
	{
		if (meta.Version != 0)
		{
			return true;
		}
		MJLog.LogError("NavStreamLoader: V0 navigation data is not supported, scene {0}, graph {1}:{2}. Re-export as V1 or V2.", sceneName, graph.graphIndex, graph.name);
		return false;
	}

	public GraphLoader GetGraphLoader(int graphIndex)
	{
		if (_graphLoaders != null && graphIndex >= 0 && _graphLoaders.Length > graphIndex)
		{
			return _graphLoaders[graphIndex];
		}
		return null;
	}

	public GraphLoader GetGraphLoader(uint graphIndex)
	{
		return GetGraphLoader((int)graphIndex);
	}

	public void Update(Vector3 pos, Predicate<int> shouldUpdate = null)
	{
		if (_graphLoaders == null)
		{
			return;
		}
		GraphLoader[] graphLoaders = _graphLoaders;
		for (int i = 0; i < graphLoaders.Length; i++)
		{
			GraphLoader graphLoader = graphLoaders[i];
			if (shouldUpdate == null || shouldUpdate(i) || (graphLoader != null && graphLoader.CurrentStage == GraphLoader.Stage.Loading) || (graphLoader != null && graphLoader.CurrentStage == GraphLoader.Stage.Cutting) || (graphLoader != null && graphLoader.CurrentStage == GraphLoader.Stage.Applying))
			{
				graphLoader?.Update(pos);
			}
			if (_graphLoaders != graphLoaders)
			{
				return;
			}
		}
		TryRefreshOffMeshLinks();
	}

	private void TryRefreshOffMeshLinks()
	{
		if (AstarPath.BackgroundGraphWriteInProgress)
		{
			return;
		}
		GraphLoader[] graphLoaders = _graphLoaders;
		if (graphLoaders == null)
		{
			return;
		}
		GraphLoader graphLoader = null;
		bool flag = false;
		GraphLoader[] array = graphLoaders;
		foreach (GraphLoader graphLoader2 in array)
		{
			if (graphLoader2 != null)
			{
				if (graphLoader == null)
				{
					graphLoader = graphLoader2;
				}
				flag |= graphLoader2.OffMeshLinksDirtyBounds.HasValue;
			}
		}
		AstarPath active = AstarPath.active;
		if (graphLoader == null || (UnityEngine.Object)(object)active == null || (!flag && !active.offMeshLinks.HasPendingUpdates))
		{
			return;
		}
		using (active.PausePathfinding())
		{
			array = _graphLoaders;
			foreach (GraphLoader graphLoader3 in array)
			{
				IntRect? intRect = graphLoader3?.OffMeshLinksDirtyBounds;
				if (intRect.HasValue)
				{
					IntRect valueOrDefault = intRect.GetValueOrDefault();
					graphLoader3.Graph.EnsureDirtyBounds(valueOrDefault);
				}
			}
			graphLoader.Graph.RefreshOffMeshLinks();
		}
		if (_graphLoaders != graphLoaders)
		{
			return;
		}
		array = graphLoaders;
		foreach (GraphLoader graphLoader4 in array)
		{
			if (graphLoader4 != null)
			{
				graphLoader4.OffMeshLinksDirtyBounds = null;
			}
		}
	}

	public void ClearAll()
	{
		AstarPath.CompleteBackgroundGraphWrite(wait: true);
		AstarPath active = AstarPath.active;
		GraphLoader[] graphLoaders = _graphLoaders;
		NavGraph[] array = active?.graphs;
		NavGraph[] array2 = ((array == null) ? null : ((NavGraph[])array.Clone()));
		_graphLoaders = null;
		GraphLoader graphLoader = null;
		if (graphLoaders != null)
		{
			GraphLoader[] array3 = graphLoaders;
			foreach (GraphLoader graphLoader2 in array3)
			{
				if (graphLoader == null)
				{
					graphLoader = graphLoader2;
				}
				graphLoader2?.Dispose(disposeUnmanaged: false);
			}
		}
		if ((UnityEngine.Object)(object)active == null)
		{
			return;
		}
		using (active.PausePathfinding())
		{
			graphLoader?.Graph.FlushPathReturnQueue();
			if (_graphLoaders == null && active.graphs == array)
			{
				active.data.ClearGraphs();
			}
			else if (array2 != null)
			{
				NavGraph[] array4 = array2;
				foreach (NavGraph navGraph in array4)
				{
					if (navGraph != null && Array.IndexOf(active.graphs, navGraph) >= 0)
					{
						active.data.RemoveGraph(navGraph);
					}
				}
			}
			graphLoader?.Graph.RefreshOffMeshLinks();
		}
	}

	public void ClearGraph(uint graphIndex)
	{
		if (_graphLoaders == null || _graphLoaders.Length <= graphIndex)
		{
			return;
		}
		GraphLoader graphLoader = _graphLoaders[graphIndex];
		_graphLoaders[graphIndex] = null;
		if (graphLoader == null)
		{
			return;
		}
		graphLoader.Dispose(disposeUnmanaged: false);
		AstarPath active = AstarPath.active;
		if ((UnityEngine.Object)(object)active == null)
		{
			return;
		}
		using (active.PausePathfinding())
		{
			graphLoader.Graph.FlushPathReturnQueue();
			if (Array.IndexOf(active.graphs, graphLoader.Graph) >= 0)
			{
				active.data.RemoveGraph(graphLoader.Graph);
			}
			graphLoader.Graph.RefreshOffMeshLinks();
		}
	}
}
