using System;
using System.Collections.Generic;
using System.Threading;
using ASkyStreamLoad;
using AstarPathfindingProject.MjPatch;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Managers.WorldScene.Retile;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Pathfinding;
using Pathfinding.Collections;
using Pathfinding.Graphs.Navmesh;
using Runtime.Geometry;
using Runtime.Geometry.Extension;
using SpaceNavigation;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;
using WorldPartition;

public class PathFinder
{
	public class PathFindingSetting : AzurQualityBase
	{
		public int LoadDistance = 2;

		public float UnloadDistance = 2.5f;

		public float LoadRangeRetile = 60f;

		public override void ConfigureDefaults(QualityAgent agent)
		{
			LoadRangeRetile = 120f;
		}

		public override void RegisterItem(QualityAgent agent)
		{
			agent.RegisterInt(LoadDistance, 2, 10, "Load Distance", (QualityItemInt v) =>
			{
				LoadDistance = v.Value;
				float num = (float)LoadDistance + 0.5f;
				if (UnloadDistance < num)
				{
					UnloadDistance = num;
				}
			}, () => LoadDistance, "曼哈顿距离，单位为分块，调整后需要重新加载场景");
			agent.RegisterFloat(UnloadDistance, 2f, 20f, "Unload Distance", (QualityItemFloat v) =>
			{
				float num = (float)LoadDistance + 0.5f;
				if (v.Value < num)
				{
					v.Value = num;
				}
				UnloadDistance = v.Value;
			}, () => UnloadDistance);
			agent.RegisterFloat(LoadRangeRetile, 30f, 1200f, "Retile Distance", (QualityItemFloat v) =>
			{
				LoadRangeRetile = v.Value;
				int? num = Loader?.GraphCount;
				for (int i = 0; i < num; i++)
				{
					Loader.GetGraphLoader(i)?.Retile(LoadRangeRetile);
				}
			}, () => LoadRangeRetile, "Retile版本需要调节这个参数，上面两个会失效");
		}
	}

	public enum GraphType
	{
		World = 0,
		Kibo = 1,
		LocalSpace = 2,
		Thumbnail = 3,
		WPWorld = 4,
		Air = 100,
		Underwater = 101
	}

	[Flags]
	public enum ETagFlag
	{
		None = 0,
		Ground = 1,
		Water = 2,
		Road = 0x10,
		WaterGround = Ground | Water,
		All = -1
	}

	public struct PathFindingParam
	{
		public Vector3 Start;

		public Vector3 End;

		public Action<List<Vector3>> OnPathFound;

		public Action OnPathNotFind;

		public Action<string> OnPathNotFindWithReason;

		public float Radius;

		public float RoadCostMultiplier;

		public float WaterCostMultiplier;

		public float RadiusCostMultiplier;

		public float WadeDepth;

		public GraphType GraphType;

		public ETagFlag Tag;

		public bool OptimizedPath;

		public float ArrivalRadius;

		public AvoidanceCircle[] AvoidanceCircles;

		public bool CalculatePartial;

		public bool StrictGraphType;
	}

	public const float DefaultWadeDepth = 1f;

	public const float DefaultRoadCostMultiplier = 1f;

	public const float DefaultWaterCostMultiplier = 3f;

	public const float DefaultRadiusCostMultiplier = 1f;

	private const float SearchRadiusScale = 0.9f;

	private static readonly Dictionary<string, GraphType> GraphNameMap = new Dictionary<string, GraphType>
	{
		{
			"qibo",
			GraphType.Kibo
		},
		{
			"thumbnail",
			GraphType.Thumbnail
		},
		{
			"localspace",
			GraphType.LocalSpace
		},
		{
			"wp_cell",
			GraphType.WPWorld
		}
	};

	private static GraphType[] _graphTypes;

	private static readonly Predicate<int> UpdateKiboGraph = (int i) => _graphTypes[i] == GraphType.Kibo;

	private static readonly Predicate<int> UpdateWorldGraph = (int i) => _graphTypes[i] != GraphType.Kibo;

	private static NavStreamModuleRuntime _wpModule;

	public static readonly NavStreamLoader Loader = new NavStreamLoader();

	private const string RootName = "[Space Navigation]";

	private const string ChasingRoofGraphName = "Chasing Roof Graph";

	public static GameObject SpaceNavigationRoot;

	public static SpacePath SpacePath;

	private static RadiusFunnelModifier _mModifier;

	private static SimpleSmoothModifier _smoothModifier;

	private static StartEndModifier _mStartEndModifier;

	public static NavStreamLoader.StreamConfig Config;

	private static bool _disableNavUpdate;

	private static bool _disableSpaceUpdate;

	private static bool _logLimiter;

	private static volatile int _applyingCount;

	private static ManjuuTraverseProvider _manjuuTraverseProvider;

	public const float kBias = 0.001f;

	public const float kBiasSQR = 1.0000001E-06f;

	public static bool IsApplying => _applyingCount > 0;

	public static void BeginApplying()
	{
		Interlocked.Increment(ref _applyingCount);
	}

	public static void EndApplying()
	{
		Interlocked.Decrement(ref _applyingCount);
	}

	public static bool IsAreaLoaded(GraphType graphType = GraphType.World, Vector3? hint = null)
	{
		if (!TryGetGraphIndex(graphType, out var graphIndex, hint))
		{
			return false;
		}
		return Loader.GetGraphLoader(graphIndex)?.AreaLoaded ?? false;
	}

