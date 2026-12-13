using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using BlackJack.BJFramework.GameLoader;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.BJFramework.Runtime.Resource;

public class ResourceManager : ITickable
{
	public enum RMState
	{
		None = 0,
		Inited = 1,
		StreamingAssetsFilesProcessing = 2,
		StreamingAssetsFilesProcessEnd = 3,
		BundleDataLoading = 4,
		BundleDataLoadEnd = 5,
		AssetBundlePreUpdateing = 6,
		AssetBundlePreUpdateEnd = 7,
		AssetBundleManifestLoading = 8,
		AssetBundleManifestLoadEnd = 9,
		Ready = AssetBundleManifestLoadEnd
	}

	protected class AssetCacheItem
	{
		public string m_cacheKey;

		public WeakReference m_weakRefrence;

		public bool m_removeReserveOnHit;
	}

	protected class BundleCacheItem
	{
		public string m_bundleName;

		public DateTime m_lastTouchTime;

		public DateTime m_timeOutTime;

		public int m_hitCount;

		public int m_refCount;

		public AssetBundle m_bundle;

		public bool m_dontUnload;

		public BundleData.SingleBundleData m_bundleData;

		public bool m_bRootLoad;

		public List<BundleCacheItem> m_dependBundleCacheList;

		public static float s_validedHitInterval = 1f;

		public static int m_firstTimeOut = 600;

		public static int m_OnHitTimeOutDelay = 60;

		public int RefCount => m_refCount;

		public void AddRefrence()
		{
			m_refCount++;
		}

		public void RemoveRefrence()
		{
			if (m_refCount > 0)
			{
				m_refCount--;
			}
			else
			{
				Debug.LogError("[ResourceManager]RefCount Error: " + m_bundleName);
			}
		}
	}

	public class BundleLoadingCtx
	{
		public string m_bundleName;

		public AssetBundle m_bundle;

		public bool m_isEnd;

		public int m_ref;

		public AssetBundleCreateRequest m_assetBundleCreateRequest;

		public WWW m_www;
	}

	public enum StateErrorCode
	{
		Success,
		Fail,
		BasicVersionMisMatch
	}

	public delegate void Action<in T1, in T2, in T3, in T4, in T5>(T1 _1, T2 _1, T3 _1, T4 _1, T5 _1);

	protected class ReserveItem
	{
		public UnityEngine.Object m_asset;

		public DateTime m_timeOut = DateTime.MinValue;
	}

	public enum ENDumpState
	{
		None,
		Start,
		Stop
	}

	protected class GameObjectCacheItem
	{
		public string m_cacheKey;

		public string m_stackTrace;

		public WeakReference m_weakRefrence;

		public GameObjectCacheItem(object _1, string _1 = "no stack")
		{
			SetInfo(_1, _1);
		}

		public void SetInfo(object _1, string _1 = "no stack")
		{
			UnityEngine.Object obj = _1 as UnityEngine.Object;
			UITaskBase uITaskBase = _1 as UITaskBase;
			ref string cacheKey = ref m_cacheKey;
			string text;
			if (obj != null)
			{
				text = obj.name;
			}
			else
			{
				text = ((uITaskBase != null) ? uITaskBase.Name : _1.ToString());
			}
			cacheKey = text;
			m_stackTrace = _1;
			if (m_cacheKey.EndsWith("(Clone)"))
			{
				m_cacheKey = m_cacheKey.Replace("(Clone)", "");
			}
			m_weakRefrence = new WeakReference(_1);
		}
	}

	private DateTime mlowMemoryTimer;

	public Action EventOnBundleDataVersionMisMatch;

	protected static ResourceManager m_instance;

	protected TinyCorutineHelper m_corutineHelper = new TinyCorutineHelper();

	protected string m_currLocalization;

	protected bool m_needGC;

	protected int m_unloadUnusedAssetTimeInterval;

	protected DateTime m_nextUnloadUnusedAssetTime;

	protected DateTime m_nextCheckMemUseageTime;

	protected bool m_assetPathIgnoreCase;

	protected bool m_enableDetailResourceManagerLog;

	protected AsyncOperation m_currUnloadUnusedAssetsOperation;

	protected bool m_disableAssetBundle;

	protected bool m_loadAssetFromBundleInEditor;

	protected Dictionary<string, AssetCacheItem> m_assetsCacheDict = new Dictionary<string, AssetCacheItem>();

	protected List<AssetCacheItem> m_assetsCacheToRemove = new List<AssetCacheItem>();

	protected string m_bundleDownloadUrlRoot;

	protected bool m_ignoreServerDownloadBundleUrl;

	protected string m_downloadUrlRootWithPlatform;

	protected string m_downloadBundleUrlPrefix;

	protected bool m_needUnloadAllUnusedBundles;

	protected bool m_needUnloadUnusedAssets;

	protected int m_loadingOpCount;

	protected HashSet<string> m_loadedAssetPathSet = new HashSet<string>();

	protected DateTime m_nextTickVersionUpdateTime = DateTime.MinValue;

	protected bool m_enableCheckVersionUpdateInRuning;

	protected string m_checkVersionUpdateInRuningUrl;

	protected int m_checkVersionUpdateInRuningCD;

	protected const string StreamingAssetsFileListVersionKey = "StreamingAssetsFileListVersion";

	protected const string BundleDataVersionKey = "BundleDataVersion";

	protected const string PreUpdateVersion4BundleDataKey = "PreUpdateVersion4BundleData";

	protected const string TouchedBundleSetFileName = "TouchedBundleSet";

	private List<string> mTempRemoveCacheBundleList = new List<string>();

	private bool m_collectResourceLogOpen;

	public double handleLowMemoryWarningTimeIntervalSeconds = 60.0;

	public bool useLegacyReleaseMemory = true;

	protected BundleData m_bundleData;

	protected BundleDataHelper m_bundleDataHelper;

	protected AssetBundleManifest m_assetBundleManifest;

	protected int m_urlBundleBasicVersion;

	protected DateTime m_nextTickBundleTime = DateTime.MinValue;

	protected Dictionary<string, BundleCacheItem> m_bundleCacheDict = new Dictionary<string, BundleCacheItem>();

	protected List<BundleCacheItem> m_bundleCachetoUnload = new List<BundleCacheItem>();

	protected Dictionary<string, BundleLoadingCtx> m_bundleLoadingCtxDict = new Dictionary<string, BundleLoadingCtx>();

	protected HashSet<string> m_touchedBundleSet;

	protected bool m_touchedBundleSetDirty;

	protected bool m_loadPersistentFirst;

	protected bool m_skipAssetBundlePreUpdateing;

	protected int m_updateingWorkerCount;

	public Func<List<string>> GetCustomPreUpdateBundleListFunc;

	public Func<List<string>> GetCustomSkipPreUpdateBundleListFunc;

	protected List<BundleData.SingleBundleData> m_updateingBundleList;

	protected List<string> m_customSkipPreUpdateBundleList;

	protected List<string> m_customPreUpdateBundleList;

	protected int m_updateWorkerAliveCount;

	protected bool m_isAllUpdateWorkerSuccess;

	protected long m_assetBundleUpdateingTotalByte;

	protected long m_assetBundleUpdateingDownloadedByte;

	private bool m_disableAssetBundleDownload;

	private int m_currBundleDataVersion;

	private BundleData m_lastPreUpdateBundleData;

	private const string m_signalFileName = "dontmove.tmp";

	private const string m_newSignalFileName = "signalFile.txt";

	protected Dictionary<string, ReserveItem> m_assetReserveDict = new Dictionary<string, ReserveItem>();

	protected Dictionary<string, ReserveItem> m_assetReserveDict4Keep = new Dictionary<string, ReserveItem>();

	protected List<string> m_assetReserve4Remove = new List<string>();

	protected DateTime m_reserveTickDelayOutTime;

	protected const float ReserveTickDelayTime = 5f;

	private bool m_skipStreamingAssetsFileProcessing;

	private int m_currStreamingAssetsFileListVersion;

	private StreamingAssetsFileList m_streamingAssetsFileList;

	private BundleData m_streamingAssetsBundleData;

	private BundleDataHelper m_streamingAssetsBundleDataHelper;

	private List<BundleData.SingleBundleData> m_streamingAssetsMissingBundles = new List<BundleData.SingleBundleData>();

	private List<BundleData.SingleBundleData> m_lazyUpdateBundles = new List<BundleData.SingleBundleData>();

	private ENDumpState m_dumpState;

	private List<string> m_dumpSources = new List<string>();

	private Stack<GameObjectCacheItem> m_stack = new Stack<GameObjectCacheItem>();

	private List<GameObjectCacheItem> m_objectCacheList = new List<GameObjectCacheItem>();

	private List<GameObjectCacheItem> m_tempObjectCacheList = new List<GameObjectCacheItem>();

	public static ResourceManager Instance => m_instance;

	public RMState State { get; protected set; }

	public bool CollectResourceLogOpen
	{
		get
		{
			return m_collectResourceLogOpen;
		}
		set
		{
			m_collectResourceLogOpen = value;
		}
	}

	public event Action EventOnAssetLoaded;

	protected event Action m_eventOnUnloadUnusedResourceAllCompleted;

	protected event Action<bool> m_eventAssetBundleManifestLoading;

	protected event Action<bool> m_eventOnAssetBundleUpdateingEnd;

	private event Action<StateErrorCode> EventOnBundleDataLoadingEnd;

	private event Action<bool> m_eventOnStreamingAssetsFilesProcessingEnd;

	protected ResourceManager()
	{
		State = RMState.None;
	}

	public static ResourceManager CreateResourceManager()
	{
		if (m_instance == null)
		{
			m_instance = new ResourceManager();
		}
		return m_instance;
	}

	public bool Initlize(ResourcesSettings _1, string _1)
	{
		Debug.Log("ResourceManager.Initlize start");
		State = RMState.Inited;
		m_disableAssetBundle = _1.DisableAssetBundle;
		m_skipStreamingAssetsFileProcessing = m_disableAssetBundle && _1.SkipStreamingAssetsFileProcessing;
		m_disableAssetBundleDownload = m_disableAssetBundle || _1.DisableAssetBundleDownload;
		m_skipAssetBundlePreUpdateing = m_disableAssetBundle || m_disableAssetBundleDownload || _1.SkipAssetBundlePreUpdateing;
		m_bundleDownloadUrlRoot = _1.AssetBundleDownloadUrlRoot;
		m_ignoreServerDownloadBundleUrl = _1.IgnoreServerDownloadBundleUrl;
		m_updateingWorkerCount = ((_1.PreUpdateWorkerCount < 1) ? 1 : _1.PreUpdateWorkerCount);
		m_loadAssetFromBundleInEditor = !_1.DisableAssetBundle && _1.LoadAssetFromBundleInEditor;
		m_unloadUnusedAssetTimeInterval = _1.UnloadUnusedAssetTimeInterval;
		m_assetPathIgnoreCase = _1.AssetPathIgnoreCase;
		m_enableDetailResourceManagerLog = _1.EnableDetailResourceManagerLog;
		m_enableCheckVersionUpdateInRuning = _1.EnableCheckVersionUpdateInRuning;
		m_checkVersionUpdateInRuningUrl = _1.CheckVersionUpdateInRuningUrl;
		m_checkVersionUpdateInRuningCD = _1.CheckVersionUpdateInRuningCD;
		m_currLocalization = _1;
		mlowMemoryTimer = Timer.m_currTime;
		m_collectResourceLogOpen = PlayerPrefs.GetInt("opencollectlog", 0) == 1;
		if (!LoadTouchedBundleSet())
		{
			return false;
		}
		return true;
	}

	public void Uninitlize()
	{
		Debug.Log("ResourceManager.Uninitlize");
		State = RMState.None;
		m_corutineHelper.CancelAll();
		m_assetsCacheDict.Clear();
		m_bundleCacheDict.Clear();
		m_bundleCachetoUnload.Clear();
		m_bundleLoadingCtxDict.Clear();
	}

	public void LowMemoryCallBack()
	{
		Debug.LogWarning("[ProjectUGameLauncher] LowMemory...");
		if (mlowMemoryTimer <= Timer.m_currTime)
		{
			mlowMemoryTimer = Timer.m_currTime.AddSeconds(handleLowMemoryWarningTimeIntervalSeconds);
			m_corutineHelper.StartCorutine(UnloadUnusedAssetDirectWithoutBundle());
		}
	}

	public IEnumerator LoadAsset<T>(string _1, Action<string, T> _1, bool _1 = false, bool _1 = false) where T : UnityEngine.Object
	{
		if (Application.isEditor)
		{
			m_loadedAssetPathSet.Add(_1);
		}
		m_loadingOpCount++;
		T asset = GetAssetFromCache(_1) as T;
		if (asset != null)
		{
			m_loadingOpCount--;
			_1(_1, asset);
			if (EventOnAssetLoaded != null)
			{
				EventOnAssetLoaded();
			}
			yield break;
		}
		int num = _1.IndexOf('@');
		string assetPath;
		string subAssetName;
		if (num == -1)
		{
			assetPath = _1;
			subAssetName = null;
		}
		else
		{
			assetPath = _1.Substring(0, num);
			subAssetName = _1.Substring(num + 1);
		}
		bool hasSubAssetName = !string.IsNullOrEmpty(subAssetName);
		bool isNeedLoadAllRes = IsNeedLoadAllForAssetPath(assetPath);
		if (hasSubAssetName && !isNeedLoadAllRes)
		{
			m_loadingOpCount--;
			throw new ApplicationException($"[{_1}] hasSubAssetName but not in fbx");
		}
		BundleCacheItem bundleCacheItem = null;
		UnityEngine.Object[] allAsset = null;
		if (m_collectResourceLogOpen)
		{
			Debug.Log($"collection asset path = {assetPath}");
		}
		if (State != RMState.AssetBundleManifestLoadEnd)
		{
			LoadAssetByResourcesLoad<T>(assetPath, (string text, UnityEngine.Object[] array3) =>
			{
				allAsset = array3;
			}, _1, isNeedLoadAllRes);
		}
		else
		{
			if (!Application.isEditor || m_loadAssetFromBundleInEditor)
			{
				IEnumerator iter = LoadAssetFromBundleEx(assetPath, (string text, UnityEngine.Object[] array3, BundleCacheItem bundleCacheItem2) =>
				{
					allAsset = array3;
					bundleCacheItem = bundleCacheItem2;
				}, _1, _1);
				while (iter.MoveNext())
				{
					yield return null;
				}
				bundleCacheItem = ((allAsset != null) ? bundleCacheItem : null);
			}
			if (Application.isEditor && (allAsset == null || allAsset.Length == 0))
			{
				LoadAssetByAssetDatabase<T>(assetPath, (string text, UnityEngine.Object[] array3) =>
				{
					allAsset = array3;
				}, _1, isNeedLoadAllRes);
			}
			if (allAsset == null || allAsset.Length == 0)
			{
				LoadAssetByResourcesLoad<T>(assetPath, (string text, UnityEngine.Object[] array3) =>
				{
					allAsset = array3;
				}, _1, isNeedLoadAllRes);
			}
		}
		if (allAsset != null && allAsset.Length != 0)
		{
			if (!hasSubAssetName)
			{
				asset = allAsset[0] as T;
			}
			else
			{
				if (allAsset.Length == 2 && (allAsset[1] is Texture2D || allAsset[0] is Sprite))
				{
					UnityEngine.Object obj = allAsset[0];
					allAsset[0] = allAsset[1];
					allAsset[1] = obj;
				}
				UnityEngine.Object obj2 = allAsset[0];
				UnityEngine.Object[] array = allAsset;
				foreach (UnityEngine.Object obj3 in array)
				{
					if (obj3 != null && obj3 != obj2 && obj3.name == subAssetName)
					{
						asset = obj3 as T;
						break;
					}
				}
				asset = ((asset != null) ? asset : (obj2 as T));
			}
			if (asset == null)
			{
				if (!_1)
				{
					Debug.LogError($"LoadAsset fail for {_1}");
				}
				else
				{
					Debug.Log($"LoadAsset fail for {_1}");
				}
			}
			for (int num3 = 0; num3 < allAsset.Length; num3++)
			{
				UnityEngine.Object obj4 = allAsset[num3];
				if (!(obj4 == null))
				{
					if (obj4 is Sprite)
					{
						PushAssetToCache($"{assetPath}@{obj4.name}", obj4, bundleCacheItem);
					}
					else if (num3 == 0)
					{
						PushAssetToCache(assetPath, obj4, bundleCacheItem);
					}
					else if (obj4 != null)
					{
						PushAssetToCache($"{assetPath}@{obj4.name}", obj4, bundleCacheItem);
					}
				}
			}
		}
		m_loadingOpCount--;
		if (!Application.isEditor || (GameManager.Instance != null && GameManager.Instance.GameClientSetting.ResourcesSetting.LoadAssetFromBundleInEditor))
		{
			GameObject gameObject = asset as GameObject;
			if (gameObject != null)
			{
				PrefabResourceContainerBase[] componentsInChildren = gameObject.GetComponentsInChildren<PrefabResourceContainerBase>(includeInactive: true);
				PrefabResourceContainerBase[] array2 = componentsInChildren;
				foreach (PrefabResourceContainerBase prefabResourceContainerBase in array2)
				{
					IEnumerator iter = prefabResourceContainerBase.RecacheAllAssetsFromResourceManager();
					while (iter.MoveNext())
					{
						yield return null;
					}
				}
			}
		}
		_1(_1, asset);
		if (EventOnAssetLoaded != null)
		{
			EventOnAssetLoaded();
		}
	}

