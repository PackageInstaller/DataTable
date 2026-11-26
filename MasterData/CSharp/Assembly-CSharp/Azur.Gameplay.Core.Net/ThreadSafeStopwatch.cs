using System;
using System.Diagnostics;
using System.Threading;

namespace Azur.Gameplay.Core.Net;

public class ThreadSafeStopwatch : IDisposable
{
	private readonly Stopwatch m_Stopwatch = new Stopwatch();

	private readonly object m_Lock = new object();

	private bool m_IsDisposed;

	private readonly ManualResetEventSlim m_ResetEvent = new ManualResetEventSlim(initialState: true);

	public TimeSpan Elapsed
	{
		get
		{
			if (CheckDisposed())
			{
				return default;
			}
			lock (m_Lock)
			{
				return m_Stopwatch.Elapsed;
			}
		}
	}

	public long ElapsedMilliseconds
	{
		get
		{
			if (CheckDisposed())
			{
				return 0L;
			}
			lock (m_Lock)
			{
				return m_Stopwatch.ElapsedMilliseconds;
			}
		}
	}

	public long ElapsedTicks
	{
		get
		{
			if (CheckDisposed())
			{
				return 0L;
			}
			lock (m_Lock)
			{
				return m_Stopwatch.ElapsedTicks;
			}
		}
	}

	public bool IsRunning
	{
		get
		{
			lock (m_Lock)
			{
				return m_Stopwatch.IsRunning;
			}
		}
	}

	public void Start()
	{
		if (CheckDisposed())
		{
			return;
		}
		lock (m_Lock)
		{
			m_ResetEvent.Reset();
			m_Stopwatch.Start();
		}
	}

	public void Stop()
	{
		if (CheckDisposed())
		{
			return;
		}
		lock (m_Lock)
		{
			m_Stopwatch.Stop();
			m_ResetEvent.Set();
		}
	}

	public void Reset()
	{
		if (CheckDisposed())
		{
			return;
		}
		lock (m_Lock)
		{
			m_Stopwatch.Reset();
		}
	}

	public void Restart()
	{
		if (CheckDisposed())
		{
			return;
		}
		lock (m_Lock)
		{
			m_Stopwatch.Restart();
		}
	}

	public void Recycle()
	{
		if (m_IsDisposed || !m_ResetEvent.Wait(1000))
		{
			return;
		}
		lock (m_Lock)
		{
			m_Stopwatch.Stop();
			m_Stopwatch.Reset();
		}
	}

	public void Dispose()
	{
		if (!m_IsDisposed)
		{
			Recycle();
			m_ResetEvent.Dispose();
			m_IsDisposed = true;
		}
	}

	private bool CheckDisposed()
	{
		if (m_IsDisposed)
		{
			return true;
		}
		return false;
	}
}
