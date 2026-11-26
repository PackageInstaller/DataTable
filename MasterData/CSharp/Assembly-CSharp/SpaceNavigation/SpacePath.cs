using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Pathfinding.Drawing;
using SpaceNavigation.Chunked;
using TaggedAlloc;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace SpaceNavigation;

public class SpacePath : MonoBehaviour
{
	private sealed class CachedChunk
	{
		public PackState Pack;

		public ChunkNavData Data;
	}

	private sealed class PackState
	{
		public FileStream Stream;

		public ChunkNavPackManifest Manifest;

		public Dictionary<int2, ChunkNavPackEntry> Entries;

		public Dictionary<int2, List<int>> PortalNodes;

		public NativePortalGraph NativeGraph;

		public NativeParallelHashSet<int2> KnownChunks;

		public readonly Dictionary<int2, LinkedListNode<CachedChunk>> ChunkCache = new Dictionary<int2, LinkedListNode<CachedChunk>>();

		public long CacheHits;

		public long CacheMisses;

		public long ChunkReadTicks;
	}

	private enum RequestStage : byte
	{
		Prepare,
		Direct,
		LoadStartPortals,
		StartPortals,
		LoadGoalPortals,
		GoalPortals,
		Route,
		WaitRoute,
		LoadCorridor,
		Detailed,
		Complete
	}

	private sealed class PathRequest : IDisposable
	{
		public Vector3 Start;

		public Vector3 Goal;

		public float Radius;

		public byte RequiredClearance;

		public int PreferredPack;

		public Action<List<Vector3>> Succeeded;

		public Action Failed;

		public RequestStage Stage;

		public PackState Pack;

		public int2 StartChunk;

		public int2 GoalChunk;

		public Dictionary<int, float> StartCosts;

		public Dictionary<int, float> GoalCosts;

		public List<int> CandidateNodes;

		public ChunkNavResidentWorld World;

		public ChunkNavScheduledQuery Query;

		public ChunkNavMultiTargetScheduledQuery PortalQuery;

		public ChunkPortalRouteScheduledQuery RouteQuery;

		public HashSet<int2> Corridor;

		public Queue<int2> ChunksToLoad;

		public List<ChunkNavData> LoadedChunks;

		public Vector3[] PortalTargets;

		public bool Widened;

		public List<Vector3> PartialPath;

		public List<Vector3> ResultPath;

		public void Dispose()
		{
			Query?.Dispose();
			Query = null;
			PortalQuery?.Dispose();
			PortalQuery = null;
			RouteQuery?.Dispose();
			RouteQuery = null;
			World?.Dispose();
			World = null;
			CandidateNodes = null;
			Corridor = null;
			ChunksToLoad = null;
			LoadedChunks = null;
		}
	}

	private const int MaxDetailedIterations = 4194304;

	private static readonly ProfilerMarker s_InitializeMarker = new ProfilerMarker("AirPath.Initialize");

	private static readonly ProfilerMarker s_EnqueueMarker = new ProfilerMarker("AirPath.Enqueue");

	private static readonly ProfilerMarker s_UpdateMarker = new ProfilerMarker("AirPath.Update");

	private static readonly ProfilerMarker s_ReadChunkMarker = new ProfilerMarker("AirPath.ReadChunk");

	private static readonly ProfilerMarker s_CreateWorldMarker = new ProfilerMarker("AirPath.CreateWorld");

	private static readonly ProfilerMarker s_SchedulePathJobMarker = new ProfilerMarker("AirPath.SchedulePathJob");

	private static readonly ProfilerMarker s_CompletePathJobMarker = new ProfilerMarker("AirPath.CompletePathJob");

	private static readonly ProfilerMarker s_SchedulePortalJobMarker = new ProfilerMarker("AirPath.SchedulePortalJob");

	private static readonly ProfilerMarker s_CompletePortalJobMarker = new ProfilerMarker("AirPath.CompletePortalJob");

	private static readonly ProfilerMarker s_PortalRouteMarker = new ProfilerMarker("AirPath.PortalRoute");

	private static readonly ProfilerMarker s_CompleteRouteJobMarker = new ProfilerMarker("AirPath.CompleteRouteJob");

	public const int PathRequestLimit = 8;

	public static bool RuntimePathDebugDraw;

	[NonSerialized]
	public string sceneName;

	public string dataFolder = "Assets/ResourcesAssets/NewNavData";

	public List<SpaceVolumeData> volumes = new List<SpaceVolumeData>();

	public bool showRegions;

	public bool showWireframe;

	public bool showWireframeObstacle;

	public bool showConnection;

	public bool showThroughGeometry;

	public bool previewBakedDebugData;

	[Min(0f)]
	public int chunkCacheCapacity = 64;

	[Tooltip("Maximum backing entries per container in an idle query (not bytes or an active search limit). 0 disables idle query retention.")]
	[Min(0f)]
	public int pooledQueryCapacityLimit = 65536;

	private long _discardedQueries;

	[Min(1f)]
	public int chunkLoadCountPerFrame = 1;

