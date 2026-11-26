using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.ErrorCode;
using Azur.Gameplay.Log;
using Azur.Gameplay.World.BRG;
using AzurEngine.Internal.BRG;
using AzurEngine.Profiler.Perf;
using AzurEngine.States;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.AssetJobs;
using AzurEngine.Streaming.BRG.FillAll;
using AzurEngine.Streaming.BRG.Tool;
using AzurEngine.Streaming.Utils;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using YooAsset;

namespace AzurEngine.Streaming.AssetsLoader;

public class AssetsLoader : Singleton<AssetsLoader>
{
	private RunMode _runMode;

	private BRGProvider _brgProvider;

	private AssetHandle _shaderMappingHandle;

	private AssetInfosSOData _assetInfosSoData;

	private readonly AssetLocationIndex _locationIndex = new AssetLocationIndex();

	private readonly MaterialShaderRemapper _materialShaderRemapper = new MaterialShaderRemapper();

	private string _platform;

	private string _sceneName;

	private List<BrgRenderer_FillAll> _brgRenderers = new List<BrgRenderer_FillAll>();

	private List<BrgRenderer_FillAoi> _aoiBrgRenderers = new List<BrgRenderer_FillAoi>();

	private NativeParallelHashMap<NativeAssetHandleKey, NativeAssetHandle> _matNativeAssetHandles;

	private NativeParallelHashMap<NativeAssetHandleKey, NativeAssetHandle> _meshNativeAssetHandles;

	private NativeParallelHashMap<NativeAssetHandleKey, NativeAssetHandle> _hlodNativeAssetHandles;

	private Dictionary<NativeAssetHandleKey, AssetHandle> _staticMatHandles;

	private Dictionary<NativeAssetHandleKey, AssetHandle> _aoiMatHandles;

	private Dictionary<NativeAssetHandleKey, AssetHandle> _staticMeshHandles;

	private Dictionary<NativeAssetHandleKey, AssetHandle> _aoiMeshHandles;

	private Dictionary<NativeAssetHandleKey, InstantiateHandle> _hlodHandles;

	private NativeQueue<NativeAssetHandleKey> _releaseAssetNativeHandleKeyQueue;

	private NativeList<NativeAssetHandleKey> _waitingMatNativeHandleKeyList;

	private NativeList<NativeAssetHandleKey> _waitingMeshNativeHandleKeyList;

	private NativeQueue<NativeAssetHandleKey> _waitingHlodNativeHandleKeyQueue;

	private int _meshRequestLimit = 100;

	private int _matRequestLimit = 200;

	private int _hlodRequestLimit = 100;

	private NativeQueue<NativeAssetHandleKey> _loadingMatNativeHandleKeyQueue;

	private NativeQueue<NativeAssetHandleKey> _loadingMeshNativeHandleKeyQueue;

	private NativeQueue<NativeAssetHandleKey> _loadingHlodNativeHandleKeyQueue;

	private Dictionary<NativeAssetHandleKey, Material> _staticMats;

	private Dictionary<NativeAssetHandleKey, Material> _aoiMats;

	private Material[] _matArray;

	private Mesh[] _meshArray;

	private Dictionary<NativeAssetHandleKey, Mesh> _staticMeshes;

	private Dictionary<NativeAssetHandleKey, Mesh> _aoiMeshes;

	private Dictionary<NativeAssetHandleKey, GameObject> _gos;

	public Mesh defaultMesh;

	public Material defaultMat;

	private int _sceneTotalMatCount;

	private int _sceneTotalMeshCount;

	private int _sceneTotalHlodCount;

	public NativeArray<AssetBridge> matBridges;

	public NativeArray<AssetBridge> meshBridges;

	public NativeArray<AssetBridge> aoiMatBridges;

	public NativeArray<AssetBridge> aoiMeshBridges;

	public NativeArray<AssetBridge> hlodBridges;

	private NativeList<NativeAssetHandle> _aoiUpdatedAssetsHandles;

	private NativeList<NativeAssetHandleKey> _aoiRemoveAssetsHandles;

	private NativeList<NativeAssetHandle> _prefabUpdatedAssetsHandles;

	private NativeList<NativeAssetHandleKey> _prefabRemoveAssetsHandles;

	private bool _prefabRequestInProgress;

	private Transform goRoot;

	private static readonly ProfilerMarker RequestAssetsAllMesh = new ProfilerMarker("[BRG] RequestAssetsAllMesh");

	private static readonly ProfilerMarker RequestAssetsAllMat10 = new ProfilerMarker("[BRG] RequestAssetsAllMat10");

	public bool Cleared;

	private NativeHashMap<int3, int> _hlodIdxesMap;

	private bool _inLoadingView;

	private float inLoadingViewStartTime;

	private static readonly ProfilerMarker CheckHlodInPipeline = new ProfilerMarker("[BRG] check hlod in pipeline");

	private static readonly ProfilerMarker CheckHlodLoadedMarker = new ProfilerMarker("[BRG] Check Hlod Loaded");

	private static readonly ProfilerMarker CheckHlod = new ProfilerMarker("[BRG] check hlod path");

	private static readonly ProfilerMarker AssetsLoaderUpdate00 = new ProfilerMarker("[BRG] AssetsLoader-Update-00");

	private static readonly ProfilerMarker AssetsLoaderUpdate01 = new ProfilerMarker("[BRG] AssetsLoader-Update-01");

	public int MeshRequestLimit
	{
		get
		{
			return _meshRequestLimit;
		}
		set
		{
			_meshRequestLimit = value;
		}
	}

	public int MatRequestLimit
	{
		get
		{
			return _matRequestLimit;
		}
		set
		{
			_matRequestLimit = value;
		}
	}

	public int HlodRequestLimit
	{
		get
		{
			return _hlodRequestLimit;
		}
		set
		{
			_hlodRequestLimit = value;
		}
	}

	public NativeParallelHashMap<NativeAssetHandleKey, NativeAssetHandle> MatNativeAssetHandles => _matNativeAssetHandles;

	public NativeParallelHashMap<NativeAssetHandleKey, NativeAssetHandle> MeshNativeAssetHandles => _meshNativeAssetHandles;

	public bool IsInitialized
	{
		get
		{
			if (matBridges.IsCreated && meshBridges.IsCreated && hlodBridges.IsCreated)
			{
				return !Cleared;
			}
			return false;
		}
	}

	public string SceneName => _sceneName;

	private Dictionary<NativeAssetHandleKey, AssetHandle> MatHandlesOf(StreamingType streamingType)
	{
		if (streamingType != StreamingType.Aoi)
		{
			return _staticMatHandles;
		}
		return _aoiMatHandles;
	}

	private Dictionary<NativeAssetHandleKey, AssetHandle> MeshHandlesOf(StreamingType streamingType)
	{
		if (streamingType != StreamingType.Aoi)
		{
			return _staticMeshHandles;
		}
		return _aoiMeshHandles;
	}

	private Dictionary<NativeAssetHandleKey, Material> MatsOf(StreamingType streamingType)
	{
		if (streamingType != StreamingType.Aoi)
		{
			return _staticMats;
		}
		return _aoiMats;
	}

	private Dictionary<NativeAssetHandleKey, Mesh> MeshesOf(StreamingType streamingType)
	{
		if (streamingType != StreamingType.Aoi)
		{
			return _staticMeshes;
		}
		return _aoiMeshes;
	}

	public int GetMatHandleCount(StreamingType streamingType)
	{
		return MatHandlesOf(streamingType)?.Count ?? 0;
	}

	public int GetMeshHandleCount(StreamingType streamingType)
	{
		return MeshHandlesOf(streamingType)?.Count ?? 0;
	}

	public int GetHlodHandleCount()
	{
		return _hlodHandles?.Count ?? 0;
	}

	public int GetMatHandleCount()
	{
		return (_staticMatHandles?.Count ?? 0) + (_aoiMatHandles?.Count ?? 0);
	}

	public int GetMeshHandleCount()
	{
		return (_staticMeshHandles?.Count ?? 0) + (_aoiMeshHandles?.Count ?? 0);
	}

	public int GetLoadedMatCount(StreamingType streamingType)
	{
		return MatsOf(streamingType)?.Count ?? 0;
	}

	public int GetLoadedMeshCount(StreamingType streamingType)
	{
		return MeshesOf(streamingType)?.Count ?? 0;
	}

	public int GetLoadedHlodCount()
	{
		return _gos?.Count ?? 0;
	}

	public bool TryGetLoadedMaterial(NativeAssetHandleKey key, out Material material)
	{
		material = null;
		return MatsOf(key.streamingType)?.TryGetValue(key, out material) ?? false;
	}

	public bool TryGetLoadedMesh(NativeAssetHandleKey key, out Mesh mesh)
	{
		mesh = null;
		return MeshesOf(key.streamingType)?.TryGetValue(key, out mesh) ?? false;
	}

	public bool TryGetLoadedPrefab(NativeAssetHandleKey key, out GameObject go)
	{
		go = null;
		if (_gos != null)
		{
			return _gos.TryGetValue(key, out go);
		}
		return false;
	}

	public void Init(string platform, string sceneName, RunMode runMode = RunMode.Runtime)
	{
		_platform = platform;
		_sceneName = sceneName;
		_runMode = runMode;
		Cleared = false;
		Init();
	}