	public static bool IsStreamingAreaLoaded(GraphType graphType = GraphType.World, Vector3? hint = null)
	{
		if (!TryGetGraphIndex(graphType, out var graphIndex, hint))
		{
			return false;
		}
		return Loader.GetGraphLoader(graphIndex)?.StreamingAreaLoaded ?? false;
	}

	private static bool RequiresSceneNavigationGraph(GraphLoader loader, Vector3 position)
	{
		if (string.Equals(loader.Graph.name, "Chasing Roof Graph", StringComparison.Ordinal))
		{
			return true;
		}
		Bounds graphBounds = loader.GraphBounds;
		if (math.all((float3)position >= (float3)graphBounds.min))
		{
			return math.all((float3)position <= (float3)graphBounds.max);
		}
		return false;
	}

	public static bool IsSceneNavigationReady(Vector3 position)
	{
		return IsSceneNavigationReady(position, Loader.GraphCount > 1 && KiboDuelAPI.IsKiboDuelMgrValid());
	}

	internal static bool IsSceneNavigationReady(Vector3 position, bool kiboOnly)
	{
		bool flag = !kiboOnly && _wpModule != null;
		bool flag2 = false;
		for (int i = 0; i < Loader.GraphCount; i++)
		{
			if (_graphTypes == null || i >= _graphTypes.Length)
			{
				return false;
			}
			GraphType graphType = _graphTypes[i];
			bool num;
			if (!kiboOnly)
			{
				if (graphType == GraphType.World)
				{
					goto IL_004b;
				}
				num = graphType != GraphType.WPWorld;
			}
			else
			{
				num = graphType != GraphType.Kibo;
			}
			if (num)
			{
				continue;
			}
			goto IL_004b;
			IL_004b:
			GraphLoader graphLoader = Loader.GetGraphLoader(i);
			if (graphLoader == null)
			{
				continue;
			}
			flag = true;
			if (RequiresSceneNavigationGraph(graphLoader, position))
			{
				flag2 = true;
				if (!graphLoader.StreamingAreaLoaded)
				{
					return false;
				}
			}
		}
		if (!flag2)
		{
			return !flag;
		}
		return true;
	}

	public static bool TryGetSceneNavigationLoadingCounts(Vector3 position, out int loaded, out int total)
	{
		loaded = (total = 0);
		bool flag = Loader.GraphCount > 1 && KiboDuelAPI.IsKiboDuelMgrValid();
		bool flag2 = false;
		for (int i = 0; i < Loader.GraphCount; i++)
		{
			if (_graphTypes == null || i >= _graphTypes.Length)
			{
				return false;
			}
			GraphType graphType = _graphTypes[i];
			bool num;
			if (!flag)
			{
				if (graphType == GraphType.World)
				{
					goto IL_0061;
				}
				num = graphType != GraphType.WPWorld;
			}
			else
			{
				num = graphType != GraphType.Kibo;
			}
			if (num)
			{
				continue;
			}
			goto IL_0061;
			IL_0061:
			GraphLoader graphLoader = Loader.GetGraphLoader(i);
			if (graphLoader != null && RequiresSceneNavigationGraph(graphLoader, position))
			{
				flag2 = true;
				if (!graphLoader.TryGetStreamingLoadCounts(position, out var loaded2, out var total2) || total2 > int.MaxValue - total)
				{
					return false;
				}
				loaded += loaded2;
				total += total2;
			}
		}
		if (flag2)
		{
			return total > 0;
		}
		return false;
	}

	public static void RefreshNavigationForWorldChange(string artScene, int previousWorldId, int nextWorldId)
	{
		int dataByDefaultInt = TDGameTable.GetDataByDefaultInt("CHASING_ROOF_WORLD_ID", 6235);
		bool flag = previousWorldId == dataByDefaultInt;
		bool flag2 = nextWorldId == dataByDefaultInt;
		if (flag != flag2 && Loader.GraphCount != 0)
		{
			InitializeAStar(artScene);
		}
	}

	public static void Initialize(string strSceneName)
	{
		InitializeAStar(strSceneName);
		InitializeVolume(strSceneName);
	}

