using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableTimerComponent : PlayableUnitUIComponent
{
	private PlayableCommonTimerInitData m_TimerInitData;

	protected override EPlayableUIModule UIModule => EPlayableUIModule.Timer;

	public override bool removeWhenPlayableNodeDispose => true;

	public PlayableCommonTimer timer { get; private set; }

	protected override void OnCreate()
	{
		base.OnCreate();
		m_TimerInitData = ClassManager.Get<PlayableCommonTimerInitData>();
		m_TimerInitData.belongPlayableId = playableUnit.id;
		if (timer == null)
		{
			PlayableCommonTimer playableCommonTimer = (timer = ClassManager.Get<PlayableCommonTimer>());
		}
		WireTimerDelegates();
	}

	protected override void OnDispose()
	{
		if (timer != null)
		{
			ClearTimerDelegates();
			timer.ClearAllTimerEvents();
			ClassManager.Free(timer);
			timer = null;
		}
		if (m_TimerInitData != null)
		{
			ClassManager.Free(m_TimerInitData);
			m_TimerInitData = null;
		}
		base.OnDispose();
	}

	protected override void OnUpdate(float deltaTime)
	{
		timer?.Update(deltaTime);
	}

	public override void OnPlayableStop()
	{
		if (timer != null)
		{
			timer.SetTimerUiVisible(visible: false);
			timer.Stop(0L);
		}
		base.OnPlayableStop();
	}

	public void InitTimer(EPlayTimerMode mode, float totalTime = 0f, float warnTime = 0f, string tipLangKey = null, bool useServerTimeSync = false)
	{
		if (mode == EPlayTimerMode.None || (mode.IsCountDown() && totalTime <= 0f))
		{
			MJLog.LogError("玩法计时器组件初始化失败,参数不合法,计时器模式{0},总时长{1}", mode, totalTime, ELogModule.Playable);
		}
		else if (timer != null)
		{
			if (timer.isRunning)
			{
				timer.Stop(0L);
			}
			m_TimerInitData.timerMode = mode;
			m_TimerInitData.totalTime = (long)(totalTime * 1000f);
			m_TimerInitData.warnTime = (long)(warnTime * 1000f);
			m_TimerInitData.tipLangKey = tipLangKey;
			m_TimerInitData.useServerTimeSync = useServerTimeSync;
			timer.Init(m_TimerInitData);
		}
	}

	public void StartTimer()
	{
		if (timer != null)
		{
			if (timer.isRunning)
			{
				timer.Stop(0L);
			}
			timer.Run(0L, 0L);
		}
	}

	public void StopTimer()
	{
		timer?.Stop(0L);
	}

	public void InterruptTimer()
	{
		if (timer != null)
		{
			timer.SetTimerUiVisible(visible: false);
			timer.Interrupt();
		}
	}

	public void PauseTimer()
	{
		timer?.Pause(0L);
	}

	public void ResumeTimer()
	{
		timer?.Resume(0L);
	}

	public void SetTimerUIVisible(bool visible)
	{
		timer?.SetTimerUiVisible(visible);
	}

	public void RegisterOnTimerStart(Action action)
	{
		if (timer != null)
		{
			timer.OnTimerStart -= action;
			timer.OnTimerStart += action;
		}
	}

	public void UnregisterOnTimerStart(Action action)
	{
		if (timer != null)
		{
			timer.OnTimerStart -= action;
		}
	}

	public void RegisterOnCountdownFinish(Action action)
	{
		if (timer != null)
		{
			timer.OnCountdownFinish -= action;
			timer.OnCountdownFinish += action;
		}
	}

	public void UnregisterOnCountdownFinish(Action action)
	{
		if (timer != null)
		{
			timer.OnCountdownFinish -= action;
		}
	}

	public void RegisterOnTimerStop(Action<float> action)
	{
		if (timer != null)
		{
			timer.OnTimerStop -= action;
			timer.OnTimerStop += action;
		}
	}

	public void UnregisterOnTimerStop(Action<float> action)
	{
		if (timer != null)
		{
			timer.OnTimerStop -= action;
		}
	}

	public void RegisterOnTimerUpdate(Action<float> action)
	{
		if (timer != null)
		{
			timer.OnTimerUpdate -= action;
			timer.OnTimerUpdate += action;
		}
	}

	public void UnregisterOnTimerUpdate(Action<float> action)
	{
		if (timer != null)
		{
			timer.OnTimerUpdate -= action;
		}
	}

	private void WireTimerDelegates()
	{
		if (timer == null)
		{
			return;
		}
		timer.onDispatchInitUI = (WorldCommonTimerUIOptions options) =>
		{
			PlayableTimerUIOptions playableTimerUIOptions = ClassManager.Get<PlayableTimerUIOptions>();
			playableTimerUIOptions.command = PlayableTimerCommand.Init;
			if (options is WorldCommonTimerCountdownOptions worldCommonTimerCountdownOptions)
			{
				playableTimerUIOptions.timerMode = EPlayTimerMode.CountDown;
				playableTimerUIOptions.totalTimeMS = worldCommonTimerCountdownOptions.totalCountdownTime;
				playableTimerUIOptions.warnTimeMS = worldCommonTimerCountdownOptions.warnTime;
				playableTimerUIOptions.tipLangKey = worldCommonTimerCountdownOptions.tipKey;
			}
			else if (options is WorldCommonTimerNormalOptions worldCommonTimerNormalOptions)
			{
				playableTimerUIOptions.timerMode = worldCommonTimerNormalOptions.timerMode;
				playableTimerUIOptions.totalTimeMS = worldCommonTimerNormalOptions.totalCountdownTime;
			}
			else if (options is WorldCommonTimerTimerCountDownOptions worldCommonTimerTimerCountDownOptions)
			{
				playableTimerUIOptions.timerMode = EPlayTimerMode.Timer_CountDown;
				playableTimerUIOptions.totalTimeMS = worldCommonTimerTimerCountDownOptions.totalCountdownTime;
				playableTimerUIOptions.warnTimeMS = worldCommonTimerTimerCountDownOptions.warnTime;
			}
			else if (options is WorldCommonTimerTimerOptions)
			{
				playableTimerUIOptions.timerMode = EPlayTimerMode.Timer;
			}
			UpdateModuleData(playableTimerUIOptions);
			if (options != null)
			{
				ClassManager.Free(options);
			}
		};
		timer.onDispatchStart = () =>
		{
			PlayableTimerUIOptions playableTimerUIOptions = ClassManager.Get<PlayableTimerUIOptions>();
			playableTimerUIOptions.command = PlayableTimerCommand.Start;
			UpdateModuleData(playableTimerUIOptions);
		};
		timer.onDispatchUpdateUI = (long passedTimeMS) =>
		{
			PlayableTimerUIOptions playableTimerUIOptions = ClassManager.Get<PlayableTimerUIOptions>();
			playableTimerUIOptions.command = PlayableTimerCommand.SyncTime;
			playableTimerUIOptions.passedTimeMS = passedTimeMS;
			UpdateModuleData(playableTimerUIOptions);
		};
		timer.onDispatchStop = (long passedTimeMS) =>
		{
			PlayableTimerUIOptions playableTimerUIOptions = ClassManager.Get<PlayableTimerUIOptions>();
			playableTimerUIOptions.command = PlayableTimerCommand.Stop;
			playableTimerUIOptions.passedTimeMS = passedTimeMS;
			UpdateModuleData(playableTimerUIOptions);
		};
		timer.onDispatchPause = (long passedTimeMS) =>
		{
			PlayableTimerUIOptions playableTimerUIOptions = ClassManager.Get<PlayableTimerUIOptions>();
			playableTimerUIOptions.command = PlayableTimerCommand.Pause;
			playableTimerUIOptions.passedTimeMS = passedTimeMS;
			UpdateModuleData(playableTimerUIOptions);
		};
		timer.onDispatchResume = (long passedTimeMS) =>
		{
			PlayableTimerUIOptions playableTimerUIOptions = ClassManager.Get<PlayableTimerUIOptions>();
			playableTimerUIOptions.command = PlayableTimerCommand.Resume;
			playableTimerUIOptions.passedTimeMS = passedTimeMS;
			UpdateModuleData(playableTimerUIOptions);
		};
		timer.onDispatchSetVisible = (bool visible) =>
		{
			PlayableTimerUIOptions playableTimerUIOptions = ClassManager.Get<PlayableTimerUIOptions>();
			playableTimerUIOptions.command = PlayableTimerCommand.SetVisible;
			playableTimerUIOptions.visible = visible;
			UpdateModuleData(playableTimerUIOptions);
		};
	}

	private void ClearTimerDelegates()
	{
		if (timer != null)
		{
			timer.onDispatchInitUI = null;
			timer.onDispatchUpdateUI = null;
			timer.onDispatchStart = null;
			timer.onDispatchStop = null;
			timer.onDispatchPause = null;
			timer.onDispatchResume = null;
			timer.onDispatchSetVisible = null;
		}
	}
}
