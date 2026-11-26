using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;

namespace Azur.Gameplay.Core.Play;

public class Timer
{
	private List<TimerItem> m_AllTimerList = new List<TimerItem>();

	private Dictionary<int, TimerItem> m_AllTimerDic = new Dictionary<int, TimerItem>();

	private List<int> m_RemoveList = new List<int>();

	private float m_NowTime;

	private int m_ItemIndex;

	public string samplerName = "UIUpdate_C# Timer Update";

	public int Once(OnTimer cb, float interval, string tag = null)
	{
		return InnerAdd(cb, interval, 1, tag);
	}

	public int Repeat(OnTimer cb, float interval, int count = -1, string tag = null)
	{
		return InnerAdd(cb, interval, count, tag);
	}

	private int InnerAdd(OnTimer cb, float interval, int count, string tag = null)
	{
		m_ItemIndex++;
		TimerItem timerItem = PoolManager.Instance.FastGet<TimerItem>();
		timerItem.id = m_ItemIndex;
		timerItem.lastTime = m_NowTime;
		timerItem.tag = tag;
		timerItem.interval = interval;
		timerItem.count = count;
		timerItem.elapsed = cb;
		timerItem.isRemoved = false;
		timerItem.bPause = false;
		m_AllTimerDic.Add(m_ItemIndex, timerItem);
		m_AllTimerList.Add(timerItem);
		return m_ItemIndex;
	}

	public bool Stop(int timerId, bool executeImmediately = false)
	{
		TimerItem timerItem = InnerFindTimer(timerId);
		if (timerItem == null)
		{
			return false;
		}
		if (executeImmediately)
		{
			timerItem.Run(0f);
		}
		timerItem.isRemoved = true;
		return true;
	}

	private TimerItem InnerFindTimer(int timerId)
	{
		return m_AllTimerDic.GetValueOrDefault(timerId);
	}

	private void InnerRemoveTimer(int timerId)
	{
		TimerItem timerItem = InnerFindTimer(timerId);
		if (timerItem != null)
		{
			timerItem.Clear();
			PoolManager.Instance.FastRecycle(timerItem);
			m_AllTimerList.Remove(timerItem);
			m_AllTimerDic.Remove(timerId);
		}
	}

	public bool Find(int timerId)
	{
		TimerItem timerItem = InnerFindTimer(timerId);
		if (timerItem != null)
		{
			return !timerItem.isRemoved;
		}
		return false;
	}

	public void Pause(int timerId)
	{
		InnerFindTimer(timerId)?.Pause();
	}

	public void Resume(int timerId)
	{
		InnerFindTimer(timerId)?.Resume();
	}

	public bool IsEmpty()
	{
		if (m_AllTimerDic.Count == 0)
		{
			return m_AllTimerList.Count == 0;
		}
		return false;
	}

	public void Clear()
	{
		for (int num = m_AllTimerList.Count - 1; num >= 0; num--)
		{
			m_AllTimerList.get_Item(num).Clear();
			PoolManager.Instance.FastRecycle(m_AllTimerList.get_Item(num));
		}
		m_AllTimerList.Clear();
		m_AllTimerDic.Clear();
		m_RemoveList.Clear();
		m_NowTime = 0f;
		m_ItemIndex = 0;
	}

	public void ResetIndex()
	{
		m_ItemIndex = 0;
	}

	public void Update(float nowTime)
	{
		m_NowTime = nowTime;
		for (int num = m_AllTimerList.Count - 1; num >= 0; num--)
		{
			TimerItem timerItem = m_AllTimerList.get_Item(num);
			if (timerItem.isRemoved)
			{
				m_RemoveList.Add(timerItem.id);
			}
			else if (timerItem.lastTime <= 0f)
			{
				timerItem.lastTime = nowTime;
			}
			else if (!timerItem.bPause)
			{
				float num2 = nowTime - timerItem.lastTime;
				if (num2 >= timerItem.interval)
				{
					timerItem.lastTime = nowTime;
					if (timerItem.count > 0 && --timerItem.count <= 0)
					{
						timerItem.isRemoved = true;
					}
					string.IsNullOrEmpty(timerItem.tag);
					timerItem.Run(num2);
					string.IsNullOrEmpty(timerItem.tag);
					if (timerItem.isRemoved)
					{
						m_RemoveList.Add(timerItem.id);
					}
					if (m_AllTimerList.Count == 0)
					{
						break;
					}
				}
			}
		}
		if (m_RemoveList.Count > 0)
		{
			for (int i = 0; i < m_RemoveList.Count; i++)
			{
				InnerRemoveTimer(m_RemoveList.get_Item(i));
			}
			m_RemoveList.Clear();
		}
	}
}