	public static void InitializeAStar(string strSceneName)
	{
		if ((UnityEngine.Object)(object)AstarPath.active == null)
		{
			MJLog.LogError("PathFinder: 没有AstarPath组件");
			return;
		}
		QualityAgent<PathFindingSetting> qualityAgent = AzurQuality.RegisterAgent<PathFindingSetting>("寻路加载设置");
		_disableNavUpdate = false;
		_logLimiter = false;
		Loader.Init(strSceneName);
		Config.Mode = NavStreamLoader.StreamMode.Diamond;
		Config.LoadDistance = qualityAgent.Data.LoadDistance;
		Config.UnloadDistance = qualityAgent.Data.UnloadDistance;
		Config.LoadBlockCountPerFrame = 64;
		Config.UnloadBlockCountPerFrame = 16;
		for (uint num = 0u; num < Loader.GraphCount; num++)
		{
			if (!string.Equals(AstarPath.active.graphs[num]?.name, "Chasing Roof Graph", StringComparison.Ordinal) || AzurWorld.Instance?.CurWorldId == TDGameTable.GetDataByDefaultInt("CHASING_ROOF_WORLD_ID", 6235))
			{
				Loader.InitGraph(num, Config);
			}
		}
		RefreshGraphTypes();
		bool autoCalculateNodeEdgeDistance = strSceneName.Contains("home");
		for (int i = 0; i < _graphTypes.Length; i++)
		{
			GraphType graphType = _graphTypes[i];
			GraphLoader graphLoader = Loader.GetGraphLoader(i);
			if (graphLoader != null)
			{
				if (string.Equals(graphLoader.Graph.name, "Chasing Roof Graph", StringComparison.Ordinal))
				{
					graphLoader.Config.Mode = NavStreamLoader.StreamMode.Full;
					graphLoader.Config.LoadBlockCountPerFrame = 0;
				}
				if (!graphLoader.RetileByGlobalConfig())
				{
					graphLoader.Retile(qualityAgent.Data.LoadRangeRetile);
				}
				graphLoader.Graph.autoCalculateNodeEdgeDistance = autoCalculateNodeEdgeDistance;
				switch (graphType)
				{
				case GraphType.Thumbnail:
					graphLoader.Config.Mode = NavStreamLoader.StreamMode.Full;
					graphLoader.Config.IgnoreConnectionAndCutting = true;
					break;
				case GraphType.Kibo:
					graphLoader.Config.Mode = NavStreamLoader.StreamMode.Full;
					break;
				}
			}
		}
		AstarPath.active.colorSettings._SolidColor = new Color(0.965f, 0.741f, 0.871f, 0.9f);
		AstarPath.active.colorSettings.PushToStatic();
		AstarPath.active.showNavGraphs = false;
		AstarPath.active.showGraphsInStandalonePlayer = false;
		AstarPath.active.logPathResults = PathLog.None;
		AstarPath.active.navmeshUpdates.updateInterval = 1f;
		if (!((Component)(object)AstarPath.active).gameObject.TryGetComponent<RadiusFunnelModifier>(out _mModifier))
		{
			_mModifier = ((Component)(object)AstarPath.active).gameObject.AddComponent<RadiusFunnelModifier>();
		}
		if (!((Component)(object)AstarPath.active).gameObject.TryGetComponent<SimpleSmoothModifier>(out _smoothModifier))
		{
			_smoothModifier = ((Component)(object)AstarPath.active).gameObject.AddComponent<SimpleSmoothModifier>();
			_smoothModifier.uniformLength = false;
		}
		_mStartEndModifier = new StartEndModifier();
	}

	public static void AddLocalSpaceGraph(uint graphIndex, BlockMeta meta, string graphName)
	{
		NavStreamLoader.StreamConfig config = new NavStreamLoader.StreamConfig
		{
			Mode = NavStreamLoader.StreamMode.Full,
			LoadDistance = 0,
			UnloadDistance = 0f,
			LoadBlockCountPerFrame = 0,
			UnloadBlockCountPerFrame = 0
		};
		if (Loader.AddGraph(graphIndex, config, meta, "LocalSpace", graphName) == null)
		{
			MJLog.LogError("PathFinder: 添加局部空间寻路失败 {0}", graphName);
		}
		else
		{
			RefreshGraphTypes();
		}
	}

	public static void RemoveLocalSpaceGraph(RecastGraph graph)
	{
		Loader.RemoveGraph(graph);
		RefreshGraphTypes();
	}

	public static void SetWPModule(NavStreamModuleRuntime module)
	{
		_wpModule = module;
	}

	public static void RefreshGraphTypes()
	{
		_graphTypes = new GraphType[Loader.GraphCount];
		for (int i = 0; i < Loader.GraphCount; i++)
		{
			GraphLoader graphLoader = Loader.GetGraphLoader(i);
			if (graphLoader == null)
			{
				continue;
			}
			string name = graphLoader.Graph.name;
			foreach (var (value, graphType2) in GraphNameMap)
			{
				if (name.StartsWith(value))
				{
					_graphTypes[i] = graphType2;
					break;
				}
			}
		}
	}

	public static bool TryGetGraphIndex(GraphType graphType, out int graphIndex, Vector3? hint = null)
	{
		bool hasValue = hint.HasValue;
		Vector3 valueOrDefault = hint.GetValueOrDefault();
		int? num = null;
		for (int i = 0; i < Loader.GraphCount; i++)
		{
			if (_graphTypes[i] != graphType)
			{
				continue;
			}
			GraphLoader graphLoader = Loader.GetGraphLoader(i);
			if (graphLoader != null)
			{
				if (!num.HasValue)
				{
					num = i;
				}
				if (hasValue && graphLoader.GraphBounds.Contains(valueOrDefault))
				{
					graphIndex = i;
					return true;
				}
			}
		}
		if (num.HasValue)
		{
			graphIndex = num.Value;
			return true;
		}
		if (graphType == GraphType.World && Loader.GraphCount > 0)
		{
			graphIndex = 0;
			return true;
		}
		graphIndex = -1;
		return false;
	}

	private static void InitializeVolume(string sceneName)
	{
		if (SpaceNavigationRoot == null)
		{
			SpaceNavigationRoot = new GameObject("[Space Navigation]");
			UnityEngine.Object.DontDestroyOnLoad(SpaceNavigationRoot);
		}
		if (!SpaceNavigationRoot.TryGetComponent<SpacePath>(out SpacePath))
		{
			SpacePath = SpaceNavigationRoot.AddComponent<SpacePath>();
		}
		if (!SpaceNavigationRoot.TryGetComponent<SpaceRVO>(out var _))
		{
			SpaceNavigationRoot.AddComponent<SpaceRVO>();
		}
		_disableSpaceUpdate = false;
		string navDataFolderFull = WorldPartitionConstants.GetNavDataFolderFull(sceneName, WorldSceneManager.currentPlatform);
		SpacePath.Initialize(sceneName, navDataFolderFull);
	}

