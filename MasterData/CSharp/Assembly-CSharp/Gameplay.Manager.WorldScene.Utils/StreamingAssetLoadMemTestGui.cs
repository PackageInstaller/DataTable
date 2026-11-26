using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using AzurEngine.Streaming.AssetsLoader;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.Utils;
using Lens.Framework;
using Unity.Collections;
using UnityEngine;
using YooAsset;

namespace Gameplay.Manager.WorldScene.Utils;

internal class StreamingAssetLoadMemTestGui : MonoBehaviour
{
	private enum LoadMode
	{
		Direct,
		AssetsLoader
	}

	private class HlodLoadItem
	{
		public AssetHandle assetHandle;

		public GameObject instance;

		public bool instanceCreated;
	}

	private const string AssetLoadMemTestSceneName = "unity_neutralfield_art";

	private readonly List<AssetHandle> _meshHandles = new List<AssetHandle>();

	private readonly List<AssetHandle> _matHandles = new List<AssetHandle>();

	private readonly List<HlodLoadItem> _hlodItems = new List<HlodLoadItem>();

	private readonly List<int> _loaderMeshIds = new List<int>();

	private readonly List<int> _loaderMatIds = new List<int>();

	private readonly List<int> _loaderHlodIds = new List<int>();

	private AssetInfosSOData _assetInfosSoData;

	private Transform _hlodRoot;

	private string _statusText = "未加载";

	private LoadMode _loadMode;

	private bool _loading;

	private bool _loaderRequestsActive;

	private void OnGUI()
	{
		if (GUI.Button(new Rect(12f, 12f, 150f, 28f), GetModeButtonText()))
		{
			ToggleLoadMode();
		}
		if (GUI.Button(new Rect(168f, 12f, 96f, 28f), "加载测试"))
		{
			StartLoadTest();
		}
		if (GUI.Button(new Rect(168f + 96f + 6f, 12f, 96f, 28f), "释放测试"))
		{
			ReleaseAll();
		}
		GUI.Label(new Rect(12f, 46f, 520f, 64f), GetProgressText());
	}

	private void Update()
	{
		if (_loading)
		{
			if (_loadMode == LoadMode.Direct)
			{
				UpdateHlodInstantiates();
			}
			_statusText = BuildProgressText();
		}
	}

	private void StartLoadTest()
	{
		ReleaseAll();
		_assetInfosSoData = LoadAssetInfos();
		if (_assetInfosSoData == null)
		{
			_statusText = "assetInfos 加载失败";
		}
		else if (_loadMode == LoadMode.AssetsLoader)
		{
			StartAssetsLoaderLoadTest(_assetInfosSoData);
		}
		else
		{
			StartDirectLoadTest(_assetInfosSoData);
		}
	}

	private void ToggleLoadMode()
	{
		if (!_loading)
		{
			ReleaseAll();
			_loadMode = ((_loadMode == LoadMode.Direct) ? LoadMode.AssetsLoader : LoadMode.Direct);
			_statusText = "未加载";
		}
	}

	private string GetModeButtonText()
	{
		if (_loadMode != LoadMode.Direct)
		{
			return "模式: AssetsLoader";
		}
		return "模式: Direct";
	}

	private void StartDirectLoadTest(AssetInfosSOData assetInfos)
	{
		LoadHalfAssets(assetInfos.meshes, (string path) =>
		{
			_meshHandles.Add(AzurAssets.LoadAssetAsync<Mesh>(path));
		});
		LoadHalfAssets(assetInfos.mats, (string path) =>
		{
			_matHandles.Add(AzurAssets.LoadAssetAsync<Material>(path));
		});
		LoadHalfAssets(assetInfos.hlods, (string path) =>
		{
			_hlodItems.Add(new HlodLoadItem
			{
				assetHandle = AzurAssets.LoadAssetAsync<GameObject>(path)
			});
		});
		_loading = true;
		_statusText = BuildProgressText();
	}

