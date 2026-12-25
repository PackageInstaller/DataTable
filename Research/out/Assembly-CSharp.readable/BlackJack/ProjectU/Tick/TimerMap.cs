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

	public bool HasTimer(int p1)
	{
		return GetTimer(p1) != null;
	}

	public Timer GetTimer(int p1)
	{
		for (int i = 0; i < m_timerList.Count; i++)
		{
			if (m_timerList.get_Item(i).id == p1)
			{
				return m_timerList.get_Item(i);
			}
		}
		return null;
	}

	public Timer GetTimerForce(int p1)
	{
		Timer timer = GetTimer(p1);
		if (timer == null)
		{
			timer = Singleton<ClassPoolManager>.Instance.Fetch<Timer>();
			timer.id = p1;
			m_timerList.Add(timer);
			if (onAddTimer != null)
			{
				onAddTimer(p1);
			}
		}
		return timer;
	}

	private void RemoveTimer(int p1)
	{
		for (int i = 0; i < m_timerList.Count; i++)
		{
			Timer timer = m_timerList.get_Item(i);
			if (timer.id == p1)
			{
				if (onRemoveTimer != null)
				{
					onRemoveTimer(p1);
				}
				timer.Release();
				m_timerList.RemoveAt(i);
			}
		}
	}

	public void Start(int p1, float p2, Action p3 = null)
	{
		GetTimerForce(p1).Start(p2, p3);
	}

	public void Stop(int p1)
	{
		Timer timer = GetTimer(p1);
		if (timer != null)
		{
			timer.Stop();
			RemoveTimer(p1);
		}
	}

	public void Pause(int p1)
	{
		GetTimer(p1)?.Pause();
	}

	public void Resume(int p1)
	{
		GetTimer(p1)?.Resume();
	}

	public void Finish(int p1)
	{
		GetTimer(p1)?.Finish();
	}

	public bool IsActive(int p1)
	{
		return GetTimer(p1)?.isActive ?? false;
	}

	public float CurTime(int p1)
	{
		return GetTimer(p1)?.curTime ?? 0f;
	}

	public float TarTime(int p1)
	{
		return GetTimer(p1)?.targetTime ?? 0f;
	}

	public float LeftTime(int p1)
	{
		return GetTimer(p1)?.leftTime ?? 0f;
	}

	public void Tick(float p1)
	{
		m_tempList.AddRange(m_timerList);
		foreach (Timer temp in m_tempList)
		{
			if (temp != null)
			{
				temp.Tick(p1);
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
