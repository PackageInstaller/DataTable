using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Tick;

public class TickProcess
{
	private float m_interval;

	private double m_totalTime;

	private ulong m_tickCount;

	private bool m_isStart;

	private List<Action<TickProcess>> m_eventOnTick = new List<Action<TickProcess>>();

	public float interval => m_interval;

	public double totalTime => m_totalTime;

	public ulong tickCount => m_tickCount;

	public TickProcess(float _1)
	{
		m_interval = _1;
	}

	public void RegisterListener(Action<TickProcess> _1)
	{
		if (!m_eventOnTick.Contains(_1))
		{
			m_eventOnTick.Add(_1);
		}
	}

	public void UnregisterListener(Action<TickProcess> _1)
	{
		m_eventOnTick.Remove(_1);
	}

	public bool ContainsAction(Action<TickProcess> _1)
	{
		return m_eventOnTick.Contains(_1);
	}

	public void Start()
	{
		m_isStart = true;
	}

	public void Stop()
	{
		m_isStart = false;
	}

	public void Tick(float _1)
	{
		if (m_isStart)
		{
			m_totalTime += _1;
			int num = (int)((ulong)(m_totalTime / (double)m_interval) - m_tickCount);
			for (int i = 0; i < num; i++)
			{
				TickOnce();
			}
		}
	}

	private void TickOnce()
	{
		m_tickCount++;
		foreach (Action<TickProcess> item in m_eventOnTick)
		{
			if (item != null)
			{
				try
				{
					item(this);
				}
				catch (Exception ex)
				{
					Debug.LogError(ex.Message + ex.StackTrace);
				}
			}
		}
	}
}
