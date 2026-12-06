using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using Framework.State;
using GameLogic;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.GameStates;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using Naninovel;
using UnityEngine;
using UnityEngine.Device;
using XLua;

public class VGMain : GameMain
{
	public class ServerControlInfo
	{
		public string[] pluginControl;

		public int[] systemControl;

		public int[] ingoreNetError;

		public string urlDeactivate;

		public string apiError;

		public string apiErrorRelogin;

		public int lowMemory;

		public int ssLevel = 4;

		private Dictionary<int, string> _dictApiError;

		private Dictionary<int, string> _dictApiErrorRelogin;

		public Dictionary<int, string> DictApiError
		{
			get
			{
				if (_dictApiError == null)
				{
					_dictApiError = new Dictionary<int, string>();
					if (!apiError.IsNullOrEmpty())
					{
						List<List<string>> list = apiError.ParseCommonMultiStrFromStr_noCache();
						for (int i = 0; i < list.Count; i++)
						{
							if (list.get_Item(i).Count == 2)
							{
								_dictApiError.Add(list.get_Item(i).get_Item(0).ToInt(), list.get_Item(i).get_Item(1));
							}
						}
					}
				}
				return _dictApiError;
			}
		}

		public Dictionary<int, string> DictApiErrorRelogin
		{
			get
			{
				if (_dictApiErrorRelogin == null)
				{
					_dictApiErrorRelogin = new Dictionary<int, string>();
					if (!apiErrorRelogin.IsNullOrEmpty())
					{
						List<List<string>> list = apiErrorRelogin.ParseCommonMultiStrFromStr_noCache();
						for (int i = 0; i < list.Count; i++)
						{
							if (list.get_Item(i).Count == 2)
							{
								_dictApiErrorRelogin.Add(list.get_Item(i).get_Item(0).ToInt(), list.get_Item(i).get_Item(1));
							}
						}
					}
				}
				return _dictApiErrorRelogin;
			}
		}
	}

	public class FromServerAccountInfo
	{
		public string FromServerPlatformUid;

		public string FromServerToken;

		public string[] FromServerChannelList;
	}

	public enum Mode
	{
		Game,
		Standalone_Arena,
		Dev_ActorPreview,
		Comic_Show_Temp,
		Notice_Setting
	}

	public static readonly string[] SEPARATOR = new string[5] { "、", "\r\n", "\r\n\r\n", "\n", "\r" };

	public static AccountInfo AccountInfoGlobal = new AccountInfo();

	public static FromServerAccountInfo FromServerAccountInfoGlobal = new FromServerAccountInfo();

	public static ServerControlInfo SCI = null;

	public string deviceName;

	public string deviceModel;

	public DeviceType deviceType;

	public string cpuName = "";

	public string gpuName = "";

	public string deviceUniqueIdentifier;

	public string os;

	public static readonly int lowMemSize = 4400;

	public int memSize = lowMemSize;

	public float battery;

	public bool bangs;

	public bool showCombatLog;

	public float abyssInFog = DCombatEffectManager._ENVIRONMENT_SWITCH_TIME_ABYSS_IN_FOG;

	public float abyssInWeather = DCombatEffectManager._ENVIRONMENT_SWITCH_TIME_ABYSS_IN_WEATHER;

	public float abyssOutDelay = DCombatEffectManager._ENVIRONMENT_SWITCH_TIME_ABYSS_OUT_DELAY;

	public float abyssOutFog = DCombatEffectManager._ENVIRONMENT_SWITCH_TIME_ABYSS_OUT_FOG;

	public float abyssOutWeather = DCombatEffectManager._ENVIRONMENT_SWITCH_TIME_ABYSS_OUT_WEATHER;

	[HideInInspector]
	[SerializeField]
	public float[] bounds = new float[2];

	[HideInInspector]
	[SerializeField]
	protected Mode _bootMode;

	[SerializeField]
	[HideInInspector]
	protected AssetPath _guiPrefabAsset;

	[SerializeField]
	[HideInInspector]
	protected AssetPath _blackWordsAsset;

	[SerializeField]
	[HideInInspector]
	protected AssetPath _fogProfileAsset;

