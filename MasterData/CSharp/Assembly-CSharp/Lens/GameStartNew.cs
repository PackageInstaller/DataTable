using System;
using System.Collections;
using System.IO;
using Azur;
using Azur.Core.MMap;
using Azur.Core.VM;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.EditorTool.StorySimulator;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Perf;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.UI.Events;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Managers.WorldScene.Streaming;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.PreDownload;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI;
using Microsoft.Win32;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace Lens;

public class GameStartNew : MonoBehaviour
{
	private GameConfig _config;

	public static GameStartNew Instance;

	private static InstantiateHandle _gameRootHandle;

	private static InstantiateHandle _gameUIRootHandle;

	private const string _gameRootPath = "Scene/Prefab/[Game Root].prefab";

	private const string _gameUIRootPath = "Scene/Prefab/[Game UI Root].prefab";

	private float _lastLostFocusTime;

	private int _focusEpoch;

	private bool _mgrsInited;

	private I18NManager m_I18NManager;

	private CDNManager m_cdnManger;

	private DeviceGradingManager m_deviceGradingManager;

	private DynamicAtlasManager m_dynamicAtlasManager;

	private UIPrefabManager m_UIPrefabManager;

	private TextureManager m_textureManager;

	private InvokeManager m_invokeManager;

	private CoroutineManager m_CoroutineManager;

	private AzurLogManager m_logManager;

	private AssetManager m_AssetMgr;

	private PrefabManager m_PrefabMgr;

	private TableMgr m_tableMgr;

	private SmartGC m_SmartGC;

	private LogicUpdateCtrl m_UpdateCtrl;

	private FrameRateManager m_FrameRateManager;

	private AchievementManager m_AchievementManager;

	private LuaManager m_luaManager;

	private NetManager m_netManager;

	private WorldSceneManager m_worldSceneManager;

	private WorldSceneSoundManager m_worldSceneSoundManager;

	private GlobalParamManager m_globalParamManager;

	private RealWeather m_realWeather;

	private WorldProxy m_worldProxy;

	private AzurEntry _gameplayEntry;

	private TimerMgr m_TimerMgr;

	private GameSettingManager m_gameSettingManager;

	private PreDownloadManager m_preDownloadManager;

	private ThermalManager m_ThermalManager;

	public static bool IsAppPaused { get; private set; }

	public static void Startup()
	{
		VirtualMachineAfterHotfix.Init();
		PoolManager.CreateInstance();
		_gameRootHandle = AzurAssets.InstantiateSync("Scene/Prefab/[Game Root].prefab");
		if (_gameRootHandle.Status == EOperationStatus.Succeed)
		{
			_gameRootHandle.Result.name = _gameRootHandle.Result.name.Replace("(Clone)", "");
			UnityEngine.Object.DontDestroyOnLoad(_gameRootHandle.Result);
		}
	}

	private void InitUIRoot()
	{
		GameObject gameObject = GameObject.Find("[UI Root]");
		if (gameObject != null)
		{
			_gameUIRootHandle = AzurAssets.InstantiateSync("Scene/Prefab/[Game UI Root].prefab", gameObject.transform);
			_gameUIRootHandle.Result.name = _gameUIRootHandle.Result.name.Replace("(Clone)", "");
			GameObject result = _gameUIRootHandle.Result;
			int num;
			for (num = 0; num < result.transform.childCount; num++)
			{
				result.transform.GetChild(num).SetParent(gameObject.transform);
				num--;
			}
			InputManager.InitializeVirtualCursor();
		}
		else
		{
			MJLog.LogError("can not find [UI Root]");
		}
	}

	private void SetBasicSetting()
	{
		GameObject gameObject = GameObject.Find("AzurShell");
		if (gameObject != null)
		{
			_config = gameObject.GetComponent<AzurShell>().config;
		}
		DeviceGradeHelper.LowMemoryModeFlag = (_config.options.forceLowMemoryMode ? DeviceGradeHelper.LowMemoryMode.ForceOn : DeviceGradeHelper.LowMemoryMode.Device);
		Screen.sleepTimeout = _config.sleepTimeout;
		Application.runInBackground = true;
		Input.imeCompositionMode = IMECompositionMode.Auto;
		HttpManager.SetTimeout(_config.httpTimeout);
		FrameworkEntry.Initialize(transform);
	}