	public static void FillEmptyConfig(RetileConfigs config)
	{
		if (config.Nav == null)
		{
			config.Nav = new CommonRetileConfig
			{
				Name = "Nav"
			};
		}
		config.Nav.TileSize = 60;
		config.Nav.LoadRange = 2;
	}

	public static void RetileByGlobalConfig()
	{
		for (int i = 0; i < Loader.GraphCount; i++)
		{
			Loader.GetGraphLoader(i)?.RetileByGlobalConfig();
		}
	}

	public static void Clear()
	{
		SpacePath?.Clear();
		Loader.ClearAll();
		ManjuuABPath.Calculater.NodeEdgeDistances.Clear();
		ManjuuABPath.WaterDepths.Clear();
	}

	public static void UnloadNavDataForGM()
	{
		_disableNavUpdate = true;
		Loader.ClearAll();
		ManjuuABPath.Calculater.NodeEdgeDistances.Clear();
		ManjuuABPath.WaterDepths.Clear();
	}

	public static void UnloadSpaceDataForGM()
	{
		_disableSpaceUpdate = true;
		SpacePath?.Clear();
	}

	public static void Update(Vector3 pos)
	{
		if (!_disableSpaceUpdate)
		{
			SpacePath?.OnUpdate();
		}
		if (!_disableNavUpdate)
		{
			if (Loader.GraphCount == 1 || !KiboDuelAPI.IsKiboDuelMgrValid())
			{
				Loader.Update(pos);
			}
			else
			{
				Loader.Update(pos, KiboDuelAPI.IsInKiBoDuel() ? UpdateKiboGraph : UpdateWorldGraph);
			}
		}
	}

	private static bool SanityCheck(GraphLoader graphLoader)
	{
		if (graphLoader == null)
		{
			return false;
		}
		_logLimiter = false;
		if (graphLoader.CurrentStage == GraphLoader.Stage.Invalid)
		{
			return false;
		}
		if (!graphLoader.Ready)
		{
			return false;
		}
		return true;
	}

	public static int SearchPath(PathFindingParam param)
	{
		param.RoadCostMultiplier = ((param.RoadCostMultiplier > 0f) ? math.max(1f, param.RoadCostMultiplier) : 1f);
		param.WaterCostMultiplier = ((param.WaterCostMultiplier > 0f) ? math.max(1f, param.WaterCostMultiplier) : 3f);
		param.RadiusCostMultiplier = ((param.RadiusCostMultiplier > 0f) ? param.RadiusCostMultiplier : 1f);
		if (param.GraphType >= GraphType.Air)
		{
			Action actionFailed = param.OnPathNotFind;
			if (param.OnPathNotFindWithReason != null)
			{
				PathFindingParam airParam = param;
				actionFailed = () =>
				{
					NotifyPathNotFound(airParam, "空间寻路失败");
				};
			}
			return SearchPath3D(param.Start, param.End, param.OnPathFound, actionFailed, 0, param.Radius);
		}
		if (param.GraphType == GraphType.WPWorld && _wpModule != null)
		{
			float radius = param.Radius * 0.9f;
			GraphMask allCellGraphMask = _wpModule.GetAllCellGraphMask();
			for (int num = 0; num < Loader.GraphCount; num++)
			{
				if (_graphTypes[num] == GraphType.WPWorld)
				{
					GraphLoader graphLoader = Loader.GetGraphLoader(num);
					if (graphLoader != null && graphLoader.GraphBounds.Contains(param.End))
					{
						return SearchPath(param, num, radius, allCellGraphMask);
					}
				}
			}
			NotifyPathNotFound(param, "没有覆盖终点的 WPWorld Graph");
			return -1;
		}
		float radius2 = param.Radius * 0.9f;
		bool flag = false;
		string reason = "没有覆盖终点的 Graph";
		for (int num2 = 0; num2 < Loader.GraphCount; num2++)
		{
			if (_graphTypes[num2] != param.GraphType)
			{
				continue;
			}
			GraphLoader graphLoader2 = Loader.GetGraphLoader(num2);
			flag = true;
			if (graphLoader2 != null)
			{
				if (graphLoader2.GraphBounds.Contains(param.End))
				{
					return SearchPath(param, num2, radius2);
				}
				reason = "终点超出 Graph AABB";
			}
		}
		if (!flag)
		{
			if (param.StrictGraphType)
			{
				NotifyPathNotFound(param, "指定 Graph 类型不存在");
				return -1;
			}
			if (AstarPath.active != null)
			{
				_ = AstarPath.active.logPathResults;
				_ = 2;
			}
			GraphLoader graphLoader3 = Loader.GetGraphLoader(0);
			if (graphLoader3 != null && graphLoader3.GraphBounds.Contains(param.End))
			{
				return SearchPath(param, 0, 0f);
			}
		}
		if (!_logLimiter)
		{
			_logLimiter = true;
		}
		NotifyPathNotFound(param, reason);
		return -1;
	}

	private static void NotifyPathNotFound(PathFindingParam param, string reason)
	{
		param.OnPathNotFindWithReason?.Invoke($"原因={reason}, Scene={Loader.SceneName}, Start={param.Start:F3}, EndPos={param.End:F3}");
		param.OnPathNotFind?.Invoke();
	}

