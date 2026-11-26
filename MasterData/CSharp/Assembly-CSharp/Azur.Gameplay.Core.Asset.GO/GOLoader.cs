using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.Core.Asset.GO;

public class GOLoader : IDisposable, IClass
{
	private class GOInsPool : IClass
	{
		private struct GOInsInfo(GameObject gameObject, uint instanceId, float addTime)
		{
			public GameObject gameObject = gameObject;

			public uint instanceId = instanceId;

			public float addTime = addTime;
		}

		private struct GOInsLoadingInfo
		{
			public long coroutineId;

			public bool isCoroutineEnd;
		}

		private GOLoader m_Loader;

		private AssetOperation m_Operation;

		private List<KeyValuePair<InstantiateOperation, Action<AsyncOperationBase>>> m_InstantiateOperations;

		private List<GOInsInfo> m_Caches;

		private List<GOInsInfo> m_Usings;

		private Dictionary<uint, GOInsLoadingInfo> m_LoadingInfos;

		public uint objIndex { get; set; }

		public int version { get; set; }

		internal string path { get; private set; }

		internal int maxCacheCount { get; private set; }

		internal int minKeepCount { get; private set; }

		internal float prefabDisposeCacheDuration { get; private set; }

		internal bool isOpened { get; private set; }

		internal void Init(string path, GOLoader loader)
		{
			this.path = path;
			maxCacheCount = -1;
			minKeepCount = -1;
			prefabDisposeCacheDuration = -1f;
			isOpened = true;
			m_Loader = loader;
			m_Operation = default;
			if (m_InstantiateOperations == null)
			{
				m_InstantiateOperations = new List<KeyValuePair<InstantiateOperation, Action<AsyncOperationBase>>>();
			}
			if (m_Caches == null)
			{
				m_Caches = new List<GOInsInfo>();
			}
			if (m_Usings == null)
			{
				m_Usings = new List<GOInsInfo>();
			}
			if (m_LoadingInfos == null)
			{
				m_LoadingInfos = new Dictionary<uint, GOInsLoadingInfo>();
			}
		}

		void IClass.OnReset()
		{
			if (path == null)
			{
				return;
			}
			foreach (KeyValuePair<uint, GOInsLoadingInfo> loadingInfo in m_LoadingInfos)
			{
				RemoveInstanceId(loadingInfo.Key);
				GOInsLoadingInfo value = loadingInfo.Value;
				if (value.coroutineId > 0 && !value.isCoroutineEnd)
				{
					CoroutineManager.Stop(loadingInfo.Value.coroutineId);
				}
			}
			foreach (GOInsInfo cache in m_Caches)
			{
				if (cache.gameObject != null)
				{
					UnityEngine.Object.Destroy(cache.gameObject);
				}
			}
			int num = 0;
			foreach (GOInsInfo @using in m_Usings)
			{
				RemoveInstanceId(@using.instanceId);
				if (@using.gameObject != null)
				{
					num++;
					UnityEngine.Object.Destroy(@using.gameObject);
				}
			}
			_ = 0;
			m_Caches.Clear();
			m_Usings.Clear();
			m_LoadingInfos.Clear();
			m_Operation.Dispose((prefabDisposeCacheDuration >= 0f) ? prefabDisposeCacheDuration : m_Loader.setting.prefabDisposeCacheDuration);
			if (m_InstantiateOperations != null)
			{
				foreach (KeyValuePair<InstantiateOperation, Action<AsyncOperationBase>> instantiateOperation in m_InstantiateOperations)
				{
					instantiateOperation.Key.Completed -= instantiateOperation.Value;
					instantiateOperation.Key.Cancel();
					instantiateOperation.Key.DestroyResult();
				}
				m_InstantiateOperations.Clear();
			}
			path = null;
			maxCacheCount = -1;
			minKeepCount = -1;
			prefabDisposeCacheDuration = -1f;
			isOpened = true;
			m_Loader = null;
		}

		internal void SetMaxCacheCount(int count)
		{
			maxCacheCount = count;
		}

		internal void SetMinKeepCount(int count)
		{
			minKeepCount = count;
		}

		internal void SetPrefabDisposeCacheDuration(float cacheDuration)
		{
			prefabDisposeCacheDuration = cacheDuration;
		}

		internal void SetIsOpened(bool value)
		{
			isOpened = value;
		}

		internal int GetCachedGoCount()
		{
			return m_Caches.Count;
		}