	[Min(0f)]
	public float chunkLoadMillisecondsPerFrame = 2f;

	[Min(0f)]
	public float endpointSnapDistance = 3f;

	private readonly List<PackState> _packs = new List<PackState>();

	private readonly List<PathRequest> _requests = new List<PathRequest>();

	private readonly List<PathRequest> _completedRequests = new List<PathRequest>();

	private readonly LinkedList<CachedChunk> _chunkLru = new LinkedList<CachedChunk>();

	private uint _snapshotGeneration;

	private int _nextRequestIndex;

	private int _chunkLoadsRemaining;

	private long _chunkLoadDeadlineTicks;

	private bool _chunkLoadStarted;

	private bool _isUpdating;

	private readonly Stack<PathRequest> _requestPool = new Stack<PathRequest>();

	private readonly Stack<ChunkNavResidentWorld> _worldPool = new Stack<ChunkNavResidentWorld>();

	private readonly Stack<ChunkNavScheduledQuery> _pathQueryPool = new Stack<ChunkNavScheduledQuery>();

	private readonly Stack<ChunkNavMultiTargetScheduledQuery> _portalQueryPool = new Stack<ChunkNavMultiTargetScheduledQuery>();

	private readonly Stack<ChunkPortalRouteScheduledQuery> _routeQueryPool = new Stack<ChunkPortalRouteScheduledQuery>();

	private readonly Stack<HashSet<int2>> _corridorPool = new Stack<HashSet<int2>>();

	private readonly Stack<Queue<int2>> _chunkQueuePool = new Stack<Queue<int2>>();

	private readonly Stack<List<ChunkNavData>> _chunkListPool = new Stack<List<ChunkNavData>>();

	private readonly Stack<List<int>> _candidatePool = new Stack<List<int>>();

	private readonly Stack<Dictionary<int, float>> _costsPool = new Stack<Dictionary<int, float>>();

	public bool IsReady => _packs.Count > 0;

	public void Initialize(string sceneName, string preferredSceneFolder = null)
	{
		using (s_InitializeMarker.Auto())
		{
			this.sceneName = sceneName;
			ClearRuntime(notifyFailure: true);
			string sceneFolder = (string.IsNullOrEmpty(preferredSceneFolder) ? (dataFolder + "/" + sceneName) : preferredSceneFolder);
			string chunkSceneManifestPath = ProjectHelper.GetChunkSceneManifestPath(sceneFolder);
			if ((string.IsNullOrEmpty(chunkSceneManifestPath) || !File.Exists(chunkSceneManifestPath)) && !string.IsNullOrEmpty(preferredSceneFolder))
			{
				sceneFolder = dataFolder + "/" + sceneName;
				chunkSceneManifestPath = ProjectHelper.GetChunkSceneManifestPath(sceneFolder);
			}
			if (string.IsNullOrEmpty(chunkSceneManifestPath) || !File.Exists(chunkSceneManifestPath))
			{
				ProjectHelper.LogWarning("当前场景没有 Chunk 空中寻路索引: " + chunkSceneManifestPath);
				return;
			}
			try
			{
				string[] array = ChunkNavSceneManifestSerializer.Read(chunkSceneManifestPath);
				foreach (string text in array)
				{
					string chunkPackPath = ProjectHelper.GetChunkPackPath(sceneFolder, text);
					if (string.IsNullOrEmpty(chunkPackPath) || !File.Exists(chunkPackPath))
					{
						throw new FileNotFoundException("Chunk 空中寻路 Pack 不存在: " + text, chunkPackPath);
					}
					FileStream fileStream = null;
					try
					{
						fileStream = new FileStream(chunkPackPath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.RandomAccess);
						ChunkNavPackManifest chunkNavPackManifest = ChunkNavPackSerializer.ReadManifest(fileStream);
						Dictionary<int2, ChunkNavPackEntry> dictionary = new Dictionary<int2, ChunkNavPackEntry>(chunkNavPackManifest.Entries.Length);
						ChunkNavPackEntry[] entries = chunkNavPackManifest.Entries;
						for (int j = 0; j < entries.Length; j++)
						{
							ChunkNavPackEntry value = entries[j];
							dictionary.Add(value.Coord, value);
						}
						Dictionary<int2, List<int>> dictionary2 = new Dictionary<int2, List<int>>();
						for (int k = 0; k < chunkNavPackManifest.PortalGraph.Nodes.Length; k++)
						{
							int2 chunk = chunkNavPackManifest.PortalGraph.Nodes[k].Chunk;
							if (!dictionary2.TryGetValue(chunk, out var value2))
							{
								dictionary2.Add(chunk, value2 = new List<int>());
							}
							value2.Add(k);
						}
						PackState packState = new PackState
						{
							Stream = fileStream,
							Manifest = chunkNavPackManifest,
							Entries = dictionary,
							PortalNodes = dictionary2
						};
						_packs.Add(packState);
						fileStream = null;
						packState.NativeGraph = NativePortalGraph.Create(chunkNavPackManifest.PortalGraph);
						chunkNavPackManifest.PortalGraph = null;
						packState.KnownChunks = NativeTagFactory.CreateParallelHashSet<int2>(dictionary.Count, Allocator.Persistent, NativeTagId.SpaceNavigation);
						foreach (int2 key in dictionary.Keys)
						{
							packState.KnownChunks.Add(key);
						}
					}
					finally
					{
						fileStream?.Dispose();
					}
				}
			}
			catch (Exception arg)
			{
				ClearRuntime(notifyFailure: false);
				ProjectHelper.LogError($"加载 Chunk 空中寻路失败: {arg}");
			}
		}
	}

