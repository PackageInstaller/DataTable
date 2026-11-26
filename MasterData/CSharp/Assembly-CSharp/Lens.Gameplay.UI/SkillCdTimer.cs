using System;
using Azur.Gameplay.Core.Play;

namespace Lens.Gameplay.UI;

public class SkillCdTimer
{
	private const float UPDATE_INTERVAL = 0.05f;

	private int m_timerId = -1;

	private OnTimer m_onTimerCallback;

	public void StartTimer()
	{
		if (m_timerId > 0)
		{
			TimerMgr.instance.Stop(m_timerId);
		}
		m_timerId = TimerMgr.instance.Repeat(OnTimerCallback, 0.05f);
	}

	private void OnTimerCallback(float deltaTime)
	{
		m_onTimerCallback?.Invoke(deltaTime);
	}

	public void RegisterTimerCallback(OnTimer callback)
	{
		m_onTimerCallback = (OnTimer)Delegate.Combine(m_onTimerCallback, callback);
	}

	public void UnRegisterTimerCallback(OnTimer callback)
	{
		m_onTimerCallback = (OnTimer)Delegate.Remove(m_onTimerCallback, callback);
	}

	public void StopTimer()
	{
		if (m_timerId > 0)
		{
			TimerMgr.instance.Stop(m_timerId);
		}
		m_timerId = -1;
		m_onTimerCallback = null;
	}
}
