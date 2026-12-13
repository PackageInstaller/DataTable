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

	private void OnAddTimer(int _1)
	{
		m_activeIdList.Add(_1);
	}

	private void OnRemoveTimer(int _1)
	{
		m_activeIdList.Remove(_1);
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

	public void Tick(float _1)
	{
		m_timerMap.Tick(_1);
	}

	public Timer GetTimer(int _1)
	{
		return m_timerMap.GetTimer(_1);
	}

	public int Start(float _1, Action _1 = null)
	{
		int validId = GetValidId();
		m_timerMap.Start(validId, _1, _1);
		return validId;
	}

	public void Stop(int _1)
	{
		m_timerMap.Stop(_1);
	}

	public void Pause(int _1)
	{
		m_timerMap.Pause(_1);
	}

	public void Resume(int _1)
	{
		m_timerMap.Resume(_1);
	}

	public void Finish(int _1)
	{
		m_timerMap.Finish(_1);
	}

	public bool IsActive(int _1)
	{
		return m_timerMap.IsActive(_1);
	}

	public float CurTime(int _1)
	{
		return m_timerMap.CurTime(_1);
	}

	public float TarTime(int _1)
	{
		return m_timerMap.TarTime(_1);
	}

	public float LeftTime(int _1)
	{
		return m_timerMap.LeftTime(_1);
	}
}