	public bool SearchPathAsync(Vector3 start, Vector3 goal, Action<List<Vector3>> succeeded, Action failed, int preferredPack = -1, float radius = 0f)
	{
		using (s_EnqueueMarker.Auto())
		{
			if (!IsReady || _requests.Count >= 8 || float.IsNaN(radius) || float.IsInfinity(radius) || radius < 0f)
			{
				failed?.Invoke();
				return false;
			}
			_requests.Add(AcquireRequest(start, goal, preferredPack, succeeded, failed));
			return true;
		}
	}

	private PathRequest AcquireRequest(Vector3 start, Vector3 goal, int preferredPack, Action<List<Vector3>> succeeded, Action failed)
	{
		PathRequest pathRequest = ((_requestPool.Count > 0) ? _requestPool.Pop() : new PathRequest());
		pathRequest.Start = start;
		pathRequest.Goal = goal;
		pathRequest.Radius = 0f;
		pathRequest.PreferredPack = preferredPack;
		pathRequest.Succeeded = succeeded;
		pathRequest.Failed = failed;
		pathRequest.Stage = RequestStage.Prepare;
		return pathRequest;
	}

	public void TrimChunkCache()
	{
		TrimChunkCache(Mathf.Max(0, chunkCacheCapacity));
	}

	public void ClearChunkCache()
	{
		_chunkLru.Clear();
		foreach (PackState pack in _packs)
		{
			pack.ChunkCache.Clear();
			pack.CacheHits = 0L;
			pack.CacheMisses = 0L;
			pack.ChunkReadTicks = 0L;
		}
	}

	public void OnUpdate()
	{
		if (_isUpdating)
		{
			return;
		}
		_isUpdating = true;
		try
		{
			AdvanceRequests();
		}
		finally
		{
			_isUpdating = false;
		}
	}

	private void AdvanceRequests()
	{
		using (s_UpdateMarker.Auto())
		{
			ResetChunkLoadBudget();
			List<PathRequest> completedRequests = _completedRequests;
			completedRequests.Clear();
			int count = _requests.Count;
			int num = ((count != 0) ? (_nextRequestIndex % count) : 0);
			for (int i = 0; i < count; i++)
			{
				PathRequest pathRequest = _requests.get_Item((num + i) % count);
				try
				{
					for (int j = 0; j < 32; j++)
					{
						RequestStage stage = pathRequest.Stage;
						int num2 = pathRequest.ChunksToLoad?.Count ?? 0;
						Advance(pathRequest);
						if (pathRequest.Stage == RequestStage.Complete || (pathRequest.Stage == stage && (pathRequest.ChunksToLoad?.Count ?? 0) == num2))
						{
							break;
						}
					}
				}
				catch (Exception arg)
				{
					ProjectHelper.LogError($"Chunk 空中寻路查询失败: {arg}");
					pathRequest.Stage = RequestStage.Complete;
				}
				if (pathRequest.Stage == RequestStage.Complete)
				{
					completedRequests.Add(pathRequest);
				}
			}
			PathRequest pathRequest2 = null;
			for (int k = 1; k <= count; k++)
			{
				PathRequest pathRequest3 = _requests.get_Item((num + k) % count);
				if (pathRequest3.Stage != RequestStage.Complete)
				{
					pathRequest2 = pathRequest3;
					break;
				}
			}
			if (completedRequests != null)
			{
				foreach (PathRequest item in completedRequests)
				{
					_requests.Remove(item);
					ReleaseTransient(item);
				}
			}
			_nextRequestIndex = ((pathRequest2 != null) ? _requests.IndexOf(pathRequest2) : 0);
			if (completedRequests.Count == 0)
			{
				return;
			}
			foreach (PathRequest item2 in completedRequests)
			{
				try
				{
					DrawDebugPath(item2);
					if (item2.ResultPath != null)
					{
						item2.Succeeded?.Invoke(item2.ResultPath);
					}
					else
					{
						item2.Failed?.Invoke();
					}
				}
				catch (Exception arg2)
				{
					ProjectHelper.LogError($"Chunk 空中寻路回调失败: {arg2}");
				}
				RecycleRequest(item2);
			}
		}
	}

	public void Clear()
	{
		ClearRuntime(notifyFailure: true);
	}

