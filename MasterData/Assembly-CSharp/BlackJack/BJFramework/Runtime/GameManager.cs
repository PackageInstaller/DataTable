using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using BlackJack.BJFramework.Runtime.ConfigData;
using BlackJack.BJFramework.Runtime.Log;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.Tools;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU;
using BlackJack.Utils;
using ProjectU.BT;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

public abstract class GameManager : ITickable
{
	public enum GMState
	{
		None = 0,
		Inited = 1,
		ConfigDataLoading = 2,
		ConfigDataLoadEnd = 3,
		AudioManagerLoading = 4,
		AudioManagerLoadEnd = 5,
		InitGraphSetting = 6,
		InitGraphSettingEnd = 7,
		Ready = InitGraphSettingEnd
	}

	protected static int m_deviceMemory;

	protected static bool m_logEnable;

	private static GameManager m_instance;

	protected GMState m_state;

	protected TinyCorutineHelper m_corutineHelper = new TinyCorutineHelper();

	protected GameClientSetting m_gameClientSetting;

	protected LogManager m_logManager;

	protected TaskManager m_taskManager;

	protected ResourceManager m_resourceManager;

	protected ServerSettingManager m_serverSettingManager;

	protected IAudioManager m_audioManager;

	protected SceneManager m_sceneManager;

	protected UIManager m_uiManager;

	protected ClassLoader m_classLoader;

	protected ClientConfigDataLoaderBase m_configDataLoader;

	protected StringTableManagerBase m_stringTableManager;

	protected IPlayerContextNetworkClient m_networkClient;

	protected PlayerContextBase m_playerContext;

	protected string m_currLocalization;

	protected Dictionary<string, object> m_gameManagerParamDict = new Dictionary<string, object>();

	private const string LocalizationPrefKey = "Localization";

	public static GameManager Instance => m_instance;

	public GameClientSetting GameClientSetting => m_gameClientSetting;

	public static Func<ResourceManager> CreateResourceManagerHandler { get; set; }

	public IAudioManager AudioManager => m_audioManager;

	public ClientConfigDataLoaderBase ConfigDataLoader => m_configDataLoader;

	public StringTableManagerBase StringTableManager => m_stringTableManager;

	public IPlayerContextNetworkClient NetworkClient => m_networkClient;

	public PlayerContextBase PlayerContext => m_playerContext;

	public string LoginUserId { get; protected set; }

	public bool IsLoginUserSettingChanged { get; set; }

	public string CurrLocalization => m_currLocalization;

	protected GameManager()
	{
		m_state = GMState.None;
		m_playerContext = null;
	}

	public static T CreateAndInitGameManager<T>() where T : GameManager, new()
	{
		if (m_instance != null)
		{
			return m_instance as T;
		}
		m_instance = new T();
		if (!m_instance.Initlize())
		{
			UnityEngine.Debug.LogError("CreateAndInitGameManager fail");
			return null;
		}
		return (T)m_instance;
	}

	private Assembly OnAssemblyResolve(object _1, ResolveEventArgs _1)
	{
		Debug.LogWarning($"{_1} {_1.Name}");
		return null;
	}

	private void OnAssemblyLoad(object _1, AssemblyLoadEventArgs _1)
	{
		Debug.LogWarning($"{_1} {_1.LoadedAssembly}");
	}

	private void OnUnhandledException(object _1, UnhandledExceptionEventArgs _1)
	{
		Debug.LogError($"OnUnhandledException  {_1} {_1}");
	}

