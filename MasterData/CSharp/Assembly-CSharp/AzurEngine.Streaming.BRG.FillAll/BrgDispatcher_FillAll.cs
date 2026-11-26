using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Log;
using Azur.Gameplay.World.BRG;
using AzurEngine.Internal.BRG;
using AzurEngine.States;
using AzurEngine.Streaming.AssetsLoader;
using AzurEngine.Streaming.BRG.BrgData;
using AzurEngine.Streaming.BRG.BrgDebug;
using AzurEngine.Streaming.BRG.FillAll.Jobs;
using AzurEngine.Streaming.BRG.Tool;
using AzurEngine.Streaming.HLOD.Runtime;
using AzurEngine.Streaming.Utils;
using Lens.Gameplay.Managers.WorldScene;
using TaggedAlloc;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace AzurEngine.Streaming.BRG.FillAll;

public class BrgDispatcher_FillAll : IDisposable, IBrgDispatcher
{
	public class TileStatus
	{
		public int Status;

		public int2 Counter;
	}

	[Flags]
	private enum LodRefreshReason
	{
		None = 0,
		ThrottleInitialization = 1,
		DirtyRelease = 2,
		ExplicitRequest = 4,
		CameraTranslation = 8,
		CameraRotation = 0x10,
		LevelMutation = 0x20,
		HlodMutation = 0x40,
		LodConfigurationMutation = 0x80,
		Teleport = 0x100,
		ActiveTileMutation = 0x200,
		AutoProfiling = 0x400,
		VisibleDebugUI = 0x800
	}

	private struct AoiBaseData
	{
		public int slot;

		public AoiPrototype aoiPrototype;

		public PackedMatrix trs;

		public PackedMatrix inverseTrs;
	}

	private bool _loadAllLodMode;

	private BrgDataMgr _dataMgr;

	private HlodRuntime _hlodRuntime;

	private HlodBrgJobData _hlodJobData;

	private NativeArray<InstBufferIndex> _instBufferIndicesArr;

	private int _instBufferValidCounts;

	private NativeParallelHashSet<RuntimeTileBaseInfo> _rangeActiveTilesSets;

	private NativeList<RuntimeTileBaseInfo> _rangeActiveTilesLists;

	private NativeParallelHashSet<RuntimeTileBaseInfo> _rangeNewActiveTilesSets;

	private NativeList<RuntimeTileBaseInfo> _rangeNewActiveTilesLists;

	private NativeParallelHashSet<RuntimeTileBaseInfo> _rangeOutdatedActiveTilesSets;

	private NativeParallelHashSet<RuntimeTileBaseInfo> _rangeVisibleTilesSets;

	private NativeList<RuntimeTileBaseInfo> _rangeVisibleTilesLists;

	private NativeList<RuntimeTileBaseInfo> _rangeNewVisibleTilesLists;

	private NativeParallelHashSet<RuntimeTileBaseInfo> _rangePreFrameActiveTilesSets;

	private NativeParallelHashSet<int> _allMeshIds;

	private NativeParallelHashSet<int> _allMatIds;

	private NativeList<int> _allNewMeshIds;

	private NativeList<int> _allNewMatIds;

	private JobHandle _combineDependenciesOfPreCollectActiveInstObjs;

	private RunMode _runMode;

	private string _sceneName;

	private string _platform;

	private bool _mobile;

	private readonly Plane[] _cameraPlanes = new Plane[6];

	private NativeArray<Plane> _planesArr;

	private Camera _mainCamera;

	private NativeList<Vector3> _cameraPositions;

	private readonly List<Vector3> _supplementalCameraPositions = new List<Vector3>();

	private int _visibleTileRange = 1;

	private float _cameraFactor;

	private BrgCullingViewData _mainCameraViewData;

	private bool _hasMainCameraViewData;

	private NativeArray<NativeParallelHashMap<RuntimeTileBaseInfo, RunTimeTile>> _runTimeTilesMaps;

	private BrgRenderer_FillAll _brgRenderer = new BrgRenderer_FillAll();

	private BrgRenderer_FillAoi _aoiBrgRenderer = new BrgRenderer_FillAoi();

	private VisibleSubRendererData _visibleSubRendererData;

	private bool _multiPositionsMode;

	private NativeArray<int2> _anchorTileCenters;

	private NativeArray<bool> _anchorInitialized;

	private NativeArray<int2> _lastCurrentTiles;

	private const int MaxBrgHlodTileRange = 2;

	private const int MaxHlodBrgOverrideTileCount = 400;

	private bool _hysteresisEnable;

	public bool enableParallelBuild = true;

	private NativeArray<float> _anchorSetTimes;

	private float _hysteresisDuration = 15f;

	public static bool UseAllTiles = true;

	public static bool UseMaxTileCounter = true;

	public static bool ScheduleRun = true;

	public static bool ClearByJob = true;

	private NativeList<Tile> _tiles;

	private NativeList<int> _tileBufferStarts;

	private NativeList<bool> _tileFadeEnabled;

	private NativeList<Tile> _dirtyTiles;

	private NativeList<bool> _isNewTile;

	private NativeList<bool> _isFadeEnabled;

	private NativeList<LoadPriority> _tileAssetPriorities;

	private NativeArray<int> _tileCounters;

	private readonly List<Material> _lodDebugMaterials = new List<Material>();

	private LodResidencyManager _lodResidencyManager;

	private NativeParallelHashSet<int> _lodChangedMeshIds;

	private NativeParallelHashSet<int> _lodChangedMatIds;

	private NativeList<int> _lodChangedMeshList;

	private NativeList<int> _lodChangedMatList;

	private float3 _lastLodRefreshCamPos;

	private quaternion _lastLodRefreshCamRot;

	private bool _lodRefreshThrottleInitialized;

	private LodRefreshReason _pendingLodRefreshReasons;

	private bool _lodRefreshInputSnapshotInitialized;

	private bool _lastAppliedForceLastLod;

	private int _lastAppliedMaxLodLimit;

	private float _lastAppliedLodThresholdScale;

	private bool _lastAppliedHlodEnabled;

	private bool _lodRefreshAutoProfilingWasActive;

	private bool _lodRefreshDebugUiWasVisible;

	private JobHandle _lodRefreshJobHandle;

	private JobHandle _promoteLodTargetsJobHandle;

	private bool _lodRefreshNeedsPostProcess;

	private bool _lodRefreshDirtyReleaseNeedsCleanup;

	private bool _lateUpdatePending;

	private NativeParallelHashSet<int> _lodChangedInstIds;

	private NativeList<int> _lodChangedInstList;

	private NativeParallelHashSet<int> _lodPendingInstIds;

	private NativeList<int> _lodPendingInstList;

	private NativeList<int> _lodPendingInstScratch;

	private NativeArray<byte> _prevTsCurrentLod;

	private NativeParallelHashSet<TileBaseInfo> _registeredTileSet;

	private NativeParallelMultiHashMap<TileBaseInfo, int2> _tileIndicesRangeMap;

	private NativeList<int> _allRegisteredIndices;

	private NativeParallelMultiHashMap<TileBaseInfo, TsMipmapEntry> _tsMipmapEntryBuffer;

	private BrgMipmapStreamingProcessor _mipmapStreamingProcessor;

	private NativeList<TileBaseInfo> _dirtyTileBaseInfos;

	private NativeReference<bool> _lastTileChanged;

	private NativeArray<int> _maxTileCounters;

	private NativeArray<int> _maxStableCounters;

	private NativeArray<int> _maxTotalCounters;

	private NativeList<JobHandle> _tileCacheJobHandles;

	private NativeList<AABB> _tileAABBs;

	private NativeArray<int> _visibleTileCount;

	public bool TileLevelCull = true;

	private bool _regenBuffers;

	private int _planarReflectionCameraId;

	private bool _brgAndHlodVisible = true;

	private const int hizBufferCount = 3;

	private int curBufferIndex;

	private NativeArray<NativeArray<bool>> _hizVisibleResults;

	private BrgDispatcher_FillHiZ[] _hizDispatchers;

	private NativeArray<float> _fadeSystemBuffer = NativeTagFactory.CreateArray<float>(0, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_FadeSystemBuffer);

	public int visibleInstanceCount;

	private NativeReference<bool> _tileChangeds;

	private NativeReference<bool> _tileDebugChangeds;

	private NativeList<JobHandle> _tileJobHandles;

	public int activeObjCount;

	private bool _scanModeActive;

	private NativeList<SubRendererKey> _scanSubRendererKeys;

	private int _currentScanIndex;

	private bool _logCallbackRegistered;

	private NativeList<RangeFilter> _aoiRangeFilterList;

	private NativeList<RangeFilter> _aoiRangeFilterUniqList;

	private NativeList<AoiPrototype> _aoiPrototypes;

	private AoiPrototypeSoA _aoiPrototypeSoA;

	private NativeList<LodData> _aoiLods;

	private NativeList<RendererData> _aoiRenderers;

	private NativeList<SubRendererData> _aoiSubRendererDatas;

	private SubRendererDataSoA _aoiSubRendererDataSoA;

	private NativeList<AoiInstObj> _aoiObjs;

	private AoiInstObjSoA _aoiObjSoA;

	private NativeHashMap<int, int> _filledSlots;

	private NativeQueue<int> _freeSlots;

	private VisibleSubRendererData _aoiVisibleSubRendererData;

	private NativeHashMap<int, int> _aoiObjIdToTrsIndex;

	private NativeParallelMultiHashMap<RangeFilter, AoiBaseData> _aoiBaseDataMap;

	private NativeParallelHashSet<int> _invisibleObjIds;

	private const int InitialAoiActiveSubRendererCapacity = 20000;

	private const int InitialAoiVisibleSubRendererCapacity = 1000;

	private int _maxAoiSubRendererCountPerObj = 1;

	private int _maxAoiLod0SubRendererCountPerObj = 1;

	private int _aoiCameraVisibleCapacity = 1000;

	private int _aoiLightVisibleCapacity = 1000;

	private ComputeShader _aoiGpuUpdateShader;

	private BRGProvider _brgProvider;

	private const int TestAoiObjIdStart = 1000000000;

	private Matrix4x4 trsG = Matrix4x4.TRS(new Vector3(64.640816f, 0.52158993f, -98.22491f), Quaternion.identity, Vector3.one);

	private NativeList<SubRendererKey> _rangeActiveAoiInstObjLod0SubRendererList;

	private NativeParallelHashSet<SubRendererKey> _rangeActiveAoiInstObjLod0SubRendererSet;

	private NativeParallelMultiHashMap<SubRendererKey, int> _rangeActiveAoiInstObjLod0SubRendererToTrsIndexMap;

	private NativeParallelMultiHashMap<RuntimeLodKey, SubRendererKey> _rangeActiveAoiInstObjTrsIndexToSubRendererMap;

	private NativeParallelHashSet<int> _aoiMeshIds;

	private NativeParallelHashSet<int> _aoiMatIds;

	private NativeList<AoiAssetLodInfo> _aoiNewMeshIds;

	private NativeList<AoiAssetLodInfo> _aoiNewMatIds;

	private static readonly ProfilerMarker RequestAssetsAOIMaker = new ProfilerMarker("[BRG] RequestAssetsAOI");

	private static readonly ProfilerMarker UpdateAoiDatasMaker = new ProfilerMarker("[BRG] UpdateAoiDatas");

	private static readonly ProfilerMarker UpdateAoiDatasMaker1 = new ProfilerMarker("[BRG] UpdateAoiDatas1");

	public int visibleAoiCount;

	public bool HysteresisEnable
	{
		get
		{
			return _hysteresisEnable;
		}
		set
		{
			_hysteresisEnable = value;
		}
	}

	public float HysteresisDuration
	{
		get
		{
			return _hysteresisDuration;
		}
		set
		{
			_hysteresisDuration = value;
		}
	}

	public HlodRuntime GetHlodRuntime()
	{
		return _hlodRuntime;
	}

	public void Init(bool mobile, string sceneName, Material testMat, RunMode runMode = RunMode.Runtime, RetileType retileType = RetileType.Default, Func<bool> reRetileSetting = null, bool loadAllLodMode = false, ComputeShader aoiGpuUpdateShader = null)
	{
		_loadAllLodMode = loadAllLodMode;
		_aoiGpuUpdateShader = aoiGpuUpdateShader;
		_dataMgr = BrgDataMgr.Get();
		_runMode = runMode;
		if (_runMode == RunMode.DebugWithAssets)
		{
			StreamingDataPath.forEditorArtTool = true;
		}
		_platform = (mobile ? "Mobile" : "Standalone");
		_mobile = mobile;
		_sceneName = sceneName;
		BrgDataMgr.Get().RetileType = retileType;
		ReInit(_platform, sceneName, reRetileSetting);
	}

	public void ReloadData()
	{
		Dispose();
		Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().Dispose();
		ReInit(_platform, _sceneName);
	}

