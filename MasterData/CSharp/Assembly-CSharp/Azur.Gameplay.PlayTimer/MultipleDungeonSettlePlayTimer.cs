using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Dungeon.MultipleComponent;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.PlayTimer;

public class MultipleDungeonSettlePlayTimer : BasePlayTimer
{
	private long m_endTimeMS;

	private long m_countdownDurationMS;

	private long m_lastDispatchUpdateMS;

	private bool m_uiRevealed;

	public long endTimeMS => m_endTimeMS;

	public long remainTimeMS => Math.Max(0L, m_endTimeMS - nowClockMS);

	public static MultipleDungeonSettlePlayTimer CreateOrGet(PlayTimerManager manager)
	{
		if (manager == null)
		{
			return null;
		}
		if (manager.GetTimer(EPlayTimerType.MultipleDungeonSettle) is MultipleDungeonSettlePlayTimer result)
		{
			return result;
		}
		PlayTimerData playTimerData = ClassManager.Get<PlayTimerData>();
		return manager.CreateTimer(EPlayTimerType.MultipleDungeonSettle, playTimerData) as MultipleDungeonSettlePlayTimer;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_endTimeMS = 0L;
		m_countdownDurationMS = 0L;
		m_lastDispatchUpdateMS = 0L;
		m_uiRevealed = false;
	}

	public void StartByEndTime(ulong endTimeMs, bool deferUI = false)
	{
		if (endTimeMs == 0L)
		{
			return;
		}
		EnsureTimerData();
		ApplyTableConfig();
		m_endTimeMS = (long)endTimeMs;
		RebuildCountdownDuration();
		if (m_countdownDurationMS <= 0)
		{
			MultipleCampaignRewardComponent.OnSettleCountdownExpired((ulong)m_endTimeMS);
			return;
		}
		m_uiRevealed = !deferUI;
		if (m_uiRevealed)
		{
			OpenUI();
		}
		base.Start(nowClockMS);
		if (m_uiRevealed)
		{
			DispatchStartUI();
		}
	}

	public void TryRevealUI()
	{
		if (m_endTimeMS <= 0 || !isStarted || (m_uiRevealed && UIManager.IsPageShowed("pageCommonDungeonTimer")))
		{
			return;
		}
		RebuildCountdownDuration();
		if (m_countdownDurationMS <= 0)
		{
			Stop(m_countdownDurationMS);
			return;
		}
		long num = nowClockMS;
		long num2 = Math.Max(0L, m_endTimeMS - num);
		long num3 = m_countdownDurationMS - num2;
		if (num3 < 0)
		{
			num3 = 0L;
		}
		else if (num3 > m_countdownDurationMS)
		{
			num3 = m_countdownDurationMS;
		}
		m_uiRevealed = true;
		ApplyTimerClock(num, num3);
		m_lastDispatchUpdateMS = 0L;
		OpenUI();
		DispatchStartUI();
	}

	public void SyncEndTime(ulong endTimeMs)
	{
		if (endTimeMs == 0L)
		{
			return;
		}
		m_endTimeMS = (long)endTimeMs;
		if (!isStarted)
		{
			return;
		}
		RebuildCountdownDuration();
		if (m_countdownDurationMS <= 0)
		{
			Stop(m_countdownDurationMS);
			return;
		}
		ApplyTimerClock(nowClockMS, 0L);
		m_lastDispatchUpdateMS = 0L;
		if (m_uiRevealed)
		{
			OpenUI();
			DispatchStartUI();
		}
	}

	public override void Start(long startTimeMS = 0L)
	{
		if (m_endTimeMS > 0)
		{
			OpenUI();
			base.Start(startTimeMS);
			DispatchStartUI();
		}
	}

	public override void Stop(long runningTimeMS = 0L)
	{
		if (isStarted)
		{
			bool num = remainTimeMS <= 0 || (m_countdownDurationMS > 0 && runningTimeMS >= m_countdownDurationMS);
			base.Stop(runningTimeMS);
			CloseUI();
			if (num)
			{
				MultipleCampaignRewardComponent.OnSettleCountdownExpired((ulong)m_endTimeMS);
			}
		}
	}

