using System;
using System.Collections.Generic;
using System.Diagnostics;
using Azur.Core.Collection;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.DungeonDebug;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Pool;
using UnityEngine.Rendering;
using YooAsset;

namespace Azur.Gameplay.Core.Asset;

public class AssetManager
{
	public class NewAssetCache : IClass
	{
		public object Owner;

		public List<UnityEngine.Object> NewAssets = new List<UnityEngine.Object>();

		uint IClass.objIndex { get; set; }

		int IClass.version { get; set; }

		public bool IsValid()
		{
			return NewAssets.Count > 0;
		}

		void IClass.OnReset()
		{
			Owner = null;
			NewAssets.Clear();
		}
	}

	private class AssetReference
	{
		public string address;

		public AssetHandle handle;

		private List<EAssetOperationModule> m_OperationModules = new List<EAssetOperationModule>();

		public int ReferenceCount { get; private set; }

		public List<EAssetOperationModule> GetOperationModules => m_OperationModules;

		public void AddOperationModule(EAssetOperationModule module)
		{
			m_OperationModules.Add(module);
		}

		public void RemoveOperationModule(EAssetOperationModule module)
		{
			m_OperationModules.Remove(module);
		}

		public void IncreaseReference()
		{
			ReferenceCount++;
		}

		public void DecreaseReference()
		{
			ReferenceCount--;
		}

		public void Dispose()
		{
			address = string.Empty;
			ReferenceCount = 0;
			handle?.Release();
		}

		public T GetResult<T>() where T : UnityEngine.Object
		{
			return handle.GetAssetObject<T>();
		}
	}

	private struct AssetReferenceCache
	{
		public AssetReference reference;

		public float cacheTime;

		public float cacheDuration;
	}

	public sealed class AssetHandleWrapper : IClass
	{
		private AutoResetUniTaskCompletionSource<AssetOperation> m_Source;

		public ulong Version { get; private set; }

		public AssetHandle Handle { get; private set; }

		public string Address { get; private set; }

		public bool IsDone => Handle?.IsDone ?? false;

		public bool IsValid => Handle?.IsValid ?? false;

		public bool Success
		{
			get
			{
				if (IsValid && IsDone)
				{
					return Handle.Status == EOperationStatus.Succeed;
				}
				return false;
			}
		}

		public EAssetOperationModule OperationModule { get; private set; }

		public Action<AssetOperation> OnComplete { get; private set; }

		public float CacheDuration { get; private set; }

		public UniTask<AssetOperation> Task
		{
			get
			{
				if (!IsValid || IsDone)
				{
					return UniTask.FromResult(GetAssetOperation());
				}
				if (m_Source == null)
				{
					m_Source = AutoResetUniTaskCompletionSource<AssetOperation>.Create();
				}
				return m_Source.Task;
			}
		}

		uint IClass.objIndex { get; set; }

		int IClass.version { get; set; }

		public void InitWrapper(ulong version, string address, AssetHandle handle, EAssetOperationModule operationModule, Action<AssetOperation> onComplete = null)
		{
			Version = version;
			Address = address;
			Handle = handle;
			OperationModule = operationModule;
			OnComplete = onComplete;
		}

		~AssetHandleWrapper()
		{
			ReleaseAssetHandle(reset: false);
		}

		private void ReleaseAssetHandle(bool reset = true)
		{
			AssetHandle handle = Handle;
			if (handle != null && handle.IsValid)
			{
				if (reset)
				{
					Instance.DisposeOperation(this);
				}
				else
				{
					_instance?.UnloadAssetByGC(Address, OperationModule);
				}
			}
			Handle = null;
			if (m_Source != null)
			{
				if (reset)
				{
					m_Source.TrySetResult(GetAssetOperation());
				}
				m_Source = null;
			}
		}

		public void DoOnComplete()
		{
			AssetOperation assetOperation = GetAssetOperation();
			if (OnComplete != null)
			{
				OnComplete?.Invoke(assetOperation);
			}
			if (m_Source != null)
			{
				m_Source.TrySetResult(assetOperation);
				m_Source = null;
			}
		}

