#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using AOT;
using CSnap.Core;
using CSnap.Util;
using CustomGamePlay;
using Cysharp.Threading.Tasks;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using com.csnap.framework.asset;

namespace CSnap.Performance;

[DisallowMultipleComponent]
public class QualityManager : MonoSingleton<QualityManager>
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct RegisterWorkerThreadJob : IJobParallelFor
	{
		public void Execute(int index)
		{
			int threadId = AndroidSysUtils.GetThreadId();
			GlobalDataStoreManager.ThreadInfoDataStore.RegisterThreadInfo(threadId, $"Job Worker Thread {threadId}");
		}
	}

	private delegate void UnityRenderingEvent(int eventId);

	public class FPSSampleInfo
	{
		internal int _samples;

		internal int _fps_0_5;

		internal int _fps_5_10;

		internal int _fps_10_15;

		internal int _fps_15_20;

		internal int _fps_20_25;

		internal int _fps_25_30;

		internal int _fps_30_45;

		internal int _fps_45_60;

		internal int _fps_60_plus;

		public int Samples => _samples;

		public float FPS_0_5 => (float)_fps_0_5 / (float)_samples;

		public float FPS_5_10 => (float)_fps_5_10 / (float)_samples;

		public float FPS_10_15 => (float)_fps_10_15 / (float)_samples;

		public float FPS_15_20 => (float)_fps_15_20 / (float)_samples;

		public float FPS_20_25 => (float)_fps_20_25 / (float)_samples;

		public float FPS_25_30 => (float)_fps_25_30 / (float)_samples;

		public float FPS_30_45 => (float)_fps_30_45 / (float)_samples;

		public float FPS_45_60 => (float)_fps_45_60 / (float)_samples;

		public float FPS_60_plus => (float)_fps_60_plus / (float)_samples;

		public void Reset()
		{
			_samples = 0;
			_fps_0_5 = 0;
			_fps_5_10 = 0;
			_fps_10_15 = 0;
			_fps_15_20 = 0;
			_fps_20_25 = 0;
			_fps_25_30 = 0;
			_fps_30_45 = 0;
			_fps_45_60 = 0;
			_fps_60_plus = 0;
		}

		public void Print()
		{
			Debug.Log($"FPS[0-5]: {FPS_0_5 * 100f}%");
			Debug.Log($"FPS[5-10]: {FPS_5_10 * 100f}%");
			Debug.Log($"FPS[10-15]: {FPS_10_15 * 100f}%");
			Debug.Log($"FPS[15-20]: {FPS_15_20 * 100f}%");
			Debug.Log($"FPS[20-25]: {FPS_20_25 * 100f}%");
			Debug.Log($"FPS[25-30]: {FPS_25_30 * 100f}%");
			Debug.Log($"FPS[30-45]: {FPS_30_45 * 100f}%");
			Debug.Log($"FPS[45-60]: {FPS_45_60 * 100f}%");
			Debug.Log($"FPS[60+]: {FPS_60_plus * 100f}%");
		}
	}

	public class PingSampleInfo
	{
		internal int _samples;

		internal int _ping_0_50;

		internal int _ping_50_100;

		internal int _ping_100_200;

		internal int _ping_200_300;

		internal int _ping_300_plus;

		public int Samples => _samples;

		public float Ping_0_50 => (float)_ping_0_50 / (float)_samples;

		public float Ping_50_100 => (float)_ping_50_100 / (float)_samples;

		public float Ping_100_200 => (float)_ping_100_200 / (float)_samples;

		public float Ping_200_300 => (float)_ping_200_300 / (float)_samples;

		public float Ping_300_plus => (float)_ping_300_plus / (float)_samples;

		public void Reset()
		{
			_samples = 0;
			_ping_0_50 = 0;
			_ping_50_100 = 0;
			_ping_100_200 = 0;
			_ping_200_300 = 0;
			_ping_300_plus = 0;
		}

		public void Print()
		{
			Debug.Log($"PING[0-50]: {Ping_0_50 * 100f}%");
			Debug.Log($"PING[50-100]: {Ping_50_100 * 100f}%");
			Debug.Log($"PING[100-200]: {Ping_100_200 * 100f}%");
			Debug.Log($"PING[200-300]: {Ping_200_300 * 100f}%");
			Debug.Log($"PING[300+]: {Ping_300_plus * 100f}%");
		}
	}

	private int[] _curPlayerAnimUpdateFrequencyLODs;

	private int[] _curMonsterAnimUpdateFrequencyLODs;

	public uint version = 3u;

	public DeviceLevelSettings[] allSettings;

	public TextAsset socPerformance;

	public TextAsset gpuPerformance;

	public TextAsset whiteList;

	public string uploadUrl = "http://localhost:5149/Home/CollectMissingSOC";

	private MagicaBoneClothFlags _enableMagicaBoneCloth;

	private World _world;

	private static readonly string ASSET_PATH = "Assets/GameRes/ConfigAsset/Performance/QualityManager.prefab";

	private readonly List<DevicePerformance> _deviceSOCPerformances = new List<DevicePerformance>(1024);

	private readonly Dictionary<string, DevicePerformance> _deviceSOCPerformanceMap = new Dictionary<string, DevicePerformance>(1024);

	private readonly List<DevicePerformance> _deviceGPUPerformances = new List<DevicePerformance>(512);

	private readonly List<WhiteListInfo> _whiteListInfos = new List<WhiteListInfo>(128);

	private WhiteListInfo _curWhiteListInfo;

	private QualityLevel _curQualityLevel = QualityLevel.Balance;

	private DeviceLevel _curDeviceLevel = DeviceLevel.Medium;

	private DeviceSubLevel _curDeviceSubLevel = DeviceSubLevel.Balance;

	private FPS_LEVEL _curLobbyFPSLevel;

	private int _fixedUpdateFrequency = -1;

	private readonly Dictionary<QualityLevel, (DeviceLevel, DeviceSubLevel)> QualityTable = new Dictionary<QualityLevel, (DeviceLevel, DeviceSubLevel)>();

	private readonly Dictionary<DeviceLevel, QualityLevel> DevToQuaTable = new Dictionary<DeviceLevel, QualityLevel>();

	private DeviceLevelSettings _curDeviceLevelSettings;

	public QualityLevelSettings _curQualityLevelSettings;

	private readonly DeviceInfo _deviceInfo = new DeviceInfo();

	private bool _isInBattle;

	private bool _isMatched;

	private bool _isQualityLevelChanged;

	private bool _isFPSChanged;

	private bool _isRecord;

	private int _totalFrames;

	private float _totalTime;

	private int _frames;

	private float _accumulator;

	private float _timeLeft;

	private const float UPDATE_INTERVAL = 1f;

	private float _curFPS;

	private float _minFPS;

	private float _maxFPS;

	private readonly FPSSampleInfo _fpsSamples = new FPSSampleInfo();

	private uint _curPing;

	private uint _minPing;

	private uint _maxPing;

	private readonly PingSampleInfo _pingSamples = new PingSampleInfo();

	private int _lastNativeHeight = -1;

	private int _lastNativeWidth = -1;

	private float _fixedNativeW2HRatio = -1f;

	private ResolutionLevel _currentResolutionLevel = ResolutionLevel.UNLIMIT;

	private int _targetWidth = -1;

	private int _targetHeight = -1;

	private bool _resolutionDirty;

	private int _cacheTimeSlice = -1;

	private int _cacheBufferSize = -1;

	public DeviceBanList deviceBanList;

	private static readonly string DeviceBanList_PATH = "Assets/GameRes/ConfigAsset/Performance/Settings/DeviceBanList.asset";

	public bool InBattle => _isInBattle;

	public QualityLevel CurQualityLevel => _curQualityLevel;

	public DeviceSubLevel CurDeviceSubLevel => _curDeviceSubLevel;

	public DeviceLevel CurDeviceLevel => _curDeviceLevel;

	public MagicaBoneClothFlags EnableMagicaBoneCloth
	{
		get
		{
			return _enableMagicaBoneCloth;
		}
		set
		{
			if (_enableMagicaBoneCloth != value)
			{
				_enableMagicaBoneCloth = value;
				Debug.Log($"[QualityManager] SetEnableMagicaBoneCloth {value}");
				OnMagicaBoneClothFlagsChanged?.Invoke(value);
			}
		}
	}

	public static bool HasInit => MonoSingleton<QualityManager>.m_HasInit;

	public float SocScore => PlayerPrefs.GetFloat("XGame_Score", -1f);

	public PerformancePathType PerformancePath => (PerformancePathType)PlayerPrefs.GetInt("XGame_Performance_Path", 0);

	public DeviceInfo DeviceInfo => _deviceInfo;

	public string SOCInfo => DeviceInfo.socInfo;

	public string GPUName => DeviceInfo.gpuName;

	public int CurFPS => (int)_curFPS;

	public int MinFPS => (int)_minFPS;

	public int MaxFPS => (int)_maxFPS;

	public float AvgFPS
	{
		get
		{
			if (!(_totalTime > 0f))
			{
				return 0f;
			}
			return (float)_totalFrames / _totalTime;
		}
	}

	public FPSSampleInfo FPSSamples => _fpsSamples;

	public uint CurPing => _curPing;

	public uint MinPing => _minPing;

	public uint MaxPing => _maxPing;

	public PingSampleInfo PingSamples => _pingSamples;

	public ResolutionLevel CurrentResolutionLevel
	{
		get
		{
			return _currentResolutionLevel;
		}
		set
		{
			if (_currentResolutionLevel != value)
			{
				_ = _currentResolutionLevel;
				_currentResolutionLevel = value;
				ApplyResolution();
			}
		}
	}

	public float FixedNativeW2HRatio
	{
		get
		{
			return _fixedNativeW2HRatio;
		}
		set
		{
			Debug.Log($"SetFixedNativeW2HRatio. oldValue: {_fixedNativeW2HRatio}, newValue: {value}.");
			_fixedNativeW2HRatio = value;
			ApplyResolution();
		}
	}

	public int ScreenHeight => GetScreenHeight(CurrentResolutionLevel);

	public int ScreenWidth => GetScreenWidth(CurrentResolutionLevel);

	public int NativeHeight => Display.main.systemHeight;

	public int NativeWidth => Display.main.systemWidth;

	public float CurVFXParticleCountFactor { get; private set; } = 1f;

	public int CurVfxParticleLimitCount { get; private set; } = -1;

	public int CurVfxParticleSystemLimitCount { get; private set; } = -1;

	public int CurVfxSpawnLimitCountInFrame { get; private set; } = -1;

	public VFXTeamVisibleFlags CurVFXTeamVisibleFlags { get; private set; } = VFXTeamVisibleFlags.All;

	public bool OnlySpawnImportantVFX { get; private set; }

	public event Action OnQualityLevelChanged;

	public event Action<MagicaBoneClothFlags> OnMagicaBoneClothFlagsChanged;

	public event Action<ResolutionLevel> OnResolutionChanged;

	internal void SetAnimUpdateFrequency(int[] playerAnimationUpdateFrequency, int[] monsterAnimationUpdateFrequency)
	{
		_curPlayerAnimUpdateFrequencyLODs = playerAnimationUpdateFrequency;
		_curMonsterAnimUpdateFrequencyLODs = monsterAnimationUpdateFrequency;
	}

	public int GetPlayerAnimUpdateFrequency(int lod, int defaultValue = 1)
	{
		if (_curPlayerAnimUpdateFrequencyLODs == null || _curPlayerAnimUpdateFrequencyLODs.Length == 0 || _curPlayerAnimUpdateFrequencyLODs.Length <= lod)
		{
			return defaultValue;
		}
		return _curPlayerAnimUpdateFrequencyLODs[lod];
	}

	public int GetMonsterAnimUpdateFrequency(int lod, int defaultValue = 1)
	{
		if (_curMonsterAnimUpdateFrequencyLODs == null || _curMonsterAnimUpdateFrequencyLODs.Length == 0 || _curMonsterAnimUpdateFrequencyLODs.Length <= lod)
		{
			return defaultValue;
		}
		return _curMonsterAnimUpdateFrequencyLODs[lod];
	}

	public void BeginMainThreadHighPerformance()
	{
		if (!GlobalDataStoreManager.ThreadInfoDataStore.TryGetThreadInfo("Main Thread", out var threadInfo))
		{
			QualityUtils.Log("[QualityManager] Cannot find Main Thread info.");
			return;
		}
		int threadId = threadInfo.ThreadId;
		if (threadId > 0)
		{
			int bigCoreCount = AndroidSysUtils.BigCoreCount;
			_ = AndroidSysUtils.MiddleCoreCount;
			QualityUtils.Log($"[QualityManager] Begin High Performance Mode. MainThreadId: {threadId}");
			if (bigCoreCount > 0)
			{
				AndroidSysUtils.SetCpuAffinity2BigCore(threadId);
				QualityUtils.Log($"[QualityManager] Bind to Big Core (Count: {bigCoreCount})");
			}
		}
	}

	public void EndMainThreadHighPerformance()
	{
		QualityUtils.Log("[QualityManager] End High Performance Mode. Restoring settings...");
		SetMainThreadCpuAffinity();
	}

	internal IEnumerator SetCpuAffinityWhenInit()
	{
		QualityUtils.Log("[SetCpuAffinity] Start");
		AndroidSysUtils.InitCpuInfo();
		CSnapLogInstance.Publish($"[QualityManager.SetCpuAffinity] BigCoreCount: {AndroidSysUtils.BigCoreCount}, MiddleCoreCount: {AndroidSysUtils.MiddleCoreCount}, LittleCoreCount: {AndroidSysUtils.LittleCoreCount}");
		int mainThreadId = AndroidSysUtils.GetThreadId();
		GlobalDataStoreManager.ThreadInfoDataStore.RegisterThreadInfo(mainThreadId, "Main Thread");
		RegisterAllJobThread();
		RegisterRenderThreadId();
		yield return new WaitForSeconds(0.5f);
		QualityUtils.Log($"[SetCpuAffinity] Main Thread Id is {mainThreadId}");
		SetMainThreadCpuAffinity();
		SetRenderThreadCpuAffinity();
		SetJobWorkerThreadCpuAffinity();
		yield return null;
	}

	public void SetCpuAffinityWhenInLobby()
	{
		SetMainThreadCpuAffinity();
		SetRenderThreadCpuAffinity();
		SetJobWorkerThreadCpuAffinity();
		SetLobbyThreadCpuAffinity();
	}

	public void SetCpuAffinityWhenInGame()
	{
		SetMainThreadCpuAffinity();
		SetRenderThreadCpuAffinity();
		SetJobWorkerThreadCpuAffinity();
		SetLobbyThreadCpuAffinity();
		SetInGameThreadCpuAffinity();
	}

	private void RegisterAllJobThread()
	{
		IJobParallelForExtensions.Schedule<RegisterWorkerThreadJob>(default, 10, 1).Complete();
	}

	[MonoPInvokeCallback(typeof(UnityRenderingEvent))]
	private static void OnRenderThreadIdCallback(int eventId)
	{
		int threadId = AndroidSysUtils.GetThreadId();
		GlobalDataStoreManager.ThreadInfoDataStore.RegisterThreadInfo(threadId, "Render Thread");
		QualityUtils.Log($"[OnRenderThreadIdCallback] Render Thread Id is {threadId}");
	}

	private void RegisterRenderThreadId()
	{
		CommandBuffer commandBuffer = new CommandBuffer();
		commandBuffer.IssuePluginEvent(Marshal.GetFunctionPointerForDelegate<UnityRenderingEvent>(OnRenderThreadIdCallback), 0);
		Graphics.ExecuteCommandBuffer(commandBuffer);
	}

	private void SetMainThreadCpuAffinity()
	{
		if (!GlobalDataStoreManager.ThreadInfoDataStore.TryGetThreadInfo("Main Thread", out var threadInfo))
		{
			return;
		}
		int threadId = threadInfo.ThreadId;
		if (threadId <= 0)
		{
			return;
		}
		if (_curWhiteListInfo != null)
		{
			if (_curWhiteListInfo.mainThreadCpuAffinity < 0)
			{
				return;
			}
			if (_curWhiteListInfo.mainThreadCpuAffinity > 0)
			{
				AndroidSysUtils.set_cpu_affinity(_curWhiteListInfo.mainThreadCpuAffinity, threadId);
				return;
			}
		}
		int bigCoreCount = AndroidSysUtils.BigCoreCount;
		if (AndroidSysUtils.MiddleCoreCount >= 3)
		{
			AndroidSysUtils.SetCpuAffinity2MiddleCore(threadId);
		}
		else if (bigCoreCount >= 3)
		{
			AndroidSysUtils.SetCpuAffinity2BigCore(threadId);
		}
		else
		{
			AndroidSysUtils.SetCpuAffinity2BigAndMiddleCore(threadId);
		}
	}

	private void SetRenderThreadCpuAffinity()
	{
		if (!GlobalDataStoreManager.ThreadInfoDataStore.TryGetThreadInfo("Render Thread", out var threadInfo))
		{
			return;
		}
		int threadId = threadInfo.ThreadId;
		if (threadId <= 0)
		{
			return;
		}
		if (_curWhiteListInfo != null)
		{
			if (_curWhiteListInfo.renderThreadCpuAffinity < 0)
			{
				return;
			}
			if (_curWhiteListInfo.renderThreadCpuAffinity > 0)
			{
				AndroidSysUtils.set_cpu_affinity(_curWhiteListInfo.renderThreadCpuAffinity, threadId);
				return;
			}
		}
		int bigCoreCount = AndroidSysUtils.BigCoreCount;
		if (AndroidSysUtils.MiddleCoreCount >= 3)
		{
			AndroidSysUtils.SetCpuAffinity2MiddleCore(threadId);
		}
		else if (bigCoreCount >= 3)
		{
			AndroidSysUtils.SetCpuAffinity2BigCore(threadId);
		}
		else
		{
			AndroidSysUtils.SetCpuAffinity2BigAndMiddleCore(threadId);
		}
	}

	private void SetJobWorkerThreadCpuAffinity()
	{
		int num = 0;
		if (_curWhiteListInfo != null)
		{
			num = _curWhiteListInfo.jobWorkerThreadCpuAffinity;
		}
		int bigCoreCount = AndroidSysUtils.BigCoreCount;
		int middleCoreCount = AndroidSysUtils.MiddleCoreCount;
		List<ThreadInfo> threadInfos = GlobalDataStoreManager.ThreadInfoDataStore.ThreadInfos;
		for (int i = 0; i < threadInfos.Count; i++)
		{
			ThreadInfo threadInfo = threadInfos.get_Item(i);
			if (!threadInfo.ThreadName.Contains("Job Worker Thread"))
			{
				continue;
			}
			int threadId = threadInfo.ThreadId;
			if (num >= 0)
			{
				if (num > 0)
				{
					AndroidSysUtils.set_cpu_affinity(num, threadId);
				}
				else if (middleCoreCount >= 3)
				{
					AndroidSysUtils.SetCpuAffinity2MiddleCore(threadId);
				}
				else if (bigCoreCount >= 3)
				{
					AndroidSysUtils.SetCpuAffinity2BigCore(threadId);
				}
				else if (bigCoreCount + middleCoreCount >= 3)
				{
					AndroidSysUtils.SetCpuAffinity2BigAndMiddleCore(threadId);
				}
				else
				{
					AndroidSysUtils.SetCpuAffinity2LittleCore(threadId);
				}
			}
		}
	}

	private void SetLobbyThreadCpuAffinity()
	{
		List<ThreadInfo> threadInfos = GlobalDataStoreManager.ThreadInfoDataStore.ThreadInfos;
		for (int i = 0; i < threadInfos.Count; i++)
		{
			ThreadInfo threadInfo = threadInfos.get_Item(i);
			if (threadInfo.ThreadName.Contains("ALogThread"))
			{
				AndroidSysUtils.SetCpuAffinity2LittleCoreSingle(threadInfo.ThreadId);
			}
			else if (threadInfo.ThreadName.Contains("NetClient"))
			{
				AndroidSysUtils.SetCpuAffinity2LittleCoreSingle(threadInfo.ThreadId);
			}
			else if (threadInfo.ThreadName.Contains("HeartBeat"))
			{
				AndroidSysUtils.SetCpuAffinity2LittleCoreSingle(threadInfo.ThreadId);
			}
			else if (threadInfo.ThreadName.Contains("TCP Send"))
			{
				AndroidSysUtils.SetCpuAffinity2LittleCoreSingle(threadInfo.ThreadId);
			}
			else if (threadInfo.ThreadName.Contains("TCP Recv"))
			{
				AndroidSysUtils.SetCpuAffinity2LittleCoreSingle(threadInfo.ThreadId);
			}
		}
	}

	public void SetInGameThreadCpuAffinity()
	{
		int num = 0;
		if (_curWhiteListInfo != null)
		{
			num = _curWhiteListInfo.inGameThreadCpuAffinity;
		}
		_ = AndroidSysUtils.BigCoreCount;
		_ = AndroidSysUtils.MiddleCoreCount;
		List<ThreadInfo> threadInfos = GlobalDataStoreManager.ThreadInfoDataStore.ThreadInfos;
		for (int i = 0; i < threadInfos.Count; i++)
		{
			ThreadInfo threadInfo = threadInfos.get_Item(i);
			if (threadInfo.ThreadName.Contains("ENet Service"))
			{
				int threadId = threadInfo.ThreadId;
				int num2 = num & 0xFF;
				if (num >= 0)
				{
					if (num2 > 0)
					{
						AndroidSysUtils.set_cpu_affinity(num2, threadId);
					}
					else
					{
						AndroidSysUtils.SetCpuAffinity2LittleCoreSingle(threadId);
					}
				}
			}
			else if (threadInfo.ThreadName.Contains("ECS Job"))
			{
				int threadId2 = threadInfo.ThreadId;
				int num3 = (num >> 8) & 0xFF;
				if (num >= 0)
				{
					if (num3 > 0)
					{
						AndroidSysUtils.set_cpu_affinity(num3, threadId2);
					}
					else
					{
						AndroidSysUtils.SetCpuAffinity2LittleCoreSingle(threadId2);
					}
				}
			}
			QualityUtils.Log($"[QualityManager][SetInGameThreadCpuAffinity] threadId: {threadInfo.ThreadId}, threadName:{threadInfo.ThreadName}, cpuAffinity:{AndroidSysUtils.get_cpu_affinity(threadInfo.ThreadId)}");
		}
	}

	public void SetInGame(bool value)
	{
		if (_isInBattle != value)
		{
			_isInBattle = value;
			_isQualityLevelChanged = true;
			_isFPSChanged = true;
			RefreshPathLodSetting();
		}
	}

	public static void StartUp()
	{
		Debug.Log("QualityManager StartUp   " + ASSET_PATH);
		IUserAsset userAsset = AssetBundleManager.LoadAssetSync(ASSET_PATH);
		if (userAsset != null)
		{
			UnityEngine.Object.Instantiate(userAsset.GetAssetObject<GameObject>());
		}
		else
		{
			Debug.LogError("Cannot find quality manager asset " + ASSET_PATH);
		}
	}

	public void SetWorld(World world)
	{
		QualityUtils.Log($"SetWorld {world != null}");
		_world = world;
	}

	public void SetQualityLevel(QualityLevel newLevel)
	{
		if (newLevel < QualityLevel.Max)
		{
			_curQualityLevel = newLevel;
			_isQualityLevelChanged = true;
			_isFPSChanged = true;
			if ((float)SystemInfo.systemMemorySize <= 3072f && _curQualityLevel > QualityLevel.Balance)
			{
				_curQualityLevel = QualityLevel.Balance;
			}
			if (QualityTable.TryGetValue(_curQualityLevel, out var value))
			{
				var (deviceLevel, deviceSubLevel) = value;
				SetDeviceLevel(deviceLevel);
				SetDeviceSubLevel(deviceSubLevel);
			}
			else
			{
				CSnapLogInstance.Error($"[QualityManager.SetQualityLevel]:{_curQualityLevel} Find null");
			}
			PlayerPrefs.SetInt(QualityConst.QualityLevelPlayerPrefKey, (int)_curQualityLevel);
			InitBattleFPSWhenFirstTime();
			RefreshPathLodSetting();
			CSnapLogInstance.Publish($"[QualityManager.SetQualityLevel]:{_curQualityLevel}");
		}
	}

	public void RefreshPathLodSetting()
	{
		if (!InBattle)
		{
			if (CurDeviceLevel >= DeviceLevel.PC)
			{
				GameExportDefine.CurrentQuality = QualityForDevice.High;
			}
			else
			{
				GameExportDefine.CurrentQuality = (QualityForDevice)CurDeviceLevel;
			}
			Log.Publish($"[GameEntry][Cfg]: QualityForDevice Init:{GameExportDefine.CurrentQuality}");
			PathMapper.SetCurrentLOD((GameExportDefine.CurrentQuality > QualityForDevice.Middle) ? PathLOD.Medium : PathLOD.Low);
		}
	}

	public void SetDeviceSubLevel(DeviceSubLevel newLevel)
	{
		if (newLevel < DeviceSubLevel.Max && _curDeviceSubLevel != newLevel)
		{
			_curDeviceSubLevel = newLevel;
			_isQualityLevelChanged = true;
			_isFPSChanged = true;
			CSnapLogInstance.Publish($"[QualityManager.SetDeviceSubLevel]:{newLevel}");
		}
	}

	public void SetDeviceLevel(DeviceLevel newLevel)
	{
		if (newLevel < DeviceLevel.Max && _curDeviceLevel != newLevel)
		{
			_curDeviceLevel = newLevel;
			_isQualityLevelChanged = true;
			_isFPSChanged = true;
			Log.Publish($"SetDeviceLevel:{newLevel}");
		}
	}

	public void SetPostProcessingEnable(bool enable)
	{
		UniversalAdditionalCameraData universalAdditionalCameraData = Camera.main?.GetComponent<UniversalAdditionalCameraData>();
		if (universalAdditionalCameraData != null)
		{
			universalAdditionalCameraData.renderPostProcessing = enable;
		}
	}

	public void SetAntialiasing(AntialiasingMode antialiasingMode)
	{
		UniversalAdditionalCameraData universalAdditionalCameraData = Camera.main.GetUniversalAdditionalCameraData();
		if (universalAdditionalCameraData.renderType == CameraRenderType.Base)
		{
			universalAdditionalCameraData.antialiasing = antialiasingMode;
		}
	}

	public void SetBattleFPS(FPS_LEVEL fpsLevel)
	{
		if (PlayerPrefs.GetInt(QualityConst.BattleFPSPlayerPrefKey, 0) != (int)fpsLevel)
		{
			PlayerPrefs.SetInt(QualityConst.BattleFPSPlayerPrefKey, (int)fpsLevel);
			_isFPSChanged = true;
			Log.Publish($"SetBattleFPS:{fpsLevel}");
		}
	}

	public void SetFPSDirty(int val)
	{
		SetBattleFPS((FPS_LEVEL)val);
		_isFPSChanged = true;
	}

	public void SetLobbyFPS(FPS_LEVEL fpsLevel)
	{
		if (_curLobbyFPSLevel != fpsLevel)
		{
			_curLobbyFPSLevel = fpsLevel;
			_isFPSChanged = true;
		}
	}

	public void SetFixedUpdateFrequency(int fixedUpdateFrequency)
	{
		if (_fixedUpdateFrequency != fixedUpdateFrequency)
		{
			_fixedUpdateFrequency = fixedUpdateFrequency;
			Time.fixedDeltaTime = 1f / (float)fixedUpdateFrequency;
		}
	}

	private FPS GetFPS(FPS_LEVEL fpsLevel)
	{
		return fpsLevel switch
		{
			FPS_LEVEL.Low => FPS._30, 
			FPS_LEVEL.Medium => FPS._45, 
			FPS_LEVEL.High => FPS._60, 
			_ => FPS._30, 
		};
	}

	protected override void Init()
	{
		int num = PlayerPrefs.GetInt("XGame_QualityVersion", 0);
		if (version != num)
		{
			PlayerPrefs.SetInt("XGame_QualityVersion", (int)version);
			PlayerPrefs.DeleteKey(QualityConst.QualityLevelPlayerPrefKey);
			PlayerPrefs.DeleteKey("XGame_Score");
			PlayerPrefs.DeleteKey("XGame_Performance_Path");
			PlayerPrefs.DeleteKey(QualityConst.BattleFPSPlayerPrefKey);
		}
		InitQualityTable();
		InitDeviceInfo();
		InitWhiteList();
		if (!InitQualityLevelWithCache())
		{
			CalcPerformance();
		}
		ForceUpdateQualityLevelSetting();
		StartCoroutine(SetCpuAffinityWhenInit());
		_isQualityLevelChanged = true;
		_isFPSChanged = true;
		CSnapLogInstance.Publish("QualityManager Init Success!");
	}

	protected override void Dispose()
	{
	}

	private void Update()
	{
		RecordFPSAndPing(Time.deltaTime);
		if (_isQualityLevelChanged)
		{
			_isQualityLevelChanged = false;
			ForceUpdateQualityLevelSetting();
		}
		if (_isFPSChanged)
		{
			_isFPSChanged = false;
			UpdateFPS();
		}
		CheckScreenNativeSizeChanged();
		CheckResolutionChanged();
	}

	private void ForceUpdateQualityLevelSetting()
	{
		if (allSettings != null)
		{
			int curDeviceLevel = (int)_curDeviceLevel;
			if (curDeviceLevel >= allSettings.Length)
			{
				QualityUtils.LogError($"curDeviceLevel >= allSettings.Length. curDeviceLevel:{curDeviceLevel}, allSettings.Length:{allSettings.Length}");
				return;
			}
			_curDeviceLevelSettings = allSettings[curDeviceLevel];
			_curQualityLevelSettings = _curDeviceLevelSettings.ApplySettings(_curDeviceSubLevel, InBattle);
			Debug.Log("DeviceLevelSettings ForceUpdateQualityLevelSetting   " + _curDeviceLevelSettings.name);
			OnQualityLevelChanged?.Invoke();
			CSnapLogInstance.Publish($"QualityManager DeviceLevelSetting:{_curDeviceLevelSettings.displayName} DeviceLevel:{CurDeviceLevel}, QualityLevel:{CurDeviceSubLevel}");
		}
	}

	private void InitQualityTable()
	{
		QualityTable.Add(QualityLevel.Low, (DeviceLevel.Garbage, DeviceSubLevel.Smooth));
		QualityTable.Add(QualityLevel.Smooth, (DeviceLevel.Low, DeviceSubLevel.Balance));
		QualityTable.Add(QualityLevel.Balance, (DeviceLevel.Medium, DeviceSubLevel.Balance));
		QualityTable.Add(QualityLevel.High, (DeviceLevel.High, DeviceSubLevel.Balance));
		QualityTable.Add(QualityLevel.Ultimate, (DeviceLevel.High, DeviceSubLevel.Ultimate));
		QualityTable.Add(QualityLevel.PC, (DeviceLevel.PC, DeviceSubLevel.Ultimate));
		DevToQuaTable.Add(DeviceLevel.PC, QualityLevel.PC);
		DevToQuaTable.Add(DeviceLevel.High, QualityLevel.High);
		DevToQuaTable.Add(DeviceLevel.Medium, QualityLevel.Balance);
		DevToQuaTable.Add(DeviceLevel.Low, QualityLevel.Smooth);
		DevToQuaTable.Add(DeviceLevel.Garbage, QualityLevel.Low);
	}

	private void InitDeviceInfo()
	{
		_deviceInfo.modelInfo = SystemInfo.deviceModel;
		_deviceInfo.gpuName = SystemInfo.graphicsDeviceName;
		_deviceInfo.ram = SystemInfo.systemMemorySize;
		_deviceInfo.graphicDeviceType = SystemInfo.graphicsDeviceType.ToString();
		_deviceInfo.graphicDeviceVendor = SystemInfo.graphicsDeviceVendor;
		_deviceInfo.graphicDeviceVersion = SystemInfo.graphicsDeviceVersion;
		_deviceInfo.renderTexturesNum = SystemInfo.supportedRenderTargetCount;
		_deviceInfo.isSupportComputeShader = SystemInfo.supportsComputeShaders;
		_deviceInfo.isSupportInstancing = SystemInfo.supportsInstancing;
		_deviceInfo.isSupportASTC = QualityUtils.CanUnityUseASTC();
		_deviceInfo.canUseETC2 = QualityUtils.CanUnityUseETC2();
		_deviceInfo.isSupportHSR = SystemInfo.hasHiddenSurfaceRemovalOnGPU;
		_deviceInfo.deviceUniqueIdentifier = SystemInfo.deviceUniqueIdentifier;
		_deviceInfo.graphicMemorySize = SystemInfo.graphicsMemorySize;
		_deviceInfo.isSupportsSetConstantBuffer = SystemInfo.supportsSetConstantBuffer;
		_deviceInfo.isSupportsMipStreaming = SystemInfo.supportsMipStreaming;
		_deviceInfo.processorType = SystemInfo.processorType;
		_deviceInfo.processorFrequency = SystemInfo.processorFrequency;
		_deviceInfo.graphicsShaderLevel = SystemInfo.graphicsShaderLevel;
		_deviceInfo.isSupportCopyTextureType = SystemInfo.copyTextureSupport.ToString();
		InitDeviceSOCInfo();
		_deviceInfo.socDesc = new SOCDesc(_deviceInfo.socInfo, _deviceInfo.gpuName);
		CSnapLogInstance.Publish($"[QualityManager.InitDeviceInfo] modelInfo: [{_deviceInfo.modelInfo}], ram: [{_deviceInfo.ram}]\n" + "gpu: [" + _deviceInfo.gpuName + "] [" + _deviceInfo.gpuName.ToLowerInvariant() + "] [" + _deviceInfo.gpuName.ToLower() + "]\nsocInfo: [" + _deviceInfo.socInfo + "]\n" + $"socDesc: [{_deviceInfo.socDesc.socLowerName}] [{_deviceInfo.socDesc.socBrand}] [{_deviceInfo.socDesc.gpuLowerName}] [{_deviceInfo.socDesc.gpuBrand}]");
	}

	private void InitDeviceSOCInfo()
	{
		try
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build");
			_deviceInfo.socInfo = androidJavaClass.GetStatic<string>("HARDWARE");
		}
		catch (Exception message)
		{
			QualityUtils.LogError(message);
		}
		_deviceInfo.isEmulator = QualityUtils.IsRunningOnEmulator();
		_deviceInfo.emulatorPath = QualityUtils.emulatorPath;
		_deviceInfo.socInfo = _deviceInfo.socInfo.Trim();
	}

	private void CalcPerformance()
	{
		_isMatched = false;
		if (_deviceInfo.isEmulator)
		{
			SetEmulatorDefaultPerformance();
		}
		if (!_isMatched)
		{
			LookupPerformanceByWhiteList();
		}
		if (!_isMatched && !string.IsNullOrEmpty(_deviceInfo.socInfo) && InitDeviceSOCPerformance())
		{
			LookupPerformanceBySoc();
		}
		if (!_isMatched && !string.IsNullOrEmpty(_deviceInfo.gpuName) && InitDeviceGPUPerformance())
		{
			LookupPerformanceByGPU();
		}
		if (!_isMatched)
		{
			QualityUtils.LogError("CSnap.Performance could not set performance for this device ,GPUName is " + _deviceInfo.gpuName + ",cput info is " + _deviceInfo.socInfo);
			UploadMissingSOCInfoAsync().Forget();
		}
		UpdateQualityLevel();
	}

	private void UpdateFPS()
	{
		FPS_LEVEL fPS_LEVEL;
		if (InBattle)
		{
			fPS_LEVEL = (PlayerPrefs.HasKey(QualityConst.BattleFPSPlayerPrefKey) ? ((FPS_LEVEL)PlayerPrefs.GetInt(QualityConst.BattleFPSPlayerPrefKey, 0)) : GetDefaultBattleFPS());
		}
		else
		{
			fPS_LEVEL = _curLobbyFPSLevel;
		}
		int num = (Application.targetFrameRate = (int)GetFPS(fPS_LEVEL));
		QualityUtils.Log($"更新FPS => {fPS_LEVEL}({num}帧/秒) 是否战斗中:{InBattle}");
	}

	private void SetPerformance(DevicePerformance devicePerformance, PerformancePathType performancePath)
	{
		_isMatched = true;
		PlayerPrefs.SetFloat("XGame_Score", devicePerformance.normalScore);
		PlayerPrefs.SetInt("XGame_Performance_Path", (int)performancePath);
		PlayerPrefs.SetString("XGame_Performance_Path_Name", devicePerformance.name);
		Log.Publish($"SetPerformance, socScore:{devicePerformance.normalScore}, performancePath:{PerformancePath}, performancePathName:{devicePerformance.name}");
	}

	private void SetEditorDefaultPerformance()
	{
		_isMatched = true;
		PlayerPrefs.SetFloat("XGame_Score", 1.5f);
		PlayerPrefs.SetInt("XGame_Performance_Path", -1);
		PlayerPrefs.SetString("XGame_Performance_Path_Name", string.Empty);
		QualityUtils.Log("SetEditorDefaultPerformance");
	}

	private void SetEmulatorDefaultPerformance()
	{
		_isMatched = true;
		PlayerPrefs.SetFloat("XGame_Score", 1.5f);
		PlayerPrefs.SetInt("XGame_Performance_Path", 4);
		PlayerPrefs.SetString("XGame_Performance_Path_Name", string.Empty);
		QualityUtils.Log("SetEmulatorDefaultPerformance");
	}

	private void LookupPerformanceBySoc()
	{
		if (_isMatched)
		{
			return;
		}
		if (_deviceSOCPerformanceMap.TryGetValue(_deviceInfo.socDesc.socLowerName, out var value))
		{
			SetPerformance(value, PerformancePathType.SOC);
			return;
		}
		for (int i = 0; i < _deviceSOCPerformances.Count; i++)
		{
			DevicePerformance devicePerformance = _deviceSOCPerformances.get_Item(i);
			if (string.IsNullOrEmpty(devicePerformance.name) && devicePerformance.name != "Unknown")
			{
				continue;
			}
			if (_deviceInfo.socDesc.socBrand == SOCBrand.SUMSUNG)
			{
				string text = devicePerformance.name.ToLowerInvariant();
				if (text.Contains("exynos") || text.Contains("universal"))
				{
					int prefixEndIndexExynos = SOCUtils.GetPrefixEndIndexExynos(_deviceInfo.socDesc.socLowerName);
					int sOCVersion = SOCUtils.GetSOCVersion(_deviceInfo.socInfo, isQualcomm: false, prefixEndIndexExynos);
					int sOCVersion2 = SOCUtils.GetSOCVersion(devicePerformance.name, isQualcomm: false, 0);
					if (sOCVersion == sOCVersion2)
					{
						SetPerformance(devicePerformance, PerformancePathType.SOC);
						break;
					}
				}
			}
			else if (_deviceInfo.socDesc.socBrand == SOCBrand.QUALCOMM)
			{
				if (!devicePerformance.name.StartsWith("Qualcomm"))
				{
					continue;
				}
				int prefixEndIndexQualcomm = SOCUtils.GetPrefixEndIndexQualcomm(_deviceInfo.socDesc.socLowerName);
				int sOCVersion3 = SOCUtils.GetSOCVersion(devicePerformance.name, isQualcomm: true, 0);
				int sOCVersion4 = SOCUtils.GetSOCVersion(_deviceInfo.socInfo, isQualcomm: true, prefixEndIndexQualcomm);
				if (sOCVersion3 == int.MinValue && sOCVersion4 == int.MinValue)
				{
					string value2 = devicePerformance.name.Replace("Qualcomm", "").Trim().ToLowerInvariant();
					if (_deviceInfo.socDesc.socLowerName.Contains(value2))
					{
						SetPerformance(devicePerformance, PerformancePathType.SOC);
						break;
					}
				}
				else if (sOCVersion3 == sOCVersion4)
				{
					SetPerformance(devicePerformance, PerformancePathType.SOC);
					break;
				}
			}
			else if (_deviceInfo.socDesc.socBrand == SOCBrand.UNISOC)
			{
				if (devicePerformance.name.StartsWith("Unisoc"))
				{
					int sOCVersion5 = SOCUtils.GetSOCVersion(devicePerformance.name, isQualcomm: false, 0);
					int sOCVersion6 = SOCUtils.GetSOCVersion(_deviceInfo.socInfo, isQualcomm: false, 0);
					if (sOCVersion5 == sOCVersion6)
					{
						SetPerformance(devicePerformance, PerformancePathType.SOC);
						break;
					}
				}
			}
			else if (_deviceInfo.socDesc.socBrand == SOCBrand.MTK)
			{
				if (devicePerformance.name.ToLowerInvariant().Contains("mt"))
				{
					int prefixEndIndexMTK = SOCUtils.GetPrefixEndIndexMTK(_deviceInfo.socDesc.socLowerName);
					int sOCVersion7 = SOCUtils.GetSOCVersion(_deviceInfo.socInfo, isQualcomm: false, prefixEndIndexMTK);
					int sOCVersion8 = SOCUtils.GetSOCVersion(devicePerformance.name, isQualcomm: false, 0);
					if (sOCVersion7 == sOCVersion8)
					{
						SetPerformance(devicePerformance, PerformancePathType.SOC);
						break;
					}
				}
			}
			else
			{
				string value3 = devicePerformance.name.ToLowerInvariant();
				if (_deviceInfo.socDesc.socLowerName.Contains(value3))
				{
					SetPerformance(devicePerformance, PerformancePathType.SOC);
					break;
				}
			}
		}
	}

	private void LookupPerformanceByGPU()
	{
		if (_isMatched)
		{
			return;
		}
		string text = _deviceInfo.gpuName.ToLowerInvariant();
		GPUBrand gPUBrand = SOCUtils.GetGPUBrand(text);
		string series = string.Empty;
		int num = -1;
		int multiProcessor = -1;
		bool flag = false;
		switch (gPUBrand)
		{
		case GPUBrand.ADRENO:
		case GPUBrand.MALEOON:
		case GPUBrand.XCLIPSE:
			flag = SOCUtils.GetGPUVersionNormal(text, out num);
			break;
		case GPUBrand.POWER_VR:
			flag = SOCUtils.GetGPUVersionOfPowerVR(text, out series, out num);
			break;
		case GPUBrand.MALI:
			flag = SOCUtils.GetGPUVersionOfMali(text, out series, out num, out multiProcessor);
			break;
		}
		int num2 = int.MaxValue;
		int num3 = int.MaxValue;
		DevicePerformance devicePerformance = null;
		for (int i = 0; i < _deviceGPUPerformances.Count; i++)
		{
			DevicePerformance devicePerformance2 = _deviceGPUPerformances.get_Item(i);
			string text2 = devicePerformance2.name.ToLowerInvariant();
			if (SOCUtils.GetGPUBrand(text2) != gPUBrand)
			{
				continue;
			}
			if (flag)
			{
				switch (gPUBrand)
				{
				case GPUBrand.ADRENO:
				case GPUBrand.MALEOON:
				case GPUBrand.XCLIPSE:
				{
					if (SOCUtils.GetGPUVersionNormal(text2, out var num9))
					{
						if (num == num9)
						{
							SetPerformance(devicePerformance2, PerformancePathType.GPU);
							return;
						}
						int num10 = Math.Abs(num9 - num);
						if (num10 < num2)
						{
							num2 = num10;
							devicePerformance = devicePerformance2;
						}
					}
					break;
				}
				case GPUBrand.POWER_VR:
				{
					if (SOCUtils.GetGPUVersionOfPowerVR(text2, out var series3, out var num7) && series == series3)
					{
						if (num == num7)
						{
							SetPerformance(devicePerformance2, PerformancePathType.GPU);
							return;
						}
						int num8 = Math.Abs(num7 - num);
						if (num8 < num2)
						{
							num2 = num8;
							devicePerformance = devicePerformance2;
						}
					}
					break;
				}
				case GPUBrand.MALI:
				{
					if (!SOCUtils.GetGPUVersionOfMali(text2, out var series2, out var num4, out var multiProcessor2) || !(series == series2))
					{
						break;
					}
					if (num == num4 && multiProcessor == multiProcessor2)
					{
						SetPerformance(devicePerformance2, PerformancePathType.GPU);
						return;
					}
					int num5 = Math.Abs(num4 - num);
					if (num5 <= num2)
					{
						num2 = num5;
						int num6 = Math.Abs(multiProcessor2 - multiProcessor);
						if (num6 < num3)
						{
							num3 = num6;
							devicePerformance = devicePerformance2;
						}
					}
					break;
				}
				}
			}
			else if (text2 == text)
			{
				SetPerformance(devicePerformance2, PerformancePathType.GPU);
				return;
			}
		}
		if (devicePerformance != null)
		{
			SetPerformance(devicePerformance, PerformancePathType.GPU);
		}
	}

	private void LookupPerformanceByWhiteList()
	{
		if (!_isMatched && _curWhiteListInfo != null && !(_curWhiteListInfo.score <= 0f))
		{
			_isMatched = true;
			PlayerPrefs.SetFloat("XGame_Score", _curWhiteListInfo.score);
			PlayerPrefs.SetInt("XGame_Performance_Path", 5);
			PlayerPrefs.SetString("XGame_Performance_Path_Name", string.Empty);
			CSnapLogInstance.Publish($"QualityManager SetPerformanceByWhiteList, socScore:{_curWhiteListInfo.score}, performancePath:{PerformancePath}");
		}
	}

	private void UpdateQualityLevel()
	{
		QualityLevel qualityLevel = QualityLevel.Low;
		bool flag = false;
		if (_isMatched && SocScore > 0f)
		{
			flag = true;
			for (int num = 3; num >= 1; num--)
			{
				if (SocScore >= allSettings[num].socScoreTier)
				{
					QualityLevel value = QualityLevel.Smooth;
					DevToQuaTable.TryGetValue((DeviceLevel)num, out value);
					qualityLevel = value;
					break;
				}
			}
			if ((float)SystemInfo.systemMemorySize <= 3072f && qualityLevel > QualityLevel.Smooth)
			{
				qualityLevel = QualityLevel.Smooth;
			}
		}
		if (!flag)
		{
			QualityUtils.Log("根据内存划分设备等级");
			bool flag2 = false;
			for (int num2 = 3; num2 >= 1; num2--)
			{
				int memoryTierForAndroid = allSettings[num2].memoryTierForAndroid;
				if (_deviceInfo.ram >= memoryTierForAndroid)
				{
					QualityLevel value2 = QualityLevel.Smooth;
					DevToQuaTable.TryGetValue((DeviceLevel)num2, out value2);
					qualityLevel = value2;
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				qualityLevel = QualityLevel.Low;
			}
		}
		SetQualityLevel(qualityLevel);
		_isQualityLevelChanged = true;
		_isFPSChanged = true;
	}

	private bool InitDeviceSOCPerformance()
	{
		if (socPerformance == null)
		{
			QualityUtils.LogError("QualityManager初始化失败，socPerformanceCSV == null");
			return false;
		}
		using (NativeByteReader nativeByteReader = new NativeByteReader(socPerformance.bytes))
		{
			int value = 0;
			nativeByteReader.Serialize(ref value);
			for (int i = 0; i < value; i++)
			{
				DevicePerformance devicePerformance = new DevicePerformance();
				devicePerformance.Read(nativeByteReader);
				_deviceSOCPerformances.Add(devicePerformance);
				_deviceSOCPerformanceMap.Add(devicePerformance.name.ToLowerInvariant(), devicePerformance);
			}
		}
		return true;
	}

	private bool InitDeviceGPUPerformance()
	{
		if (gpuPerformance == null)
		{
			QualityUtils.LogError("QualityManager初始化失败，gpuPerformance == null");
			return false;
		}
		using (NativeByteReader nativeByteReader = new NativeByteReader(gpuPerformance.bytes))
		{
			int value = 0;
			nativeByteReader.Serialize(ref value);
			for (int i = 0; i < value; i++)
			{
				DevicePerformance devicePerformance = new DevicePerformance();
				devicePerformance.Read(nativeByteReader);
				_deviceGPUPerformances.Add(devicePerformance);
			}
		}
		return true;
	}

	private void InitWhiteList()
	{
		if (whiteList == null)
		{
			QualityUtils.LogWarning("WhiteList is null");
			return;
		}
		string text = _deviceInfo.modelInfo.ToLowerInvariant();
		using (NativeByteReader nativeByteReader = new NativeByteReader(whiteList.bytes))
		{
			int value = 0;
			nativeByteReader.Serialize(ref value);
			for (int i = 0; i < value; i++)
			{
				WhiteListInfo whiteListInfo = new WhiteListInfo();
				whiteListInfo.Read(nativeByteReader);
				_whiteListInfos.Add(whiteListInfo);
				if (text == whiteListInfo.deviceModel.ToLowerInvariant())
				{
					_curWhiteListInfo = whiteListInfo;
				}
			}
		}
		CSnapLogInstance.Publish("QualityManager Read whiteList complete, count: " + _whiteListInfos.Count);
	}

	private bool InitQualityLevelWithCache()
	{
		if (PlayerPrefs.HasKey(QualityConst.QualityLevelPlayerPrefKey))
		{
			QualityLevel qualityLevel = (QualityLevel)PlayerPrefs.GetInt(QualityConst.QualityLevelPlayerPrefKey);
			SetQualityLevel(qualityLevel);
			return true;
		}
		return false;
	}

	public void InitBattleFPSWhenFirstTime()
	{
		if (!PlayerPrefs.HasKey(QualityConst.BattleFPSPlayerPrefKey))
		{
			SetBattleFPS(GetDefaultBattleFPS());
		}
	}

	private FPS_LEVEL GetDefaultBattleFPS()
	{
		if (CurDeviceLevel == DeviceLevel.PC)
		{
			return FPS_LEVEL.High;
		}
		if (CurDeviceLevel == DeviceLevel.High)
		{
			return FPS_LEVEL.High;
		}
		if (CurDeviceLevel == DeviceLevel.Medium)
		{
			return FPS_LEVEL.Medium;
		}
		return FPS_LEVEL.Low;
	}

	public void RecordFPSAndPing(float delta)
	{
		if (!_isRecord)
		{
			return;
		}
		_totalTime += delta;
		_totalFrames++;
		_frames++;
		_accumulator += delta;
		_timeLeft -= delta;
		while (_timeLeft <= 0f)
		{
			_curFPS = ((_accumulator > 0f) ? ((float)_frames / _accumulator) : 0f);
			if (_minFPS == 0f || _curFPS < _minFPS)
			{
				_minFPS = _curFPS;
			}
			if (_maxFPS == 0f || _curFPS > _maxFPS)
			{
				_maxFPS = _curFPS;
			}
			_fpsSamples._samples++;
			if (_curFPS <= 5f)
			{
				_fpsSamples._fps_0_5++;
			}
			else if (_curFPS <= 10f)
			{
				_fpsSamples._fps_5_10++;
			}
			else if (_curFPS <= 15f)
			{
				_fpsSamples._fps_10_15++;
			}
			else if (_curFPS <= 20f)
			{
				_fpsSamples._fps_15_20++;
			}
			else if (_curFPS <= 25f)
			{
				_fpsSamples._fps_20_25++;
			}
			else if (_curFPS <= 30f)
			{
				_fpsSamples._fps_25_30++;
			}
			else if (_curFPS <= 45f)
			{
				_fpsSamples._fps_30_45++;
			}
			else if (_curFPS <= 60f)
			{
				_fpsSamples._fps_45_60++;
			}
			else
			{
				_fpsSamples._fps_60_plus++;
			}
			World world = _world;
			if (world != null && world.WorldState == EWorldState.Running)
			{
				_curPing = _world.GetSingletonComponent<ReplicatedSessionComponent>().Ping;
				if (_minPing == 0 || _curPing < _minPing)
				{
					_minPing = _curPing;
				}
				if (_maxPing == 0 || _curPing > _maxPing)
				{
					_maxPing = _curPing;
				}
				_pingSamples._samples++;
				if (_curPing <= 50)
				{
					_pingSamples._ping_0_50++;
				}
				else if (_curPing <= 100)
				{
					_pingSamples._ping_50_100++;
				}
				else if (_curPing <= 200)
				{
					_pingSamples._ping_100_200++;
				}
				else if (_curPing <= 300)
				{
					_pingSamples._ping_200_300++;
				}
				else
				{
					_pingSamples._ping_300_plus++;
				}
			}
			_frames = 0;
			_accumulator = 0f;
			_timeLeft++;
		}
	}

	public void StartRecordFPSAndPing()
	{
		_isRecord = true;
	}

	public void PauseRecordFPSAndPing()
	{
		_isRecord = false;
	}

	public void StopRecordFPSAndPing()
	{
		if (_isRecord)
		{
			_isRecord = false;
			_totalTime = 0f;
			_totalFrames = 0;
			_frames = 0;
			_curFPS = 0f;
			_minFPS = 0f;
			_maxFPS = 0f;
			_curPing = 0u;
			_minPing = 0u;
			_maxPing = 0u;
			_fpsSamples.Reset();
			_pingSamples.Reset();
		}
	}

	public void SetResolution(int value)
	{
		ResolutionLevel targetResolutionLevel = GetTargetResolutionLevel(value);
		CurrentResolutionLevel = targetResolutionLevel;
	}

	private ResolutionLevel GetTargetResolutionLevel(int value)
	{
		int num = int.MaxValue;
		ResolutionLevel resolutionLevel = ResolutionLevel.UNLIMIT;
		foreach (ResolutionLevel value2 in Enum.GetValues(typeof(ResolutionLevel)))
		{
			int num2 = Math.Abs((int)(value - value2));
			if (num2 < num)
			{
				num = num2;
				resolutionLevel = value2;
			}
		}
		if (resolutionLevel == ResolutionLevel.UNLIMIT)
		{
			QualityUtils.LogError("GetTargetResolutionLevel，无法获得对应的分辨率");
			resolutionLevel = ResolutionLevel._720p;
		}
		return resolutionLevel;
	}

	private void ApplyResolution()
	{
		int width = Screen.width;
		int height = Screen.height;
		int screenWidth = GetScreenWidth(CurrentResolutionLevel);
		int screenHeight = GetScreenHeight(CurrentResolutionLevel);
		if (width != screenWidth)
		{
			_targetWidth = screenWidth;
			_resolutionDirty = true;
		}
		if (height != screenHeight)
		{
			_targetHeight = screenHeight;
			_resolutionDirty = true;
		}
		if (_resolutionDirty)
		{
			Screen.SetResolution(screenWidth, screenHeight, FullScreenMode.FullScreenWindow);
			float explicitResolutionScale = GetExplicitResolutionScale(CurrentResolutionLevel);
			QualityUtils.Log($"ResolutionLevel: {CurrentResolutionLevel}, nativeSize: ({NativeWidth}x{NativeHeight}), newSize: ({screenWidth}x{screenHeight}), oldSize: ({width}x{height}), explicitResScale: {explicitResolutionScale}");
		}
	}

	public float GetExplicitResolutionScale(ResolutionLevel level)
	{
		float result = 1f;
		int screenHeight = ScreenHeight;
		if (level <= (ResolutionLevel)0 || (int)level >= screenHeight)
		{
			return result;
		}
		return (float)level / (float)screenHeight;
	}

	private int GetScreenHeight(ResolutionLevel level)
	{
		int result = NativeHeight;
		if (level > (ResolutionLevel)0)
		{
			result = Mathf.Min(NativeHeight, (int)level);
		}
		return result;
	}

	private int GetScreenWidth(ResolutionLevel level)
	{
		int screenHeight = GetScreenHeight(level);
		return Mathf.FloorToInt(GetNativeW2HRatio() * (float)screenHeight);
	}

	private float GetNativeW2HRatio()
	{
		return (float)NativeWidth / (float)NativeHeight;
	}

	private void CheckResolutionChanged()
	{
		if (_resolutionDirty && _targetWidth == Screen.width && _targetHeight == Screen.height)
		{
			QualityUtils.Log($"ResolutionChanged: {_currentResolutionLevel}");
			OnResolutionChanged?.Invoke(_currentResolutionLevel);
			_resolutionDirty = false;
			_targetWidth = -1;
			_targetHeight = -1;
		}
	}

	private void CheckScreenNativeSizeChanged()
	{
		bool flag = false;
		if (_lastNativeHeight < 0)
		{
			_lastNativeHeight = NativeHeight;
		}
		else if (_lastNativeHeight != NativeHeight)
		{
			_lastNativeHeight = NativeHeight;
			flag = true;
		}
		if (_lastNativeWidth < 0)
		{
			_lastNativeWidth = NativeWidth;
		}
		else if (_lastNativeWidth != NativeWidth)
		{
			_lastNativeWidth = NativeWidth;
			flag = true;
		}
		if (flag)
		{
			ApplyResolution();
		}
	}

	public void SetAsyncUploadTimeSliceToHighLevel()
	{
		_cacheTimeSlice = QualitySettings.asyncUploadTimeSlice;
		_cacheBufferSize = QualitySettings.asyncUploadBufferSize;
		QualitySettings.asyncUploadTimeSlice = 12;
		QualitySettings.asyncUploadBufferSize = 32;
	}

	public void ResumeAsyncUploadTimeSlice()
	{
		if (_cacheTimeSlice > 0)
		{
			QualitySettings.asyncUploadTimeSlice = _cacheTimeSlice;
			_cacheTimeSlice = -1;
		}
		if (_cacheBufferSize > 0)
		{
			QualitySettings.asyncUploadBufferSize = _cacheBufferSize;
			_cacheBufferSize = -1;
		}
	}

	public void SetStreamingMipmapsActive(bool value)
	{
		QualitySettings.streamingMipmapsActive = value;
		QualityUtils.Log($"SetStreamingMipmapsActive:{value}");
	}

	public static void SetAsyncUploadTimeSlice(int value)
	{
		QualitySettings.asyncUploadTimeSlice = value;
		QualityUtils.Log($"QualityLevelSetting::asyncUploadTimeSlice: {value}");
	}

	public static void SetAsyncUploadBufferSize(int value)
	{
		QualitySettings.asyncUploadBufferSize = value;
		QualityUtils.Log($"QualityLevelSetting::asyncUploadBufferSize: {value}");
	}

	public static void SetStreamingMipmapsMemoryBudget(int value)
	{
		QualitySettings.streamingMipmapsMemoryBudget = value;
		QualityUtils.Log($"QualityLevelSetting::SetStreamingMipmapsMemoryBudget: {value}");
	}

	public static void SetStreamingMipmapsMaxLevelReduction(int value)
	{
		QualitySettings.streamingMipmapsMaxLevelReduction = value;
		QualityUtils.Log($"QualityLevelSetting::SetStreamingMipmapsMaxLevelReduction: {value}");
	}

	public bool BanCheck()
	{
		if (deviceBanList == null)
		{
			deviceBanList = AssetBundleManager.LoadSpriteSync(DeviceBanList_PATH) as DeviceBanList;
		}
		if (deviceBanList != null)
		{
			if ((float)SystemInfo.systemMemorySize <= (float)deviceBanList.minMemorySize_android)
			{
				Log.Error($"[QualityManager] SystemInfo.systemMemorySize: {SystemInfo.systemMemorySize} minMemorySize_android:{deviceBanList.minMemorySize_android}");
				return false;
			}
			if (SocScore > 0f && deviceBanList.passingSOCScore > 0f && deviceBanList.passingSOCScore > SocScore)
			{
				return false;
			}
			if (deviceBanList.socBanList != null && !string.IsNullOrEmpty(_deviceInfo.socInfo))
			{
				foreach (string socBan in deviceBanList.socBanList)
				{
					if (socBan == _deviceInfo.socInfo)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public async UniTask UploadBanSOCInfoAsync()
	{
		string uri = uploadUrl + "/Home/UploadBanSOC";
		string s = $"[SOC]{_deviceInfo.socInfo} [GPU]{_deviceInfo.gpuName} [BanReason]{PerformancePath} [Score]{SocScore}";
		using UnityWebRequest request = UnityWebRequest.Put(uri, "POST");
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		request.SetRequestHeader("Content-Type", "application/octet-stream");
		UploadHandlerRaw uploadHandler = new UploadHandlerRaw(bytes);
		request.uploadHandler = uploadHandler;
		try
		{
			await request.SendWebRequest().ToUniTask();
			if (request.result == UnityWebRequest.Result.Success)
			{
				string text = request.downloadHandler.text;
				Debug.Log("请求结果: " + text);
			}
			else
			{
				Debug.LogError("请求失败: " + request.error);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("SOC信息上传异常: " + ex.Message);
		}
	}

	private async UniTask UploadMissingSOCInfoAsync()
	{
		string uri = uploadUrl + "/Home/UploadMissingSOC";
		string bodyData = "[SOC]" + _deviceInfo.socInfo + " [GPU]" + _deviceInfo.gpuName;
		using UnityWebRequest request = UnityWebRequest.Put(uri, bodyData);
		request.SetRequestHeader("Content-Type", "application/octet-stream");
		request.downloadHandler = new DownloadHandlerBuffer();
		try
		{
			await request.SendWebRequest().ToUniTask();
			if (request.result == UnityWebRequest.Result.Success)
			{
				string text = request.downloadHandler.text;
				Debug.Log("Missing SOC信息上传成功: " + text);
			}
			else
			{
				Debug.LogError($"Missing SOC信息上传失败: {request.error} (状态码: {request.responseCode})");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Missing SOC信息上传异常: " + ex.Message);
		}
	}

	public async UniTaskVoid TESTMissingSOCInfoAsync()
	{
		await UploadMissingSOCInfoAsync();
	}

	public async UniTaskVoid TESTBanSOCInfoAsync()
	{
		await UploadBanSOCInfoAsync();
	}

	internal void SetVFXParticleSettings(float particleCountFactor, int particleLimitCount, int particleSystemLimitCount, int vfxSpawnLimitCountInFrame, VFXTeamVisibleFlags vfxTeamVisibleFlags, bool onlySpawnImportantVFX)
	{
		CurVFXParticleCountFactor = particleCountFactor;
		CurVfxParticleLimitCount = particleLimitCount;
		CurVfxParticleSystemLimitCount = particleSystemLimitCount;
		CurVfxSpawnLimitCountInFrame = vfxSpawnLimitCountInFrame;
		CurVFXTeamVisibleFlags = vfxTeamVisibleFlags;
		OnlySpawnImportantVFX = onlySpawnImportantVFX;
	}
}