	private void Advance(PathRequest request)
	{
		switch (request.Stage)
		{
		case RequestStage.Prepare:
			Prepare(request);
			break;
		case RequestStage.Direct:
			AdvanceDirect(request);
			break;
		case RequestStage.LoadStartPortals:
			AdvancePortalLoad(request, start: true);
			break;
		case RequestStage.StartPortals:
			AdvancePortalCosts(request, start: true);
			break;
		case RequestStage.LoadGoalPortals:
			AdvancePortalLoad(request, start: false);
			break;
		case RequestStage.GoalPortals:
			AdvancePortalCosts(request, start: false);
			break;
		case RequestStage.Route:
			Route(request);
			break;
		case RequestStage.WaitRoute:
			AdvanceRoute(request);
			break;
		case RequestStage.LoadCorridor:
			AdvanceCorridorLoad(request);
			break;
		case RequestStage.Detailed:
			AdvanceDetailed(request);
			break;
		}
	}

	private void Prepare(PathRequest request)
	{
		request.Pack = SelectPack(request.Start, request.Goal, request.PreferredPack, request.Radius);
		if (request.Pack == null)
		{
			request.Stage = RequestStage.Complete;
			return;
		}
		request.RequiredClearance = request.Pack.Manifest.Config.EncodeRequiredClearance(request.Radius);
		request.StartChunk = ChunkNavGrid.WorldToChunk(request.Start, request.Pack.Manifest.Config.Origin);
		request.GoalChunk = ChunkNavGrid.WorldToChunk(request.Goal, request.Pack.Manifest.Config.Origin);
		if (!request.Pack.Entries.ContainsKey(request.StartChunk) || !request.Pack.Entries.ContainsKey(request.GoalChunk))
		{
			request.Stage = RequestStage.Complete;
		}
		else if (math.all(request.StartChunk == request.GoalChunk))
		{
			if (TryLoadChunk(request.Pack, request.StartChunk, out var chunk))
			{
				request.LoadedChunks = AcquireChunkList();
				request.LoadedChunks.Add(chunk);
				request.World = CreateWorld(request.Pack, request.LoadedChunks);
				EnsureEndpoint(request, request.World, isStart: true);
				EnsureEndpoint(request, request.World, isStart: false);
				using (s_SchedulePathJobMarker.Auto())
				{
					request.Query = AcquirePathQuery(request.World, request.Start, request.Goal, request.Radius);
				}
				request.Stage = RequestStage.Direct;
			}
		}
		else
		{
			BeginPortalCosts(request, start: true);
		}
	}

	private void AdvanceDirect(PathRequest request)
	{
		if (!request.Query.IsCompleted)
		{
			return;
		}
		ChunkPathOutput chunkPathOutput;
		using (s_CompletePathJobMarker.Auto())
		{
			chunkPathOutput = request.Query.Complete();
		}
		ReleaseTransient(request);
		if (chunkPathOutput.Result.Condition == ChunkPathCondition.Success)
		{
			request.ResultPath = chunkPathOutput.Points;
			request.Stage = RequestStage.Complete;
			return;
		}
		if (chunkPathOutput.Points.Count > 0)
		{
			request.PartialPath = chunkPathOutput.Points;
		}
		ChunkPathCondition condition = chunkPathOutput.Result.Condition;
		if (condition == ChunkPathCondition.InvalidStart || condition == ChunkPathCondition.InvalidGoal || condition == ChunkPathCondition.InvalidData || condition == ChunkPathCondition.IterationLimit)
		{
			FinishWithPartial(request);
		}
		else
		{
			BeginPortalCosts(request, start: true);
		}
	}

	private void EnsureEndpoint(PathRequest request, ChunkNavResidentWorld world, bool isStart)
	{
		Vector3 vector = (isStart ? request.Start : request.Goal);
		if (ChunkNavGrid.TryLocate(world.View, vector, out var _, request.RequiredClearance) == ChunkLookupStatus.Free)
		{
			return;
		}
		if (endpointSnapDistance > 0f && ChunkNavGrid.TrySnap(world.View, vector, endpointSnapDistance, request.RequiredClearance, out var snapped))
		{
			if (isStart)
			{
				request.Start = snapped;
			}
			else
			{
				request.Goal = snapped;
			}
		}
		else
		{
			ProjectHelper.LogWarning("Chunk 空中寻路端点 snap 失败: " + (isStart ? "start" : "goal") + " " + $"position={vector:F2}, distance={endpointSnapDistance:F2}");
		}
	}

	private void BeginPortalCosts(PathRequest request, bool start)
	{
		ReleaseTransient(request);
		request.Stage = (start ? RequestStage.LoadStartPortals : RequestStage.LoadGoalPortals);
	}