		internal int GetUsingCount()
		{
			return m_Usings.Count;
		}

		private GameObject GetFromPool()
		{
			while (m_Caches.Count > 0)
			{
				GameObject gameObject = m_Caches.get_Item(0).gameObject;
				m_Caches.RemoveAt(0);
				if (gameObject != null)
				{
					return gameObject;
				}
			}
			return null;
		}

		private void AddInstanceId(uint instanceId, string loaderName, string assetPath)
		{
			PrefabManager.Instance.AddLoaderInstanceId(instanceId, loaderName, assetPath);
		}

		private void RemoveInstanceId(uint instanceId)
		{
			PrefabManager.Instance.RemoveLoaderInstanceId(instanceId);
		}

		private PrefabInstance OnSpawn(GameObject go, Transform parent, bool defaultActive, uint instanceId, bool setOriginAnchoredPosition)
		{
			PrefabInstance orAddComponent = go.GetOrAddComponent<PrefabInstance>();
			orAddComponent.InitInstance(instanceId, path, m_Loader.name);
			m_Usings.Add(new GOInsInfo(go, instanceId, Time.time));
			if (parent != null && go.transform.parent != parent)
			{
				go.transform.SetParent(parent);
			}
			if (go.activeSelf != defaultActive)
			{
				go.SetActive(defaultActive);
			}
			if (setOriginAnchoredPosition)
			{
				GameObject asset = m_Operation.GetAsset<GameObject>();
				if (asset != null)
				{
					RectTransform component = asset.GetComponent<RectTransform>();
					if (component != null)
					{
						RectTransform component2 = go.GetComponent<RectTransform>();
						if (component2 != null)
						{
							component2.anchoredPosition3D = component.anchoredPosition3D;
						}
					}
				}
			}
			Action<GameObject> onSpawn = m_Loader.setting.onSpawn;
			if (onSpawn != null)
			{
				onSpawn(go);
				return orAddComponent;
			}
			return orAddComponent;
		}

		internal GameObject Spawn(uint instanceId, Transform parent = null, bool defaultActive = true, EAssetOperationModule operationModule = EAssetOperationModule.GOLoader, bool setOriginAnchoredPosition = false)
		{
			AddInstanceId(instanceId, m_Loader.name, path);
			GameObject fromPool = GetFromPool();
			if (fromPool != null)
			{
				OnSpawn(fromPool, parent, defaultActive, instanceId, setOriginAnchoredPosition);
				return fromPool;
			}
			if (!m_Operation.IsValid)
			{
				m_Operation = AssetManager.Instance.LoadAssetSync<GameObject>(path, operationModule);
			}
			if (m_Operation.IsValid)
			{
				fromPool = m_Operation.GetAssetHandleWrapper().Handle.InstantiateSync(parent);
				if (fromPool != null)
				{
					OnSpawn(fromPool, parent, defaultActive, instanceId, setOriginAnchoredPosition);
					return fromPool;
				}
				MJLog.LogError("InstantiateSync go is null {0}", path, ELogModule.Prefab);
			}
			RemoveInstanceId(instanceId);
			return null;
		}

		internal void SpawnAsync(uint instanceId, Action<uint, GameObject> callback = null, Transform parent = null, bool defaultActive = true, EAssetOperationModule operationModule = EAssetOperationModule.GOLoader, LoadPriority priority = LoadPriority.High, bool instantiateAsync = false, bool setOriginAnchoredPosition = false, bool loadPrefabSync = false, bool isUI = false)
		{
			GOInsLoadingInfo value = new GOInsLoadingInfo
			{
				coroutineId = 0L,
				isCoroutineEnd = false
			};
			m_LoadingInfos.Add(instanceId, value);
			AddInstanceId(instanceId, m_Loader.name, path);
			long coroutineId = CoroutineManager.Start(SpawnAsyncInternal(instanceId, callback, parent, defaultActive, operationModule, priority, instantiateAsync, setOriginAnchoredPosition, loadPrefabSync, isUI));
			value.coroutineId = coroutineId;
			m_LoadingInfos.set_Item(instanceId, value);
		}

