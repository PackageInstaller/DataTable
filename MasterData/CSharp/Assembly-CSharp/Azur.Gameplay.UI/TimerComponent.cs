using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.UI;

public class TimerComponent : UIComponent, IUpdateSystem
{
	private Timer m_timer;

	private Dictionary<string, int> m_Name2TimerId = new Dictionary<string, int>();

	private HashSet<int> m_TimerId = new HashSet<int>();

	public double nowTime { get; private set; }

	public void AddTimer(string timerName, OnTimer cb, float interval = 0f)
	{
		if (m_timer == null)
		{
			m_timer = new Timer();
		}
		if (!m_Name2TimerId.TryGetValue(timerName, out var value) || !m_timer.Find(value))
		{
			m_Name2TimerId.set_Item(timerName, m_timer.Repeat(cb, interval, -1, timerName));
		}
	}

	public int AddTimer(OnTimer cb, float interval = 0f)
	{
		if (m_timer == null)
		{
			m_timer = new Timer();
		}
		int num = m_timer.Repeat(cb, interval);
		if (!m_TimerId.Add(num))
		{
			MJLog.LogError("TimerComponent: AddTimer failed, timerId already exists: {0}", num);
		}
		return num;
	}

	public void AddTimerOnce(string timerName, OnTimer cb, float interval, int count = 1)
	{
		if (m_timer == null)
		{
			m_timer = new Timer();
		}
		if (!m_Name2TimerId.TryGetValue(timerName, out var value) || !m_timer.Find(value))
		{
			m_Name2TimerId.set_Item(timerName, m_timer.Once(cb, interval, timerName));
		}
	}

	public int AddTimerOnce(OnTimer cb, float interval, int count = 1)
	{
		if (m_timer == null)
		{
			m_timer = new Timer();
		}
		int num = m_timer.Once(cb, interval);
		if (!m_TimerId.Add(num))
		{
			MJLog.LogError("TimerComponent: AddTimerOnce failed, timerId already exists: {0}", num);
		}
		return num;
	}

	public void PauseTimer(string timerName)
	{
		if (m_timer != null && (!m_Name2TimerId.TryGetValue(timerName, out var value) || m_timer.Find(value)))
		{
			m_timer.Pause(value);
		}
	}

	public void PauseTimer(int timerId)
	{
		if (m_timer != null && (!m_TimerId.Contains(timerId) || m_timer.Find(timerId)))
		{
			m_timer.Pause(timerId);
		}
	}

	public void ResumeTimer(string timerName)
	{
		if (m_timer != null && (!m_Name2TimerId.TryGetValue(timerName, out var value) || m_timer.Find(value)))
		{
			m_timer.Resume(value);
		}
	}

	public void ResumeTimer(int timerId)
	{
		if (m_timer != null && (!m_TimerId.Contains(timerId) || m_timer.Find(timerId)))
		{
			m_timer.Resume(timerId);
		}
	}

	public bool RemoveTimer(string timerName)
	{
		if (m_timer == null)
		{
			return false;
		}
		if (m_Name2TimerId.TryGetValue(timerName, out var value) && !m_timer.Find(value))
		{
			return false;
		}
		m_Name2TimerId.set_Item(timerName, 0);
		return m_timer.Stop(value);
	}

	public bool RemoveTimer(int timerId)
	{
		if (m_timer == null)
		{
			return false;
		}
		if (m_TimerId.Contains(timerId) && !m_timer.Find(timerId))
		{
			return false;
		}
		m_TimerId.Remove(timerId);
		return m_timer.Stop(timerId);
	}

	public bool FindTimer(string timerName)
	{
		if (m_timer == null)
		{
			return false;
		}
		if (m_Name2TimerId.TryGetValue(timerName, out var value))
		{
			return m_timer.Find(value);
		}
		return false;
	}

	public bool FindTimer(int timerId)
	{
		if (m_timer == null)
		{
			return false;
		}
		if (m_TimerId.Contains(timerId))
		{
			return m_timer.Find(timerId);
		}
		return false;
	}

	public void ClearTimer()
	{
		if (m_timer != null)
		{
			m_timer.Clear();
		}
		m_TimerId.Clear();
		m_Name2TimerId.Clear();
		nowTime = 0.0;
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_timer != null)
		{
			nowTime += deltaTime;
			m_timer.Update((float)nowTime);
		}
	}

	public override void OnReset()
	{
		ClearTimer();
		m_Name2TimerId.Clear();
		m_TimerId.Clear();
	}
}