		private void Reset()
		{
			ReleaseAssetHandle();
			Version = 0uL;
			OnComplete = null;
			CacheDuration = 0f;
		}

		public AssetOperation GetAssetOperation()
		{
			AssetOperation result = default;
			result.InitOperation(Version, Address, this, OperationModule);
			return result;
		}

		public void SetCacheDuration(float cacheDuration)
		{
			CacheDuration = cacheDuration;
		}

		void IClass.OnReset()
		{
			Reset();
		}
	}

	private static AssetManager _instance;

	private CommonPool<AssetReference> _referencePool;

	private Dictionary<string, AssetReference> _handleReferences;

	private Dictionary<string, AssetReferenceCache> _cachedReferences;

	private int _cachedReferencesCheckCountdown;

	private List<string> _releaseTemp;

	private List<AssetHandleWrapper> _inLoadingAsyncOperations;

	private uint _perFrameMS = 5u;

	private Stopwatch _monitor;

	private ulong _operateId;

	private AssetLoadPriority m_AssetLoadPriority;

	public static float forceDisposeDelay;

	private bool m_LogUnloadAssetByGCInfo = true;

	public readonly Dictionary<string, int> UnloadAssetByGCInfo = new Dictionary<string, int>();

	private Dictionary<object, NewAssetCache> m_NewAssetCaches = new Dictionary<object, NewAssetCache>(16);

	private Dictionary<int, NewAssetCache> m_NewAssetCacheFindDic = new Dictionary<int, NewAssetCache>(16);

	private Dictionary<Renderer, SharedList<(string, int, Material)>> m_RendererGetMaterialCaches = new Dictionary<Renderer, SharedList<(string, int, Material)>>(5);

	public static AssetManager Instance
	{
		get
		{
			if (_instance == null)
			{
				CreateInstance();
			}
			return _instance;
		}
	}

	public AssetLoadPriority AssetLoadPriority => m_AssetLoadPriority;

	public bool LogUnloadAssetByGCInfo
	{
		get
		{
			return m_LogUnloadAssetByGCInfo;
		}
		set
		{
			if (m_LogUnloadAssetByGCInfo != value)
			{
				m_LogUnloadAssetByGCInfo = value;
				PlayerPrefsUtility.SetInt("LogUnloadAssetByGCInfo", value ? 1 : 0, forceNoEncrypt: true);
			}
		}
	}

	public static AssetManager CreateInstance()
	{
		if (_instance == null)
		{
			_instance = new AssetManager();
			_instance.Ctor();
		}
		return _instance;
	}

	private void Ctor()
	{
		_handleReferences = new Dictionary<string, AssetReference>(StringComparer.OrdinalIgnoreCase);
		_cachedReferences = new Dictionary<string, AssetReferenceCache>(StringComparer.OrdinalIgnoreCase);
		_inLoadingAsyncOperations = new List<AssetHandleWrapper>();
		_releaseTemp = new List<string>();
		_referencePool = CommonPool<AssetReference>.CreateInstance(new PoolSetting
		{
			maxCacheCount = 20
		});
		_monitor = new Stopwatch();
		_operateId = 0uL;
		m_LogUnloadAssetByGCInfo = PlayerPrefsUtility.GetInt("LogUnloadAssetByGCInfo", 1, forceNoEncrypt: true) == 1;
		m_AssetLoadPriority = new AssetLoadPriority();
		UpdateSource.AddIndependentUpdate(Update, "AssetManager-Update");
	}

	public void Initialize()
	{
		m_AssetLoadPriority.Initialize();
	}

	public void Dispose()
	{
		UpdateSource.RemoveIndependentUpdate(Update);
		m_AssetLoadPriority?.ClearData();
	}