		private IEnumerator SpawnAsyncInternal(uint instanceId, Action<uint, GameObject> callback = null, Transform parent = null, bool defaultActive = true, EAssetOperationModule operationModule = EAssetOperationModule.GOLoader, LoadPriority priority = LoadPriority.High, bool instantiateAsync = false, bool setOriginAnchoredPosition = false, bool loadPrefabSync = false, bool isUI = false)
		{
			yield return new WaitForEndOfFrame();
			if (m_LoadingInfos.TryGetValue(instanceId, out var value))
			{
				value.isCoroutineEnd = true;
				m_LoadingInfos.set_Item(instanceId, value);
			}
			GameObject fromPool = GetFromPool();
			if (fromPool != null)
			{
				if (m_LoadingInfos.Remove(instanceId))
				{
					PrefabInstance prefabInstance = OnSpawn(fromPool, parent, defaultActive, instanceId, setOriginAnchoredPosition);
					callback?.Invoke(prefabInstance.instanceId, fromPool);
				}
			}
			else if (!m_Operation.IsValid)
			{
				if (loadPrefabSync)
				{
					m_Operation = AssetManager.Instance.LoadAssetSync<GameObject>(path, operationModule);
					OnLoadComplete();
					yield break;
				}
				m_Operation = AssetManager.Instance.LoadAssetAsync<GameObject>(path, operationModule, (AssetOperation op) =>
				{
					OnLoadComplete();
				}, priority);
				if (!m_Operation.IsValid)
				{
					OnLoadComplete();
				}
			}
			else
			{
				m_Operation.Completed -= OnOperationCompleted;
				m_Operation.Completed += OnOperationCompleted;
			}
			void OnLoadComplete()
			{
				InstantiateOperation handle;
				if (m_LoadingInfos.ContainsKey(instanceId))
				{
					if (!m_Operation.IsValid)
					{
						m_LoadingInfos.Remove(instanceId);
						MJLog.LogError("Operation Is not Valid {0}", path, ELogModule.Prefab);
						callback?.Invoke(instanceId, null);
						RemoveInstanceId(instanceId);
					}
					else if (instantiateAsync)
					{
						handle = m_Operation.GetAssetHandleWrapper().Handle.InstantiateAsync(parent, actived: true, priority, isRealInstantiateAsync: true, isUI);
						m_InstantiateOperations.Add(new KeyValuePair<InstantiateOperation, Action<AsyncOperationBase>>(handle, OnHandleComplete));
						handle.Completed += OnHandleComplete;
					}
					else
					{
						m_LoadingInfos.Remove(instanceId);
						GameObject gameObject = m_Operation.GetAssetHandleWrapper().Handle.InstantiateSync(parent);
						if (gameObject != null)
						{
							OnSpawn(gameObject, null, defaultActive, instanceId, setOriginAnchoredPosition);
							callback?.Invoke(instanceId, gameObject);
						}
						else
						{
							MJLog.LogError("InstantiateSync go is null {0}", path, ELogModule.Prefab);
							callback?.Invoke(instanceId, gameObject);
							RemoveInstanceId(instanceId);
						}
					}
				}
				void OnHandleComplete(AsyncOperationBase op)
				{
					if (m_InstantiateOperations != null)
					{
						for (int num = m_InstantiateOperations.Count - 1; num >= 0; num--)
						{
							KeyValuePair<InstantiateOperation, Action<AsyncOperationBase>> keyValuePair = m_InstantiateOperations.get_Item(num);
							if (keyValuePair.Key == handle)
							{
								keyValuePair.Key.Completed -= keyValuePair.Value;
								m_InstantiateOperations.RemoveAt(num);
								break;
							}
						}
					}
					GameObject result = handle.Result;
					bool flag = m_LoadingInfos != null && m_LoadingInfos.Remove(instanceId);
					if (m_Loader == null || !flag)
					{
						if (result != null)
						{
							UnityEngine.Object.Destroy(result);
						}
					}
					else if (result != null)
					{
						OnSpawn(result, null, defaultActive, instanceId, setOriginAnchoredPosition);
						callback?.Invoke(instanceId, result);
					}
					else
					{
						MJLog.LogError("InstantiateAsync go is null {0}", path, ELogModule.Prefab);
						callback?.Invoke(instanceId, result);
						RemoveInstanceId(instanceId);
					}
				}
			}
			void OnOperationCompleted(AssetHandle handle)
			{
				m_Operation.Completed -= OnOperationCompleted;
				OnLoadComplete();
			}
		}

