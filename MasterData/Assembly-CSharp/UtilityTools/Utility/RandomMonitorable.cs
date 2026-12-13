using System;
using System.Collections.Generic;

namespace UtilityTools.Utility;

public sealed class RandomMonitorable(int _1) : Random(_1)
{
	private sealed class RandomMonitor : IRandomMonitor, IDisposable
	{
		private bool m_isTrigger;

		private Action<RandomMonitor> EventOnMonitorDestroy;

		public RandomMonitor(Action<RandomMonitor> _1)
		{
			EventOnMonitorDestroy = _1;
		}

		public void SetTrigger()
		{
			m_isTrigger = true;
		}

		public bool IsTrigger()
		{
			return m_isTrigger;
		}

		public void Destroy()
		{
			if (EventOnMonitorDestroy != null)
			{
				EventOnMonitorDestroy(this);
				EventOnMonitorDestroy = null;
			}
		}

		public void Dispose()
		{
			Destroy();
		}
	}

	private LinkedList<RandomMonitor> m_monitors = new LinkedList<RandomMonitor>();

	public override int Next()
	{
		SetMonitorsTrigger();
		return base.Next();
	}

	public override int Next(int _1, int _1)
	{
		if (_1 != _1 && _1 != _1 - 1)
		{
			SetMonitorsTrigger();
		}
		return base.Next(_1, _1);
	}

	public override int Next(int _1)
	{
		if (_1 != 0)
		{
			SetMonitorsTrigger();
		}
		return base.Next(_1);
	}

	public override double NextDouble()
	{
		SetMonitorsTrigger();
		return base.NextDouble();
	}

	public override void NextBytes(byte[] _1)
	{
		SetMonitorsTrigger();
		base.NextBytes(_1);
	}

	public IRandomMonitor NewMonitor()
	{
		RandomMonitor randomMonitor = new RandomMonitor(OnMonitorDestroy);
		m_monitors.AddLast(randomMonitor);
		return randomMonitor;
	}

	private void OnMonitorDestroy(RandomMonitor _1)
	{
		m_monitors.Remove(_1);
	}

	private void SetMonitorsTrigger()
	{
		foreach (RandomMonitor monitor in m_monitors)
		{
			monitor.SetTrigger();
		}
	}
}