	public override void Init()
	{
		_brgProvider = WorldSceneManager.GetBrgAoiDataProvider();
		try
		{
			string assetPath = StreamingDataPath.AssetInfoPath(_platform, _sceneName);
			_assetInfosSoData = SODataManager.GetSOData<AssetInfosSOData>(assetPath);
			if (_brgProvider != null)
			{
				_sceneTotalMatCount = _assetInfosSoData.mats.Length + _brgProvider.GetMatCount();
				_sceneTotalMeshCount = _assetInfosSoData.meshes.Length + _brgProvider.GetMeshCount();
			}
			else
			{
				_sceneTotalMatCount = _assetInfosSoData.mats.Length;
				_sceneTotalMeshCount = _assetInfosSoData.meshes.Length;
			}
			_sceneTotalHlodCount = _assetInfosSoData.hlods.Length;
			CreateHlodIdxesMap(_assetInfosSoData.hlodIdxes);
			CreateBridgeArray();
			if (_assetInfosSoData.mats.Length == 0 || _assetInfosSoData.meshes.Length == 0)
			{
				MJLog.LogError("[BRG] {0} 场景 Brg Streaming 数据为空. 请联系对应场景负责人Bake场景资源。如果场景资源故意置空则忽略。", _sceneName);
			}
		}
		catch (Exception)
		{
			MJLog.LogError("<color=red>[BRG] {0} 场景BRG数据文件不存在. 请联系对应场景负责人Bake场景资源。</color>", _sceneName);
			ClientErrorCodeManager.Throw(EClientErrorCode.LoadSceneDataError, "场景BRG数据文件不存在", _pasue: true);
			throw;
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<ShaderMapping>(StreamingDataPath.ShaderMappingPath(_platform, _sceneName), EAssetOperationModule.BRG);
		_materialShaderRemapper.SetMapping(assetOperation.GetAsset<ShaderMapping>());
		assetOperation.Dispose();
		BuildLocationIndex();
		_matNativeAssetHandles = NativeTagFactory.CreateParallelHashMap<NativeAssetHandleKey, NativeAssetHandle>(_sceneTotalMatCount, Allocator.Persistent, "AssetsLoader");
		_meshNativeAssetHandles = NativeTagFactory.CreateParallelHashMap<NativeAssetHandleKey, NativeAssetHandle>(_sceneTotalMeshCount, Allocator.Persistent, "AssetsLoader");
		_hlodNativeAssetHandles = NativeTagFactory.CreateParallelHashMap<NativeAssetHandleKey, NativeAssetHandle>(_sceneTotalHlodCount, Allocator.Persistent, "AssetsLoader");
		_staticMatHandles = new Dictionary<NativeAssetHandleKey, AssetHandle>(_sceneTotalMatCount);
		_aoiMatHandles = new Dictionary<NativeAssetHandleKey, AssetHandle>(_sceneTotalMatCount);
		_staticMeshHandles = new Dictionary<NativeAssetHandleKey, AssetHandle>(_sceneTotalMeshCount);
		_aoiMeshHandles = new Dictionary<NativeAssetHandleKey, AssetHandle>(_sceneTotalMeshCount);
		_hlodHandles = new Dictionary<NativeAssetHandleKey, InstantiateHandle>(_sceneTotalHlodCount);
		_staticMats = new Dictionary<NativeAssetHandleKey, Material>(_sceneTotalMatCount);
		_aoiMats = new Dictionary<NativeAssetHandleKey, Material>(_sceneTotalMatCount);
		_staticMeshes = new Dictionary<NativeAssetHandleKey, Mesh>(_sceneTotalMeshCount);
		_aoiMeshes = new Dictionary<NativeAssetHandleKey, Mesh>(_sceneTotalMeshCount);
		_gos = new Dictionary<NativeAssetHandleKey, GameObject>(_sceneTotalHlodCount);
		_matArray = new Material[_sceneTotalMatCount];
		_meshArray = new Mesh[_sceneTotalMeshCount];
		_releaseAssetNativeHandleKeyQueue = NativeTagFactory.CreateQueue<NativeAssetHandleKey>(Allocator.Persistent, "AssetsLoader");
		_waitingMatNativeHandleKeyList = NativeTagFactory.CreateList<NativeAssetHandleKey>(256, Allocator.Persistent, "AssetsLoader");
		_waitingMeshNativeHandleKeyList = NativeTagFactory.CreateList<NativeAssetHandleKey>(256, Allocator.Persistent, "AssetsLoader");
		_waitingHlodNativeHandleKeyQueue = NativeTagFactory.CreateQueue<NativeAssetHandleKey>(Allocator.Persistent, "AssetsLoader");
		_loadingMatNativeHandleKeyQueue = NativeTagFactory.CreateQueue<NativeAssetHandleKey>(Allocator.Persistent, "AssetsLoader");
		_loadingMeshNativeHandleKeyQueue = NativeTagFactory.CreateQueue<NativeAssetHandleKey>(Allocator.Persistent, "AssetsLoader");
		_loadingHlodNativeHandleKeyQueue = NativeTagFactory.CreateQueue<NativeAssetHandleKey>(Allocator.Persistent, "AssetsLoader");
		goRoot = new GameObject("[HLOD]").transform;
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
		defaultMesh = UnityEngine.Object.Instantiate(gameObject.GetComponent<MeshFilter>().sharedMesh);
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(gameObject);
			Shader shader = Shader.Find("Universal Render Pipeline/Custom/UnlitWithDotsInstancing");
			_ = shader == null;
			defaultMat = AssetManager.Instance.NewMaterial("AssetsLoader Init", shader);
			defaultMat.SetFloat("_FADE", 1f);
			defaultMat.SetFloat("_FadeClip", 0f);
		}
	}

	private void BuildLocationIndex()
	{
		_locationIndex.BuildRuntime(_assetInfosSoData, _brgProvider);
	}

	private bool IsHlodAssetAvailable(int hlodId)
	{
		return _locationIndex.IsHlodLocationValid(hlodId);
	}

	public bool TryGetHlodPathId(int3 hlodIdx, out int hlodPathId)
	{
		if (_hlodIdxesMap.IsCreated && _hlodIdxesMap.TryGetValue(hlodIdx, out hlodPathId))
		{
			return true;
		}
		hlodPathId = 0;
		return false;
	}

	private void CreateHlodIdxesMap(List<Vector3Int> hlodIdxes)
	{
		_hlodIdxesMap = new NativeHashMap<int3, int>(hlodIdxes.Count, Allocator.Persistent);
		for (int i = 0; i < hlodIdxes.Count; i++)
		{
			Vector3Int vector3Int = hlodIdxes.get_Item(i);
			_hlodIdxesMap.Add(new int3(vector3Int.x, vector3Int.y, vector3Int.z), i);
		}
	}

	private void CreateBridgeArray()
	{
		matBridges = NativeTagFactory.CreateArray<AssetBridge>(_sceneTotalMatCount, Allocator.Persistent, "AssetsLoader");
		meshBridges = NativeTagFactory.CreateArray<AssetBridge>(_sceneTotalMeshCount, Allocator.Persistent, "AssetsLoader");
		int num = ((_brgProvider != null) ? _brgProvider.GetMatCount() : 0);
		int num2 = ((_brgProvider != null) ? _brgProvider.GetMeshCount() : 0);
		aoiMatBridges = NativeTagFactory.CreateArray<AssetBridge>(num, Allocator.Persistent, "AssetsLoader");
		aoiMeshBridges = NativeTagFactory.CreateArray<AssetBridge>(num2, Allocator.Persistent, "AssetsLoader");
		hlodBridges = NativeTagFactory.CreateArray<AssetBridge>(_sceneTotalHlodCount, Allocator.Persistent, "AssetsLoader");
		for (int i = 0; i < _sceneTotalMatCount; i++)
		{
			matBridges.set_Item(i, new AssetBridge
			{
				assetId = i,
				assetType = AssetType.Mat,
				requestCount = 0,
				fade = false
			});
		}
		for (int j = 0; j < _sceneTotalMeshCount; j++)
		{
			meshBridges.set_Item(j, new AssetBridge
			{
				assetId = j,
				assetType = AssetType.Mesh,
				requestCount = 0,
				fade = false
			});
		}
		for (int k = 0; k < num; k++)
		{
			aoiMatBridges.set_Item(k, new AssetBridge
			{
				assetId = k,
				assetType = AssetType.Mat,
				requestCount = 0,
				fade = false
			});
		}
		for (int l = 0; l < num2; l++)
		{
			aoiMeshBridges.set_Item(l, new AssetBridge
			{
				assetId = l,
				assetType = AssetType.Mesh,
				requestCount = 0,
				fade = false
			});
		}
		for (int m = 0; m < _sceneTotalHlodCount; m++)
		{
			hlodBridges.set_Item(m, new AssetBridge
			{
				assetId = m,
				assetType = AssetType.Prefab,
				requestCount = 0,
				fade = false
			});
		}
	}

	public void AddRenderer(BrgRenderer_FillAll brgRenderer)
	{
		_brgRenderers.Add(brgRenderer);
	}

	public void RemoveRenderer(BrgRenderer_FillAll brgRenderer)
	{
		_brgRenderers.Remove(brgRenderer);
	}

	public void AddRenderer(BrgRenderer_FillAoi brgRenderer)
	{
		_aoiBrgRenderers.Add(brgRenderer);
	}

	public void RemoveRenderer(BrgRenderer_FillAoi brgRenderer)
	{
		_aoiBrgRenderers.Remove(brgRenderer);
	}

	public void InLoadingView(bool inLoadingView)
	{
		_inLoadingView = inLoadingView;
		if (_inLoadingView)
		{
			inLoadingViewStartTime = Time.realtimeSinceStartup;
			_meshRequestLimit = 100;
			_matRequestLimit = 200;
			_hlodRequestLimit = 10;
		}
		else
		{
			_meshRequestLimit = 100;
			_matRequestLimit = 200;
			_hlodRequestLimit = 10;
		}
	}

	public int LoadedCount()
	{
		return _staticMats.Count + _aoiMats.Count + _staticMeshes.Count + _aoiMeshes.Count + _gos.Count;
	}

	public int LoadingCount()
	{
		int num = _matNativeAssetHandles.Count() + _meshNativeAssetHandles.Count() + _hlodNativeAssetHandles.Count();
		if (_inLoadingView && num == LoadedCount())
		{
			_ = Time.realtimeSinceStartup;
			_ = inLoadingViewStartTime;
			_inLoadingView = false;
		}
		return num;
	}

	public bool LoadingCompleted()
	{
		return LoadedCount() == LoadingCount();
	}

	public (bool, Material) GetMat(int matId)
	{
		Material[] matArray = _matArray;
		if (matArray != null && (uint)matId < (uint)matArray.Length)
		{
			Material material = matArray[matId];
			if (material != null)
			{
				return (true, material);
			}
		}
		return (false, null);
	}