	private void AdvancePortalLoad(PathRequest request, bool start)
	{
		int2 int5 = (start ? request.StartChunk : request.GoalChunk);
		if (!TryLoadChunk(request.Pack, int5, out var chunk))
		{
			return;
		}
		if (request.CandidateNodes != null)
		{
			request.CandidateNodes.Clear();
			_candidatePool.Push(request.CandidateNodes);
		}
		List<int> list = AcquireCandidateList();
		if (request.Pack.PortalNodes.TryGetValue(int5, out var value))
		{
			list.AddRange(value);
		}
		request.CandidateNodes = list;
		if (start)
		{
			request.StartCosts = AcquireCostsMap();
		}
		else
		{
			request.GoalCosts = AcquireCostsMap();
		}
		request.LoadedChunks = AcquireChunkList();
		request.LoadedChunks.Add(chunk);
		request.World = CreateWorld(request.Pack, request.LoadedChunks);
		EnsureEndpoint(request, request.World, start);
		if (request.CandidateNodes.Count > 0)
		{
			int count = request.CandidateNodes.Count;
			if (request.PortalTargets == null || request.PortalTargets.Length != count)
			{
				request.PortalTargets = new Vector3[count];
			}
			for (int i = 0; i < count; i++)
			{
				request.PortalTargets[i] = request.Pack.NativeGraph.View.Nodes.get_Item(request.CandidateNodes.get_Item(i)).Position;
			}
			using (s_SchedulePortalJobMarker.Auto())
			{
				request.PortalQuery = AcquirePortalQuery(request.World, start ? request.Start : request.Goal, request.PortalTargets, request.Radius);
			}
		}
		request.Stage = (start ? RequestStage.StartPortals : RequestStage.GoalPortals);
	}

	private void AdvancePortalCosts(PathRequest request, bool start)
	{
		if (request.PortalQuery != null)
		{
			if (!request.PortalQuery.IsCompleted)
			{
				return;
			}
			ChunkMultiTargetCostOutput chunkMultiTargetCostOutput;
			using (s_CompletePortalJobMarker.Auto())
			{
				chunkMultiTargetCostOutput = request.PortalQuery.Complete();
			}
			if (chunkMultiTargetCostOutput.Result.Condition == ChunkPathCondition.InvalidData)
			{
				throw new InvalidDataException("Portal gateway is invalid");
			}
			Dictionary<int, float> dictionary = (start ? request.StartCosts : request.GoalCosts);
			for (int i = 0; i < chunkMultiTargetCostOutput.Costs.Length; i++)
			{
				if (float.IsFinite(chunkMultiTargetCostOutput.Costs[i]))
				{
					dictionary.set_Item(request.CandidateNodes.get_Item(i), chunkMultiTargetCostOutput.Costs[i]);
				}
			}
		}
		ReleaseTransient(request);
		if (start)
		{
			BeginPortalCosts(request, start: false);
		}
		else
		{
			request.Stage = RequestStage.Route;
		}
	}

	private void Route(PathRequest request)
	{
		using (s_PortalRouteMarker.Auto())
		{
			request.RouteQuery = AcquireRouteQuery();
			request.RouteQuery.Initialize(request.Pack.NativeGraph.View, request.StartChunk, request.GoalChunk, request.StartCosts, request.GoalCosts, request.RequiredClearance);
			request.Stage = RequestStage.WaitRoute;
		}
	}

	private void AdvanceRoute(PathRequest request)
	{
		if (!request.RouteQuery.IsCompleted)
		{
			return;
		}
		ChunkPortalRoute chunkPortalRoute;
		using (s_CompleteRouteJobMarker.Auto())
		{
			chunkPortalRoute = request.RouteQuery.Complete();
		}
		ReleaseTransient(request);
		if (chunkPortalRoute.Condition != ChunkPortalRouteCondition.Success)
		{
			FinishWithPartial(request);
			return;
		}
		HashSet<int2> hashSet = AcquireCorridor();
		foreach (int2 item in chunkPortalRoute.Corridor)
		{
			hashSet.Add(item);
		}
		BeginCorridorLoad(request, hashSet);
	}

	private void BeginCorridorLoad(PathRequest request, HashSet<int2> corridor)
	{
		ReleaseTransient(request);
		ReleaseCorridorState(request);
		request.Corridor = corridor;
		request.ChunksToLoad = AcquireChunkQueue();
		foreach (int2 item in corridor)
		{
			request.ChunksToLoad.Enqueue(item);
		}
		request.LoadedChunks = AcquireChunkList();
		request.Stage = RequestStage.LoadCorridor;
	}

	private void AdvanceCorridorLoad(PathRequest request)
	{
		if (request.ChunksToLoad.Count > 0)
		{
			int2 coord = request.ChunksToLoad.Peek();
			if (TryLoadChunk(request.Pack, coord, out var chunk))
			{
				request.ChunksToLoad.Dequeue();
				request.LoadedChunks.Add(chunk);
			}
		}
		else
		{
			request.World = CreateWorld(request.Pack, request.LoadedChunks);
			using (s_SchedulePathJobMarker.Auto())
			{
				request.Query = AcquirePathQuery(request.World, request.Start, request.Goal, request.Radius);
			}
			request.Stage = RequestStage.Detailed;
		}
	}