	public void Cancel()
	{
		if (isStarted)
		{
			base.Stop(0L);
		}
		CloseUI();
		m_endTimeMS = 0L;
		m_countdownDurationMS = 0L;
		m_lastDispatchUpdateMS = 0L;
		m_uiRevealed = false;
	}

	protected override void RefreshNow(long newNowTimeMs)
	{
		if (m_endTimeMS <= 0)
		{
			base.RefreshNow(newNowTimeMs);
		}
		else if (isStarted && isRunning && !isPaused)
		{
			long num = Math.Max(0L, m_endTimeMS - newNowTimeMs);
			long num2 = m_countdownDurationMS - num;
			if (num2 < 0)
			{
				num2 = 0L;
			}
			else if (num2 > m_countdownDurationMS)
			{
				num2 = m_countdownDurationMS;
			}
			ApplyTimerClock(newNowTimeMs, num2);
			if (m_uiRevealed && newNowTimeMs - m_lastDispatchUpdateMS > data.dispatchIntervalMS)
			{
				m_lastDispatchUpdateMS = newNowTimeMs;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerUpdate, VarList.Get() < num2);
			}
			if (num <= 0)
			{
				Stop(m_countdownDurationMS);
			}
		}
	}

	protected override void DispatchStartUI()
	{
		VarList varList = VarList.Get() < (int)data.mode < data.totalTimeMS < data.warnTimeMS;
		if (!string.IsNullOrEmpty(data.tipLangKey))
		{
			varList = varList < data.tipLangKey;
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerStart, varList);
	}

	private void EnsureTimerData()
	{
		if (data == null)
		{
			data = ClassManager.Get<PlayTimerData>();
			ApplyTableConfig();
		}
	}

	private void ApplyTableConfig()
	{
		if (data != null)
		{
			data.mode = EPlayTimerMode.CountDown;
			data.warnTimeMS = (long)TDGameTable.QueryInt(ConstType.CRISISCRUSADE_RESULT_COUNTDOWN_WARN, 10) * 1000L;
			data.tipLangKey = string.Empty;
			data.dispatchIntervalMS = 10;
		}
	}

	private void RebuildCountdownDuration()
	{
		m_countdownDurationMS = Math.Max(0L, m_endTimeMS - nowClockMS);
		data.totalTimeMS = m_countdownDurationMS;
	}

	private void OpenUI()
	{
		PageCommonDungeonTimerOption pageCommonDungeonTimerOption = ClassManager.Get<PageCommonDungeonTimerOption>();
		DungeonTimerCountdownOption moduleOption = BuildCountdownUIOptions();
		pageCommonDungeonTimerOption.moduleOption = moduleOption;
		if (!UIManager.IsPageShowed("pageCommonDungeonTimer"))
		{
			UIManager.Open<PageCommonDungeonTimer>(pageCommonDungeonTimerOption);
		}
		else
		{
			UIManager.GetPage("pageCommonDungeonTimer")?.SetOptions(pageCommonDungeonTimerOption);
		}
	}

	private DungeonTimerCountdownOption BuildCountdownUIOptions()
	{
		DungeonTimerCountdownOption dungeonTimerCountdownOption = ClassManager.Get<DungeonTimerCountdownOption>();
		dungeonTimerCountdownOption.tipKey = data.tipLangKey;
		dungeonTimerCountdownOption.warnTime = data.warnTimeMS;
		dungeonTimerCountdownOption.totalCountdownTime = data.totalTimeMS;
		dungeonTimerCountdownOption.warnSfx = "Play_SFX_System_UI_CrisisHunt_Countdown";
		return dungeonTimerCountdownOption;
	}

	private void CloseUI()
	{
		BasePlayTimer basePlayTimer = AzurWorld.PlayTimerManager?.GetTimer(EPlayTimerType.Dungeon);
		if (basePlayTimer == null || !basePlayTimer.isStarted)
		{
			UIManager.Close<PageCommonDungeonTimer>();
		}
	}
}
