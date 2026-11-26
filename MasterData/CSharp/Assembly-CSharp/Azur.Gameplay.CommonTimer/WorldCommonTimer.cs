using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldElapse;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonTimer;

public abstract class WorldCommonTimer : IClass
{
	protected long m_TotalTimeMS;

	protected long m_WarnTimeMS;

	protected string m_TipLangKey;

	protected long m_StartTimeStampMS;

	protected long m_NowTimeStampMS;

	protected long m_LastSyncTimeMS;

	protected long m_PauseTimeStampMS;

	private double m_RemainingMilliseconds;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EPlayTimerMode mode { get; protected set; }

	public bool hasInitialized => mode != EPlayTimerMode.None;

	public long totalTimeMS => m_TotalTimeMS;

	public bool isInitialized => mode != EPlayTimerMode.None;

	public bool useServerTimeSync { get; protected set; }

	public long passedTimeMS { get; protected set; }

	public bool isRunning { get; protected set; }

	public bool isPaused { get; protected set; }

	public bool hasStarted { get; protected set; }

	protected virtual int uiTimeSyncInterval { get; } = 1000;

	protected virtual ELogModule m_LogModule => ELogModule.World;

	public virtual void OnReset()
	{
		Stop(0L);
		UnregisterEventCallback();
		ResetTimerData();
		ResetTimerConfig();
		DisposeUIModule();
	}

	public void Init(WorldCommonTimerInitData initData)
	{
		if (initData == null || initData.timerMode == EPlayTimerMode.None)
		{
			return;
		}
		if (initData.timerMode.IsCountDown() && initData.totalTime <= 0)
		{
			MJLog.LogError("关卡通用计时器初始化失败,因为模式为倒计时,但是总计时时间{0}ms不合法", initData.totalTime, m_LogModule);
			return;
		}
		bool isReInit = mode != EPlayTimerMode.None;
		if (isRunning)
		{
			Stop(0L);
		}
		ResetTimerConfig();
		mode = initData.timerMode;
		m_TotalTimeMS = initData.totalTime;
		m_WarnTimeMS = initData.warnTime;
		m_TipLangKey = initData.tipLangKey;
		useServerTimeSync = initData.useServerTimeSync;
		OnInit(initData);
		InitUIModule(isReInit);
	}

	protected virtual void OnInit(WorldCommonTimerInitData initData)
	{
	}

	public void Run(long specificStartTimeStamp = 0L, long deductTimeMs = 0L)
	{
		if (isRunning || !hasInitialized)
		{
			return;
		}
		ResetTimerData();
		isRunning = true;
		m_NowTimeStampMS = (long)TimeUtility.NowMillisecond;
		if (specificStartTimeStamp > 0)
		{
			m_StartTimeStampMS = specificStartTimeStamp;
		}
		else
		{
			m_StartTimeStampMS = m_NowTimeStampMS;
		}
		long num = m_NowTimeStampMS - m_StartTimeStampMS - deductTimeMs;
		if (num < 0)
		{
			passedTimeMS = 0L;
		}
		else
		{
			passedTimeMS = num;
		}
		if (mode.IsCountDown() && passedTimeMS >= m_TotalTimeMS)
		{
			ResetTimerData();
			return;
		}
		RegisterEventCallback();
		OnRun();
		if (num >= 0)
		{
			RealStart();
		}
		if (CheckPauseOnRunning())
		{
			Pause(m_NowTimeStampMS);
		}
	}

	protected virtual void OnRun()
	{
	}

	public void Stop(long specificNowTimeMS = 0L)
	{
		if (!isRunning)
		{
			return;
		}
		if (isPaused)
		{
			Resume(0L);
		}
		hasStarted = false;
		if (specificNowTimeMS > 0 && specificNowTimeMS != passedTimeMS)
		{
			passedTimeMS = specificNowTimeMS;
			if (mode.IsCountDown() && passedTimeMS > m_TotalTimeMS)
			{
				passedTimeMS = m_TotalTimeMS;
			}
		}
		DispatchTimerStopEvent();
		OnStop();
		UnregisterEventCallback();
		ResetTimerData();
	}

	protected virtual void OnStop()
	{
	}

	public void Interrupt()
	{
		if (isRunning)
		{
			UnregisterEventCallback();
			ResetTimerData();
		}
	}

	private void RealStart()
	{
		if (hasStarted)
		{
			MJLog.LogError("关卡通用计时器开始计时发生错误,之前已经进入过开始!模式:{0},总时间:{1}ms,开始时间:{2},当前时间:{3}", mode, m_TotalTimeMS, m_StartTimeStampMS, m_NowTimeStampMS, m_LogModule);
			return;
		}
		hasStarted = true;
		DispatchTimerStartEvent();
		OnRealStart();
	}

	protected virtual void OnRealStart()
	{
	}

	private void ResetTimerData()
	{
		passedTimeMS = 0L;
		isRunning = false;
		isPaused = false;
		hasStarted = false;
		m_StartTimeStampMS = 0L;
		m_NowTimeStampMS = 0L;
		m_PauseTimeStampMS = 0L;
		m_LastSyncTimeMS = 0L;
		m_RemainingMilliseconds = 0.0;
		OnResetTimerData();
	}

	protected virtual void OnResetTimerData()
	{
	}

	private void ResetTimerConfig()
	{
		mode = EPlayTimerMode.None;
		m_TotalTimeMS = 0L;
		m_WarnTimeMS = 0L;
		m_TipLangKey = null;
		OnResetTimerConfig();
	}

	protected virtual void OnResetTimerConfig()
	{
	}