	public virtual bool Initlize()
	{
		UnityEngine.Debug.Log("GameManager.Initlize start");
		AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;
		AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoad;
		AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
		if (!InitlizeGameSetting())
		{
			UnityEngine.Debug.LogError("GameManager.Initlize fail");
			return false;
		}
		if (m_gameClientSetting.ResolutionSetting.ResetResolution4PreDesign)
		{
			float num = (float)m_gameClientSetting.SceneSetting.DesignScreenWidth * 1f / (float)m_gameClientSetting.SceneSetting.DesignScreenHeight;
			float num2 = (float)Screen.width * 1f / (float)Screen.height;
			if (num > num2)
			{
				int height = Mathf.FloorToInt((float)m_gameClientSetting.SceneSetting.DesignScreenWidth / num2);
				Screen.SetResolution(m_gameClientSetting.SceneSetting.DesignScreenWidth, height, IsFullScreen(), m_gameClientSetting.ResolutionSetting.RefreshRate);
			}
			else
			{
				Screen.SetResolution(Mathf.FloorToInt((float)m_gameClientSetting.SceneSetting.DesignScreenHeight * num2), m_gameClientSetting.SceneSetting.DesignScreenHeight, IsFullScreen(), m_gameClientSetting.ResolutionSetting.RefreshRate);
			}
		}
		Application.targetFrameRate = m_gameClientSetting.ResolutionSetting.RefreshRate;
		Screen.sleepTimeout = -1;
		Debug.m_mainThread = Thread.CurrentThread;
		m_logManager = LogManager.CreateLogManager();
		if (!m_logManager.Initlize(!m_gameClientSetting.DisableUnityEngineLog, _1: true, GetFileLogPath(), "Log"))
		{
			UnityEngine.Debug.LogError("GameManager.Initlize fail for m_logManager.Initlize");
			return false;
		}
		m_taskManager = TaskManager.CreateTaskManager();
		if (!m_taskManager.Initlize())
		{
			UnityEngine.Debug.LogError("GameManager.Initlize fail for m_taskManager.Initlize()");
			return false;
		}
		InitLocalizationInfo();
		if (CreateResourceManagerHandler != null)
		{
			m_resourceManager = CreateResourceManagerHandler();
		}
		else
		{
			m_resourceManager = ResourceManager.CreateResourceManager();
		}
		if (!m_resourceManager.Initlize(m_gameClientSetting.ResourcesSetting, m_currLocalization))
		{
			Debug.LogError("GameManager.Initlize fail for m_resourceManager.Initlize()");
			return false;
		}
		m_serverSettingManager = CreateServerSettingManager();
		m_audioManager = CreateAudioManager();
		if (!m_audioManager.Initlize())
		{
			Debug.LogError("GameManager.Initlize fail for m_audioManager.Initlize()");
			return false;
		}
		m_sceneManager = SceneManager.CreateSceneManager();
		if (!m_sceneManager.Initlize(m_gameClientSetting.SceneSetting.DesignScreenWidth, m_gameClientSetting.SceneSetting.DesignScreenHeight, m_gameClientSetting.SceneSetting.TrigerWidth2ShrinkScale, m_gameClientSetting.SceneSetting.TrigerHeight2ShrinkScale, m_gameClientSetting.SceneSetting.SceneLayerOffset, m_gameClientSetting.SceneSetting.EnableLayerReserve, m_gameClientSetting.SceneSetting.UseOrthographicForUILayer))
		{
			Debug.LogError("GameManager.Initlize fail for m_sceneManager.Initlize()");
			return false;
		}
		m_uiManager = UIManager.CreateUIManager();
		if (!m_uiManager.Initlize())
		{
			Debug.LogError("GameManager.Initlize fail for m_uiManager.Initlize()");
			return false;
		}
		m_classLoader = ClassLoader.CreateClassLoader();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			m_classLoader.AddAssembly(assembly);
		}
		foreach (string dynamicAssembly in m_gameClientSetting.DynamicAssemblySetting.DynamicAssemblyList)
		{
			m_classLoader.AddAssembly(Assembly.Load(dynamicAssembly));
		}
		m_state = GMState.Inited;
		return true;
	}

	protected bool IsFullScreen()
	{
		if (Application.platform == RuntimePlatform.WindowsPlayer)
		{
			return Screen.fullScreen;
		}
		return true;
	}

	public virtual void Uninitlize()
	{
		m_corutineHelper.CancelAll();
		m_uiManager.Uninitlize();
		m_sceneManager.Uninitlize();
		m_audioManager.Uninitlize();
		m_resourceManager.Uninitlize();
		m_taskManager.Uninitlize();
		m_logManager.Uninitlize();
		Singleton<Loader>.Instance._0024mg();
		Debug.m_mainThread = null;
		m_state = GMState.None;
	}

	public virtual void OnApplicationQuit()
	{
		Uninitlize();
		m_instance = null;
	}

	public void OnApplicationFocus(bool _1)
	{
		if (!_1 && m_logManager != null && m_logManager.FileLogger != null)
		{
			m_logManager.FileLogger.FlushLogToStream();
		}
	}

	protected virtual bool InitlizeGameSetting(string _1 = null)
	{
		Type systemTypeInstance = (string.IsNullOrEmpty(_1) ? typeof(GameClientSetting) : Type.GetType(_1));
		m_gameClientSetting = Resources.Load("GameClientSetting", systemTypeInstance) as GameClientSetting;
		if (m_gameClientSetting == null)
		{
			UnityEngine.Debug.LogError("InitlizeGameSetting fail");
			return false;
		}
		return true;
	}

	protected IAudioManager CreateAudioManager()
	{
		if (m_gameClientSetting.AudioSetting.EnableWwise)
		{
			return AudioManager4Wwise.CreateAudioManager();
		}
		if (m_gameClientSetting.AudioSetting.EnableCRI)
		{
			return AudioManager4CRI.CreateAudioManager();
		}
		return AudioManager4Unity.CreateAudioManager();
	}

	protected virtual ServerSettingManager CreateServerSettingManager()
	{
		return Singleton<ServerSettingManager>.Instance;
	}

	public virtual bool StartLoadConfigData(Action<bool> _1, out int _1)
	{
		_1 = 0;
		if (m_state != GMState.Inited || m_resourceManager.State != ResourceManager.RMState.AssetBundleManifestLoadEnd)
		{
			Debug.LogError("StartLoadConfigData in wrong state");
			return false;
		}
		m_state = GMState.ConfigDataLoading;
		m_configDataLoader = m_classLoader.CreateInstance(new TypeDNName(m_gameClientSetting.ConfigDataSetting.ConfigDataLoaderTypeDNName), true) as ClientConfigDataLoaderBase;
		if (m_configDataLoader == null)
		{
			Debug.LogError("StartLoadConfigData fail can not CreateInstance for m_configDataLoader");
			return false;
		}
		m_configDataLoader.ConfigDataAssetAllowNull = m_gameClientSetting.ConfigDataSetting.ConfigDataAssetAllowNullSetting;
		return m_configDataLoader.StartInitializeFromAsset((bool flag) =>
		{
			if (flag)
			{
				InitStringTableManager((bool flag2) =>
				{
					if (flag2)
					{
						bool hasExtensionProcess = false;
						hasExtensionProcess = OnLoadConfigDataEnd((bool flag3) =>
						{
							if (!hasExtensionProcess)
							{
								throw new ApplicationException("OnLoadConfigDataEnd !hasExtensionProcess but call OnEnd");
							}
							m_state = (flag3 ? GMState.ConfigDataLoadEnd : m_state);
							_1(flag3);
						});
						if (!hasExtensionProcess)
						{
							m_state = GMState.ConfigDataLoadEnd;
							_1(obj: true);
						}
					}
					else
					{
						_1(obj: false);
					}
				});
			}
			else
			{
				_1(obj: false);
			}
		}, out _1);
	}

	protected virtual bool OnLoadConfigDataEnd(Action<bool> _1)
	{
		return false;
	}

	protected virtual bool InitStringTableManager(Action<bool> _1)
	{
		m_stringTableManager = m_classLoader.CreateInstance(new TypeDNName(m_gameClientSetting.ConfigDataSetting.StringTableManagerTypeDNName), m_configDataLoader) as StringTableManagerBase;
		if (m_stringTableManager == null)
		{
			Debug.LogError("InitStringTableManager fail can not CreateInstance for m_stringTableManager");
			return false;
		}
		if (m_configDataLoader.InitLoadDataCount == 0)
		{
			_1(obj: true);
			return true;
		}
		m_stringTableManager.InitLocalization(m_gameClientSetting.StringTableSetting.LocalizationDefault);
		_1?.Invoke(obj: true);
		return true;
	}

	public T GetConfigData<T>() where T : ClientConfigDataLoaderBase
	{
		return m_configDataLoader as T;
	}

	public virtual bool StartAudioManager(Action<bool> _1)
	{
		if (m_state != GMState.ConfigDataLoadEnd || m_resourceManager.State != ResourceManager.RMState.AssetBundleManifestLoadEnd)
		{
			Debug.LogError("StartAudioManager in wrong state");
			return false;
		}
		m_state = GMState.AudioManagerLoading;
		m_corutineHelper.StartCorutine(m_audioManager.Start((bool flag) =>
		{
			if (!flag)
			{
				Debug.LogError("StartAudioManager m_audioManager.Start fail");
				_1(obj: false);
			}
			else
			{
				m_state = GMState.AudioManagerLoadEnd;
				_1(obj: true);
			}
		}, string.Empty, m_gameClientSetting.AudioSetting.CRIFilePrefix, GetAudioManagerInitConfigData()));
		return true;
	}

	public virtual bool InitGraphSetting(Action<bool> _1)
	{
		m_state = GMState.InitGraphSetting;
		m_corutineHelper.StartCorutine(StartInitGraphSetting((bool flag) =>
		{
			if (!flag)
			{
				Debug.LogError("GameManager InitGraphSetting.Start fail");
				_1(obj: false);
			}
			else
			{
				m_state = GMState.InitGraphSettingEnd;
				_1(obj: true);
			}
		}));
		return true;
	}

	public virtual IEnumerator StartInitGraphSetting(Action<bool> _1)
	{
		yield return null;
		_1(obj: true);
	}

	public virtual bool InitlizeBeforeGameAuthLogin(string _1)
	{
		if (m_state != GMState.InitGraphSettingEnd)
		{
			Debug.LogError("InitlizeBeforeGameServerLogin in wrong state");
			return false;
		}
		LoginUserId = _1;
		if (!InitPlayerContext())
		{
			Debug.LogError("InitPlayerContext fail");
			return false;
		}
		if (!InitGameNetworkClient())
		{
			Debug.LogError("InitGameNetworkClient fail");
			return false;
		}
		m_playerContext.InitWithNetworkClient(m_networkClient);
		return true;
	}

	public virtual bool InitGameNetworkClient()
	{
		throw new NotImplementedException();
	}

	public virtual bool InitPlayerContext()
	{
		throw new NotImplementedException();
	}

	public T GetPlayerContext<T>() where T : PlayerContextBase
	{
		return m_playerContext as T;
	}

	public T GetGameManagerParam<T>(string _1) where T : class
	{
		if (m_gameManagerParamDict.TryGetValue(_1, out var value))
		{
			return value as T;
		}
		return null;
	}

	public void SetGameManagerParam(string _1, object _1)
	{
		m_gameManagerParamDict.set_Item(_1, _1);
	}

	public virtual void Return2Login(bool _1)
	{
		m_uiManager.ReturnToLoginUI();
		Clear4Return2Login(_1);
	}

	public virtual void Clear4Return2Login(bool _1)
	{
		Debug.Log("GameManger::Clear4Return2Login Set playerCtx = null");
		m_playerContext = null;
		if (m_networkClient != null)
		{
			m_networkClient.Close();
			m_networkClient = null;
		}
	}

	public virtual void Clear4Relogin()
	{
	}

	public virtual void DeleteOverdueLogFile()
	{
		if (m_gameClientSetting == null)
		{
			Debug.LogError("DeleteOverdueLogFile::m_gameClientSetting == null");
			return;
		}
		float validLogFileTime = m_gameClientSetting.UpLoadSetting.ValidLogFileTime;
		if (validLogFileTime == 0f)
		{
			Debug.Log("DeleteOverdueLogFile::overdueTime == 0 All LogFile Valid");
			return;
		}
		try
		{
			DateTime dateTime = DateTime.Now.AddHours(0f - validLogFileTime);
			string fileLogPath = GetFileLogPath();
			Debug.Log($"DeleteOverdueLogFile::LogPath: {fileLogPath}");
			string[] files = Directory.GetFiles(fileLogPath, "Log*.txt");
			for (int i = 0; i < files.Length; i++)
			{
				FileInfo fileInfo = new FileInfo(files[i]);
				if (fileInfo.LastWriteTime < dateTime)
				{
					Debug.Log($"DeleteOverdueLogFile::LogFile: {fileInfo.Name}");
					File.Delete(fileInfo.FullName);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError($"方法:DeleteOverdueLogFile, 错误: {ex.Message}, 堆栈: {ex.StackTrace}");
		}
	}

	public virtual void DeleteAllLogFile()
	{
		if (m_gameClientSetting == null)
		{
			Debug.LogError("DeleteAllLogFile::m_gameClientSetting == null");
			return;
		}
		string fileLogPath = GetFileLogPath();
		Debug.Log($"DeleteAllLogFile::LogPath: {fileLogPath}");
		string[] files = Directory.GetFiles(fileLogPath, "Log*.txt");
		for (int i = 0; i < files.Length; i++)
		{
			FileInfo fileInfo = new FileInfo(files[i]);
			Debug.Log($"DeleteAllLogFile::LogFile: {fileInfo.Name}");
			try
			{
				File.Delete(fileInfo.FullName);
			}
			catch (Exception ex)
			{
				Debug.LogError($"方法:DeleteOverdueLogFile, 错误: {ex.Message}, 堆栈: {ex.StackTrace}");
			}
		}
	}

	public virtual void DeleteAllSessionTokenFile()
	{
		string persistentDataPath = Application.persistentDataPath;
		Debug.Log($"[DeleteAllSessionTokenFile] SessionToken Path: {persistentDataPath}");
		string[] files = Directory.GetFiles(persistentDataPath, "SessionToken*.txt");
		for (int i = 0; i < files.Length; i++)
		{
			FileInfo fileInfo = new FileInfo(files[i]);
			Debug.Log($"[DeleteAllSessionTokenFile] SessionToken File: {fileInfo.Name}");
			try
			{
				File.Delete(fileInfo.FullName);
			}
			catch (Exception ex)
			{
				Debug.LogError($"[DeleteAllSessionTokenFile], 错误: {ex.Message}, 堆栈: {ex.StackTrace}");
			}
		}
	}

	public virtual IEnumerator UploadClientLogFile(Action<bool> _1, string _1 = "")
	{
		if (m_gameClientSetting == null)
		{
			Debug.LogError("UploadClientLogFile::m_gameClientSetting == null");
			_1?.Invoke(obj: false);
			yield break;
		}
		string uploadUrl = GetClientLogUploadUrl();
		if (string.IsNullOrEmpty(uploadUrl))
		{
			Debug.LogError("UploadClientLogFile::uploadUrl == NullOrEmpty");
			_1?.Invoke(obj: false);
			yield break;
		}
		DateTime currTime = DateTime.Now;
		DateTime dateTime = DateTime.MinValue;
		if (m_gameClientSetting.UpLoadSetting.LimintHours != 0f)
		{
			dateTime = currTime.AddHours(0f - m_gameClientSetting.UpLoadSetting.LimintHours);
		}
		string logPath = GetFileLogPath();
		Debug.Log(string.Format("上传日志: 日志路径-{0}，上传路径-{1}，上传时间段-{2}小时内,\n 额外上传描述-{3}", logPath, uploadUrl, (m_gameClientSetting.UpLoadSetting.LimintHours == 0f) ? "所有" : m_gameClientSetting.UpLoadSetting.LimintHours.ToString(), string.IsNullOrEmpty(_1) ? "无" : _1));
		string tempFilePath = Path.Combine(logPath, "temp");
		if (File.Exists(tempFilePath))
		{
			File.Delete(tempFilePath);
		}
		List<FileInfo> list = new List<FileInfo>();
		string[] files = Directory.GetFiles(logPath, "Log*.txt");
		for (int i = 0; i < files.Length; i++)
		{
			FileInfo fileInfo = new FileInfo(files[i]);
			if (!(fileInfo.LastWriteTime < dateTime))
			{
				list.Add(fileInfo);
			}
		}
		list.Sort(FileInfoComparer);
		foreach (FileInfo item in list)
		{
			File.Copy(item.FullName, tempFilePath);
			bool result = false;
			yield return HttpUtil.UploadFileToHttp(tempFilePath, uploadUrl, GetUploadFileServerSaveName(item.Name), (bool flag) =>
			{
				result = flag;
			});
			File.Delete(tempFilePath);
			if (result)
			{
				try
				{
					File.Delete(item.FullName);
				}
				catch (Exception arg)
				{
					Debug.Log(string.Format("{0} : {1}", "GameManager.UploadClientLogFile", arg));
				}
			}
		}
		if (!string.IsNullOrEmpty(_1))
		{
			string text = string.Format("BugDesc{0}.txt", currTime.ToString("yyyy_MMdd_HHmm_ss"));
			string bugDescFilePath = Path.Combine(logPath, text);
			File.WriteAllText(bugDescFilePath, _1);
			bool result2;
			yield return HttpUtil.UploadFileToHttp(bugDescFilePath, uploadUrl, GetUploadFileServerSaveName(text), (bool flag) =>
			{
				result2 = flag;
			});
			File.Delete(bugDescFilePath);
		}
		_1?.Invoke(obj: true);
	}

	protected virtual int FileInfoComparer(FileInfo _1, FileInfo _1)
	{
		if (_1.FullName == _1.FullName)
		{
			return 0;
		}
		if (!(_1.LastWriteTime > _1.LastWriteTime))
		{
			return 1;
		}
		return -1;
	}

	protected virtual string GetClientLogUploadUrl()
	{
		return m_gameClientSetting.UpLoadSetting.UploadUrl;
	}

	protected virtual string GetFileLogPath()
	{
		string arg = (m_gameClientSetting.Log2Persistent ? Application.persistentDataPath : Application.temporaryCachePath);
		return $"{arg}/Log/";
	}

	protected virtual string GetUploadFileServerSaveName(string _1, bool _1 = false)
	{
		throw new NotImplementedException();
	}

	protected virtual Dictionary<string, string> GetAudioManagerInitConfigData()
	{
		return null;
	}

	public void StartCorutine(Func<IEnumerator> _1)
	{
		m_corutineHelper.StartCorutine(_1);
	}

	public void StartCorutine(IEnumerator _1)
	{
		m_corutineHelper.StartCorutine(_1);
	}

	public bool IsMemoryRich()
	{
		Debug.LogWarning($"IsMemoryRich SystemInfo.systemMemorySize = {SystemInfo.systemMemorySize}, GameClientSetting.MemorySetting.LowMemorySize = {GameClientSetting.MemorySetting.LowMemorySize} ");
		if (Application.platform == RuntimePlatform.Android && SystemInfo.systemMemorySize > GameClientSetting.MemorySetting.LowMemorySize + 1200)
		{
			return true;
		}
		if (SystemInfo.systemMemorySize > GameClientSetting.MemorySetting.LowMemorySize)
		{
			return true;
		}
		return false;
	}

	public void InitLocalizationInfo()
	{
		if (!GameClientSetting.StringTableSetting.ForceUseDefault && PlayerPrefs.HasKey("Localization"))
		{
			m_currLocalization = PlayerPrefs.GetString("Localization");
			return;
		}
		m_currLocalization = GameClientSetting.StringTableSetting.LocalizationDefault;
		PlayerPrefs.SetString("Localization", m_currLocalization);
		PlayerPrefs.Save();
	}

	public void SetLocalization(string _1, Action<bool> _1)
	{
		m_currLocalization = _1;
		PlayerPrefs.SetString("Localization", m_currLocalization);
		PlayerPrefs.Save();
		m_resourceManager.SetLocalization(_1, () =>
		{
			m_stringTableManager.SetLocalization(_1);
			Return2Login(_1: false);
		});
	}

	public virtual void Tick()
	{
		try
		{
			m_corutineHelper.Tick();
			Timer.Tick();
			FpsHelper.Tick();
			if (m_playerContext != null)
			{
				m_playerContext.Tick();
			}
			m_taskManager.Tick();
			m_resourceManager.Tick();
			m_audioManager.Tick();
			m_sceneManager.Tick();
			m_uiManager.Tick();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message + "\n" + ex.StackTrace);
			OnGameManagerException();
			throw;
		}
		finally
		{
			m_logManager.Tick();
		}
	}

	protected virtual void OnGameManagerException()
	{
	}

	public static int GetDeviceLimitMemory()
	{
		return 0;
	}

	public static void LogDeviceMemory(string _1)
	{
		if (m_logEnable)
		{
			int deviceLimitMemory = GetDeviceLimitMemory();
			Debug.Log($"[memory monitor]{_1} memory={deviceLimitMemory}, preMemory={m_deviceMemory}, diff={deviceLimitMemory - m_deviceMemory}");
			m_deviceMemory = deviceLimitMemory;
		}
	}
}