	[SerializeField]
	[HideInInspector]
	protected AssetPath _gameVersionAsset;

	public Transform GameScenePrefab;

	private TextAsset _blackWords;

	private GameVersion _gameVersion;

	private EnvInfo.Type _envType;

	private GUIRoot _gui;

	private StringFilter _stringFilter;

	private float _lastLuaGCTime;

	private bool _inPurge;

	private Action _purgeFinish;

	private float _checkedTime;

	private int _checkedFrameCount;

	private int _fps;

	private DeviceOrientation _orientation;

	private string _cdn;

	private EnvInfo testEnvInfo;

	public bool MemoryLess4G
	{
		get
		{
			if (SCI != null && SCI.lowMemory > 0)
			{
				return memSize < SCI.lowMemory;
			}
			return memSize < lowMemSize;
		}
	}

	public EnvInfo.Type EnvType
	{
		set
		{
			_envType = value;
		}
	}

	public bool IsWifi => Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork;

	public Proto_CheckVersion CheckVersionProto { get; set; }

	public LUSI LocalSI { get; set; }

	public string IpFromDir { get; set; }

	public string IpOverride { get; set; }

	public string Ip
	{
		get
		{
			if (!string.IsNullOrEmpty(IpOverride))
			{
				return IpOverride;
			}
			return IpFromDir;
		}
	}

	public string UIDOverride { get; set; }

	public string PushToken { get; set; }

	public string ResVer { get; set; }

	public string ResUri { get; set; }

	public bool HasBangs { get; set; }

	public int Timezone { get; set; }

	public Mode BootMode => _bootMode;

	public bool InDevPlay => _bootMode == Mode.Dev_ActorPreview;

	public bool InComicShow => _bootMode == Mode.Comic_Show_Temp;

	public EnvInfo Env => testEnvInfo ?? Version.envInfos[(int)_envType];

	public bool IsTestEnv => testEnvInfo != null;

	public string CdnDomain
	{
		get
		{
			if (IsTestEnv)
			{
				string[] array = testEnvInfo.cdnDomain.Split("@");
				for (int i = 0; i < array.Length; i++)
				{
					if (!string.IsNullOrEmpty(array[i]))
					{
						return array[i];
					}
				}
			}
			if (!string.IsNullOrEmpty(_cdn))
			{
				return _cdn;
			}
			return Version.envInfos[(int)_envType].cdnDomain;
		}
	}

	public GameVersion Version => _gameVersion;

	public override Camera MainCamera => MonoSingleton<WorldSceneMgr>.Get()?.CurrentWorldActiveMainCamera;

	public override Camera LastCamera => MonoSingleton<WorldSceneMgr>.Get()?.CurrentWorldActiveLastCamera;

	public override Camera[] Cameras => MonoSingleton<WorldSceneMgr>.Get()?.CurrentWorldMainCameras;

	private void InitTestEnvInfo()
	{
		string path = Application.persistentDataPath + "/EnvInfo.json";
		if (File.Exists(path))
		{
			try
			{
				string json = File.ReadAllText(path);
				testEnvInfo = JsonUtility.FromJson<EnvInfo>(json);
			}
			catch (Exception message)
			{
				Debug.LogError(message);
			}
		}
	}

	public void Purge(bool unloadUnusedResources, Action finish, bool force = false)
	{
		if (finish != null)
		{
			_purgeFinish = (Action)Delegate.Combine(_purgeFinish, finish);
		}
		if (!_inPurge | force)
		{
			GameMain.RunTask(Task_ExecPurge(unloadUnusedResources));
		}
	}

