using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleMainPlayableTimer : UIModule
{
	protected const string ACTIVE_NORMAL_MODULE = "active_normal_module";

	protected const string ACTIVE_COUNTDOWN_MODULE = "active_countdown_module";

	protected const string ACTIVE_CHALLENGETIP_MODULE = "active_challengetip_module";

	protected const string ACTIVE_REALISTIC_MODULE = "active_realistic_module";

	protected GameObjectBinderWrapBool m_activeRealisticModule;

	protected const string ACTIVE_TIMER = "active_timer";

	protected GameObjectBinderWrapBool m_activeNormalModule;

	protected GameObjectBinderWrapBool m_activeCountdownModule;

	protected GameObjectBinderWrapBool m_activeChallengetipModule;

	protected GameObjectBinderWrapBool m_activeTimer;

	protected const string TIME_LIMIT_MODULE = "TimeLimitModule";

	protected const string RECT_NORMAL_TIMER = "rect_normal_timer";

	protected const string RECT_COUNTDOWN_TIMER = "rect_countdown_timer";

	protected const string RECT_REALISTIC_TIMER = "rect_realistic_timer";

	protected RectTransform m_rectRealisticTimer;

	protected const string RECT_TIMER = "rect_timer";

	protected RectTransform m_timeLimitModule;

	protected RectTransform m_rectNormalTimer;

	protected RectTransform m_rectCountdownTimer;

	protected RectTransform m_rectTimer;

	public const string MODULE_CONFIG_NAME = "moduleMainPlayableTimer";

	private ModuleWorldCommonTimerCountdown m_ModuleCountDownTimer;

	private ModuleWorldCommonTimerNormal m_ModuleNormalTimer;

	private ModuleWorldCommonTimerNormal m_ModuleRealisticTimer;

	private ModuleWorldCommonTimer m_ModuleTimer;

	private bool m_Visible;

	private EPlayTimerMode timerMode;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectRealisticTimer = bind.GetComponent<RectTransform>("rect_realistic_timer");
		m_activeRealisticModule = new GameObjectBinderWrapBool("active_realistic_module", bind);
		m_timeLimitModule = bind.GetComponent<RectTransform>("TimeLimitModule");
		m_rectNormalTimer = bind.GetComponent<RectTransform>("rect_normal_timer");
		m_rectCountdownTimer = bind.GetComponent<RectTransform>("rect_countdown_timer");
		m_rectTimer = bind.GetComponent<RectTransform>("rect_timer");
		m_activeNormalModule = new GameObjectBinderWrapBool("active_normal_module", bind);
		m_activeCountdownModule = new GameObjectBinderWrapBool("active_countdown_module", bind);
		m_activeChallengetipModule = new GameObjectBinderWrapBool("active_challengetip_module", bind);
		m_activeTimer = new GameObjectBinderWrapBool("active_timer", bind);
	}

	public override void Created()
	{
		m_ModuleCountDownTimer = AddModule<ModuleWorldCommonTimerCountdown, GameObject>(this, m_rectCountdownTimer?.gameObject);
		m_ModuleNormalTimer = AddModule<ModuleWorldCommonTimerNormal, GameObject>(this, m_rectNormalTimer?.gameObject);
		m_ModuleRealisticTimer = AddModuleMulti<ModuleWorldCommonTimerNormal, GameObject>(this, m_rectRealisticTimer.gameObject);
		m_ModuleTimer = AddModule<ModuleWorldCommonTimer, GameObject>(this, m_rectTimer?.gameObject);
	}

	public override void Destroy()
	{
		m_ModuleCountDownTimer = null;
		m_ModuleNormalTimer = null;
		m_ModuleRealisticTimer = null;
		m_ModuleTimer = null;
		m_Visible = false;
		timerMode = EPlayTimerMode.None;
		base.Destroy();
	}

	public override void OnShow()
	{
		RefreshVisible();
	}

	public override void SetOptions(UIModuleOptions options)
	{
		if (options is PlayableTimerUIOptions playableTimerUIOptions)
		{
			HandleTimerCommand(playableTimerUIOptions);
			ClassManager.Free(playableTimerUIOptions);
		}
	}

	private void HandleTimerCommand(PlayableTimerUIOptions cmdOpt)
	{
		switch (cmdOpt.command)
		{
		case PlayableTimerCommand.Init:
		{
			WorldCommonTimerUIOptions worldCommonTimerUIOptions = null;
			switch (cmdOpt.timerMode)
			{
			case EPlayTimerMode.CountDown:
			{
				WorldCommonTimerCountdownOptions worldCommonTimerCountdownOptions = ClassManager.Get<WorldCommonTimerCountdownOptions>();
				worldCommonTimerCountdownOptions.totalCountdownTime = cmdOpt.totalTimeMS;
				worldCommonTimerCountdownOptions.warnTime = cmdOpt.warnTimeMS;
				worldCommonTimerCountdownOptions.tipKey = cmdOpt.tipLangKey;
				worldCommonTimerUIOptions = worldCommonTimerCountdownOptions;
				break;
			}
			case EPlayTimerMode.Normal:
			case EPlayTimerMode.Normal_CountDown:
			case EPlayTimerMode.CountDownRealistic:
			{
				WorldCommonTimerNormalOptions worldCommonTimerNormalOptions = ClassManager.Get<WorldCommonTimerNormalOptions>();
				worldCommonTimerNormalOptions.mode = cmdOpt.timerMode;
				worldCommonTimerNormalOptions.totalCountdownTime = cmdOpt.totalTimeMS;
				worldCommonTimerUIOptions = worldCommonTimerNormalOptions;
				break;
			}
			case EPlayTimerMode.Timer:
				worldCommonTimerUIOptions = ClassManager.Get<WorldCommonTimerTimerOptions>();
				break;
			case EPlayTimerMode.Timer_CountDown:
			{
				WorldCommonTimerTimerCountDownOptions worldCommonTimerTimerCountDownOptions = ClassManager.Get<WorldCommonTimerTimerCountDownOptions>();
				worldCommonTimerTimerCountDownOptions.totalCountdownTime = cmdOpt.totalTimeMS;
				worldCommonTimerTimerCountDownOptions.warnTime = cmdOpt.warnTimeMS;
				worldCommonTimerUIOptions = worldCommonTimerTimerCountDownOptions;
				break;
			}
			}
			if (worldCommonTimerUIOptions != null)
			{
				timerMode = cmdOpt.timerMode;
				if (cmdOpt.timerMode == EPlayTimerMode.CountDown)
				{
					m_ModuleCountDownTimer?.SetOptions(worldCommonTimerUIOptions);
				}
				else
				{
					m_ModuleCountDownTimer?.StopTimer(0L);
				}
				if (cmdOpt.timerMode == EPlayTimerMode.Normal || cmdOpt.timerMode == EPlayTimerMode.Normal_CountDown)
				{
					m_ModuleNormalTimer?.SetOptions(worldCommonTimerUIOptions);
				}
				else
				{
					m_ModuleNormalTimer?.StopTimer(0L);
				}
				if (cmdOpt.timerMode == EPlayTimerMode.Timer || cmdOpt.timerMode == EPlayTimerMode.Timer_CountDown)
				{
					m_ModuleTimer?.SetOptions(worldCommonTimerUIOptions);
				}
				else
				{
					m_ModuleTimer?.StopTimer(0L);
				}
				if (cmdOpt.timerMode == EPlayTimerMode.CountDownRealistic)
				{
					m_ModuleRealisticTimer?.SetOptions(worldCommonTimerUIOptions);
				}
				else
				{
					m_ModuleRealisticTimer?.StopTimer(0L);
				}
				RefreshVisible();
			}
			break;
		}
		case PlayableTimerCommand.Start:
			StartTimer();
			break;
		case PlayableTimerCommand.Stop:
			StopTimer(cmdOpt.passedTimeMS);
			break;
		case PlayableTimerCommand.Pause:
			PauseTimer(cmdOpt.passedTimeMS);
			break;
		case PlayableTimerCommand.Resume:
			ResumeTimer(cmdOpt.passedTimeMS);
			break;
		case PlayableTimerCommand.SyncTime:
			SyncTimeFromTimer(cmdOpt.passedTimeMS);
			break;
		case PlayableTimerCommand.SetVisible:
			if (m_Visible != cmdOpt.visible)
			{
				m_Visible = cmdOpt.visible;
				RefreshVisible();
			}
			break;
		}
	}

	private void RefreshVisible()
	{
		m_activeChallengetipModule.Value = false;
		m_activeRealisticModule.Value = m_Visible && timerMode == EPlayTimerMode.CountDownRealistic;
		bool flag = m_Visible && timerMode != EPlayTimerMode.None;
		m_activeNormalModule.Value = flag && (timerMode == EPlayTimerMode.Normal || timerMode == EPlayTimerMode.Normal_CountDown);
		m_activeCountdownModule.Value = flag && timerMode == EPlayTimerMode.CountDown;
		m_activeTimer.Value = flag && (timerMode == EPlayTimerMode.Timer || timerMode == EPlayTimerMode.Timer_CountDown);
	}

	private void StartTimer()
	{
		bool flag = false;
		switch (timerMode)
		{
		case EPlayTimerMode.CountDown:
			m_ModuleCountDownTimer?.StartTimer();
			flag = true;
			break;
		case EPlayTimerMode.Normal:
		case EPlayTimerMode.Normal_CountDown:
			m_ModuleNormalTimer?.StartTimer();
			flag = true;
			break;
		case EPlayTimerMode.CountDownRealistic:
			m_ModuleRealisticTimer?.StartTimer();
			flag = true;
			break;
		case EPlayTimerMode.Timer:
		case EPlayTimerMode.Timer_CountDown:
			m_ModuleTimer?.StartTimer();
			flag = true;
			break;
		}
		if (flag)
		{
			m_activeNormalModule.Value = false;
			m_activeCountdownModule.Value = false;
			m_activeTimer.Value = false;
			m_activeRealisticModule.Value = false;
			m_Visible = true;
			RefreshVisible();
		}
	}

	private void StopTimer(long passedTimeMs)
	{
		switch (timerMode)
		{
		case EPlayTimerMode.CountDown:
			m_ModuleCountDownTimer?.StopTimer(passedTimeMs);
			break;
		case EPlayTimerMode.Normal:
		case EPlayTimerMode.Normal_CountDown:
			m_ModuleNormalTimer?.StopTimer(passedTimeMs);
			break;
		case EPlayTimerMode.CountDownRealistic:
			m_ModuleRealisticTimer?.StopTimer(passedTimeMs);
			break;
		case EPlayTimerMode.Timer:
		case EPlayTimerMode.Timer_CountDown:
			m_ModuleTimer?.StopTimer(passedTimeMs);
			break;
		}
	}

	private void PauseTimer(long passedTimeMs)
	{
		switch (timerMode)
		{
		case EPlayTimerMode.CountDown:
			m_ModuleCountDownTimer?.PauseTimer(passedTimeMs);
			break;
		case EPlayTimerMode.Normal:
		case EPlayTimerMode.Normal_CountDown:
			m_ModuleNormalTimer?.PauseTimer(passedTimeMs);
			break;
		case EPlayTimerMode.CountDownRealistic:
			m_ModuleRealisticTimer?.PauseTimer(passedTimeMs);
			break;
		case EPlayTimerMode.Timer:
		case EPlayTimerMode.Timer_CountDown:
			m_ModuleTimer?.PauseTimer(passedTimeMs);
			break;
		}
	}

	private void ResumeTimer(long passedTimeMs)
	{
		switch (timerMode)
		{
		case EPlayTimerMode.CountDown:
			m_ModuleCountDownTimer?.ResumeTimer(passedTimeMs);
			break;
		case EPlayTimerMode.Normal:
		case EPlayTimerMode.Normal_CountDown:
			m_ModuleNormalTimer?.ResumeTimer(passedTimeMs);
			break;
		case EPlayTimerMode.CountDownRealistic:
			m_ModuleRealisticTimer?.ResumeTimer(passedTimeMs);
			break;
		case EPlayTimerMode.Timer:
		case EPlayTimerMode.Timer_CountDown:
			m_ModuleTimer?.ResumeTimer(passedTimeMs);
			break;
		}
	}

	private void SyncTimeFromTimer(long passedTimeMs)
	{
		m_ModuleCountDownTimer?.SyncTimeFromTimer(passedTimeMs);
		m_ModuleNormalTimer?.SyncTimeFromTimer(passedTimeMs);
		m_ModuleRealisticTimer?.SyncTimeFromTimer(passedTimeMs);
		m_ModuleTimer?.SyncTimeFromTimer(passedTimeMs);
	}
}