	private void ReInit(string platform, string sceneName, Func<bool> reRetileSetting = null)
	{
		_mainCamera = Camera.main;
		if ((object)_mainCamera != null)
		{
			_cameraFactor = math.tan(math.radians(_mainCamera.fieldOfView) * 0.5f);
		}
		_hasMainCameraViewData = false;
		HlodRuntimeLayout layout = (_mobile ? HlodRuntimeLayout.CreateMobile(LoaderConfigs.Hlod2GridRadius) : HlodRuntimeLayout.CreateStandalone(LoaderConfigs.Hlod2GridRadius));
		_brgRenderer = new BrgRenderer_FillAll();
		_aoiBrgRenderer = new BrgRenderer_FillAoi();
		Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().Init(_platform, _sceneName, _runMode);
		_dataMgr.LoadSceneData(platform, sceneName, _runMode);
		_dataMgr.RetileDataConditions(sceneName, _runMode, reRetileSetting);
		_brgRenderer.InitBrg(this, _dataMgr.instObjSoA.transform);
		RegisterLodDebugMaterials();
		QualitySettings.SetStreamingMipmapsStreamingInfoCapacity(LoaderConfigs.tsInfoCapacity);
		_lodResidencyManager?.Dispose();
		_lodResidencyManager = new LodResidencyManager();
		if (_dataMgr.instObjSoA.culling.IsCreated && _dataMgr.instObjSoA.Length > 0)
		{
			_lodResidencyManager.Init(_dataMgr.instObjSoA.Length);
			ValidateOnDemandLodMaskCapacity();
		}
		bool hasHlodAssets = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetSceneHlodCount() > 0;
		AssetsLoaderHlodAssets assetsLoaderHlodAssets = new AssetsLoaderHlodAssets(Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get());
		BrgDataMgrTileReadiness brgReadiness = new BrgDataMgrTileReadiness(_dataMgr, _lodResidencyManager.currentLod, _lodResidencyManager.targetState);
		_hlodRuntime = new HlodRuntime(layout, hasHlodAssets, assetsLoaderHlodAssets, brgReadiness);
		assetsLoaderHlodAssets.SetPresentationHiddenProvider(() => _hlodRuntime != null && _hlodRuntime.IsPresentationHidden);
		_hlodJobData = _hlodRuntime.GetCurrentJobData();
		if (!_loadAllLodMode)
		{
			UnityContainerUtils.SafeDispose(ref _lodChangedMeshIds);
			UnityContainerUtils.SafeDispose(ref _lodChangedMatIds);
			UnityContainerUtils.SafeDispose(ref _lodChangedMeshList);
			UnityContainerUtils.SafeDispose(ref _lodChangedMatList);
			int sceneMeshCount = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetSceneMeshCount();
			int sceneMatCount = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetSceneMatCount();
			_lodChangedMeshIds = NativeTagFactory.CreateParallelHashSet<int>(sceneMeshCount, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
			_lodChangedMatIds = NativeTagFactory.CreateParallelHashSet<int>(sceneMatCount, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
			_lodChangedMeshList = NativeTagFactory.CreateList<int>(sceneMeshCount, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
			_lodChangedMatList = NativeTagFactory.CreateList<int>(sceneMatCount, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
			UnityContainerUtils.SafeDispose(ref _lodChangedInstIds);
			UnityContainerUtils.SafeDispose(ref _lodChangedInstList);
			UnityContainerUtils.SafeDispose(ref _prevTsCurrentLod);
			UnityContainerUtils.SafeDispose(ref _lodPendingInstIds);
			UnityContainerUtils.SafeDispose(ref _lodPendingInstList);
			UnityContainerUtils.SafeDispose(ref _lodPendingInstScratch);
			int num = (_dataMgr.instObjSoA.culling.IsCreated ? _dataMgr.instObjSoA.Length : 128);
			_lodChangedInstIds = NativeTagFactory.CreateParallelHashSet<int>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
			_lodChangedInstList = NativeTagFactory.CreateList<int>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
			_lodPendingInstIds = NativeTagFactory.CreateParallelHashSet<int>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
			_lodPendingInstList = NativeTagFactory.CreateList<int>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
			_lodPendingInstScratch = NativeTagFactory.CreateList<int>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
			_prevTsCurrentLod = NativeTagFactory.CreateArray<byte>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
			for (int num2 = 0; num2 < _prevTsCurrentLod.Length; num2++)
			{
				_prevTsCurrentLod.set_Item(num2, byte.MaxValue);
			}
			_lodRefreshThrottleInitialized = false;
			_pendingLodRefreshReasons = LodRefreshReason.None;
			_lodRefreshInputSnapshotInitialized = false;
			_lodRefreshAutoProfilingWasActive = false;
			_lodRefreshDebugUiWasVisible = false;
		}
		_multiPositionsMode = false;
		_supplementalCameraPositions.Clear();
		_cameraPositions = NativeTagFactory.CreateList<Vector3>(0, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
		_planesArr = NativeTagFactory.CreateArray<Plane>(6, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
		InitTileContainers();
		int num3 = 0;
		if (_dataMgr.instObjSoA.meta.IsCreated)
		{
			for (int num4 = 0; num4 < _dataMgr.instObjSoA.meta.Length; num4++)
			{
				InstObjMeta instObjMeta = _dataMgr.instObjSoA.meta.get_Item(num4);
				if (instObjMeta.objIndex >= num3)
				{
					num3 = instObjMeta.objIndex + 1;
				}
			}
		}
		_visibleSubRendererData = new VisibleSubRendererData(1000);
		_allMeshIds = NativeTagFactory.CreateParallelHashSet<int>(Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetSceneMeshCount(), Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
		_allMatIds = NativeTagFactory.CreateParallelHashSet<int>(Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetSceneMatCount(), Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
		_allNewMeshIds = NativeTagFactory.CreateList<int>(Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetSceneMeshCount(), Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
		_allNewMatIds = NativeTagFactory.CreateList<int>(Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetSceneMatCount(), Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ReInit);
		InitializeInstBufferState();
		_brgRenderer.SetEnable(_brgAndHlodVisible);
		Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().AddRenderer(_brgRenderer);
		if (_runMode == RunMode.Runtime)
		{
			InitAoiDispatcher();
		}
		InitHizDispatcher(num3);
		SetVisible(_brgAndHlodVisible);
		MJLog.LogImportant("[SceneVisibility] BRGReInit scene={0}, visible={1}, rootUpdate={2}, frame={3}", _sceneName, _brgAndHlodVisible, EngineFeatureManager.IsEnabled(EngineFeature.BrgAndHlodRootUpdate), Time.frameCount, ELogModule.World);
	}

	private void RegisterLodDebugMaterials()
	{
		DisposeLodDebugMaterials();
		Shader shader = Shader.Find("Universal Render Pipeline/Custom/UnlitWithDotsInstancing");
		if (!(shader == null))
		{
			Color[] array = new Color[4]
			{
				Color.red,
				Color.yellow,
				Color.blue,
				Color.green
			};
			for (int i = 0; i < 4; i++)
			{
				Material material = new Material(shader);
				material.SetColor("_BaseColor", array[i]);
				_lodDebugMaterials.Add(material);
				_brgRenderer.RegisterLodDebugMat(-(10 + i), material);
			}
		}
	}

	private void DisposeLodDebugMaterials()
	{
		for (int i = 0; i < _lodDebugMaterials.Count; i++)
		{
			if (_lodDebugMaterials.get_Item(i) != null)
			{
				UnityEngine.Object.Destroy(_lodDebugMaterials.get_Item(i));
			}
		}
		_lodDebugMaterials.Clear();
	}

	private void CalculateMaxCounters()
	{
		new MaxLoadJob
		{
			levelList = _dataMgr.levelList,
			tileCoordDict = _dataMgr.tileCoordDict,
			tileArr = _dataMgr.tileSoA,
			rangeCount = Mathf.Max(1, _visibleTileRange),
			counters = _maxTileCounters,
			stableCounters = _maxStableCounters
		}.Run();
		_regenBuffers = true;
	}

	private int CalculateTileContainerCapacity(int cameraPositionCount = 0)
	{
		int num = 0;
		int num2 = ((cameraPositionCount <= 0) ? 1 : (cameraPositionCount + 1));
		foreach (Level level in _dataMgr.levelList)
		{
			if (level.flag == SceneBakingFlag.BakingFlag.Stable)
			{
				num += level.sceneTileCount;
				continue;
			}
			int num3 = (level.isHlod ? math.max(_visibleTileRange, 2) : _visibleTileRange) * 2 + 1;
			num += num3 * num3 * num2 * 2;
			if (level.isHlod)
			{
				num += 400;
			}
		}
		return math.max(1, num);
	}

	private void InitTileContainers()
	{
		int length = _dataMgr.levelList.Length;
		_anchorTileCenters = NativeTagFactory.CreateArray<int2>(length, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_anchorInitialized = NativeTagFactory.CreateArray<bool>(length, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_lastCurrentTiles = NativeTagFactory.CreateArray<int2>(length, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_anchorSetTimes = NativeTagFactory.CreateArray<float>(length, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		for (int i = 0; i < length; i++)
		{
			_anchorInitialized.set_Item(i, false);
		}
		int num = CalculateTileContainerCapacity();
		_rangeActiveTilesSets = NativeTagFactory.CreateParallelHashSet<RuntimeTileBaseInfo>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_rangeActiveTilesLists = NativeTagFactory.CreateList<RuntimeTileBaseInfo>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_rangeVisibleTilesSets = NativeTagFactory.CreateParallelHashSet<RuntimeTileBaseInfo>(num * 2, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_rangeVisibleTilesLists = NativeTagFactory.CreateList<RuntimeTileBaseInfo>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_rangeNewVisibleTilesLists = NativeTagFactory.CreateList<RuntimeTileBaseInfo>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_rangeNewActiveTilesSets = NativeTagFactory.CreateParallelHashSet<RuntimeTileBaseInfo>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_rangeNewActiveTilesLists = NativeTagFactory.CreateList<RuntimeTileBaseInfo>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_rangeOutdatedActiveTilesSets = NativeTagFactory.CreateParallelHashSet<RuntimeTileBaseInfo>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_rangePreFrameActiveTilesSets = NativeTagFactory.CreateParallelHashSet<RuntimeTileBaseInfo>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_maxTileCounters = NativeTagFactory.CreateArray<int>(3, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_maxStableCounters = NativeTagFactory.CreateArray<int>(3, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_maxTotalCounters = NativeTagFactory.CreateArray<int>(3, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_tileChangeds = NativeTagFactory.CreateReference<bool>(Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_tileDebugChangeds = NativeTagFactory.CreateReference<bool>(Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_tileDebugChangeds.Value = false;
		_tileJobHandles = NativeTagFactory.CreateList<JobHandle>(4, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		_tileCacheJobHandles = NativeTagFactory.CreateList<JobHandle>(4, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileContainers);
		CalculateMaxCounters();
	}

	private void InitializeInstBufferState()
	{
		if (_instBufferIndicesArr.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _instBufferIndicesArr);
		}
		_instBufferIndicesArr = NativeTagFactory.CreateArray<InstBufferIndex>(0, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_UpdateAllTrsInfo);
		_instBufferValidCounts = 0;
	}

	private void EnsureInstBufferCapacity(int instCount, bool recreate = true)
	{
		if (recreate || !_instBufferIndicesArr.IsCreated || _instBufferIndicesArr.Length < instCount)
		{
			if (_instBufferIndicesArr.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref _instBufferIndicesArr);
			}
			_instBufferIndicesArr = NativeTagFactory.CreateArray<InstBufferIndex>(instCount, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_UpdateAllTrsInfo);
		}
		_instBufferValidCounts = 0;
	}

	public void ExtendLoadingRange(bool multiPositionsMode, int range = 3, List<Vector3> cameraPositions = null)
	{
		if (_lodRefreshNeedsPostProcess)
		{
			CompleteLodRefreshAndPromote();
		}
		CompleteAllJobsCore();
		using NativeArray<RuntimeTileBaseInfo> nativeArray = (_rangeActiveTilesSets.IsCreated ? _rangeActiveTilesSets.ToNativeArray(Allocator.Temp) : new NativeArray<RuntimeTileBaseInfo>(0, Allocator.Temp));
		using NativeArray<RuntimeTileBaseInfo> nativeArray2 = (_rangeVisibleTilesSets.IsCreated ? _rangeVisibleTilesSets.ToNativeArray(Allocator.Temp) : new NativeArray<RuntimeTileBaseInfo>(0, Allocator.Temp));
		_multiPositionsMode = multiPositionsMode;
		if (1 < _visibleTileRange)
		{
			_regenBuffers = true;
		}
		_visibleTileRange = 1;
		_supplementalCameraPositions.Clear();
		if (multiPositionsMode && cameraPositions != null)
		{
			foreach (Vector3 cameraPosition in cameraPositions)
			{
				if (!_supplementalCameraPositions.Contains(cameraPosition))
				{
					_supplementalCameraPositions.Add(cameraPosition);
				}
			}
		}
		TryRebuildCameraPositions();
		int x = CalculateTileContainerCapacity(_supplementalCameraPositions.Count);
		x = math.max(1, math.max(x, nativeArray.Length));
		_rangeActiveTilesSets.Dispose();
		_rangeActiveTilesSets = NativeTagFactory.CreateParallelHashSet<RuntimeTileBaseInfo>(x, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ExtendLoadingRange);
		_rangeActiveTilesLists.Dispose();
		_rangeActiveTilesLists = NativeTagFactory.CreateList<RuntimeTileBaseInfo>(x, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ExtendLoadingRange);
		_rangeVisibleTilesSets.Dispose();
		_rangeVisibleTilesSets = NativeTagFactory.CreateParallelHashSet<RuntimeTileBaseInfo>(x * 2, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ExtendLoadingRange);
		_rangeVisibleTilesLists.Dispose();
		_rangeVisibleTilesLists = NativeTagFactory.CreateList<RuntimeTileBaseInfo>(x, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ExtendLoadingRange);
		_rangeNewVisibleTilesLists.Dispose();
		_rangeNewVisibleTilesLists = NativeTagFactory.CreateList<RuntimeTileBaseInfo>(x, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ExtendLoadingRange);
		_rangeNewActiveTilesSets.Dispose();
		_rangeNewActiveTilesSets = NativeTagFactory.CreateParallelHashSet<RuntimeTileBaseInfo>(x, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ExtendLoadingRange);
		_rangeNewActiveTilesLists.Dispose();
		_rangeNewActiveTilesLists = NativeTagFactory.CreateList<RuntimeTileBaseInfo>(x, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ExtendLoadingRange);
		_rangeOutdatedActiveTilesSets.Dispose();
		_rangeOutdatedActiveTilesSets = NativeTagFactory.CreateParallelHashSet<RuntimeTileBaseInfo>(x, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ExtendLoadingRange);
		_rangePreFrameActiveTilesSets.Dispose();
		_rangePreFrameActiveTilesSets = NativeTagFactory.CreateParallelHashSet<RuntimeTileBaseInfo>(x, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ExtendLoadingRange);
		for (int i = 0; i < nativeArray.Length; i++)
		{
			RuntimeTileBaseInfo value = nativeArray.get_Item(i);
			if (_rangeActiveTilesSets.Add(value))
			{
				_rangeActiveTilesLists.Add(in value);
			}
		}
		for (int j = 0; j < nativeArray2.Length; j++)
		{
			RuntimeTileBaseInfo value2 = nativeArray2.get_Item(j);
			if (_rangeVisibleTilesSets.Add(value2))
			{
				_rangeVisibleTilesLists.Add(in value2);
			}
		}
		if (_tileDebugChangeds.IsCreated)
		{
			_tileDebugChangeds.Value = true;
		}
		RequestLodRefresh(LodRefreshReason.LodConfigurationMutation);
		for (int k = 0; k < _dataMgr.levelList.Length; k++)
		{
			_anchorInitialized.set_Item(k, false);
		}
	}

	private void ValidateOnDemandLodMaskCapacity()
	{
		if (_loadAllLodMode || !_dataMgr.instObjSoA.lod.IsCreated)
		{
			return;
		}
		for (int i = 0; i < _dataMgr.instObjSoA.lod.Length; i++)
		{
			int lodDataCount = _dataMgr.instObjSoA.lod.get_Item(i).lodDataCount;
			if (lodDataCount > 32)
			{
				MJLog.LogError("[BRG] On-Demand LOD ownership mask overflow: instArrayIndex={0}, lodDataCount={1}, supported={2}", i, lodDataCount, 32);
				break;
			}
		}
	}

	public void DisableAllLevel()
	{
		bool flag = false;
		for (int i = 0; i < _dataMgr.levelList.Length; i++)
		{
			if (_dataMgr.levelStatus.get_Item(i) != 0)
			{
				_dataMgr.levelStatus.set_Item(i, 0);
				flag = true;
			}
		}
		if (flag)
		{
			_tileChangeds.Value = true;
			_tileDebugChangeds.Value = true;
			RequestLodRefresh(LodRefreshReason.LevelMutation);
			for (int j = 0; j < _runTimeTilesMaps.Length; j++)
			{
				_runTimeTilesMaps.get_Item(j).Clear();
			}
		}
	}

	public void ShowLevel(string levelName, bool visible)
	{
		int num = (visible ? 1 : 0);
		foreach (SceneLevels.LevelBaseInfo levelBaseInfo in _dataMgr.sceneLevels.levelBaseInfos)
		{
			if (levelBaseInfo.levelName != levelName)
			{
				continue;
			}
			for (int i = 0; i < _dataMgr.levelList.Length; i++)
			{
				if (levelBaseInfo.levelId.Equals(_dataMgr.levelList.get_Item(i).id))
				{
					if (_dataMgr.levelStatus.get_Item(i) != num)
					{
						_dataMgr.levelStatus.set_Item(i, num);
						_tileDebugChangeds.Value = true;
						RequestLodRefresh(LodRefreshReason.LevelMutation);
					}
					return;
				}
			}
		}
	}

	public void ShowLevel(int levelIndex, bool visible)
	{
		SceneLevels.LevelBaseInfo levelBaseInfo = _dataMgr.sceneLevels.levelBaseInfos.get_Item(levelIndex);
		int num = (visible ? 1 : 0);
		bool flag = false;
		for (int i = 0; i < _dataMgr.levelList.Length; i++)
		{
			if (levelBaseInfo.levelId.Equals(_dataMgr.levelList.get_Item(i).id) && _dataMgr.levelStatus.get_Item(i) != num)
			{
				_dataMgr.levelStatus.set_Item(i, num);
				flag = true;
			}
		}
		if (flag)
		{
			_tileDebugChangeds.Value = true;
			RequestLodRefresh(LodRefreshReason.LevelMutation);
		}
	}

	public bool GetLevelStatus(int levelIndex)
	{
		SceneLevels.LevelBaseInfo levelBaseInfo = _dataMgr.sceneLevels.levelBaseInfos.get_Item(levelIndex);
		for (int i = 0; i < _dataMgr.levelList.Length; i++)
		{
			if (levelBaseInfo.levelId.Equals(_dataMgr.levelList.get_Item(i).id))
			{
				return _dataMgr.levelStatus.get_Item(i) == 1;
			}
		}
		return false;
	}

	public bool GetLevelDebugEnableStatus(int levelIndex)
	{
		SceneLevels.LevelBaseInfo levelBaseInfo = _dataMgr.sceneLevels.levelBaseInfos.get_Item(levelIndex);
		for (int i = 0; i < _dataMgr.levelList.Length; i++)
		{
			if (levelBaseInfo.levelId.Equals(_dataMgr.levelList.get_Item(i).id))
			{
				return _dataMgr.levelDebugEnableStatus.get_Item(i) == 1;
			}
		}
		return false;
	}

	public void UpdateCameraInfo()
	{
		GameObject gameObject = GameObject.Find("PlanarReflectionCamera");
		if ((bool)gameObject)
		{
			Camera component = gameObject.GetComponent<Camera>();
			_planarReflectionCameraId = (component ? component.GetInstanceID() : 0);
			_brgRenderer.SetReflectionCameraId(_planarReflectionCameraId);
		}
	}

	public void InLoadingView(bool inLoadingView)
	{
		UpdateCameraInfo();
		Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().InLoadingView(inLoadingView);
	}

	public void SetBrgAndHlodVisible(bool visible)
	{
		if (_brgAndHlodVisible != visible)
		{
			MJLog.LogImportant("[SceneVisibility] BRGRequest scene={0}, target={1}, previous={2}, frame={3}", _sceneName, visible, _brgAndHlodVisible, Time.frameCount, ELogModule.World);
			_brgAndHlodVisible = visible;
			if (visible)
			{
				EngineFeatureManager.EnableFeature(EngineFeature.BrgAndHlodRootUpdate);
			}
			else
			{
				EngineFeatureManager.DisableFeature(EngineFeature.BrgAndHlodRootUpdate);
			}
			SetVisible(visible);
		}
	}

	private void SetVisible(bool visible)
	{
		if (_brgRenderer != null)
		{
			_brgRenderer.SetEnable(visible);
		}
		if (_aoiBrgRenderer != null)
		{
			_aoiBrgRenderer.SetEnable(visible);
		}
		_hlodRuntime?.SetPresentationVisible(visible);
		MJLog.LogImportant("[SceneVisibility] BRGApply scene={0}, visible={1}, rootUpdate={2}, hlodHidden={3}, frame={4}", _sceneName, visible, EngineFeatureManager.IsEnabled(EngineFeature.BrgAndHlodRootUpdate), _hlodRuntime != null && _hlodRuntime.IsPresentationHidden, Time.frameCount, ELogModule.World);
	}

	private void CaptureMainCameraViewData(BrgCullingViewData viewData)
	{
		if (viewData.hasCameraData)
		{
			viewData.isMainCamera = true;
			_mainCameraViewData = viewData;
			_hasMainCameraViewData = true;
			_cameraFactor = viewData.GetCameraFactor(_cameraFactor);
		}
	}

	private BrgCullingViewData GetMainCameraViewData()
	{
		if (_hasMainCameraViewData)
		{
			return _mainCameraViewData;
		}
		if (_mainCamera == null)
		{
			return default;
		}
		return new BrgCullingViewData
		{
			viewType = BatchCullingViewType.Camera,
			projectionType = ((!_mainCamera.orthographic) ? BatchCullingProjectionType.Perspective : BatchCullingProjectionType.Orthographic),
			localToWorldMatrix = _mainCamera.transform.localToWorldMatrix,
			cameraPosition = _mainCamera.transform.position,
			fieldOfView = _mainCamera.fieldOfView,
			orthoSize = _mainCamera.orthographicSize,
			cameraPixelHeight = _mainCamera.pixelHeight,
			lodIsOrthographic = _mainCamera.orthographic,
			hasCameraData = true,
			isMainCamera = true
		};
	}

	private Vector3 GetMainCameraPosition()
	{
		BrgCullingViewData mainCameraViewData = GetMainCameraViewData();
		if (mainCameraViewData.hasCameraData)
		{
			return mainCameraViewData.cameraPosition;
		}
		return Vector3.zero;
	}

	private bool TryRebuildCameraPositions()
	{
		_cameraPositions.Clear();
		if (_mainCamera == null)
		{
			return false;
		}
		BrgCullingViewData mainCameraViewData = GetMainCameraViewData();
		if (!mainCameraViewData.hasCameraData)
		{
			return false;
		}
		_cameraPositions.Add(in mainCameraViewData.cameraPosition);
		if (_multiPositionsMode)
		{
			foreach (Vector3 supplementalCameraPosition in _supplementalCameraPositions)
			{
				Vector3 value = supplementalCameraPosition;
				if (!value.Equals(mainCameraViewData.cameraPosition))
				{
					_cameraPositions.Add(in value);
				}
			}
		}
		return true;
	}

	private quaternion GetMainCameraRotation()
	{
		Quaternion fallback = ((_mainCamera != null) ? _mainCamera.transform.rotation : Quaternion.identity);
		return GetMainCameraViewData().GetRotation(fallback);
	}

	private float GetLodThresholdScale(BrgCullingViewData viewData)
	{
		float num = (viewData.hasCameraData ? viewData.GetCameraFactor(_cameraFactor) : _cameraFactor);
		if (num <= 0.0001f)
		{
			num = 1f;
		}
		return QualitySettings.lodBias / num;
	}

	private void CompletePendingFrameBeforeTileMutation()
	{
		if (_lateUpdatePending)
		{
			LateUpdate();
		}
		if (_lodRefreshNeedsPostProcess)
		{
			CompleteLodRefreshAndPromote();
		}
	}

	public void Update()
	{
		CompletePendingFrameBeforeTileMutation();
		if (!EngineFeatureManager.IsEnabled(EngineFeature.BrgAndHlodRootUpdate))
		{
			return;
		}
		visibleInstanceCount = 0;
		visibleAoiCount = 0;
		using (ProfilerHelper.UpdateAll.Auto())
		{
			if (!TryRebuildCameraPositions())
			{
				return;
			}
			GeometryUtility.CalculateFrustumPlanes(_mainCamera, _cameraPlanes);
			if (!_planesArr.IsCreated)
			{
				_planesArr = NativeTagFactory.CreateArray<Plane>(6, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_Update);
			}
			for (int i = 0; i < _cameraPlanes.Length; i++)
			{
				_planesArr.set_Item(i, _cameraPlanes[i]);
			}
			_lateUpdatePending = true;
			bool flag = EngineFeatureManager.IsEnabled(EngineFeature.BrgTileUpdate);
			if (flag)
			{
				if (_hlodRuntime != null)
				{
					bool enabled = EngineFeatureManager.IsEnabled(EngineFeature.Hlod);
					_hlodJobData = _hlodRuntime.PrepareFrame(_mainCamera.transform.position, enabled);
				}
				UpdateTiles();
			}
			bool flag2 = flag && _tileChangeds.Value;
			if (_hlodRuntime != null)
			{
				bool flag3 = EngineFeatureManager.IsEnabled(EngineFeature.Hlod);
				if (flag || !flag3)
				{
					_hlodRuntime.CompleteFrame(_mainCamera.transform.position, flag3, flag2);
					_hlodJobData = _hlodRuntime.GetCurrentJobData();
				}
			}
			if (!_loadAllLodMode & flag2)
			{
				RequestLodRefresh(LodRefreshReason.ActiveTileMutation);
			}
			if (LoaderConfigs.FetchActiveTiles)
			{
				using (ProfilerHelper.UpdateFetchActiveTiles.Auto())
				{
					FetchActiveTilesInfo();
				}
				if (!_loadAllLodMode)
				{
					using (ProfilerHelper.UpdateLodRefresh.Auto())
					{
						ScheduleLodRefresh();
					}
				}
				if (flag2)
				{
					using (ProfilerHelper.UpdateTileBuffer.Auto())
					{
						ScheduleTileBufferJobs();
					}
				}
				if (EngineFeatureManager.IsEnabled(EngineFeature.BrgTexStreaming))
				{
					_mipmapStreamingProcessor?.ProcessFrame();
				}
				if (LoaderConfigs.HizEnable && HizFeature.Enable)
				{
					curBufferIndex++;
					curBufferIndex %= 3;
					_hizDispatchers[curBufferIndex].DispatchHizCulling();
				}
				if (_loadAllLodMode)
				{
					UpdateLoadAllLodResidency();
				}
			}
		}
		CompleteTileJobs();
	}

	public void LateUpdate()
	{
		if (!_lateUpdatePending)
		{
			return;
		}
		_lateUpdatePending = false;
		if (!_loadAllLodMode)
		{
			CompleteLodRefreshAndPromote();
		}
		using (ProfilerHelper.UpdateAssetsLoader.Auto())
		{
			Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().Update();
		}
	}

	public void SetDefaultMaterial(Material mat)
	{
		_brgRenderer.RegisterDefaultMat(mat);
	}

	private void OnScreenShaderCount(int lightIndex)
	{
		RenderStatsCollector instance = RenderStatsCollector.GetInstance();
		NativeList<SubRendererKey> nativeList = _visibleSubRendererData.allKeyLists.get_Item(lightIndex);
		Dictionary<SubRendererData, int> dictionary = new Dictionary<SubRendererData, int>();
		foreach (SubRendererKey item3 in nativeList)
		{
			SubRendererData key = _dataMgr.subRendererDataList.get_Item(item3.subRendererIndex);
			dictionary.TryAdd(key, 0);
			dictionary.get_Item(key) += item3.count;
		}
		Dictionary<Shader, int> dictionary2 = new Dictionary<Shader, int>();
		Dictionary<Shader, int> dictionary3 = new Dictionary<Shader, int>();
		foreach (KeyValuePair<SubRendererData, int> item4 in dictionary)
		{
			Material item = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetMat(item4.Key.matIndex).Item2;
			Mesh item2 = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetMesh(item4.Key.meshId).Item2;
			int num = item2.GetSubMesh(item4.Key.subeMeshIndex).indexCount / 3;
			if ((bool)item)
			{
				int value = item4.Value;
				dictionary2.TryAdd(item.shader, 0);
				dictionary3.TryAdd(item.shader, 0);
				dictionary2.get_Item(item.shader) += value;
				dictionary3.get_Item(item.shader) += num * value;
				if (lightIndex != 1)
				{
					instance.AddShader(item.shader, value, num * value);
					instance.AddMaterial(item, value, num * value);
					instance.AddMesh(item2, value, num * value);
				}
			}
		}
		string text = "[Shader Count] IsShadow:" + ((lightIndex == 1) ? "Shadow(仅参与阴影Mesh本身的网格面数统计，和实际CSM有差，仅供参考)" : "Obj") + "\n";
		int num2 = 0;
		foreach (KeyValuePair<Shader, int> item5 in dictionary2)
		{
			text += $"{item5.Key.name} : {item5.Value}  triCount:{dictionary3.get_Item(item5.Key)}\n";
			num2 += dictionary3.get_Item(item5.Key);
		}
		text += $"Total TriCount:{num2}";
	}

	public void HiZDebugDraw()
	{
		_hizDispatchers[curBufferIndex]?.DrawHizDebugAABBs();
	}

	private void InitHizDispatcher(int hizEntityCount)
	{
		_hizDispatchers = new BrgDispatcher_FillHiZ[3];
		_hizVisibleResults = new NativeArray<NativeArray<bool>>(3, Allocator.Persistent);
		for (int i = 0; i < 3; i++)
		{
			_hizDispatchers[i] = new BrgDispatcher_FillHiZ();
			_hizVisibleResults.set_Item(i, NativeTagFactory.CreateArray<bool>(hizEntityCount, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitHizDispatcher));
			_hizDispatchers[i].Initialize(_hizVisibleResults.get_Item(i), hizEntityCount, _dataMgr.instObjSoA.culling, _dataMgr.instObjSoA.meta);
		}
	}

	public JobHandle PerformCulling(IBrgRenderer brgRenderer, CullingId cullingId, BatchID batchID, NativeHashMap<int, BatchMeshID> batchMeshIds, NativeHashMap<int, BatchMaterialID> batchMatIds, BatchCullingOutput cullingOutput, NativeArray<FrustumPlanes.PlanePacket4> planes, NativeArray<int> splitCounts, BrgCullingViewData viewData, bool viewCulling, bool light)
	{
		if (!light && viewData.isMainCamera)
		{
			CaptureMainCameraViewData(viewData);
		}
		BrgCullingViewData viewData2 = (light ? GetMainCameraViewData() : viewData);
		JobHandle visibleObjJobHandle = ScheduleVisibleDataJob(light, viewCulling, cullingId, brgRenderer, planes, splitCounts, viewData2);
		return UpdateVisibleData(cullingId, batchID, batchMeshIds, batchMatIds, visibleObjJobHandle, cullingOutput);
	}

	private JobHandle ScheduleVisibleDataJob(bool light, bool viewCulling, CullingId cullingId, IBrgRenderer brgRenderer, NativeArray<FrustumPlanes.PlanePacket4> planes, NativeArray<int> splitCounts, BrgCullingViewData viewData)
	{
		using (ProfilerHelper.ScheduleVisibleData_ClearData_Marker.Auto())
		{
			int num = (light ? 1 : 0);
			JobHandle jobHandle = default;
			if (ClearByJob)
			{
				jobHandle = _visibleSubRendererData.ClearByJob(light);
			}
			else
			{
				_visibleSubRendererData.Clear(light);
			}
			int num2 = math.max(_instBufferValidCounts, 0);
			float cutOffBrgRate = LoaderConfigs.CutOffBrgRate;
			int num3 = (int)math.ceil((float)num2 * math.clamp(cutOffBrgRate, 0f, 1f));
			if (num3 == 0)
			{
				return jobHandle;
			}
			Vector3 vector = (viewData.hasCameraData ? viewData.cameraPosition : GetMainCameraPosition());
			float lodThresholdScale = GetLodThresholdScale(viewData);
			if (!light)
			{
				float fadeDist = 28f;
				if (EngineFeatureManager.IsEnabled(EngineFeature.BrgStaticFade))
				{
					NativeSlice<float> fadeBufferSlice = brgRenderer.GetFadeBufferSlice();
					if (fadeBufferSlice.Length > 0)
					{
						FadeRateCalcJob jobData = new FadeRateCalcJob
						{
							fadeDist = fadeDist,
							instObjCulling = _dataMgr.instObjSoA.culling,
							cameraPosition = vector,
							instBufferIndices = _instBufferIndicesArr,
							fadableTrsBufferIndices = _visibleSubRendererData.fadableTrsBufferIndices,
							fadeSystemBufferSlice = fadeBufferSlice
						};
						int length = _visibleSubRendererData.fadableTrsBufferIndices.Length;
						jobData.ScheduleBatch(length, GetBatchNum(length)).Complete();
						brgRenderer.MarkFadeBufferDirty();
					}
				}
				brgRenderer.FlushGpuBuffer();
			}
			int length2 = ((!_tileAABBs.IsCreated || _tileAABBs.Length <= 0) ? 1 : _tileAABBs.Length);
			NativeArray<byte> tileVisibility = new NativeArray<byte>(length2, Allocator.TempJob);
			if (TileLevelCull && _tileAABBs.IsCreated && _tileAABBs.Length > 0)
			{
				IJobParallelForExtensions.Schedule(new TilePreCullJob
				{
					tileAABBs = _tileAABBs.AsArray(),
					planes = planes,
					splitCounts = splitCounts,
					light = light,
					tileVisibility = tileVisibility
				}, _tileAABBs.Length, 1).Complete();
			}
			else
			{
				for (int i = 0; i < tileVisibility.Length; i++)
				{
					tileVisibility.set_Item(i, (byte)2);
				}
			}
			VisibleSubRendererCalcJobWrite write = new VisibleSubRendererCalcJobWrite
			{
				visiblePairsWriter = _visibleSubRendererData.allVisibleSubRendererPairs.get_Item(num).AsParallelWriter(),
				allVisibleSubRendererSetWriter = _visibleSubRendererData.allVisibleSubRendererSets.get_Item(num).AsParallelWriter(),
				allVisibleSubRendererListWriter = _visibleSubRendererData.allVisibleSubRendererLists.get_Item(num).AsParallelWriter()
			};
			WithObj visibleSubRenderer = new WithObj
			{
				hizReady = (LoaderConfigs.HizEnable && HizFeature.Enable && _hizVisibleResults.get_Item(0).IsCreated && _hizVisibleResults.get_Item(1).IsCreated && _hizVisibleResults.get_Item(2).IsCreated),
				hizVisibleResult0 = _hizVisibleResults.get_Item(0),
				hizVisibleResult1 = _hizVisibleResults.get_Item(1),
				hizVisibleResult2 = _hizVisibleResults.get_Item(2),
				currentLod = ((_lodResidencyManager != null && _lodResidencyManager.currentLod.IsCreated) ? _lodResidencyManager.currentLod : default(NativeArray<byte>)),
				loadAllLodMode = _loadAllLodMode
			};
			VisibleSubRendererCalcJobRead read = new VisibleSubRendererCalcJobRead
			{
				forceLastLod = LoaderConfigs.ForceUseLastLod,
				maxLodLimit = LoaderConfigs.BrgMaxLodLevel,
				shadowProxy = LoaderConfigs.ShadowProxy,
				maxVisibleDistance = LoaderConfigs.MaxVisibleDistance,
				light = light,
				instObjCulling = _dataMgr.instObjSoA.culling,
				instObjLod = _dataMgr.instObjSoA.lod,
				instObjMeta = _dataMgr.instObjSoA.meta,
				rangeFilterIndexer = _dataMgr.rangeFilterIndexer,
				lodDataList = _dataMgr.lodDataList,
				lodDataIndexer = _dataMgr.lodDataIndexer,
				subRendererDataIndexer = _dataMgr.subRendererDataIndexer,
				lodThresholdScale = lodThresholdScale,
				cameraPosition = vector,
				instBufferIndicesArr = _instBufferIndicesArr,
				ValidInstanceCount = num2,
				planes = planes,
				splitCounts = splitCounts,
				tileVisibility = tileVisibility,
				tileLevelCull = TileLevelCull,
				lodDebugColor = LoaderConfigs.LodDebugColor,
				tiles = _tiles
			};
			if (!light)
			{
				JobHandle inputDeps = new VisibleSubRendererCalcJob<WithObj>
				{
					read = read,
					write = write,
					visibleSubRenderer = visibleSubRenderer,
					suppressedBrgTiles = _hlodJobData.suppressedBrgTiles
				}.ScheduleBatch(num3, GetBatchNum(num3), jobHandle);
				inputDeps = BuildStableVisibleTrsData(num, _visibleSubRendererData.allVisibleSubRendererPairs.get_Item(num), inputDeps);
				if (tileVisibility.IsCreated)
				{
					tileVisibility.Dispose(inputDeps);
				}
				return inputDeps;
			}
			JobHandle inputDeps2 = new VisibleSubRendererCalcJob<WithShadow>
			{
				read = read,
				write = write,
				suppressedBrgTiles = _hlodJobData.suppressedBrgTiles,
				visibleSubRenderer = new WithShadow
				{
					shadowProxy = EngineFeatureManager.IsEnabled(EngineFeature.BrgShadowProxy),
					shadowProxyIndexer = _dataMgr.shadowProxyIndexer
				}
			}.ScheduleBatch(num3, GetBatchNum(num3), jobHandle);
			inputDeps2 = BuildStableVisibleTrsData(num, _visibleSubRendererData.allVisibleSubRendererPairs.get_Item(num), inputDeps2);
			if (tileVisibility.IsCreated)
			{
				tileVisibility.Dispose(inputDeps2);
			}
			return inputDeps2;
		}
	}

	private JobHandle BuildStableVisibleTrsData(int lightIndex, NativeList<VisibleSubRendererPair> visiblePairsList, JobHandle inputDeps)
	{
		VisibleSubRendererData visibleSubRendererData = _visibleSubRendererData;
		NativeList<SubRendererKey> nativeList = visibleSubRendererData.allVisibleSubRendererLists.get_Item(lightIndex);
		JobHandle dependsOn = new StableSortSubRendererKeyListJob
		{
			keys = nativeList
		}.Schedule(inputDeps);
		if (EngineFeatureManager.IsEnabled(EngineFeature.BrgParallelBuild))
		{
			JobHandle dependsOn2 = new BuildKeyToSortedIndexJob
			{
				visiblePairsList = visiblePairsList,
				stableSortedKeys = nativeList,
				keyToSortedIndex = visibleSubRendererData.keyToSortedIndex.get_Item(lightIndex),
				countArr = visibleSubRendererData.countArr.get_Item(lightIndex),
				pairSortedIndexArr = visibleSubRendererData.pairSortedIndexArr.get_Item(lightIndex)
			}.Schedule(dependsOn);
			JobHandle dependsOn3 = new ParallelCountPairsJob
			{
				visiblePairsList = visiblePairsList,
				keyToSortedIndex = visibleSubRendererData.keyToSortedIndex.get_Item(lightIndex),
				countArr = visibleSubRendererData.countArr.get_Item(lightIndex),
				pairSortedIndexArr = visibleSubRendererData.pairSortedIndexArr.get_Item(lightIndex)
			}.Schedule(visiblePairsList, 64, dependsOn2);
			JobHandle dependsOn4 = new BuildKeyListJob
			{
				stableSortedKeys = nativeList,
				countArr = visibleSubRendererData.countArr.get_Item(lightIndex),
				keyList = visibleSubRendererData.allKeyLists.get_Item(lightIndex),
				rangeMap = visibleSubRendererData.allVisibleSubRendererToTrsRanges.get_Item(lightIndex),
				offSetRef = visibleSubRendererData.offSetRef.get_Item(lightIndex),
				writePosArr = visibleSubRendererData.writePosArr.get_Item(lightIndex),
				trsList = visibleSubRendererData.allVisibleTrsIndexLists.get_Item(lightIndex),
				offsetCountMap = visibleSubRendererData.rangeFilterOffsetCount.get_Item(lightIndex)
			}.Schedule(dependsOn3);
			return new DeterministicFillTrsListJob
			{
				visiblePairsList = visiblePairsList,
				pairSortedIndexArr = visibleSubRendererData.pairSortedIndexArr.get_Item(lightIndex),
				writePosArr = visibleSubRendererData.writePosArr.get_Item(lightIndex),
				trsList = visibleSubRendererData.allVisibleTrsIndexLists.get_Item(lightIndex)
			}.Schedule(dependsOn4);
		}
		return new BuildStableVisibleTrsDataJob
		{
			visiblePairsList = visiblePairsList,
			stableSortedKeys = nativeList,
			keyList = visibleSubRendererData.allKeyLists.get_Item(lightIndex),
			rangeMap = visibleSubRendererData.allVisibleSubRendererToTrsRanges.get_Item(lightIndex),
			trsList = visibleSubRendererData.allVisibleTrsIndexLists.get_Item(lightIndex),
			offSetRef = visibleSubRendererData.offSetRef.get_Item(lightIndex),
			keyToSortedIndex = visibleSubRendererData.keyToSortedIndex.get_Item(lightIndex),
			countArr = visibleSubRendererData.countArr.get_Item(lightIndex),
			writePosArr = visibleSubRendererData.writePosArr.get_Item(lightIndex),
			pairSortedIndexArr = visibleSubRendererData.pairSortedIndexArr.get_Item(lightIndex),
			offsetCountMap = visibleSubRendererData.rangeFilterOffsetCount.get_Item(lightIndex)
		}.Schedule(dependsOn);
	}

	private JobHandle UpdateVisibleData(CullingId cullingId, BatchID batchID, NativeHashMap<int, BatchMeshID> batchMeshIds, NativeHashMap<int, BatchMaterialID> batchMatIds, JobHandle visibleObjJobHandle, BatchCullingOutput cullingOutput)
	{
		if (LoaderConfigs.ScanAllInstance)
		{
			visibleObjJobHandle.Complete();
			int index = (cullingId.light ? 1 : 0);
			NativeList<SubRendererKey> allVisibleSubRendererList = _visibleSubRendererData.allVisibleSubRendererLists.get_Item(index);
			if (!cullingId.light && allVisibleSubRendererList.IsCreated && allVisibleSubRendererList.Length > 0)
			{
				NativeList<SubRendererKey> nativeList = FilterForScanMode(allVisibleSubRendererList);
				if (nativeList.IsCreated && nativeList.Length > 0)
				{
					try
					{
						_visibleSubRendererData.allVisibleSubRendererLists.get_Item(index).Clear();
						_visibleSubRendererData.allVisibleSubRendererLists.get_Item(index).AddRange(nativeList.AsArray());
					}
					finally
					{
						nativeList.Dispose();
					}
				}
			}
		}
		using (ProfilerHelper.ConstructVisibleDataMarker.Auto())
		{
			if (LoaderConfigs.BrgVisibleCalcForceComplete)
			{
				visibleObjJobHandle.Complete();
			}
			int num = (cullingId.light ? 1 : 0);
			NativeReference<int> offSetRef = _visibleSubRendererData.offSetRef.get_Item(num);
			NativeReference<IntPtr> drawCmdsRef = _visibleSubRendererData.drawCmdsRef.get_Item(num);
			NativeReference<IntPtr> visibleCountRef = _visibleSubRendererData.visibleCountRef.get_Item(num);
			NativeReference<IntPtr> sortingPositionRef = _visibleSubRendererData.sortingPositionRef.get_Item(num);
			JobHandle cmdInitJobHandle = ScheduleBatchDrawCommandAllocJob(num, offSetRef, drawCmdsRef, visibleCountRef, sortingPositionRef, visibleObjJobHandle);
			JobHandle batchDrawCommandJobHandle = ScheduleBatchDrawCommandJob(batchID, num, batchMeshIds, batchMatIds, drawCmdsRef, visibleCountRef, sortingPositionRef, cmdInitJobHandle);
			return ScheduleFinalJob(cullingId, cullingOutput, drawCmdsRef, visibleCountRef, sortingPositionRef, num, offSetRef, batchDrawCommandJobHandle);
		}
	}

	private JobHandle ScheduleBatchDrawCommandAllocJob(int lightIndex, NativeReference<int> offSetRef, NativeReference<IntPtr> drawCmdsRef, NativeReference<IntPtr> visibleCountRef, NativeReference<IntPtr> sortingPositionRef, JobHandle visibleObjJobHandle)
	{
		return new BatchDrawCommandAllocJob
		{
			keysList = _visibleSubRendererData.allKeyLists.get_Item(lightIndex).AsDeferredJobArray(),
			offsetRef = offSetRef,
			drawCmdsRef = drawCmdsRef,
			visibleCountRef = visibleCountRef,
			sortingPositionRef = sortingPositionRef
		}.Schedule(visibleObjJobHandle);
	}

	private JobHandle ScheduleBatchDrawCommandJob(BatchID batchID, int lightIndex, NativeHashMap<int, BatchMeshID> batchMeshIds, NativeHashMap<int, BatchMaterialID> batchMatIds, NativeReference<IntPtr> drawCmdsRef, NativeReference<IntPtr> visibleCountRef, NativeReference<IntPtr> sortingPositionRef, JobHandle cmdInitJobHandle)
	{
		BatchDrawCommandJobRead read = ((lightIndex != 1 || !EngineFeatureManager.IsEnabled(EngineFeature.BrgShadowProxy)) ? new BatchDrawCommandJobRead
		{
			trsList = _visibleSubRendererData.allVisibleTrsIndexLists.get_Item(lightIndex).AsDeferredJobArray(),
			keysList = _visibleSubRendererData.allKeyLists.get_Item(lightIndex),
			subRendererData = _dataMgr.subRendererDataSoA,
			instBufferIndicesArr = _instBufferIndicesArr,
			instObjTransform = _dataMgr.instObjSoA.transform,
			batchID = batchID,
			batchMatIds = batchMatIds,
			batchMeshIds = batchMeshIds,
			lodDebugColor = LoaderConfigs.LodDebugColor
		} : new BatchDrawCommandJobRead
		{
			trsList = _visibleSubRendererData.allVisibleTrsIndexLists.get_Item(lightIndex).AsDeferredJobArray(),
			keysList = _visibleSubRendererData.allKeyLists.get_Item(lightIndex),
			subRendererData = _dataMgr.shadowProxySoA,
			instBufferIndicesArr = _instBufferIndicesArr,
			instObjTransform = _dataMgr.instObjSoA.transform,
			batchID = batchID,
			batchMatIds = batchMatIds,
			batchMeshIds = batchMeshIds,
			lodDebugColor = false
		});
		BatchDrawCommandJobWrite write = new BatchDrawCommandJobWrite
		{
			drawCmdsRef = drawCmdsRef,
			visibleCountRef = visibleCountRef,
			sortingPositionRef = sortingPositionRef
		};
		JobHandle result;
		if (!LoaderConfigs.BrgOnScreenShaderCounter)
		{
			result = new BatchDrawCommandJob<DebugNone>
			{
				read = read,
				write = write,
				debug = default
			}.Schedule(_visibleSubRendererData.allKeyLists.get_Item(lightIndex), 64, cmdInitJobHandle);
		}
		else
		{
			result = new BatchDrawCommandJob<DebugFull>
			{
				read = read,
				write = write,
				debug = new DebugFull
				{
					batchReplaceMat = LoaderConfigs.BatchReplaceMat
				}
			}.Schedule(_visibleSubRendererData.allKeyLists.get_Item(lightIndex), 64, cmdInitJobHandle);
			if (LoaderConfigs.BrgOnScreenShaderCounter)
			{
				result.Complete();
				if (lightIndex == 0)
				{
					LoaderConfigs.BrgOnScreenShaderCounter = false;
				}
				OnScreenShaderCount(lightIndex);
			}
		}
		return result;
	}

	private JobHandle ScheduleFinalJob(CullingId cullingId, BatchCullingOutput cullingOutput, NativeReference<IntPtr> drawCmdsRef, NativeReference<IntPtr> visibleCountRef, NativeReference<IntPtr> sortingPositionRef, int lightIndex, NativeReference<int> offSetRef, JobHandle batchDrawCommandJobHandle)
	{
		return new BatchCullingOutputJob
		{
			drawCmdsRef = drawCmdsRef,
			visibleCountRef = visibleCountRef,
			sortingPositionRef = sortingPositionRef,
			keysList = _visibleSubRendererData.allKeyLists.get_Item(lightIndex).AsDeferredJobArray(),
			rangeFilterOffsetCount = _visibleSubRendererData.rangeFilterOffsetCount.get_Item(lightIndex),
			offsetRef = offSetRef,
			rangeFilters = _dataMgr.rangeFilterList,
			cullingOutput = cullingOutput
		}.Schedule(batchDrawCommandJobHandle);
	}

	public void Dispose()
	{
		CompleteAllJobs();
		try
		{
			_hlodRuntime?.Dispose();
		}
		catch (Exception)
		{
		}
		_hlodRuntime = null;
		_hlodJobData = default;
		UnityContainerUtils.SafeDispose(ref _lodChangedMeshIds);
		UnityContainerUtils.SafeDispose(ref _lodChangedMatIds);
		UnityContainerUtils.SafeDispose(ref _lodChangedMeshList);
		UnityContainerUtils.SafeDispose(ref _lodChangedMatList);
		UnityContainerUtils.SafeDispose(ref _lodChangedInstIds);
		UnityContainerUtils.SafeDispose(ref _lodChangedInstList);
		UnityContainerUtils.SafeDispose(ref _lodPendingInstIds);
		UnityContainerUtils.SafeDispose(ref _lodPendingInstList);
		UnityContainerUtils.SafeDispose(ref _lodPendingInstScratch);
		UnityContainerUtils.SafeDispose(ref _prevTsCurrentLod);
		_lodResidencyManager?.Dispose();
		_lodResidencyManager = null;
		_mipmapStreamingProcessor?.Dispose();
		_mipmapStreamingProcessor = null;
		UnityContainerUtils.SafeDispose(ref _registeredTileSet);
		UnityContainerUtils.SafeDispose(ref _tileIndicesRangeMap);
		UnityContainerUtils.SafeDispose(ref _allRegisteredIndices);
		UnityContainerUtils.SafeDispose(ref _tsMipmapEntryBuffer);
		UnityContainerUtils.SafeDispose(ref _dirtyTileBaseInfos);
		DisposeLodDebugMaterials();
		DisposeScanMode();
		DisposeRenderers();
		UnityContainerUtils.SafeDispose(ref _allMeshIds);
		UnityContainerUtils.SafeDispose(ref _allMatIds);
		UnityContainerUtils.SafeDispose(ref _allNewMeshIds);
		UnityContainerUtils.SafeDispose(ref _allNewMatIds);
		UnityContainerUtils.SafeDispose(ref _aoiMeshIds);
		UnityContainerUtils.SafeDispose(ref _aoiMatIds);
		UnityContainerUtils.SafeDispose(ref _aoiNewMeshIds);
		UnityContainerUtils.SafeDispose(ref _aoiNewMatIds);
		UnityContainerUtils.SafeDispose(ref _aoiObjIdToTrsIndex);
		UnityContainerUtils.SafeDispose(ref _fadeSystemBuffer);
		if (_instBufferIndicesArr.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _instBufferIndicesArr);
			_instBufferIndicesArr = default;
		}
		_instBufferValidCounts = 0;
		if (_visibleSubRendererData != null)
		{
			_visibleSubRendererData.Dispose();
			_visibleSubRendererData = null;
		}
		DisposeHizSystem();
		DisposeAoiSystem();
		DisposeTileSystem();
		DisposeRuntimeTileMaps();
		_dataMgr.UnloadSceneData();
	}

	private void CompleteAllJobs()
	{
		try
		{
			CompleteAllJobsCore();
		}
		catch (Exception)
		{
		}
	}

	private void CompleteAllJobsCore()
	{
		_lodRefreshJobHandle.Complete();
		_lodRefreshJobHandle = default;
		_promoteLodTargetsJobHandle.Complete();
		_promoteLodTargetsJobHandle = default;
		CompleteTileJobs();
		_combineDependenciesOfPreCollectActiveInstObjs.Complete();
		_combineDependenciesOfPreCollectActiveInstObjs = default;
	}

	private void DisposeRenderers()
	{
		if (_brgRenderer != null)
		{
			try
			{
				Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().RemoveRenderer(_brgRenderer);
				_brgRenderer.Dispose();
			}
			catch (Exception)
			{
			}
			_brgRenderer = null;
		}
		if (_aoiBrgRenderer != null)
		{
			try
			{
				Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().RemoveRenderer(_aoiBrgRenderer);
				_aoiBrgRenderer.Dispose();
			}
			catch (Exception)
			{
			}
			_aoiBrgRenderer = null;
		}
	}

	private void DisposeHizSystem()
	{
		if (_hizDispatchers != null)
		{
			try
			{
				BrgDispatcher_FillHiZ[] hizDispatchers = _hizDispatchers;
				for (int i = 0; i < hizDispatchers.Length; i++)
				{
					hizDispatchers[i]?.Dispose();
				}
			}
			catch (Exception)
			{
			}
			_hizDispatchers = null;
		}
		UnityContainerUtils.SafeDispose(ref _hizVisibleResults);
	}

	private void DisposeAoiSystem()
	{
		if (_aoiBaseDataMap.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _aoiBaseDataMap);
		}
		UnityContainerUtils.SafeDispose(ref _rangeActiveAoiInstObjLod0SubRendererList);
		_rangeActiveAoiInstObjLod0SubRendererList = default;
		UnityContainerUtils.SafeDispose(ref _rangeActiveAoiInstObjLod0SubRendererSet);
		_rangeActiveAoiInstObjLod0SubRendererSet = default;
		UnityContainerUtils.SafeDispose(ref _rangeActiveAoiInstObjLod0SubRendererToTrsIndexMap);
		_rangeActiveAoiInstObjLod0SubRendererToTrsIndexMap = default;
		UnityContainerUtils.SafeDispose(ref _rangeActiveAoiInstObjTrsIndexToSubRendererMap);
		_rangeActiveAoiInstObjTrsIndexToSubRendererMap = default;
		if (_aoiVisibleSubRendererData != null)
		{
			_aoiVisibleSubRendererData.Dispose();
			_aoiVisibleSubRendererData = null;
		}
		_aoiPrototypeSoA.Dispose();
		_aoiSubRendererDataSoA.Dispose();
		_aoiObjSoA.Dispose();
		UnityContainerUtils.SafeDispose(ref _aoiObjs);
		UnityContainerUtils.SafeDispose(ref _filledSlots);
		UnityContainerUtils.SafeDispose(ref _freeSlots);
		UnityContainerUtils.SafeDispose(ref _invisibleObjIds);
		UnityContainerUtils.SafeDispose(ref _aoiRangeFilterUniqList);
	}

	private void DisposeTileSystem()
	{
		UnityContainerUtils.SafeDispose(ref _rangeActiveTilesSets);
		UnityContainerUtils.SafeDispose(ref _rangeActiveTilesLists);
		UnityContainerUtils.SafeDispose(ref _rangeVisibleTilesSets);
		UnityContainerUtils.SafeDispose(ref _rangeVisibleTilesLists);
		UnityContainerUtils.SafeDispose(ref _rangeNewVisibleTilesLists);
		UnityContainerUtils.SafeDispose(ref _rangeNewActiveTilesSets);
		UnityContainerUtils.SafeDispose(ref _rangeNewActiveTilesLists);
		UnityContainerUtils.SafeDispose(ref _rangeOutdatedActiveTilesSets);
		UnityContainerUtils.SafeDispose(ref _rangePreFrameActiveTilesSets);
		UnityContainerUtils.SafeDispose(ref _maxTileCounters);
		UnityContainerUtils.SafeDispose(ref _maxStableCounters);
		UnityContainerUtils.SafeDispose(ref _maxTotalCounters);
		UnityContainerUtils.SafeDispose(ref _planesArr);
		UnityContainerUtils.SafeDispose(ref _cameraPositions);
		UnityContainerUtils.SafeDispose(ref _tileChangeds);
		UnityContainerUtils.SafeDispose(ref _tileDebugChangeds);
		UnityContainerUtils.SafeDispose(ref _tileJobHandles);
		UnityContainerUtils.SafeDispose(ref _tileCacheJobHandles);
		UnityContainerUtils.SafeDispose(ref _anchorTileCenters);
		UnityContainerUtils.SafeDispose(ref _anchorInitialized);
		UnityContainerUtils.SafeDispose(ref _lastCurrentTiles);
		UnityContainerUtils.SafeDispose(ref _anchorSetTimes);
		DisposeTileTempContainers();
	}

	private void DisposeRuntimeTileMaps()
	{
		if (!_runTimeTilesMaps.IsCreated)
		{
			return;
		}
		for (int i = 0; i < _runTimeTilesMaps.Length; i++)
		{
			NativeParallelHashMap<RuntimeTileBaseInfo, RunTimeTile> map = _runTimeTilesMaps.get_Item(i);
			if (!map.IsCreated)
			{
				continue;
			}
			try
			{
				foreach (KeyValue<RuntimeTileBaseInfo, RunTimeTile> item in map)
				{
					item.Value.Dispose();
				}
			}
			catch (Exception)
			{
			}
			UnityContainerUtils.SafeDispose(ref map);
			_runTimeTilesMaps.set_Item(i, default(NativeParallelHashMap<RuntimeTileBaseInfo, RunTimeTile>));
		}
		UnityContainerUtils.SafeDispose(ref _runTimeTilesMaps);
		_runTimeTilesMaps = default;
	}

	public void LogMemory()
	{
		_dataMgr.LogNativeContainerMemoryUsage();
		_visibleSubRendererData.LogNativeContainerMemoryUsage();
		LogSelfMemory();
	}

	private void LogSelfMemory()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[BRG] BrgDispatcher_FillAll NativeContainer memory usage:");
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "_instBufferIndicesArr", _instBufferIndicesArr);
		NativeContainerMemoryLogUtility.AppendNativeParallelHashSet(stringBuilder, "_rangeActiveTilesSets", _rangeActiveTilesSets);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_rangeActiveTilesLists", _rangeActiveTilesLists);
		NativeContainerMemoryLogUtility.AppendNativeParallelHashSet(stringBuilder, "_rangeNewActiveTilesSets", _rangeNewActiveTilesSets);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_rangeNewActiveTilesLists", _rangeNewActiveTilesLists);
		NativeContainerMemoryLogUtility.AppendNativeParallelHashSet(stringBuilder, "_rangeOutdatedActiveTilesSets", _rangeOutdatedActiveTilesSets);
		NativeContainerMemoryLogUtility.AppendNativeParallelHashSet(stringBuilder, "_rangeVisibleTilesSets", _rangeVisibleTilesSets);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_rangeVisibleTilesLists", _rangeVisibleTilesLists);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_rangeNewVisibleTilesLists", _rangeNewVisibleTilesLists);
		NativeContainerMemoryLogUtility.AppendNativeParallelHashSet(stringBuilder, "_rangePreFrameActiveTilesSets", _rangePreFrameActiveTilesSets);
		NativeContainerMemoryLogUtility.AppendNativeParallelHashSet(stringBuilder, "_allMeshIds", _allMeshIds);
		NativeContainerMemoryLogUtility.AppendNativeParallelHashSet(stringBuilder, "_allMatIds", _allMatIds);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_allNewMeshIds", _allNewMeshIds);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_allNewMatIds", _allNewMatIds);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "_planesArr", _planesArr);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_cameraPositions", _cameraPositions);
		NativeContainerMemoryLogUtility.AppendNativeArrayOfParallelHashMaps(stringBuilder, "_runTimeTilesMaps", _runTimeTilesMaps);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "_anchorTileCenters", _anchorTileCenters);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "_anchorInitialized", _anchorInitialized);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "_lastCurrentTiles", _lastCurrentTiles);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "_anchorSetTimes", _anchorSetTimes);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_tiles", _tiles);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_tileBufferStarts", _tileBufferStarts);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_tileFadeEnabled", _tileFadeEnabled);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_dirtyTiles", _dirtyTiles);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_isNewTile", _isNewTile);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_isFadeEnabled", _isFadeEnabled);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_tileAssetPriorities", _tileAssetPriorities);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "_tileCounters", _tileCounters);
		NativeContainerMemoryLogUtility.AppendNativeParallelHashSet(stringBuilder, "_registeredTileSet", _registeredTileSet);
		NativeContainerMemoryLogUtility.AppendNativeParallelMultiHashMap(stringBuilder, "_tileIndicesRangeMap", _tileIndicesRangeMap);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_allRegisteredIndices", _allRegisteredIndices);
		NativeContainerMemoryLogUtility.AppendNativeParallelMultiHashMap(stringBuilder, "_tsMipmapEntryBuffer", _tsMipmapEntryBuffer);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_dirtyTileBaseInfos", _dirtyTileBaseInfos);
		NativeContainerMemoryLogUtility.AppendNativeReference(stringBuilder, "_lastTileChanged", _lastTileChanged);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "_maxTileCounters", _maxTileCounters);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "_maxStableCounters", _maxStableCounters);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "_maxTotalCounters", _maxTotalCounters);
		NativeContainerMemoryLogUtility.AppendNativeReference(stringBuilder, "_tileChangeds", _tileChangeds);
		NativeContainerMemoryLogUtility.AppendNativeReference(stringBuilder, "_tileDebugChangeds", _tileDebugChangeds);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_tileJobHandles", _tileJobHandles);
		NativeContainerMemoryLogUtility.AppendNativeList(stringBuilder, "_tileCacheJobHandles", _tileCacheJobHandles);
	}

	private void RequestLodRefresh(LodRefreshReason reason)
	{
		_pendingLodRefreshReasons |= reason;
	}

	private unsafe void ScheduleLodRefresh(bool preserveChangeTracking = false)
	{
		if (_lodRefreshNeedsPostProcess)
		{
			CompleteLodRefreshAndPromote();
		}
		ProfilerHelper.LodRefreshReasonMask.Value = 0;
		ProfilerHelper.LodRefreshActiveTileCount.Value = 0;
		ProfilerHelper.LodRefreshVisitedInstanceCount.Value = 0;
		ProfilerHelper.LodRefreshChangedInstanceCount.Value = 0;
		ProfilerHelper.LodRefreshTextureStreamingCandidateCount.Value = 0;
		if (_lodResidencyManager == null || !_lodResidencyManager.currentLod.IsCreated || !_dataMgr.instObjSoA.culling.IsCreated)
		{
			return;
		}
		bool flag = _dirtyTiles.IsCreated && _isNewTile.IsCreated && _dirtyTiles.Length > 0;
		bool flag2 = HasOutdatedDirtyReleases();
		BrgCullingViewData mainCameraViewData = GetMainCameraViewData();
		float lodThresholdScale = GetLodThresholdScale(mainCameraViewData);
		bool forceUseLastLod = LoaderConfigs.ForceUseLastLod;
		int brgMaxLodLevel = LoaderConfigs.BrgMaxLodLevel;
		bool flag3 = _hlodRuntime != null && EngineFeatureManager.IsEnabled(EngineFeature.Hlod);
		float3 float5 = GetMainCameraPosition();
		quaternion mainCameraRotation = GetMainCameraRotation();
		bool isAutoTesting = BrgAutoProfiler.IsAutoTesting;
		if (isAutoTesting && !_lodRefreshAutoProfilingWasActive)
		{
			RequestLodRefresh(LodRefreshReason.AutoProfiling);
		}
		_lodRefreshAutoProfilingWasActive = isAutoTesting;
		bool isVisible = DebugToolUI.Instance.IsVisible;
		if (isVisible && !_lodRefreshDebugUiWasVisible)
		{
			RequestLodRefresh(LodRefreshReason.VisibleDebugUI);
		}
		_lodRefreshDebugUiWasVisible = isVisible;
		LodRefreshReason lodRefreshReason = _pendingLodRefreshReasons;
		if (!_lodRefreshThrottleInitialized)
		{
			lodRefreshReason |= LodRefreshReason.ThrottleInitialization;
		}
		if (flag2)
		{
			lodRefreshReason |= LodRefreshReason.DirtyRelease;
		}
		if (_lodRefreshInputSnapshotInitialized)
		{
			if (forceUseLastLod != _lastAppliedForceLastLod || brgMaxLodLevel != _lastAppliedMaxLodLimit || !lodThresholdScale.Equals(_lastAppliedLodThresholdScale))
			{
				lodRefreshReason |= LodRefreshReason.LodConfigurationMutation;
			}
			if (flag3 != _lastAppliedHlodEnabled)
			{
				lodRefreshReason |= LodRefreshReason.HlodMutation;
			}
		}
		bool flag4 = lodRefreshReason != LodRefreshReason.None;
		if (_lodRefreshThrottleInitialized)
		{
			if (math.distance(float5, _lastLodRefreshCamPos) >= LoaderConfigs.LodRefreshTranslationThreshold)
			{
				lodRefreshReason |= LodRefreshReason.CameraTranslation;
			}
			if (AngleBetweenQuaternions(mainCameraRotation, _lastLodRefreshCamRot) >= LoaderConfigs.LodRefreshRotationThreshold)
			{
				lodRefreshReason |= LodRefreshReason.CameraRotation;
			}
		}
		if (flag4)
		{
			_ = _lodRefreshThrottleInitialized;
		}
		if (lodRefreshReason == LodRefreshReason.None)
		{
			if (_lodPendingInstList.Length != 0)
			{
				if (!preserveChangeTracking)
				{
					ClearLodRefreshChangeTracking();
				}
				_lodRefreshJobHandle = default;
				_promoteLodTargetsJobHandle = default;
				PromoteLoadedLodTargetsInline();
				ProfilerHelper.LodRefreshChangedInstanceCount.Value = _lodChangedInstList.Length;
				SyncTextureStreamingResidency();
				PushLodBridgeRequests();
			}
		}
		else if (_rangeActiveTilesLists.Length > 0 || flag2)
		{
			ProfilerHelper.LodRefreshReasonMask.Value = (int)lodRefreshReason;
			ProfilerHelper.LodRefreshActiveTileCount.Value = _rangeActiveTilesLists.Length;
			ProfilerHelper.LodRefreshVisitedInstanceCount.Value = ((_tileCounters.IsCreated && _tileCounters.Length > 0) ? _tileCounters.get_Item(0) : 0);
			if (!preserveChangeTracking)
			{
				ClearLodRefreshChangeTracking();
			}
			if (mainCameraViewData.hasCameraData)
			{
				_cameraFactor = mainCameraViewData.GetCameraFactor(_cameraFactor);
			}
			LodRefreshJob jobData = new LodRefreshJob
			{
				activeTilesList = _rangeActiveTilesLists,
				tileCoordDict = _dataMgr.tileCoordDict,
				tileArr = _dataMgr.tileSoA,
				instObjIndexer = _dataMgr.instObjIndexer,
				instObjCulling = _dataMgr.instObjSoA.culling,
				instObjLod = _dataMgr.instObjSoA.lod,
				lodDataList = _dataMgr.lodDataList,
				lodDataIndexer = _dataMgr.lodDataIndexer,
				subRendererDataList = _dataMgr.subRendererDataSoA,
				subRendererDataIndexer = _dataMgr.subRendererDataIndexer,
				levelPriorityMap = _dataMgr.levelPriorityMap,
				cameraPosition = float5,
				lodThresholdScale = lodThresholdScale,
				forceLastLod = forceUseLastLod,
				maxLodLimit = brgMaxLodLevel,
				currentLod = _lodResidencyManager.currentLod,
				targetLod = _lodResidencyManager.targetLod,
				targetState = _lodResidencyManager.targetState,
				ownedLodMask = _lodResidencyManager.ownedLodMask,
				matBridgePtr = (AssetBridge*)Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().matBridges.GetUnsafePtr(),
				meshBridgePtr = (AssetBridge*)Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().meshBridges.GetUnsafePtr(),
				changedMeshIdsWriter = _lodChangedMeshIds.AsParallelWriter(),
				changedMatIdsWriter = _lodChangedMatIds.AsParallelWriter(),
				changedMeshListWriter = _lodChangedMeshList.AsParallelWriter(),
				changedMatListWriter = _lodChangedMatList.AsParallelWriter(),
				changedInstIdsWriter = _lodChangedInstIds.AsParallelWriter(),
				changedInstListWriter = _lodChangedInstList.AsParallelWriter(),
				pendingPromotionIdsWriter = _lodPendingInstIds.AsParallelWriter(),
				pendingPromotionListWriter = _lodPendingInstList.AsParallelWriter(),
				visibleTilesSet = _rangeVisibleTilesSets
			};
			JobHandle jobHandle = default;
			if (flag2 & flag)
			{
				jobHandle = CreateLodDirtyReleaseJob(releaseAllInstances: false).Schedule();
				_lodRefreshDirtyReleaseNeedsCleanup = true;
			}
			_lodRefreshJobHandle = ((_rangeActiveTilesLists.Length > 0) ? IJobParallelForExtensions.Schedule(jobData, _rangeActiveTilesLists.Length, 1, jobHandle) : jobHandle);
			SchedulePromoteLoadedLodTargetsJob(_lodRefreshJobHandle);
			_lodRefreshNeedsPostProcess = true;
			_pendingLodRefreshReasons = LodRefreshReason.None;
			_lodRefreshInputSnapshotInitialized = true;
			_lastAppliedForceLastLod = forceUseLastLod;
			_lastAppliedMaxLodLimit = brgMaxLodLevel;
			_lastAppliedLodThresholdScale = lodThresholdScale;
			_lastAppliedHlodEnabled = flag3;
			_lastLodRefreshCamPos = float5;
			_lastLodRefreshCamRot = mainCameraRotation;
			_lodRefreshThrottleInitialized = true;
		}
	}

	private void CompleteLodRefreshAndPromote()
	{
		if (_lodResidencyManager != null && _lodResidencyManager.currentLod.IsCreated && _lodRefreshNeedsPostProcess)
		{
			_promoteLodTargetsJobHandle.Complete();
			_lodRefreshJobHandle = default;
			_promoteLodTargetsJobHandle = default;
			if (_lodRefreshDirtyReleaseNeedsCleanup)
			{
				_dirtyTiles.Clear();
				_isNewTile.Clear();
				_isFadeEnabled.Clear();
				_tileAssetPriorities.Clear();
				_dirtyTileBaseInfos.Clear();
				_lodRefreshDirtyReleaseNeedsCleanup = false;
			}
			SwapPendingPromotionScratch();
			ProfilerHelper.LodRefreshChangedInstanceCount.Value = _lodChangedInstList.Length;
			SyncTextureStreamingResidency();
			PushLodBridgeRequests();
			_lodRefreshNeedsPostProcess = false;
		}
	}

	public void ResetOnDemandLodResidencyForSameSceneTeleport()
	{
		if (!_loadAllLodMode && _lodResidencyManager != null && _lodResidencyManager.currentLod.IsCreated && _dataMgr.instObjSoA.lod.IsCreated)
		{
			CompleteLodRefreshAndPromote();
			CompleteAllJobsCore();
			ClearLodRefreshChangeTracking();
			ClearLodPendingPromotionTracking();
			if (_dirtyTiles.IsCreated && _isNewTile.IsCreated)
			{
				JobHandle jobHandle = CreateLodDirtyReleaseJob(releaseAllInstances: true).Schedule();
				JobHandle.ScheduleBatchedJobs();
				jobHandle.Complete();
			}
			SyncTextureStreamingResidency();
			ResetTileHysteresisForTeleport();
			_lodRefreshThrottleInitialized = false;
			_hasMainCameraViewData = false;
			if (!ForceRefreshStreamingStateCore(preserveLodChangeTracking: true, LodRefreshReason.Teleport))
			{
				PushLodBridgeRequests();
			}
		}
	}

	private unsafe LodRefreshDirtyReleaseJob CreateLodDirtyReleaseJob(bool releaseAllInstances)
	{
		return new LodRefreshDirtyReleaseJob
		{
			releaseAllInstances = releaseAllInstances,
			dirtyTiles = _dirtyTiles,
			isNewTile = _isNewTile,
			instObjIndexer = _dataMgr.instObjIndexer,
			instObjLod = _dataMgr.instObjSoA.lod,
			lodDataList = _dataMgr.lodDataList,
			lodDataIndexer = _dataMgr.lodDataIndexer,
			subRendererDataList = _dataMgr.subRendererDataSoA,
			subRendererDataIndexer = _dataMgr.subRendererDataIndexer,
			currentLod = _lodResidencyManager.currentLod,
			targetLod = _lodResidencyManager.targetLod,
			targetState = _lodResidencyManager.targetState,
			ownedLodMask = _lodResidencyManager.ownedLodMask,
			matBridgePtr = (AssetBridge*)Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().matBridges.GetUnsafePtr(),
			meshBridgePtr = (AssetBridge*)Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().meshBridges.GetUnsafePtr(),
			changedMeshIdsWriter = _lodChangedMeshIds.AsParallelWriter(),
			changedMatIdsWriter = _lodChangedMatIds.AsParallelWriter(),
			changedMeshListWriter = _lodChangedMeshList.AsParallelWriter(),
			changedMatListWriter = _lodChangedMatList.AsParallelWriter(),
			changedInstIdsWriter = _lodChangedInstIds.AsParallelWriter(),
			changedInstListWriter = _lodChangedInstList.AsParallelWriter()
		};
	}

	private void ClearLodRefreshChangeTracking()
	{
		_lodChangedMeshIds.Clear();
		_lodChangedMatIds.Clear();
		_lodChangedMeshList.Clear();
		_lodChangedMatList.Clear();
		_lodChangedInstIds.Clear();
		_lodChangedInstList.Clear();
	}

	private void ClearLodPendingPromotionTracking()
	{
		_lodPendingInstIds.Clear();
		_lodPendingInstList.Clear();
		_lodPendingInstScratch.Clear();
	}

	private void PushLodBridgeRequests()
	{
		if (_lodChangedMeshList.Length > 0)
		{
			Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().PushMeshRequestsWithBridge(StreamingType.Static, _lodChangedMeshList);
		}
		if (_lodChangedMatList.Length > 0)
		{
			Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().PushMatRequestsWithBridge(StreamingType.Static, _lodChangedMatList);
		}
	}

	private void ResetTileHysteresisForTeleport()
	{
		if (_anchorInitialized.IsCreated)
		{
			for (int i = 0; i < _anchorInitialized.Length; i++)
			{
				_anchorInitialized.set_Item(i, false);
				_anchorTileCenters.set_Item(i, default(int2));
				_lastCurrentTiles.set_Item(i, default(int2));
				_anchorSetTimes.set_Item(i, 0f);
			}
		}
	}

	private static float AngleBetweenQuaternions(quaternion a, quaternion b)
	{
		float x = math.abs(math.dot(a.value, b.value));
		x = math.min(x, 1f);
		return math.degrees(2f * math.acos(x));
	}

	private void SyncTextureStreamingResidency()
	{
		ProfilerHelper.LodRefreshTextureStreamingCandidateCount.Value = 0;
		if (!EngineFeatureManager.IsEnabled(EngineFeature.BrgTexStreaming) || _mipmapStreamingProcessor == null || !_prevTsCurrentLod.IsCreated)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < _lodChangedInstList.Length; i++)
		{
			int num2 = _lodChangedInstList.get_Item(i);
			if ((uint)num2 < (uint)_prevTsCurrentLod.Length && (uint)num2 < (uint)_lodResidencyManager.currentLod.Length)
			{
				byte b = _prevTsCurrentLod.get_Item(num2);
				byte b2 = _lodResidencyManager.currentLod.get_Item(num2);
				if (b != b2)
				{
					num++;
					_mipmapStreamingProcessor.OnLodResidencyChange(num2, (b == byte.MaxValue) ? (-1) : b, (b2 == byte.MaxValue) ? (-1) : b2);
					_prevTsCurrentLod.set_Item(num2, b2);
				}
			}
		}
		ProfilerHelper.LodRefreshTextureStreamingCandidateCount.Value = num;
	}