	private void Start()
	{
		Instance = this;
		HandleBase.DestroyDelayTime = 3;
		SetBasicSetting();
		CrateBasicManagers();
		InitUIRoot();
	}

	protected virtual void OnDestroy()
	{
		_mgrsInited = false;
		_Il2cppFix();
		DisposeServices();
		if (Instance == this)
		{
			Instance = null;
		}
	}

	public void DisposGameStart()
	{
		DisposeServices();
	}

	protected virtual void OnDrawGizmos()
	{
	}

	protected virtual void OnApplicationQuit()
	{
		Singleton<AppMessageFeedManager>.Instance.HandleFocusNotification(hasFocus: false);
		AntiCheatManager.MarkAppQuitting();
		AntiCheatManager.Dispose();
		QuitRunLauncher();
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		WindowsIMEGuard.NotifyApplicationFocus(hasFocus);
		Singleton<AppMessageFeedManager>.Instance.HandleFocusNotification(hasFocus);
		_focusEpoch++;
		if (hasFocus)
		{
			if (Time.unscaledTime - _lastLostFocusTime > 5f)
			{
				if (WindowsIMEGuard.FocusLossOverlappedTextInput)
				{
					WindowsIMEGuard.FinishFocusTransition();
				}
				else
				{
					StartCoroutine(RefitAfterFocus(_focusEpoch));
				}
			}
			else
			{
				WindowsIMEGuard.FinishFocusTransition();
			}
		}
		else
		{
			_lastLostFocusTime = Time.unscaledTime;
		}
	}

	private void OnUpdate()
	{
		m_dynamicAtlasManager.Update();
		m_UIPrefabManager.Update();
	}

	private void OnLateUpdate()
	{
		if (_mgrsInited)
		{
			m_invokeManager?.LateUpdate();
		}
	}

	private void CrateBasicManagers()
	{
		m_UpdateCtrl = LogicUpdateCtrl.CreateInstance(transform);
		UpdateSourceManualUpdateBridge.Instance?.RegisterAllToLogicUpdateCtrl();
		MMapManager.Initialize();
		m_TimerMgr = TimerMgr.CreateInstance();
		m_I18NManager = Singleton<I18NManager>.GetInstance();
		m_cdnManger = Singleton<CDNManager>.GetInstance();
		m_deviceGradingManager = Singleton<DeviceGradingManager>.GetInstance();
		m_dynamicAtlasManager = Singleton<DynamicAtlasManager>.GetInstance();
		m_textureManager = Singleton<TextureManager>.GetInstance();
		m_invokeManager = InvokeManager.GetInstance();
		m_CoroutineManager = CoroutineManager.CreateInstance();
		m_AssetMgr = AssetManager.CreateInstance();
		m_PrefabMgr = PrefabManager.CreateInstance();
		m_tableMgr = Singleton<TableMgr>.GetInstance();
		m_SmartGC = SmartGC.CreateInstance();
		m_AchievementManager = Singleton<AchievementManager>.GetInstance();
		m_FrameRateManager = SingletonMono<FrameRateManager>.GetInstance("FrameRateManager");
		m_UIPrefabManager = Singleton<UIPrefabManager>.GetInstance();
		m_ThermalManager = SingletonMono<ThermalManager>.GetInstance("[ThermalManager]");
		CreateGameManagers();
		StartCoroutine(InitManagers());
	}

	private void CreateGameManagers()
	{
		m_luaManager = Singleton<LuaManager>.GetInstance();
		m_netManager = Singleton<NetManager>.GetInstance();
		m_worldSceneManager = Singleton<WorldSceneManager>.GetInstance();
		m_worldSceneManager.SetBillboardInstanceEnable(_config.billboardInstance);
		m_worldSceneSoundManager = Singleton<WorldSceneSoundManager>.GetInstance();
		m_globalParamManager = Singleton<GlobalParamManager>.GetInstance();
		m_realWeather = Singleton<RealWeather>.GetInstance();
		m_worldProxy = WorldProxy.GetInstance();
		m_gameSettingManager = Singleton<GameSettingManager>.GetInstance();
		m_preDownloadManager = Singleton<PreDownloadManager>.GetInstance();
	}

