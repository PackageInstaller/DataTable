using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Tick;

public class TimerMap
{
	private List<Timer> m_timerList = new List<Timer>();

	private List<Timer> m_tempList = new List<Timer>();

	private List<int> m_finishList = new List<int>();

	public Action<int> onTimeUp;

	public Action<int> onAddTimer;

	public Action<int> onRemoveTimer;

	~TimerMap()
	{
		int i = 0;
		for (; i < m_timerList.Count; i++)
		{
			m_timerList.get_Item(i).Release();
		}
		m_timerList.Clear();
		onTimeUp = null;
	}

	public bool HasTimer(int _1)
	{
		return GetTimer(_1) != null;
	}

	public Timer GetTimer(int _1)
	{
		for (int i = 0; i < m_timerList.Count; i++)
		{
			if (m_timerList.get_Item(i).id == _1)
			{
				return m_timerList.get_Item(i);
			}
		}
		return null;
	}

	public Timer GetTimerForce(int _1)
	{
		Timer timer = GetTimer(_1);
		if (timer == null)
		{
			timer = Singleton<ClassPoolManager>.Instance.Fetch<Timer>();
			timer.id = _1;
			m_timerList.Add(timer);
			if (onAddTimer != null)
			{
				onAddTimer(_1);
			}
		}
		return timer;
	}

	private void RemoveTimer(int _1)
	{
		for (int i = 0; i < m_timerList.Count; i++)
		{
			Timer timer = m_timerList.get_Item(i);
			if (timer.id == _1)
			{
				if (onRemoveTimer != null)
				{
					onRemoveTimer(_1);
				}
				timer.Release();
				m_timerList.RemoveAt(i);
			}
		}
	}

	public void Start(int _1, float _1, Action _1 = null)
	{
		GetTimerForce(_1).Start(_1, _1);
	}

	public void Stop(int _1)
	{
		Timer timer = GetTimer(_1);
		if (timer != null)
		{
			timer.Stop();
			RemoveTimer(_1);
		}
	}

	public void Pause(int _1)
	{
		GetTimer(_1)?.Pause();
	}

	public void Resume(int _1)
	{
		GetTimer(_1)?.Resume();
	}

	public void Finish(int _1)
	{
		GetTimer(_1)?.Finish();
	}

	public bool IsActive(int _1)
	{
		return GetTimer(_1)?.isActive ?? false;
	}

	public float CurTime(int _1)
	{
		return GetTimer(_1)?.curTime ?? 0f;
	}

	public float TarTime(int _1)
	{
		return GetTimer(_1)?.targetTime ?? 0f;
	}

	public float LeftTime(int _1)
	{
		return GetTimer(_1)?.leftTime ?? 0f;
	}

	public void Tick(float _1)
	{
		m_tempList.AddRange(m_timerList);
		foreach (Timer temp in m_tempList)
		{
			if (temp != null)
			{
				temp.Tick(_1);
				if (temp.isFinished && !m_finishList.Contains(temp.id))
				{
					m_finishList.Add(temp.id);
				}
			}
		}
		m_tempList.Clear();
		if (m_finishList.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < m_finishList.Count; i++)
		{
			try
			{
				if (onTimeUp != null)
				{
					onTimeUp(m_finishList.get_Item(i));
				}
			}
			catch
			{
			}
			RemoveTimer(m_finishList.get_Item(i));
		}
		m_finishList.Clear();
	}
}