	public static int SearchPath(Vector3 start, Vector3 end, Action<List<Vector3>> action, Action actionFailed, int graphIndex = 0, float radius = 0f, float wadeDepth = 1f, ETagFlag tag = ETagFlag.Ground, bool optimizedPath = true, float arrivalRadius = 0f, AvoidanceCircle[] avoidanceCircles = null, bool calculatePartial = true, GraphMask? maskOverride = null)
	{
		return SearchPath(new PathFindingParam
		{
			Start = start,
			End = end,
			OnPathFound = action,
			OnPathNotFind = actionFailed,
			Radius = radius,
			RoadCostMultiplier = 1f,
			WaterCostMultiplier = 3f,
			RadiusCostMultiplier = 1f,
			WadeDepth = wadeDepth,
			Tag = tag,
			OptimizedPath = optimizedPath,
			ArrivalRadius = arrivalRadius,
			AvoidanceCircles = avoidanceCircles,
			CalculatePartial = calculatePartial
		}, graphIndex, radius, maskOverride);
	}

	private static int SearchPath(PathFindingParam param, int graphIndex, float radius, GraphMask? maskOverride = null, Action<Path> actionFailedWithPath = null)
	{
		GraphLoader graphLoader = Loader.GetGraphLoader(graphIndex);
		if (!SanityCheck(graphLoader))
		{
			actionFailedWithPath?.Invoke(null);
			NotifyPathNotFound(param, (graphLoader == null) ? "Graph 未加载" : "Graph 数据尚未就绪");
			return -1;
		}
		if (IsApplying)
		{
			actionFailedWithPath?.Invoke(null);
			NotifyPathNotFound(param, "正在更新 Graph 数据");
			return -1;
		}
		float graphRadius = graphLoader.Graph.characterRadius;
		bool preferRoad = (param.Tag & ETagFlag.Road) != 0;
		if ((param.Tag & ETagFlag.Water) != 0)
		{
			param.WadeDepth = 0f;
		}
		if ((param.Tag & ETagFlag.Ground) != 0)
		{
			param.Tag |= ETagFlag.Road;
		}
		ManjuuABPath manjuuABPath = ManjuuABPath.Construct(radius, graphRadius, param.Start, param.End, param.WadeDepth, preferRoad, PathDelegate, param.ArrivalRadius, param.AvoidanceCircles, param.RoadCostMultiplier, param.WaterCostMultiplier, param.RadiusCostMultiplier);
		manjuuABPath.traversalConstraint.graphMask = maskOverride ?? GraphMask.FromGraphIndex((uint)graphIndex);
		manjuuABPath.traversalConstraint.tags = (int)param.Tag;
		manjuuABPath.calculatePartial = param.CalculatePartial;
		AstarPath.StartPath(manjuuABPath);
		return manjuuABPath.pathID;
		void PathDelegate(Path pathReturn)
		{
			if (!pathReturn.error)
			{
				_mStartEndModifier.Apply(pathReturn);
				_mModifier.Apply(pathReturn, radius, graphRadius);
				if (param.OptimizedPath && !pathReturn.path.Exists((GraphNode node) => node is LinkNode))
				{
					_smoothModifier.Apply(pathReturn);
				}
				if (pathReturn is ManjuuABPath manjuuABPath2)
				{
					manjuuABPath2.DrawRuntimePath();
				}
				param.OnPathFound(pathReturn.vectorPath);
			}
			else
			{
				actionFailedWithPath?.Invoke(pathReturn);
				NotifyPathNotFound(param, pathReturn.errorLog);
			}
		}
	}

	public static int SearchPath3D(Vector3 start, Vector3 end, Action<List<Vector3>> action, Action actionFailed, int graphIndex = 0, float radius = 0f)
	{
		if (SpacePath == null)
		{
			actionFailed?.Invoke();
			return -1;
		}
		if (!SpacePath.SearchPathAsync(start, end, action, actionFailed, graphIndex))
		{
			return -1;
		}
		return 0;
	}

	public static bool FindNearest(Vector3 position, out Vector3 nearest, bool onlyXZ = false, GraphType graphType = GraphType.World, ETagFlag tagFlag = ETagFlag.None, float wadeDepth = 1f)
	{
		if (IsApplying)
		{
			nearest = position;
			return false;
		}
		NearestNodeConstraint constraint = CreateNearestConstraint(onlyXZ, tagFlag, wadeDepth);
		for (int i = 0; i < Loader.GraphCount; i++)
		{
			if (_graphTypes[i] != graphType)
			{
				continue;
			}
			GraphLoader graphLoader = Loader.GetGraphLoader(i);
			if (graphLoader?.Graph != null && (graphType != GraphType.WPWorld || graphLoader.GraphBounds.Contains(position)))
			{
				NNInfo nearest2 = graphLoader.Graph.GetNearest(position, constraint);
				if (nearest2.node == null)
				{
					nearest = position;
					return false;
				}
				nearest = ((MeshNode)nearest2.node).ClosestPointOnNode(position);
				return nearest2.node.Walkable;
			}
		}
		nearest = position;
		return false;
	}

	public static bool FindNearestStrict(Vector3 position, out Vector3 nearest, GraphType graphType, Vector3 graphHint, bool onlyXZ = false, ETagFlag tagFlag = ETagFlag.None, float wadeDepth = 1f)
	{
		nearest = position;
		if (IsApplying || !TryGetGraphIndex(graphType, out var graphIndex, graphHint))
		{
			return false;
		}
		GraphLoader graphLoader = Loader.GetGraphLoader(graphIndex);
		if (!SanityCheck(graphLoader) || !graphLoader.AreaLoaded || !graphLoader.GraphBounds.Contains(graphHint) || !graphLoader.GraphBounds.Contains(position))
		{
			return false;
		}
		NearestNodeConstraint constraint = CreateNearestConstraint(onlyXZ, tagFlag, wadeDepth);
		NNInfo nearest2 = graphLoader.Graph.GetNearest(position, constraint);
		if (nearest2.node == null || !nearest2.node.Walkable)
		{
			return false;
		}
		nearest = ((MeshNode)nearest2.node).ClosestPointOnNode(position);
		return true;
	}