	private bool HasOutdatedDirtyReleases()
	{
		if (!_dirtyTiles.IsCreated || !_isNewTile.IsCreated || _dirtyTiles.Length <= 0)
		{
			return false;
		}
		for (int i = 0; i < _dirtyTiles.Length && i < _isNewTile.Length; i++)
		{
			if (!_isNewTile.get_Item(i))
			{
				return true;
			}
		}
		return false;
	}

	private void SchedulePromoteLoadedLodTargetsJob(JobHandle dependency)
	{
		_lodPendingInstScratch.Clear();
		AzurEngine.Streaming.AssetsLoader.AssetsLoader assetsLoader = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get();
		PromoteLodTargetsJob jobData = new PromoteLodTargetsJob
		{
			pendingInstList = _lodPendingInstList,
			currentLod = _lodResidencyManager.currentLod,
			targetLod = _lodResidencyManager.targetLod,
			targetState = _lodResidencyManager.targetState,
			instObjLod = _dataMgr.instObjSoA.lod,
			lodDataList = _dataMgr.lodDataList,
			lodDataIndexer = _dataMgr.lodDataIndexer,
			subRendererDataList = _dataMgr.subRendererDataSoA,
			subRendererDataIndexer = _dataMgr.subRendererDataIndexer,
			meshNativeAssetHandles = assetsLoader.MeshNativeAssetHandles.AsReadOnly(),
			matNativeAssetHandles = assetsLoader.MatNativeAssetHandles.AsReadOnly(),
			changedInstIdsWriter = _lodChangedInstIds.AsParallelWriter(),
			changedInstListWriter = _lodChangedInstList.AsParallelWriter(),
			stillPendingOutput = _lodPendingInstScratch
		};
		_promoteLodTargetsJobHandle = jobData.Schedule(dependency);
		JobHandle.ScheduleBatchedJobs();
	}