	private void StartAssetsLoaderLoadTest(AssetInfosSOData assetInfos)
	{
		AssetsLoader assetsLoader = Singleton<AssetsLoader>.Get();
		if (!assetsLoader.IsInitialized)
		{
			_statusText = "AssetsLoader 未初始化，先进入对应场景或开启 BRG";
			return;
		}
		if (!string.Equals(assetsLoader.SceneName, "unity_neutralfield_art", StringComparison.Ordinal))
		{
			_statusText = string.Format("AssetsLoader 当前场景: {0}\n测试资源场景: {1}", assetsLoader.SceneName, "unity_neutralfield_art");
			return;
		}
		CollectHalfValidIndexes(assetInfos.meshes, _loaderMeshIds);
		CollectHalfValidIndexes(assetInfos.mats, _loaderMatIds);
		CollectHalfValidIndexes(assetInfos.hlods, _loaderHlodIds);
		PushAssetsLoaderRequests(assetsLoader, _loaderMeshIds, AssetType.Mesh);
		PushAssetsLoaderRequests(assetsLoader, _loaderMatIds, AssetType.Mat);
		PushAssetsLoaderPrefabRequests(assetsLoader, _loaderHlodIds);
		_loaderRequestsActive = true;
		_loading = true;
		_statusText = BuildProgressText();
	}

	public void ReleaseAll()
	{
		for (int i = 0; i < _hlodItems.Count; i++)
		{
			HlodLoadItem hlodLoadItem = _hlodItems.get_Item(i);
			if (hlodLoadItem.instance != null)
			{
				UnityEngine.Object.Destroy(hlodLoadItem.instance);
			}
			hlodLoadItem.assetHandle?.Release();
		}
		for (int j = 0; j < _meshHandles.Count; j++)
		{
			_meshHandles.get_Item(j)?.Release();
		}
		for (int k = 0; k < _matHandles.Count; k++)
		{
			_matHandles.get_Item(k)?.Release();
		}
		_meshHandles.Clear();
		_matHandles.Clear();
		_hlodItems.Clear();
		ReleaseAssetsLoaderRequests();
		_loaderMeshIds.Clear();
		_loaderMatIds.Clear();
		_loaderHlodIds.Clear();
		if (_hlodRoot != null)
		{
			UnityEngine.Object.Destroy(_hlodRoot.gameObject);
			_hlodRoot = null;
		}
		_loading = false;
		_statusText = "已释放";
	}

	private static AssetInfosSOData LoadAssetInfos()
	{
		return SODataManager.GetSOData<AssetInfosSOData>(StreamingDataPath.AssetInfoPath("Standalone", "unity_neutralfield_art"));
	}