	public void Init()
	{
		if (MonoSingleton<RenderMgr>.Valid())
		{
			MonoSingleton<RenderMgr>.Get().InitGraphic();
		}
		RefreshAssets();
		List<LUSI> list = Singleton<PlayerDataCacheManager>.Get().Load<LUSI>();
		LocalSI = ((list.Count == 0) ? new LUSI() : list.get_Item(0));
		Singleton<GameSettingManager>.Get().Init();
		Singleton<TipsManager>.Get().Reset();
		Singleton<GameLogic.GameModules.PlayerModule.LocalizationManager>.Get().Init();
		InitGUI();
		if (MonoSingleton<UIMgr>.Valid())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FirstHandle });
		}
		LogHandler.InitLogHandler();
		DCombatEffectManager._ENVIRONMENT_SWITCH_TIME_ABYSS_IN_FOG = abyssInFog;
		DCombatEffectManager._ENVIRONMENT_SWITCH_TIME_ABYSS_IN_WEATHER = abyssInWeather;
		DCombatEffectManager._ENVIRONMENT_SWITCH_TIME_ABYSS_OUT_DELAY = abyssOutDelay;
		DCombatEffectManager._ENVIRONMENT_SWITCH_TIME_ABYSS_OUT_FOG = abyssOutFog;
		DCombatEffectManager._ENVIRONMENT_SWITCH_TIME_ABYSS_OUT_WEATHER = abyssOutWeather;
		Singleton<DataHub>.Get().PreLoadAll();
	}

	public void LoadBootMgr()
	{
		Singleton<Framework.State.StateManager>.Get().ChangeState<BaseState>();
	}

	public void RefreshAssets()
	{
		_blackWords = _blackWordsAsset.Get<TextAsset>();
		_stringFilter = new StringFilter();
		if (_blackWords != null)
		{
			_stringFilter.SetBlackWords(_blackWords.text.Split(SEPARATOR, StringSplitOptions.RemoveEmptyEntries));
		}
		_gameVersion = _gameVersionAsset.Get<GameVersion>();
		Localization.LoadCSV(Singleton<AssetsManager>.Get().Load<TextAsset>("String/String").bytes);
		Localization.LoadCSV(Singleton<AssetsManager>.Get().Load<TextAsset>("String/String_csv").bytes, merge: true);
		Localization.LoadCSV(Singleton<AssetsManager>.Get().Load<TextAsset>("String/MessageString").bytes, merge: true);
		MonoSingleton<WwiseAudioMgr>.Get().LoadWwiseBankTxt();
		GlobalConfig.Init();
	}

	public void Run()
	{
		GameMain.RunTask(Task_FrameEnd());
	}

	public void InitGUI()
	{
		if (_guiPrefabAsset != null)
		{
			GameObject gameObject = _guiPrefabAsset.Get<GameObject>();
			if (gameObject != null)
			{
				_gui = UnityEngine.Object.Instantiate(gameObject).GetComponent<GUIRoot>();
				_gui.gameObject.name = gameObject.name;
			}
		}
	}

	public void DestroyGUI()
	{
		if (_gui != null)
		{
			UnityEngine.Object.Destroy(_gui.gameObject);
		}
	}

	public void Restart()
	{
		GameMain.StopTasks();
		GameMain.RunTask(MonoSingleton<VGMain>.Get().Task_RestartGame());
	}

	public void LoginAccountPc(Action<AccountInfo> successAction, Action<string> failAction)
	{
		MonoSingleton<ChannelSDKBridge>.Get().login(successAction, failAction);
	}

	public void LoginAccountSdk(Action<AccountInfo> successAction, Action<string> failAction, string channel)
	{
		if (channel == GLMisc.NAME_CHANNEL_GUEST)
		{
			MonoSingleton<ChannelSDKBridge>.Get().login(successAction, failAction);
		}
		else if (channel == GLMisc.NAME_CHANNEL_GOOGLE)
		{
			MonoSingleton<ChannelSDKBridge>.Get().loginGoogle(successAction, failAction);
		}
		else if (channel == GLMisc.NAME_CHANNEL_FACEBOOK)
		{
			MonoSingleton<ChannelSDKBridge>.Get().loginFB(successAction, failAction);
		}
		else
		{
			MonoSingleton<ChannelSDKBridge>.Get().login(successAction, failAction);
		}
	}

	public void DeleteAccount()
	{
		string url = Proto_deleteAccount_vr.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_deleteAccount_vr proto, string errorOrText) =>
		{
			if (proto.RESULT == 1)
			{
				Restart();
				SessionVarify.Reset();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public string CheckAndReplaceBlackWords(string source)
	{
		return _stringFilter.Filter(source, '*', "(\\[emo[0-9]*\\])+");
	}

	public bool HasBlackWords(string source)
	{
		return _stringFilter.HasSensitive(source);
	}

	public void DoTransition(bool enable, int quitType, string loadingContent, Action cb)
	{
		if (_gui != null)
		{
			if (enable)
			{
				MonoSingleton<UITransitionMgr>.Get().ShowFadeOut(0.6f, () =>
				{
					if (!string.IsNullOrEmpty(loadingContent))
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Loading });
						cb?.Invoke();
					}
					else
					{
						cb?.Invoke();
					}
				});
			}
			else
			{
				Purge(unloadUnusedResources: false, () =>
				{
					MonoSingleton<UITransitionMgr>.Get().ShowFadeIn(1.2f, null);
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Loading });
					cb?.Invoke();
				});
			}
		}
		else
		{
			cb?.Invoke();
		}
	}

	public void SetCdnFromServer(string cdn)
	{
		_cdn = cdn;
	}

	private void Awake()
	{
		UnityEngine.Debug.Log($"GAME TIME :: Game Start ==>{Time.realtimeSinceStartup} Lang:{CultureInfo.CurrentCulture.Name}");
		CultureInfo cultureInfo = (CultureInfo)CultureInfo.CurrentCulture.Clone();
		cultureInfo.NumberFormat = CultureInfo.InvariantCulture.NumberFormat;
		CultureInfo.CurrentCulture = cultureInfo;
		Screen.sleepTimeout = -1;
		Screen.autorotateToLandscapeLeft = false;
		Screen.autorotateToLandscapeRight = false;
		Screen.autorotateToPortrait = true;
		Screen.autorotateToPortraitUpsideDown = false;
		Screen.orientation = ScreenOrientation.Portrait;
		cpuName = UnityEngine.Device.SystemInfo.processorType;
		gpuName = UnityEngine.Device.SystemInfo.graphicsDeviceName;
		os = UnityEngine.Device.SystemInfo.operatingSystem;
		if (UnityEngine.Device.SystemInfo.systemMemorySize > 1000)
		{
			memSize = UnityEngine.Device.SystemInfo.systemMemorySize;
		}
		battery = UnityEngine.Device.SystemInfo.batteryLevel;
		_lastLuaGCTime = Time.realtimeSinceStartup;
		_checkedTime = Time.realtimeSinceStartup;
		_checkedFrameCount = Time.frameCount;
		_orientation = Input.deviceOrientation;
		InitTestEnvInfo();
		Singleton<LuaEnv>.Get().AddLoader(delegate(ref string filename)
		{
			return Encoding.UTF8.GetBytes(LuaScriptManager.GetLuaContent(filename, encry: false));
		});
		ChannelSDKBridge channelSDKBridge = gameObject.AddComponent<ChannelSDKBridge>();
		channelSDKBridge.exitConfirm = (string value) =>
		{
			GLMisc.QuitGame();
		};
		channelSDKBridge.exitCancel = (string value) =>
		{
		};
		if (_bootMode != Mode.Game && _bootMode != Mode.Comic_Show_Temp)
		{
			Singleton<Framework.State.StateManager>.Get().ChangeState<StandaloneState>();
			GameMain.RunTask(Task_FrameEnd());
		}
		else
		{
			Singleton<Framework.State.StateManager>.Get().ChangeState<PreloadState>();
		}
	}

	private void OnGUI()
	{
	}

	private void Update()
	{
		try
		{
			if (Time.realtimeSinceStartup - _checkedTime > 2f)
			{
				_fps = Mathf.RoundToInt((float)(Time.frameCount - _checkedFrameCount) / (Time.realtimeSinceStartup - _checkedTime));
				_checkedTime = Time.realtimeSinceStartup;
				_checkedFrameCount = Time.frameCount;
			}
			if (Time.realtimeSinceStartup - _lastLuaGCTime > 1f)
			{
				Singleton<LuaEnv>.Get().Tick();
				_lastLuaGCTime = Time.realtimeSinceStartup;
			}
			if (_orientation != Input.deviceOrientation)
			{
				_orientation = Input.deviceOrientation;
				Singleton<SignalManager>.Get().Find<Signal_Setting__OrientationChange>()?.Invoke(_orientation);
			}
			Singleton<Framework.State.StateManager>.Get().Update();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void OnApplicationPause(bool pauseState)
	{
		try
		{
			if (pauseState)
			{
				Singleton<AssetsManager>.Get().SaveInfo();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	private void OnApplicationQuit()
	{
		try
		{
			MonoSingleton<ChannelSDKBridge>.Get().onAppDestroy();
			Singleton<GameSettingManager>.Get().Term();
			Singleton<GameOnlineManager>.Get().Dispose();
			Singleton<GameSceneManager>.Get().Dispose();
			Singleton<Framework.State.StateManager>.Get().PopAllState();
			Singleton<Framework.State.StateManager>.Get().Dispose();
			SSReport.Logout();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	public void ClearGameScene()
	{
		Misc.ClearAllChildren(GameScenePrefab);
	}

	public GameObject GetGameScene()
	{
		if (GameScenePrefab.childCount > 0)
		{
			return GameScenePrefab.GetChild(0).gameObject;
		}
		return null;
	}

	private IEnumerator Task_ExecPurge(bool unloadUnusedResources)
	{
		_inPurge = true;
		if (unloadUnusedResources)
		{
			yield return Resources.UnloadUnusedAssets();
		}
		Singleton<AssetsManager>.Get().UnloadUnusedResBundles();
		if (_purgeFinish != null)
		{
			_purgeFinish();
			_purgeFinish = null;
		}
		_inPurge = false;
	}

	private IEnumerator Task_RestartGame()
	{
		if (Engine.Initialized)
		{
			Engine.Destroy();
		}
		LoginProcess.Reset();
		GameTimer.ClearAllNameTimer();
		if (MonoSingleton<ChannelSDKBridge>.Valid())
		{
			MonoSingleton<ChannelSDKBridge>.Get().OnRestartGame();
		}
		MonoSingleton<WwiseAudioMgr>.Get().StopBGM();
		MonoSingleton<WwiseAudioMgr>.Get().SetState("GameRate", "Normal");
		yield return new WaitForEndOfFrame();
		Singleton<GameSettingManager>.Get().Term();
		DestroyGUI();
		Singleton<Framework.State.StateManager>.Get().PopAllState();
		MonoSingleton<WorldSceneMgr>.Get().UnloadAllWorld();
		yield return new WaitForEndOfFrame();
		Singleton<GameOnlineManager>.Get().Reset();
		Singleton<PlayerDataCacheManager>.Get().Close();
		SingletonPool.DestroyAll(typeof(Singleton<SignalManager>), typeof(Singleton<LuaEnv>));
		Purge(unloadUnusedResources: true, null, force: true);
		if (_bootMode != Mode.Game && _bootMode != Mode.Comic_Show_Temp)
		{
			Singleton<Framework.State.StateManager>.Get().ChangeState<StandaloneState>();
			GameMain.RunTask(Task_FrameEnd());
		}
		else
		{
			Singleton<Framework.State.StateManager>.Get().ChangeState<PreloadState>();
		}
	}

	private IEnumerator Task_FrameEnd()
	{
		while (true)
		{
			yield return new WaitForEndOfFrame();
			if (MonoSingleton<RenderMgr>.Valid())
			{
				MonoSingleton<RenderMgr>.Get().FrameEnd();
			}
			if (!Input.GetKeyDown(KeyCode.Escape) || Singleton<TutorialManager>.Get().IsAnyShowing())
			{
				continue;
			}
			if (GLMisc.InCity())
			{
				if (!MonoSingleton<UIMgr>.Valid())
				{
					continue;
				}
				UIBase topOperableUI = MonoSingleton<UIMgr>.Get().GetTopOperableUI();
				if (topOperableUI != null)
				{
					if (topOperableUI.PrefabName == Name_UI.UI_Main)
					{
						MonoSingleton<ChannelSDKBridge>.Get().Quit();
					}
					else
					{
						topOperableUI.CB_BottomBack();
					}
				}
				else
				{
					MonoSingleton<ChannelSDKBridge>.Get().Quit();
				}
			}
			else if (MonoSingleton<UIMgr>.Valid() && MonoSingleton<DCombatFramePlayer>.Valid() && !MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_DungeonPause))
			{
				CommonUI.OpenPauseUI();
			}
		}
	}
}