	private void PromoteLoadedLodTargetsInline()
	{
		if (_lodResidencyManager == null || !_lodResidencyManager.currentLod.IsCreated)
		{
			return;
		}
		_lodPendingInstScratch.Clear();
		for (int i = 0; i < _lodPendingInstList.Length; i++)
		{
			int value = _lodPendingInstList.get_Item(i);
			if ((uint)value >= (uint)_lodResidencyManager.targetState.Length || _lodResidencyManager.targetState.get_Item(value) != 1)
			{
				continue;
			}
			byte b = _lodResidencyManager.targetLod.get_Item(value);
			if (b == byte.MaxValue)
			{
				continue;
			}
			if (!IsLodAssetsLoaded(value, b))
			{
				_lodPendingInstScratch.Add(in value);
				continue;
			}
			byte b2 = _lodResidencyManager.currentLod.get_Item(value);
			_lodResidencyManager.currentLod.set_Item(value, b);
			_lodResidencyManager.targetLod.set_Item(value, byte.MaxValue);
			_lodResidencyManager.targetState.set_Item(value, (byte)0);
			if (b2 != b && _lodChangedInstIds.IsCreated && _lodChangedInstIds.Add(value))
			{
				_lodChangedInstList.Add(in value);
			}
		}
		SwapPendingPromotionScratch();
	}

