using System.Collections.Generic;
using Azur.Gameplay.Core.Monitor;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Perf;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Profiling;

namespace Azur.Gameplay.Core;

public class SmartGC
{
	public enum EGCLevel
	{
		None,
		Low,
		Normal,
		High
	}

	public enum EGCDeep
	{
		None,
		Light,
		Medium,
		Deep
	}

	private class GCLevelConfig
	{
		public EGCLevel Level;

		public float Cd;

		public GCDeepConfig[] GCDeepConfig;
	}

	private class GCDeepConfig
	{
		public EGCDeep Deep;

		public bool CdLimited;

		public MemoryClearUtils.EClearFlags ClearFlags;
	}

	public static readonly Dictionary<MemoryLevel, EGCLevel> MemoryLevel2GCLevel = new Dictionary<MemoryLevel, EGCLevel>
	{
		[MemoryLevel.ExtremelyLow] = EGCLevel.High,
		[MemoryLevel.Low] = EGCLevel.Low,
		[MemoryLevel.Medium] = EGCLevel.Low,
		[MemoryLevel.High] = EGCLevel.Low,
		[MemoryLevel.ExtremelyHigh] = EGCLevel.Low
	};

	private static readonly GCLevelConfig[] s_GCLevelConfigs = new GCLevelConfig[3]
	{
		new GCLevelConfig
		{
			Level = EGCLevel.Low,
			Cd = 360f,
			GCDeepConfig = new GCDeepConfig[3]
			{
				new GCDeepConfig
				{
					Deep = EGCDeep.Light,
					ClearFlags = MemoryClearUtils.EClearFlags.ScriptsGC
				},
				new GCDeepConfig
				{
					Deep = EGCDeep.Medium,
					ClearFlags = MemoryClearUtils.EClearFlags.ScriptsGC
				},
				new GCDeepConfig
				{
					Deep = EGCDeep.Deep,
					ClearFlags = (MemoryClearUtils.EClearFlags.ScriptFullGC | MemoryClearUtils.EClearFlags.Asset | MemoryClearUtils.EClearFlags.ResourcesUnloadUnusedAssets)
				}
			}
		},
		new GCLevelConfig
		{
			Level = EGCLevel.Normal,
			Cd = 300f,
			GCDeepConfig = new GCDeepConfig[3]
			{
				new GCDeepConfig
				{
					Deep = EGCDeep.Light,
					ClearFlags = MemoryClearUtils.EClearFlags.ScriptsGC
				},
				new GCDeepConfig
				{
					Deep = EGCDeep.Medium,
					ClearFlags = MemoryClearUtils.EClearFlags.ScriptFullGC
				},
				new GCDeepConfig
				{
					Deep = EGCDeep.Deep,
					ClearFlags = (MemoryClearUtils.EClearFlags.ScriptFullGC | MemoryClearUtils.EClearFlags.Asset | MemoryClearUtils.EClearFlags.ResourcesUnloadUnusedAssets)
				}
			}
		},
		new GCLevelConfig
		{
			Level = EGCLevel.High,
			Cd = 240f,
			GCDeepConfig = new GCDeepConfig[3]
			{
				new GCDeepConfig
				{
					Deep = EGCDeep.Light,
					ClearFlags = MemoryClearUtils.EClearFlags.ScriptsGC
				},
				new GCDeepConfig
				{
					Deep = EGCDeep.Medium,
					ClearFlags = MemoryClearUtils.EClearFlags.ScriptFullGC
				},
				new GCDeepConfig
				{
					Deep = EGCDeep.Deep,
					ClearFlags = MemoryClearUtils.EClearFlags.FullClear
				}
			}
		}
	};

	private static readonly EGCDeep s_DefaultGCDeep = EGCDeep.Light;

	public static bool s_LowMemoryClear = true;

	public static bool s_PlayerIdleClear = true;

	public static bool s_TimingClear = true;

	public bool b_JumpAutoGC;

	private float _lowMemoryCDTime = 600f;

	private float _playerIdleCDTime = 300f;

	private float _lastInputTime = float.MaxValue;

	private float _autoGCCDTime = 300f;

	private float _lastClearTime;

	private GCLevelConfig m_CurLevelConfig;

	private EGCDeep m_CurDeep = s_DefaultGCDeep;