	public void Update(float deltaTime)
	{
		if (isRunning && !isPaused)
		{
			double num = (double)deltaTime * 1000.0 + m_RemainingMilliseconds;
			long num2 = (long)num;
			m_RemainingMilliseconds = num - (double)num2;
			RefreshNowTime(m_NowTimeStampMS + num2);
		}
	}

	private void RefreshNowTime(long newTimeMS)
	{
		long nowTimeStampMS = m_NowTimeStampMS;
		m_NowTimeStampMS = newTimeMS;
		OnTimeRefreshed(nowTimeStampMS);
		if (m_NowTimeStampMS >= m_StartTimeStampMS)
		{
			long num = 0L;
			if (nowTimeStampMS < m_StartTimeStampMS)
			{
				num = m_NowTimeStampMS - m_StartTimeStampMS;
				passedTimeMS += num;
				RealStart();
			}
			else
			{
				num = m_NowTimeStampMS - nowTimeStampMS;
				passedTimeMS += num;
			}
			if (passedTimeMS - m_LastSyncTimeMS > uiTimeSyncInterval)
			{
				DispatchTimerUpdateUIEvent();
				m_LastSyncTimeMS = passedTimeMS;
			}
			if (mode.IsCountDown() && passedTimeMS >= m_TotalTimeMS)
			{
				passedTimeMS = m_TotalTimeMS;
				DispatchTimerUpdateUIEvent();
				Stop(0L);
			}
		}
	}

	protected virtual void OnTimeRefreshed(long preTimeMS)
	{
	}

	private void OnServerTimeSync(EWorldEvent et, VarList data)
	{
		if (isRunning && !isPaused && useServerTimeSync)
		{
			long newTimeMS = (long)TimeUtility.NowMillisecond;
			RefreshNowTime(newTimeMS);
		}
	}

	protected virtual bool CheckPauseOnRunning()
	{
		return AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld);
	}

	public void Pause(long pauseTimeStampMS = 0L)
	{
		if (isRunning && !isPaused)
		{
			if (pauseTimeStampMS == 0L)
			{
				pauseTimeStampMS = m_NowTimeStampMS;
			}
			m_PauseTimeStampMS = pauseTimeStampMS;
			RefreshNowTime(m_PauseTimeStampMS);
			isPaused = true;
			DispatchTimerPauseEvent();
			OnPaused();
		}
	}

	protected virtual void OnPaused()
	{
	}

	public void Resume(long resumeTimeStampMS = 0L)
	{
		if (isRunning && isPaused)
		{
			if (resumeTimeStampMS == 0L)
			{
				resumeTimeStampMS = (long)TimeUtility.NowMillisecond;
			}
			isPaused = false;
			m_NowTimeStampMS = resumeTimeStampMS;
			DispatchTimerResumeEvent();
			OnResume();
		}
	}

	protected virtual void OnResume()
	{
	}

	private void OnPauseWorld(EWorldEvent et, VarList data)
	{
		if (et == EWorldEvent.EPauseWorld && (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.UnitLogic) || AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld)))
		{
			Pause(useServerTimeSync ? data.GetLong(0) : m_NowTimeStampMS);
		}
	}

	private void OnResumeWorld(EWorldEvent et, VarList data)
	{
		if (et == EWorldEvent.EResumeWorld)
		{
			Resume(0L);
		}
	}

	protected virtual void RegisterEventCallback()
	{
		if (useServerTimeSync)
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
		}
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EPauseWorld, OnPauseWorld);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EResumeWorld, OnResumeWorld);
	}

	protected virtual void UnregisterEventCallback()
	{
		if (useServerTimeSync)
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
		}
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EPauseWorld, OnPauseWorld);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EResumeWorld, OnResumeWorld);
	}

	protected abstract void DispatchTimerUpdateUIEvent();

	protected abstract void DispatchTimerStartEvent();

	protected abstract void DispatchTimerStopEvent();

	protected abstract void DispatchTimerPauseEvent();

	protected abstract void DispatchTimerResumeEvent();

	protected abstract void InitUIModule(bool isReInit);

	protected abstract void DisposeUIModule();

	public virtual WorldCommonTimerUIOptions GetUIModuleOptions()
	{
		switch (mode)
		{
		case EPlayTimerMode.Normal:
		case EPlayTimerMode.Normal_CountDown:
		case EPlayTimerMode.CountDownRealistic:
		{
			WorldCommonTimerNormalOptions worldCommonTimerNormalOptions = ClassManager.Get<WorldCommonTimerNormalOptions>();
			worldCommonTimerNormalOptions.mode = mode;
			worldCommonTimerNormalOptions.totalCountdownTime = m_TotalTimeMS;
			return worldCommonTimerNormalOptions;
		}
		case EPlayTimerMode.CountDown:
		{
			WorldCommonTimerCountdownOptions worldCommonTimerCountdownOptions = ClassManager.Get<WorldCommonTimerCountdownOptions>();
			worldCommonTimerCountdownOptions.tipKey = m_TipLangKey;
			worldCommonTimerCountdownOptions.totalCountdownTime = m_TotalTimeMS;
			worldCommonTimerCountdownOptions.warnTime = m_WarnTimeMS;
			return worldCommonTimerCountdownOptions;
		}
		case EPlayTimerMode.Timer:
			return ClassManager.Get<WorldCommonTimerTimerOptions>();
		case EPlayTimerMode.Timer_CountDown:
		{
			WorldCommonTimerTimerCountDownOptions worldCommonTimerTimerCountDownOptions = ClassManager.Get<WorldCommonTimerTimerCountDownOptions>();
			worldCommonTimerTimerCountDownOptions.totalCountdownTime = m_TotalTimeMS;
			worldCommonTimerTimerCountDownOptions.warnTime = m_WarnTimeMS;
			return worldCommonTimerTimerCountDownOptions;
		}
		default:
			return null;
		}
	}
}
