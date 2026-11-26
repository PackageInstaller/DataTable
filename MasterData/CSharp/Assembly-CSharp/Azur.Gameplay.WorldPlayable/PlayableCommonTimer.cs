using System;
using Azur.Gameplay.CommonTimer;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.UI;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableCommonTimer : WorldCommonTimer
{
	private bool m_Visible;

	public Action<WorldCommonTimerUIOptions> onDispatchInitUI;

	public Action<long> onDispatchUpdateUI;

	public Action onDispatchStart;

	public Action<long> onDispatchStop;

	public Action<long> onDispatchPause;

	public Action<long> onDispatchResume;

	public Action<bool> onDispatchSetVisible;

	public int belongPlayableId { get; private set; }

	public bool customUIModule { get; private set; }

	protected override ELogModule m_LogModule => ELogModule.Playable;

	public event Action OnTimerStart;

	public event Action OnCountdownFinish;

	public event Action<float> OnTimerStop;

	public event Action<float> OnTimerUpdate;

	public void SetTimerUiVisible(bool visible)
	{
		if (m_Visible != visible)
		{
			m_Visible = visible;
			DispatchSetTimerUIVisibleEvent();
		}
	}

	public void ClearAllTimerEvents()
	{
		OnTimerStart = null;
		OnTimerStop = null;
		OnTimerUpdate = null;
		OnCountdownFinish = null;
	}

	protected override void OnInit(WorldCommonTimerInitData initData)
	{
		if (initData is PlayableCommonTimerInitData playableCommonTimerInitData)
		{
			belongPlayableId = playableCommonTimerInitData.belongPlayableId;
			customUIModule = playableCommonTimerInitData.customUIModule;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		ClearAllTimerEvents();
		onDispatchInitUI = null;
		onDispatchUpdateUI = null;
		onDispatchStart = null;
		onDispatchStop = null;
		onDispatchPause = null;
		onDispatchResume = null;
		onDispatchSetVisible = null;
	}

	protected override void OnResetTimerConfig()
	{
		base.OnResetTimerConfig();
		belongPlayableId = 0;
		customUIModule = false;
	}

	protected override void OnResetTimerData()
	{
		m_Visible = false;
	}

	protected override void InitUIModule(bool isReInit)
	{
		if (!customUIModule)
		{
			DispatchInitTimerUIEvent();
		}
	}

	protected override void DisposeUIModule()
	{
		if (!customUIModule)
		{
			DispatchSetTimerUIVisibleEvent();
		}
	}

	protected override void OnRealStart()
	{
		OnTimerStart?.Invoke();
		m_Visible = true;
		DispatchSetTimerUIVisibleEvent();
	}

	protected override void OnStop()
	{
		if (mode.IsCountDown() && passedTimeMS >= totalTimeMS)
		{
			OnCountdownFinish?.Invoke();
		}
		float obj = (float)passedTimeMS / 1000f;
		OnTimerStop?.Invoke(obj);
	}

	protected override void OnTimeRefreshed(long preTimeMS)
	{
		float obj = (float)(m_NowTimeStampMS - preTimeMS) / 1000f;
		OnTimerUpdate?.Invoke(obj);
	}

	protected void DispatchInitTimerUIEvent()
	{
		onDispatchInitUI?.Invoke(GetUIModuleOptions());
	}

	protected override void DispatchTimerUpdateUIEvent()
	{
		onDispatchUpdateUI?.Invoke(passedTimeMS);
	}

	protected override void DispatchTimerStartEvent()
	{
		onDispatchStart?.Invoke();
	}

	protected override void DispatchTimerStopEvent()
	{
		onDispatchStop?.Invoke(passedTimeMS);
	}

	protected override void DispatchTimerPauseEvent()
	{
		onDispatchPause?.Invoke(passedTimeMS);
	}

	protected override void DispatchTimerResumeEvent()
	{
		onDispatchResume?.Invoke(passedTimeMS);
	}

	protected void DispatchSetTimerUIVisibleEvent()
	{
		onDispatchSetVisible?.Invoke(m_Visible);
	}
}