	protected virtual void DisposeServices()
	{
		try
		{
			if (AzurWorld.AOI != null)
			{
				AzurWorld.AOI.Destroy();
			}
			m_netManager?.Dispose();
			m_worldSceneManager?.Dispose();
			m_worldSceneSoundManager?.Dispose();
			m_FrameRateManager?.Dispose();
			m_AchievementManager?.Dispose();
			AntiCheatManager.Dispose();
			m_logManager?.Dispose();
			MMapManager.Dispose();
		}
		catch (Exception)
		{
		}
	}

	private IEnumerator InitManagers()
	{
		PoolManager.Instance.Init();
		CacheCollectionMgr.me.Init();
		yield return Yielder.endOfFrame;
		if (_config.entryType == EEntryType.Game)
		{
			m_cdnManger.Initialize();
		}
		yield return Yielder.endOfFrame;
		m_TimerMgr.Init();
		yield return Yielder.endOfFrame;
		m_I18NManager.Initialize();
		m_tableMgr.Initialize();
		m_tableMgr.LoadPreloadTable();
		m_AssetMgr.Initialize();
		m_dynamicAtlasManager.Initialize();
		m_textureManager.Initialize();
		m_UIPrefabManager.Initialize();
		m_CoroutineManager.Initialize(gameObject);
		m_FrameRateManager.Initialize();
		yield return Yielder.endOfFrame;
		yield return Yielder.endOfFrame;
		RegisterSRDebugger();
		RegisterIOSCrashReport();
		if (_config.options.forceLowMemoryMode)
		{
			RuntimePerf.instance.SimulateMemoryLevel(MemoryLevel.Low, notifyEventForce: true);
		}
		m_deviceGradingManager.Initialize();
		yield return Yielder.endOfFrame;
		yield return UIBinding.Register();
		UpdateSource.AddIndependentUpdate(OnUpdate, "GameStartBase.OnUpdate");
		UpdateSource.AddIndependentLateUpdate(OnLateUpdate, "GameStartBase.OnLateUpdate");
		m_logManager?.Ctor();
		m_netManager.Initialize(new NetManager.NetOptions
		{
			TcpSocketTimeout = _config.tcpSocketTimeout,
			EnableKcp = InfoManager.EnableKcp,
			EnableSsl = InfoManager.EnableTLS
		});
		yield return Yielder.endOfFrame;
		m_worldSceneManager.Initialize();
		yield return Yielder.endOfFrame;
		m_worldProxy.Ctor();
		yield return Yielder.endOfFrame;
		_gameplayEntry = new AzurEntry();
		_gameplayEntry.Init1();
		if (_config.options.aceEnabled)
		{
			AntiCheatManager.Initialize();
		}
		yield return Yielder.endOfFrame;
		_gameplayEntry.Init2();
		yield return Yielder.endOfFrame;
		_gameplayEntry.Init3();
		MMapManager.InitializeAfterOtherManager();
		yield return Yielder.endOfFrame;
		m_worldSceneSoundManager.Initialize();
		yield return Yielder.endOfFrame;
		StartGame();
	}

	private IEnumerator RefitAfterFocus(int focusEpoch)
	{
		float deadline = Time.realtimeSinceStartup + 1f;
		float emptySince = -1f;
		bool imeSettled = false;
		while (Time.realtimeSinceStartup < deadline)
		{
			yield return null;
			if (!Application.isFocused || focusEpoch != _focusEpoch)
			{
				yield break;
			}
			if (WindowsIMEGuard.IsComposing)
			{
				emptySince = -1f;
			}
			else if (emptySince < 0f)
			{
				emptySince = Time.realtimeSinceStartup;
			}
			else if (Time.realtimeSinceStartup - emptySince >= 0.15f)
			{
				imeSettled = true;
				break;
			}
		}
		if (!imeSettled || WindowsIMEGuard.ShouldBlockWindowMutation)
		{
			WindowsIMEGuard.FinishFocusTransition();
			yield break;
		}
		Screen.SetResolution(Screen.width, Screen.height, Screen.fullScreenMode);
		WindowsIMEGuard.FinishFocusTransition();
	}