	private AssetReference MarkAssetUsed(string address, EAssetOperationModule operationModule, out bool newCreate)
	{
		newCreate = false;
		AssetReference value = null;
		if (_cachedReferences.TryGetValue(address, out var value2))
		{
			value = value2.reference;
			_handleReferences.set_Item(address, value);
			_cachedReferences.Remove(address);
		}
		if (value == null)
		{
			_handleReferences.TryGetValue(address, out value);
		}
		if (value != null && (value.handle == null || !value.handle.IsValid))
		{
			value = null;
		}
		if (value == null)
		{
			value = _referencePool.Get();
			value.address = address;
			value.AddOperationModule(operationModule);
			_handleReferences.set_Item(address, value);
			newCreate = true;
		}
		value.IncreaseReference();
		return value;
	}

	private string GetOperationKey(string location, Type type)
	{
		return StringTool.Concat(location, " - ", type.ToString());
	}

	public bool HasAsset(string address)
	{
		return AzurAssets.CheckLocationValid(address);
	}

	private void Update()
	{
		if (_inLoadingAsyncOperations.Count > 0)
		{
			double num = 0.0;
			for (int num2 = _inLoadingAsyncOperations.Count - 1; num2 >= 0; num2--)
			{
				if (num2 < _inLoadingAsyncOperations.Count)
				{
					AssetHandleWrapper assetHandleWrapper = _inLoadingAsyncOperations.get_Item(num2);
					if (!_handleReferences.TryGetValue(assetHandleWrapper.Address, out var value) || !value.handle.IsValid)
					{
						_inLoadingAsyncOperations.RemoveAt(num2);
						num2--;
						_handleReferences.Remove(assetHandleWrapper.Address);
						if (value != null && !value.handle.IsValid)
						{
							MJLog.LogError("加载 {0} 出错: !handle.IsValid", assetHandleWrapper.Address, ELogModule.Asset);
							DungeonDebugEntityLoadTracker.ReportResourceFailure(assetHandleWrapper.Address, "handle_invalid");
						}
						FreeAssetHandleWrapper(assetHandleWrapper);
					}
					else
					{
						EOperationStatus status = value.handle.Status;
						if (status == EOperationStatus.Failed)
						{
							MJLog.LogError("加载 {0} 出错: {1}", assetHandleWrapper.Address, value.handle.LastError, ELogModule.Asset);
							DungeonDebugEntityLoadTracker.ReportResourceFailure(assetHandleWrapper.Address, string.IsNullOrEmpty(value.handle.LastError) ? "load_failed" : value.handle.LastError);
						}
						if ((uint)(status - 2) <= 1u)
						{
							_inLoadingAsyncOperations.RemoveAt(num2);
							_monitor.Restart();
							assetHandleWrapper.DoOnComplete();
							_monitor.Stop();
							double totalMilliseconds = _monitor.Elapsed.TotalMilliseconds;
							num += totalMilliseconds;
							if (num >= (double)_perFrameMS && !DeviceGradeHelper.IsLowMemoryDevice())
							{
								return;
							}
						}
					}
				}
			}
		}
		if (_cachedReferences.Count <= 0)
		{
			return;
		}
		if (_cachedReferencesCheckCountdown > 0)
		{
			_cachedReferencesCheckCountdown--;
			return;
		}
		_cachedReferencesCheckCountdown = 20;
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		list.Clear();
		float time = Time.time;
		foreach (System.Collections.Generic.KeyValuePair<string, AssetReferenceCache> cachedReference in _cachedReferences)
		{
			AssetReferenceCache value2 = cachedReference.Value;
			if (value2.reference?.handle == null || !value2.reference.handle.IsValid)
			{
				list.Add(cachedReference.Key);
			}
			else if (time > value2.cacheTime + value2.cacheDuration)
			{
				list.Add(cachedReference.Key);
			}
		}
		foreach (string item in list)
		{
			DisposeReference(item, _cachedReferences.get_Item(item).reference, removeFromCache: true);
		}
		list.Clear();
		AzurCollectionPool<List<string>, string>.Release(list);
	}

