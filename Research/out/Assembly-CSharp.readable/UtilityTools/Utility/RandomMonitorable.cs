using System;
using System.Collections.Generic;

namespace UtilityTools.Utility;

public sealed class RandomMonitorable(int p1) : Random(p1)
{
	private sealed class RandomMonitor : IRandomMonitor, IDisposable
	{
		private bool m_isTrigger;

		private Action<RandomMonitor> EventOnMonitorDestroy;

		public RandomMonitor(Action<RandomMonitor> p1)
		{
			EventOnMonitorDestroy = p1;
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

	public override int Next(int p1, int p2)
	{
		if (p1 != p2 && p1 != p2 - 1)
		{
			SetMonitorsTrigger();
		}
		return base.Next(p1, p2);
	}

	public override int Next(int p1)
	{
		if (p1 != 0)
		{
			SetMonitorsTrigger();
		}
		return base.Next(p1);
	}

	public override double NextDouble()
	{
		SetMonitorsTrigger();
		return base.NextDouble();
	}

	public override void NextBytes(byte[] p1)
	{
		SetMonitorsTrigger();
		base.NextBytes(p1);
	}

	public IRandomMonitor NewMonitor()
	{
		RandomMonitor randomMonitor = new RandomMonitor(OnMonitorDestroy);
		m_monitors.AddLast(randomMonitor);
		return randomMonitor;
	}

	private void OnMonitorDestroy(RandomMonitor p1)
	{
		m_monitors.Remove(p1);
	}

	private void SetMonitorsTrigger()
	{
		foreach (RandomMonitor monitor in m_monitors)
		{
			monitor.SetTrigger();
		}
	}
}