	private void AdvanceDetailed(PathRequest request)
	{
		if (!request.Query.IsCompleted)
		{
			return;
		}
		ChunkPathOutput chunkPathOutput;
		using (s_CompletePathJobMarker.Auto())
		{
			chunkPathOutput = request.Query.Complete();
		}
		ReleaseTransient(request);
		if (chunkPathOutput.Result.Condition == ChunkPathCondition.Success)
		{
			request.ResultPath = chunkPathOutput.Points;
			request.Stage = RequestStage.Complete;
			return;
		}
		if (chunkPathOutput.Points.Count > 0)
		{
			request.PartialPath = chunkPathOutput.Points;
		}
		HashSet<int2> widened;
		if (!request.Widened)
		{
			ChunkPathCondition condition = chunkPathOutput.Result.Condition;
			if (condition == ChunkPathCondition.NeedsChunks || condition == ChunkPathCondition.NoPath || condition == ChunkPathCondition.Partial)
			{
				request.Widened = true;
				widened = AcquireCorridor();
				foreach (int2 item in request.Corridor)
				{
					widened.Add(item);
				}
				foreach (int2 item2 in request.Corridor)
				{
					AddIfKnown(new int2(item2.x - 1, item2.y));
					AddIfKnown(new int2(item2.x + 1, item2.y));
					AddIfKnown(new int2(item2.x, item2.y - 1));
					AddIfKnown(new int2(item2.x, item2.y + 1));
				}
				BeginCorridorLoad(request, widened);
				return;
			}
		}
		FinishWithPartial(request);
		void AddIfKnown(int2 coord)
		{
			if (request.Pack.Entries.ContainsKey(coord))
			{
				widened.Add(coord);
			}
		}
	}

	private void FinishWithPartial(PathRequest request)
	{
		request.ResultPath = request.PartialPath;
		request.Stage = RequestStage.Complete;
	}

	private static void DrawDebugPath(PathRequest request)
	{
		if (!RuntimePathDebugDraw)
		{
			return;
		}
		ref CommandBuilder ingame = ref Draw.ingame;
		using (ingame.WithDuration(2f))
		{
			using (ingame.WithColor(Color.blue))
			{
				ingame.SphereOutline(request.Start, 0.3f);
			}
			using (ingame.WithColor(Color.red))
			{
				ingame.SphereOutline(request.Goal, 0.3f);
			}
			List<Vector3> resultPath = request.ResultPath;
			if (resultPath == null || resultPath.Count < 2)
			{
				return;
			}
			using (ingame.WithColor(Color.cyan))
			{
				using (ingame.WithLineWidth(3f))
				{
					for (int i = 1; i < resultPath.Count; i++)
					{
						ingame.Line((float3)resultPath.get_Item(i - 1), (float3)resultPath.get_Item(i));
					}
				}
			}
		}
	}

	private ChunkNavResidentWorld CreateWorld(PackState pack, IReadOnlyList<ChunkNavData> chunks)
	{
		using (s_CreateWorldMarker.Auto())
		{
			ChunkNavResidentWorld chunkNavResidentWorld = ((_worldPool.Count > 0) ? _worldPool.Pop() : new ChunkNavResidentWorld());
			try
			{
				chunkNavResidentWorld.Initialize(pack.Manifest, chunks, ++_snapshotGeneration, Allocator.Persistent, pack.KnownChunks);
				return chunkNavResidentWorld;
			}
			catch
			{
				chunkNavResidentWorld.Dispose();
				throw;
			}
		}
	}

	private ChunkNavScheduledQuery AcquirePathQuery(ChunkNavResidentWorld world, Vector3 start, Vector3 goal, float radius)
	{
		ChunkNavScheduledQuery chunkNavScheduledQuery = ((_pathQueryPool.Count > 0) ? _pathQueryPool.Pop() : new ChunkNavScheduledQuery());
		chunkNavScheduledQuery.Initialize(world, start, goal, 4194304, radius);
		return chunkNavScheduledQuery;
	}

	private ChunkNavMultiTargetScheduledQuery AcquirePortalQuery(ChunkNavResidentWorld world, Vector3 source, IReadOnlyList<Vector3> targets, float radius)
	{
		ChunkNavMultiTargetScheduledQuery chunkNavMultiTargetScheduledQuery = ((_portalQueryPool.Count > 0) ? _portalQueryPool.Pop() : new ChunkNavMultiTargetScheduledQuery());
		chunkNavMultiTargetScheduledQuery.Initialize(world, source, targets, 4194304, radius);
		return chunkNavMultiTargetScheduledQuery;
	}

	private ChunkPortalRouteScheduledQuery AcquireRouteQuery()
	{
		if (_routeQueryPool.Count <= 0)
		{
			return new ChunkPortalRouteScheduledQuery();
		}
		return _routeQueryPool.Pop();
	}

	private HashSet<int2> AcquireCorridor()
	{
		HashSet<int2> hashSet = ((_corridorPool.Count > 0) ? _corridorPool.Pop() : new HashSet<int2>());
		hashSet.Clear();
		return hashSet;
	}

	private Queue<int2> AcquireChunkQueue()
	{
		Queue<int2> val = ((_chunkQueuePool.Count > 0) ? _chunkQueuePool.Pop() : new Queue<int2>());
		val.Clear();
		return val;
	}

	private List<ChunkNavData> AcquireChunkList()
	{
		List<ChunkNavData> list = ((_chunkListPool.Count > 0) ? _chunkListPool.Pop() : new List<ChunkNavData>());
		list.Clear();
		return list;
	}