	public AssetOperation LoadAssetSync<T>(string address, EAssetOperationModule operationModule) where T : UnityEngine.Object
	{
		if (string.IsNullOrEmpty(address))
		{
			MJLog.LogError("资源路径为空", ELogModule.Asset);
			return default;
		}
		if (!AzurAssets.CheckLocationValid(address))
		{
			MJLog.LogError("资源不存在：{0}", address, ELogModule.Asset);
			DungeonDebugEntityLoadTracker.ReportResourceFailure(address, "resource_not_found");
			return default;
		}
		Type typeFromHandle = typeof(T);
		string operationKey = GetOperationKey(address, typeFromHandle);
		AssetReference assetReference = MarkAssetUsed(operationKey, operationModule, out var newCreate);
		if (!newCreate)
		{
			if (assetReference.handle.Status == EOperationStatus.Processing)
			{
				assetReference.handle.WaitForAsyncComplete();
			}
		}
		else
		{
			AssetHandle assetHandle = (assetReference.handle = AzurAssets.LoadAssetSync<T>(address));
			if (assetHandle.Status != EOperationStatus.Succeed)
			{
				MJLog.LogError("load asset error -->{0}", assetHandle.LastError, ELogModule.Asset);
				DungeonDebugEntityLoadTracker.ReportResourceFailure(address, string.IsNullOrEmpty(assetHandle.LastError) ? "load_failed" : assetHandle.LastError);
			}
		}
		_operateId++;
		return GetAssetHandleWrapper(_operateId, operationKey, assetReference.handle, operationModule).GetAssetOperation();
	}

	public AssetOperation LoadAssetAsync<T>(string address, EAssetOperationModule operationModule, Action<AssetOperation> callback = null, LoadPriority priority = LoadPriority.Low) where T : UnityEngine.Object
	{
		if (string.IsNullOrEmpty(address))
		{
			MJLog.LogError("资源路径为空", ELogModule.Asset);
			callback?.Invoke(default);
			return default;
		}
		if (!AzurAssets.CheckLocationValid(address))
		{
			MJLog.LogError("资源不存在：{0}", address, ELogModule.Asset);
			DungeonDebugEntityLoadTracker.ReportResourceFailure(address, "resource_not_found");
			callback?.Invoke(default);
			return default;
		}
		Type typeFromHandle = typeof(T);
		string operationKey = GetOperationKey(address, typeFromHandle);
		AssetReference assetReference = MarkAssetUsed(operationKey, operationModule, out var newCreate);
		if (newCreate)
		{
			AssetHandle handle = AzurAssets.LoadAssetAsync<T>(address, priority);
			assetReference.handle = handle;
		}
		_operateId++;
		AssetHandleWrapper assetHandleWrapper = GetAssetHandleWrapper(_operateId, operationKey, assetReference.handle, operationModule, callback);
		AssetOperation assetOperation = assetHandleWrapper.GetAssetOperation();
		_inLoadingAsyncOperations.Add(assetHandleWrapper);
		return assetOperation;
	}

	private void UnloadAsset(string addressKey, EAssetOperationModule module, float cacheDuration = 0f)
	{
		if (!_handleReferences.ContainsKey(addressKey))
		{
			return;
		}
		AssetReference assetReference = _handleReferences.get_Item(addressKey);
		assetReference.DecreaseReference();
		assetReference.RemoveOperationModule(module);
		if (assetReference.ReferenceCount <= 0)
		{
			_handleReferences.Remove(addressKey);
			if (cacheDuration > 0f)
			{
				_cachedReferences.set_Item(addressKey, new AssetReferenceCache
				{
					reference = assetReference,
					cacheTime = Time.time,
					cacheDuration = cacheDuration
				});
			}
			else
			{
				DisposeReference(addressKey, assetReference, removeFromCache: true);
			}
		}
	}

	private void DisposeReference(string addressKey, AssetReference reference, bool removeFromCache)
	{
		if (removeFromCache)
		{
			_cachedReferences.Remove(addressKey);
		}
		if (reference != null)
		{
			reference.Dispose();
			_referencePool.Recycle(reference);
		}
	}

	private async UniTaskVoid UnloadAssetByGC(string addressKey, EAssetOperationModule module)
	{
	}

