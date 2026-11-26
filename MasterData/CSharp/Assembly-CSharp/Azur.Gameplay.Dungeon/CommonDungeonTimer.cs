using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.WorldElapse;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.ProtoID;

namespace Azur.Gameplay.Dungeon;

public class CommonDungeonTimer : IClass
{
	public enum ETimerMode
	{
		None,
		Normal,
		CountDown
	}

	public const int REFRESH_EVENT_DISPATCH_INTERVAL_MS = 10;

	private long m_TotalTimeMS;

	private long m_WarnTimeMS;

	private string m_TipLangKey;

	private bool m_SendDungeonStartMsg;

	private long m_StartTimeStampMS;

	private long m_NowTimeStampMS;

	private long m_PauseTimeStampMS;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public ETimerMode mode { get; private set; }

	public long nowTimeMS { get; private set; }

	public bool isRunning { get; private set; }

	public bool isWaitForStart
	{
		get
		{
			if (hasStarted)
			{
				return m_NowTimeStampMS < m_StartTimeStampMS;
			}
			return false;
		}
	}

	public bool hasStarted { get; private set; }

	public bool m_IsPaused { get; private set; }

	public void OnReset()
	{
		Stop(0L);
		HandleEventListeners(isAdd: false);
		ResetTimerData();
		mode = ETimerMode.None;
		m_TotalTimeMS = 0L;
		m_WarnTimeMS = 0L;
		m_TipLangKey = null;
	}

	public DungeonTimerUIOptions GetUIModuleOptions()
	{
		if (mode == ETimerMode.CountDown)
		{
			DungeonTimerCountdownOption dungeonTimerCountdownOption = ClassManager.Get<DungeonTimerCountdownOption>();
			dungeonTimerCountdownOption.tipKey = m_TipLangKey;
			dungeonTimerCountdownOption.warnTime = m_WarnTimeMS;
			dungeonTimerCountdownOption.totalCountdownTime = m_TotalTimeMS;
			return dungeonTimerCountdownOption;
		}
		if (mode == ETimerMode.Normal)
		{
			return ClassManager.Get<DungeonTimerNormalOption>();
		}
		return null;
	}

	public void Init(ETimerMode timerMode, long totalTime = 0L, long warnTime = 0L, string tipLangKey = null)
	{
		mode = timerMode;
		m_TotalTimeMS = totalTime;
		m_WarnTimeMS = warnTime;
		m_TipLangKey = tipLangKey;
	}