		internal void Recycle(PrefabInstance instance, bool needDestroy, bool destroyImmediate = false)
		{
			if (instance == null)
			{
				return;
			}
			GameObject gameObject = instance.gameObject;
			RemoveInstanceId(instance.instanceId);
			for (int num = m_Usings.Count - 1; num >= 0; num--)
			{
				if (m_Usings.get_Item(num).gameObject == gameObject)
				{
					m_Usings.RemoveAt(num);
					break;
				}
			}
			if (instance.isDestroy)
			{
				return;
			}
			if (!needDestroy && instance.address != path)
			{
				needDestroy = true;
			}
			if (!needDestroy && !isOpened)
			{
				needDestroy = true;
			}
			if (needDestroy)
			{
				m_Loader.setting.onDestroy?.Invoke(gameObject);
				DestroyGameObject(gameObject, destroyImmediate);
				return;
			}
			bool flag = false;
			foreach (GOInsInfo cache in m_Caches)
			{
				if (cache.gameObject == gameObject)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				m_Loader.setting.onRecycle?.Invoke(gameObject);
				m_Caches.Add(new GOInsInfo(gameObject, instance.instanceId, Time.time));
				gameObject.SetActive(value: false);
				if (PrefabManager.Instance.goLoaderRoot != null)
				{
					gameObject.transform.SetParent(PrefabManager.Instance.goLoaderRoot);
				}
			}
		}

		internal void Recycle(uint instanceId, bool destroyImmediate = false)
		{
			if (m_LoadingInfos.Remove(instanceId, out var value))
			{
				if (value.coroutineId > 0 && !value.isCoroutineEnd)
				{
					CoroutineManager.Stop(value.coroutineId);
				}
			}
			else
			{
				GameObject gameObject = null;
				foreach (GOInsInfo @using in m_Usings)
				{
					if (@using.instanceId == instanceId)
					{
						gameObject = @using.gameObject;
						break;
					}
				}
				if (gameObject != null)
				{
					m_Loader.Recycle(gameObject, destroyImmediate);
				}
			}
			RemoveInstanceId(instanceId);
		}

		internal GameObject GetUsingGameObject(uint instanceId)
		{
			foreach (GOInsInfo @using in m_Usings)
			{
				if (@using.instanceId == instanceId)
				{
					return @using.gameObject;
				}
			}
			return null;
		}

		internal bool CanAutoDispose()
		{
			if (m_LoadingInfos.Count == 0)
			{
				return GetCachedGoCount() + GetUsingCount() == 0;
			}
			return false;
		}

		internal void DisposeAllCaches()
		{
			for (int num = m_Caches.Count - 1; num >= 0; num--)
			{
				GOInsInfo gOInsInfo = m_Caches.get_Item(num);
				if (gOInsInfo.gameObject != null)
				{
					m_Loader.setting.onDestroy?.Invoke(gOInsInfo.gameObject);
					UnityEngine.Object.Destroy(gOInsInfo.gameObject);
				}
			}
			m_Caches.Clear();
		}

		internal void CheckCaches(float curTime, float cacheDuration)
		{
			int num = 0;
			int num2 = ((minKeepCount >= 0) ? minKeepCount : m_Loader.setting.minEachGameObjectKeepCount);
			for (int num3 = m_Caches.Count - 1; num3 >= 0; num3--)
			{
				GOInsInfo gOInsInfo = m_Caches.get_Item(num3);
				if (gOInsInfo.gameObject == null)
				{
					RemoveInstanceId(gOInsInfo.instanceId);
					m_Caches.RemoveAt(num3);
					num3--;
				}
				else if (++num > num2 && !(curTime < gOInsInfo.addTime + cacheDuration))
				{
					RemoveInstanceId(gOInsInfo.instanceId);
					GameObject gameObject = gOInsInfo.gameObject;
					m_Caches.RemoveAt(num3);
					num3--;
					if (gameObject != null)
					{
						m_Loader.setting.onDestroy?.Invoke(gameObject);
						UnityEngine.Object.Destroy(gameObject);
					}
				}
			}
		}

		internal void CheckUsings()
		{
			for (int num = m_Usings.Count - 1; num >= 0; num--)
			{
				if (m_Usings.get_Item(num).gameObject == null)
				{
					RemoveInstanceId(m_Usings.get_Item(num).instanceId);
					m_Usings.RemoveAt(num);
					num--;
				}
			}
		}
	}

	public const bool showLog = false;

	private Dictionary<string, GOInsPool> m_GOPools;

	private List<string> m_RemoveList;

	private float m_UpdateInterval = 1f;

