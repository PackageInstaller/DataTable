using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.WorldElapse;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.UI;

public abstract class ModuleWorldCommonTimerBase : UIModule, IUpdateSystem
{
	protected bool m_IsPaused;

	protected long m_CurTime;

	public abstract EPlayTimerMode timerMode { get; }

	public bool isRunning { get; protected set; }

	public override void Created()
	{
		InitDataFromOption();
	}

	public override void Destroy()
	{
		ResetTimerData();
		ResetConfigData();
		base.Destroy();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshUIDisplay();
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (newOptions is WorldCommonTimerUIOptions worldCommonTimerUIOptions && worldCommonTimerUIOptions.timerMode == timerMode)
		{
			if (options != null)
			{
				ClassManager.Free(options);
				options = null;
			}
			ResetConfigData();
			base.SetOptions(newOptions);
			InitDataFromOption();
			ResetTimerData();
			EUIStatus eUIStatus = status;
			if (eUIStatus == EUIStatus.Showed || eUIStatus == EUIStatus.Opened)
			{
				RefreshUIDisplay();
			}
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (isRunning && !m_IsPaused && !AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			SetCurTime(m_CurTime + (long)(deltaTime * 1000f));
			RefreshUIDisplay();
		}
	}

	protected abstract void InitDataFromOption();

	protected abstract void ResetConfigData();

	protected virtual void ResetTimerData()
	{
		m_CurTime = 0L;
		isRunning = false;
		m_IsPaused = false;
	}

	protected abstract void RefreshUIDisplay();

	protected abstract void SetCurTime(long curTime);

	public virtual void SyncTimeFromTimer(long newTimeMS)
	{
		if (isRunning && newTimeMS > m_CurTime)
		{
			SetCurTime(newTimeMS);
			RefreshUIDisplay();
		}
	}

	public virtual void StartTimer()
	{
		ResetTimerData();
		isRunning = true;
		SetCurTime(m_CurTime);
		RefreshUIDisplay();
	}

	public virtual void StopTimer(long newTimeMS)
	{
		isRunning = false;
		SetCurTime(newTimeMS);
		RefreshUIDisplay();
	}

	public virtual void PauseTimer(long newTimeMS)
	{
		if (!m_IsPaused && isRunning)
		{
			m_IsPaused = true;
			SetCurTime(newTimeMS);
			RefreshUIDisplay();
		}
	}

	public virtual void ResumeTimer(long newTimeMS)
	{
		if (m_IsPaused && isRunning)
		{
			m_IsPaused = false;
			SetCurTime(newTimeMS);
			RefreshUIDisplay();
		}
	}
}