	private static void LoadHalfAssets(VString[] paths, Action<string> load)
	{
		int num = paths?.Length ?? 0;
		int num2 = num / 2;
		if (num2 <= 0)
		{
			return;
		}
		List<int> list = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			if (paths[i].isValid)
			{
				list.Add(i);
			}
		}
		Shuffle(list);
		num2 = Mathf.Min(num2, list.Count);
		for (int j = 0; j < num2; j++)
		{
			string value = paths[list.get_Item(j)].value;
			if (!string.IsNullOrEmpty(value))
			{
				load(value);
			}
		}
	}

	private static void CollectHalfValidIndexes(VString[] paths, List<int> indexes)
	{
		indexes.Clear();
		int num = paths?.Length ?? 0;
		int num2 = num / 2;
		if (num2 <= 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			if (paths[i].isValid && !string.IsNullOrEmpty(paths[i].value))
			{
				indexes.Add(i);
			}
		}
		Shuffle(indexes);
		num2 = Mathf.Min(num2, indexes.Count);
		if (indexes.Count > num2)
		{
			indexes.RemoveRange(num2, indexes.Count - num2);
		}
	}

	private static void PushAssetsLoaderRequests(AssetsLoader loader, List<int> assetIds, AssetType assetType)
	{
		if (assetIds.Count == 0)
		{
			return;
		}
		LoadPriority priority = AssetLoadPriority.GetPriority("Scene_Size");
		using NativeList<int> nativeList = new NativeList<int>(assetIds.Count, Allocator.TempJob);
		for (int i = 0; i < assetIds.Count; i++)
		{
			int value = assetIds.get_Item(i);
			NativeArray<AssetBridge> nativeArray = ((assetType == AssetType.Mat) ? loader.matBridges : loader.meshBridges);
			if ((uint)value < (uint)nativeArray.Length)
			{
				AssetBridge value2 = nativeArray.get_Item(value);
				value2.requestCount++;
				if (value2.priority < priority)
				{
					value2.priority = priority;
				}
				nativeArray.set_Item(value, value2);
				nativeList.Add(in value);
			}
		}
		if (nativeList.Length != 0)
		{
			if (assetType == AssetType.Mat)
			{
				loader.PushMatRequestsWithBridge(StreamingType.Static, nativeList);
			}
			else
			{
				loader.PushMeshRequestsWithBridge(StreamingType.Static, nativeList);
			}
		}
	}

	private static void PushAssetsLoaderPrefabRequests(AssetsLoader loader, List<int> hlodIds)
	{
		if (hlodIds.Count == 0)
		{
			return;
		}
		using NativeList<int> hlodIds2 = new NativeList<int>(hlodIds.Count, Allocator.TempJob);
		for (int i = 0; i < hlodIds.Count; i++)
		{
			int value = hlodIds.get_Item(i);
			if ((uint)value < (uint)loader.GetSceneHlodCount())
			{
				hlodIds2.Add(in value);
			}
		}
		if (hlodIds2.Length > 0)
		{
			loader.PushPrefabRequests(StreamingType.Hlod, hlodIds2);
		}
	}

	private void ReleaseAssetsLoaderRequests()
	{
		if (!_loaderRequestsActive)
		{
			return;
		}
		AssetsLoader assetsLoader = Singleton<AssetsLoader>.Get();
		if (assetsLoader.IsInitialized)
		{
			for (int i = 0; i < _loaderHlodIds.Count; i++)
			{
				assetsLoader.ReleasePrefab(StreamingType.Hlod, _loaderHlodIds.get_Item(i));
			}
			for (int j = 0; j < _loaderMeshIds.Count; j++)
			{
				assetsLoader.DebugReleaseAssetRequest(StreamingType.Static, AssetType.Mesh, _loaderMeshIds.get_Item(j));
			}
			for (int k = 0; k < _loaderMatIds.Count; k++)
			{
				assetsLoader.DebugReleaseAssetRequest(StreamingType.Static, AssetType.Mat, _loaderMatIds.get_Item(k));
			}
		}
		_loaderRequestsActive = false;
	}

	private static void Shuffle(List<int> indexes)
	{
		for (int num = indexes.Count - 1; num > 0; num--)
		{
			int index = UnityEngine.Random.Range(0, num + 1);
			int value = indexes.get_Item(num);
			indexes.set_Item(num, indexes.get_Item(index));
			indexes.set_Item(index, value);
		}
	}

	private void UpdateHlodInstantiates()
	{
		for (int i = 0; i < _hlodItems.Count; i++)
		{
			HlodLoadItem hlodLoadItem = _hlodItems.get_Item(i);
			if (hlodLoadItem.instanceCreated || hlodLoadItem.assetHandle == null || !hlodLoadItem.assetHandle.IsDone)
			{
				continue;
			}
			if (hlodLoadItem.assetHandle.Status != EOperationStatus.Succeed)
			{
				hlodLoadItem.instanceCreated = true;
				continue;
			}
			GameObject assetObject = hlodLoadItem.assetHandle.GetAssetObject<GameObject>();
			if (assetObject != null)
			{
				hlodLoadItem.instance = UnityEngine.Object.Instantiate(assetObject, GetHlodRoot());
			}
			hlodLoadItem.instanceCreated = true;
		}
	}

	private Transform GetHlodRoot()
	{
		if (_hlodRoot != null)
		{
			return _hlodRoot;
		}
		GameObject gameObject = new GameObject("[AssetLoadMemTestHlodRoot]");
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		_hlodRoot = gameObject.transform;
		return _hlodRoot;
	}

	private string GetProgressText()
	{
		if (_loading)
		{
			return BuildProgressText();
		}
		return _statusText;
	}

	private string BuildProgressText()
	{
		if (_loadMode == LoadMode.AssetsLoader)
		{
			return BuildAssetsLoaderProgressText();
		}
		int num = CountDone(_meshHandles);
		int num2 = CountDone(_matHandles);
		int num3 = CountHlodDone();
		int num4 = num + num2 + num3;
		int num5 = _meshHandles.Count + _matHandles.Count + _hlodItems.Count;
		if (num5 == 0)
		{
			return "没有可加载资源";
		}
		if (num4 == num5)
		{
			_loading = false;
		}
		return $"加载进度: {num4}/{num5} ({(float)num4 / (float)num5:P0})\nMesh {num}/{_meshHandles.Count}  Mat {num2}/{_matHandles.Count}  HLOD {num3}/{_hlodItems.Count}";
	}

	private string BuildAssetsLoaderProgressText()
	{
		int num = CountAssetsLoaderDone(_loaderMeshIds, AssetType.Mesh);
		int num2 = CountAssetsLoaderDone(_loaderMatIds, AssetType.Mat);
		int num3 = CountAssetsLoaderHlodDone(_loaderHlodIds);
		int num4 = num + num2 + num3;
		int num5 = _loaderMeshIds.Count + _loaderMatIds.Count + _loaderHlodIds.Count;
		if (num5 == 0)
		{
			return "没有可加载资源";
		}
		if (num4 == num5)
		{
			_loading = false;
		}
		return $"加载进度(AssetsLoader): {num4}/{num5} ({(float)num4 / (float)num5:P0})\nMesh {num}/{_loaderMeshIds.Count}  Mat {num2}/{_loaderMatIds.Count}  HLOD {num3}/{_loaderHlodIds.Count}";
	}

	private static int CountDone(List<AssetHandle> handles)
	{
		int num = 0;
		for (int i = 0; i < handles.Count; i++)
		{
			if (handles.get_Item(i) == null || handles.get_Item(i).IsDone)
			{
				num++;
			}
		}
		return num;
	}

	private int CountHlodDone()
	{
		int num = 0;
		for (int i = 0; i < _hlodItems.Count; i++)
		{
			HlodLoadItem hlodLoadItem = _hlodItems.get_Item(i);
			if (hlodLoadItem.instanceCreated)
			{
				num++;
			}
			else if (hlodLoadItem.assetHandle == null || (hlodLoadItem.assetHandle.IsDone && hlodLoadItem.assetHandle.Status != EOperationStatus.Succeed))
			{
				num++;
			}
		}
		return num;
	}

	private static int CountAssetsLoaderDone(List<int> assetIds, AssetType assetType)
	{
		AssetsLoader assetsLoader = Singleton<AssetsLoader>.Get();
		if (!assetsLoader.IsInitialized)
		{
			return assetIds.Count;
		}
		NativeParallelHashMap<NativeAssetHandleKey, NativeAssetHandle> nativeParallelHashMap = ((assetType == AssetType.Mat) ? assetsLoader.MatNativeAssetHandles : assetsLoader.MeshNativeAssetHandles);
		int num = 0;
		for (int i = 0; i < assetIds.Count; i++)
		{
			int assetId = assetIds.get_Item(i);
			NativeAssetHandleKey key = new NativeAssetHandleKey
			{
				assetId = assetId,
				assetType = assetType,
				streamingType = StreamingType.Static
			};
			if (!nativeParallelHashMap.IsCreated || !nativeParallelHashMap.TryGetValue(key, out var item))
			{
				num++;
			}
			else if (item.loadState == LoadState.Loaded || item.loadState == LoadState.Cancel || item.loadState == LoadState.Released)
			{
				num++;
			}
		}
		return num;
	}

	private static int CountAssetsLoaderHlodDone(List<int> hlodIds)
	{
		AssetsLoader assetsLoader = Singleton<AssetsLoader>.Get();
		if (!assetsLoader.IsInitialized)
		{
			return hlodIds.Count;
		}
		int num = 0;
		for (int i = 0; i < hlodIds.Count; i++)
		{
			int hlodId = hlodIds.get_Item(i);
			if (assetsLoader.GetPrefab(StreamingType.Hlod, hlodId, out var _) || assetsLoader.IsPrefabLoaded(hlodId) || !assetsLoader.IsHlodInAssetPipeline(hlodId))
			{
				num++;
			}
		}
		return num;
	}

	private void OnDestroy()
	{
		ReleaseAll();
		StreamingDebugCmds.OnAssetLoadMemTestGuiDestroyed(this);
	}
}
