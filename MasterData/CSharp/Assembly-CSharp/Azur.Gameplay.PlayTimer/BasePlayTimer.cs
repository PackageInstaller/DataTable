using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PausableClock;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.PlayTimer;

public class BasePlayTimer : IClass
{
	public delegate void PlayTimerEvent(BasePlayTimer timer);

	private long m_startTimeMS;

	private long m_runningTimeMS;

	private long m_nowTimeMS;

	private long m_lastRunningTimeMS;

	private long m_dispatchUpdateMS;

	private bool m_dispatchUIStart;

	private static long s_lastClockWarnMS;

	private PlayTimerEvent m_OnStart;

	private PlayTimerEvent m_OnPause;

	private PlayTimerEvent m_OnResume;

	private PlayTimerEvent m_OnStop;

	private PlayTimerEvent m_OnUpdate;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int ID { get; private set; }

	public PlayTimerData data { get; protected set; }

	public bool isRunning { get; private set; }

	public bool isPaused { get; private set; }

	public bool isStarted { get; private set; }

	public long startTimeMS => m_startTimeMS;

	public long runningTimeMS => m_runningTimeMS;

	public long lastRuntimeTimeMS => m_lastRunningTimeMS;

	protected virtual long nowClockMS
	{
		get
		{
			PausableClockManager pausableClockMgr = AzurWorld.PausableClockMgr;
			if (pausableClockMgr != null)
			{
				return pausableClockMgr.dungeonNowMS;
			}
			WarnClockMgrMissing();
			return 0L;
		}
	}

	protected long timerNowMS => nowClockMS + ((data != null) ? Math.Max(0L, data.readyTimeMS) : 0);

	public event PlayTimerEvent OnStart
	{
		add
		{
			m_OnStart = (PlayTimerEvent)Delegate.Remove(m_OnStart, value);
			m_OnStart = (PlayTimerEvent)Delegate.Combine(m_OnStart, value);
		}
		remove
		{
			m_OnStart = (PlayTimerEvent)Delegate.Remove(m_OnStart, value);
		}
	}

	public event PlayTimerEvent OnPause
	{
		add
		{
			m_OnPause = (PlayTimerEvent)Delegate.Remove(m_OnPause, value);
			m_OnPause = (PlayTimerEvent)Delegate.Combine(m_OnPause, value);
		}
		remove
		{
			m_OnPause = (PlayTimerEvent)Delegate.Remove(m_OnPause, value);
		}
	}

	public event PlayTimerEvent OnResume
	{
		add
		{
			m_OnResume = (PlayTimerEvent)Delegate.Remove(m_OnResume, value);
			m_OnResume = (PlayTimerEvent)Delegate.Combine(m_OnResume, value);
		}
		remove
		{
			m_OnResume = (PlayTimerEvent)Delegate.Remove(m_OnResume, value);
		}
	}

	public event PlayTimerEvent OnStop
	{
		add
		{
			m_OnStop = (PlayTimerEvent)Delegate.Remove(m_OnStop, value);
			m_OnStop = (PlayTimerEvent)Delegate.Combine(m_OnStop, value);
		}
		remove
		{
			m_OnStop = (PlayTimerEvent)Delegate.Remove(m_OnStop, value);
		}
	}

	public event PlayTimerEvent OnUpdate
	{
		add
		{
			m_OnUpdate = (PlayTimerEvent)Delegate.Remove(m_OnUpdate, value);
			m_OnUpdate = (PlayTimerEvent)Delegate.Combine(m_OnUpdate, value);
		}
		remove
		{
			m_OnUpdate = (PlayTimerEvent)Delegate.Remove(m_OnUpdate, value);
		}
	}

	public virtual void OnReset()
	{
		if (data != null)
		{
			ClassManager.Free(data);
			data = null;
		}
		CancelEvents();
		ResetTime();
		m_OnStart = null;
		m_OnPause = null;
		m_OnResume = null;
		m_OnStop = null;
		m_OnUpdate = null;
	}

	private void WarnClockMgrMissing()
	{
		long num = (long)TimeUtility.NowMillisecond;
		if (num - s_lastClockWarnMS >= 5000)
		{
			s_lastClockWarnMS = num;
			MJLog.LogError("计时器{0}取副本时钟失败: PausableClockMgr不存在, 倒计时已卡死!", ID, ELogModule.Dungeon);
		}
	}

	protected void ApplyTimerClock(long nowTimeMS, long runningTimeMS)
	{
		m_nowTimeMS = nowTimeMS;
		m_runningTimeMS = runningTimeMS;
	}

	public virtual void Init(int id, PlayTimerData initData, VarList initArgs = null)
	{
		ID = id;
		data = initData;
		ResetTime();
	}