	private void DisposeOperation(AssetHandleWrapper wrapper)
	{
		if (wrapper.IsValid)
		{
			_inLoadingAsyncOperations.Remove(wrapper);
			UnloadAsset(wrapper.Address, wrapper.OperationModule, wrapper.CacheDuration);
		}
		else
		{
			MJLog.LogError("重复卸载资源对象，资源请求id: {0}, {1}", wrapper.Version, wrapper.Address, ELogModule.Asset);
		}
	}

	public void UnloadAllUnused()
	{
		_releaseTemp.Clear();
		foreach (AssetReference value in _handleReferences.Values)
		{
			if (value.ReferenceCount <= 0)
			{
				_releaseTemp.Add(value.address);
			}
		}
		foreach (string item in _releaseTemp)
		{
			UnloadAsset(item, EAssetOperationModule.None);
		}
		_releaseTemp.Clear();
	}

	public void DebugAllSuspiciousUsedAssets()
	{
		MJLog.LogError("-------------------- 资源可疑性检查：未被释放的资源 --------------------", ELogModule.Asset);
		foreach (AssetReference value in _handleReferences.Values)
		{
			MJLog.LogError("资源仍在被使用，未释放。资源名：{0} | 引用次数 {1} ", value.address, value.ReferenceCount, ELogModule.Asset);
		}
		MJLog.LogError("-------------------- 资源可疑性检查：异步资源检查 --------------------", ELogModule.Asset);
		foreach (AssetHandleWrapper inLoadingAsyncOperation in _inLoadingAsyncOperations)
		{
			MJLog.LogError("异步请求未被停止，资源：{0}", inLoadingAsyncOperation.Address, ELogModule.Asset);
		}
	}

	public void DisposeAllCachedReferences()
	{
		foreach (System.Collections.Generic.KeyValuePair<string, AssetReferenceCache> cachedReference in _cachedReferences)
		{
			DisposeReference(cachedReference.Key, cachedReference.Value.reference, removeFromCache: false);
		}
		_cachedReferences.Clear();
	}

	public void ForEachCachedReferences(Action<string, string, float, float> action)
	{
		foreach (System.Collections.Generic.KeyValuePair<string, AssetReferenceCache> cachedReference in _cachedReferences)
		{
			AssetReferenceCache value = cachedReference.Value;
			action?.Invoke(cachedReference.Key, value.reference?.handle?.AssetObject?.ToString(), value.cacheTime, value.cacheDuration);
		}
	}

	public int GetNewAssetCount()
	{
		return m_NewAssetCacheFindDic.Count;
	}

	public int GetNewAssetCount<T>() where T : UnityEngine.Object
	{
		int num = 0;
		foreach (System.Collections.Generic.KeyValuePair<object, NewAssetCache> newAssetCache in m_NewAssetCaches)
		{
			foreach (UnityEngine.Object newAsset in newAssetCache.Value.NewAssets)
			{
				if ((bool)(newAsset as T))
				{
					num++;
				}
			}
		}
		return num;
	}

	public IReadOnlyDictionary<object, NewAssetCache> GetAllNewAssetCaches()
	{
		return m_NewAssetCaches;
	}

	public IReadOnlyDictionary<Renderer, SharedList<(string, int, Material)>> GetRendererGetMaterialCaches()
	{
		return m_RendererGetMaterialCaches;
	}

	private void AddCache(string owner, UnityEngine.Object asset)
	{
	}

	private void RemoveCache(UnityEngine.Object asset, bool allowDestroyingAssets = false)
	{
		UnityEngine.Object.Destroy(asset);
	}

	private void RemoveCacheByOwner(object owner)
	{
		if (m_NewAssetCaches.Remove(owner, out var value))
		{
			foreach (UnityEngine.Object newAsset in value.NewAssets)
			{
				UnityEngine.Object.Destroy(newAsset);
			}
			m_NewAssetCaches.Remove(owner);
		}
		else
		{
			MJLog.LogError("Can't find cache by {0}", owner);
		}
	}

	public Texture2D NewTexture2D(string owner, int width, int height, TextureFormat textureFormat = TextureFormat.RGBA32, bool mipChain = false, bool linear = false)
	{
		Texture2D texture2D = new Texture2D(width, height, textureFormat, mipChain, linear);
		texture2D.name = owner;
		AddCache(owner, texture2D);
		return texture2D;
	}

