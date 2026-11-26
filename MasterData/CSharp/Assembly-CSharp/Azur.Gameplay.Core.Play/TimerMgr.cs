using UnityEngine;

namespace Azur.Gameplay.Core.Play;

public class TimerMgr
{
	private static TimerMgr m_Instance;

	private Timer m_Timer;

	public static TimerMgr instance
	{
		get
		{
			if (m_Instance == null)
			{
				CreateInstance();
			}
			return m_Instance;
		}
	}

	public static TimerMgr CreateInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new TimerMgr();
		}
		return m_Instance;
	}

	public void Init()
	{
		m_Timer = new Timer();
		LogicUpdateCtrl.Instance.AddRenderUpdate(Update);
	}

	public void Dispose()
	{
		LogicUpdateCtrl.Instance.RemoveRenderUpdate(Update);
		m_Timer.Clear();
		m_Timer = null;
		m_Instance = null;
	}

	public int Once(OnTimer cb, float interval, string tag = null)
	{
		return m_Timer.Once(cb, interval, tag);
	}

	public int Repeat(OnTimer cb, float interval, int count = -1, string tag = null)
	{
		return m_Timer.Repeat(cb, interval, count, tag);
	}

	public void Stop(int timerId, bool executeImmediately = false)
	{
		m_Timer?.Stop(timerId, executeImmediately);
	}

	public bool Find(int timerId)
	{
		return m_Timer.Find(timerId);
	}

	private void Update()
	{
		OnUpdate(Time.time);
	}

	private void OnUpdate(float nowTime)
	{
		m_Timer.Update(nowTime);
	}
}