	private static NearestNodeConstraint CreateNearestConstraint(bool onlyXZ, ETagFlag tagFlag, float wadeDepth)
	{
		_manjuuTraverseProvider = new ManjuuTraverseProvider(0f, preferRoad: false, wadeDepth);
		NearestNodeConstraint result = new NearestNodeConstraint
		{
			distanceMetric = (onlyXZ ? DistanceMetric.ClosestAsSeenFromAboveSoft() : DistanceMetric.Euclidean),
			traversalProvider = _manjuuTraverseProvider,
			area = -1,
			maxDistanceSqr = -1f
		};
		switch (tagFlag)
		{
		case ETagFlag.None:
			tagFlag = ETagFlag.All;
			break;
		case ETagFlag.Ground:
			tagFlag |= ETagFlag.Road;
			break;
		}
		result.tags = (int)tagFlag;
		return result;
	}

	public static bool QueryWaterDepth(Vector3 position, out float depth, GraphType graphType = GraphType.World)
	{
		float surface;
		return QueryWater(position, out surface, out depth, graphType);
	}

	public static bool QueryWater(Vector3 position, out float surface, out float depth, GraphType graphType = GraphType.World)
	{
		depth = 0f;
		surface = 0f;
		if (IsApplying)
		{
			return false;
		}
		if (!TryGetGraphIndex(graphType, out var graphIndex, position))
		{
			return false;
		}
		GraphLoader graphLoader = Loader.GetGraphLoader(graphIndex);
		if (!SanityCheck(graphLoader))
		{
			return false;
		}
		RecastGraph graph = graphLoader.Graph;
		if (graph == null)
		{
			return false;
		}
		Vector3 vector = graph.transform.InverseTransform(position);
		int x = Mathf.FloorToInt(vector.x / graph.TileWorldSizeX);
		int z = Mathf.FloorToInt(vector.z / graph.TileWorldSizeZ);
		NavmeshTile tile = graph.GetTile(x, z);
		if (tile == null)
		{
			return false;
		}
		Int3 point = (Int3)vector;
		int2 pointXZ = new int2(point.x, point.z);
		BBTree.ContainingPointIterator containingPointIterator = tile.bbTree.QueryContainingPoint(pointXZ, tile.tris, tile.vertsInGraphSpace);
		while (containingPointIterator.MoveNext())
		{
			TriangleMeshNode triangleMeshNode = tile.nodes[containingPointIterator.Current];
			if (triangleMeshNode.Tag == 1 && triangleMeshNode.ContainsPointInGraphSpace(point))
			{
				depth = ManjuuABPath.QueryDepth(position, triangleMeshNode);
				surface = (float)triangleMeshNode.position.y * 0.001f;
				return true;
			}
		}
		return false;
	}

	public static bool QueryValidTriangleNode(GBox _validateBox, out TriangleMeshNode _validTriangle, GraphType graphType = GraphType.World)
	{
		_validTriangle = null;
		if (IsApplying)
		{
			return false;
		}
		if (!TryGetGraphIndex(graphType, out var graphIndex, _validateBox.Origin))
		{
			return false;
		}
		GraphLoader graphLoader = Loader.GetGraphLoader(graphIndex);
		if (!SanityCheck(graphLoader))
		{
			return false;
		}
		RecastGraph graph = graphLoader.Graph;
		if (graph == null || graph.GetTiles() == null)
		{
			return false;
		}
		float3 origin = _validateBox.Origin;
		IntRect touchingTiles = graph.GetTouchingTiles(_validateBox);
		if (!touchingTiles.IsValid())
		{
			return false;
		}
		GRay ray = new GRay(_validateBox.Origin, kfloat3.down);
		Int3 point = (Int3)graph.transform.InverseTransform(origin);
		int2 pointXZ = new int2(point.x, point.z);
		float num = float.MaxValue;
		for (int i = touchingTiles.xmin; i <= touchingTiles.xmax; i++)
		{
			for (int j = touchingTiles.ymin; j <= touchingTiles.ymax; j++)
			{
				NavmeshTile tile = graph.GetTile(i, j);
				if (tile == null)
				{
					continue;
				}
				BBTree.ContainingPointIterator containingPointIterator = tile.bbTree.QueryContainingPoint(pointXZ, tile.tris, tile.vertsInGraphSpace);
				while (containingPointIterator.MoveNext())
				{
					ref TriangleMeshNode reference = ref tile.nodes[containingPointIterator.Current];
					if (reference.ContainsPointInGraphSpace(point) && UGeometry.SphereBoxIntersect(reference.GetBoundingSphere(), _validateBox.min, _validateBox.max))
					{
						float num2 = UGeometry.PlaneRayDistance(reference.GetPlane(), ray);
						if (num2 < num)
						{
							num = num2;
							_validTriangle = reference;
						}
					}
				}
			}
		}
		return _validTriangle != null;
	}