	private bool m_IsLoadingCloseDungeonScene;

	private long m_onLowMemoryInvokeTimes;

	private List<object> m_latestGcMemoryDiffInfoList = new List<object>();

	public static SmartGC Instance { get; private set; }

	public EGCLevel GCLevel => m_CurLevelConfig?.Level ?? EGCLevel.None;

	private SmartGC()
	{
		_lastClearTime = Time.time;
		SetGCLevel(MemoryLevel2GCLevel.get_Item(RuntimePerf.memoryLevel), doFullGC: false);
		Application.lowMemory += OnLowMemory;
		LogicUpdateCtrl.Instance.AddLogicUpdate(Update);
		InputSystem.onActionChange += OnInputSystemActionChange;
	}

	public static SmartGC CreateInstance()
	{
		if (Instance == null)
		{
			Instance = new SmartGC();
		}
		return Instance;
	}

	private void Update(UpdateMonitor monitor)
	{
		ClassManager.GetEditorInstance.AutoRelease();
		if (!b_JumpAutoGC)
		{
			float time = Time.time;
			if (time - _lastInputTime > _playerIdleCDTime && time - MemoryClearUtils.lastClearFullTime > _playerIdleCDTime && (AzurWorld.StoryMgr == null || !AzurWorld.StoryMgr.IsPlaying))
			{
				AutoIdleGC();
			}
			if (AppConfigManager.IsMobilePlatform && time - _lastClearTime > _autoGCCDTime && time - MemoryClearUtils.lastClearFullTime > _autoGCCDTime)
			{
				AutoGC();
			}
		}
	}

	private void OnInputSystemActionChange(object obj, InputActionChange action)
	{
		if (!Application.isPlaying)
		{
			InputSystem.onActionChange -= OnInputSystemActionChange;
		}
		else if (action == InputActionChange.ActionStarted || action == InputActionChange.ActionPerformed)
		{
			_lastInputTime = Time.time;
		}
	}

	public void SetGCLevel(EGCLevel level, bool doFullGC = true)
	{
		GCLevelConfig gCLevelConfig = null;
		for (int i = 0; i < s_GCLevelConfigs.Length; i++)
		{
			if (s_GCLevelConfigs[i].Level == level)
			{
				gCLevelConfig = s_GCLevelConfigs[i];
				break;
			}
		}
		if (gCLevelConfig == null)
		{
			Debug.LogError($"[SmartGC] SetGCLevel Failed to get level '{level}'");
		}
		else
		{
			m_CurLevelConfig = gCLevelConfig;
			_autoGCCDTime = m_CurLevelConfig.Cd;
		}
		if (doFullGC)
		{
			GCClearFull();
		}
	}

	public void SetGCDeep(EGCDeep deep)
	{
		m_CurDeep = deep;
	}

	public void SetLoadingCloseScenePlayModule(string playModule)
	{
		m_IsLoadingCloseDungeonScene = playModule == "Dungeon" || playModule == "MultiDungeon";
	}

	public void GCClearLight()
	{
		GCClear(EGCDeep.Light);
	}

	public void GCClearMedium()
	{
		GCClear(EGCDeep.Medium);
	}

	public void GCClearDeep()
	{
		GCClear(EGCDeep.Deep);
	}

	public void GCClearFull(bool ignoreDelayDestroyTime = true)
	{
		MemoryClearUtils.ClearFull(ignoreDelayDestroyTime);
	}

	public void GCClearTiming(EGCClearTiming timing)
	{
		if (!s_TimingClear)
		{
			return;
		}
		switch (timing)
		{
		case EGCClearTiming.Default:
			if (RuntimePerf.memoryLevel <= MemoryLevel.Low)
			{
				MemoryClearUtils.GCClear(MemoryClearUtils.EClearFlags.ScriptsGC | MemoryClearUtils.EClearFlags.ResourcesUnloadUnusedAssets);
			}
			break;
		case EGCClearTiming.UIClose:
			if (RuntimePerf.memoryLevel <= MemoryLevel.Low)
			{
				MemoryClearUtils.GCClear(MemoryClearUtils.EClearFlags.ResourcesUnloadUnusedAssets);
			}
			break;
		case EGCClearTiming.StoryEnd:
			MemoryClearUtils.GCClear(MemoryClearUtils.EClearFlags.ResourcesUnloadUnusedAssets);
			break;
		case EGCClearTiming.LoadingClose:
			if (Macro.isJumpAllLoadingGC && !CanClearOnLoadingClose())
			{
				_ = Macro.isCutWorldTaskCostSummary;
			}
			else
			{
				MemoryClearUtils.GCClear(MemoryClearUtils.EClearFlags.ResourcesUnloadUnusedAssets);
			}
			break;
		}
	}