	private List<int> AcquireCandidateList()
	{
		List<int> list = ((_candidatePool.Count > 0) ? _candidatePool.Pop() : new List<int>());
		list.Clear();
		return list;
	}

	private Dictionary<int, float> AcquireCostsMap()
	{
		Dictionary<int, float> dictionary = ((_costsPool.Count > 0) ? _costsPool.Pop() : new Dictionary<int, float>());
		dictionary.Clear();
		return dictionary;
	}

	private void ReleaseTransient(PathRequest request)
	{
		if (request.Query != null)
		{
			request.Query.Reset();
			if (request.Query.IsCompleted && pooledQueryCapacityLimit > 0 && request.Query.RetainedCapacityMax <= pooledQueryCapacityLimit)
			{
				_pathQueryPool.Push(request.Query);
			}
			else
			{
				request.Query.Dispose();
				_discardedQueries++;
			}
			request.Query = null;
		}
		if (request.PortalQuery != null)
		{
			request.PortalQuery.Reset();
			if (request.PortalQuery.IsCompleted && pooledQueryCapacityLimit > 0 && request.PortalQuery.RetainedCapacityMax <= pooledQueryCapacityLimit)
			{
				_portalQueryPool.Push(request.PortalQuery);
			}
			else
			{
				request.PortalQuery.Dispose();
				_discardedQueries++;
			}
			request.PortalQuery = null;
		}
		if (request.RouteQuery != null)
		{
			request.RouteQuery.Reset();
			if (request.RouteQuery.IsCompleted && pooledQueryCapacityLimit > 0 && request.RouteQuery.RetainedCapacityMax <= pooledQueryCapacityLimit)
			{
				_routeQueryPool.Push(request.RouteQuery);
			}
			else
			{
				request.RouteQuery.Dispose();
				_discardedQueries++;
			}
			request.RouteQuery = null;
		}
		if (request.World != null)
		{
			_worldPool.Push(request.World);
			request.World = null;
		}
		if (request.LoadedChunks != null)
		{
			request.LoadedChunks.Clear();
			_chunkListPool.Push(request.LoadedChunks);
			request.LoadedChunks = null;
		}
	}

	private void ReleaseCorridorState(PathRequest request)
	{
		if (request.Corridor != null)
		{
			request.Corridor.Clear();
			_corridorPool.Push(request.Corridor);
			request.Corridor = null;
		}
		if (request.ChunksToLoad != null)
		{
			request.ChunksToLoad.Clear();
			_chunkQueuePool.Push(request.ChunksToLoad);
			request.ChunksToLoad = null;
		}
	}

	private void RecycleRequest(PathRequest request)
	{
		ReleaseCorridorState(request);
		if (request.CandidateNodes != null)
		{
			request.CandidateNodes.Clear();
			_candidatePool.Push(request.CandidateNodes);
			request.CandidateNodes = null;
		}
		if (request.StartCosts != null)
		{
			request.StartCosts.Clear();
			_costsPool.Push(request.StartCosts);
			request.StartCosts = null;
		}
		if (request.GoalCosts != null)
		{
			request.GoalCosts.Clear();
			_costsPool.Push(request.GoalCosts);
			request.GoalCosts = null;
		}
		request.Start = default;
		request.Goal = default;
		request.Radius = 0f;
		request.RequiredClearance = 0;
		request.PreferredPack = 0;
		request.Pack = null;
		request.StartChunk = default;
		request.GoalChunk = default;
		request.Widened = false;
		request.PartialPath = null;
		request.ResultPath = null;
		request.Succeeded = null;
		request.Failed = null;
		request.Stage = RequestStage.Prepare;
		_requestPool.Push(request);
	}