	public static bool MoveAloneNavmeshXZProjection(float3 _startPos, float3 _delta, ref TriangleMeshNode _node, ref float3 _anchor, float _extrudeRadius)
	{
		if (IsApplying)
		{
			_node = null;
			_anchor = _startPos + _delta;
			return false;
		}
		float3 float5 = _startPos + _delta;
		RecastGraph recastGraph = AstarPath.active?.data.recastGraph;
		if (recastGraph == null)
		{
			_node = null;
			_anchor = float5;
			return false;
		}
		if (_delta.sqrMagnitude() <= 1.0000001E-06f)
		{
			_anchor = float5;
			return false;
		}
		Int3 point = (Int3)recastGraph.transform.InverseTransform(float5);
		if (_node.ContainsPointInGraphSpace(point))
		{
			_anchor = float5;
			return false;
		}
		bool flag = recastGraph.Linecast(_startPos, float5, _node, out var hit);
		if (hit.node is TriangleMeshNode triangleMeshNode)
		{
			_node = triangleMeshNode;
		}
		if (!flag)
		{
			_anchor = float5;
			return false;
		}
		float3 float6 = (float3)hit.point + _extrudeRadius * _delta.normalize();
		if (recastGraph.GetNearest(float6).node is TriangleMeshNode triangleMeshNode2)
		{
			_node = triangleMeshNode2;
		}
		_anchor = G2Triangle.ClosestPointOnEdges(_node.GetTriangleXZ(), float5.xz).to3xz(float5.y);
		return true;
	}

	public static bool QueryNearestTriangleNode(GSphere _validate, out TriangleMeshNode _validTriangle, GraphType graphType = GraphType.World)
	{
		_validTriangle = null;
		if (IsApplying)
		{
			return false;
		}
		if (!TryGetGraphIndex(graphType, out var graphIndex, _validate.Origin))
		{
			return false;
		}
		GraphLoader graphLoader = Loader.GetGraphLoader(graphIndex);
		if (!SanityCheck(graphLoader))
		{
			return false;
		}
		RecastGraph graph = graphLoader.Graph;
		float num = float.MaxValue;
		float3 origin = _validate.Origin;
		Bounds bounds = _validate.GetBoundingBox();
		IntRect touchingTiles = graph.GetTouchingTiles(bounds);
		if (!touchingTiles.IsValid())
		{
			return false;
		}
		Bounds bounds2 = graph.transform.InverseTransform(bounds);
		IntRect queryRect = new IntRect(Mathf.FloorToInt(bounds2.min.x * 1000f), Mathf.FloorToInt(bounds2.min.z * 1000f), Mathf.CeilToInt(bounds2.max.x * 1000f), Mathf.CeilToInt(bounds2.max.z * 1000f));
		float2 xz = origin.xz;
		for (int i = touchingTiles.xmin; i <= touchingTiles.xmax; i++)
		{
			for (int j = touchingTiles.ymin; j <= touchingTiles.ymax; j++)
			{
				NavmeshTile tile = graph.GetTile(i, j);
				if (tile == null)
				{
					continue;
				}
				BBTree.RectIntersectionIterator rectIntersectionIterator = tile.bbTree.QueryIntersectingRect(queryRect, tile.tris, tile.vertsInGraphSpace);
				while (rectIntersectionIterator.MoveNext())
				{
					ref TriangleMeshNode reference = ref tile.nodes[rectIntersectionIterator.Current];
					if (UGeometry.SphereSphereIntersect(_validate, reference.GetBoundingSphere()))
					{
						float num2 = G2Triangle.SDF(reference.GetTriangleXZ(), xz);
						if (num2 < num)
						{
							num = num2;
							_validTriangle = reference;
						}
					}
				}
			}
		}
		return _validTriangle != null;
	}

	internal static bool TryGetGraphIndex(string graphName, out int graphIndex)
	{
		graphIndex = -1;
		if (string.IsNullOrEmpty(graphName))
		{
			return false;
		}
		for (int i = 0; i < Loader.GraphCount; i++)
		{
			GraphLoader graphLoader = Loader.GetGraphLoader(i);
			if (graphLoader?.Graph != null && string.Equals(graphLoader.Graph.name, graphName, StringComparison.Ordinal))
			{
				if (!SanityCheck(graphLoader))
				{
					return false;
				}
				graphIndex = i;
				return true;
			}
		}
		return false;
	}

	internal static int SearchPathForAITypedRoute(Vector3 start, Vector3 end, Action<List<Vector3>> action, Action<Path> actionFailed, int graphIndex, float radius, float wadeDepth, ETagFlag tag, bool optimizedPath, bool calculatePartial)
	{
		return SearchPath(new PathFindingParam
		{
			Start = start,
			End = end,
			OnPathFound = action,
			Radius = radius,
			RoadCostMultiplier = 1f,
			WaterCostMultiplier = 3f,
			RadiusCostMultiplier = 1f,
			WadeDepth = wadeDepth,
			Tag = tag,
			OptimizedPath = optimizedPath,
			CalculatePartial = calculatePartial
		}, graphIndex, radius, null, actionFailed);
	}