	public virtual void ResetTime()
	{
		isRunning = false;
		isPaused = false;
		isStarted = false;
		m_startTimeMS = 0L;
		m_runningTimeMS = 0L;
		m_nowTimeMS = 0L;
		m_lastRunningTimeMS = 0L;
		m_dispatchUpdateMS = 0L;
		m_dispatchUIStart = false;
	}

	public virtual void Start(long startTimeMS = 0L)
	{
		ResetTime();
		isStarted = true;
		isPaused = false;
		isRunning = true;
		ApplyServerTime(startTimeMS);
		if (data.mode == EPlayTimerMode.CountDown && m_runningTimeMS >= data.totalTimeMS)
		{
			ResetTime();
			return;
		}
		CancelEvents();
		ListenEvents();
		if (m_startTimeMS < m_nowTimeMS)
		{
			DispatchStartUI();
		}
		m_OnStart?.Invoke(this);
	}

	public virtual void Resync(long startTimeMS)
	{
		if (!isStarted)
		{
			Start(startTimeMS);
			return;
		}
		ApplyServerTime(startTimeMS);
		if (data.mode == EPlayTimerMode.CountDown && m_runningTimeMS >= data.totalTimeMS)
		{
			Stop(0L);
		}
		else
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerUpdate, VarList.Get() < m_runningTimeMS);
		}
	}

	private void ApplyServerTime(long startTimeMS)
	{
		m_nowTimeMS = timerNowMS;
		m_startTimeMS = ((startTimeMS > 0) ? startTimeMS : m_nowTimeMS);
		m_runningTimeMS = m_nowTimeMS - m_startTimeMS;
		if (m_runningTimeMS < 0)
		{
			m_runningTimeMS = 0L;
		}
	}

	public virtual void Pause(bool pauseWorld = true)
	{
		if (isStarted && !isPaused && !data.ignoreWorldPause)
		{
			isPaused = true;
			m_OnPause?.Invoke(this);
		}
	}

	public virtual void Resume(bool resumeWorld = true)
	{
		if (isStarted && isPaused && !data.ignoreWorldPause)
		{
			isPaused = false;
			m_OnResume?.Invoke(this);
		}
	}

	public virtual void Stop(long runningTimeMS = 0L)
	{
		if (isStarted)
		{
			if (isPaused)
			{
				Resume();
			}
			isStarted = false;
			if (runningTimeMS > 0 && runningTimeMS != m_runningTimeMS)
			{
				m_runningTimeMS = runningTimeMS;
			}
			if (data.mode == EPlayTimerMode.CountDown && m_runningTimeMS > data.totalTimeMS)
			{
				m_runningTimeMS = data.totalTimeMS;
			}
			m_lastRunningTimeMS = m_runningTimeMS;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerStop, VarList.Get() < (int)data.mode < m_runningTimeMS);
			CancelEvents();
			m_OnStop?.Invoke(this);
		}
	}

	public void ResumeCountDownNow()
	{
		m_nowTimeMS = timerNowMS;
	}

	public void Update(float deltaTime)
	{
		if (data != null && isRunning && !isPaused && isStarted)
		{
			RefreshNow(timerNowMS);
			m_OnUpdate?.Invoke(this);
		}
	}

	protected virtual void RefreshNow(long newNowTimeMs)
	{
		long nowTimeMS = m_nowTimeMS;
		m_nowTimeMS = newNowTimeMs;
		if (m_nowTimeMS >= m_startTimeMS)
		{
			bool flag = nowTimeMS <= m_startTimeMS;
			m_runningTimeMS = newNowTimeMs - m_startTimeMS;
			if (flag && !m_dispatchUIStart)
			{
				DispatchStartUI();
			}
			if (newNowTimeMs < m_dispatchUpdateMS || newNowTimeMs - m_dispatchUpdateMS > data.dispatchIntervalMS)
			{
				m_dispatchUpdateMS = newNowTimeMs;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerUpdate, VarList.Get() < m_runningTimeMS);
			}
			if (data.mode == EPlayTimerMode.CountDown && m_runningTimeMS >= data.totalTimeMS)
			{
				Stop(0L);
			}
		}
	}

	protected virtual void ListenEvents()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryRealEnd, OnStoryEnd);
	}

	protected virtual void CancelEvents()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryRealEnd, OnStoryEnd);
	}

	protected virtual void OnServerTimeSync(EWorldEvent et, VarList args)
	{
		if (isStarted && isRunning && !isPaused)
		{
			long newNowTimeMs = timerNowMS;
			RefreshNow(newNowTimeMs);
		}
	}

	protected virtual void OnStoryStart(EStoryEvent et, VarList args)
	{
		Pause();
	}

	protected virtual void OnStoryEnd(EStoryEvent et, VarList args)
	{
		Resume();
	}

	protected virtual void DispatchStartUI()
	{
		m_dispatchUIStart = true;
	}
}
