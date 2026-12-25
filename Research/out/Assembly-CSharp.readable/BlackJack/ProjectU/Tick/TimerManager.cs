using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Tick;

public class TimerManager : Singleton<TimerManager>
{
	private TimerMap m_timerMap = new TimerMap();

	private List<int> m_activeIdList = new List<int>();

	private int m_idCursor;

	protected override void Init()
	{
		m_timerMap.onAddTimer = OnAddTimer;
		m_timerMap.onRemoveTimer = OnRemoveTimer;
		Singleton<TickManager>.Instance.RegisterGlobalTick(Tick);
		base.Init();
	}

	private void OnAddTimer(int p1)
	{
		m_activeIdList.Add(p1);
	}

	private void OnRemoveTimer(int p1)
	{
		m_activeIdList.Remove(p1);
	}

	private int GetValidId()
	{
		do
		{
			m_idCursor++;
			if (m_idCursor <= 0)
			{
				m_idCursor = 1;
			}
		}
		while (m_activeIdList.Contains(m_idCursor));
		return m_idCursor;
	}

	public void Tick(float p1)
	{
		m_timerMap.Tick(p1);
	}

	public Timer GetTimer(int p1)
	{
		return m_timerMap.GetTimer(p1);
	}

	public int Start(float p1, Action p2 = null)
	{
		int validId = GetValidId();
		m_timerMap.Start(validId, p1, p2);
		return validId;
	}

	public void Stop(int p1)
	{
		m_timerMap.Stop(p1);
	}

	public void Pause(int p1)
	{
		m_timerMap.Pause(p1);
	}

	public void Resume(int p1)
	{
		m_timerMap.Resume(p1);
	}

	public void Finish(int p1)
	{
		m_timerMap.Finish(p1);
	}

	public bool IsActive(int p1)
	{
		return m_timerMap.IsActive(p1);
	}

	public float CurTime(int p1)
	{
		return m_timerMap.CurTime(p1);
	}

	public float TarTime(int p1)
	{
		return m_timerMap.TarTime(p1);
	}

	public float LeftTime(int p1)
	{
		return m_timerMap.LeftTime(p1);
	}
}