	private void SwapPendingPromotionScratch()
	{
		_lodPendingInstIds.Clear();
		_lodPendingInstList.Clear();
		for (int i = 0; i < _lodPendingInstScratch.Length; i++)
		{
			int value = _lodPendingInstScratch.get_Item(i);
			if (_lodPendingInstIds.Add(value))
			{
				_lodPendingInstList.Add(in value);
			}
		}
	}

	private bool IsLodAssetsLoaded(int instArrayIndex, int lodIndex)
	{
		if ((uint)instArrayIndex >= (uint)_dataMgr.instObjSoA.lod.Length)
		{
			return false;
		}
		InstObjLod instObjLod = _dataMgr.instObjSoA.lod.get_Item(instArrayIndex);
		if (lodIndex < 0 || lodIndex >= instObjLod.lodDataCount)
		{
			return false;
		}
		int num = instObjLod.lodDataIdsStartIndex + lodIndex;
		if ((uint)num >= (uint)_dataMgr.lodDataIndexer.Length)
		{
			return false;
		}
		int num2 = _dataMgr.lodDataIndexer.get_Item(num);
		if ((uint)num2 >= (uint)_dataMgr.lodDataList.Length)
		{
			return false;
		}
		LodData lodData = _dataMgr.lodDataList.get_Item(num2);
		AzurEngine.Streaming.AssetsLoader.AssetsLoader assetsLoader = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get();
		for (int i = 0; i < lodData.rendererCount; i++)
		{
			int num3 = (int)lodData.rendererIdsStartIndex + i;
			if ((uint)num3 >= (uint)_dataMgr.subRendererDataIndexer.Length)
			{
				return false;
			}
			int num4 = _dataMgr.subRendererDataIndexer.get_Item(num3);
			if ((uint)num4 >= (uint)_dataMgr.subRendererDataList.Length)
			{
				return false;
			}
			SubRendererData subRendererData = _dataMgr.subRendererDataList.get_Item(num4);
			if (!assetsLoader.IsMeshLoaded(subRendererData.meshId) || !assetsLoader.IsMatLoaded(subRendererData.matIndex))
			{
				return false;
			}
		}
		return true;
	}

	private void UpdateLoadAllLodResidency()
	{
		if (_lodResidencyManager == null || !_lodResidencyManager.currentLod.IsCreated || !_dataMgr.instObjSoA.lod.IsCreated || !_rangeActiveTilesLists.IsCreated || !_dataMgr.instObjIndexer.IsCreated)
		{
			return;
		}
		ReleaseLoadAllResidencyForDirtyTiles();
		for (int i = 0; i < _rangeActiveTilesLists.Length; i++)
		{
			RuntimeTileBaseInfo runtimeTileBaseInfo = _rangeActiveTilesLists.get_Item(i);
			TileBaseInfo key = new TileBaseInfo
			{
				levelId = runtimeTileBaseInfo.levelId,
				xIndex = runtimeTileBaseInfo.xIndex,
				zIndex = runtimeTileBaseInfo.zIndex
			};
			if (!_dataMgr.tileCoordDict.TryGetValue(key, out var item) || (uint)item >= (uint)_dataMgr.tileArr.Length)
			{
				continue;
			}
			Tile tile = _dataMgr.tileArr.get_Item(item);
			int instObjStartIndex = tile.instObjStartIndex;
			int num = instObjStartIndex + tile.instObjCount;
			for (int j = instObjStartIndex; j < num; j++)
			{
				if ((uint)j < (uint)_dataMgr.instObjIndexer.Length)
				{
					int num2 = _dataMgr.instObjIndexer.get_Item(j);
					if ((uint)num2 < (uint)_dataMgr.instObjSoA.lod.Length)
					{
						UpdateSingleLoadAllLodResidency(num2);
					}
				}
			}
		}
	}

	private void ReleaseLoadAllResidencyForDirtyTiles()
	{
		if (!_dirtyTiles.IsCreated || !_isNewTile.IsCreated)
		{
			return;
		}
		int num = math.min(_dirtyTiles.Length, _isNewTile.Length);
		for (int i = 0; i < num; i++)
		{
			if (_isNewTile.get_Item(i))
			{
				continue;
			}
			Tile tile = _dirtyTiles.get_Item(i);
			int instObjStartIndex = tile.instObjStartIndex;
			int num2 = instObjStartIndex + tile.instObjCount;
			for (int j = instObjStartIndex; j < num2; j++)
			{
				if ((uint)j >= (uint)_dataMgr.instObjIndexer.Length)
				{
					continue;
				}
				int num3 = _dataMgr.instObjIndexer.get_Item(j);
				if ((uint)num3 < (uint)_lodResidencyManager.currentLod.Length)
				{
					_lodResidencyManager.currentLod.set_Item(num3, byte.MaxValue);
					if (_lodResidencyManager.targetState.IsCreated && (uint)num3 < (uint)_lodResidencyManager.targetState.Length)
					{
						_lodResidencyManager.targetState.set_Item(num3, (byte)0);
					}
				}
			}
		}
	}

	private void UpdateSingleLoadAllLodResidency(int i)
	{
		InstObjLod instObjLod = _dataMgr.instObjSoA.lod.get_Item(i);
		if (instObjLod.lodDataCount <= 0)
		{
			if (_lodResidencyManager.targetState.IsCreated && (uint)i < (uint)_lodResidencyManager.targetState.Length)
			{
				_lodResidencyManager.targetState.set_Item(i, (byte)3);
			}
			_lodResidencyManager.currentLod.set_Item(i, byte.MaxValue);
			return;
		}
		int num = -1;
		for (int j = 0; j < instObjLod.lodDataCount; j++)
		{
			if (IsLodAssetsLoaded(i, j))
			{
				num = j;
				break;
			}
		}
		_lodResidencyManager.currentLod.set_Item(i, (num >= 0) ? ((byte)num) : byte.MaxValue);
	}

	private void BeforeUpdateTiles()
	{
		NativeParallelHashSet<RuntimeTileBaseInfo> rangePreFrameActiveTilesSets = _rangePreFrameActiveTilesSets;
		NativeParallelHashSet<RuntimeTileBaseInfo> rangeActiveTilesSets = _rangeActiveTilesSets;
		_rangeActiveTilesSets = rangePreFrameActiveTilesSets;
		_rangePreFrameActiveTilesSets = rangeActiveTilesSets;
		_rangeActiveTilesSets.Clear();
		_rangeActiveTilesLists.Clear();
		_rangeVisibleTilesSets.Clear();
		_rangeVisibleTilesLists.Clear();
		_rangeNewVisibleTilesLists.Clear();
		_rangeNewActiveTilesSets.Clear();
		_rangeNewActiveTilesLists.Clear();
		_rangeOutdatedActiveTilesSets.Clear();
	}

	private int2 UpdateAnchorCenterForLevel(int levelIndex, int2 currentTile, float currentTime)
	{
		if (!_anchorInitialized.get_Item(levelIndex))
		{
			_anchorTileCenters.set_Item(levelIndex, currentTile);
			_lastCurrentTiles.set_Item(levelIndex, currentTile);
			_anchorSetTimes.set_Item(levelIndex, currentTime);
			_anchorInitialized.set_Item(levelIndex, true);
			return currentTile;
		}
		int2 int5 = _lastCurrentTiles.get_Item(levelIndex);
		if (currentTile.x != int5.x || currentTile.y != int5.y)
		{
			int2 int6 = math.abs(currentTile - int5);
			bool flag = int6.x <= 1 && int6.y <= 1;
			_anchorTileCenters.set_Item(levelIndex, flag ? int5 : currentTile);
			_lastCurrentTiles.set_Item(levelIndex, currentTile);
			_anchorSetTimes.set_Item(levelIndex, currentTime);
		}
		else if ((_anchorTileCenters.get_Item(levelIndex).x != currentTile.x || _anchorTileCenters.get_Item(levelIndex).y != currentTile.y) && currentTime - _anchorSetTimes.get_Item(levelIndex) > _hysteresisDuration)
		{
			_anchorTileCenters.set_Item(levelIndex, currentTile);
		}
		return _anchorTileCenters.get_Item(levelIndex);
	}

	private static Vector3 ClampTileCameraPosition(Vector3 cameraPosition)
	{
		return new Vector3(Mathf.Clamp(cameraPosition.x, -4000f, 4000f), Mathf.Clamp(cameraPosition.y, -4000f, 4000f), Mathf.Clamp(cameraPosition.z, -4000f, 4000f));
	}

	private void UpdateTileJob(bool isMain = false, bool isChain = false)
	{
		Vector3 vector = ClampTileCameraPosition(_cameraPositions.get_Item(0));
		float time = Time.time;
		NativeArray<int2> anchorTileCenters = new NativeArray<int2>(_dataMgr.levelList.Length, Allocator.TempJob);
		for (int i = 0; i < _dataMgr.levelList.Length; i++)
		{
			int levelTileSize = _dataMgr.levelList.get_Item(i).levelTileSize;
			int x = Mathf.FloorToInt(vector.x / (float)levelTileSize);
			int y = Mathf.FloorToInt(vector.z / (float)levelTileSize);
			int2 currentTile = new int2(x, y);
			anchorTileCenters.set_Item(i, UpdateAnchorCenterForLevel(i, currentTile, time));
		}
		JobHandle jobHandle = default;
		bool flag = false;
		foreach (Vector3 cameraPosition2 in _cameraPositions)
		{
			Vector3 cameraPosition = ClampTileCameraPosition(cameraPosition2);
			TileJob jobData = new TileJob
			{
				brgDisableLevel = LoaderConfigs.BrgDisableLevel,
				brgActiveLevels = _dataMgr.levelStatus,
				viewCulling = LoaderConfigs.SceneViewUseMainCamCulling,
				levelArr = _dataMgr.levelList,
				tileArr = _dataMgr.tileSoA,
				tileCoordDict = _dataMgr.tileCoordDict,
				cameraPosition = cameraPosition,
				anchorTileCenters = anchorTileCenters,
				useHysteresis = _hysteresisEnable,
				visibleTileRange = _visibleTileRange,
				planesArr = _planesArr,
				rangePreFrameActiveTilesSets = _rangePreFrameActiveTilesSets,
				brgHlodRange = _hlodJobData.brgRadius,
				suppressedBrgTiles = _hlodJobData.suppressedBrgTiles,
				forceVisibleBrgTiles = _hlodJobData.forceVisibleBrgTiles,
				suppressEnabled = true,
				activeTilesSetWriter = _rangeActiveTilesSets.AsParallelWriter(),
				activeTilesListWriter = _rangeActiveTilesLists.AsParallelWriter(),
				newActiveTilesSetWriter = _rangeNewActiveTilesSets.AsParallelWriter(),
				newActiveTilesListWriter = _rangeNewActiveTilesLists.AsParallelWriter(),
				visibleTilesSetWriter = _rangeVisibleTilesSets.AsParallelWriter(),
				visibleTilesListWriter = _rangeVisibleTilesLists.AsParallelWriter(),
				newVisibleTilesListWriter = _rangeNewVisibleTilesLists.AsParallelWriter()
			};
			if (isMain)
			{
				jobData.Run(_dataMgr.levelList.Length);
			}
			else if (isChain)
			{
				JobHandle value = IJobParallelForExtensions.Schedule(jobData, _dataMgr.levelList.Length, 1);
				_tileJobHandles.Add(in value);
				jobHandle = (flag ? JobHandle.CombineDependencies(jobHandle, value) : value);
				flag = true;
			}
			else
			{
				IJobParallelForExtensions.Schedule(jobData, _dataMgr.levelList.Length, 1).Complete();
			}
		}
		if (isChain)
		{
			_tileJobHandles.Add(anchorTileCenters.Dispose(jobHandle));
		}
		else
		{
			anchorTileCenters.Dispose();
		}
	}

	private void AfterUpdateTile()
	{
		using (ProfilerHelper.UpdateTile1.Auto())
		{
			_tileChangeds.Value = _rangeNewActiveTilesLists.Length != 0 || _tileDebugChangeds.Value;
			new TileDirtyJob
			{
				_rangeActiveTilesLists = _rangeActiveTilesLists,
				_rangePreFrameActiveTilesSets = _rangePreFrameActiveTilesSets,
				_rangeOutdatedActiveTilesSets = _rangeOutdatedActiveTilesSets,
				_tileChangeds = _tileChangeds
			}.Run();
		}
	}

	private void UpdateTiles()
	{
		using (ProfilerHelper.UpdateTileNew2.Auto())
		{
			BeforeUpdateTiles();
			UpdateTileJob(isMain: true);
			AfterUpdateTile();
		}
	}

	public void FetchActiveTilesInfo()
	{
		ResetGatherProfilerCounters();
		ResetFillBufferProfilerCounters();
		if (_tileChangeds.Value)
		{
			_tileDebugChangeds.Value = false;
			ScheduleGetAllTileActiveInstObjsInfoJobs();
			UniversalRenderPipeline.ForceUpdateAsm();
		}
	}

	private static void ResetGatherProfilerCounters()
	{
		ProfilerHelper.GatherTilesActiveTileCount.Value = 0;
		ProfilerHelper.GatherTilesVisibleTileCount.Value = 0;
		ProfilerHelper.GatherTilesVisitedInstanceCount.Value = 0;
		ProfilerHelper.GatherTilesDirtyTileCount.Value = 0;
		ProfilerHelper.GatherTilesFadeTileCount.Value = 0;
		ProfilerHelper.GatherTilesDirtyInstanceCount.Value = 0;
		ProfilerHelper.GatherTilesMaxInstancesPerTile.Value = 0;
		ProfilerHelper.GatherTilesOver32Instances.Value = 0;
		ProfilerHelper.GatherTilesOver64Instances.Value = 0;
		ProfilerHelper.GatherTilesOver128Instances.Value = 0;
		ProfilerHelper.GatherTilesOver256Instances.Value = 0;
	}

	private static void ResetFillBufferProfilerCounters()
	{
		ProfilerHelper.FillBufferUniqueInstanceCount.Value = 0;
		ProfilerHelper.FillBufferDuplicateInstanceCount.Value = 0;
	}

	private static void PublishFillBufferProfilerCounters(int uniqueInstanceCount)
	{
		ProfilerHelper.FillBufferUniqueInstanceCount.Value = uniqueInstanceCount;
		ProfilerHelper.FillBufferDuplicateInstanceCount.Value = 0;
	}