	private void DisposePools()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<ChunkNavScheduledQuery> enumerator = _pathQueryPool.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Dispose();
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		Enumerator<ChunkNavMultiTargetScheduledQuery> enumerator2 = _portalQueryPool.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				enumerator2.Current.Dispose();
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		Enumerator<ChunkPortalRouteScheduledQuery> enumerator3 = _routeQueryPool.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				enumerator3.Current.Dispose();
			}
		}
		finally
		{
			((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
		}
		Enumerator<ChunkNavResidentWorld> enumerator4 = _worldPool.GetEnumerator();
		try
		{
			while (enumerator4.MoveNext())
			{
				enumerator4.Current.Dispose();
			}
		}
		finally
		{
			((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
		}
		_pathQueryPool.Clear();
		_portalQueryPool.Clear();
		_routeQueryPool.Clear();
		_worldPool.Clear();
		_requestPool.Clear();
		_corridorPool.Clear();
		_chunkQueuePool.Clear();
		_chunkListPool.Clear();
		_candidatePool.Clear();
		_costsPool.Clear();
	}

	private void ResetChunkLoadBudget()
	{
		_chunkLoadsRemaining = Mathf.Max(1, chunkLoadCountPerFrame);
		float num = Mathf.Max(0f, chunkLoadMillisecondsPerFrame);
		_chunkLoadDeadlineTicks = ((num <= 0f) ? long.MaxValue : (Stopwatch.GetTimestamp() + (long)((double)Stopwatch.Frequency * (double)num / 1000.0)));
		_chunkLoadStarted = false;
	}

	private bool TryLoadChunk(PackState pack, int2 coord, out ChunkNavData chunk)
	{
		int num = Mathf.Max(0, chunkCacheCapacity);
		TrimChunkCache(num);
		if (num > 0 && pack.ChunkCache.ContainsKey(coord))
		{
			chunk = LoadChunk(pack, coord);
			return true;
		}
		if (_chunkLoadsRemaining <= 0 || (_chunkLoadStarted && Stopwatch.GetTimestamp() >= _chunkLoadDeadlineTicks))
		{
			chunk = null;
			return false;
		}
		_chunkLoadsRemaining--;
		_chunkLoadStarted = true;
		chunk = LoadChunk(pack, coord);
		return true;
	}

	private ChunkNavData LoadChunk(PackState pack, int2 coord)
	{
		int num = Mathf.Max(0, chunkCacheCapacity);
		TrimChunkCache(num);
		if (num > 0 && pack.ChunkCache.TryGetValue(coord, out var value))
		{
			pack.CacheHits++;
			_chunkLru.Remove(value);
			_chunkLru.AddFirst(value);
			return value.Value.Data;
		}
		if (!pack.Entries.TryGetValue(coord, out var value2))
		{
			throw new InvalidDataException($"Chunk {coord} 不在 Pack 中");
		}
		pack.CacheMisses++;
		long timestamp = Stopwatch.GetTimestamp();
		ChunkNavData chunkNavData;
		try
		{
			using (s_ReadChunkMarker.Auto())
			{
				chunkNavData = ChunkNavPackSerializer.ReadChunk(pack.Stream, value2);
			}
		}
		finally
		{
			pack.ChunkReadTicks += Stopwatch.GetTimestamp() - timestamp;
		}
		if (num <= 0)
		{
			return chunkNavData;
		}
		LinkedListNode<CachedChunk> value3 = _chunkLru.AddFirst(new CachedChunk
		{
			Pack = pack,
			Data = chunkNavData
		});
		pack.ChunkCache.Add(coord, value3);
		TrimChunkCache(num);
		return chunkNavData;
	}

	private void TrimChunkCache(int capacity)
	{
		while (_chunkLru.Count > capacity)
		{
			LinkedListNode<CachedChunk> last = _chunkLru.Last;
			_chunkLru.RemoveLast();
			last.Value.Pack.ChunkCache.Remove(last.Value.Data.Coord);
		}
	}

	private PackState SelectPack(Vector3 start, Vector3 goal, int preferredIndex, float radius)
	{
		PackState packState = null;
		float num = float.PositiveInfinity;
		foreach (PackState pack in _packs)
		{
			if (!(radius > pack.Manifest.Config.MaxAgentRadius) && Contains(pack.Manifest, start) && Contains(pack.Manifest, goal))
			{
				float3 float5 = pack.Manifest.BoundsMax - pack.Manifest.BoundsMin;
				float num2 = float5.x * float5.y * float5.z;
				if (!(num2 >= num))
				{
					packState = pack;
					num = num2;
				}
			}
		}
		if (packState != null)
		{
			return packState;
		}
		if ((uint)preferredIndex >= (uint)_packs.Count)
		{
			return null;
		}
		PackState packState2 = _packs.get_Item(preferredIndex);
		if (!(radius <= packState2.Manifest.Config.MaxAgentRadius))
		{
			return null;
		}
		return packState2;
	}

	private static bool Contains(ChunkNavPackManifest manifest, float3 point)
	{
		if (math.all(math.isfinite(point)) && math.all(point >= manifest.BoundsMin))
		{
			return math.all(point < manifest.BoundsMax);
		}
		return false;
	}

	private void ClearRuntime(bool notifyFailure)
	{
		PathRequest[] array = _requests.ToArray();
		_requests.Clear();
		PathRequest[] array2 = array;
		foreach (PathRequest obj in array2)
		{
			obj.Query?.Reset();
			obj.PortalQuery?.Reset();
			obj.RouteQuery?.Reset();
		}
		array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].Dispose();
		}
		DisposePools();
		foreach (PackState pack in _packs)
		{
			pack.NativeGraph?.Dispose();
			if (pack.KnownChunks.IsCreated)
			{
				pack.KnownChunks.Dispose();
			}
			pack.Stream?.Dispose();
		}
		_packs.Clear();
		_chunkLru.Clear();
		_discardedQueries = 0L;
		_snapshotGeneration = 0u;
		_nextRequestIndex = 0;
		if (!notifyFailure)
		{
			return;
		}
		array2 = array;
		foreach (PathRequest pathRequest in array2)
		{
			try
			{
				pathRequest.Failed?.Invoke();
			}
			catch (Exception arg)
			{
				ProjectHelper.LogError($"Chunk 空中寻路取消回调失败: {arg}");
			}
		}
	}

	private void OnDestroy()
	{
		ClearRuntime(notifyFailure: true);
	}
}