	private float m_LastUpdateTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool isDispose { get; private set; }

	public string name { get; private set; }

	public GOLoaderSetting setting { get; private set; }

	internal void Init(string name)
	{
		this.name = name;
		setting = GOLoaderSetting.Get();
		if (m_GOPools == null)
		{
			m_GOPools = new Dictionary<string, GOInsPool>();
		}
		isDispose = false;
		m_LastUpdateTime = Time.time;
		UpdateSource.AddUpdateEventHandler(OnUpdate, "GOLoader-Update");
	}

	public void UpdateSetting(GOLoaderSetting setting)
	{
		this.setting = setting;
	}

	private void OnUpdate()
	{
		float time = Time.time;
		if (time - m_LastUpdateTime < m_UpdateInterval)
		{
			return;
		}
		m_LastUpdateTime = time;
		if (m_RemoveList == null)
		{
			m_RemoveList = new List<string>();
		}
		m_RemoveList.Clear();
		float num = setting.cacheDuration;
		if (DeviceGradeHelper.IsLowMemoryDevice())
		{
			num /= 2f;
		}
		int num2 = 0;
		foreach (KeyValuePair<string, GOInsPool> gOPool in m_GOPools)
		{
			gOPool.Value.CheckUsings();
			gOPool.Value.CheckCaches(time, num);
			if (gOPool.Value.CanAutoDispose())
			{
				m_RemoveList.Add(gOPool.Key);
			}
			else if (gOPool.Value.isOpened)
			{
				num2++;
			}
		}
		foreach (string remove in m_RemoveList)
		{
			ClassManager.Free(m_GOPools.get_Item(remove));
			m_GOPools.Remove(remove);
		}
		m_RemoveList.Clear();
		if (num2 >= setting.maxPrefabCacheCount)
		{
			return;
		}
		int num3 = setting.maxPrefabCacheCount - num2;
		foreach (KeyValuePair<string, GOInsPool> gOPool2 in m_GOPools)
		{
			if (!gOPool2.Value.isOpened)
			{
				gOPool2.Value.SetIsOpened(value: true);
				num3--;
				if (num3 <= 0)
				{
					break;
				}
			}
		}
	}

	public void Dispose()
	{
		PrefabManager.Instance.RemoveLoader(this);
		ClassManager.Free(this);
	}

	public void Dispose(string assetPath)
	{
		GOInsPool pool = GetPool(assetPath, autoCreate: false);
		if (pool != null)
		{
			ClassManager.Free(pool);
			m_GOPools.Remove(assetPath);
		}
	}

	public void DisposeUnUsingPools()
	{
		if (m_RemoveList == null)
		{
			m_RemoveList = new List<string>();
		}
		m_RemoveList.Clear();
		foreach (KeyValuePair<string, GOInsPool> gOPool in m_GOPools)
		{
			gOPool.Value.CheckUsings();
			gOPool.Value.DisposeAllCaches();
			if (gOPool.Value.CanAutoDispose())
			{
				m_RemoveList.Add(gOPool.Key);
			}
		}
		foreach (string remove in m_RemoveList)
		{
			ClassManager.Free(m_GOPools.get_Item(remove));
			m_GOPools.Remove(remove);
		}
		m_RemoveList.Clear();
	}

	void IClass.OnReset()
	{
		OnDispose();
	}

	private void OnDispose()
	{
		if (isDispose)
		{
			return;
		}
		isDispose = true;
		UpdateSource.RemoveUpdateEventHandler(OnUpdate);
		foreach (KeyValuePair<string, GOInsPool> gOPool in m_GOPools)
		{
			ClassManager.Free(gOPool.Value);
		}
		m_GOPools.Clear();
		m_GOPools = null;
		name = null;
		setting = default;
		m_RemoveList?.Clear();
		m_LastUpdateTime = 0f;
	}

	private GOInsPool GetPool(string assetPath, bool autoCreate = true)
	{
		if (!m_GOPools.TryGetValue(assetPath, out var value) & autoCreate)
		{
			value = ClassManager.Get<GOInsPool>();
			value.Init(assetPath, this);
			m_GOPools.Add(assetPath, value);
			int num = 0;
			foreach (KeyValuePair<string, GOInsPool> gOPool in m_GOPools)
			{
				if (gOPool.Value.isOpened)
				{
					num++;
					if (num > setting.maxPrefabCacheCount)
					{
						value.SetIsOpened(value: false);
						break;
					}
				}
			}
		}
		return value;
	}