	private void PublishGatherProfilerCounters(int activeTileCount)
	{
		ProfilerHelper.GatherTilesActiveTileCount.Value = activeTileCount;
		ProfilerHelper.GatherTilesVisibleTileCount.Value = _visibleTileCount.get_Item(0);
		ProfilerHelper.GatherTilesVisitedInstanceCount.Value = _tileCounters.get_Item(0);
		ProfilerHelper.GatherTilesDirtyTileCount.Value = _dirtyTiles.Length;
		ProfilerHelper.GatherTilesFadeTileCount.Value = _tileCounters.get_Item(3);
		ProfilerHelper.GatherTilesDirtyInstanceCount.Value = _tileCounters.get_Item(4);
		ProfilerHelper.GatherTilesMaxInstancesPerTile.Value = _tileCounters.get_Item(5);
		ProfilerHelper.GatherTilesOver32Instances.Value = _tileCounters.get_Item(6);
		ProfilerHelper.GatherTilesOver64Instances.Value = _tileCounters.get_Item(7);
		ProfilerHelper.GatherTilesOver128Instances.Value = _tileCounters.get_Item(8);
		ProfilerHelper.GatherTilesOver256Instances.Value = _tileCounters.get_Item(9);
	}

	private void ScheduleGetAllTileActiveInstObjsInfoJobs()
	{
		using (ProfilerHelper.GetActiveInstObjs.Auto())
		{
			GetAllTileActiveInstObjIntoOneContainerNew(_rangeActiveTilesLists);
		}
	}

	private void SetActiveInstObjectCount()
	{
		activeObjCount = math.max(_instBufferValidCounts, 0);
	}

	public int GetActiveObjCount()
	{
		if (activeObjCount == 0)
		{
			activeObjCount += math.max(_instBufferValidCounts, 0);
		}
		return activeObjCount;
	}

	private int GetBatchNum(int length)
	{
		int jobWorkerCount = JobsUtility.JobWorkerCount;
		int num = length / jobWorkerCount / 4;
		if (num <= 0)
		{
			return 1;
		}
		return num;
	}

	private void UpdateCounters()
	{
		NativeArray<int> maxTileCounters = _maxTileCounters;
		NativeArray<int> maxStableCounters = _maxStableCounters;
		NativeArray<int> maxTotalCounters = _maxTotalCounters;
		int num = 1;
		for (int i = 0; i < maxTileCounters.Length; i++)
		{
			maxTotalCounters.set_Item(i, maxTileCounters.get_Item(i) * num + maxStableCounters.get_Item(i));
		}
	}

	private int MaxObjNum()
	{
		if (UseMaxTileCounter)
		{
			return math.max(_tileCounters.get_Item(0), _maxTotalCounters.get_Item(0));
		}
		return _tileCounters.get_Item(0);
	}

	private int MaxSubNum()
	{
		if (UseMaxTileCounter)
		{
			return math.max(_tileCounters.get_Item(1), _maxTotalCounters.get_Item(1));
		}
		return _tileCounters.get_Item(1);
	}

	private int MaxLod0SubNum()
	{
		if (UseMaxTileCounter)
		{
			return math.max(_tileCounters.get_Item(2), _maxTotalCounters.get_Item(2));
		}
		return _tileCounters.get_Item(2);
	}

	private int CurrentObjNum()
	{
		return _tileCounters.get_Item(0);
	}

	private int CurrentSubNum()
	{
		return _tileCounters.get_Item(1);
	}

	private int CurrentLod0SubNum()
	{
		return _tileCounters.get_Item(2);
	}