	public Material NewMaterial(string owner, Shader shader)
	{
		Material material = new Material(shader);
		material.name = owner;
		AddCache(owner, material);
		return material;
	}

	public Material NewMaterial(string owner, Material source)
	{
		Material material = new Material(source);
		material.name = owner;
		AddCache(owner, material);
		return material;
	}

	public Mesh NewMesh(string owner)
	{
		Mesh mesh = new Mesh();
		mesh.name = owner;
		AddCache(owner, mesh);
		return mesh;
	}

	public RenderTexture NewRenderTexture(string owner, RenderTextureDescriptor desc)
	{
		RenderTexture renderTexture = new RenderTexture(desc);
		renderTexture.name = owner;
		AddCache(owner, renderTexture);
		return renderTexture;
	}

	public RenderTexture NewRenderTexture(string owner, RenderTexture textureToCopy)
	{
		RenderTexture renderTexture = new RenderTexture(textureToCopy);
		renderTexture.name = owner;
		AddCache(owner, renderTexture);
		return renderTexture;
	}

	public RenderTexture NewRenderTexture(string owner, int width, int height, int depth, DefaultFormat format)
	{
		RenderTexture renderTexture = new RenderTexture(width, height, depth, format);
		renderTexture.name = owner;
		AddCache(owner, renderTexture);
		return renderTexture;
	}

	public RenderTexture NewRenderTexture(string owner, int width, int height, int depth, GraphicsFormat format)
	{
		RenderTexture renderTexture = new RenderTexture(width, height, depth, format);
		renderTexture.name = owner;
		AddCache(owner, renderTexture);
		return renderTexture;
	}

	public RenderTexture NewRenderTexture(string owner, int width, int height, int depth, GraphicsFormat format, int mipCount)
	{
		RenderTexture renderTexture = new RenderTexture(width, height, depth, format, mipCount);
		renderTexture.name = owner;
		AddCache(owner, renderTexture);
		return renderTexture;
	}

	public RenderTexture NewRenderTexture(string owner, int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat, int mipCount)
	{
		RenderTexture renderTexture = new RenderTexture(width, height, colorFormat, depthStencilFormat, mipCount);
		renderTexture.name = owner;
		AddCache(owner, renderTexture);
		return renderTexture;
	}

	public RenderTexture NewRenderTexture(string owner, int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat)
	{
		RenderTexture renderTexture = new RenderTexture(width, height, colorFormat, depthStencilFormat);
		renderTexture.name = owner;
		AddCache(owner, renderTexture);
		return renderTexture;
	}

	public RenderTexture NewRenderTexture(string owner, int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite)
	{
		RenderTexture renderTexture = new RenderTexture(width, height, depth, format, readWrite);
		renderTexture.name = owner;
		AddCache(owner, renderTexture);
		return renderTexture;
	}

	public RenderTexture NewRenderTexture(string owner, int width, int height, int depth, RenderTextureFormat format)
	{
		RenderTexture renderTexture = new RenderTexture(width, height, depth, format);
		renderTexture.name = owner;
		AddCache(owner, renderTexture);
		return renderTexture;
	}

	public RenderTexture NewRenderTexture(string owner, int width, int height, int depth)
	{
		RenderTexture renderTexture = new RenderTexture(width, height, depth);
		renderTexture.name = owner;
		AddCache(owner, renderTexture);
		return renderTexture;
	}

	public RenderTexture NewRenderTexture(string owner, int width, int height, int depth, RenderTextureFormat format, int mipCount)
	{
		RenderTexture renderTexture = new RenderTexture(width, height, depth, format, mipCount);
		renderTexture.name = owner;
		AddCache(owner, renderTexture);
		return renderTexture;
	}