	public (bool, Material) GetMat(int matId, StreamingType streamingType)
	{
		if (streamingType == StreamingType.Static)
		{
			return GetMat(matId);
		}
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = matId,
			assetType = AssetType.Mat,
			streamingType = streamingType
		};
		if (MatsOf(streamingType).TryGetValue(key, out var value))
		{
			return (true, value);
		}
		return (false, null);
	}

	public (bool, Mesh) GetMesh(int meshId)
	{
		Mesh[] meshArray = _meshArray;
		if (meshArray != null && (uint)meshId < (uint)meshArray.Length)
		{
			Mesh mesh = meshArray[meshId];
			if (mesh != null)
			{
				return (true, mesh);
			}
		}
		return (false, null);
	}

	public (bool, Mesh) GetMesh(int meshId, StreamingType streamingType)
	{
		if (streamingType == StreamingType.Static)
		{
			return GetMesh(meshId);
		}
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = meshId,
			assetType = AssetType.Mesh,
			streamingType = streamingType
		};
		if (MeshesOf(streamingType).TryGetValue(key, out var value))
		{
			return (true, value);
		}
		return (false, null);
	}

	public (bool, Mesh) GetAoiMesh(int meshId)
	{
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = meshId,
			assetType = AssetType.Mesh,
			streamingType = StreamingType.Aoi
		};
		if (_aoiMeshes.TryGetValue(key, out var value))
		{
			return (true, value);
		}
		return (false, defaultMesh);
	}

	public int GetSceneMatCount()
	{
		return _sceneTotalMatCount;
	}

	public int GetSceneMeshCount()
	{
		return _sceneTotalMeshCount;
	}

	public int GetSceneAoiMatCount()
	{
		if (_brgProvider != null)
		{
			return _brgProvider.GetMatCount();
		}
		return 0;
	}

	public int GetSceneAoiMeshCount()
	{
		if (_brgProvider != null)
		{
			return _brgProvider.GetMeshCount();
		}
		return 0;
	}

	public int GetSceneHlodCount()
	{
		return _sceneTotalHlodCount;
	}

	public void RegisterWPCellAssetPaths(List<string> meshPaths, List<string> matPaths)
	{
		_locationIndex.RegisterWPCellAssetPaths(meshPaths, matPaths);
	}

	public void UnregisterWPCellAssetPaths()
	{
		_locationIndex.UnregisterWPCellAssetPaths();
	}

	public bool IsHlodInAssetPipeline(int hlodId)
	{
		using (CheckHlodInPipeline.Auto())
		{
			NativeAssetHandleKey key = new NativeAssetHandleKey
			{
				assetId = hlodId,
				assetType = AssetType.Prefab,
				streamingType = StreamingType.Hlod
			};
			NativeAssetHandle item;
			return _hlodNativeAssetHandles.TryGetValue(key, out item) && item.refCount > 0;
		}
	}

	public bool IsPrefabLoaded(int hlodId)
	{
		using (CheckHlodLoadedMarker.Auto())
		{
			NativeAssetHandleKey key = new NativeAssetHandleKey
			{
				assetId = hlodId,
				assetType = AssetType.Prefab,
				streamingType = StreamingType.Hlod
			};
			if (_hlodNativeAssetHandles.TryGetValue(key, out var item))
			{
				return item.loadState == LoadState.Loaded;
			}
			return false;
		}
	}

	public bool IsPrefabVisible(int hlodId)
	{
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = hlodId,
			assetType = AssetType.Prefab,
			streamingType = StreamingType.Hlod
		};
		if (_gos.TryGetValue(key, out var value) && value != null)
		{
			return value.activeSelf;
		}
		if (_hlodNativeAssetHandles.TryGetValue(key, out var item))
		{
			if (item.visible)
			{
				return item.loadState == LoadState.Loaded;
			}
			return false;
		}
		return false;
	}

	public bool IsPrefabInLoadingProcess(int hlodId)
	{
		if (hlodBridges.Length - 1 > hlodId)
		{
			return hlodBridges.get_Item(hlodId).requestCount > 0;
		}
		return false;
	}

	public bool IsMeshLoaded(int meshId, StreamingType streamingType = StreamingType.Static)
	{
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = meshId,
			assetType = AssetType.Mesh,
			streamingType = streamingType
		};
		if (_meshNativeAssetHandles.TryGetValue(key, out var item))
		{
			return item.loadState == LoadState.Loaded;
		}
		return false;
	}

	public bool IsMatLoaded(int matId, StreamingType streamingType = StreamingType.Static)
	{
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = matId,
			assetType = AssetType.Mat,
			streamingType = streamingType
		};
		if (_matNativeAssetHandles.TryGetValue(key, out var item))
		{
			return item.loadState == LoadState.Loaded;
		}
		return false;
	}

	public bool IsHlodLocationValid(int hlodId)
	{
		if (_assetInfosSoData != null)
		{
			VString[] hlods = _assetInfosSoData.hlods;
			if (hlods != null && hlods.Length > 0)
			{
				if (_assetInfosSoData.hlods[hlodId].value.Contains("_hlod_building_") && _platform != "Mobile")
				{
					return false;
				}
				using (CheckHlod.Auto())
				{
					return IsHlodAssetAvailable(hlodId);
				}
			}
		}
		return false;
	}

	public void PushAoiMatRequestsWithBridge(StreamingType streamingType, NativeList<AoiAssetLodInfo> matIds)
	{
		using (RequestAssetsAllMat10.Auto())
		{
			if (!_aoiUpdatedAssetsHandles.IsCreated)
			{
				_aoiUpdatedAssetsHandles = NativeTagFactory.CreateList<NativeAssetHandle>(matIds.Length, Allocator.Persistent, "AssetsLoader");
				_aoiRemoveAssetsHandles = NativeTagFactory.CreateList<NativeAssetHandleKey>(matIds.Length, Allocator.Persistent, "AssetsLoader");
			}
			else
			{
				_aoiUpdatedAssetsHandles.Clear();
				_aoiRemoveAssetsHandles.Clear();
				if (_aoiUpdatedAssetsHandles.Capacity < matIds.Length)
				{
					_aoiUpdatedAssetsHandles.SetCapacity(matIds.Length);
					_aoiRemoveAssetsHandles.SetCapacity(matIds.Length);
				}
			}
			bool flag = matIds.Length < 100;
			int num = _waitingMatNativeHandleKeyList.Length + matIds.Length;
			if (_waitingMatNativeHandleKeyList.Capacity < num)
			{
				_waitingMatNativeHandleKeyList.SetCapacity(num);
			}
			PushAoiAssetsRequestsJob jobData = new PushAoiAssetsRequestsJob
			{
				assetType = AssetType.Mat,
				streamingType = streamingType,
				handleType = HandleType.Asset,
				nativeAssetHandleMap = _matNativeAssetHandles,
				updatedAssetsWriter = _aoiUpdatedAssetsHandles.AsParallelWriter(),
				removeAssetsWriter = _aoiRemoveAssetsHandles.AsParallelWriter(),
				releaseAssetsQueueWriter = _releaseAssetNativeHandleKeyQueue.AsParallelWriter(),
				assetBridges = aoiMatBridges,
				requestAssetIds = matIds,
				requestAssetsQueueWriter = _waitingMatNativeHandleKeyList.AsParallelWriter()
			};
			if (flag)
			{
				jobData.Run(matIds.Length);
				new RemoveAssetHandles
				{
					assetHandleKeyList = _aoiRemoveAssetsHandles.AsDeferredJobArray(),
					assetHandleMap = _matNativeAssetHandles
				}.Run();
				new UpdateAssetHandles
				{
					assetHandleList = _aoiUpdatedAssetsHandles.AsDeferredJobArray(),
					assetHandleMapWriter = _matNativeAssetHandles.AsParallelWriter()
				}.Run(matIds.Length);
			}
			else
			{
				JobHandle dependsOn = IJobParallelForExtensions.Schedule(jobData, matIds.Length, 64);
				JobHandle dependsOn2 = new RemoveAssetHandles
				{
					assetHandleKeyList = _aoiRemoveAssetsHandles.AsDeferredJobArray(),
					assetHandleMap = _matNativeAssetHandles
				}.Schedule(dependsOn);
				IJobParallelForExtensions.Schedule(new UpdateAssetHandles
				{
					assetHandleList = _aoiUpdatedAssetsHandles.AsDeferredJobArray(),
					assetHandleMapWriter = _matNativeAssetHandles.AsParallelWriter()
				}, matIds.Length, 64, dependsOn2).Complete();
			}
		}
	}

	public void PushAoiMeshRequestsWithBridge(StreamingType streamingType, NativeList<AoiAssetLodInfo> meshIds)
	{
		using (RequestAssetsAllMesh.Auto())
		{
			if (!_aoiUpdatedAssetsHandles.IsCreated)
			{
				_aoiUpdatedAssetsHandles = NativeTagFactory.CreateList<NativeAssetHandle>(meshIds.Length, Allocator.Persistent, "AssetsLoader");
				_aoiRemoveAssetsHandles = NativeTagFactory.CreateList<NativeAssetHandleKey>(meshIds.Length, Allocator.Persistent, "AssetsLoader");
			}
			else
			{
				_aoiUpdatedAssetsHandles.Clear();
				_aoiRemoveAssetsHandles.Clear();
				if (_aoiUpdatedAssetsHandles.Capacity < meshIds.Length)
				{
					_aoiUpdatedAssetsHandles.SetCapacity(meshIds.Length);
					_aoiRemoveAssetsHandles.SetCapacity(meshIds.Length);
				}
			}
			bool flag = meshIds.Length < 100;
			int num = _waitingMeshNativeHandleKeyList.Length + meshIds.Length;
			if (_waitingMeshNativeHandleKeyList.Capacity < num)
			{
				_waitingMeshNativeHandleKeyList.SetCapacity(num);
			}
			PushAoiAssetsRequestsJob jobData = new PushAoiAssetsRequestsJob
			{
				assetType = AssetType.Mesh,
				streamingType = streamingType,
				handleType = HandleType.Asset,
				nativeAssetHandleMap = _meshNativeAssetHandles,
				updatedAssetsWriter = _aoiUpdatedAssetsHandles.AsParallelWriter(),
				removeAssetsWriter = _aoiRemoveAssetsHandles.AsParallelWriter(),
				releaseAssetsQueueWriter = _releaseAssetNativeHandleKeyQueue.AsParallelWriter(),
				assetBridges = aoiMeshBridges,
				requestAssetIds = meshIds,
				requestAssetsQueueWriter = _waitingMeshNativeHandleKeyList.AsParallelWriter()
			};
			if (flag)
			{
				jobData.Run(meshIds.Length);
				new RemoveAssetHandles
				{
					assetHandleKeyList = _aoiRemoveAssetsHandles.AsDeferredJobArray(),
					assetHandleMap = _meshNativeAssetHandles
				}.Run();
				new UpdateAssetHandles
				{
					assetHandleList = _aoiUpdatedAssetsHandles.AsDeferredJobArray(),
					assetHandleMapWriter = _meshNativeAssetHandles.AsParallelWriter()
				}.Run(meshIds.Length);
			}
			else
			{
				JobHandle dependsOn = IJobParallelForExtensions.Schedule(jobData, meshIds.Length, 64);
				JobHandle dependsOn2 = new RemoveAssetHandles
				{
					assetHandleKeyList = _aoiRemoveAssetsHandles.AsDeferredJobArray(),
					assetHandleMap = _meshNativeAssetHandles
				}.Schedule(dependsOn);
				IJobParallelForExtensions.Schedule(new UpdateAssetHandles
				{
					assetHandleList = _aoiUpdatedAssetsHandles.AsDeferredJobArray(),
					assetHandleMapWriter = _meshNativeAssetHandles.AsParallelWriter()
				}, meshIds.Length, 64, dependsOn2).Complete();
			}
		}
	}

	public void PushMatRequestsWithBridge(StreamingType streamingType, NativeList<int> matIds)
	{
		PushAssetsRequestsWithBridge(AssetType.Mat, streamingType, matIds, matBridges, _matNativeAssetHandles, _waitingMatNativeHandleKeyList);
	}

	public void PushMeshRequestsWithBridge(StreamingType streamingType, NativeList<int> meshIds)
	{
		PushAssetsRequestsWithBridge(AssetType.Mesh, streamingType, meshIds, meshBridges, _meshNativeAssetHandles, _waitingMeshNativeHandleKeyList);
	}

	public void PushMatRequestsWithBridge(StreamingType streamingType, NativeList<int> matIds, NativeArray<AssetBridge> customBridges)
	{
		PushAssetsRequestsWithBridge(AssetType.Mat, streamingType, matIds, customBridges, _matNativeAssetHandles, _waitingMatNativeHandleKeyList);
	}

	public void PushMeshRequestsWithBridge(StreamingType streamingType, NativeList<int> meshIds, NativeArray<AssetBridge> customBridges)
	{
		PushAssetsRequestsWithBridge(AssetType.Mesh, streamingType, meshIds, customBridges, _meshNativeAssetHandles, _waitingMeshNativeHandleKeyList);
	}

	private void PushAssetsRequestsWithBridge(AssetType assetType, StreamingType streamingType, NativeList<int> assetIds, NativeArray<AssetBridge> assetBridges, NativeParallelHashMap<NativeAssetHandleKey, NativeAssetHandle> assetNativeAssetHandles, NativeList<NativeAssetHandleKey> waitingAssetNativeHandleKeyList)
	{
		int num = waitingAssetNativeHandleKeyList.Length + assetIds.Length;
		if (waitingAssetNativeHandleKeyList.Capacity < num)
		{
			waitingAssetNativeHandleKeyList.SetCapacity(num);
		}
		NativeList<NativeAssetHandle> list = NativeTagFactory.CreateList<NativeAssetHandle>(assetIds.Length, Allocator.TempJob, "AssetsLoader");
		NativeList<NativeAssetHandleKey> list2 = NativeTagFactory.CreateList<NativeAssetHandleKey>(assetIds.Length, Allocator.TempJob, "AssetsLoader");
		using (RequestAssetsAllMesh.Auto())
		{
			PushAssetsWithBridgeRequestsJob jobData = new PushAssetsWithBridgeRequestsJob
			{
				assetType = assetType,
				streamingType = streamingType,
				handleType = HandleType.Asset,
				assetIds = assetIds,
				assetBridges = assetBridges,
				nativeAssetHandleMap = assetNativeAssetHandles,
				updatedAssetsWriter = list.AsParallelWriter(),
				removeAssetsWriter = list2.AsParallelWriter(),
				releaseAssetsQueueWriter = _releaseAssetNativeHandleKeyQueue.AsParallelWriter(),
				requestAssetsQueueWriter = waitingAssetNativeHandleKeyList.AsParallelWriter()
			};
			if (assetIds.Length < 100)
			{
				jobData.Run(assetIds.Length);
				new RemoveAssetHandles
				{
					assetHandleKeyList = list2.AsDeferredJobArray(),
					assetHandleMap = assetNativeAssetHandles
				}.Run();
				new UpdateAssetHandles
				{
					assetHandleList = list.AsDeferredJobArray(),
					assetHandleMapWriter = assetNativeAssetHandles.AsParallelWriter()
				}.Run(assetIds.Length);
			}
			else
			{
				JobHandle dependsOn = IJobParallelForExtensions.Schedule(jobData, assetIds.Length, 64);
				JobHandle dependsOn2 = new RemoveAssetHandles
				{
					assetHandleKeyList = list2.AsDeferredJobArray(),
					assetHandleMap = assetNativeAssetHandles
				}.Schedule(dependsOn);
				IJobParallelForExtensions.Schedule(new UpdateAssetHandles
				{
					assetHandleList = list.AsDeferredJobArray(),
					assetHandleMapWriter = assetNativeAssetHandles.AsParallelWriter()
				}, assetIds.Length, 64, dependsOn2).Complete();
			}
		}
		NativeTaggedDisposeExtensions.DisposeWithStat(ref list);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref list2);
	}

	public void PushPrefabRequests(StreamingType streamingType, NativeList<int> hlodIds)
	{
		if (_prefabRequestInProgress)
		{
			MJLog.LogError("[AssetsLoader] PushPrefabRequests re-entry is not supported.");
			return;
		}
		_prefabRequestInProgress = true;
		try
		{
			if (!_prefabUpdatedAssetsHandles.IsCreated)
			{
				int initialCapacity = math.max(1, hlodIds.Length);
				_prefabUpdatedAssetsHandles = NativeTagFactory.CreateList<NativeAssetHandle>(initialCapacity, Allocator.Persistent, "AssetsLoader");
				_prefabRemoveAssetsHandles = NativeTagFactory.CreateList<NativeAssetHandleKey>(initialCapacity, Allocator.Persistent, "AssetsLoader");
			}
			else
			{
				_prefabUpdatedAssetsHandles.Clear();
				_prefabRemoveAssetsHandles.Clear();
				if (_prefabUpdatedAssetsHandles.Capacity < hlodIds.Length)
				{
					_prefabUpdatedAssetsHandles.SetCapacity(hlodIds.Length);
					_prefabRemoveAssetsHandles.SetCapacity(hlodIds.Length);
				}
			}
			using (RequestAssetsAllMesh.Auto())
			{
				JobHandle dependsOn = IJobParallelForExtensions.Schedule(new PushPrefabRequestsJob
				{
					assetType = AssetType.Prefab,
					streamingType = streamingType,
					handleType = HandleType.Instance,
					loadPriority = AssetLoadPriority.GetPriority("Scene_Hlod"),
					nativeAssetHandleMap = _hlodNativeAssetHandles,
					updatedAssetsWriter = _prefabUpdatedAssetsHandles.AsParallelWriter(),
					removeAssetsWriter = _prefabRemoveAssetsHandles.AsParallelWriter(),
					requestAssetIds = hlodIds,
					requestAssetsQueueWriter = _waitingHlodNativeHandleKeyQueue.AsParallelWriter()
				}, hlodIds.Length, 64);
				JobHandle dependsOn2 = new RemoveAssetHandles
				{
					assetHandleKeyList = _prefabRemoveAssetsHandles.AsDeferredJobArray(),
					assetHandleMap = _hlodNativeAssetHandles
				}.Schedule(dependsOn);
				IJobParallelForExtensions.Schedule(new UpdateAssetHandles
				{
					assetHandleList = _prefabUpdatedAssetsHandles.AsDeferredJobArray(),
					assetHandleMapWriter = _hlodNativeAssetHandles.AsParallelWriter()
				}, hlodIds.Length, 64, dependsOn2).Complete();
			}
		}
		finally
		{
			_prefabRequestInProgress = false;
		}
	}

	public void PushHlodRequests(StreamingType streamingType, NativeList<int3> hlodIds)
	{
		NativeList<NativeAssetHandle> list = NativeTagFactory.CreateList<NativeAssetHandle>(hlodIds.Length, Allocator.TempJob, "AssetsLoader");
		NativeList<NativeAssetHandleKey> list2 = NativeTagFactory.CreateList<NativeAssetHandleKey>(hlodIds.Length, Allocator.TempJob, "AssetsLoader");
		using (RequestAssetsAllMesh.Auto())
		{
			JobHandle dependsOn = IJobParallelForExtensions.Schedule(new PushHlodRequestsJob
			{
				assetType = AssetType.Hlod,
				streamingType = streamingType,
				handleType = HandleType.Instance,
				loadPriority = AssetLoadPriority.GetPriority("Scene_Hlod"),
				nativeAssetHandleMap = _hlodNativeAssetHandles,
				updatedAssetsWriter = list.AsParallelWriter(),
				removeAssetsWriter = list2.AsParallelWriter(),
				requestAssetIds = hlodIds,
				requestAssetsQueueWriter = _waitingHlodNativeHandleKeyQueue.AsParallelWriter()
			}, hlodIds.Length, 64);
			JobHandle dependsOn2 = new RemoveAssetHandles
			{
				assetHandleKeyList = list2.AsDeferredJobArray(),
				assetHandleMap = _hlodNativeAssetHandles
			}.Schedule(dependsOn);
			IJobParallelForExtensions.Schedule(new UpdateAssetHandles
			{
				assetHandleList = list.AsDeferredJobArray(),
				assetHandleMapWriter = _hlodNativeAssetHandles.AsParallelWriter()
			}, hlodIds.Length, 64, dependsOn2).Complete();
		}
		NativeTaggedDisposeExtensions.DisposeWithStat(ref list);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref list2);
	}

	public override void Update()
	{
		if (EngineFeatureManager.IsEnabled(EngineFeature.BrgAssetUpdate))
		{
			DispatchLoading();
			CheckLoaded();
		}
	}

	private void DispatchLoading()
	{
		using (PerfTags.AssetsLoader.DispatchRelease.Auto())
		{
			DispatchRelease();
		}
		using (PerfTags.AssetsLoader.DispatchMat.Auto())
		{
			DispatchMat();
		}
		using (PerfTags.AssetsLoader.DispatchMesh.Auto())
		{
			DispatchMesh();
		}
		using (PerfTags.AssetsLoader.DispatchHlod.Auto())
		{
			DispatchHlod();
		}
	}

	private void DispatchRelease()
	{
		int count = _releaseAssetNativeHandleKeyQueue.Count;
		if (count == 0)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			NativeAssetHandleKey key = _releaseAssetNativeHandleKeyQueue.Dequeue();
			if (key.assetType == AssetType.Mesh)
			{
				if (_meshNativeAssetHandles.TryGetValue(key, out var item))
				{
					if (item.refCount <= 0 || item.loadState == LoadState.WaitingRelease)
					{
						ReleaseAsset(item);
					}
					else if (item.loadState != LoadState.Loaded)
					{
						MJLog.LogError("[BRG] DispatchRelease Mesh loadState {0} {1} not supported", item.assetId, item.loadState);
					}
				}
			}
			else if (key.assetType == AssetType.Mat)
			{
				if (_matNativeAssetHandles.TryGetValue(key, out var item2))
				{
					if (item2.refCount <= 0 || item2.loadState == LoadState.WaitingRelease)
					{
						ReleaseAsset(item2);
					}
					else if (item2.loadState != LoadState.Loaded)
					{
						MJLog.LogError("[BRG] DispatchRelease Mat loadState {0} {1} not supported", item2.assetId, item2.loadState);
					}
				}
			}
			else
			{
				MJLog.LogError("[BRG] DispatchRelease assetType {0} not supported", key.assetType);
			}
		}
	}

	private void PartialSortByScore(NativeList<NativeAssetHandleKey> list, NativeArray<AssetBridge> bridges, int k)
	{
		int length = list.Length;
		if (k > 0 && k < length)
		{
			QuickSelectTopK(list, bridges, 0, length - 1, k);
		}
	}

	private void QuickSelectTopK(NativeList<NativeAssetHandleKey> list, NativeArray<AssetBridge> bridges, int left, int right, int k)
	{
		while (left < right)
		{
			if (right - left < 8)
			{
				for (int i = left + 1; i <= right; i++)
				{
					GetAdmissionRank(list.get_Item(i), bridges, out var admissionClass, out var dispatchScore);
					int num = i;
					while (num > left && HasLowerAdmissionRank(list.get_Item(num - 1), bridges, admissionClass, dispatchScore))
					{
						SwapItems(list, num, num - 1);
						num--;
					}
				}
				break;
			}
			int num2 = left + (right - left) / 2;
			GetAdmissionRank(list.get_Item(left), bridges, out var admissionClass2, out var dispatchScore2);
			GetAdmissionRank(list.get_Item(num2), bridges, out var admissionClass3, out var dispatchScore3);
			GetAdmissionRank(list.get_Item(right), bridges, out var admissionClass4, out var dispatchScore4);
			if (IsHigherAdmissionRank(admissionClass3, dispatchScore3, admissionClass2, dispatchScore2))
			{
				SwapItems(list, left, num2);
				SwapAdmissionRanks(ref admissionClass2, ref dispatchScore2, ref admissionClass3, ref dispatchScore3);
			}
			if (IsHigherAdmissionRank(admissionClass4, dispatchScore4, admissionClass2, dispatchScore2))
			{
				SwapItems(list, left, right);
				SwapAdmissionRanks(ref admissionClass2, ref dispatchScore2, ref admissionClass4, ref dispatchScore4);
			}
			if (IsHigherAdmissionRank(admissionClass4, dispatchScore4, admissionClass3, dispatchScore3))
			{
				SwapItems(list, num2, right);
				SwapAdmissionRanks(ref admissionClass3, ref dispatchScore3, ref admissionClass4, ref dispatchScore4);
			}
			SwapItems(list, num2, left + 1);
			int otherClass = admissionClass3;
			float otherScore = dispatchScore3;
			int num3 = left + 2;
			int num4 = right;
			while (true)
			{
				if (num3 <= right && HasHigherAdmissionRank(list.get_Item(num3), bridges, otherClass, otherScore))
				{
					num3++;
					continue;
				}
				while (num4 >= left + 2 && HasLowerAdmissionRank(list.get_Item(num4), bridges, otherClass, otherScore))
				{
					num4--;
				}
				if (num3 >= num4)
				{
					break;
				}
				SwapItems(list, num3, num4);
				num3++;
				num4--;
			}
			SwapItems(list, left + 1, num4);
			if (num4 >= k)
			{
				right = num4 - 1;
			}
			else
			{
				left = num4 + 1;
			}
		}
	}

	private void GetAdmissionRank(NativeAssetHandleKey key, NativeArray<AssetBridge> staticBridges, out int admissionClass, out float dispatchScore)
	{
		admissionClass = GetAdmissionClass(key);
		dispatchScore = GetScore(key, staticBridges);
	}

	private int GetAdmissionClass(NativeAssetHandleKey key)
	{
		NativeAssetHandle item;
		if (key.assetType == AssetType.Mat)
		{
			if (!_matNativeAssetHandles.IsCreated || !_matNativeAssetHandles.TryGetValue(key, out item))
			{
				return 0;
			}
		}
		else
		{
			if (key.assetType != AssetType.Mesh)
			{
				return 0;
			}
			if (!_meshNativeAssetHandles.IsCreated || !_meshNativeAssetHandles.TryGetValue(key, out item))
			{
				return 0;
			}
		}
		if (item.loadPriority != LoadPriority.Low)
		{
			return 1;
		}
		return 0;
	}

	private bool HasHigherAdmissionRank(NativeAssetHandleKey key, NativeArray<AssetBridge> staticBridges, int otherClass, float otherScore)
	{
		GetAdmissionRank(key, staticBridges, out var admissionClass, out var dispatchScore);
		return IsHigherAdmissionRank(admissionClass, dispatchScore, otherClass, otherScore);
	}

	private bool HasLowerAdmissionRank(NativeAssetHandleKey key, NativeArray<AssetBridge> staticBridges, int otherClass, float otherScore)
	{
		GetAdmissionRank(key, staticBridges, out var admissionClass, out var dispatchScore);
		return IsHigherAdmissionRank(otherClass, otherScore, admissionClass, dispatchScore);
	}

	private static bool IsHigherAdmissionRank(int admissionClass, float dispatchScore, int otherClass, float otherScore)
	{
		if (admissionClass == otherClass)
		{
			return dispatchScore > otherScore;
		}
		return admissionClass > otherClass;
	}

	private static void SwapAdmissionRanks(ref int classA, ref float scoreA, ref int classB, ref float scoreB)
	{
		int num = classA;
		classA = classB;
		classB = num;
		float num2 = scoreA;
		scoreA = scoreB;
		scoreB = num2;
	}

	private float GetScore(NativeAssetHandleKey key, NativeArray<AssetBridge> staticBridges)
	{
		if (key.streamingType == StreamingType.Aoi)
		{
			NativeArray<AssetBridge> nativeArray = ((key.assetType == AssetType.Mat) ? aoiMatBridges : aoiMeshBridges);
			if (nativeArray.IsCreated && (uint)key.assetId < (uint)nativeArray.Length)
			{
				return nativeArray.get_Item(key.assetId).dispatchScore;
			}
			return 0f;
		}
		if ((uint)key.assetId < (uint)staticBridges.Length)
		{
			return staticBridges.get_Item(key.assetId).dispatchScore;
		}
		return 0f;
	}

	private static void SwapItems(NativeList<NativeAssetHandleKey> list, int i, int j)
	{
		if (i != j)
		{
			NativeAssetHandleKey value = list.get_Item(i);
			list.set_Item(i, list.get_Item(j));
			list.set_Item(j, value);
		}
	}

	private int PrepareDispatchBatch(ref NativeList<NativeAssetHandleKey> waitingList, ref NativeArray<AssetBridge> bridges, int requestLimit)
	{
		int length = waitingList.Length;
		if (length == 0)
		{
			return 0;
		}
		int num = Math.Min(length, requestLimit);
		if (num < length)
		{
			PartialSortByScore(waitingList, bridges, num);
		}
		return num;
	}

	private bool TryBeginDispatchAsset(NativeAssetHandleKey key, NativeParallelHashMap<NativeAssetHandleKey, NativeAssetHandle> nativeAssetHandles, Dictionary<NativeAssetHandleKey, AssetHandle> assetHandles, string assetName, out NativeAssetHandle nativeAssetHandle)
	{
		if (!nativeAssetHandles.TryGetValue(key, out nativeAssetHandle))
		{
			return false;
		}
		if (nativeAssetHandle.loadState == LoadState.Cancel)
		{
			nativeAssetHandles.Remove(key);
			return false;
		}
		if (nativeAssetHandle.loadState == LoadState.Released)
		{
			ReleaseAsset(nativeAssetHandle);
			return false;
		}
		if (nativeAssetHandle.loadState == LoadState.WaitingRelease)
		{
			ReleaseAsset(nativeAssetHandle);
			return false;
		}
		if (assetHandles.ContainsKey(key))
		{
			return false;
		}
		nativeAssetHandle.loadState = LoadState.Loading;
		nativeAssetHandles.set_Item(key, nativeAssetHandle);
		return true;
	}

	private void DispatchMat()
	{
		for (int num = PrepareDispatchBatch(ref _waitingMatNativeHandleKeyList, ref matBridges, _matRequestLimit) - 1; num >= 0; num--)
		{
			NativeAssetHandleKey nativeAssetHandleKey = _waitingMatNativeHandleKeyList.get_Item(num);
			_waitingMatNativeHandleKeyList.RemoveAtSwapBack(num);
			if (_sceneTotalMatCount > nativeAssetHandleKey.assetId || (nativeAssetHandleKey.streamingType == StreamingType.WPCell && _locationIndex.WPCellMatCount > nativeAssetHandleKey.assetId))
			{
				if (!TryBeginDispatchAsset(nativeAssetHandleKey, _matNativeAssetHandles, MatHandlesOf(nativeAssetHandleKey.streamingType), "Material", out var nativeAssetHandle))
				{
					continue;
				}
				if (_runMode != RunMode.DebugWithAssets && !_locationIndex.IsMatLocationValid(nativeAssetHandleKey))
				{
					_matNativeAssetHandles.Remove(nativeAssetHandleKey);
					continue;
				}
				VString location = default;
				if (nativeAssetHandleKey.streamingType == StreamingType.Static)
				{
					location = _assetInfosSoData.mats[nativeAssetHandleKey.assetId];
				}
				else if (nativeAssetHandleKey.streamingType == StreamingType.Aoi)
				{
					location = _brgProvider.GetMaterialPath(nativeAssetHandleKey.assetId);
				}
				else if (nativeAssetHandleKey.streamingType == StreamingType.WPCell)
				{
					if (_locationIndex.TryGetWPCellMatPath(nativeAssetHandleKey.assetId, out var path))
					{
						AssetHandle value = (Macro.isForceSyncLoadAsset ? AzurAssets.LoadAssetSync<Material>(path) : AzurAssets.LoadAssetAsync<Material>(path, nativeAssetHandle.loadPriority));
						MatHandlesOf(nativeAssetHandleKey.streamingType).Add(nativeAssetHandleKey, value);
						_loadingMatNativeHandleKeyQueue.Enqueue(nativeAssetHandleKey);
					}
					else
					{
						_matNativeAssetHandles.Remove(nativeAssetHandleKey);
					}
					continue;
				}
				AssetHandle value2 = ((!Macro.isForceSyncLoadAsset) ? AzurAssets.LoadAssetAsyncVString<Material>(location, nativeAssetHandle.loadPriority) : AzurAssets.LoadAssetSyncVString<Material>(location));
				MatHandlesOf(nativeAssetHandleKey.streamingType).Add(nativeAssetHandleKey, value2);
				_loadingMatNativeHandleKeyQueue.Enqueue(nativeAssetHandleKey);
			}
			else
			{
				MJLog.LogError("[BRG] DispatchLoading _assetInfos.meshes size {0} ,{1} out of range", _sceneTotalMatCount, nativeAssetHandleKey.assetId);
			}
		}
	}

	private void DispatchMesh()
	{
		for (int num = PrepareDispatchBatch(ref _waitingMeshNativeHandleKeyList, ref meshBridges, _meshRequestLimit) - 1; num >= 0; num--)
		{
			NativeAssetHandleKey nativeAssetHandleKey = _waitingMeshNativeHandleKeyList.get_Item(num);
			_waitingMeshNativeHandleKeyList.RemoveAtSwapBack(num);
			if (_sceneTotalMeshCount > nativeAssetHandleKey.assetId || (nativeAssetHandleKey.streamingType == StreamingType.WPCell && _locationIndex.WPCellMeshCount > nativeAssetHandleKey.assetId))
			{
				if (!TryBeginDispatchAsset(nativeAssetHandleKey, _meshNativeAssetHandles, MeshHandlesOf(nativeAssetHandleKey.streamingType), "Mesh", out var nativeAssetHandle))
				{
					continue;
				}
				if (_runMode != RunMode.DebugWithAssets && !_locationIndex.IsMeshLocationValid(nativeAssetHandleKey))
				{
					_meshNativeAssetHandles.Remove(nativeAssetHandleKey);
					continue;
				}
				VString location = default;
				if (nativeAssetHandleKey.streamingType == StreamingType.Static)
				{
					location = _assetInfosSoData.meshes[nativeAssetHandleKey.assetId];
				}
				else if (nativeAssetHandleKey.streamingType == StreamingType.Aoi)
				{
					location = _brgProvider.GetMeshPath(nativeAssetHandleKey.assetId);
				}
				else if (nativeAssetHandleKey.streamingType == StreamingType.WPCell)
				{
					if (_locationIndex.TryGetWPCellMeshPath(nativeAssetHandleKey.assetId, out var path))
					{
						AssetHandle value = (Macro.isForceSyncLoadAsset ? AzurAssets.LoadAssetSync<Mesh>(path) : AzurAssets.LoadAssetAsync<Mesh>(path, nativeAssetHandle.loadPriority));
						MeshHandlesOf(nativeAssetHandleKey.streamingType).Add(nativeAssetHandleKey, value);
						_loadingMeshNativeHandleKeyQueue.Enqueue(nativeAssetHandleKey);
					}
					else
					{
						_meshNativeAssetHandles.Remove(nativeAssetHandleKey);
					}
					continue;
				}
				AssetHandle value2 = ((!Macro.isForceSyncLoadAsset) ? AzurAssets.LoadAssetAsyncVString<Mesh>(location, nativeAssetHandle.loadPriority) : AzurAssets.LoadAssetSyncVString<Mesh>(location));
				MeshHandlesOf(nativeAssetHandleKey.streamingType).Add(nativeAssetHandleKey, value2);
				_loadingMeshNativeHandleKeyQueue.Enqueue(nativeAssetHandleKey);
			}
			else
			{
				MJLog.LogError("[BRG] DispatchLoading _assetInfos.meshes size {0} ,{1} out of range", _sceneTotalMeshCount, nativeAssetHandleKey.assetId);
			}
		}
	}

	private void DispatchHlod()
	{
		int num = Math.Min(_waitingHlodNativeHandleKeyQueue.Count, _hlodRequestLimit);
		for (int i = 0; i < num; i++)
		{
			NativeAssetHandleKey nativeAssetHandleKey = _waitingHlodNativeHandleKeyQueue.Dequeue();
			NativeAssetHandle item;
			if (_assetInfosSoData.hlods.Length <= nativeAssetHandleKey.assetId)
			{
				MJLog.LogError("[BRG] DispatchLoading _assetInfos.meshes size {0} ,{1} out of range", _sceneTotalHlodCount, nativeAssetHandleKey.assetId);
			}
			else if (_hlodNativeAssetHandles.TryGetValue(nativeAssetHandleKey, out item) && item.loadState == LoadState.Pending && item.refCount > 0 && !_hlodHandles.ContainsKey(nativeAssetHandleKey))
			{
				item.loadState = LoadState.Loading;
				_hlodNativeAssetHandles.set_Item(nativeAssetHandleKey, item);
				if (!IsHlodAssetAvailable(nativeAssetHandleKey.assetId))
				{
					_hlodNativeAssetHandles.Remove(nativeAssetHandleKey);
					continue;
				}
				InstantiateHandle value = AzurAssets.InstantiateAsyncVString(_assetInfosSoData.hlods[nativeAssetHandleKey.assetId], goRoot, item.loadPriority);
				_hlodHandles.Add(nativeAssetHandleKey, value);
				_loadingHlodNativeHandleKeyQueue.Enqueue(nativeAssetHandleKey);
			}
		}
	}

	private void CheckLoaded()
	{
		CheckMatLoaded();
		CheckMeshLoaded();
		CheckHlodLoaded();
	}

	private void RemoveMaterialLoad(NativeAssetHandleKey key)
	{
		MatHandlesOf(key.streamingType).Remove(key);
		_matNativeAssetHandles.Remove(key);
	}

	private void RemoveLoadedMaterial(NativeAssetHandleKey key)
	{
		RemoveMaterialLoad(key);
		MatsOf(key.streamingType).Remove(key);
		if (key.streamingType == StreamingType.Static && (uint)key.assetId < (uint)_matArray.Length)
		{
			_matArray[key.assetId] = null;
		}
	}

	private void RemoveMeshLoad(NativeAssetHandleKey key)
	{
		MeshHandlesOf(key.streamingType).Remove(key);
		_meshNativeAssetHandles.Remove(key);
	}

	private void RemoveLoadedMesh(NativeAssetHandleKey key)
	{
		RemoveMeshLoad(key);
		MeshesOf(key.streamingType).Remove(key);
		if (key.streamingType == StreamingType.Static && (uint)key.assetId < (uint)_meshArray.Length)
		{
			_meshArray[key.assetId] = null;
		}
	}

	private void RegisterMaterialToRenderers(NativeAssetHandle nativeAssetHandle, Material asset)
	{
		if (nativeAssetHandle.streamingType == StreamingType.Static)
		{
			if (nativeAssetHandle.fade)
			{
				asset.EnableKeyword("_FADE_ON");
			}
			else
			{
				asset.DisableKeyword("_FADE_ON");
			}
			{
				foreach (BrgRenderer_FillAll brgRenderer in _brgRenderers)
				{
					if (LoaderConfigs.BrgUsingDefaultMat)
					{
						brgRenderer.ResgisterMat(nativeAssetHandle.assetId, defaultMat);
					}
					else
					{
						brgRenderer.ResgisterMat(nativeAssetHandle.assetId, asset);
					}
				}
				return;
			}
		}
		if (nativeAssetHandle.streamingType != StreamingType.Aoi)
		{
			return;
		}
		asset.EnableKeyword("_FADE_ON");
		foreach (BrgRenderer_FillAoi aoiBrgRenderer in _aoiBrgRenderers)
		{
			aoiBrgRenderer.ResgisterMat(nativeAssetHandle.assetId, asset);
		}
	}

	private void RegisterMeshToRenderers(NativeAssetHandle nativeAssetHandle, Mesh asset)
	{
		if (nativeAssetHandle.streamingType == StreamingType.Static)
		{
			foreach (BrgRenderer_FillAll brgRenderer in _brgRenderers)
			{
				brgRenderer.ResgisterMesh(nativeAssetHandle.assetId, asset);
			}
			return;
		}
		if (nativeAssetHandle.streamingType != StreamingType.Aoi)
		{
			return;
		}
		foreach (BrgRenderer_FillAoi aoiBrgRenderer in _aoiBrgRenderers)
		{
			aoiBrgRenderer.ResgisterMesh(nativeAssetHandle.assetId, asset);
		}
	}

	private void StoreLoadedMaterial(NativeAssetHandleKey key, NativeAssetHandle nativeAssetHandle, Material asset)
	{
		MatsOf(key.streamingType).Add(key, asset);
		if (key.streamingType == StreamingType.Static && (uint)key.assetId < (uint)_matArray.Length)
		{
			_matArray[key.assetId] = asset;
		}
		int[] texturePropertyNameIDs = asset.GetTexturePropertyNameIDs();
		foreach (int nameID in texturePropertyNameIDs)
		{
			Texture texture = asset.GetTexture(nameID);
			if (!(texture is Cubemap))
			{
				_ = texture is CubemapArray;
			}
		}
		nativeAssetHandle.loadState = LoadState.Loaded;
		_matNativeAssetHandles.set_Item(key, nativeAssetHandle);
		RegisterMaterialToRenderers(nativeAssetHandle, asset);
	}

	private void StoreLoadedMesh(NativeAssetHandleKey key, NativeAssetHandle nativeAssetHandle, Mesh asset)
	{
		MeshesOf(key.streamingType).Add(key, asset);
		if (key.streamingType == StreamingType.Static && (uint)key.assetId < (uint)_meshArray.Length)
		{
			_meshArray[key.assetId] = asset;
		}
		nativeAssetHandle.loadState = LoadState.Loaded;
		_meshNativeAssetHandles.set_Item(key, nativeAssetHandle);
		RegisterMeshToRenderers(nativeAssetHandle, asset);
	}

	private void CheckMatLoaded()
	{
		int count = _loadingMatNativeHandleKeyQueue.Count;
		for (int i = 0; i < count; i++)
		{
			NativeAssetHandleKey nativeAssetHandleKey = _loadingMatNativeHandleKeyQueue.Dequeue();
			if (!MatHandlesOf(nativeAssetHandleKey.streamingType).TryGetValue(nativeAssetHandleKey, out var value))
			{
				continue;
			}
			if ((value != null && value.IsDone) || _runMode == RunMode.DebugWithAssets)
			{
				if (!_matNativeAssetHandles.TryGetValue(nativeAssetHandleKey, out var item))
				{
					value.Release(15);
					RemoveMaterialLoad(nativeAssetHandleKey);
					continue;
				}
				if (item.refCount <= 0 || item.loadState == LoadState.Cancel || item.loadState == LoadState.Released)
				{
					value.Release(15);
					RemoveLoadedMaterial(nativeAssetHandleKey);
					continue;
				}
				Material material = null;
				material = value.GetAssetObject<Material>();
				if (EngineFeatureManager.IsEnabled(EngineFeature.BRGAssetDebug))
				{
					material.name = "BRGDebug_" + material.name;
				}
				if (material == null)
				{
					value?.Release(15);
					item.loadState = LoadState.Cancel;
					_matNativeAssetHandles.set_Item(nativeAssetHandleKey, item);
					RemoveMaterialLoad(nativeAssetHandleKey);
				}
				else if (!_matNativeAssetHandles.TryGetValue(nativeAssetHandleKey, out item) || item.refCount <= 0)
				{
					value.Release(15);
					RemoveLoadedMaterial(nativeAssetHandleKey);
				}
				else
				{
					StoreLoadedMaterial(nativeAssetHandleKey, item, material);
				}
			}
			else
			{
				_loadingMatNativeHandleKeyQueue.Enqueue(nativeAssetHandleKey);
			}
		}
	}

	public void UseDefaultMat(bool useDefaultMat)
	{
		RegisterMatHandles(_staticMatHandles);
		RegisterMatHandles(_aoiMatHandles);
		void RegisterMatHandles(Dictionary<NativeAssetHandleKey, AssetHandle> matHandles)
		{
			foreach (KeyValuePair<NativeAssetHandleKey, AssetHandle> matHandle in matHandles)
			{
				foreach (BrgRenderer_FillAll brgRenderer in _brgRenderers)
				{
					if (MatsOf(matHandle.Key.streamingType).TryGetValue(matHandle.Key, out var value))
					{
						if (useDefaultMat)
						{
							brgRenderer.ResgisterMat(matHandle.Key.assetId, defaultMat);
						}
						else
						{
							brgRenderer.ResgisterMat(matHandle.Key.assetId, value);
						}
					}
				}
			}
		}
	}

	public bool EnableMatFracture(int matId, bool enable)
	{
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = matId,
			assetType = AssetType.Mat,
			streamingType = StreamingType.Aoi
		};
		if (MatsOf(key.streamingType).TryGetValue(key, out var value))
		{
			if (enable)
			{
				value.EnableKeyword("_FRACTURE_ON");
			}
			else
			{
				value.DisableKeyword("_FRACTURE_ON");
			}
			return true;
		}
		return false;
	}

	private void CheckMeshLoaded()
	{
		int count = _loadingMeshNativeHandleKeyQueue.Count;
		for (int i = 0; i < count; i++)
		{
			NativeAssetHandleKey nativeAssetHandleKey = _loadingMeshNativeHandleKeyQueue.Dequeue();
			if (!MeshHandlesOf(nativeAssetHandleKey.streamingType).TryGetValue(nativeAssetHandleKey, out var value))
			{
				continue;
			}
			if ((value != null && value.IsDone) || _runMode == RunMode.DebugWithAssets)
			{
				if (!_meshNativeAssetHandles.TryGetValue(nativeAssetHandleKey, out var item))
				{
					value.Release(15);
					RemoveMeshLoad(nativeAssetHandleKey);
					continue;
				}
				if (item.refCount <= 0 || item.loadState == LoadState.Cancel || item.loadState == LoadState.Released)
				{
					value.Release(15);
					RemoveLoadedMesh(nativeAssetHandleKey);
					continue;
				}
				Mesh mesh = null;
				mesh = value.GetAssetObject<Mesh>();
				if (EngineFeatureManager.IsEnabled(EngineFeature.BRGAssetDebug))
				{
					mesh.name = "BRGDebug_" + mesh.name;
				}
				if (mesh == null)
				{
					value?.Release(15);
					item.loadState = LoadState.Cancel;
					_meshNativeAssetHandles.set_Item(nativeAssetHandleKey, item);
					RemoveMeshLoad(nativeAssetHandleKey);
				}
				else if (!_meshNativeAssetHandles.TryGetValue(nativeAssetHandleKey, out item) || item.refCount <= 0)
				{
					value.Release(15);
					RemoveLoadedMesh(nativeAssetHandleKey);
				}
				else
				{
					StoreLoadedMesh(nativeAssetHandleKey, item, mesh);
				}
			}
			else
			{
				_loadingMeshNativeHandleKeyQueue.Enqueue(nativeAssetHandleKey);
			}
		}
	}

	private void CheckHlodLoaded()
	{
		int count = _loadingHlodNativeHandleKeyQueue.Count;
		for (int i = 0; i < count; i++)
		{
			NativeAssetHandleKey nativeAssetHandleKey = _loadingHlodNativeHandleKeyQueue.Dequeue();
			if (!_hlodHandles.TryGetValue(nativeAssetHandleKey, out var value))
			{
				continue;
			}
			if ((value != null && value.IsDone) || _runMode == RunMode.DebugWithAssets)
			{
				if (!_hlodNativeAssetHandles.TryGetValue(nativeAssetHandleKey, out var item))
				{
					GameObject result = value.Result;
					value.Release(15);
					_hlodHandles.Remove(nativeAssetHandleKey);
					if (result != null)
					{
						UnityEngine.Object.Destroy(result);
					}
					continue;
				}
				if (item.refCount <= 0 || item.loadState == LoadState.Cancel || item.loadState == LoadState.Released)
				{
					GameObject result2 = value.Result;
					value.Release(15);
					_hlodHandles.Remove(nativeAssetHandleKey);
					_hlodNativeAssetHandles.Remove(nativeAssetHandleKey);
					_gos.Remove(nativeAssetHandleKey);
					if (result2 != null)
					{
						UnityEngine.Object.Destroy(result2);
					}
					continue;
				}
				GameObject gameObject = null;
				gameObject = value.Result;
				if (gameObject == null)
				{
					value?.Release(15);
					item.loadState = LoadState.Cancel;
					_hlodNativeAssetHandles.set_Item(nativeAssetHandleKey, item);
					_hlodHandles.Remove(nativeAssetHandleKey);
					_hlodNativeAssetHandles.Remove(nativeAssetHandleKey);
					continue;
				}
				if (!_hlodNativeAssetHandles.TryGetValue(nativeAssetHandleKey, out item) || item.refCount <= 0)
				{
					value.Release(15);
					_hlodHandles.Remove(nativeAssetHandleKey);
					_hlodNativeAssetHandles.Remove(nativeAssetHandleKey);
					if (gameObject != null)
					{
						UnityEngine.Object.Destroy(gameObject);
					}
					continue;
				}
				gameObject.transform.SetParent(goRoot, worldPositionStays: true);
				_gos.Add(nativeAssetHandleKey, gameObject);
				item.loadState = LoadState.Loaded;
				_hlodNativeAssetHandles.set_Item(nativeAssetHandleKey, item);
				if (!item.visible)
				{
					gameObject.SetActive(value: false);
				}
			}
			else
			{
				_loadingHlodNativeHandleKeyQueue.Enqueue(nativeAssetHandleKey);
			}
		}
	}

	public void ReleaseOrCancel(StreamingType streamingType, NativeList<int> matIds)
	{
	}

	public override void LateUpdate()
	{
	}

	private void UnregisterMaterialFromRenderers(NativeAssetHandle nativeAssetHandle)
	{
		if (nativeAssetHandle.streamingType == StreamingType.Static)
		{
			foreach (BrgRenderer_FillAll brgRenderer in _brgRenderers)
			{
				brgRenderer.UnregisterMat(nativeAssetHandle.assetId);
			}
			return;
		}
		if (nativeAssetHandle.streamingType != StreamingType.Aoi)
		{
			return;
		}
		foreach (BrgRenderer_FillAoi aoiBrgRenderer in _aoiBrgRenderers)
		{
			aoiBrgRenderer.UnregisterMat(nativeAssetHandle.assetId);
		}
	}

	private void UnregisterMeshFromRenderers(NativeAssetHandle nativeAssetHandle)
	{
		if (nativeAssetHandle.streamingType == StreamingType.Static)
		{
			foreach (BrgRenderer_FillAll brgRenderer in _brgRenderers)
			{
				brgRenderer.UnregisterMesh(nativeAssetHandle.assetId);
			}
			return;
		}
		if (nativeAssetHandle.streamingType != StreamingType.Aoi)
		{
			return;
		}
		foreach (BrgRenderer_FillAoi aoiBrgRenderer in _aoiBrgRenderers)
		{
			aoiBrgRenderer.UnregisterMesh(nativeAssetHandle.assetId);
		}
	}

	private void ReleaseMaterialAsset(NativeAssetHandle assetHandle, bool clean)
	{
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = assetHandle.assetId,
			assetType = AssetType.Mat,
			streamingType = assetHandle.streamingType
		};
		if (!_matNativeAssetHandles.TryGetValue(key, out var item))
		{
			return;
		}
		if (clean)
		{
			item.refCount = 0;
		}
		_matNativeAssetHandles.set_Item(key, item);
		if (item.refCount <= 0)
		{
			if (MatHandlesOf(key.streamingType).TryGetValue(key, out var value))
			{
				UnregisterMaterialFromRenderers(item);
				value?.Release(15);
			}
			RemoveLoadedMaterial(key);
		}
	}

	private void ReleaseMeshAsset(NativeAssetHandle assetHandle, bool clean)
	{
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = assetHandle.assetId,
			assetType = AssetType.Mesh,
			streamingType = assetHandle.streamingType
		};
		if (!_meshNativeAssetHandles.TryGetValue(key, out var item))
		{
			return;
		}
		if (clean)
		{
			item.refCount = 0;
		}
		_meshNativeAssetHandles.set_Item(key, item);
		if (item.refCount <= 0)
		{
			if (MeshHandlesOf(key.streamingType).TryGetValue(key, out var value))
			{
				UnregisterMeshFromRenderers(item);
				value?.Release(15);
			}
			RemoveLoadedMesh(key);
		}
	}

	private void ReleaseAsset(NativeAssetHandle assetHandle, bool clean = false)
	{
		if (assetHandle.streamingType == StreamingType.Static || assetHandle.streamingType == StreamingType.Aoi)
		{
			if (assetHandle.assetType == AssetType.Mat)
			{
				ReleaseMaterialAsset(assetHandle, clean);
			}
			else
			{
				ReleaseMeshAsset(assetHandle, clean);
			}
		}
	}

	public bool GetPrefab(StreamingType streamingType, int hlodId, out GameObject hlod)
	{
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = hlodId,
			assetType = AssetType.Prefab,
			streamingType = streamingType
		};
		return _gos.TryGetValue(key, out hlod);
	}

	public void SetPrefabVisible(StreamingType streamingType, int hlodId, bool visible)
	{
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = hlodId,
			assetType = AssetType.Prefab,
			streamingType = streamingType
		};
		if (_hlodNativeAssetHandles.TryGetValue(key, out var item))
		{
			item.visible = visible;
			_hlodNativeAssetHandles.set_Item(key, item);
			if (_gos.TryGetValue(key, out var value) && value != null)
			{
				value.SetActive(visible);
			}
		}
	}

	public void ReleaseHlod(NativeList<int3> hlodIds)
	{
		foreach (int3 item in hlodIds)
		{
			int hlodId = _hlodIdxesMap.get_Item(item);
			ReleasePrefab(StreamingType.Hlod, hlodId);
		}
	}

	public void DebugReleaseAssetRequest(StreamingType streamingType, AssetType assetType, int assetId)
	{
		if (assetType == AssetType.Prefab || assetType == AssetType.Hlod)
		{
			ReleasePrefab(streamingType, assetId);
			return;
		}
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = assetId,
			assetType = assetType,
			streamingType = streamingType
		};
		NativeParallelHashMap<NativeAssetHandleKey, NativeAssetHandle> nativeParallelHashMap = ((assetType == AssetType.Mat) ? _matNativeAssetHandles : _meshNativeAssetHandles);
		if (!nativeParallelHashMap.IsCreated || !nativeParallelHashMap.TryGetValue(key, out var item))
		{
			return;
		}
		item.refCount--;
		if (item.refCount <= 0)
		{
			if (item.loadState == LoadState.Loaded || item.loadState == LoadState.WaitingRelease)
			{
				nativeParallelHashMap.set_Item(key, item);
				ReleaseAsset(item);
				return;
			}
			if (item.loadState == LoadState.Loading)
			{
				item.loadState = LoadState.Released;
			}
			else if (item.loadState == LoadState.Pending)
			{
				item.loadState = LoadState.Cancel;
			}
		}
		nativeParallelHashMap.set_Item(key, item);
	}

	public void ReleasePrefab(StreamingType streamingType, int hlodId, bool clean = false)
	{
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = hlodId,
			assetType = AssetType.Prefab,
			streamingType = streamingType
		};
		if (!_hlodNativeAssetHandles.TryGetValue(key, out var item))
		{
			return;
		}
		if (clean)
		{
			item.refCount = 0;
		}
		else
		{
			item.refCount--;
		}
		_hlodNativeAssetHandles.set_Item(key, item);
		if (item.refCount > 0)
		{
			return;
		}
		if (_hlodHandles.TryGetValue(key, out var value))
		{
			value?.Release(15);
		}
		_hlodHandles.Remove(key);
		if (_gos.TryGetValue(key, out var value2))
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(value2);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(value2);
			}
		}
		_gos.Remove(key);
		_hlodNativeAssetHandles.Remove(key);
	}

	public override void Reset()
	{
		NativeArray<NativeAssetHandle> arr = _matNativeAssetHandles.GetValueArray(Allocator.Temp);
		foreach (NativeAssetHandle item in arr)
		{
			ReleaseAsset(item, clean: true);
		}
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
		arr = _meshNativeAssetHandles.GetValueArray(Allocator.Temp);
		foreach (NativeAssetHandle item2 in arr)
		{
			ReleaseAsset(item2, clean: true);
		}
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
		arr = _hlodNativeAssetHandles.GetValueArray(Allocator.Temp);
		foreach (NativeAssetHandle item3 in arr)
		{
			ReleasePrefab(item3.streamingType, item3.assetId, clean: true);
		}
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref _matNativeAssetHandles);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref _meshNativeAssetHandles);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref _hlodNativeAssetHandles);
		_matNativeAssetHandles = default;
		_meshNativeAssetHandles = default;
		_hlodNativeAssetHandles = default;
		_locationIndex.ClearPrecomputedLocations();
		_staticMatHandles.Clear();
		_aoiMatHandles.Clear();
		_staticMeshHandles.Clear();
		_aoiMeshHandles.Clear();
		_hlodHandles.Clear();
		UnityContainerUtils.SafeDispose(ref _waitingMatNativeHandleKeyList);
		UnityContainerUtils.SafeDispose(ref _waitingMeshNativeHandleKeyList);
		UnityContainerUtils.SafeDispose(ref _waitingHlodNativeHandleKeyQueue);
		UnityContainerUtils.SafeDispose(ref _loadingMatNativeHandleKeyQueue);
		UnityContainerUtils.SafeDispose(ref _loadingMeshNativeHandleKeyQueue);
		UnityContainerUtils.SafeDispose(ref _loadingHlodNativeHandleKeyQueue);
		UnityContainerUtils.SafeDispose(ref _releaseAssetNativeHandleKeyQueue);
		_staticMats.Clear();
		_aoiMats.Clear();
		_matArray = null;
		_staticMeshes.Clear();
		_aoiMeshes.Clear();
		_meshArray = null;
		_gos.Clear();
		NativeTaggedDisposeExtensions.DisposeWithStat(ref matBridges);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref meshBridges);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref aoiMatBridges);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref aoiMeshBridges);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref hlodBridges);
		UnityContainerUtils.SafeDispose(ref _hlodIdxesMap);
		if (_aoiUpdatedAssetsHandles.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _aoiUpdatedAssetsHandles);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _aoiRemoveAssetsHandles);
		}
		if (_prefabUpdatedAssetsHandles.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _prefabUpdatedAssetsHandles);
		}
		if (_prefabRemoveAssetsHandles.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _prefabRemoveAssetsHandles);
		}
		_prefabRequestInProgress = false;
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(defaultMesh);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(defaultMesh);
		}
		defaultMesh = null;
		AssetManager.Instance.DestroyNewAsset(defaultMat);
		defaultMat = null;
		_materialShaderRemapper.Clear();
		_brgRenderers.Clear();
		_aoiBrgRenderers.Clear();
		if (null != goRoot)
		{
			UnityEngine.Object.DestroyImmediate(goRoot.gameObject);
			goRoot = null;
		}
	}

	public override void Dispose()
	{
		Reset();
		Cleared = true;
	}

	public (bool, Material) GetAoiMat(int matId)
	{
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = matId,
			assetType = AssetType.Mat,
			streamingType = StreamingType.Aoi
		};
		if (MatsOf(key.streamingType).TryGetValue(key, out var value))
		{
			return (true, value);
		}
		return (false, defaultMat);
	}

	public BatchMaterialID RemappingMatsShaders(BatchRendererGroup brg, int matId, BatchMaterialID batchMatId)
	{
		NativeAssetHandleKey key = new NativeAssetHandleKey
		{
			assetId = matId,
			assetType = AssetType.Mat,
			streamingType = StreamingType.Static
		};
		Dictionary<NativeAssetHandleKey, Material> materials = MatsOf(key.streamingType);
		return _materialShaderRemapper.RemapMaterial(brg, materials, key, batchMatId);
	}

	public void RemappingMatsShaders()
	{
		_materialShaderRemapper.RemapShaders(_staticMats);
		_materialShaderRemapper.RemapShaders(_aoiMats);
	}

	public void RemappingMatsSimpleShader()
	{
		_materialShaderRemapper.ApplySimpleShader(_staticMats);
		_materialShaderRemapper.ApplySimpleShader(_aoiMats);
	}

	public void ReplaceOthers()
	{
		_materialShaderRemapper.ReplaceOthers();
	}

	public void ReplaceOthersShader()
	{
		_materialShaderRemapper.ReplaceOthersShader();
	}

	public void ReplaceOthersSimple()
	{
		_materialShaderRemapper.ReplaceOthersSimple();
	}

	public void ReplaceOthersSimpleShader()
	{
		_materialShaderRemapper.ReplaceOthersSimpleShader();
	}
}