	public void Start(bool sendDungeonStartMsg = true, long specificStartTimeStamp = 0L, long deductTimeMs = 0L)
	{
		if (hasStarted)
		{
			return;
		}
		ResetTimerData();
		hasStarted = true;
		CheckPause();
		m_SendDungeonStartMsg = sendDungeonStartMsg;
		isRunning = !AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld);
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
			nowTimeMS = 0L;
		}
		else
		{
			nowTimeMS = num;
		}
		if (mode == ETimerMode.CountDown && nowTimeMS >= m_TotalTimeMS)
		{
			ResetTimerData();
			return;
		}
		HandleEventListeners(isAdd: true);
		if (num >= 0)
		{
			OnPassStartStamp();
		}
	}

	public void Pause()
	{
		if (hasStarted)
		{
			AzurWorld.WorldElapseMgr.PauseWorld(ETimePauseTypeFlag.Story);
			m_IsPaused = true;
		}
	}

	public void Resume()
	{
		if (hasStarted)
		{
			m_IsPaused = false;
			AzurWorld.WorldElapseMgr.ResumeWorld(ETimePauseTypeFlag.Story);
		}
	}

	public void Stop(long specificNowTimeMS = 0L)
	{
		if (!hasStarted)
		{
			return;
		}
		if (!isRunning)
		{
			Resume();
		}
		hasStarted = false;
		if (specificNowTimeMS > 0 && specificNowTimeMS != nowTimeMS)
		{
			nowTimeMS = specificNowTimeMS;
			if (mode == ETimerMode.CountDown && nowTimeMS > m_TotalTimeMS)
			{
				nowTimeMS = m_TotalTimeMS;
			}
		}
		VarList varList = VarList.Get() < (int)mode < nowTimeMS;
		HandleEventListeners(isAdd: false);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerStop, varList);
		ResetTimerData();
	}

	public void Update(float deltaTime)
	{
		if (isRunning && hasStarted && !m_IsPaused)
		{
			RefreshNowTime(m_NowTimeStampMS + (int)(deltaTime * 1000f));
		}
	}

	private void OnPassStartStamp()
	{
		VarList varList = VarList.Get() < (int)mode < m_TotalTimeMS < m_WarnTimeMS;
		if (m_TipLangKey != null)
		{
			varList = varList < m_TipLangKey;
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerStart, varList);
		if (m_SendDungeonStartMsg)
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoStartDungeonClientOk);
		}
	}

	private void ResetTimerData()
	{
		m_IsPaused = false;
		nowTimeMS = 0L;
		isRunning = false;
		hasStarted = false;
		m_StartTimeStampMS = 0L;
		m_NowTimeStampMS = 0L;
		m_PauseTimeStampMS = 0L;
		m_SendDungeonStartMsg = false;
	}

	private void RefreshNowTime(long newTimeMS)
	{
		long nowTimeStampMS = m_NowTimeStampMS;
		m_NowTimeStampMS = newTimeMS;
		if (m_NowTimeStampMS >= m_StartTimeStampMS)
		{
			long num = 0L;
			if (nowTimeStampMS < m_StartTimeStampMS)
			{
				num = m_NowTimeStampMS - m_StartTimeStampMS;
				nowTimeMS += num;
				OnPassStartStamp();
			}
			else
			{
				num = m_NowTimeStampMS - nowTimeStampMS;
				nowTimeMS += num;
			}
			if (num > 10)
			{
				VarList varList = VarList.Get() < nowTimeMS;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerUpdate, varList);
			}
			if (mode == ETimerMode.CountDown && nowTimeMS >= m_TotalTimeMS)
			{
				nowTimeMS = m_TotalTimeMS;
				VarList varList2 = VarList.Get() < nowTimeMS;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerUpdate, varList2);
				Stop(0L);
			}
		}
	}

	private void OnServerTimeSync(EWorldEvent et, VarList data)
	{
		if (hasStarted && isRunning && !m_IsPaused)
		{
			long newTimeMS = (long)TimeUtility.NowMillisecond;
			RefreshNowTime(newTimeMS);
		}
	}

	private void OnPauseWorld(EWorldEvent et, VarList data)
	{
		if (et == EWorldEvent.EPauseWorld && isRunning && hasStarted)
		{
			m_PauseTimeStampMS = data.GetLong(0);
			RefreshNowTime(m_PauseTimeStampMS);
			isRunning = false;
		}
	}

	private void OnResumeWorld(EWorldEvent et, VarList data)
	{
		if (et == EWorldEvent.EResumeWorld && !isRunning && hasStarted)
		{
			isRunning = true;
			long nowTimeStampMS = data.GetLong(0);
			m_NowTimeStampMS = nowTimeStampMS;
		}
	}

	private void HandleEventListeners(bool isAdd)
	{
		if (isAdd)
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EPauseWorld, OnPauseWorld);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EResumeWorld, OnResumeWorld);
			EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryStart, OnStoryStart);
			EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryRealEnd, OnStoryEnd);
		}
		else
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EPauseWorld, OnPauseWorld);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EResumeWorld, OnResumeWorld);
			EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryStart, OnStoryStart);
			EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryRealEnd, OnStoryEnd);
		}
	}

	private void OnTimelinePlayNtf(int msgid, object protodata)
	{
	}

	private void OnStoryStart(EStoryEvent id, VarList args)
	{
		Pause();
	}

	private void OnStoryEnd(EStoryEvent id, VarList args)
	{
		Resume();
	}

	private void CheckPause()
	{
		if (AzurWorld.StoryMgr.IsPlaying)
		{
			Pause();
		}
		else
		{
			Resume();
		}
	}
}