	private void InitTileTempContainers(NativeList<RuntimeTileBaseInfo> newActiveTilesList)
	{
		if (!_tiles.IsCreated)
		{
			_tiles = NativeTagFactory.CreateList<Tile>(newActiveTilesList.Length, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_tileBufferStarts = NativeTagFactory.CreateList<int>(newActiveTilesList.Length, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_tileFadeEnabled = NativeTagFactory.CreateList<bool>(newActiveTilesList.Length, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_tileAABBs = NativeTagFactory.CreateList<AABB>(newActiveTilesList.Length, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_visibleTileCount = NativeTagFactory.CreateArray<int>(1, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			int initialCapacity = _rangeNewActiveTilesLists.Length + _rangeOutdatedActiveTilesSets.Count();
			_dirtyTiles = NativeTagFactory.CreateList<Tile>(initialCapacity, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_isNewTile = NativeTagFactory.CreateList<bool>(initialCapacity, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_isFadeEnabled = NativeTagFactory.CreateList<bool>(initialCapacity, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_tileAssetPriorities = NativeTagFactory.CreateList<LoadPriority>(initialCapacity, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_tileCounters = NativeTagFactory.CreateArray<int>(10, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_dirtyTileBaseInfos = NativeTagFactory.CreateList<TileBaseInfo>(initialCapacity, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_registeredTileSet = NativeTagFactory.CreateParallelHashSet<TileBaseInfo>(256, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_tileIndicesRangeMap = NativeTagFactory.CreateParallelMultiHashMap<TileBaseInfo, int2>(256, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_allRegisteredIndices = NativeTagFactory.CreateList<int>(4096, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_tsMipmapEntryBuffer = NativeTagFactory.CreateParallelMultiHashMap<TileBaseInfo, TsMipmapEntry>(10000, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_mipmapStreamingProcessor = new BrgMipmapStreamingProcessor();
			_mipmapStreamingProcessor.Init(_brgRenderer, _dataMgr, _registeredTileSet, _tileIndicesRangeMap, _allRegisteredIndices, _tsMipmapEntryBuffer);
			_lastTileChanged = NativeTagFactory.CreateReference<bool>(Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_InitTileTempContainers);
			_lastTileChanged.Value = false;
		}
		_tiles.Clear();
		_tileBufferStarts.Clear();
		_tileFadeEnabled.Clear();
		_tileAABBs.Clear();
		_dirtyTiles.Clear();
		_dirtyTileBaseInfos.Clear();
		_isNewTile.Clear();
		_isFadeEnabled.Clear();
		_tileAssetPriorities.Clear();
	}

	private void DisposeTileTempContainers()
	{
		UnityContainerUtils.SafeDispose(ref _tiles);
		UnityContainerUtils.SafeDispose(ref _tileBufferStarts);
		UnityContainerUtils.SafeDispose(ref _tileFadeEnabled);
		UnityContainerUtils.SafeDispose(ref _tileAABBs);
		UnityContainerUtils.SafeDispose(ref _visibleTileCount);
		UnityContainerUtils.SafeDispose(ref _dirtyTiles);
		UnityContainerUtils.SafeDispose(ref _isNewTile);
		UnityContainerUtils.SafeDispose(ref _isFadeEnabled);
		UnityContainerUtils.SafeDispose(ref _tileAssetPriorities);
		UnityContainerUtils.SafeDispose(ref _tileCounters);
		UnityContainerUtils.SafeDispose(ref _lastTileChanged);
		UnityContainerUtils.SafeDispose(ref _lodChangedMeshIds);
		UnityContainerUtils.SafeDispose(ref _lodChangedMatIds);
		UnityContainerUtils.SafeDispose(ref _lodChangedMeshList);
		UnityContainerUtils.SafeDispose(ref _lodChangedMatList);
		UnityContainerUtils.SafeDispose(ref _lodChangedInstIds);
		UnityContainerUtils.SafeDispose(ref _lodChangedInstList);
		UnityContainerUtils.SafeDispose(ref _lodPendingInstIds);
		UnityContainerUtils.SafeDispose(ref _lodPendingInstList);
		UnityContainerUtils.SafeDispose(ref _lodPendingInstScratch);
		UnityContainerUtils.SafeDispose(ref _prevTsCurrentLod);
		_lodResidencyManager?.Dispose();
		_lodResidencyManager = null;
		UnityContainerUtils.SafeDispose(ref _dirtyTileBaseInfos);
		UnityContainerUtils.SafeDispose(ref _registeredTileSet);
		UnityContainerUtils.SafeDispose(ref _tileIndicesRangeMap);
		UnityContainerUtils.SafeDispose(ref _allRegisteredIndices);
		UnityContainerUtils.SafeDispose(ref _tsMipmapEntryBuffer);
		_mipmapStreamingProcessor?.Dispose();
		_mipmapStreamingProcessor = null;
	}

	private unsafe JobHandle ScheduleTileAssetJob()
	{
		if (_dirtyTiles.Length <= 0)
		{
			return default;
		}
		int num = MaxSubNum();
		if (_tsMipmapEntryBuffer.Capacity < num)
		{
			UnityContainerUtils.SafeDispose(ref _tsMipmapEntryBuffer);
			_tsMipmapEntryBuffer = NativeTagFactory.CreateParallelMultiHashMap<TileBaseInfo, TsMipmapEntry>(num, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ScheduleTileAssetJob);
			_mipmapStreamingProcessor?.BindMipmapBuffer(_tsMipmapEntryBuffer);
		}
		else
		{
			_tsMipmapEntryBuffer.Clear();
		}
		return IJobParallelForExtensions.Schedule(new NewTilesJob
		{
			onlyLastLod = LoaderConfigs.ForceUseLastLod,
			loadAllLods = _loadAllLodMode,
			tileList = _dirtyTiles,
			isNewTile = _isNewTile,
			isFadeEnabled = _isFadeEnabled,
			tileAssetPriorities = _tileAssetPriorities,
			instObjCulling = _dataMgr.instObjSoA.culling,
			instObjLod = _dataMgr.instObjSoA.lod,
			instObjMeta = _dataMgr.instObjSoA.meta,
			instObjIndexer = _dataMgr.instObjIndexer,
			lodDataList = _dataMgr.lodDataList,
			lodDataIndexer = _dataMgr.lodDataIndexer,
			subRendererDataList = _dataMgr.subRendererDataSoA,
			subRendererDataIndexer = _dataMgr.subRendererDataIndexer,
			shadowProxyList = _dataMgr.shadowProxySoA,
			shadowProxyIndexer = _dataMgr.shadowProxyIndexer,
			matBridgePtr = (AssetBridge*)Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().matBridges.GetUnsafePtr(),
			meshBridgePtr = (AssetBridge*)Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().meshBridges.GetUnsafePtr(),
			allMeshIdsWriter = _allMeshIds.AsParallelWriter(),
			allMatIdsWriter = _allMatIds.AsParallelWriter(),
			allNewMeshIdsWriter = _allNewMeshIds.AsParallelWriter(),
			allNewMatIdsWriter = _allNewMatIds.AsParallelWriter(),
			dirtyTileBaseInfos = _dirtyTileBaseInfos,
			tsMipmapEntryWriter = _tsMipmapEntryBuffer.AsParallelWriter(),
			tsDisabledLevelSet = _dataMgr.tsDisabledLevelSet,
			enableBoundsFilter = _dataMgr.enableBoundsFilter,
			boundsThresholdSq = _dataMgr.boundsThresholdSq
		}, _dirtyTiles.Length, GetBatchNum(_dirtyTiles.Length));
	}

	private void UpdateSubVisibleData()
	{
		int capacity = MaxLod0SubNum();
		VisibleSubRendererData visibleSubRendererData = _visibleSubRendererData;
		visibleSubRendererData.totalInstObjCount = CurrentObjNum();
		visibleSubRendererData.totalSubRendererCount = CurrentSubNum();
		visibleSubRendererData.maxLod0SubRendererCount = CurrentLod0SubNum();
		visibleSubRendererData.AdjustCapacityNew(light: true, capacity, !UseMaxTileCounter || _regenBuffers);
		visibleSubRendererData.AdjustCapacityNew(light: false, capacity, !UseMaxTileCounter || _regenBuffers);
		_visibleSubRendererData = visibleSubRendererData;
	}

	private void GetAllTileActiveInstObjIntoOneContainerNew(NativeList<RuntimeTileBaseInfo> newActiveTilesList)
	{
		InitTileTempContainers(newActiveTilesList);
		new GatherTilesJob
		{
			activeTilesList = newActiveTilesList,
			tileCoordDict = _dataMgr.tileCoordDict,
			tileList = _dataMgr.tileSoA,
			counters = _tileCounters,
			tiles = _tiles,
			tileBufferStarts = _tileBufferStarts,
			tileFadeEnabled = _tileFadeEnabled,
			tileAABBs = _tileAABBs,
			visibleTileCount = _visibleTileCount,
			rangeVisibleTilesSets = _rangeVisibleTilesSets,
			rangeNewActiveTiles = _rangeNewActiveTilesLists,
			rangeOutdatedActiveTilesSets = _rangeOutdatedActiveTilesSets,
			dirtyTiles = _dirtyTiles,
			isNewTile = _isNewTile,
			isFadeEnabled = _isFadeEnabled,
			levelPriorityMap = _dataMgr.levelPriorityMap,
			tileAssetPriorities = _tileAssetPriorities,
			dirtyTileBaseInfos = _dirtyTileBaseInfos
		}.Run();
		PublishGatherProfilerCounters(newActiveTilesList.Length);
		UpdateCounters();
		EnsureInstBufferCapacity(MaxObjNum(), !UseMaxTileCounter || _regenBuffers);
		UpdateSubVisibleData();
		VisibleSubRendererData visibleSubRendererData = _visibleSubRendererData;
		using (ProfilerHelper.AdjustFadable.Auto())
		{
			using (ProfilerHelper.FadeClearMarker.Auto())
			{
				visibleSubRendererData.fadableTrsBufferIndices.Clear();
			}
			int num = _tileCounters.get_Item(0);
			if (visibleSubRendererData.fadableTrsBufferIndices.Capacity < num)
			{
				visibleSubRendererData.fadableTrsBufferIndices.Capacity = num;
			}
		}
		JobHandle job = default;
		if (_tiles.Length > 0)
		{
			job = IJobParallelForExtensions.Schedule(new FadableTrsBufferIndexCollectJob
			{
				tiles = _tiles,
				tileBufferStarts = _tileBufferStarts.AsArray(),
				tileFadeEnabled = _tileFadeEnabled.AsArray(),
				fadableTrsBufferIndicesWriter = visibleSubRendererData.fadableTrsBufferIndices.AsParallelWriter()
			}, _tiles.Length, GetBatchNum(_tiles.Length));
		}
		JobHandle jobHandle = JobHandle.CombineDependencies(ScheduleTileAssetJob(), job);
		JobHandle.ScheduleBatchedJobs();
		jobHandle.Complete();
		using (ProfilerHelper.RequestAssetsAll.Auto())
		{
			Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().PushMeshRequestsWithBridge(StreamingType.Static, _allNewMeshIds);
			Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().PushMatRequestsWithBridge(StreamingType.Static, _allNewMatIds);
		}
		_allNewMeshIds.Clear();
		_allNewMatIds.Clear();
		_allMeshIds.Clear();
		_allMatIds.Clear();
	}

	public void ScheduleTileBufferJobs()
	{
		using (ProfilerHelper.ScheduleTileBufferJobs.Auto())
		{
			bool flag = false;
			if (_tileChangeds.Value)
			{
				_lastTileChanged.Value = true;
				_tileChangeds.Value = false;
				ScheduleTileBufferJobs(complete: false);
				flag = true;
			}
			if (flag && ScheduleRun)
			{
				JobHandle.ScheduleBatchedJobs();
			}
			if (flag && EngineFeatureManager.IsEnabled(EngineFeature.BrgTexStreamingUnreg))
			{
				_mipmapStreamingProcessor?.OnTileSwitch(_rangeActiveTilesLists, _rangeOutdatedActiveTilesSets);
			}
		}
	}

	private void ScheduleTileBufferJobs(bool complete)
	{
		FillBufferIndex jobData = new FillBufferIndex
		{
			tileList = _tiles,
			tileBufferStarts = _tileBufferStarts.AsArray(),
			instObjIndexer = _dataMgr.instObjIndexer,
			instBufferIndices = _instBufferIndicesArr
		};
		JobHandle value = ((_tiles.Length > 0) ? IJobParallelForExtensions.ScheduleByRef(ref jobData, _tiles.Length, GetBatchNum(_tiles.Length)) : default(JobHandle));
		JobHandle value2 = _brgRenderer.RefreshBrgGPUDataNew(_instBufferIndicesArr, CurrentObjNum(), MaxObjNum(), value, _regenBuffers);
		_regenBuffers = false;
		if (complete)
		{
			value.Complete();
			value2.Complete();
			_instBufferValidCounts = CurrentObjNum();
			PublishFillBufferProfilerCounters(_instBufferValidCounts);
		}
		else
		{
			_tileCacheJobHandles.Add(in value2);
			_tileCacheJobHandles.Add(in value);
		}
	}

	public void CompleteTileJobs()
	{
		foreach (JobHandle tileJobHandle in _tileJobHandles)
		{
			tileJobHandle.Complete();
		}
		_tileJobHandles.Clear();
		if (_tileCacheJobHandles.Length <= 0)
		{
			return;
		}
		foreach (JobHandle tileCacheJobHandle in _tileCacheJobHandles)
		{
			tileCacheJobHandle.Complete();
		}
		_tileCacheJobHandles.Clear();
		if (_lastTileChanged.Value)
		{
			_lastTileChanged.Value = false;
			_instBufferValidCounts = CurrentObjNum();
			PublishFillBufferProfilerCounters(_instBufferValidCounts);
		}
		if (LoaderConfigs.OpenPerfPanel)
		{
			SetActiveInstObjectCount();
		}
	}

	public void ForceRefreshStreamingState()
	{
		ForceRefreshStreamingStateCore(preserveLodChangeTracking: false);
	}

	private bool ForceRefreshStreamingStateCore(bool preserveLodChangeTracking, LodRefreshReason reason = LodRefreshReason.ExplicitRequest)
	{
		CompletePendingFrameBeforeTileMutation();
		RequestLodRefresh(reason);
		if (!EngineFeatureManager.IsEnabled(EngineFeature.BrgAndHlodRootUpdate))
		{
			return false;
		}
		if (!TryRebuildCameraPositions())
		{
			return false;
		}
		if (_mainCamera != null)
		{
			GeometryUtility.CalculateFrustumPlanes(_mainCamera, _cameraPlanes);
			if (!_planesArr.IsCreated)
			{
				_planesArr = NativeTagFactory.CreateArray<Plane>(6, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAll_ForceRefreshStreamingState);
			}
			for (int i = 0; i < _cameraPlanes.Length; i++)
			{
				_planesArr.set_Item(i, _cameraPlanes[i]);
			}
		}
		if (_cameraPositions.Length == 0)
		{
			return false;
		}
		bool enabled = EngineFeatureManager.IsEnabled(EngineFeature.Hlod);
		if (_hlodRuntime != null)
		{
			_hlodJobData = _hlodRuntime.PrepareFrame(_mainCamera.transform.position, enabled);
		}
		UpdateTiles();
		if (_hlodRuntime != null)
		{
			_hlodRuntime.CompleteFrame(_mainCamera.transform.position, enabled, anyTileChanged: true, forceRefresh: true);
			_hlodJobData = _hlodRuntime.GetCurrentJobData();
		}
		if (LoaderConfigs.FetchActiveTiles)
		{
			FetchActiveTilesInfo();
		}
		bool result = false;
		if (!_loadAllLodMode)
		{
			ScheduleLodRefresh(preserveLodChangeTracking);
			result = _lodRefreshNeedsPostProcess;
			CompleteLodRefreshAndPromote();
		}
		ScheduleTileBufferJobs();
		return result;
	}

	public NativeList<SubRendererKey> FilterForScanMode(NativeList<SubRendererKey> allVisibleSubRendererList)
	{
		if (!allVisibleSubRendererList.IsCreated || allVisibleSubRendererList.Length == 0)
		{
			return default;
		}
		if (!_scanModeActive)
		{
			InitializeScanMode(allVisibleSubRendererList);
		}
		if (_scanModeActive && _scanSubRendererKeys.IsCreated && _scanSubRendererKeys.Length > 0)
		{
			_currentScanIndex = math.clamp(_currentScanIndex, 0, _scanSubRendererKeys.Length - 1);
			NativeList<SubRendererKey> result = NativeTagFactory.CreateList<SubRendererKey>(1, Allocator.TempJob, NativeTagId.BrgDebug);
			SubRendererKey value = _scanSubRendererKeys.get_Item(_currentScanIndex);
			result.Add(in value);
			LogCurrentSubRendererInfo(value);
			return result;
		}
		return default;
	}

	private void InitializeScanMode(NativeList<SubRendererKey> sourceList)
	{
		DisposeScanData();
		_scanSubRendererKeys = NativeTagFactory.CreateList<SubRendererKey>(sourceList.Length, Allocator.Persistent, NativeTagId.BrgDebug);
		_scanSubRendererKeys.AddRange(sourceList.AsArray());
		_currentScanIndex = 0;
		_scanModeActive = true;
		if (!_logCallbackRegistered)
		{
			Application.logMessageReceived += HandleLog;
			_logCallbackRegistered = true;
		}
	}

	private void LogCurrentSubRendererInfo(SubRendererKey key)
	{
		if (!_dataMgr.subRendererDataList.IsCreated || key.subRendererIndex < 0 || key.subRendererIndex >= _dataMgr.subRendererDataList.Length)
		{
			return;
		}
		SubRendererData subRendererData = _dataMgr.subRendererDataList.get_Item(key.subRendererIndex);
		try
		{
			(bool, Material) mat = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetMat(subRendererData.matIndex);
			if (mat.Item2 != null)
			{
				_ = mat.Item2.name;
			}
		}
		catch (Exception)
		{
		}
	}

	public void AddIndex()
	{
		if (_scanModeActive && _scanSubRendererKeys.IsCreated && _scanSubRendererKeys.Length != 0)
		{
			_currentScanIndex++;
			if (_currentScanIndex >= _scanSubRendererKeys.Length)
			{
				_currentScanIndex = 0;
			}
		}
	}

	public void ResetScanMode()
	{
		DisposeScanMode();
	}

	private void DisposeScanMode()
	{
		DisposeScanData();
		_scanModeActive = false;
		_currentScanIndex = 0;
		if (_logCallbackRegistered)
		{
			Application.logMessageReceived -= HandleLog;
			_logCallbackRegistered = false;
		}
	}

	private void DisposeScanData()
	{
		if (_scanSubRendererKeys.IsCreated)
		{
			_scanSubRendererKeys.Dispose();
			_scanSubRendererKeys = default;
		}
	}

	private void HandleLog(string logString, string stackTrace, LogType type)
	{
	}

	public void RemappingMatsShaders()
	{
		_brgRenderer.RemappingMatsShaders();
	}

	public void RemappingMatsSimpleShader()
	{
		_brgRenderer.RemappingMatsSimpleShader();
	}

	private void InitAoiDispatcher()
	{
		_brgProvider = WorldSceneManager.GetBrgAoiDataProvider();
		NativeTagId nativeTagId = NativeTagId.BrgDispatcher_FillAoi;
		if (_runMode == RunMode.Runtime)
		{
			InitializeAoiProviderData();
			AllocateAoiInstanceStorage(nativeTagId);
			InitializeRangeFilterCaches(nativeTagId);
			_aoiObjIdToTrsIndex = NativeTagFactory.CreateHashMap<int, int>(1000, Allocator.Persistent, nativeTagId);
			_aoiBaseDataMap = NativeTagFactory.CreateParallelMultiHashMap<RangeFilter, AoiBaseData>(128, Allocator.Persistent, nativeTagId);
			_invisibleObjIds = NativeTagFactory.CreateParallelHashSet<int>(1000, Allocator.Persistent, nativeTagId);
			CreateAOIBrgRenderer();
		}
		AllocateAoiAssetTracking(nativeTagId);
	}

	private void InitializeAoiProviderData()
	{
		_aoiRangeFilterList = _brgProvider.RangeFilterList;
		_aoiPrototypes = _brgProvider.AoiPrototypeList;
		_aoiLods = _brgProvider.LodDataList;
		_aoiRenderers = _brgProvider.RendererDataList;
		_aoiSubRendererDatas = _brgProvider.SubRendererDataList;
		CacheAoiSubRendererCapacityHints();
		ConvertAoiPrototypesToSoA();
		ConvertAoiSubRenderersToSoA();
	}

	private void CacheAoiSubRendererCapacityHints()
	{
		_maxAoiSubRendererCountPerObj = 1;
		_maxAoiLod0SubRendererCountPerObj = 1;
		for (int i = 0; i < _aoiPrototypes.Length; i++)
		{
			InstObj instObj = _aoiPrototypes.get_Item(i).instObj;
			_maxAoiSubRendererCountPerObj = math.max(_maxAoiSubRendererCountPerObj, instObj.subRendererCount);
			_maxAoiLod0SubRendererCountPerObj = math.max(_maxAoiLod0SubRendererCountPerObj, instObj.lod0SubRendererCount);
		}
	}

	private void ConvertAoiPrototypesToSoA()
	{
		_aoiPrototypeSoA.Dispose();
		int length = _aoiPrototypes.Length;
		if (length > 0)
		{
			NativeTagId tagId = NativeTagId.BrgDispatcher_FillAoi;
			_aoiPrototypeSoA.Allocate(length, Allocator.Persistent, tagId);
			IJobParallelForExtensions.Schedule(new AoiPrototypeAoSToSoAJob
			{
				src = _aoiPrototypes.AsArray(),
				culling = _aoiPrototypeSoA.culling,
				lod = _aoiPrototypeSoA.lod,
				meta = _aoiPrototypeSoA.meta,
				transform = _aoiPrototypeSoA.transform,
				effect = _aoiPrototypeSoA.effect
			}, length, 64).Complete();
		}
	}

	private void ConvertAoiSubRenderersToSoA()
	{
		_aoiSubRendererDataSoA.Dispose();
		int length = _aoiSubRendererDatas.Length;
		if (length > 0)
		{
			NativeTagId tagId = NativeTagId.BrgDispatcher_FillAoi;
			_aoiSubRendererDataSoA.Allocate(length, Allocator.Persistent, tagId);
			IJobParallelForExtensions.Schedule(new SubRendererDataAoSToSoAJob
			{
				src = _aoiSubRendererDatas.AsArray(),
				meshIds = _aoiSubRendererDataSoA.meshIds,
				matIndices = _aoiSubRendererDataSoA.matIndices,
				subMeshIndices = _aoiSubRendererDataSoA.subMeshIndices,
				negScales = _aoiSubRendererDataSoA.negScales,
				meshMetrics = _aoiSubRendererDataSoA.meshMetrics
			}, length, 64).Complete();
		}
	}

	private void AllocateAoiInstanceStorage(NativeTagId aoiTagId)
	{
		_aoiObjs = NativeTagFactory.CreateList<AoiInstObj>(10000, Allocator.Persistent, aoiTagId);
		_aoiObjSoA.Allocate(10000, Allocator.Persistent, aoiTagId);
		_filledSlots = NativeTagFactory.CreateHashMap<int, int>(10000, Allocator.Persistent, aoiTagId);
		_freeSlots = NativeTagFactory.CreateQueue<int>(Allocator.Persistent, aoiTagId);
	}

	private void InitializeRangeFilterCaches(NativeTagId aoiTagId)
	{
		_rangeActiveAoiInstObjLod0SubRendererList = NativeTagFactory.CreateList<SubRendererKey>(20000, Allocator.Persistent, aoiTagId);
		_rangeActiveAoiInstObjLod0SubRendererSet = NativeTagFactory.CreateParallelHashSet<SubRendererKey>(20000, Allocator.Persistent, aoiTagId);
		_rangeActiveAoiInstObjLod0SubRendererToTrsIndexMap = NativeTagFactory.CreateParallelMultiHashMap<SubRendererKey, int>(20000, Allocator.Persistent, aoiTagId);
		_rangeActiveAoiInstObjTrsIndexToSubRendererMap = NativeTagFactory.CreateParallelMultiHashMap<RuntimeLodKey, SubRendererKey>(20000, Allocator.Persistent, aoiTagId);
		_aoiVisibleSubRendererData = new VisibleSubRendererData(1000);
	}

	private void AllocateAoiAssetTracking(NativeTagId aoiTagId)
	{
		_aoiMeshIds = NativeTagFactory.CreateParallelHashSet<int>(2000, Allocator.Persistent, aoiTagId);
		_aoiMatIds = NativeTagFactory.CreateParallelHashSet<int>(2000, Allocator.Persistent, aoiTagId);
		_aoiNewMeshIds = NativeTagFactory.CreateList<AoiAssetLodInfo>(2000, Allocator.Persistent, aoiTagId);
		_aoiNewMatIds = NativeTagFactory.CreateList<AoiAssetLodInfo>(2000, Allocator.Persistent, aoiTagId);
	}

	private void CreateAOIBrgRenderer()
	{
		_aoiRangeFilterUniqList = NativeTagFactory.CreateList<RangeFilter>(0, Allocator.Persistent, NativeTagId.BrgDispatcher_FillAoi);
		for (int i = 0; i < _aoiRangeFilterList.Length; i++)
		{
			if (!_aoiRangeFilterUniqList.Contains(_aoiRangeFilterList.get_Item(i)))
			{
				_aoiRangeFilterUniqList.Add(_aoiRangeFilterList.get_Item(i));
			}
		}
		int num = 0;
		_aoiBrgRenderer = new BrgRenderer_FillAoi();
		_aoiBrgRenderer.InitAoiBrg(this, num, _aoiGpuUpdateShader);
		_aoiBrgRenderer.CreateAoiBuffer();
		num++;
		_aoiBrgRenderer.SetEnable(_brgAndHlodVisible);
		Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().AddRenderer(_aoiBrgRenderer);
	}

	public int GetAoiObjCount()
	{
		if (_filledSlots.IsCreated && _filledSlots.Count > 0)
		{
			return _filledSlots.Count;
		}
		return 0;
	}

	private static bool ShouldSkipAoiDataInput()
	{
		return !LoaderConfigs.ReceiveAoiData;
	}

	private void FlushAoiAssetRequestsWithBridge()
	{
		if (!_aoiMeshIds.IsCreated)
		{
			return;
		}
		using (ProfilerHelper.RequestAssets.Auto())
		{
			if (_aoiNewMeshIds.Length != 0)
			{
				Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().PushAoiMeshRequestsWithBridge(StreamingType.Aoi, _aoiNewMeshIds);
			}
			if (_aoiNewMatIds.Length != 0)
			{
				Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().PushAoiMatRequestsWithBridge(StreamingType.Aoi, _aoiNewMatIds);
			}
		}
		_aoiMeshIds.Clear();
		_aoiMatIds.Clear();
		_aoiNewMatIds.Clear();
		_aoiNewMeshIds.Clear();
	}

	private bool TryAllocateAoiSlot(int aoiObjId, out int slot)
	{
		slot = -1;
		if (!_filledSlots.IsCreated || !_aoiObjs.IsCreated)
		{
			return false;
		}
		if (_filledSlots.ContainsKey(aoiObjId))
		{
			return false;
		}
		if (_freeSlots.IsCreated && _freeSlots.Count > 0)
		{
			slot = _freeSlots.Dequeue();
		}
		else
		{
			slot = _aoiObjs.Length;
			_aoiObjs.Add(default(AoiInstObj));
			_aoiObjSoA.AddDefault();
		}
		_filledSlots.set_Item(aoiObjId, slot);
		return true;
	}

	private void ReleaseAoiSlot(int aoiObjId, int slot)
	{
		if (_filledSlots.IsCreated)
		{
			_filledSlots.Remove(aoiObjId);
		}
		if (_freeSlots.IsCreated)
		{
			_freeSlots.Enqueue(slot);
		}
	}

	public void AddAoiObj(int aoiObjId, Matrix4x4 trs)
	{
		if (!ShouldSkipAoiDataInput())
		{
			_aoiBaseDataMap.Clear();
			AddAoi(aoiObjId, trs);
			FlushAoiAssetRequestsWithBridge();
			AddData();
		}
	}

	public void TestAll()
	{
		_aoiBaseDataMap.Clear();
		for (int i = 0; i < _aoiPrototypes.Length; i++)
		{
			TestAddAoi(i, trsG);
		}
		FlushAoiAssetRequestsWithBridge();
		AddData();
	}

	public void RemoveAll()
	{
		for (int i = 0; i < _aoiPrototypes.Length; i++)
		{
			TestRemoveAoi(i);
		}
		FlushAoiAssetRequestsWithBridge();
	}

	private static int GetTestAoiObjId(int prototypeIndex)
	{
		return 1000000000 + prototypeIndex;
	}

	private void TestAddAoi(int prototypeIndex, Matrix4x4 trs)
	{
		if (prototypeIndex >= 0 && prototypeIndex < _aoiPrototypes.Length)
		{
			int testAoiObjId = GetTestAoiObjId(prototypeIndex);
			AoiPrototype aoiPrototype = _aoiPrototypes.get_Item(prototypeIndex);
			AABB aabb = aoiPrototype.instObj.aabb;
			AABB aabb2 = AABB.Transform(trs, aabb);
			AoiInstObj value = new AoiInstObj
			{
				aoiObjId = testAoiObjId,
				aoiPrototypeId = prototypeIndex,
				trs = new PackedMatrix(trs),
				inverseTrs = new PackedMatrix(trs.inverse),
				position = trs.GetPosition(),
				aabb = aabb2
			};
			if (TryAllocateAoiSlot(testAoiObjId, out var slot))
			{
				_aoiObjs.set_Item(slot, value);
				int rangeFilterIndex = aoiPrototype.instObj.rangeFilterIndex;
				RangeFilter key = _aoiRangeFilterList.get_Item(rangeFilterIndex);
				AoiBaseData item = new AoiBaseData
				{
					slot = slot,
					aoiPrototype = aoiPrototype,
					trs = value.trs,
					inverseTrs = value.inverseTrs
				};
				_aoiBaseDataMap.Add(key, item);
				_aoiObjIdToTrsIndex.set_Item(testAoiObjId, slot);
				AoiAssetsIO(aoiPrototype, release: false);
			}
		}
	}

	private void TestRemoveAoi(int prototypeIndex)
	{
		if (prototypeIndex >= 0 && prototypeIndex < _aoiPrototypes.Length)
		{
			int testAoiObjId = GetTestAoiObjId(prototypeIndex);
			if (_aoiObjIdToTrsIndex.ContainsKey(testAoiObjId))
			{
				int num = _aoiObjIdToTrsIndex.get_Item(testAoiObjId);
				AoiInstObj aoiInstObj = _aoiObjs.get_Item(num);
				AoiPrototype aoiPrototype = _aoiPrototypes.get_Item(aoiInstObj.aoiPrototypeId);
				AoiAssetsIO(aoiPrototype, release: true);
				ReleaseAoiSlot(testAoiObjId, num);
				_aoiObjIdToTrsIndex.Remove(testAoiObjId);
				AoiInstObj value = new AoiInstObj
				{
					aoiObjId = -1
				};
				_aoiObjs.set_Item(num, value);
			}
		}
	}

	public void AddAoiObjs(NativeArray<int> aoiObjIds, NativeArray<Matrix4x4> trses)
	{
		if (!ShouldSkipAoiDataInput())
		{
			_aoiBaseDataMap.Clear();
			for (int i = 0; i < aoiObjIds.Length; i++)
			{
				AddAoi(aoiObjIds.get_Item(i), trses.get_Item(i));
			}
			FlushAoiAssetRequestsWithBridge();
			AddData();
		}
	}

	private void AddAoi(int aoiObjId, Matrix4x4 trs)
	{
		if (aoiObjId < 0)
		{
			return;
		}
		int indexByAOIObjId = _brgProvider.GetIndexByAOIObjId(aoiObjId);
		if (indexByAOIObjId >= 0)
		{
			AoiPrototype aoiPrototype = _aoiPrototypes.get_Item(indexByAOIObjId);
			AABB aabb = aoiPrototype.instObj.aabb;
			AABB aabb2 = AABB.Transform(trs, aabb);
			AoiInstObj obj = new AoiInstObj
			{
				aoiObjId = aoiObjId,
				aoiPrototypeId = indexByAOIObjId,
				trs = new PackedMatrix(trs),
				inverseTrs = new PackedMatrix(trs.inverse),
				position = trs.GetPosition(),
				aabb = aabb2
			};
			if (TryAllocateAoiSlot(aoiObjId, out var slot))
			{
				_aoiObjs.set_Item(slot, obj);
				_aoiObjSoA.Set(slot, in obj);
				int rangeFilterIndex = aoiPrototype.instObj.rangeFilterIndex;
				RangeFilter key = _aoiRangeFilterList.get_Item(rangeFilterIndex);
				AoiBaseData item = new AoiBaseData
				{
					slot = slot,
					aoiPrototype = aoiPrototype,
					trs = obj.trs,
					inverseTrs = obj.inverseTrs
				};
				_aoiBaseDataMap.Add(key, item);
				_aoiObjIdToTrsIndex.set_Item(aoiObjId, slot);
				AoiAssetsIO(aoiPrototype, release: false);
			}
		}
	}

	private void AoiAssetsIO(AoiPrototype aoiPrototype, bool release)
	{
		NativeArray<AssetBridge> aoiMatBridges = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().aoiMatBridges;
		NativeArray<AssetBridge> aoiMeshBridges = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().aoiMeshBridges;
		for (int i = aoiPrototype.instObj.lodDataIdsStartIndex; i < aoiPrototype.instObj.lodDataIdsStartIndex + aoiPrototype.instObj.lodDataCount; i++)
		{
			LodData lodData = _aoiLods.get_Item(i);
			for (int j = 0; j < lodData.rendererCount; j++)
			{
				long num = lodData.rendererIdsStartIndex + j;
				RendererData rendererData = _aoiRenderers.get_Item((int)num);
				for (int k = (int)rendererData.subRendererIdsStartIndex; k < (int)(rendererData.subRendererIdsStartIndex + rendererData.subRendererCount); k++)
				{
					SubRendererData subRendererData = _aoiSubRendererDatas.get_Item(k);
					AssetBridge value = aoiMatBridges.get_Item(subRendererData.matIndex);
					if (release)
					{
						value.requestCount--;
					}
					else
					{
						value.requestCount++;
					}
					aoiMatBridges.set_Item(subRendererData.matIndex, value);
					AssetBridge value2 = aoiMeshBridges.get_Item(subRendererData.meshId);
					if (release)
					{
						value2.requestCount--;
					}
					else
					{
						value2.requestCount++;
					}
					aoiMeshBridges.set_Item(subRendererData.meshId, value2);
					int num2 = i - aoiPrototype.instObj.lodDataIdsStartIndex;
					AoiAssetLodInfo value3 = new AoiAssetLodInfo
					{
						assetId = subRendererData.meshId,
						lod0 = (num2 == 0),
						aoiLod = num2
					};
					if (_aoiMeshIds.Add(value3.assetId))
					{
						_aoiNewMeshIds.Add(in value3);
					}
					AoiAssetLodInfo value4 = new AoiAssetLodInfo
					{
						assetId = subRendererData.matIndex,
						lod0 = (num2 == 0),
						aoiLod = num2
					};
					if (_aoiMatIds.Add(value4.assetId))
					{
						_aoiNewMatIds.Add(in value4);
					}
				}
			}
		}
	}

	private void AddData()
	{
		for (int i = 0; i < _aoiRangeFilterUniqList.Length; i++)
		{
			RangeFilter key = _aoiRangeFilterUniqList.get_Item(i);
			if (_aoiBaseDataMap.TryGetFirstValue(key, out var item, out var it))
			{
				do
				{
					_aoiBrgRenderer.AddAoiObjNoUpdateData(item.slot, item.aoiPrototype, item.trs, item.inverseTrs, default);
				}
				while (_aoiBaseDataMap.TryGetNextValue(out item, ref it));
			}
			_aoiBrgRenderer.Update();
		}
	}

	public bool CheckNEnableFractureMats(int aoiObjId)
	{
		if (ShouldSkipAoiDataInput())
		{
			return false;
		}
		if (aoiObjId < 0)
		{
			return false;
		}
		int indexByAOIObjId = _brgProvider.GetIndexByAOIObjId(aoiObjId);
		if (indexByAOIObjId < 0)
		{
			return false;
		}
		AoiPrototype aoiPrototype = _aoiPrototypes.get_Item(indexByAOIObjId);
		bool flag = false;
		int num = 0;
		int index = aoiPrototype.instObj.lodDataIdsStartIndex + num;
		LodData lodData = _aoiLods.get_Item(index);
		for (uint num2 = 0u; num2 < lodData.rendererCount; num2++)
		{
			uint index2 = lodData.rendererIdsStartIndex + num2;
			RendererData rendererData = _aoiRenderers.get_Item((int)index2);
			for (uint num3 = 0u; num3 < rendererData.subRendererCount; num3++)
			{
				uint index3 = rendererData.subRendererIdsStartIndex + num3;
				SubRendererData subRendererData = _aoiSubRendererDatas.get_Item((int)index3);
				int matIndex = subRendererData.matIndex;
				int meshId = subRendererData.meshId;
				flag = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().EnableMatFracture(matIndex, enable: true);
				bool item = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetAoiMesh(meshId).Item1;
				flag &= item;
				if (!flag)
				{
					return false;
				}
			}
		}
		return flag;
	}

	public bool CheckAoiObjAssetsReady(int aoiObjId)
	{
		if (ShouldSkipAoiDataInput())
		{
			return false;
		}
		if (aoiObjId < 0)
		{
			return false;
		}
		int indexByAOIObjId = _brgProvider.GetIndexByAOIObjId(aoiObjId);
		if (indexByAOIObjId < 0)
		{
			return false;
		}
		AoiPrototype aoiPrototype = _aoiPrototypes.get_Item(indexByAOIObjId);
		bool flag = true;
		int num = 0;
		int index = aoiPrototype.instObj.lodDataIdsStartIndex + num;
		LodData lodData = _aoiLods.get_Item(index);
		for (uint num2 = 0u; num2 < lodData.rendererCount; num2++)
		{
			uint index2 = lodData.rendererIdsStartIndex + num2;
			RendererData rendererData = _aoiRenderers.get_Item((int)index2);
			for (uint num3 = 0u; num3 < rendererData.subRendererCount; num3++)
			{
				uint index3 = rendererData.subRendererIdsStartIndex + num3;
				SubRendererData subRendererData = _aoiSubRendererDatas.get_Item((int)index3);
				int matIndex = subRendererData.matIndex;
				int meshId = subRendererData.meshId;
				bool item = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetAoiMat(matIndex).Item1;
				bool item2 = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetAoiMesh(meshId).Item1;
				flag = item & item2;
				if (!flag)
				{
					return false;
				}
			}
		}
		return flag;
	}

	public void GetAoiObjMat(int aoiObjId, int lodIndex, List<Material> outMats)
	{
		if (outMats == null || !_aoiObjIdToTrsIndex.ContainsKey(aoiObjId))
		{
			return;
		}
		int index = _aoiObjIdToTrsIndex.get_Item(aoiObjId);
		AoiInstObj aoiInstObj = _aoiObjs.get_Item(index);
		AoiPrototype aoiPrototype = _aoiPrototypes.get_Item(aoiInstObj.aoiPrototypeId);
		LodData lodData = _aoiLods.get_Item(aoiPrototype.instObj.lodDataIdsStartIndex + lodIndex);
		for (int i = 0; i < lodData.rendererCount; i++)
		{
			long num = lodData.rendererIdsStartIndex + i;
			RendererData rendererData = _aoiRenderers.get_Item((int)num);
			for (int j = (int)rendererData.subRendererIdsStartIndex; j < (int)(rendererData.subRendererIdsStartIndex + rendererData.subRendererCount); j++)
			{
				int matIndex = _aoiSubRendererDatas.get_Item(j).matIndex;
				outMats.Add(Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetAoiMat(matIndex).Item2);
			}
		}
	}

	public void UpdateAoiDatas()
	{
		EnsureAoiActiveDataCapacity();
		using (UpdateAoiDatasMaker.Auto())
		{
			_rangeActiveAoiInstObjLod0SubRendererList.Clear();
			_rangeActiveAoiInstObjLod0SubRendererSet.Clear();
			_rangeActiveAoiInstObjLod0SubRendererToTrsIndexMap.Clear();
			_rangeActiveAoiInstObjTrsIndexToSubRendererMap.Clear();
		}
		using (UpdateAoiDatasMaker1.Auto())
		{
			ActiveAoiInstObjsCalc jobData = new ActiveAoiInstObjsCalc
			{
				aoiObjIds = _aoiObjSoA.aoiObjIds,
				aoiPrototypeIds = _aoiObjSoA.aoiPrototypeIds,
				aoiRangeFilterUniqList = _aoiRangeFilterUniqList,
				aoiPrototypeLod = _aoiPrototypeSoA.lod,
				aoiPrototypeMeta = _aoiPrototypeSoA.meta,
				aoiLods = _aoiLods,
				aoiRenderers = _aoiRenderers,
				aoiObjIdToTrsIndex = _aoiObjIdToTrsIndex,
				activeLod0SubRendererListWriter = _rangeActiveAoiInstObjLod0SubRendererList.AsParallelWriter(),
				activeLod0SubRendererSetWriter = _rangeActiveAoiInstObjLod0SubRendererSet.AsParallelWriter(),
				activeLod0SubRendererToTrsIndexMapWriter = _rangeActiveAoiInstObjLod0SubRendererToTrsIndexMap.AsParallelWriter(),
				activeTrsIndexToSubRendererMapWriter = _rangeActiveAoiInstObjTrsIndexToSubRendererMap.AsParallelWriter()
			};
			if (_aoiObjSoA.Length < 24)
			{
				jobData.Run(_aoiObjSoA.Length);
			}
			else
			{
				IJobParallelForExtensions.Schedule(jobData, _aoiObjSoA.Length, 8).Complete();
			}
		}
	}

	public void StartFracture(int aoiObjId, float explodeTime, float translationalEnergy, float rotationalEnergy, float massInfluence, float shrinkSpeed, float4 explosionCenter, float4 extraVelocity, float4 acceleration)
	{
		if (!ShouldSkipAoiDataInput() && GetAoiFilterIndex(aoiObjId, out var rangeFilterIndex))
		{
			_aoiRangeFilterList.get_Item(rangeFilterIndex);
			if (_aoiObjIdToTrsIndex.ContainsKey(aoiObjId))
			{
				int slot = _aoiObjIdToTrsIndex.get_Item(aoiObjId);
				_aoiBrgRenderer.StartFracture(slot, explodeTime, translationalEnergy, rotationalEnergy, massInfluence, shrinkSpeed, explosionCenter, extraVelocity, acceleration);
			}
		}
	}

	private bool GetAoiFilterIndex(int aoiObjId, out int rangeFilterIndex)
	{
		if (aoiObjId < 0)
		{
			rangeFilterIndex = 0;
			return false;
		}
		int indexByAOIObjId = _brgProvider.GetIndexByAOIObjId(aoiObjId);
		if (indexByAOIObjId < 0)
		{
			rangeFilterIndex = 0;
			return false;
		}
		rangeFilterIndex = _aoiPrototypes.get_Item(indexByAOIObjId).instObj.rangeFilterIndex;
		if (rangeFilterIndex < 0)
		{
			return false;
		}
		return true;
	}

	public void UpdateAoiObj(int aoiObjId, float progress)
	{
		if (!ShouldSkipAoiDataInput() && GetAoiFilterIndex(aoiObjId, out var rangeFilterIndex))
		{
			_aoiRangeFilterList.get_Item(rangeFilterIndex);
			if (_aoiObjIdToTrsIndex.ContainsKey(aoiObjId))
			{
				int slot = _aoiObjIdToTrsIndex.get_Item(aoiObjId);
				_aoiBrgRenderer.UpdateAoiObj(slot, progress);
			}
		}
	}

	public void UpdateAoiPos(int aoiObjId, Matrix4x4 trs, float4 rimLightColor, float rimLightStrength, float fresnelPow)
	{
		if (!ShouldSkipAoiDataInput() && GetAoiFilterIndex(aoiObjId, out var rangeFilterIndex))
		{
			PackedMatrix trs2 = new PackedMatrix(trs);
			PackedMatrix trsInverse = new PackedMatrix(trs.inverse);
			_aoiRangeFilterList.get_Item(rangeFilterIndex);
			if (_aoiObjIdToTrsIndex.ContainsKey(aoiObjId))
			{
				int slot = _aoiObjIdToTrsIndex.get_Item(aoiObjId);
				_aoiBrgRenderer.UpdateAoiPos(slot, trs2, trsInverse, rimLightColor, rimLightStrength, fresnelPow);
			}
		}
	}

	public void BatchUpdateAoiPos(NativeArray<int> aoiObjIds, NativeArray<Matrix4x4> aoiMatrices)
	{
		if (ShouldSkipAoiDataInput())
		{
			return;
		}
		for (int i = 0; i < aoiObjIds.Length; i++)
		{
			int aoiObjId = aoiObjIds.get_Item(i);
			Matrix4x4 trs = aoiMatrices.get_Item(i);
			UpdateAoiPos(aoiObjId, trs);
		}
		foreach (RangeFilter aoiRangeFilter in _aoiRangeFilterList)
		{
			_ = aoiRangeFilter;
			_aoiBrgRenderer.UpdateBuffer();
		}
	}

	public void UpdateAoiPos(int aoiObjId, Matrix4x4 trs)
	{
		if (!ShouldSkipAoiDataInput())
		{
			UpdateAoiMatrix(aoiObjId, trs);
			_aoiBrgRenderer.UpdateBuffer();
		}
	}

	private RangeFilter UpdateAoiMatrix(int aoiObjId, Matrix4x4 trs)
	{
		if (aoiObjId < 0)
		{
			return default;
		}
		int indexByAOIObjId = _brgProvider.GetIndexByAOIObjId(aoiObjId);
		if (indexByAOIObjId < 0)
		{
			return default;
		}
		AoiPrototype aoiPrototype = _aoiPrototypes.get_Item(indexByAOIObjId);
		int rangeFilterIndex = aoiPrototype.instObj.rangeFilterIndex;
		if (rangeFilterIndex < 0)
		{
			return default;
		}
		RangeFilter result = _aoiRangeFilterList.get_Item(rangeFilterIndex);
		PackedMatrix trs2 = new PackedMatrix(trs);
		PackedMatrix packedMatrix = new PackedMatrix(trs.inverse);
		if (_aoiObjIdToTrsIndex.ContainsKey(aoiObjId))
		{
			int num = _aoiObjIdToTrsIndex.get_Item(aoiObjId);
			AABB aabb = aoiPrototype.instObj.aabb;
			AABB aabb2 = AABB.Transform(trs, aabb);
			AoiInstObj obj = new AoiInstObj
			{
				aoiObjId = aoiObjId,
				aoiPrototypeId = indexByAOIObjId,
				trs = trs2,
				inverseTrs = packedMatrix,
				position = trs.GetPosition(),
				aabb = aabb2
			};
			_aoiObjs.set_Item(num, obj);
			_aoiObjSoA.Set(num, in obj);
			_aoiBrgRenderer.UpdateAoiPos(num, trs2, packedMatrix);
			return result;
		}
		return default;
	}

	public void SetAoiVisible(int aoiObjId, bool visible)
	{
		if (!ShouldSkipAoiDataInput())
		{
			if (visible)
			{
				_invisibleObjIds.Remove(aoiObjId);
			}
			else
			{
				_invisibleObjIds.Add(aoiObjId);
			}
		}
	}

	public void SetAoiVisible(NativeArray<int> aoiObjIds, bool visible)
	{
		if (!ShouldSkipAoiDataInput())
		{
			if (visible)
			{
				new ApplyRemovalsJob
				{
					ToRemove = aoiObjIds,
					Invisible = _invisibleObjIds
				}.Schedule().Complete();
			}
			else
			{
				_invisibleObjIds.EnsureCapacity(_invisibleObjIds.Count() + aoiObjIds.Length);
				IJobParallelForExtensions.Schedule(new AddInvisibleJob
				{
					AoiObjIds = aoiObjIds,
					Invisible = _invisibleObjIds.AsParallelWriter()
				}, aoiObjIds.Length, 128).Complete();
			}
		}
	}

	public void RemoveAoiObj(int aoiObjId)
	{
		if (!ShouldSkipAoiDataInput())
		{
			RemoveAoi(aoiObjId);
			FlushAoiAssetRequestsWithBridge();
		}
	}

	public void RemoveAoiObjs(NativeArray<int> aoiObjIds)
	{
		if (!ShouldSkipAoiDataInput())
		{
			for (int i = 0; i < aoiObjIds.Length; i++)
			{
				int aoiObjId = aoiObjIds.get_Item(i);
				RemoveAoi(aoiObjId);
			}
			FlushAoiAssetRequestsWithBridge();
		}
	}

	private void RemoveAoi(int aoiObjId)
	{
		if (!GetAoiFilterIndex(aoiObjId, out var rangeFilterIndex))
		{
			return;
		}
		_aoiRangeFilterList.get_Item(rangeFilterIndex);
		if (_aoiObjIdToTrsIndex.ContainsKey(aoiObjId))
		{
			int num = _aoiObjIdToTrsIndex.get_Item(aoiObjId);
			AoiInstObj aoiInstObj = _aoiObjs.get_Item(num);
			AoiPrototype aoiPrototype = _aoiPrototypes.get_Item(aoiInstObj.aoiPrototypeId);
			AoiAssetsIO(aoiPrototype, release: true);
			_aoiBrgRenderer.RemoveAoiObj(num);
			if (_invisibleObjIds.IsCreated)
			{
				_invisibleObjIds.Remove(aoiObjId);
			}
			ReleaseAoiSlot(aoiObjId, num);
			_aoiObjIdToTrsIndex.Remove(aoiObjId);
			AoiInstObj value = new AoiInstObj
			{
				aoiObjId = -1
			};
			_aoiObjs.set_Item(num, value);
			_aoiObjSoA.SetInactive(num);
		}
	}

	public bool AoiDataNotEmpty()
	{
		if (_aoiObjs.IsCreated && _aoiObjs.Length > 0)
		{
			return true;
		}
		return false;
	}

	public JobHandle UpdateAoiObjVisibleDatas(NativeArray<FrustumPlanes.PlanePacket4> planes, NativeArray<int> splitCounts, BrgCullingViewData viewData, BatchID batchID, NativeHashMap<int, BatchMeshID> batchMeshIds, NativeHashMap<int, BatchMaterialID> batchMatIds, bool viewCulling, BatchCullingOutput cullingOutput, bool light)
	{
		EnsureAoiVisibleDataCapacity(light);
		ClearVisibleData(light);
		int lightIndex = (light ? 1 : 0);
		JobHandle dependency = ScheduleVisibleAoiInstObjCalc(lightIndex, light, planes, splitCounts, viewData, viewCulling);
		NativeList<SubRendererKey> visibleKeysList = GetVisibleKeysList(lightIndex);
		JobHandle dependency2 = ScheduleVisibleDrawCmdCalc(lightIndex, visibleKeysList, dependency);
		JobHandle dependency3 = ScheduleKeyListCalc(lightIndex, visibleKeysList, dependency2);
		JobHandle dependency4 = ScheduleAllocAoiCmdData(lightIndex, visibleKeysList, dependency3);
		JobHandle dependency5 = ScheduleVisibleDrawCmdCalcCamera(lightIndex, visibleKeysList, dependency4, batchID, batchMeshIds, batchMatIds);
		return ScheduleFinalAoiJob(lightIndex, visibleKeysList, dependency5, cullingOutput);
	}

	private void EnsureAoiActiveDataCapacity()
	{
		if (_filledSlots.IsCreated)
		{
			int num = math.max(1, _filledSlots.Count);
			int num2 = math.max(20000, num * _maxAoiLod0SubRendererCountPerObj);
			int capacity = math.max(20000, num * _maxAoiSubRendererCountPerObj);
			int x = ((!_aoiSubRendererDatas.IsCreated) ? 1 : math.max(1, _aoiSubRendererDatas.Length));
			EnsureNativeListCapacity(ref _rangeActiveAoiInstObjLod0SubRendererList, math.max(x, num2));
			EnsureNativeHashSetCapacity(ref _rangeActiveAoiInstObjLod0SubRendererSet, math.max(x, num2));
			EnsureNativeMultiHashMapCapacity(ref _rangeActiveAoiInstObjLod0SubRendererToTrsIndexMap, num2);
			EnsureNativeMultiHashMapCapacity(ref _rangeActiveAoiInstObjTrsIndexToSubRendererMap, capacity);
		}
	}

	private void EnsureAoiVisibleDataCapacity(bool light)
	{
		if (_aoiVisibleSubRendererData == null || !_filledSlots.IsCreated)
		{
			return;
		}
		int num = math.max(1, _filledSlots.Count);
		int num2 = math.max(1000, num * _maxAoiSubRendererCountPerObj);
		if (_aoiSubRendererDatas.IsCreated)
		{
			num2 = math.max(num2, _aoiSubRendererDatas.Length);
		}
		if (light)
		{
			if (num2 <= _aoiLightVisibleCapacity)
			{
				return;
			}
			_aoiLightVisibleCapacity = num2;
		}
		else
		{
			if (num2 <= _aoiCameraVisibleCapacity)
			{
				return;
			}
			_aoiCameraVisibleCapacity = num2;
		}
		_aoiVisibleSubRendererData.AdjustCapacityNew(light, num2, recreate: false);
	}

	private static void EnsureNativeListCapacity<T>(ref NativeList<T> list, int capacity) where T : unmanaged
	{
		if (list.IsCreated && list.Capacity < capacity)
		{
			list.Capacity = capacity;
		}
	}

	private static void EnsureNativeHashSetCapacity<T>(ref NativeParallelHashSet<T> set, int capacity) where T : unmanaged, IEquatable<T>
	{
		if (set.IsCreated && set.Capacity < capacity)
		{
			set.Capacity = capacity;
		}
	}

	private static void EnsureNativeMultiHashMapCapacity<TKey, TValue>(ref NativeParallelMultiHashMap<TKey, TValue> map, int capacity) where TKey : unmanaged, IEquatable<TKey> where TValue : unmanaged
	{
		if (map.IsCreated && map.Capacity < capacity)
		{
			map.Capacity = capacity;
		}
	}

	private void ClearVisibleData(bool light)
	{
		_aoiVisibleSubRendererData.Clear(light);
	}

	private JobHandle ScheduleVisibleAoiInstObjCalc(int lightIndex, bool light, NativeArray<FrustumPlanes.PlanePacket4> planes, NativeArray<int> splitCounts, BrgCullingViewData viewData, bool viewCulling)
	{
		_aoiBrgRenderer.FlushAoiGpuUpdates();
		Vector3 vector = (viewData.hasCameraData ? viewData.cameraPosition : GetMainCameraPosition());
		float num = (viewData.hasCameraData ? viewData.GetCameraFactor(_cameraFactor) : _cameraFactor);
		if (num <= 0.0001f)
		{
			num = 1f;
		}
		return IJobParallelForExtensions.Schedule(new VisibleAoiInstObjCalc
		{
			light = light,
			aoiObjIds = _aoiObjSoA.aoiObjIds,
			aoiPrototypeIds = _aoiObjSoA.aoiPrototypeIds,
			aoiPositions = _aoiObjSoA.positions,
			aoiAabbs = _aoiObjSoA.aabbs,
			aoiObjIdToTrsIndex = _aoiObjIdToTrsIndex,
			aoiRangeFilterUniqList = _aoiRangeFilterUniqList,
			aoiPrototypeCulling = _aoiPrototypeSoA.culling,
			aoiPrototypeLod = _aoiPrototypeSoA.lod,
			aoiPrototypeMeta = _aoiPrototypeSoA.meta,
			aoiLods = _aoiLods,
			aoiRenderers = _aoiRenderers,
			invisibleObjIds = _invisibleObjIds,
			cameraFactor = num,
			lodBias = QualitySettings.lodBias,
			maxLodLimit = QualitySettings.maximumLODLevel,
			cameraPosition = vector,
			activeTrsIndexToSubRendererMap = _rangeActiveAoiInstObjTrsIndexToSubRendererMap,
			planes = planes,
			splitCounts = splitCounts,
			allVisibleSubRendererToTrsIndexMapWriter = _aoiVisibleSubRendererData.allVisibleSubRendererToTrsIndexMaps.get_Item(lightIndex).AsParallelWriter(),
			allVisibleSubRendererSetWriter = _aoiVisibleSubRendererData.allVisibleSubRendererSets.get_Item(lightIndex).AsParallelWriter(),
			allVisibleSubRendererListWriter = _aoiVisibleSubRendererData.allVisibleSubRendererLists.get_Item(lightIndex).AsParallelWriter()
		}, _aoiObjSoA.Length, 8);
	}

	private NativeList<SubRendererKey> GetVisibleKeysList(int lightIndex)
	{
		return _aoiVisibleSubRendererData.allKeyLists.get_Item(lightIndex);
	}

	private JobHandle ScheduleVisibleDrawCmdCalc(int lightIndex, NativeList<SubRendererKey> keysList, JobHandle dependency)
	{
		return new VisibleDrawCmdCalc
		{
			allVisibleSubRendererToTrsIndexMap = _aoiVisibleSubRendererData.allVisibleSubRendererToTrsIndexMaps.get_Item(lightIndex),
			subRendererKeys = _aoiVisibleSubRendererData.allVisibleSubRendererLists.get_Item(lightIndex),
			keysListWriter = keysList.AsParallelWriter()
		}.Schedule(_aoiVisibleSubRendererData.allVisibleSubRendererLists.get_Item(lightIndex), 64, dependency);
	}

	private JobHandle ScheduleKeyListCalc(int lightIndex, NativeList<SubRendererKey> keysList, JobHandle dependency)
	{
		return new KeyListCalc
		{
			keysArr = keysList.AsDeferredJobArray(),
			offSetRef = _aoiVisibleSubRendererData.offSetRef.get_Item(lightIndex)
		}.Schedule(dependency);
	}

	private JobHandle ScheduleAllocAoiCmdData(int lightIndex, NativeList<SubRendererKey> keysList, JobHandle dependency)
	{
		return new AllocAoiCmdData
		{
			keysList = keysList.AsDeferredJobArray(),
			offsetRef = _aoiVisibleSubRendererData.offSetRef.get_Item(lightIndex),
			drawCmdsRef = _aoiVisibleSubRendererData.drawCmdsRef.get_Item(lightIndex),
			visibleCountRef = _aoiVisibleSubRendererData.visibleCountRef.get_Item(lightIndex)
		}.Schedule(dependency);
	}

	private JobHandle ScheduleVisibleDrawCmdCalcCamera(int lightIndex, NativeList<SubRendererKey> keysList, JobHandle dependency, BatchID batchID, NativeHashMap<int, BatchMeshID> batchMeshIds, NativeHashMap<int, BatchMaterialID> batchMatIds)
	{
		return new VisibleDrawCmdCalcAoiCamera
		{
			allVisibleSubRendererToTrsIndexMap = _aoiVisibleSubRendererData.allVisibleSubRendererToTrsIndexMaps.get_Item(lightIndex),
			keysList = keysList,
			offsetRef = _aoiVisibleSubRendererData.offSetRef.get_Item(lightIndex),
			subRendererData = _aoiSubRendererDataSoA,
			drawCmdsRef = _aoiVisibleSubRendererData.drawCmdsRef.get_Item(lightIndex),
			visibleCountRef = _aoiVisibleSubRendererData.visibleCountRef.get_Item(lightIndex),
			batchID = batchID,
			batchMatIds = batchMatIds,
			batchMeshIds = batchMeshIds
		}.Schedule(keysList, 64, dependency);
	}

	private JobHandle ScheduleFinalAoiJob(int lightIndex, NativeList<SubRendererKey> keysList, JobHandle dependency, BatchCullingOutput cullingOutput)
	{
		return new FinalAoiJob
		{
			drawCmdsRef = _aoiVisibleSubRendererData.drawCmdsRef.get_Item(lightIndex),
			visibleCountRef = _aoiVisibleSubRendererData.visibleCountRef.get_Item(lightIndex),
			keysList = keysList.AsDeferredJobArray(),
			offsetRef = _aoiVisibleSubRendererData.offSetRef.get_Item(lightIndex),
			rangeFilter = _aoiRangeFilterUniqList.get_Item(0),
			cullingOutput = cullingOutput
		}.Schedule(dependency);
	}
}