	internal int GetCachedGoCount()
	{
		int num = 0;
		foreach (KeyValuePair<string, GOInsPool> gOPool in m_GOPools)
		{
			num += gOPool.Value.GetCachedGoCount();
		}
		return num;
	}

	internal void ForEachGoPools(Action<string, string, bool, int, int> action)
	{
		foreach (KeyValuePair<string, GOInsPool> gOPool in m_GOPools)
		{
			action?.Invoke(name, gOPool.Value.path, gOPool.Value.isOpened, gOPool.Value.GetCachedGoCount(), gOPool.Value.GetUsingCount());
		}
	}

	public void SetMaxCacheCount(string assetPath, int cacheCount)
	{
		GetPool(assetPath).SetMaxCacheCount(cacheCount);
	}

	public void SetMinKeepCount(string assetPath, int keepCount)
	{
		GetPool(assetPath).SetMinKeepCount(keepCount);
	}

	public void SetPrefabDisposeCacheDuration(string assetPath, float duration)
	{
		GetPool(assetPath).SetPrefabDisposeCacheDuration(duration);
	}

	private uint GetInstanceId()
	{
		return PrefabManager.Instance.GetInstanceId();
	}

	public GameObject Spawn(string assetPath, Transform parent = null, bool defaultActive = true, EAssetOperationModule operationModule = EAssetOperationModule.GOLoader, bool setOriginAnchoredPosition = false)
	{
		uint instanceId = GetInstanceId();
		return GetPool(assetPath).Spawn(instanceId, parent, defaultActive, operationModule, setOriginAnchoredPosition);
	}

	public uint SpawnAsync(string assetPath, Action<uint, GameObject> callback = null, Transform parent = null, bool defaultActive = true, EAssetOperationModule operationModule = EAssetOperationModule.GOLoader, LoadPriority priority = LoadPriority.High, bool instantiateAsync = false, bool setOriginAnchoredPosition = false, bool loadPrefabSync = false, bool isUI = false)
	{
		uint instanceId = GetInstanceId();
		GetPool(assetPath).SpawnAsync(instanceId, callback, parent, defaultActive, operationModule, priority, instantiateAsync, setOriginAnchoredPosition, loadPrefabSync, isUI);
		return instanceId;
	}

	public void Recycle(GameObject go, bool destroyImmediate = false)
	{
		if (!(go == null))
		{
			PrefabInstance component = go.GetComponent<PrefabInstance>();
			if (component == null)
			{
				setting.onDestroy?.Invoke(go);
				DestroyGameObject(go, destroyImmediate);
			}
			Recycle(component, destroyImmediate);
		}
	}

	internal void Recycle(PrefabInstance instance, bool destroyImmediate = false)
	{
		if (instance == null)
		{
			return;
		}
		bool flag = false;
		GOInsPool value = null;
		if (!flag && m_GOPools == null)
		{
			flag = true;
		}
		if (!flag && (!m_GOPools.TryGetValue(instance.address, out value) || instance.address != value.path))
		{
			flag = true;
		}
		if (!flag)
		{
			int num = ((value.maxCacheCount >= 0) ? value.maxCacheCount : setting.maxEachGameObjectCacheCount);
			if (value.GetCachedGoCount() + 1 > num)
			{
				flag = true;
			}
		}
		if (!flag && GetCachedGoCount() + 1 > setting.maxGameObjectCacheCount)
		{
			flag = true;
		}
		if (value != null)
		{
			value.Recycle(instance, flag, destroyImmediate);
		}
		else if (instance != null)
		{
			PrefabManager.Instance.RemoveLoaderInstanceId(instance.instanceId);
			setting.onDestroy?.Invoke(instance.gameObject);
			DestroyGameObject(instance.gameObject, destroyImmediate);
		}
	}

	internal void Recycle(string assetPath, uint instanceId, bool destroyImmediate = false)
	{
		GetPool(assetPath, autoCreate: false)?.Recycle(instanceId, destroyImmediate);
	}

	internal GameObject GetUsingGameObject(string assetPath, uint instanceId)
	{
		return GetPool(assetPath, autoCreate: false)?.GetUsingGameObject(instanceId);
	}

	internal static void DestroyGameObject(GameObject gameObject, bool isImmediate = false)
	{
		if (!(gameObject == null))
		{
			if (isImmediate)
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
			}
			else
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}
}