	protected bool IsNeedLoadAllForAssetPath(string _1)
	{
		if (!_1.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
		{
			return _1.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public void StartLoadAssetsCorutine(HashSet<string> _1, IDictionary<string, UnityEngine.Object> _1, Action _1, bool _1 = false)
	{
		if (_1.Count >= 10)
		{
			int endCout = 0;
			m_corutineHelper.StartCorutine(LoadAssetsCorutine(_1, 0, _1, () =>
			{
				endCout++;
				if (endCout == 2)
				{
					_1();
				}
			}, _1));
			m_corutineHelper.StartCorutine(LoadAssetsCorutine(_1, 1, _1, () =>
			{
				endCout++;
				if (endCout == 2)
				{
					_1();
				}
			}, _1));
		}
		else
		{
			m_corutineHelper.StartCorutine(LoadAssetsCorutine(_1, int.MaxValue, _1, _1, _1));
		}
	}

	public void StartLoadAssetCorutine(string _1, Action<string, UnityEngine.Object> _1)
	{
		m_corutineHelper.StartCorutine(LoadAsset(_1, _1));
	}

	protected IEnumerator LoadAssetsCorutine(HashSet<string> _1, int _1, IDictionary<string, UnityEngine.Object> _1, Action _1, bool _1)
	{
		int i = -1;
		DateTime startTime = DateTime.Now;
		m_loadingOpCount++;
		foreach (string path in _1)
		{
			i++;
			if (_1 == int.MaxValue || i % 2 == _1)
			{
				UnityEngine.Object asset = null;
				IEnumerator iter = LoadAsset(path, (string text, UnityEngine.Object obj) =>
				{
					asset = obj;
				}, _1: false, _1);
				while (iter.MoveNext())
				{
					yield return null;
				}
				if (_1 != null)
				{
					_1.set_Item(path, asset);
				}
				if ((DateTime.Now - startTime).TotalSeconds > 0.33000001311302185)
				{
					startTime = DateTime.Now;
					yield return null;
				}
			}
		}
		_1();
		m_loadingOpCount--;
	}

	protected void LoadAssetByResourcesLoad<T>(string _1, Action<string, UnityEngine.Object[]> _1, bool _1 = false, bool _1 = false) where T : UnityEngine.Object
	{
		int num = _1.LastIndexOf(".", StringComparison.Ordinal);
		string text = ((num == -1) ? _1 : _1.Substring(0, num));
		int num2 = text.IndexOf("Resources/", StringComparison.Ordinal);
		text = ((num2 == -1) ? text : text.Substring(num2 + "Resources/".Length));
		UnityEngine.Object[] array = (_1 ? Resources.LoadAll(text) : new UnityEngine.Object[1] { Resources.Load<T>(text) });
		if (array == null || array.Length == 0)
		{
			if (!_1)
			{
				Debug.LogError($"LoadAssetByResourcesLoad fail {text}");
			}
			else
			{
				Debug.Log($"LoadAssetByResourcesLoad fail {text}");
			}
		}
		else
		{
			Debug.Log($"LoadAssetByResourcesLoad ok {text}");
		}
		_1(text, array);
	}

	protected virtual void LoadAssetByAssetDatabase<T>(string _1, Action<string, UnityEngine.Object[]> _1, bool _1 = false, bool _1 = false) where T : UnityEngine.Object
	{
	}

	protected UnityEngine.Object GetAssetFromCache(string _1)
	{
		if (GameEntryResLoader.Instance != null && GameEntryResLoader.Instance.TryGetRes(_1, out var res))
		{
			return res;
		}
		if (m_assetsCacheDict.TryGetValue(_1, out var value))
		{
			WeakReference weakRefrence = value.m_weakRefrence;
			if (weakRefrence.IsAlive)
			{
				if (m_enableDetailResourceManagerLog)
				{
					Debug.Log("GetAssetFromCache OK " + _1);
				}
				if (value.m_removeReserveOnHit)
				{
					RemoveReserve4CacheHit(_1);
				}
				return weakRefrence.Target as UnityEngine.Object;
			}
			if (m_enableDetailResourceManagerLog)
			{
				Debug.Log("GetAssetFromCache Dead " + _1);
			}
			m_assetsCacheDict.Remove(_1);
		}
		else if (m_enableDetailResourceManagerLog)
		{
			Debug.Log("GetAssetFromCache NULL " + _1);
		}
		return null;
	}

	protected void PushAssetToCache(string _1, UnityEngine.Object _1, BundleCacheItem _1 = null)
	{
		if (!m_assetsCacheDict.TryGetValue(_1, out var value) || value.m_weakRefrence.Target != _1)
		{
			value = new AssetCacheItem();
			value.m_weakRefrence = new WeakReference(_1);
			value.m_cacheKey = _1;
			m_assetsCacheDict.set_Item(_1, value);
			if (_1 != null)
			{
				OnBundleCacheHit(_1);
			}
		}
	}

	public void SetLocalization(string _1, Action _1)
	{
		m_currLocalization = _1;
		UnloadAllBundle("ResourceManager.SetLocalization");
		UnloadUnusedResourceAll(_1);
	}

	public void Tick()
	{
		m_corutineHelper.Tick();
		TickReserve();
		TickAsset();
		TickBundle();
		TickVersionUpdate();
	}

	protected void TickAsset()
	{
		if (m_needUnloadUnusedAssets && m_loadingOpCount == 0)
		{
			m_needUnloadUnusedAssets = false;
			UnloadUnusedResourceAll();
		}
		if (m_currUnloadUnusedAssetsOperation != null && m_currUnloadUnusedAssetsOperation.isDone)
		{
			m_currUnloadUnusedAssetsOperation = null;
			GC.Collect();
			DumpGameObjectInfo("TickAsset");
			CleanUnusedAssetsCache();
			if (m_needUnloadAllUnusedBundles)
			{
				if (UnloadAllUnusedBundles())
				{
					m_needUnloadAllUnusedBundles = false;
					m_needGC = true;
				}
				if (m_eventOnUnloadUnusedResourceAllCompleted != null)
				{
					m_eventOnUnloadUnusedResourceAllCompleted();
					m_eventOnUnloadUnusedResourceAllCompleted = null;
				}
			}
		}
		if (m_nextUnloadUnusedAssetTime <= Timer.m_currTime && m_loadingOpCount == 0 && m_currUnloadUnusedAssetsOperation == null)
		{
			m_nextUnloadUnusedAssetTime = Timer.m_currTime.AddSeconds(m_unloadUnusedAssetTimeInterval);
			UnloadUnusedAssets();
		}
	}

	protected void TickGC()
	{
		if (m_needGC)
		{
			m_needGC = false;
			GC.Collect();
			DumpGameObjectInfo("TickGC");
		}
	}

	protected void TickVersionUpdate()
	{
		if (!m_enableCheckVersionUpdateInRuning || Singleton<ProjectUGameStateMachine>.Instance._0024GOb() == ProjectUGameStateMachine.E_GAMESTATE.E_ENTRY)
		{
			return;
		}
		if (m_nextTickVersionUpdateTime == DateTime.MinValue)
		{
			m_nextTickVersionUpdateTime = DateTime.Now.AddSeconds(m_checkVersionUpdateInRuningCD);
		}
		else
		{
			if (m_nextTickVersionUpdateTime > DateTime.Now)
			{
				return;
			}
			m_nextTickVersionUpdateTime = DateTime.Now.AddSeconds(m_checkVersionUpdateInRuningCD);
			m_corutineHelper.StartCorutine(Singleton<ServerSettingManager>.Instance.UpdateAssetBundleDownLoadUrl(() =>
			{
				string vaildAssetBundleDownLoadUrl = Singleton<ServerSettingManager>.Instance.VaildAssetBundleDownLoadUrl;
				Debug.Log("TickVersionUpdate UpdateAssetBundleDownLoadUrl: " + vaildAssetBundleDownLoadUrl);
				SetDownloadBundleUrl(vaildAssetBundleDownLoadUrl);
				StartCheckBundleDataVersion((bool flag, bool flag2) =>
				{
					if ((!flag & flag2) && EventOnBundleDataVersionMisMatch != null)
					{
						EventOnBundleDataVersionMisMatch();
					}
				});
				StartCheckHybridClrVersion((bool flag) =>
				{
					if (!flag)
					{
						EventOnBundleDataVersionMisMatch?.Invoke();
					}
				});
			}));
		}
	}

	public void StartCheckBundleDataVersion(Action<bool, bool> _1)
	{
		m_corutineHelper.StartCorutine(CheckBundleDataVersionFromUrl((bool flag, int num, bool flag2, uint num2, bool arg) =>
		{
			if (_1 != null)
			{
				_1(!flag || flag2, arg);
			}
		}, m_checkVersionUpdateInRuningUrl));
	}

	private void StartCheckHybridClrVersion(Action<bool> _1)
	{
		if (m_disableAssetBundle || m_disableAssetBundleDownload)
		{
			_1?.Invoke(obj: true);
			return;
		}
		Debug.Log("StartCheckHybridClrVersion");
		m_corutineHelper.StartCorutine(LoaderUtil.StartCheckHybridClrVersion((bool flag, bool flag2) =>
		{
			Debug.Log($"StartCheckHybridClrVersion result:{flag} {flag2}");
			_1?.Invoke(!flag | flag2);
		}));
	}

	public void SetCheckVersionUpdateInRuningUrl(string _1)
	{
		m_checkVersionUpdateInRuningUrl = _1;
	}

	protected void TickMemUseage()
	{
		if (m_nextCheckMemUseageTime < Timer.m_currTime)
		{
			OutputMemUseage();
			m_nextCheckMemUseageTime = Timer.m_currTime.AddSeconds(30.0);
		}
	}

	public void OutputMemUseage()
	{
		float num = 1E-06f;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("@@@@    MemUseage Check:");
		stringBuilder.AppendFormat("@@@@    MemUseage Check:            GC TotalMemory:{0}M. \r\n", (float)GC.GetTotalMemory(forceFullCollection: false) * num);
		stringBuilder.AppendFormat("@@@@    MemUseage Check:            GC CollectionCount:{0}  \r\n", GC.CollectionCount(0));
		stringBuilder.AppendLine("@@@@    MemUseage Check end");
		Debug.LogWarning(stringBuilder.ToString());
	}

	public void OutputCachedAssetInfo()
	{
		float num = 1E-06f;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("@@@@    MemUseage Check:");
		stringBuilder.AppendFormat("@@@@    MemUseage Check:            assetCache usage of count:{0} \r\n", m_assetsCacheDict.Count);
		foreach (KeyValuePair<string, AssetCacheItem> item in m_assetsCacheDict)
		{
			stringBuilder.AppendFormat("@@@@    MemUseage Check:                assetCache name : {0}  isAlive {1} : \r\n", item.Key, item.Value.m_weakRefrence.IsAlive);
		}
		stringBuilder.AppendLine("@@@@    MemUseage Check:            assetCache end");
		stringBuilder.AppendFormat("@@@@    MemUseage Check:            GC TotalMemory:{0}M. \r\n", (float)GC.GetTotalMemory(forceFullCollection: false) * num);
		stringBuilder.AppendFormat("@@@@    MemUseage Check:            GC CollectionCount:{0}  \r\n", GC.CollectionCount(0));
		stringBuilder.AppendLine("@@@@    MemUseage Check end");
		Debug.LogWarning(stringBuilder.ToString());
	}

	public bool UnloadUnusedAssets()
	{
		if (m_loadingOpCount != 0)
		{
			Debug.LogError("[ResourceManager] UnloadUnusedAssets fail, m_loadingOpCount != 0" + m_loadingOpCount);
		}
		if (m_currUnloadUnusedAssetsOperation == null)
		{
			Debug.Log("[ResourceManager] Resources.UnloadUnusedAssets " + Time.realtimeSinceStartup);
			m_currUnloadUnusedAssetsOperation = Resources.UnloadUnusedAssets();
		}
		return true;
	}

	public bool WaitingUnloading()
	{
		if (m_currUnloadUnusedAssetsOperation != null)
		{
			return true;
		}
		if (m_needUnloadUnusedAssets)
		{
			return true;
		}
		return false;
	}

	public void LogUnLoadingState()
	{
		if (m_currUnloadUnusedAssetsOperation != null)
		{
			Debug.LogWarning("[ResourceManager] m_currUnloadUnusedAssetsOperation not null");
		}
		if (m_needUnloadUnusedAssets)
		{
			Debug.LogWarning("[ResourceManager] m_needUnloadUnusedAssets is true");
			Debug.LogWarning("[ResourceManager] m_loadingOpCount:" + m_loadingOpCount);
		}
	}

	public bool UnloadUnusedResourceAll(Action _1 = null, HashSet<string> _1 = null)
	{
		if (m_loadingOpCount != 0)
		{
			Debug.LogWarning("UnloadUnusedResourceAll fail, m_loadingOpCount != 0" + m_loadingOpCount);
			m_needUnloadUnusedAssets = true;
			_1?.Invoke();
			return false;
		}
		ClearAllReserve(_1);
		GC.Collect();
		UnloadUnusedAssets();
		m_needUnloadAllUnusedBundles = true;
		if (_1 != null)
		{
			m_eventOnUnloadUnusedResourceAllCompleted += _1;
		}
		return true;
	}

	public void UnloadAsset(UnityEngine.Object _1)
	{
		Resources.UnloadAsset(_1);
	}

	public void UnloadAllBundle(string _1)
	{
		Debug.Log("[ResourceManager] UnloadAllBundle Source: " + _1);
		mTempRemoveCacheBundleList.Clear();
		foreach (KeyValuePair<string, BundleCacheItem> item in m_bundleCacheDict)
		{
			if (item.Value == null || item.Value.m_dontUnload || CheckResident(item.Value) || !item.Value.m_bRootLoad)
			{
				continue;
			}
			if (item.Value.m_dependBundleCacheList != null)
			{
				foreach (BundleCacheItem dependBundleCache in item.Value.m_dependBundleCacheList)
				{
					if (CheckResident(dependBundleCache))
					{
						continue;
					}
					dependBundleCache.RemoveRefrence();
					if (dependBundleCache.RefCount == 0)
					{
						if (dependBundleCache.m_bundle != null)
						{
							dependBundleCache.m_bundle.Unload(unloadAllLoadedObjects: false);
						}
						else
						{
							Debug.LogErrorFormat("[ResourceManager] Fail Unload Deps AssetBundle: {0}", dependBundleCache.m_bundleName);
						}
						mTempRemoveCacheBundleList.Add(dependBundleCache.m_bundleName);
					}
				}
			}
			item.Value.RemoveRefrence();
			item.Value.m_bRootLoad = false;
			if (item.Value.RefCount == 0)
			{
				if (item.Value.m_bundle != null)
				{
					item.Value.m_bundle.Unload(unloadAllLoadedObjects: false);
				}
				else
				{
					Debug.LogErrorFormat("[ResourceManager] Fail Unload Root AssetBundle: {0}", item.Key);
				}
				mTempRemoveCacheBundleList.Add(item.Key);
			}
		}
		foreach (string mTempRemoveCacheBundle in mTempRemoveCacheBundleList)
		{
			m_bundleCacheDict.Remove(mTempRemoveCacheBundle);
		}
	}

	private bool CheckResident(BundleCacheItem _1)
	{
		if (_1.m_bundleData != null)
		{
			if (_1.m_bundleData.m_bundleType != BundleData.E_LOAD_TYPE.E_LOADRESIDENT)
			{
				return _1.m_bundleData.m_bundleType == BundleData.E_LOAD_TYPE.E_RESIDENT;
			}
			return true;
		}
		return false;
	}

	public void CleanUnusedAssetsCache()
	{
		foreach (AssetCacheItem value in m_assetsCacheDict.Values)
		{
			if (!value.m_weakRefrence.IsAlive)
			{
				m_assetsCacheToRemove.Add(value);
			}
		}
		foreach (AssetCacheItem item in m_assetsCacheToRemove)
		{
			m_assetsCacheDict.Remove(item.m_cacheKey);
		}
		m_assetsCacheToRemove.Clear();
	}

	public IEnumerator UnloadUnusedAssetDirect(string _1 = "")
	{
		CleanUnusedAssetsCache();
		yield return null;
		UnloadAllBundle(_1);
		yield return null;
		GC.Collect();
		yield return null;
		Resources.UnloadUnusedAssets();
	}

	public IEnumerator UnloadUnusedAssetDirectWithoutBundle()
	{
		if (useLegacyReleaseMemory)
		{
			yield return UnloadUnusedAssetDirectWithoutBundle_old();
		}
		else
		{
			yield return ReleaseMemoryCoroutine();
		}
	}

	private IEnumerator UnloadUnusedAssetDirectWithoutBundle_old()
	{
		CleanUnusedAssetsCache();
		yield return null;
		GC.Collect();
		yield return null;
		Resources.UnloadUnusedAssets();
	}

	public IEnumerator ReleaseMemoryCoroutine(Action _1 = null)
	{
		PrintGCMemoryInfo("[ResourceManager]Before release memory: ");
		PrintAssetsCacheInfo("Before release");
		GC.Collect();
		yield return null;
		yield return Resources.UnloadUnusedAssets();
		yield return null;
		CleanUnusedAssetsCache();
		PrintAssetsCacheInfo("After release");
		yield return null;
		GC.Collect();
		PrintGCMemoryInfo("[ResourceManager]After release: ");
		yield return null;
		_1?.Invoke();
	}

	public IEnumerator ReleaseMemoryCoroutineTimeout(float _1)
	{
		bool isEnd = false;
		Action action = () =>
		{
			isEnd = true;
		};
		m_corutineHelper.StartCorutine(ReleaseMemoryCoroutine(action));
		float startTime = Time.realtimeSinceStartup;
		while (!isEnd && Time.realtimeSinceStartup - startTime < _1)
		{
			yield return null;
		}
	}

	public void ReleaseMemoryAsync(Action _1 = null)
	{
		m_corutineHelper.StartCorutine(ReleaseMemoryCoroutine(_1));
	}

	private void PrintAssetsCacheInfo(string _1 = "")
	{
		Debug.Log($"[AssetCache]{_1} Count={m_assetsCacheDict.Count}");
	}

	private void PrintGCMemoryInfo(string _1)
	{
		long totalMemory = GC.GetTotalMemory(forceFullCollection: false);
		float num = 1f * (float)totalMemory / 1048576f;
		float num2 = num / 1024f;
		Debug.Log(_1 + " " + $"GCtotalMemory={num:F2}M({num2:F2}G)");
	}

	protected string GetDownloadBundleUrl(string _1)
	{
		if (m_downloadUrlRootWithPlatform == null)
		{
			if (string.IsNullOrEmpty(m_downloadBundleUrlPrefix))
			{
				m_downloadUrlRootWithPlatform = $"{m_bundleDownloadUrlRoot}/{Util.GetCurrentTargetPlatform()}";
			}
			else
			{
				m_downloadUrlRootWithPlatform = $"{m_bundleDownloadUrlRoot}/{m_downloadBundleUrlPrefix}/{Util.GetCurrentTargetPlatform()}";
			}
		}
		return $"{m_downloadUrlRootWithPlatform}/{_1}";
	}

	protected string GetStreamingAssetBundleUrl(string _1)
	{
		return $"file://{PathHelper.StreamingAssetsBundlePath}/{_1}";
	}

	protected string GetStreamingAssetBundlePath(string _1)
	{
		return $"{PathHelper.StreamingAssetsBundlePath}/{_1}";
	}

	protected string GetBundleLoadingUrl(string _1)
	{
		if (m_disableAssetBundleDownload)
		{
			return GetStreamingAssetBundleUrl(_1);
		}
		return GetDownloadBundleUrl(_1);
	}

	protected bool IsBundleNeedLoadFromStreamingAssetFile(string _1, int _1)
	{
		if (m_disableAssetBundleDownload)
		{
			return true;
		}
		BundleData.SingleBundleData streamingAssetsBundleDataItem = m_streamingAssetsBundleDataHelper.GetBundleDataByName(_1);
		if (streamingAssetsBundleDataItem == null)
		{
			return false;
		}
		if (!streamingAssetsBundleDataItem.m_isInStreamingAssets)
		{
			return false;
		}
		if (streamingAssetsBundleDataItem.m_version != _1)
		{
			return false;
		}
		if (m_streamingAssetsFileList.m_fileList.Find((StreamingAssetsFileList.ListItem listItem) => listItem.m_bundleName == streamingAssetsBundleDataItem.m_bundleName) == null)
		{
			return false;
		}
		return true;
	}

	protected IEnumerator LoadBundleFromCacheOrDownload(string _1, int _1, uint _1, Action<AssetBundle> _1)
	{
		WWW www = WWW.LoadFromCacheOrDownload(_1, _1, _1);
		while (!www.isDone && string.IsNullOrEmpty(www.error))
		{
			yield return null;
		}
		if (!string.IsNullOrEmpty(www.error))
		{
			Debug.LogError(www.error);
			_1(null);
		}
		else
		{
			_1(www.assetBundle);
		}
	}

	public HashSet<string> GetLoadedAssetPathSet()
	{
		return m_loadedAssetPathSet;
	}

	public void SetDownloadBundleUrlPrefix(string _1)
	{
		m_downloadBundleUrlPrefix = _1;
	}

	public void SetDownloadBundleUrl(string _1)
	{
		if (!m_ignoreServerDownloadBundleUrl && !string.IsNullOrEmpty(_1) && m_bundleDownloadUrlRoot != _1)
		{
			m_bundleDownloadUrlRoot = _1;
			m_downloadUrlRootWithPlatform = null;
		}
	}

	protected IEnumerator LoadAssetFromBundle(string _1, Action<string, UnityEngine.Object[], BundleCacheItem> _1, bool _1 = false, bool _1 = false)
	{
		BundleData.SingleBundleData bundleData = GetBundleDataByAssetPath(_1);
		if (bundleData == null)
		{
			Debug.Log("LoadAssetFromBundle::bundleData == null, 堆栈: " + StackTraceUtility.ExtractStackTrace());
			Debug.LogError($"LoadAssetFromBundle bundleData=null {_1}");
			_1(_1, null, null);
			yield break;
		}
		AssetBundle bundle = null;
		BundleCacheItem bundleCacheItem = GetAssetBundleFromCache(bundleData.m_bundleName);
		if (bundleCacheItem == null)
		{
			IEnumerator iter = LoadBundle(bundleData, _1, (AssetBundle assetBundle, BundleCacheItem bundleCacheItem2) =>
			{
				bundle = assetBundle;
				bundleCacheItem = bundleCacheItem2;
			});
			while (iter.MoveNext())
			{
				yield return null;
			}
			if (bundle == null)
			{
				if (!_1)
				{
					Debug.LogError($"LoadAssetFromBundle LoadBundle fail {bundleData.m_bundleName}");
				}
				else
				{
					Debug.Log($"LoadAssetFromBundle LoadBundle fail {bundleData.m_bundleName}");
				}
				_1(_1, null, null);
				yield break;
			}
		}
		else
		{
			bundle = bundleCacheItem.m_bundle;
		}
		string assetName = GetAssetNameByPath(_1);
		UnityEngine.Object[] array;
		if (_1)
		{
			AssetBundleRequest assetReqIter = bundle.LoadAssetWithSubAssetsAsync(assetName);
			while (!assetReqIter.isDone)
			{
				yield return null;
			}
			array = assetReqIter.allAssets;
		}
		else
		{
			array = bundle.LoadAssetWithSubAssets(assetName);
		}
		if (array == null || array.Length == 0)
		{
			if (!_1)
			{
				Debug.LogError($"LoadAssetFromBundle bundle.LoadAsset fail {assetName} {bundleData.m_bundleName}");
			}
			else
			{
				Debug.Log($"LoadAssetFromBundle bundle.LoadAsset fail {assetName} {bundleData.m_bundleName}");
			}
			_1(_1, null, null);
		}
		else
		{
			_1(_1, array, bundleCacheItem);
		}
	}

	protected IEnumerator LoadBundle4UnityScene(string _1, Action<string, BundleCacheItem> _1, bool _1, bool _1)
	{
		BundleData.SingleBundleData bundleData = GetBundleDataByAssetPath(_1);
		if (bundleData == null)
		{
			Debug.LogError($"LoadBundle4UnityScene bundleData=null {_1}");
			_1(_1, null);
			yield break;
		}
		if (m_collectResourceLogOpen)
		{
			Debug.Log($"collection res path = {_1}, bundle={bundleData.m_bundleName}");
		}
		AssetBundle bundle = null;
		BundleCacheItem bundleCacheItem = GetAssetBundleFromCache(bundleData.m_bundleName);
		if (bundleCacheItem == null)
		{
			IEnumerator iter = LoadBundleEx(bundleData, _1, (AssetBundle assetBundle, BundleCacheItem bundleCacheItem2) =>
			{
				bundle = assetBundle;
				bundleCacheItem = bundleCacheItem2;
			});
			while (iter.MoveNext())
			{
				yield return null;
			}
			if (bundle == null)
			{
				if (!_1)
				{
					Debug.LogError($"LoadBundle4UnityScene LoadBundle fail {bundleData.m_bundleName}");
				}
				else
				{
					Debug.Log($"LoadBundle4UnityScene LoadBundle fail {bundleData.m_bundleName}");
				}
				_1(_1, null);
				yield break;
			}
		}
		_1(_1, bundleCacheItem);
	}

	[Obsolete("Please Use LoadBundleEx")]
	protected IEnumerator LoadBundle(BundleData.SingleBundleData _1, bool _1, Action<AssetBundle, BundleCacheItem> _1)
	{
		BundleCacheItem bundleCatchItem = GetAssetBundleFromCache(_1.m_bundleName);
		if (bundleCatchItem != null)
		{
			_1(bundleCatchItem.m_bundle, bundleCatchItem);
			yield break;
		}
		Debug.Log($"LoadBundle start {_1.m_bundleName} {_1.m_version}");
		if (RegBundleLoadingCtx(_1.m_bundleName, out var bundleLoadingCtx))
		{
			Debug.Log($"LoadBundle start wait for LoadingCtx {_1.m_bundleName}");
			float startWaitTime = Time.time;
			while (!bundleLoadingCtx.m_isEnd)
			{
				if (Time.time > startWaitTime + 20f)
				{
					Debug.LogError("LoadBundle Waiting LoadingCtx {0} time out! May exist bundle circulate reference!", bundleLoadingCtx.m_bundleName);
					_1(null, null);
					yield break;
				}
				yield return null;
			}
			_1(bundleLoadingCtx.m_bundle, GetAssetBundleFromCache(_1.m_bundleName));
			UnregBundleLoadingCtx(bundleLoadingCtx);
			yield break;
		}
		string[] directDependencies = m_assetBundleManifest.GetDirectDependencies(_1.m_bundleName);
		List<BundleCacheItem> dependBundleCacheList = null;
		if (directDependencies != null && directDependencies.Length != 0)
		{
			Debug.LogWarning("LoadBundle load dependence bundles for " + _1.m_bundleName);
			string[] array = directDependencies;
			foreach (string text in array)
			{
				AssetBundle dependBundle = null;
				BundleCacheItem dependCacheItem = null;
				IEnumerator iter = LoadBundle(text, _1, (AssetBundle assetBundle, BundleCacheItem bundleCacheItem) =>
				{
					dependBundle = assetBundle;
					dependCacheItem = bundleCacheItem;
				});
				while (iter.MoveNext())
				{
					yield return null;
				}
				if (!(dependBundle == null))
				{
					if (dependBundleCacheList == null)
					{
						dependBundleCacheList = new List<BundleCacheItem>();
					}
					dependBundleCacheList.Add(dependCacheItem);
				}
			}
		}
		bool isNewTouchedBundle = AddBundle2TouchedBundleSet(_1.m_bundleName);
		AssetBundle loadedBundle = null;
		IEnumerator lbIter = LoadBundleFromWWWOrStreamingImpl(_1, _1, _1: true, (AssetBundle assetBundle) =>
		{
			loadedBundle = assetBundle;
		});
		while (lbIter.MoveNext())
		{
			yield return null;
		}
		if (loadedBundle == null)
		{
			bundleLoadingCtx.m_isEnd = true;
			_1(null, null);
			UnregBundleLoadingCtx(bundleLoadingCtx);
			yield break;
		}
		bundleLoadingCtx.m_isEnd = true;
		bundleLoadingCtx.m_bundle = loadedBundle;
		bundleCatchItem = PushAssetBundleToCache(_1, loadedBundle);
		bundleCatchItem.m_dependBundleCacheList = dependBundleCacheList;
		if (dependBundleCacheList != null)
		{
			foreach (BundleCacheItem item in dependBundleCacheList)
			{
				item.AddRefrence();
			}
		}
		if (isNewTouchedBundle && _1.m_isResaveFileBundle)
		{
			yield return DealWithResaveFileInBundle(loadedBundle, m_bundleDataHelper);
		}
		UnregBundleLoadingCtx(bundleLoadingCtx);
		_1(loadedBundle, bundleCatchItem);
	}

	protected IEnumerator LoadBundle(string _1, bool _1, Action<AssetBundle, BundleCacheItem> _1, bool _1 = false)
	{
		BundleData.SingleBundleData bundleDataByName = m_bundleDataHelper.GetBundleDataByName(_1);
		if (bundleDataByName == null)
		{
			if (!_1)
			{
				Debug.LogError($"LoadBundle fail {_1}");
			}
			else
			{
				Debug.Log($"LoadBundle fail {_1}");
			}
			_1(null, null);
		}
		else
		{
			IEnumerator iter = LoadBundle(bundleDataByName, _1, _1);
			while (iter.MoveNext())
			{
				yield return null;
			}
		}
	}

	protected IEnumerator LoadBundleFromWWWOrStreamingImpl(BundleData.SingleBundleData _1, bool _1, bool _1, Action<AssetBundle> _1)
	{
		string bundleNameByCurrLocalization = GetBundleNameByCurrLocalization(_1);
		BundleData.SingleBundleData realBundleData = m_bundleDataHelper.GetBundleDataByName(bundleNameByCurrLocalization);
		BundleLoadingCtx value = null;
		uint crc = ((!_1) ? realBundleData.m_bundleCRC : 0u);
		if (IsBundleNeedLoadFromStreamingAssetFile(realBundleData.m_bundleName, realBundleData.m_version))
		{
			string path;
			if (realBundleData.m_isInPersistentPath && m_loadPersistentFirst)
			{
				path = $"{Application.persistentDataPath}/ExportAssetBundle/{realBundleData.m_bundleName}";
				if (!File.Exists(path))
				{
					path = GetStreamingAssetBundlePath(realBundleData.m_bundleName);
				}
			}
			else
			{
				path = GetStreamingAssetBundlePath(realBundleData.m_bundleName);
			}
			AddToLoadedBundle(path);
			AssetBundle assetBundle;
			if (_1)
			{
				AssetBundleCreateRequest req = AssetBundle.LoadFromFileAsync(path, 0u, (ulong)_1.m_fileHeaderOffset);
				if (m_bundleLoadingCtxDict.TryGetValue(_1.m_bundleName, out value))
				{
					value.m_assetBundleCreateRequest = req;
				}
				while (!req.isDone)
				{
					yield return null;
				}
				if (req.assetBundle == null)
				{
					Debug.LogError("LoadBundleFromWWWOrStreamingImpl LoadFromFileAsync  fail {0} {1}", path, crc);
					_1(null);
					yield break;
				}
				assetBundle = req.assetBundle;
			}
			else
			{
				assetBundle = AssetBundle.LoadFromFile(path, 0u, (ulong)_1.m_fileHeaderOffset);
			}
			if (assetBundle != null)
			{
				_1(assetBundle);
				yield break;
			}
		}
		string url = GetBundleLoadingUrl(realBundleData.m_bundleName);
		WWW www = WWW.LoadFromCacheOrDownload(url, realBundleData.m_version, crc);
		if (m_bundleLoadingCtxDict.TryGetValue(_1.m_bundleName, out value))
		{
			value.m_www = www;
		}
		while (!www.isDone && string.IsNullOrEmpty(www.error))
		{
			yield return null;
		}
		if (!string.IsNullOrEmpty(www.error))
		{
			Debug.LogError(www.error);
			_1(null);
		}
		else if (!www.isDone || www.assetBundle == null)
		{
			Debug.LogError($"LoadBundleFromWWWOrStreamingImpl: error={www.error}, url={url}, ver={realBundleData.m_version}");
			_1(null);
		}
		else
		{
			AssetBundle assetBundle = www.assetBundle;
			_1(assetBundle);
		}
	}

	protected string GetBundleNameByCurrLocalization(BundleData.SingleBundleData _1)
	{
		if (string.IsNullOrEmpty(_1.m_localizationKey))
		{
			return _1.m_bundleName;
		}
		int num = _1.m_bundleName.LastIndexOf(".", StringComparison.Ordinal);
		if (num == -1)
		{
			Debug.LogWarning($"GetBundleNameByCurrLocalization error: bundle {_1.m_bundleName} has no localization extension");
			return _1.m_bundleName;
		}
		return $"{_1.m_bundleName.Substring(0, num + 1)}{m_currLocalization.ToLower()}";
	}

	public bool MakeAssetBundleDontUnload(string _1)
	{
		if (m_disableAssetBundle)
		{
			return true;
		}
		BundleData.SingleBundleData bundleDataByAssetPath = GetBundleDataByAssetPath(_1);
		if (bundleDataByAssetPath == null)
		{
			return false;
		}
		BundleCacheItem assetBundleFromCache = GetAssetBundleFromCache(bundleDataByAssetPath.m_bundleName);
		if (assetBundleFromCache == null)
		{
			return false;
		}
		assetBundleFromCache.m_dontUnload = true;
		return true;
	}

	public void LoadResidentAssetBundle(bool _1 = true)
	{
		if (m_disableAssetBundle || !(m_bundleData != null))
		{
			return;
		}
		foreach (BundleData.SingleBundleData bundle in m_bundleData.m_bundleList)
		{
			if (bundle != null && bundle.m_bundleType == BundleData.E_LOAD_TYPE.E_RESIDENT)
			{
				IEnumerator enumerator2 = LoadBundleEx(bundle, _1: false, null);
				while (enumerator2.MoveNext())
				{
				}
			}
		}
	}

	public void ShaderWarmup(string _1)
	{
		BundleCacheItem assetBundleFromCache = GetAssetBundleFromCache(_1);
		if (assetBundleFromCache != null)
		{
			ShaderVariantCollection[] array = assetBundleFromCache.m_bundle.LoadAllAssets<ShaderVariantCollection>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].WarmUp();
			}
		}
	}

	protected BundleCacheItem GetAssetBundleFromCache(string _1)
	{
		if (m_bundleCacheDict.TryGetValue(_1, out var value))
		{
			if (m_enableDetailResourceManagerLog)
			{
				Debug.Log("GetAssetBundleFromCache ok " + _1);
			}
		}
		else if (m_enableDetailResourceManagerLog)
		{
			Debug.Log("GetAssetBundleFromCache null " + _1);
		}
		return value;
	}

	protected BundleCacheItem PushAssetBundleToCache(BundleData.SingleBundleData _1, AssetBundle _1)
	{
		if (!m_bundleCacheDict.TryGetValue(_1.m_bundleName, out var value))
		{
			value = new BundleCacheItem();
			value.m_bundleName = _1.m_bundleName;
			value.m_bundle = _1;
			value.m_hitCount = 0;
			value.m_lastTouchTime = Timer.m_currTime;
			value.m_timeOutTime = Timer.m_currTime.AddSeconds(BundleCacheItem.m_firstTimeOut);
			value.m_bundleData = _1;
			m_bundleCacheDict.set_Item(_1.m_bundleName, value);
		}
		return value;
	}

	protected void OnBundleCacheHit(BundleCacheItem _1)
	{
		if (_1.m_hitCount == 0 || !(_1.m_lastTouchTime.AddSeconds(BundleCacheItem.s_validedHitInterval) > Timer.m_currTime))
		{
			_1.m_lastTouchTime = Timer.m_currTime;
			_1.m_hitCount++;
			switch (_1.m_hitCount)
			{
			case 1:
				_1.m_timeOutTime = Timer.m_currTime.AddSeconds(BundleCacheItem.m_firstTimeOut);
				break;
			case 2:
				_1.m_timeOutTime = _1.m_timeOutTime.AddSeconds(BundleCacheItem.m_OnHitTimeOutDelay * 2);
				break;
			case 3:
				_1.m_timeOutTime = _1.m_timeOutTime.AddSeconds(BundleCacheItem.m_OnHitTimeOutDelay * 4);
				break;
			default:
				_1.m_timeOutTime = _1.m_timeOutTime.AddSeconds(BundleCacheItem.m_OnHitTimeOutDelay * 16);
				break;
			}
		}
	}

	protected bool RegBundleLoadingCtx(string _1, out BundleLoadingCtx _1)
	{
		if (!m_bundleLoadingCtxDict.TryGetValue(_1, out _1))
		{
			_1 = new BundleLoadingCtx();
			_1.m_bundleName = _1;
			_1.m_ref = 1;
			m_bundleLoadingCtxDict.set_Item(_1, _1);
			return false;
		}
		_1.m_ref++;
		return true;
	}

	protected void UnregBundleLoadingCtx(BundleLoadingCtx _1)
	{
		_1.m_ref--;
		if (_1.m_ref <= 0)
		{
			m_bundleLoadingCtxDict.Remove(_1.m_bundleName);
		}
	}

	protected BundleData.SingleBundleData GetBundleDataByAssetPath(string _1)
	{
		if (m_bundleDataHelper == null)
		{
			return null;
		}
		return m_bundleDataHelper.GetBundleDataByAssetPath(_1);
	}

	protected BundleData.SingleBundleData GetResaveFileBundleDataByPath(string _1)
	{
		if (m_bundleDataHelper == null)
		{
			return null;
		}
		return m_bundleDataHelper.GetResaveFileBundleDataByPath(_1);
	}

	protected string GetAssetNameByPath(string _1)
	{
		return Path.GetFileNameWithoutExtension(_1);
	}

	protected void TickBundle()
	{
		if (m_touchedBundleSetDirty)
		{
			SaveTouchedBundleSet();
		}
		if (!(m_nextTickBundleTime > Timer.m_currTime))
		{
			m_nextTickBundleTime = Timer.m_currTime.AddSeconds(15.0);
			UnloadAllUnusedBundles(_1: true);
		}
	}

	protected bool UnloadAllUnusedBundles(bool _1 = false)
	{
		return true;
	}

	protected IEnumerator DealWithResaveFileInBundle(AssetBundle _1, BundleDataHelper _1)
	{
		Debug.Log($"DealWithResaveFileInBundle bundle.name = {_1.name}");
		BundleData.SingleBundleData bundleDataByName = _1.GetBundleDataByName(_1.name);
		int dealedAssetSize = 0;
		Debug.Log("DealWithResaveFileInBundle start resave file");
		foreach (string asset in bundleDataByName.m_assetList)
		{
			Debug.Log($"DealWithResaveFileInBundle assetName: {asset} start");
			ResaveFileSctipableObject resaveFileSctipableObject = _1.LoadAsset<ResaveFileSctipableObject>(asset);
			Debug.Log($"DealWithResaveFileInBundle assetName: {asset} end");
			string text = $"{Application.persistentDataPath}/{GameManager.Instance.GameClientSetting.ResourcesSetting.ResaveFileDestDir}/{resaveFileSctipableObject.m_fileSrcPath}";
			text = text.Replace('\\', '/');
			Debug.Log($"DealWithResaveFileInBundle fileName: {text}");
			string directoryName = Path.GetDirectoryName(text);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			byte[] bytes = resaveFileSctipableObject.GetBytes();
			File.WriteAllBytes(text, bytes);
			dealedAssetSize += bytes.Length;
			Resources.UnloadAsset(resaveFileSctipableObject);
			if (dealedAssetSize > 10000000)
			{
				Debug.Log("DealWithResaveFileInBundle GC.Collect();");
				dealedAssetSize = 0;
				GC.Collect();
			}
			Debug.Log($"DealWithResaveFileInBundle fileName: {text} success");
			yield return null;
		}
		Debug.Log("DealWithResaveFileInBundle end GC.Collect();");
		GC.Collect();
	}

	private string ConvertRelativePathFile2OrginalPathFile(string _1)
	{
		string text = Path.GetFileName(_1).Replace(".asset", "");
		int startIndex = text.LastIndexOf("_");
		string[] array = text.Remove(startIndex, 1).Insert(startIndex, ".").Split('_');
		string text2 = string.Empty;
		string[] array2 = array;
		foreach (string arg in array2)
		{
			text2 = $"{text2}/{arg}";
		}
		string directoryName = Path.GetDirectoryName(_1);
		return string.Format("{0}{1}", directoryName.Replace(GameManager.Instance.GameClientSetting.ResourcesSetting.ResaveAssetRoot + "/", ""), text2);
	}

	public string GetResaveRuntimePath(string _1, string _1)
	{
		string text = ConvertRelativePathFile2OrginalPathFile(_1);
		if (Application.isEditor && !GameManager.Instance.GameClientSetting.ResourcesSetting.LoadAssetFromBundleInEditor)
		{
			return $"{_1}/{text}";
		}
		return $"{Application.persistentDataPath}/{GameManager.Instance.GameClientSetting.ResourcesSetting.ResaveFileDestDir}/{_1}/{text}";
	}

	public string TryGetResaveFile(string _1, string _1)
	{
		string resaveRuntimePath = GetResaveRuntimePath(_1, _1);
		if (File.Exists(resaveRuntimePath))
		{
			return resaveRuntimePath;
		}
		return null;
	}

	public IEnumerator DownloadResaveFile(string _1, HashSet<string> _1, Action<string, bool> _1)
	{
		bool ret = true;
		foreach (string relativePath in _1)
		{
			if (TryGetResaveFile(_1, relativePath) != null)
			{
				continue;
			}
			BundleData.SingleBundleData resaveFileBundleDataByPath = GetResaveFileBundleDataByPath(relativePath);
			if (resaveFileBundleDataByPath == null)
			{
				Debug.LogError($"Load Resave BundleData {relativePath} failed");
				ret = false;
				continue;
			}
			AssetBundle bundle = null;
			IEnumerator iter = LoadBundle(resaveFileBundleDataByPath, _1: false, (AssetBundle assetBundle, BundleCacheItem bundleCacheItem) =>
			{
				bundle = assetBundle;
			});
			while (iter.MoveNext())
			{
				yield return null;
			}
			if (bundle == null)
			{
				Debug.LogError($"Load Resave Bundle {relativePath} failed");
				ret = false;
			}
			else
			{
				yield return DealWithResaveFileInBundle(bundle, m_bundleDataHelper);
			}
		}
		UnloadAllUnusedBundles();
		_1?.Invoke(_1, ret);
	}

	public void StartDownloadResaveFile(string _1, HashSet<string> _1, Action<string, bool> _1)
	{
		m_corutineHelper.StartCorutine(DownloadResaveFile(_1, _1, _1));
	}

	protected bool LoadTouchedBundleSet()
	{
		string filePersistentPath = Util.GetFilePersistentPath("TouchedBundleSet");
		if (!File.Exists(filePersistentPath))
		{
			m_touchedBundleSet = new HashSet<string>();
			SaveTouchedBundleSet(_1: true);
			return true;
		}
		try
		{
			FileStream fileStream = null;
			List<string> list = new List<string>();
			m_touchedBundleSet = new HashSet<string>();
			using (fileStream = File.OpenRead(filePersistentPath))
			{
				list = new BinaryFormatter().Deserialize(fileStream) as List<string>;
			}
			foreach (string item in list)
			{
				m_touchedBundleSet.Add(item);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError($"LoadTouchedBundleSet failed! error = {ex.Message}");
			m_touchedBundleSet = new HashSet<string>();
			SaveTouchedBundleSet(_1: true);
			return false;
		}
		return true;
	}

	public void SaveTouchedBundleSet(bool _1 = false)
	{
		if (m_touchedBundleSet == null || (!_1 && !m_touchedBundleSetDirty))
		{
			return;
		}
		try
		{
			string filePersistentPath = Util.GetFilePersistentPath("TouchedBundleSet");
			FileStream fileStream = null;
			List<string> list = new List<string>();
			foreach (string item in m_touchedBundleSet)
			{
				list.Add(item);
			}
			using (fileStream = File.Open(filePersistentPath, FileMode.OpenOrCreate, FileAccess.Write))
			{
				new BinaryFormatter().Serialize(fileStream, list);
			}
			m_touchedBundleSetDirty = false;
		}
		catch (Exception ex)
		{
			Debug.LogError("SaveTouchedBundleSet Error: {0}", ex.Message);
		}
	}

	public bool AddBundle2TouchedBundleSet(string _1, bool _1 = true)
	{
		if (_1 && m_bundleDataHelper.GetBundleDataByName(_1) == null)
		{
			return false;
		}
		if (m_touchedBundleSet.Add(_1))
		{
			m_touchedBundleSetDirty = true;
			return true;
		}
		return false;
	}

	public bool IsAssetInTouchedBundleSet(string _1)
	{
		BundleData.SingleBundleData bundleDataByAssetPath = m_bundleDataHelper.GetBundleDataByAssetPath(_1);
		if (bundleDataByAssetPath == null)
		{
			return false;
		}
		return m_touchedBundleSet.Contains(bundleDataByAssetPath.m_bundleName);
	}

	public void SetLoadPersistentFirst(bool _1)
	{
		m_loadPersistentFirst = _1;
	}

	public void StartAssetBundleManifestLoading(Action<bool> _1)
	{
		Debug.Log("ResourceManager.StartAssetBundleManifestLoading");
		if (State != RMState.AssetBundlePreUpdateEnd && State != RMState.BundleDataLoadEnd)
		{
			Debug.LogError("StartAssetBundleManifestLoading in wrong state");
			_1(obj: false);
			return;
		}
		State = RMState.AssetBundleManifestLoading;
		if (m_disableAssetBundle)
		{
			Debug.Log("ResourceManager.StartAssetBundleManifestLoading skip");
			State = RMState.AssetBundleManifestLoadEnd;
			GameEntryResLoader.Destroy();
			_1(obj: true);
		}
		else
		{
			m_eventAssetBundleManifestLoading += _1;
			m_corutineHelper.StartCorutine(AssetBundleManifestLoadingWorker);
		}
	}

	protected IEnumerator AssetBundleManifestLoadingWorker()
	{
		BundleData.SingleBundleData bundleDataByName = m_bundleDataHelper.GetBundleDataByName(GetAssetBundleManifestBundleName());
		AssetBundle manifestBundle = null;
		yield return LoadBundleFromWWWOrStreamingImpl(bundleDataByName, _1: false, _1: true, (AssetBundle assetBundle) =>
		{
			manifestBundle = assetBundle;
		});
		if (manifestBundle == null)
		{
			OnAssetBundleManifestLoadingWorkerEnd(_1: false);
			yield break;
		}
		Debug.Log("AssetBundleManifestLoadingWorker download AssetBundleManifest ok");
		AssetBundleManifest[] array = manifestBundle.LoadAllAssets<AssetBundleManifest>();
		if (array.Length == 0)
		{
			Debug.LogError("BundleDataLoadingWorker can not find AssetBundleManifest in bundle ");
			OnAssetBundleManifestLoadingWorkerEnd(_1: false);
			yield break;
		}
		m_assetBundleManifest = array[0];
		Debug.Log("AssetBundleManifestLoadingWorker m_assetBundleManifest load ok");
		manifestBundle.Unload(unloadAllLoadedObjects: false);
		OnAssetBundleManifestLoadingWorkerEnd(_1: true);
	}

	protected void OnAssetBundleManifestLoadingWorkerEnd(bool _1)
	{
		if (_1)
		{
			State = RMState.AssetBundleManifestLoadEnd;
			GameEntryResLoader.Destroy();
		}
		if (m_eventAssetBundleManifestLoading != null)
		{
			m_eventAssetBundleManifestLoading(_1);
			m_eventAssetBundleManifestLoading = null;
		}
	}

	protected string GetAssetBundleManifestBundleName()
	{
		return Util.GetCurrentTargetPlatform();
	}

	public void StartAssetBundlePreUpdateing(Action<bool> _1)
	{
		Debug.Log("ResourceManager.StartBundleDataLoading");
		if (State != RMState.BundleDataLoadEnd)
		{
			Debug.LogError("StartAssetBundlePreUpdateing in wrong state");
			_1(obj: false);
			return;
		}
		State = RMState.AssetBundlePreUpdateing;
		if (m_skipAssetBundlePreUpdateing)
		{
			Debug.Log("ResourceManager.StartAssetBundlePreUpdateing skip");
			State = RMState.AssetBundlePreUpdateEnd;
			_1(obj: true);
		}
		else if (PlayerPrefs.GetInt("PreUpdateVersion4BundleData") == m_bundleData.m_version && m_lastPreUpdateBundleData == null && !IsForceCustomPreUpdate())
		{
			Debug.Log("StartAssetBundlePreUpdateing do not need");
			State = RMState.AssetBundlePreUpdateEnd;
			_1(obj: true);
		}
		else
		{
			m_eventOnAssetBundleUpdateingEnd += _1;
			CalcPreUpdateBundleListByBundleData();
			StartAssetBundleUpdateingWorkers(OnAssetBundlePreUpdateingWorkerEnd);
		}
	}

	protected void StartAssetBundleUpdateingWorkers(Action<bool> _1, Action<BundleData.SingleBundleData> _1 = null)
	{
		m_isAllUpdateWorkerSuccess = true;
		m_assetBundleUpdateingDownloadedByte = 0L;
		for (int i = 0; i < m_updateingWorkerCount; i++)
		{
			m_updateWorkerAliveCount++;
			m_corutineHelper.StartCorutine(AssetBundleUpdateingWorker(_1, _1));
		}
	}

	protected IEnumerator AssetBundleUpdateingWorker(Action<bool> _1, Action<BundleData.SingleBundleData> _1 = null)
	{
		bool isDownloadSuccess;
		do
		{
			BundleData.SingleBundleData singleBundleData = GetSingleBundleData4PreUpdate();
			if (singleBundleData == null)
			{
				_1(obj: true);
				yield break;
			}
			string url = GetDownloadBundleUrl(singleBundleData.m_bundleName);
			Debug.Log("AssetBundleUpdateingWorker download start " + url);
			isDownloadSuccess = false;
			int retryCount = GameManager.Instance.GameClientSetting.ResourcesSetting.BundlePreUpdateRetryCount;
			float retryTimeDelay = GameManager.Instance.GameClientSetting.ResourcesSetting.BundlePreUpdateRetryTimeDelay;
			while (retryCount > 0)
			{
				Debug.Log($"Start download bundle:{singleBundleData.m_bundleName}, retryCount = {retryCount}, version = {singleBundleData.m_version}");
				long currDownloadByte = 0L;
				WWW www = WWW.LoadFromCacheOrDownload(url, singleBundleData.m_version, singleBundleData.m_bundleCRC);
				while (!www.isDone && string.IsNullOrEmpty(www.error))
				{
					m_assetBundleUpdateingDownloadedByte -= currDownloadByte;
					long num = (long)((float)singleBundleData.m_size * www.progress);
					m_assetBundleUpdateingDownloadedByte += num;
					currDownloadByte = num;
					yield return null;
				}
				if (!string.IsNullOrEmpty(www.error))
				{
					Debug.LogError(www.error);
					retryCount--;
					m_assetBundleUpdateingDownloadedByte -= currDownloadByte;
					yield return WaitForTimeSecond(retryTimeDelay);
					continue;
				}
				if (!www.isDone || www.assetBundle == null)
				{
					Debug.LogError("AssetBundleUpdateingWorker download  fail url = " + url);
					retryCount--;
					m_assetBundleUpdateingDownloadedByte -= currDownloadByte;
					yield return WaitForTimeSecond(retryTimeDelay);
					continue;
				}
				m_assetBundleUpdateingDownloadedByte -= currDownloadByte;
				m_assetBundleUpdateingDownloadedByte += singleBundleData.m_size;
				if (singleBundleData.m_isResaveFileBundle)
				{
					yield return DealWithResaveFileInBundle(www.assetBundle, m_bundleDataHelper);
				}
				www.assetBundle.Unload(unloadAllLoadedObjects: true);
				Debug.Log("AssetBundleUpdateingWorker download ok " + url);
				_1?.Invoke(singleBundleData);
				isDownloadSuccess = true;
				break;
			}
		}
		while (isDownloadSuccess);
		_1(obj: false);
	}

	protected IEnumerator WaitForTimeSecond(float _1)
	{
		Debug.Log("WaitForTimeSecond: " + _1);
		DateTime outTime = DateTime.Now.AddSeconds(_1);
		while (outTime > DateTime.Now)
		{
			yield return null;
		}
	}

	protected void CalcPreUpdateBundleListByBundleData()
	{
		if (State < RMState.BundleDataLoadEnd || m_skipAssetBundlePreUpdateing)
		{
			return;
		}
		if (GetCustomPreUpdateBundleListFunc != null)
		{
			m_customPreUpdateBundleList = GetCustomPreUpdateBundleListFunc();
		}
		if ((PlayerPrefs.GetInt("PreUpdateVersion4BundleData") == m_bundleData.m_version && !IsForceCustomPreUpdate()) || m_updateingBundleList != null)
		{
			return;
		}
		m_updateingBundleList = new List<BundleData.SingleBundleData>();
		if (GetCustomSkipPreUpdateBundleListFunc != null)
		{
			m_customSkipPreUpdateBundleList = GetCustomSkipPreUpdateBundleListFunc();
		}
		foreach (BundleData.SingleBundleData newBundleData in m_bundleData.m_bundleList)
		{
			if (IsBundleInCustomPreUpdateList(newBundleData.m_bundleName))
			{
				Log("CalcPreUpdateBundleListByBundleData: ForceUpdate bundleName:" + newBundleData.m_bundleName);
				m_updateingBundleList.Add(newBundleData);
				continue;
			}
			BundleData.SingleBundleData singleBundleData = m_lazyUpdateBundles.Find((BundleData.SingleBundleData singleBundleData6) => singleBundleData6.m_bundleName == newBundleData.m_bundleName);
			if (!m_touchedBundleSet.Contains(newBundleData.m_bundleName) && singleBundleData == null)
			{
				Log($"CalcPreUpdateBundleListByBundleData: skip bundle:{newBundleData.m_bundleName} for lazyUpdate");
				continue;
			}
			BundleData.SingleBundleData singleBundleData2 = null;
			BundleData.SingleBundleData singleBundleData3 = null;
			BundleData.SingleBundleData singleBundleData4 = null;
			BundleData.SingleBundleData singleBundleData5 = null;
			bool flag = false;
			if (m_lastPreUpdateBundleData != null)
			{
				foreach (BundleData.SingleBundleData bundle in m_lastPreUpdateBundleData.m_bundleList)
				{
					if (bundle.m_bundleName == newBundleData.m_bundleName)
					{
						singleBundleData2 = bundle;
						Log("CalcPreUpdateBundleListByBundleData: lastBundleData.version = " + bundle.m_version + " " + bundle.m_bundleName);
						break;
					}
				}
			}
			if (m_streamingAssetsBundleData != null)
			{
				foreach (BundleData.SingleBundleData bundle2 in m_streamingAssetsBundleData.m_bundleList)
				{
					if (bundle2.m_bundleName == newBundleData.m_bundleName)
					{
						singleBundleData3 = (bundle2.m_isInStreamingAssets ? bundle2 : null);
						singleBundleData4 = (bundle2.m_isLazyUpdate ? bundle2 : null);
						if (singleBundleData3 == null && bundle2.m_isLazyUpdate)
						{
							singleBundleData3 = singleBundleData4;
						}
						if (singleBundleData3 != null)
						{
							Log("CalcPreUpdateBundleListByBundleData: streamAssetBundleDataItem.version = " + singleBundleData3.m_version + " " + singleBundleData3.m_bundleName);
						}
						else
						{
							Log("CalcPreUpdateBundleListByBundleData: streamAssetBundleDataItem == null");
						}
						break;
					}
				}
			}
			if (singleBundleData2 == null || singleBundleData3 == null)
			{
				singleBundleData5 = ((singleBundleData2 == null) ? singleBundleData3 : singleBundleData2);
				if (singleBundleData3 != null)
				{
					flag = m_streamingAssetsMissingBundles.Contains(singleBundleData3);
					Log("CalcPreUpdateBundleListByBundleData: 1 isStreamAssetMissingBundle: " + flag);
				}
			}
			else
			{
				singleBundleData5 = ((singleBundleData2.m_version > singleBundleData3.m_version) ? singleBundleData2 : singleBundleData3);
				if (singleBundleData3.m_version > singleBundleData2.m_version)
				{
					flag = m_streamingAssetsMissingBundles.Contains(singleBundleData3);
					Log("CalcPreUpdateBundleListByBundleData: 2 isStreamAssetMissingBundle: " + flag);
				}
			}
			if (!((singleBundleData5 == null || singleBundleData5.m_version != newBundleData.m_version || singleBundleData5.m_bundleHash != newBundleData.m_bundleHash) | flag))
			{
				continue;
			}
			if (!IsBundleInSkipPreUpdateList(newBundleData.m_bundleName))
			{
				if (singleBundleData5 != null)
				{
					Debug.Log($"currCachedAssetBundleDataItem.name:{singleBundleData5.m_bundleName}");
					Debug.Log($"currCachedAssetBundleDataItem.m_version:{singleBundleData5.m_version} != newBundleData.m_version:{newBundleData.m_version}");
					Debug.Log($"or currCachedAssetBundleDataItem.m_bundleHash:{singleBundleData5.m_bundleHash} != newBundleData.m_bundleHash:{newBundleData.m_bundleHash}");
				}
				else
				{
					Debug.Log(newBundleData.m_bundleName + " isStreamAssetMissingBundle = true");
				}
				m_updateingBundleList.Add(newBundleData);
			}
			else
			{
				Debug.Log("Skip preUpdate BundleName:" + newBundleData.m_bundleName);
			}
		}
		m_assetBundleUpdateingTotalByte = 0L;
		foreach (BundleData.SingleBundleData updateingBundle in m_updateingBundleList)
		{
			m_assetBundleUpdateingTotalByte += updateingBundle.m_size;
		}
	}

	protected BundleData.SingleBundleData GetSingleBundleData4PreUpdate()
	{
		if (m_updateingBundleList.Count == 0)
		{
			return null;
		}
		BundleData.SingleBundleData singleBundleData = m_updateingBundleList.get_Item(0);
		m_updateingBundleList.Remove(singleBundleData);
		return singleBundleData;
	}

	protected void OnAssetBundlePreUpdateingWorkerEnd(bool _1)
	{
		m_updateWorkerAliveCount--;
		if (!_1)
		{
			m_isAllUpdateWorkerSuccess = false;
		}
		if (m_updateWorkerAliveCount == 0)
		{
			if (m_isAllUpdateWorkerSuccess)
			{
				State = RMState.AssetBundlePreUpdateEnd;
			}
			if (m_isAllUpdateWorkerSuccess)
			{
				PlayerPrefs.SetInt("PreUpdateVersion4BundleData", m_bundleData.m_version);
				PlayerPrefs.Save();
				Debug.Log(string.Format("Set PlayerPrefs {0}={1}", "PreUpdateVersion4BundleData", m_bundleData.m_version));
			}
			if (m_eventOnAssetBundleUpdateingEnd != null)
			{
				m_eventOnAssetBundleUpdateingEnd(m_isAllUpdateWorkerSuccess);
				m_eventOnAssetBundleUpdateingEnd = null;
			}
		}
	}

	public float GetAssetBundleUpdateingPercent()
	{
		if (m_assetBundleUpdateingTotalByte == 0L)
		{
			return 0f;
		}
		return (float)m_assetBundleUpdateingDownloadedByte / (float)m_assetBundleUpdateingTotalByte;
	}

	public long GetPreUpdateingDownloadedBytes()
	{
		return m_assetBundleUpdateingDownloadedByte;
	}

	public long GetTotalPreUpdateingDownloadBytes()
	{
		CalcPreUpdateBundleListByBundleData();
		return m_assetBundleUpdateingTotalByte;
	}

	public void StartDownloadUntouchedAssets(HashSet<string> _1, Action<bool> _1)
	{
		if (m_updateWorkerAliveCount != 0)
		{
			Debug.LogError("Still loading.Cannot Start download untouch asset!");
			_1(obj: false);
			return;
		}
		if (State != RMState.AssetBundleManifestLoadEnd)
		{
			Debug.LogError("Resource Manager not ready.Cannot Start download untouch asset!");
			_1(obj: false);
			return;
		}
		HashSet<BundleData.SingleBundleData> hashSet = new HashSet<BundleData.SingleBundleData>();
		foreach (string item in _1)
		{
			BundleData.SingleBundleData bundleDataByAssetPath = GetBundleDataByAssetPath(item);
			if (bundleDataByAssetPath == null)
			{
				Debug.LogError($"Load Untouched BundleData {item} failed");
			}
			else if (!m_touchedBundleSet.Contains(bundleDataByAssetPath.m_bundleName))
			{
				hashSet.Add(bundleDataByAssetPath);
			}
		}
		if (hashSet.Count == 0)
		{
			_1(obj: true);
		}
		m_updateingBundleList.AddRange(hashSet);
		m_assetBundleUpdateingTotalByte = 0L;
		foreach (BundleData.SingleBundleData updateingBundle in m_updateingBundleList)
		{
			m_assetBundleUpdateingTotalByte += updateingBundle.m_size;
		}
		m_eventOnAssetBundleUpdateingEnd += _1;
		StartAssetBundleUpdateingWorkers(OnUntouchedAssetBundleUpdateingWorkerEnd, (BundleData.SingleBundleData singleBundleData) =>
		{
			AddBundle2TouchedBundleSet(singleBundleData.m_bundleName);
		});
	}

	protected void OnUntouchedAssetBundleUpdateingWorkerEnd(bool _1)
	{
		m_updateWorkerAliveCount--;
		if (!_1)
		{
			m_isAllUpdateWorkerSuccess = false;
		}
		if (m_updateWorkerAliveCount == 0 && m_eventOnAssetBundleUpdateingEnd != null)
		{
			m_eventOnAssetBundleUpdateingEnd(m_isAllUpdateWorkerSuccess);
			m_eventOnAssetBundleUpdateingEnd = null;
		}
	}

	public long GetTotalUntouchedAssetBundleDownloadBytes()
	{
		return m_assetBundleUpdateingTotalByte;
	}

	public void ClearStreamingAssetBundleAssetList()
	{
		if (!m_disableAssetBundleDownload)
		{
			Debug.LogWarning("ClearStreamingAssetBundleAssetList clean bundle asset paths");
			if (null != m_streamingAssetsBundleData)
			{
				m_streamingAssetsBundleData.ClearAllBundleDataAssetLst();
			}
			if (m_streamingAssetsBundleDataHelper != null)
			{
				m_streamingAssetsBundleDataHelper.ClearAssetPath2BundleDataDic();
			}
		}
	}

	protected bool IsForceCustomPreUpdate()
	{
		if (m_customPreUpdateBundleList != null)
		{
			return m_customPreUpdateBundleList.Count != 0;
		}
		return false;
	}

	protected bool IsBundleInCustomPreUpdateList(string _1)
	{
		if (m_customPreUpdateBundleList != null)
		{
			return m_customPreUpdateBundleList.Contains(_1);
		}
		return false;
	}

	protected bool IsBundleInSkipPreUpdateList(string _1)
	{
		if (m_customSkipPreUpdateBundleList != null)
		{
			return m_customSkipPreUpdateBundleList.Contains(_1);
		}
		return false;
	}

	protected void Log(string _1)
	{
		Debug.Log($"[Hot]{_1}");
	}

	public bool CheckStreamingBundleDataBasicVersion()
	{
		return CheckStreamingBundleDataBasicVersionInternal();
	}

	private bool CheckStreamingBundleDataBasicVersionInternal()
	{
		if (m_streamingAssetsBundleData != null && m_bundleData != null)
		{
			Debug.Log($"[ResourceMananger] CheckStreamingBundleDataBasicVersionInternal  streamingAssets {m_streamingAssetsBundleData.m_basicVersion}, m_bundleData {m_bundleData.m_basicVersion}");
			if (m_streamingAssetsBundleData.m_basicVersion != m_bundleData.m_basicVersion)
			{
				return false;
			}
		}
		return true;
	}

	public void StartBundleDataLoading(Action<StateErrorCode> _1)
	{
		Debug.Log("ResourceManager.StartBundleDataLoading");
		if (State != RMState.StreamingAssetsFilesProcessEnd)
		{
			Debug.LogError("StartBundleDataLoading in wrong state");
			_1(StateErrorCode.Fail);
			return;
		}
		State = RMState.BundleDataLoading;
		if (m_disableAssetBundle)
		{
			Debug.Log("ResourceManager.StartBundleDataLoading skip");
			State = RMState.BundleDataLoadEnd;
			_1(StateErrorCode.Success);
		}
		else
		{
			EventOnBundleDataLoadingEnd += _1;
			m_corutineHelper.StartCorutine(BundleDataLoadingWorker);
		}
	}

	private IEnumerator BundleDataLoadingWorker()
	{
		uint urlBundleDataCRC = 0u;
		int lastPreUpdateBundleDataVersion = PlayerPrefs.GetInt("PreUpdateVersion4BundleData");
		int version = m_streamingAssetsBundleData.m_version;
		m_currBundleDataVersion = PlayerPrefs.GetInt("BundleDataVersion");
		m_currBundleDataVersion = ((m_currBundleDataVersion == 0) ? version : m_currBundleDataVersion);
		if (m_disableAssetBundleDownload)
		{
			int bundleDataVersion4Loading = m_currBundleDataVersion;
			bundleDataVersion4Loading = ((bundleDataVersion4Loading > version) ? bundleDataVersion4Loading : version);
			bundleDataVersion4Loading = ((bundleDataVersion4Loading > lastPreUpdateBundleDataVersion) ? bundleDataVersion4Loading : lastPreUpdateBundleDataVersion);
			m_bundleData = m_streamingAssetsBundleData;
			Debug.Log($"ResourceManager.StartBundleDataLoading download skip load from streamingassets url bundleDataVersion4Loading = m_currBundleDataVersion = {bundleDataVersion4Loading}");
		}
		else
		{
			int urlBundleDataVersion = 0;
			bool checkComplete = false;
			IEnumerator iter = CheckBundleDataVersionFromUrl((bool flag, int num, bool flag2, uint num2, bool flag3) =>
			{
				checkComplete = flag;
				urlBundleDataVersion = num;
				urlBundleDataCRC = num2;
			});
			while (iter.MoveNext())
			{
				yield return null;
			}
			if (!checkComplete)
			{
				OnBundleDataLoadingWorkerEnd(StateErrorCode.Fail);
			}
			if (checkComplete && m_urlBundleBasicVersion > 0 && GameManager.Instance.GameClientSetting.LoginSetting.BasicVersion != m_urlBundleBasicVersion)
			{
				Debug.Log($"BundleDataLoadingWorker BasicVersion is not match app:{GameManager.Instance.GameClientSetting.LoginSetting.BasicVersion} url:{m_urlBundleBasicVersion}");
				OnBundleDataLoadingWorkerEnd(StateErrorCode.BasicVersionMisMatch);
				yield break;
			}
			if (urlBundleDataVersion == m_currBundleDataVersion)
			{
				Debug.Log("BundleDataLoadingWorker urlBundleDataVersion = m_currBundleDataVersion = " + m_currBundleDataVersion);
			}
			int bundleDataVersion4Loading = urlBundleDataVersion;
			string bundleDataBundleUrl = GetDownloadBundleUrl(PathHelper.BundleDataBundleName);
			if (lastPreUpdateBundleDataVersion != 0 && lastPreUpdateBundleDataVersion != bundleDataVersion4Loading)
			{
				Debug.Log($"BundleDataLoadingWorker LoadFromCacheOrDownload for m_oldBundleData {bundleDataBundleUrl} {lastPreUpdateBundleDataVersion}");
				AssetBundle assetBundle = null;
				yield return LoadBundleFromCacheOrDownload(bundleDataBundleUrl, lastPreUpdateBundleDataVersion, 0u, (AssetBundle assetBundle3) =>
				{
					assetBundle = assetBundle3;
				});
				if (assetBundle == null)
				{
					Debug.LogError("BundleDataLoadingWorker download old BundleDataBundle  fail url = " + bundleDataBundleUrl);
					OnBundleDataLoadingWorkerEnd(StateErrorCode.Fail);
					yield break;
				}
				Debug.Log("BundleDataLoadingWorker download m_lastPreUpdateBundleData bundle ok");
				m_lastPreUpdateBundleData = assetBundle.LoadAsset<BundleData>(PathHelper.BundleDataAssetName);
				if (m_lastPreUpdateBundleData == null)
				{
					Debug.LogError("BundleDataLoadingWorker LoadAsset for old m_bundleData fail");
					OnBundleDataLoadingWorkerEnd(StateErrorCode.Fail);
					yield break;
				}
				Debug.Log($"BundleDataLoadingWorker load m_lastPreUpdateBundleData from {PathHelper.BundleDataAssetName} ok, Ver={m_lastPreUpdateBundleData.m_version}.");
				assetBundle.Unload(unloadAllLoadedObjects: false);
				if (m_lastPreUpdateBundleData.m_version != lastPreUpdateBundleDataVersion)
				{
					m_lastPreUpdateBundleData = null;
				}
			}
			Debug.Log($"BundleDataLoadingWorker LoadFromCacheOrDownload for new m_bundleData {bundleDataBundleUrl} {bundleDataVersion4Loading}");
			AssetBundle assetBundle2 = null;
			yield return LoadBundleFromCacheOrDownload(bundleDataBundleUrl, bundleDataVersion4Loading, urlBundleDataCRC, (AssetBundle assetBundle3) =>
			{
				assetBundle2 = assetBundle3;
			});
			if (assetBundle2 == null)
			{
				Debug.LogError("BundleDataLoadingWorker download newest BundleDataBundle  fail url = " + bundleDataBundleUrl);
				OnBundleDataLoadingWorkerEnd(StateErrorCode.Fail);
				yield break;
			}
			Debug.Log("BundleDataLoadingWorker download newest BundleDataBundle ok");
			m_bundleData = assetBundle2.LoadAsset<BundleData>(PathHelper.BundleDataAssetName);
			if (m_bundleData == null)
			{
				Debug.LogError("BundleDataLoadingWorker LoadAsset for m_bundleData fail");
				OnBundleDataLoadingWorkerEnd(StateErrorCode.Fail);
				yield break;
			}
			Debug.Log("BundleDataLoadingWorker load m_bundleData ok");
			assetBundle2.Unload(unloadAllLoadedObjects: false);
		}
		m_currBundleDataVersion = m_bundleData.m_version;
		PlayerPrefs.SetInt("BundleDataVersion", m_bundleData.m_version);
		PlayerPrefs.Save();
		Debug.Log(string.Format("Set PlayerPrefs {0}={1}", "BundleDataVersion", m_bundleData.m_version));
		m_bundleDataHelper = new BundleDataHelper(m_bundleData, m_assetPathIgnoreCase);
		OnBundleDataLoadingWorkerEnd(StateErrorCode.Success);
	}

	public IEnumerator CheckBundleDataVersionFromUrl(Action<bool, int, bool, uint, bool> _1, string _1 = null)
	{
		if (m_disableAssetBundle || m_disableAssetBundleDownload)
		{
			_1(_1: true, 0, _1: true, 0u, _1: true);
			yield break;
		}
		int streamingAssetsBundleDataVersion = m_streamingAssetsBundleData.m_version;
		string bundleDataVersionUrl = (string.IsNullOrEmpty(_1) ? GetDownloadBundleUrl(PathHelper.BundleDataVersionFileName) : _1);
		Debug.Log("CheckBundleDataVersionFromUrl start download BundleDataVersion url = " + bundleDataVersionUrl);
		WWW wwwBundleDataVersion = new WWW(CommonUtility.Url(bundleDataVersionUrl));
		while (!wwwBundleDataVersion.isDone && string.IsNullOrEmpty(wwwBundleDataVersion.error))
		{
			yield return null;
		}
		if (!string.IsNullOrEmpty(wwwBundleDataVersion.error))
		{
			Debug.LogError(wwwBundleDataVersion.error);
			_1(_1: false, 0, _1: false, 0u, _1: true);
			yield break;
		}
		if (string.IsNullOrEmpty(wwwBundleDataVersion.text))
		{
			Debug.LogError("CheckBundleDataVersionFromUrl download BundleDataVersion  fail url = " + bundleDataVersionUrl);
			_1(_1: false, 0, _1: false, 0u, _1: true);
			yield break;
		}
		string[] array = wwwBundleDataVersion.text.Split(',');
		int num = int.Parse((array.Length != 0) ? array[0] : string.Empty);
		uint num2 = uint.Parse((array.Length > 1) ? array[1] : string.Empty);
		int num3 = int.Parse((array.Length > 2) ? array[2] : "1");
		m_urlBundleBasicVersion = ((array.Length > 3) ? int.Parse(array[3]) : m_urlBundleBasicVersion);
		Debug.Log($"CheckBundleDataVersionFromUrl BundleDataVersion: New = {num}; Last = {m_currBundleDataVersion}, Install ={streamingAssetsBundleDataVersion}, NewCRC = {num2}");
		_1(_1: true, num, num == m_currBundleDataVersion, num2, num3 == 1);
	}

	private void OnBundleDataLoadingWorkerEnd(StateErrorCode _1)
	{
		Debug.Log("ResourceManager.OnBundleDataLoadingWorkerEnd");
		if (_1 == StateErrorCode.Success)
		{
			State = RMState.BundleDataLoadEnd;
			foreach (BundleData.SingleBundleData bundle in m_bundleData.m_bundleList)
			{
				if (bundle.m_isNeedPreUpdateByDefault)
				{
					AddBundle2TouchedBundleSet(bundle.m_bundleName);
				}
			}
		}
		if (EventOnBundleDataLoadingEnd != null)
		{
			EventOnBundleDataLoadingEnd(_1);
			EventOnBundleDataLoadingEnd = null;
		}
	}

	public int GetBundleDataBasicVersion()
	{
		if (m_bundleData != null)
		{
			return m_bundleData.m_basicVersion;
		}
		if (m_urlBundleBasicVersion > 0)
		{
			return m_urlBundleBasicVersion;
		}
		return 0;
	}

	public int GetBundleDataVersion()
	{
		return m_currBundleDataVersion;
	}

	public bool IsStreamingAssetVersion()
	{
		if (m_streamingAssetsBundleData == null)
		{
			return false;
		}
		if (m_bundleData == null)
		{
			return false;
		}
		return m_streamingAssetsBundleData.m_version == m_bundleData.m_version;
	}

	public void CheckBundleCache()
	{
		if (!IsBundleCacheSignalFileExist())
		{
			ClearForCacheLost();
			CreateBundleCacheSignalFile();
		}
	}

	private bool IsBundleCacheSignalFileExist()
	{
		if (!CheckFileExist("dontmove.tmp") && !CheckFileExist("signalFile.txt"))
		{
			return false;
		}
		return true;
	}

	private bool CheckFileExist(string _1)
	{
		return File.Exists($"{Application.persistentDataPath}/{_1}".Replace('\\', '/'));
	}

	private void CreateBundleCacheSignalFile()
	{
		string text = string.Format("{0}/{1}", Application.persistentDataPath, "signalFile.txt");
		text = text.Replace('\\', '/');
		string directoryName = Path.GetDirectoryName(text);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		byte[] bytes = new byte[2] { 0, 1 };
		File.WriteAllBytes(text, bytes);
	}

	public void ClearForCacheLost()
	{
		PlayerPrefs.SetInt("StreamingAssetsFileListVersion", 0);
		PlayerPrefs.SetInt("BundleDataVersion", 0);
		PlayerPrefs.SetInt("PreUpdateVersion4BundleData", 0);
		PlayerPrefs.Save();
	}

	public IEnumerator ReserveAsset(string _1, Action<string, UnityEngine.Object> _1, bool _1 = false, int _1 = 0)
	{
		m_loadingOpCount++;
		IEnumerator iter = LoadAsset(_1, (string text, UnityEngine.Object obj) =>
		{
			AddAsset2Reserve(_1, _1, obj);
			if (EventOnAssetLoaded != null)
			{
				EventOnAssetLoaded();
			}
		}, _1);
		while (iter.MoveNext())
		{
			yield return null;
		}
		m_loadingOpCount--;
	}

	public void StartReserveAssetsCorutine(HashSet<string> _1, IDictionary<string, UnityEngine.Object> _1, Action _1, bool _1 = false, int _1 = 0)
	{
		StartLoadAssetsCorutine(_1, _1, () =>
		{
			foreach (KeyValuePair<string, UnityEngine.Object> item in _1)
			{
				AddAsset2Reserve(item.Key, _1, item.Value);
			}
			if (_1 != null)
			{
				_1();
			}
		}, _1);
	}

	private ReserveItem AddAsset2Reserve(string _1, int _1, UnityEngine.Object _1)
	{
		if (m_assetReserveDict.TryGetValue(_1, out var value))
		{
			SetupReserveTimeOut(value, _1);
		}
		else
		{
			value = new ReserveItem();
			value.m_asset = _1;
			SetupReserveTimeOut(value, _1);
			m_assetReserveDict.set_Item(_1, value);
		}
		if (value.m_timeOut == DateTime.MinValue && m_assetsCacheDict.TryGetValue(_1, out var value2))
		{
			value2.m_removeReserveOnHit = true;
		}
		return value;
	}

	private void SetupReserveTimeOut(ReserveItem _1, int _1)
	{
		if (_1 != 0)
		{
			DateTime dateTime = DateTime.Now.AddSeconds(_1);
			_1.m_timeOut = ((_1.m_timeOut < dateTime) ? dateTime : _1.m_timeOut);
		}
	}

	protected void RemoveReserve(string _1)
	{
		m_assetReserveDict.Remove(_1);
	}

	private void RemoveReserve4CacheHit(string _1)
	{
		if (m_assetReserveDict.TryGetValue(_1, out var value) && value.m_timeOut == DateTime.MinValue)
		{
			RemoveReserve(_1);
		}
	}

	protected void ClearAllReserve(HashSet<string> _1 = null)
	{
		if (_1 != null)
		{
			foreach (string item in _1)
			{
				if (m_assetReserveDict.TryGetValue(item, out var value))
				{
					m_assetReserveDict4Keep.Add(item, value);
					continue;
				}
				UnityEngine.Object assetFromCache = GetAssetFromCache(item);
				if (assetFromCache != null)
				{
					value = new ReserveItem();
					value.m_asset = assetFromCache;
					m_assetReserveDict4Keep.Add(item, value);
				}
			}
			m_assetReserveDict.Clear();
			m_assetReserveDict.Merge(m_assetReserveDict4Keep);
			m_assetReserveDict4Keep.Clear();
		}
		else
		{
			m_assetReserveDict.Clear();
		}
	}

	protected void TickReserve()
	{
		DateTime currTime = Timer.m_currTime;
		if (!(m_reserveTickDelayOutTime < currTime))
		{
			return;
		}
		m_reserveTickDelayOutTime = currTime.AddSeconds(5.0);
		foreach (KeyValuePair<string, ReserveItem> item in m_assetReserveDict)
		{
			if (item.Value.m_timeOut != DateTime.MinValue && item.Value.m_timeOut < currTime)
			{
				m_assetReserve4Remove.Add(item.Key);
			}
		}
		if (m_assetReserve4Remove.Count == 0)
		{
			return;
		}
		foreach (string item2 in m_assetReserve4Remove)
		{
			RemoveReserve(item2);
		}
		m_assetReserve4Remove.Clear();
	}

	public void StartStreamingAssetsFilesProcessing(Action<bool> _1)
	{
		Debug.Log("ResourceManager.StartStreamingAssetsFilesProcessing");
		if (State != RMState.Inited)
		{
			Debug.LogError("StartProcessStreamingAssetsFiles in wrong state");
			_1(obj: false);
			return;
		}
		State = RMState.StreamingAssetsFilesProcessing;
		if (m_skipStreamingAssetsFileProcessing)
		{
			Debug.LogWarning("ResourceManager.StartStreamingAssetsFilesProcessing skip processing");
			State = RMState.StreamingAssetsFilesProcessEnd;
			_1(obj: true);
			return;
		}
		int num = PlayerPrefs.GetInt("StreamingAssetsFileListVersion");
		m_streamingAssetsBundleData = Resources.Load<BundleData>(PathHelper.StreamAssetBundleDataResourcesPath);
		if (m_streamingAssetsBundleData == null)
		{
			Debug.LogError("Load streamingAssetsBundleData fail");
			_1(obj: false);
			return;
		}
		m_streamingAssetsBundleDataHelper = new BundleDataHelper(m_streamingAssetsBundleData, m_assetPathIgnoreCase);
		m_streamingAssetsFileList = Resources.Load<StreamingAssetsFileList>(PathHelper.StreamingAssetsFileListResourcesName);
		if (m_streamingAssetsFileList == null)
		{
			Debug.LogError("Load StreamingAssetsFileList fail");
			_1(obj: false);
			return;
		}
		foreach (BundleData.SingleBundleData singleBundleData in m_streamingAssetsBundleData.m_bundleList)
		{
			if (singleBundleData.m_isLazyUpdate)
			{
				m_lazyUpdateBundles.Add(singleBundleData);
			}
			if (singleBundleData.m_isInStreamingAssets && m_streamingAssetsFileList.m_fileList.Find((StreamingAssetsFileList.ListItem listItem) => listItem.m_bundleName == singleBundleData.m_bundleName) == null)
			{
				m_streamingAssetsMissingBundles.Add(singleBundleData);
			}
		}
		if (m_streamingAssetsFileList.m_version <= num)
		{
			m_currStreamingAssetsFileListVersion = num;
			State = RMState.StreamingAssetsFilesProcessEnd;
			Debug.LogWarning("ResourceManager.StartStreamingAssetsFilesProcessing m_streamingAssetsFileList.m_version <= oldVersion, may skip processing");
			_1(obj: true);
		}
		else
		{
			m_currStreamingAssetsFileListVersion = m_streamingAssetsFileList.m_version;
			m_eventOnStreamingAssetsFilesProcessingEnd += _1;
			m_corutineHelper.StartCorutine(StreamingAssetsFileProcessor);
		}
	}

	private IEnumerator StreamingAssetsFileProcessor()
	{
		bool ret = true;
		yield return DealWithResaveFileInBundleAfterStreamingAssetProcessing();
		OnStreamingAssetsFileProcessorEnd(ret);
	}

	private IEnumerator DealWithResaveFileInBundleAfterStreamingAssetProcessing()
	{
		foreach (BundleData.SingleBundleData bundle in m_streamingAssetsBundleData.m_bundleList)
		{
			if (bundle.m_isResaveFileBundle)
			{
				Caching.ClearAllCachedVersions(bundle.m_bundleName);
			}
		}
		string path = $"{Application.persistentDataPath}/{GameManager.Instance.GameClientSetting.ResourcesSetting.ResaveFileDestDir}".Replace('\\', '/');
		if (Directory.Exists(path))
		{
			Directory.Delete(path, recursive: true);
		}
		foreach (StreamingAssetsFileList.ListItem fileItem in m_streamingAssetsFileList.m_fileList)
		{
			if (fileItem.m_bundleName == PathHelper.BundleDataBundleName || fileItem.m_filePath.IndexOf(PathHelper.StreamingAssetsBundlePathDirName) == -1)
			{
				continue;
			}
			BundleData.SingleBundleData bundleDataByName = m_streamingAssetsBundleDataHelper.GetBundleDataByName(fileItem.m_bundleName);
			if (bundleDataByName == null)
			{
				UnityEngine.Debug.LogError($"singleBundleData is null, bundleName = {fileItem.m_bundleName}");
			}
			else if (!bundleDataByName.m_isLazyUpdate && bundleDataByName.m_isResaveFileBundle)
			{
				string srcPath = GetStreamingAssetBundlePath(fileItem.m_bundleName);
				AssetBundleCreateRequest req = AssetBundle.LoadFromFileAsync(srcPath, 0u, (ulong)bundleDataByName.m_fileHeaderOffset);
				while (!req.isDone)
				{
					yield return null;
				}
				AssetBundle assetBundle = req.assetBundle;
				if (assetBundle == null)
				{
					Debug.Log($"Cannot Load Resave Bundle File:{srcPath}");
					continue;
				}
				Debug.LogWarning("DealWithResaveFileInBundle start, bundleName = {0}", fileItem.m_bundleName);
				yield return DealWithResaveFileInBundle(assetBundle, m_streamingAssetsBundleDataHelper);
				assetBundle.Unload(unloadAllLoadedObjects: false);
			}
		}
	}

	private void OnStreamingAssetsFileProcessorEnd(bool _1)
	{
		Debug.Log("ResourceManager.OnStreamingAssetsFileProcessorEnd");
		if (_1)
		{
			State = RMState.StreamingAssetsFilesProcessEnd;
			PlayerPrefs.SetInt("StreamingAssetsFileListVersion", m_currStreamingAssetsFileListVersion);
			PlayerPrefs.Save();
		}
		SaveTouchedBundleSet();
		if (m_eventOnStreamingAssetsFilesProcessingEnd != null)
		{
			m_eventOnStreamingAssetsFilesProcessingEnd(_1);
			m_eventOnStreamingAssetsFilesProcessingEnd = null;
		}
	}

	public IEnumerator LoadUnityScene(string _1, Action<string, UnityEngine.SceneManagement.Scene?> _1, bool _1 = false, bool _1 = false, bool _1 = true)
	{
		if (Application.isEditor)
		{
			m_loadedAssetPathSet.Add(_1);
		}
		m_loadingOpCount++;
		Path.GetFileNameWithoutExtension(_1);
		if (State != RMState.AssetBundleManifestLoadEnd)
		{
			Debug.LogError("LoadUnityScene but  State != RMState.Ready");
			_1(_1, null);
			yield break;
		}
		bool ret = false;
		if (!Application.isEditor || m_loadAssetFromBundleInEditor)
		{
			IEnumerator iter = LoadBundle4UnityScene(_1, (string text, BundleCacheItem bundleCacheItem) =>
			{
				ret = bundleCacheItem != null;
			}, _1, _1);
			while (iter.MoveNext())
			{
				yield return null;
			}
			if (!ret)
			{
				_1(_1, null);
				yield break;
			}
			AsyncOperation asyncOp = SceneManager.LoadSceneAsync(_1, _1 ? LoadSceneMode.Additive : LoadSceneMode.Single);
			while (!asyncOp.isDone)
			{
				yield return null;
			}
		}
		UnityEngine.SceneManagement.Scene sceneByPath = SceneManager.GetSceneByPath(_1);
		if (sceneByPath.IsValid())
		{
			_ = sceneByPath.isLoaded;
		}
		m_loadingOpCount--;
		_1(_1, sceneByPath);
	}

	public void AddGameObjectToCache(object _1, string _1 = "no stack")
	{
		if (_1 != null)
		{
			m_objectCacheList.Add(GetItem(_1, _1));
		}
	}

	public void SetDumpState(ENDumpState _1)
	{
		m_dumpState = _1;
		m_dumpSources.Clear();
	}

	public void DumpGameObjectInfo(string _1)
	{
		FlashCacheList();
		AddDumpSource(_1);
		if (m_dumpState != ENDumpState.None)
		{
			m_objectCacheList.Sort(SortDumplicate);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine($"!!!!!!!dump GameObject from {_1}");
			for (int i = 0; i < m_objectCacheList.Count; i++)
			{
				stringBuilder.AppendLine($"{m_objectCacheList.get_Item(i).m_cacheKey}({m_objectCacheList.get_Item(i).m_stackTrace})");
			}
			Debug.LogWarning(stringBuilder.ToString());
		}
	}

	protected void FlashCacheList()
	{
		m_tempObjectCacheList.Clear();
		foreach (GameObjectCacheItem objectCache in m_objectCacheList)
		{
			if (!objectCache.m_weakRefrence.IsAlive)
			{
				m_tempObjectCacheList.Add(objectCache);
			}
		}
		foreach (GameObjectCacheItem tempObjectCache in m_tempObjectCacheList)
		{
			ReleaseItem(tempObjectCache);
		}
	}

	protected int SortDumplicate(GameObjectCacheItem _1, GameObjectCacheItem _1)
	{
		if (_1 == null || _1 == null)
		{
			return 0;
		}
		return _1.m_cacheKey.CompareTo(_1.m_cacheKey);
	}

	protected void AddDumpSource(string _1)
	{
		if (m_dumpSources.Contains(_1))
		{
			SetDumpState(ENDumpState.None);
		}
		else
		{
			m_dumpSources.Add(_1);
		}
	}

	protected GameObjectCacheItem GetItem(object _1, string _1 = "no stack")
	{
		GameObjectCacheItem gameObjectCacheItem;
		if (m_stack.Count == 0)
		{
			gameObjectCacheItem = new GameObjectCacheItem(_1, _1);
		}
		else
		{
			gameObjectCacheItem = m_stack.Pop();
			gameObjectCacheItem.SetInfo(_1, _1);
		}
		return gameObjectCacheItem;
	}

	protected void ReleaseItem(GameObjectCacheItem _1)
	{
		m_objectCacheList.Remove(_1);
		m_stack.Push(_1);
	}

	public T LoadAssetSync<T>(string _1) where T : UnityEngine.Object
	{
		if (Application.isEditor)
		{
			m_loadedAssetPathSet.Add(_1);
		}
		T val = GetAssetFromCache(_1) as T;
		if (val != null)
		{
			return val;
		}
		int num = _1.LastIndexOf('@');
		string text;
		string text2;
		if (num == -1)
		{
			text = _1;
			text2 = null;
		}
		else
		{
			text = _1.Substring(0, num);
			text2 = _1.Substring(num + 1);
		}
		bool flag = !string.IsNullOrEmpty(text2);
		bool flag2 = IsNeedLoadAllForAssetPath(text);
		if (flag && !flag2)
		{
			throw new ApplicationException($"[{_1}] hasSubAssetName but not in fbx");
		}
		BundleCacheItem bundleCacheItem = null;
		UnityEngine.Object[] allAsset = null;
		if (m_collectResourceLogOpen)
		{
			Debug.Log($"collection asset path = {text}");
		}
		if (State != RMState.AssetBundleManifestLoadEnd)
		{
			LoadAssetByResourcesLoad<T>(text, (string text3, UnityEngine.Object[] array2) =>
			{
				allAsset = array2;
			}, _1: false, flag2);
		}
		else
		{
			if (!Application.isEditor || m_loadAssetFromBundleInEditor)
			{
				IEnumerator enumerator = LoadAssetFromBundleEx(text, (string text3, UnityEngine.Object[] array2, BundleCacheItem bundleCacheItem2) =>
				{
					allAsset = array2;
					bundleCacheItem = bundleCacheItem2;
				});
				while (enumerator.MoveNext())
				{
				}
				bundleCacheItem = ((allAsset != null) ? bundleCacheItem : null);
			}
			else if (Application.isEditor)
			{
				LoadAssetByAssetDatabase<T>(text, (string text3, UnityEngine.Object[] array2) =>
				{
					allAsset = array2;
				}, _1: false, flag2);
			}
			if (allAsset == null || allAsset.Length == 0)
			{
				LoadAssetByResourcesLoad<T>(text, (string text3, UnityEngine.Object[] array2) =>
				{
					allAsset = array2;
				}, _1: false, flag2);
			}
		}
		if (allAsset != null && allAsset.Length != 0)
		{
			if (!flag)
			{
				val = allAsset[0] as T;
			}
			else
			{
				if (allAsset.Length == 2 && (allAsset[1] is Texture2D || allAsset[0] is Sprite))
				{
					UnityEngine.Object obj = allAsset[0];
					allAsset[0] = allAsset[1];
					allAsset[1] = obj;
				}
				UnityEngine.Object obj2 = allAsset[0];
				UnityEngine.Object[] array = allAsset;
				foreach (UnityEngine.Object obj3 in array)
				{
					if (obj3 != null && obj3 != obj2 && obj3.name == text2)
					{
						val = obj3 as T;
						break;
					}
				}
				val = ((val != null) ? val : (obj2 as T));
			}
			if (val == null)
			{
				Debug.Log($"LoadAsset fail for {_1}");
			}
			for (int num3 = 0; num3 < allAsset.Length; num3++)
			{
				UnityEngine.Object obj4 = allAsset[num3];
				if (!(obj4 == null))
				{
					if (obj4 is Sprite)
					{
						PushAssetToCache($"{text}@{obj4.name}", obj4, bundleCacheItem);
					}
					else if (num3 == 0)
					{
						PushAssetToCache(text, obj4, bundleCacheItem);
					}
					else if (obj4 != null)
					{
						PushAssetToCache($"{text}@{obj4.name}", obj4, bundleCacheItem);
					}
				}
			}
		}
		return val;
	}

	public void StartLoadAssetsCorutineEx(HashSet<string> _1, IDictionary<string, UnityEngine.Object> _1, Action _1, bool _1 = false)
	{
		if (_1.Count >= 10)
		{
			int endCout = 0;
			m_corutineHelper.StartCorutine(LoadAssetsCorutineEx(_1, 0, _1, () =>
			{
				endCout++;
				if (endCout == 2)
				{
					_1();
				}
			}, _1));
			m_corutineHelper.StartCorutine(LoadAssetsCorutineEx(_1, 1, _1, () =>
			{
				endCout++;
				if (endCout == 2)
				{
					_1();
				}
			}, _1));
		}
		else
		{
			m_corutineHelper.StartCorutine(LoadAssetsCorutineEx(_1, int.MaxValue, _1, _1, _1));
		}
	}

	protected IEnumerator LoadAssetsCorutineEx(HashSet<string> _1, int _1, IDictionary<string, UnityEngine.Object> _1, Action _1, bool _1)
	{
		int i = -1;
		DateTime startTime = DateTime.Now;
		m_loadingOpCount++;
		foreach (string path in _1)
		{
			i++;
			if (_1 == int.MaxValue || i % 2 == _1)
			{
				UnityEngine.Object asset = null;
				IEnumerator iter = LoadAssetEx(path, (string text, UnityEngine.Object obj) =>
				{
					asset = obj;
				}, _1: false, _1);
				while (iter.MoveNext())
				{
					yield return null;
				}
				if (_1 != null)
				{
					_1.set_Item(path, asset);
				}
				if ((DateTime.Now - startTime).TotalSeconds > 0.33000001311302185)
				{
					startTime = DateTime.Now;
					yield return null;
				}
			}
		}
		_1();
		m_loadingOpCount--;
	}

	public IEnumerator LoadAssetEx<T>(string _1, Action<string, T> _1, bool _1 = false, bool _1 = false) where T : UnityEngine.Object
	{
		if (Application.isEditor)
		{
			m_loadedAssetPathSet.Add(_1);
		}
		m_loadingOpCount++;
		T asset = GetAssetFromCache(_1) as T;
		if (asset != null)
		{
			m_loadingOpCount--;
			_1(_1, asset);
			if (EventOnAssetLoaded != null)
			{
				EventOnAssetLoaded();
			}
			yield break;
		}
		int num = _1.IndexOf('@');
		string assetPath;
		string subAssetName;
		if (num == -1)
		{
			assetPath = _1;
			subAssetName = null;
		}
		else
		{
			assetPath = _1.Substring(0, num);
			subAssetName = _1.Substring(num + 1);
		}
		bool hasSubAssetName = !string.IsNullOrEmpty(subAssetName);
		bool isNeedLoadAllRes = IsNeedLoadAllForAssetPath(assetPath);
		if (hasSubAssetName && !isNeedLoadAllRes)
		{
			m_loadingOpCount--;
			throw new ApplicationException($"[{_1}] hasSubAssetName but not in fbx");
		}
		BundleCacheItem bundleCacheItem = null;
		UnityEngine.Object[] allAsset = null;
		if (m_collectResourceLogOpen)
		{
			Debug.Log($"collection asset path = {assetPath}");
		}
		if (State != RMState.AssetBundleManifestLoadEnd)
		{
			LoadAssetByResourcesLoad<T>(assetPath, (string text, UnityEngine.Object[] array3) =>
			{
				allAsset = array3;
			}, _1, isNeedLoadAllRes);
		}
		else
		{
			if (!Application.isEditor || m_loadAssetFromBundleInEditor)
			{
				IEnumerator iter = LoadAssetFromBundleEx(assetPath, (string text, UnityEngine.Object[] array3, BundleCacheItem bundleCacheItem2) =>
				{
					allAsset = array3;
					bundleCacheItem = bundleCacheItem2;
				}, _1, _1);
				while (iter.MoveNext())
				{
					yield return null;
				}
				bundleCacheItem = ((allAsset != null) ? bundleCacheItem : null);
			}
			if (Application.isEditor && (allAsset == null || allAsset.Length == 0))
			{
				LoadAssetByAssetDatabase<T>(assetPath, (string text, UnityEngine.Object[] array3) =>
				{
					allAsset = array3;
				}, _1, isNeedLoadAllRes);
			}
			if (allAsset == null || allAsset.Length == 0)
			{
				LoadAssetByResourcesLoad<T>(assetPath, (string text, UnityEngine.Object[] array3) =>
				{
					allAsset = array3;
				}, _1, isNeedLoadAllRes);
			}
		}
		if (allAsset != null && allAsset.Length != 0)
		{
			if (!hasSubAssetName)
			{
				asset = allAsset[0] as T;
			}
			else
			{
				if (allAsset.Length == 2 && (allAsset[1] is Texture2D || allAsset[0] is Sprite))
				{
					UnityEngine.Object obj = allAsset[0];
					allAsset[0] = allAsset[1];
					allAsset[1] = obj;
				}
				UnityEngine.Object obj2 = allAsset[0];
				UnityEngine.Object[] array = allAsset;
				foreach (UnityEngine.Object obj3 in array)
				{
					if (obj3 != null && obj3 != obj2 && obj3.name == subAssetName)
					{
						asset = obj3 as T;
						break;
					}
				}
				asset = ((asset != null) ? asset : (obj2 as T));
			}
			if (asset == null)
			{
				if (!_1)
				{
					Debug.LogError($"LoadAsset fail for {_1}");
				}
				else
				{
					Debug.Log($"LoadAsset fail for {_1}");
				}
			}
			for (int num3 = 0; num3 < allAsset.Length; num3++)
			{
				UnityEngine.Object obj4 = allAsset[num3];
				if (!(obj4 == null))
				{
					if (obj4 is Sprite)
					{
						PushAssetToCache($"{assetPath}@{obj4.name}", obj4, bundleCacheItem);
					}
					else if (num3 == 0)
					{
						PushAssetToCache(assetPath, obj4, bundleCacheItem);
					}
					else if (obj4 != null)
					{
						PushAssetToCache($"{assetPath}@{obj4.name}", obj4, bundleCacheItem);
					}
				}
			}
		}
		m_loadingOpCount--;
		if (!Application.isEditor || (GameManager.Instance != null && GameManager.Instance.GameClientSetting.ResourcesSetting.LoadAssetFromBundleInEditor))
		{
			GameObject gameObject = asset as GameObject;
			if (gameObject != null)
			{
				PrefabResourceContainerBase[] componentsInChildren = gameObject.GetComponentsInChildren<PrefabResourceContainerBase>(includeInactive: true);
				PrefabResourceContainerBase[] array2 = componentsInChildren;
				foreach (PrefabResourceContainerBase prefabResourceContainerBase in array2)
				{
					IEnumerator iter = prefabResourceContainerBase.RecacheAllAssetsFromResourceManager();
					while (iter.MoveNext())
					{
						yield return null;
					}
				}
			}
		}
		_1(_1, asset);
		if (EventOnAssetLoaded != null)
		{
			EventOnAssetLoaded();
		}
	}

	protected IEnumerator LoadAssetFromBundleEx(string _1, Action<string, UnityEngine.Object[], BundleCacheItem> _1, bool _1 = false, bool _1 = false)
	{
		BundleData.SingleBundleData bundleData = GetBundleDataByAssetPath(_1);
		if (bundleData == null)
		{
			Debug.Log("LoadAssetFromBundle::bundleData == null, 堆栈: " + StackTraceUtility.ExtractStackTrace());
			Debug.LogError($"LoadAssetFromBundle bundleData=null {_1}");
			_1(_1, null, null);
			yield break;
		}
		if (m_collectResourceLogOpen)
		{
			Debug.Log($"collection res path = {_1}, bundle={bundleData.m_bundleName}");
		}
		AssetBundle bundle = null;
		BundleCacheItem bundleCacheItem = GetAssetBundleFromCache(bundleData.m_bundleName);
		if (bundleCacheItem == null)
		{
			IEnumerator iter = LoadBundleEx(bundleData, _1, (AssetBundle assetBundle, BundleCacheItem bundleCacheItem2) =>
			{
				bundle = assetBundle;
				bundleCacheItem = bundleCacheItem2;
			});
			while (iter.MoveNext())
			{
				yield return null;
			}
			if (bundle == null)
			{
				if (!_1)
				{
					Debug.LogError($"LoadAssetFromBundle LoadBundle fail {bundleData.m_bundleName}");
				}
				else
				{
					Debug.Log($"LoadAssetFromBundle LoadBundle fail {bundleData.m_bundleName}");
				}
				_1(_1, null, null);
				yield break;
			}
		}
		else
		{
			bundle = bundleCacheItem.m_bundle;
		}
		string assetName = Path.GetFileName(_1);
		UnityEngine.Object[] array;
		if (_1)
		{
			AssetBundleRequest assetReqIter = bundle.LoadAssetWithSubAssetsAsync(assetName);
			while (!assetReqIter.isDone)
			{
				yield return null;
			}
			array = assetReqIter.allAssets;
		}
		else
		{
			array = bundle.LoadAssetWithSubAssets(assetName);
		}
		if (array == null || array.Length == 0)
		{
			if (!_1)
			{
				Debug.LogError($"LoadAssetFromBundle bundle.LoadAsset fail {assetName} {bundleData.m_bundleName}");
			}
			else
			{
				Debug.Log($"LoadAssetFromBundle bundle.LoadAsset fail {assetName} {bundleData.m_bundleName}");
			}
			_1(_1, null, null);
		}
		else
		{
			_1(_1, array, bundleCacheItem);
		}
	}

	public bool FixLoading()
	{
		return true;
	}

	protected IEnumerator WaitForBundleLoadComplete(BundleData.SingleBundleData _1, BundleLoadingCtx _1, bool _1, Action<AssetBundle, BundleCacheItem> _1)
	{
		Debug.Log($"LoadBundle start wait for LoadingCtx {_1.m_bundleName}");
		float startWaitTime = Time.realtimeSinceStartup;
		while (!_1.m_isEnd)
		{
			if (!_1)
			{
				AssetBundle assetBundle = null;
				bool flag = false;
				if (_1.m_assetBundleCreateRequest != null && (_1.m_assetBundleCreateRequest.isDone || _1.m_assetBundleCreateRequest.assetBundle != null))
				{
					assetBundle = _1.m_assetBundleCreateRequest.assetBundle;
					flag = true;
					if (assetBundle == null)
					{
						Debug.LogError($"LoadBundle Waiting LoadingCtx LoadFromFileSync fail {_1.m_bundleName}");
					}
				}
				if (_1.m_www != null && _1.m_www.isDone)
				{
					assetBundle = _1.m_www.assetBundle;
					flag = true;
					if (assetBundle == null || !string.IsNullOrEmpty(_1.m_www.error))
					{
						Debug.LogError($"LoadBundle Waiting LoadingCtx LoadFromCacheOrDownloadSync fail {_1.m_bundleName}");
					}
				}
				if (flag)
				{
					if (assetBundle == null)
					{
						_1?.Invoke(null, null);
						UnregBundleLoadingCtx(_1);
						yield break;
					}
					_1.m_bundle = assetBundle;
					if (_1 != null)
					{
						BundleCacheItem arg = PushAssetBundleToCache(_1, assetBundle);
						_1(_1.m_bundle, arg);
					}
					UnregBundleLoadingCtx(_1);
					yield break;
				}
			}
			if (Time.realtimeSinceStartup > startWaitTime + 20f)
			{
				Debug.LogError($"LoadBundle Waiting LoadingCtx {_1.m_bundleName} time out! loadAync = {_1}");
				_1?.Invoke(null, null);
				UnregBundleLoadingCtx(_1);
				yield break;
			}
			yield return null;
		}
		_1?.Invoke(_1.m_bundle, GetAssetBundleFromCache(_1.m_bundleName));
		UnregBundleLoadingCtx(_1);
	}

	protected IEnumerator LoadBundleEx(BundleData.SingleBundleData _1, bool _1, Action<AssetBundle, BundleCacheItem> _1, bool _1 = true)
	{
		if (m_collectResourceLogOpen)
		{
			Debug.Log($"collection assetbundle path={_1.m_bundleName} size={_1.m_size}");
		}
		BundleCacheItem bundleCatchItem = GetAssetBundleFromCache(_1.m_bundleName);
		if (bundleCatchItem != null)
		{
			_1?.Invoke(bundleCatchItem.m_bundle, bundleCatchItem);
			yield break;
		}
		if (RegBundleLoadingCtx(_1.m_bundleName, out var bundleLoadingCtx))
		{
			IEnumerator waitItor = WaitForBundleLoadComplete(_1, bundleLoadingCtx, _1, _1);
			while (waitItor.MoveNext())
			{
				yield return null;
			}
			yield break;
		}
		List<BundleCacheItem> dependBundleCacheList = null;
		if (_1)
		{
			string[] allDependencies = m_assetBundleManifest.GetAllDependencies(_1.m_bundleName);
			if (allDependencies != null && allDependencies.Length != 0)
			{
				string[] array = allDependencies;
				foreach (string dependence in array)
				{
					AssetBundle dependBundle = null;
					BundleCacheItem dependCacheItem = null;
					IEnumerator waitItor = LoadBundleDependence(dependence, _1, (AssetBundle assetBundle, BundleCacheItem bundleCacheItem) =>
					{
						dependBundle = assetBundle;
						dependCacheItem = bundleCacheItem;
					});
					while (waitItor.MoveNext())
					{
						yield return null;
					}
					if (dependBundle == null)
					{
						Debug.LogError($"LoadBundle fail by load dependence fail {_1.m_bundleName} {_1.m_version}");
					}
					else if (dependCacheItem != null)
					{
						if (dependBundleCacheList == null)
						{
							dependBundleCacheList = new List<BundleCacheItem>();
						}
						if (FixLoading())
						{
							dependCacheItem.AddRefrence();
						}
						dependBundleCacheList.Add(dependCacheItem);
					}
					else
					{
						Debug.LogError($"AddBundleCacheItem fail by load dependence fail {_1.m_bundleName} deps: {dependence}");
					}
				}
			}
		}
		bool isNewTouchedBundle = AddBundle2TouchedBundleSet(_1.m_bundleName);
		AssetBundle loadedBundle = null;
		IEnumerator lbIter = LoadBundleFromWWWOrStreamingImpl(_1, _1, _1: true, (AssetBundle assetBundle) =>
		{
			loadedBundle = assetBundle;
		});
		while (lbIter.MoveNext())
		{
			yield return null;
		}
		if (loadedBundle == null)
		{
			bundleLoadingCtx.m_isEnd = true;
			_1?.Invoke(null, null);
			UnregBundleLoadingCtx(bundleLoadingCtx);
			yield break;
		}
		bundleLoadingCtx.m_isEnd = true;
		bundleLoadingCtx.m_bundle = loadedBundle;
		bundleCatchItem = PushAssetBundleToCache(_1, loadedBundle);
		if (_1)
		{
			bundleCatchItem.m_dependBundleCacheList = dependBundleCacheList;
			if (!FixLoading() && dependBundleCacheList != null)
			{
				foreach (BundleCacheItem item in dependBundleCacheList)
				{
					item.AddRefrence();
				}
			}
			bundleCatchItem.AddRefrence();
			bundleCatchItem.m_bRootLoad = true;
		}
		if (isNewTouchedBundle && _1.m_isResaveFileBundle)
		{
			yield return DealWithResaveFileInBundle(loadedBundle, m_bundleDataHelper);
		}
		UnregBundleLoadingCtx(bundleLoadingCtx);
		_1?.Invoke(loadedBundle, bundleCatchItem);
	}

	protected IEnumerator LoadBundleDependence(string _1, bool _1, Action<AssetBundle, BundleCacheItem> _1, bool _1 = false)
	{
		BundleData.SingleBundleData bundleDataByName = m_bundleDataHelper.GetBundleDataByName(_1);
		if (bundleDataByName == null)
		{
			if (!_1)
			{
				Debug.LogError($"LoadBundle fail {_1}");
			}
			else
			{
				Debug.Log($"LoadBundle fail {_1}");
			}
			_1(null, null);
		}
		else
		{
			IEnumerator iter = LoadBundleEx(bundleDataByName, _1, _1, _1: false);
			while (iter.MoveNext())
			{
				yield return null;
			}
		}
	}

	public List<string> GetBundleDatas(string _1)
	{
		BundleData.SingleBundleData bundleDataByName = m_bundleDataHelper.GetBundleDataByName(_1);
		if (bundleDataByName != null)
		{
			return bundleDataByName.m_assetList;
		}
		return new List<string>();
	}

	public void UnloadBundleByAsset(string _1, bool _1)
	{
		if (State == RMState.AssetBundleManifestLoadEnd && (!Application.isEditor || m_loadAssetFromBundleInEditor))
		{
			BundleData.SingleBundleData bundleDataByAssetPath = GetBundleDataByAssetPath(_1);
			if (bundleDataByAssetPath != null)
			{
				UnloadBundle(bundleDataByAssetPath.m_bundleName, _1, _1: true);
			}
		}
	}

	public void UnloadBundle(string _1, bool _1, bool _1)
	{
		if (!m_bundleCacheDict.ContainsKey(_1))
		{
			return;
		}
		mTempRemoveCacheBundleList.Clear();
		BundleCacheItem bundleCacheItem = m_bundleCacheDict.get_Item(_1);
		if (bundleCacheItem == null || bundleCacheItem.m_dontUnload || CheckResident(bundleCacheItem) || !bundleCacheItem.m_bRootLoad)
		{
			return;
		}
		if (bundleCacheItem.m_dependBundleCacheList != null)
		{
			foreach (BundleCacheItem dependBundleCache in bundleCacheItem.m_dependBundleCacheList)
			{
				if (CheckResident(dependBundleCache))
				{
					continue;
				}
				dependBundleCache.RemoveRefrence();
				if (dependBundleCache.RefCount == 0)
				{
					if (dependBundleCache.m_bundle != null)
					{
						dependBundleCache.m_bundle.Unload(unloadAllLoadedObjects: false);
					}
					mTempRemoveCacheBundleList.Add(dependBundleCache.m_bundleName);
				}
			}
		}
		bundleCacheItem.RemoveRefrence();
		bundleCacheItem.m_bRootLoad = false;
		if (bundleCacheItem.RefCount == 0 && bundleCacheItem.m_bundle != null)
		{
			bundleCacheItem.m_bundle.Unload(unloadAllLoadedObjects: false);
			mTempRemoveCacheBundleList.Add(_1);
		}
		foreach (string mTempRemoveCacheBundle in mTempRemoveCacheBundleList)
		{
			m_bundleCacheDict.Remove(mTempRemoveCacheBundle);
		}
	}

	public virtual string GetBundleNameByAssetPath(string _1)
	{
		return GetBundleDataByAssetPath(_1)?.m_bundleName;
	}

	public string PrintBundleCache()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (BundleCacheItem value in m_bundleCacheDict.Values)
		{
			stringBuilder.AppendFormat("Name: {0}    Type:{1}    Ref: {2}", value.m_bundleName, value.m_bundleData.m_bundleType, value.RefCount);
			stringBuilder.AppendLine();
		}
		return stringBuilder.ToString();
	}

	public void AddToLoadedBundle(string _1)
	{
	}

	public void ClearLoadedBundle()
	{
	}

	public string PrintLoadedBundle()
	{
		return "";
	}
}