	internal static string GetPathFailureDiagnostics(Path path, int graphIndex, Vector3 start, Vector3 end, float radius, float wadeDepth, ETagFlag tag)
	{
		string text = ((path == null) ? "path:null" : ($"pathId:{path.pathID} type:{path.GetType().Name} state:{path.CompleteState} " + $"searchedNodes:{path.searchedNodes} durationMs:{path.duration:F3} " + $"pathNodes:{path.path?.Count ?? 0} vectorPoints:{path.vectorPath?.Count ?? 0} " + "errorLog:" + SanitizePathError(path.errorLog)));
		if (graphIndex < 0 || graphIndex >= Loader.GraphCount)
		{
			return $"graphIndex:{graphIndex} graphCount:{Loader.GraphCount} {text}";
		}
		GraphLoader graphLoader = Loader.GetGraphLoader(graphIndex);
		if (graphLoader == null || graphLoader.Graph == null)
		{
			return $"graphIndex:{graphIndex} graphLoader:null graphCount:{Loader.GraphCount} {text}";
		}
		RecastGraph graph = graphLoader.Graph;
		NearestNodeConstraint constraint = CreateNearestConstraint(onlyXZ: false, tag, wadeDepth);
		float num = Mathf.Max(0f, radius - graph.characterRadius);
		string text2 = $"graphIndex:{graphIndex} graphName:{graph.name} ready:{graphLoader.Ready} " + $"areaLoaded:{graphLoader.AreaLoaded} stage:{graphLoader.CurrentStage} " + $"startInBounds:{graphLoader.GraphBounds.Contains(start)} " + $"endInBounds:{graphLoader.GraphBounds.Contains(end)} radius:{radius:F3} " + $"graphRadius:{graph.characterRadius:F3} additionalRadius:{num:F3} " + $"wadeDepth:{wadeDepth:F3} tagMask:{(int)tag}";
		string text3 = "startNearest:[" + DescribeNearest(start) + "] endNearest:[" + DescribeNearest(end) + "]";
		if (path is ABPath aBPath)
		{
			Vector3 vector = aBPath.startPoint - start;
			Vector3 vector2 = aBPath.endPoint - end;
			text = text + $" astarStart:{aBPath.startPoint} " + $"astarStartHorizontal:{HorizontalMagnitude(vector):F3} " + $"astarStartVertical:{Mathf.Abs(vector.y):F3} " + $"astarEnd:{aBPath.endPoint} astarEndHorizontal:{HorizontalMagnitude(vector2):F3} " + $"astarEndVertical:{Mathf.Abs(vector2.y):F3}";
		}
		if (path is ManjuuABPath manjuuABPath)
		{
			text += $" additionRadius:{manjuuABPath.AdditionRadius:F3}";
		}
		return text2 + " " + text3 + " " + text;
		string DescribeNearest(Vector3 position)
		{
			NNInfo nearest = graph.GetNearest(position, constraint);
			if (nearest.node == null)
			{
				return "node:null";
			}
			Vector3 vector3 = ((nearest.node is MeshNode meshNode) ? meshNode.ClosestPointOnNode(position) : nearest.position);
			Vector3 vector4 = vector3 - position;
			return $"node:{nearest.node.NodeIndex} graph:{nearest.node.GraphIndex} " + $"walkable:{nearest.node.Walkable} tag:{nearest.node.Tag} area:{nearest.node.Area} " + $"point:{vector3} horizontal:{HorizontalMagnitude(vector4):F3} " + $"vertical:{Mathf.Abs(vector4.y):F3}";
		}
	}

	internal static bool FindNearestStrict(Vector3 position, out Vector3 nearest, int graphIndex, bool onlyXZ = false, ETagFlag tagFlag = ETagFlag.None, float wadeDepth = 1f)
	{
		nearest = position;
		if (IsApplying || graphIndex < 0 || graphIndex >= Loader.GraphCount)
		{
			return false;
		}
		GraphLoader graphLoader = Loader.GetGraphLoader(graphIndex);
		if (!SanityCheck(graphLoader) || !ContainsXZ(graphLoader.GraphBounds, position))
		{
			return false;
		}
		NearestNodeConstraint constraint = CreateNearestConstraint(onlyXZ, tagFlag, wadeDepth);
		NNInfo nearest2 = graphLoader.Graph.GetNearest(position, constraint);
		if (nearest2.node == null || !nearest2.node.Walkable)
		{
			return false;
		}
		nearest = ((MeshNode)nearest2.node).ClosestPointOnNode(position);
		return true;
	}

	internal static bool TryGetNearestGraphIndex(GraphType graphType, Vector3 position, out int graphIndex, bool onlyXZ = false, ETagFlag tagFlag = ETagFlag.None, float wadeDepth = 1f)
	{
		graphIndex = -1;
		if (IsApplying)
		{
			return false;
		}
		NearestNodeConstraint constraint = CreateNearestConstraint(onlyXZ, tagFlag, wadeDepth);
		float num = float.PositiveInfinity;
		for (int i = 0; i < Loader.GraphCount; i++)
		{
			if (_graphTypes[i] != graphType)
			{
				continue;
			}
			GraphLoader graphLoader = Loader.GetGraphLoader(i);
			if (!SanityCheck(graphLoader) || !ContainsXZ(graphLoader.GraphBounds, position))
			{
				continue;
			}
			NNInfo nearest = graphLoader.Graph.GetNearest(position, constraint);
			if (nearest.node != null && nearest.node.Walkable)
			{
				Vector3 vector = ((MeshNode)nearest.node).ClosestPointOnNode(position) - position;
				float num2 = (onlyXZ ? (vector.x * vector.x + vector.z * vector.z) : vector.sqrMagnitude);
				if (!(num2 >= num))
				{
					num = num2;
					graphIndex = i;
				}
			}
		}
		return graphIndex >= 0;
	}

	private static string SanitizePathError(string error)
	{
		if (!string.IsNullOrEmpty(error))
		{
			return error.Replace('\r', ' ').Replace('\n', ' ');
		}
		return "<empty>";
	}

	private static float HorizontalMagnitude(Vector3 vector)
	{
		return Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
	}

	private static bool ContainsXZ(Bounds bounds, Vector3 position)
	{
		Vector3 min = bounds.min;
		Vector3 max = bounds.max;
		if (position.x >= min.x && position.x <= max.x && position.z >= min.z)
		{
			return position.z <= max.z;
		}
		return false;
	}
}