	public bool CanClearOnLoadingClose()
	{
		if (!m_IsLoadingCloseDungeonScene)
		{
			return true;
		}
		if (!AppConfigManager.IsMobilePlatform)
		{
			return false;
		}
		return RuntimePerf.memoryLevel <= MemoryLevel.Low;
	}

	public bool CheckClearOnUIClose(PageConfig config)
	{
		return false;
	}

	private void AutoGC()
	{
		if (m_CurLevelConfig == null)
		{
			MJLog.LogError("SmartGC has no GCLevelConfig", ELogModule.GC);
			return;
		}
		GCClear(m_CurDeep);
		SetLastClearTime();
	}

	private void GCClear(EGCDeep deep = EGCDeep.None, bool sync = false)
	{
		if (m_CurLevelConfig == null)
		{
			MJLog.LogError("SmartGC has no GCLevelConfig", ELogModule.GC);
			return;
		}
		GCDeepConfig[] gCDeepConfig;
		if (deep == EGCDeep.None)
		{
			gCDeepConfig = m_CurLevelConfig.GCDeepConfig;
			for (int i = 0; i < gCDeepConfig.Length; i++)
			{
				MemoryClearUtils.GCClear(gCDeepConfig[i].ClearFlags);
			}
			return;
		}
		gCDeepConfig = m_CurLevelConfig.GCDeepConfig;
		foreach (GCDeepConfig gCDeepConfig2 in gCDeepConfig)
		{
			if (gCDeepConfig2.Deep == deep)
			{
				MemoryClearUtils.GCClear(gCDeepConfig2.ClearFlags);
				break;
			}
		}
	}

	private void SetLastClearTime()
	{
		_lastClearTime = Time.time;
	}

	private void OnLowMemory()
	{
		if (s_LowMemoryClear && Time.time - MemoryClearUtils.lastClearFullTime >= _lowMemoryCDTime)
		{
			MemoryMonitorLog("[内存监控] 执行低内存清理");
			GCClearFull();
		}
	}

	private void AutoIdleGC()
	{
		if (!GameFlow.inLoading)
		{
			MemoryMonitorLog("[内存监控] 执行挂机清理");
			GCClearFull();
		}
	}

	private void MemoryMonitorLog(string logStr)
	{
		if (AppConfigManager.IsMobilePlatform)
		{
			MJLog.LogImportant(logStr, ELogModule.GC);
		}
	}

	private async UniTaskVoid CaptureOnLowMemory()
	{
		m_onLowMemoryInvokeTimes++;
		object memoryUseInfoBeforeGc = GenerateMemoryUseInfo();
		await UniTask.DelayFrame(1);
		object memoryUseInfoAfterGc = GenerateMemoryUseInfo();
		object item = new { memoryUseInfoBeforeGc, memoryUseInfoAfterGc };
		if (m_latestGcMemoryDiffInfoList.Count >= 30)
		{
			m_latestGcMemoryDiffInfoList.RemoveAt(0);
		}
		m_latestGcMemoryDiffInfoList.Add(item);
	}

	private object GenerateMemoryUseInfo()
	{
		return new
		{
			luaM = GameRuntimeStats.luaKB / 1024,
			allocatedM = Profiler.GetTotalAllocatedMemoryLong() / 1024 / 1024,
			reservedM = Profiler.GetTotalReservedMemoryLong() / 1024 / 1024,
			monoHeapM = Profiler.GetMonoHeapSizeLong() / 1024 / 1024,
			monoUsedM = Profiler.GetMonoUsedSizeLong() / 1024 / 1024
		};
	}

	public object GenerateSnapShotObject()
	{
		return new
		{
			OnLowMemoryInvokeTimes = m_onLowMemoryInvokeTimes,
			LatestGcMemoryDiffInfoList = m_latestGcMemoryDiffInfoList
		};
	}
}