	internal void AddRendererGetMaterial(string owner, Renderer renderer, Material material, int index = 0)
	{
		if (!m_RendererGetMaterialCaches.ContainsKey(renderer))
		{
			m_RendererGetMaterialCaches.Add(renderer, new SharedList<(string, int, Material)>(new SharedListPool<(string, int, Material)>(50)));
		}
		foreach (var item in m_RendererGetMaterialCaches.get_Item(renderer))
		{
			if (index == item.Item2)
			{
				if (item.Item3 == null)
				{
					MJLog.LogError("{0}在渲染器{1}创建的材质被意外销毁", item.Item1, renderer.name);
				}
				else if (item.Item3 != material)
				{
					MJLog.LogError("{0}在渲染器{1}创建了新材质：{2}, 而此渲染器上个材质{3}未删除，创建者{4}", owner, renderer.name, material.name, item.Item3.name, item.Item1);
				}
			}
		}
		m_RendererGetMaterialCaches.get_Item(renderer).Add((owner, index, material));
	}

	internal void RemoveRendererGetMaterial(Renderer renderer)
	{
		if (!m_RendererGetMaterialCaches.TryGetValue(renderer, out var value))
		{
			return;
		}
		m_RendererGetMaterialCaches.Remove(renderer);
		foreach (var item in value)
		{
			if (item.Item3 != null)
			{
				CoreUtils.Destroy(item.Item3);
			}
		}
	}

	internal void RemoveRendererGetMaterial(Material material, string owner)
	{
		if (material == null)
		{
			return;
		}
		bool flag = false;
		List<Renderer> value;
		using (CollectionPool<List<Renderer>, Renderer>.Get(out value))
		{
			foreach (System.Collections.Generic.KeyValuePair<Renderer, SharedList<(string, int, Material)>> rendererGetMaterialCache in m_RendererGetMaterialCaches)
			{
				for (int num = rendererGetMaterialCache.Value.Count - 1; num >= 0; num--)
				{
					if (material == rendererGetMaterialCache.Value.get_Item(num).Item3)
					{
						flag = true;
						rendererGetMaterialCache.Value.RemoveAt(num);
					}
				}
				if (flag && rendererGetMaterialCache.Value.Count == 0)
				{
					value.Add(rendererGetMaterialCache.Key);
				}
			}
			for (int i = 0; i < value.Count; i++)
			{
				m_RendererGetMaterialCaches.Remove(value.get_Item(i));
			}
			CoreUtils.Destroy(material);
		}
	}

	public void DestroyNewAsset(UnityEngine.Object obj)
	{
		if (!(obj == null))
		{
			RemoveCache(obj);
		}
	}

	public void DestroyNewAsset(UnityEngine.Object obj, bool allowDestroyingAssets)
	{
		if (!(obj == null))
		{
			RemoveCache(obj, allowDestroyingAssets);
		}
	}

	public void DestroyNewAsset<T>(ref T obj) where T : UnityEngine.Object
	{
		if (!(obj == null))
		{
			RemoveCache(obj);
			obj = null;
		}
	}

	public T Instantiate<T>(string owner, T original) where T : UnityEngine.Object
	{
		if (original is GameObject)
		{
			MJLog.LogError("Don't use AssetManager.Instantiate for GameObject");
			return null;
		}
		T val = UnityEngine.Object.Instantiate(original);
		val.name = owner;
		AddCache(owner, val);
		return val;
	}

	public void DestroyInstantiatedObj(UnityEngine.Object obj)
	{
		if (!(obj == null))
		{
			RemoveCache(obj);
		}
	}

	public AssetHandleWrapper GetAssetHandleWrapper(ulong id, string address, AssetHandle handle, EAssetOperationModule operationModule, Action<AssetOperation> onComplete = null)
	{
		AssetHandleWrapper assetHandleWrapper = GetAssetHandleWrapper();
		assetHandleWrapper.InitWrapper(id, address, handle, operationModule, onComplete);
		return assetHandleWrapper;
	}

	private AssetHandleWrapper GetAssetHandleWrapper()
	{
		return ClassManager.Get<AssetHandleWrapper>();
	}

	public void FreeAssetHandleWrapper(AssetHandleWrapper wrapper)
	{
		ClassManager.Free(wrapper);
	}
}