	private void OnApplicationPause(bool pause)
	{
		IsAppPaused = pause;
		if (AzurWorld.TaskMgr != null)
		{
			AzurWorld.TaskMgr.NotifyApplicationPause(pause);
		}
		Singleton<TimeManager>.Instance.OnApplicationPaused(pause);
	}

	private void RegisterSRDebugger()
	{
	}

	public void StartGame()
	{
		Action startGameAction = null;
		switch (_config.entryType)
		{
		case EEntryType.Game:
			if (_config.options.sceneTestEnabled)
			{
				SceneList.LoadSceneList();
				return;
			}
			break;
		case EEntryType.BattleSimulate:
			startGameAction = () =>
			{
				if (AzurShell.s_UseEditorEntry)
				{
					int num = PlayerPrefsUtility.GetInt("大世界_场景白盒_设置场景ID_MapId", 0, forceNoEncrypt: true);
					if (num == 0)
					{
						num = 99997;
					}
					AzurWorld.proxyCenter.ToSimulate(num, ESimulateType.BattleSimulate);
				}
				else
				{
					AzurWorld.proxyCenter.ToSimulate(99997, ESimulateType.BattleSimulate);
				}
			};
			LaunchSimulator(ESimulateType.BattleSimulate);
			break;
		case EEntryType.StorySimulate:
			startGameAction = () =>
			{
				WorldAdapter.StartStorySimulate();
				StorySimulator.Instance.Init();
			};
			LaunchSimulator(ESimulateType.StorySimulate);
			break;
		case EEntryType.KiboDuelSimulate:
			startGameAction = () =>
			{
				AzurWorld.proxyCenter.ToSimulate(99997, ESimulateType.KiboDuelSimulate);
			};
			LaunchSimulator(ESimulateType.KiboDuelSimulate);
			break;
		}
		m_gameSettingManager.Initialize();
		m_preDownloadManager.Initialize();
		m_luaManager.Initialize(new LuaManager.MyOptions
		{
			initializedHandler = () =>
			{
				m_luaManager.Start(_config.GetLuaFile(), _config.openLuaDebug);
				if (startGameAction != null)
				{
					_gameplayEntry.StartGame(startGameAction);
				}
			}
		});
	}

	private void LaunchSimulator(ESimulateType simulateType)
	{
	}

	public void InitWhenEnterAzurWorld()
	{
		if (!_mgrsInited)
		{
			Singleton<AuxiliaryManager>.GetInstance().Initialize();
			m_tableMgr.LoadTable();
			_mgrsInited = true;
		}
	}

	internal void _Il2cppFix()
	{
		Type typeFromHandle = typeof(UpdatableInvokableCall<string, float, PlayMode>);
		Type typeFromHandle2 = typeof(UpdatableInvokableCall<string, float>);
		if (typeFromHandle.IsPrimitive && typeFromHandle2.IsPrimitive)
		{
			Debug.LogError("Il2cpp Fix");
		}
	}

	private void QuitRunLauncher()
	{
		string text = "LauncherAutoRun";
		string text2 = "LauncherInstallPath";
		string text3 = "SOFTWARE\\manjuu\\P3\\" + InfoManager.Channel;
		RegistryKey val = Registry.CurrentUser.OpenSubKey(text3, true);
		try
		{
			if (val != null && (int)val.GetValue(text) == 1)
			{
				string text4 = val.GetValue(text2) as string;
				if (!string.IsNullOrEmpty(text4) && File.Exists(text4))
				{
					Application.OpenURL(new Uri(text4).ToString());
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void RegisterIOSCrashReport()
	{
	}
}
