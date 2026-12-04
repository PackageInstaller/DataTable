using System;
using System.Threading;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class ThreadTimer : IDisposable
{
	public delegate void TimerTask();

	private TimerTask _timerTask;

	private long _long_period;

	private Thread _thread;

	private volatile bool _running;

	private long _nextExecutionTime;

	private ManualResetEvent _manualResetEvent;

	private readonly TaskCompletionSource<bool> _stopCts;

	public ThreadTimer(TimerTask timerTask, double period)
	{
		_stopCts = new TaskCompletionSource<bool>();
		_timerTask = timerTask;
		_long_period = (long)(period * 1000.0 * 10000.0);
	}

	public void Start()
	{
		if (!_running)
		{
			_running = true;
			_nextExecutionTime = DateTime.Now.Ticks + _long_period;
			_manualResetEvent = new ManualResetEvent(initialState: false);
			_thread = new Thread(Run);
			_thread.IsBackground = true;
			_thread.Start();
		}
	}

	private void Run()
	{
		while (_running)
		{
			long ticks = DateTime.Now.Ticks;
			if (_nextExecutionTime > ticks)
			{
				_manualResetEvent.WaitOne((int)((_nextExecutionTime - ticks) / 10000));
			}
			try
			{
				_timerTask();
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception e = ex2;
				Singleton<ThreadHelper>.Instance.CallInMainThread(() =>
				{
					LogGame.LogError(e.StackTrace);
				});
			}
			_nextExecutionTime += _long_period;
		}
		_stopCts.SetResult(result: true);
		_thread.Abort();
		_thread = null;
		_manualResetEvent.Close();
		_manualResetEvent = null;
	}

	public Task Stop()
	{
		_running = false;
		return _stopCts.Task;
	}

	public void Dispose()
	{
		Stop();
	}
}
