namespace VGame.Mono.Graphics
{
	public class CustomThreadJobRunner : IDisposable
	{
		private static CustomThreadJobRunner _instance;

		private Thread _thread;

		private ManualResetEvent _resetEvent;

		private Queue<ICustomJob> _jobQueue = new Queue<ICustomJob>();

		private bool _stopSignal;

		private bool _isRunning;

		public static CustomThreadJobRunner Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new CustomThreadJobRunner();
				}
				return _instance;
			}
		}

		private CustomThreadJobRunner()
		{
			_resetEvent = new ManualResetEvent((byte)(0) != 0);
			_thread = new Thread(Run);
			_thread.Name = "CustomJobThread";
			_thread.Start();
		}

		public void Dispose()
		{
			_stopSignal = (byte)(1) != 0;
			_resetEvent.Set();
		}

		public void AddJob(ICustomJob job)
		{
			switch (0)
			{
			}
			Queue<ICustomJob> jobQueue = _jobQueue;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				default:
					Monitor.Enter(jobQueue, ref lockTaken);
					_jobQueue.Enqueue(job);
					break;
				}
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(jobQueue);
				}
			}
			switch (0)
			{
			}
			_resetEvent.Set();
		}

		private void Run()
		{
			while (true)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						if (_stopSignal)
						{
							return;
						}
						switch (0)
						{
						}
						_isRunning = (byte)(1) != 0;
						bool flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						while (flag)
						{
							try
							{
								switch (0)
								{
								}
								Queue<ICustomJob> jobQueue = _jobQueue;
								bool lockTaken = (byte)(0) != 0;
								ICustomJob result;
								try
								{
									switch (0)
									{
									default:
										Monitor.Enter(jobQueue, ref lockTaken);
										flag = _jobQueue.TryDequeue(out result);
										break;
									}
								}
								finally
								{
									if (lockTaken)
									{
										Monitor.Exit(jobQueue);
									}
								}
								if (flag)
								{
									switch (0)
									{
									}
									((ICustomJob)(result)).CustomJobExecute();
									continue;
								}
							}
							catch (Exception ex)
							{
								switch (0)
								{
								}
								Exception ex2 = ex;
								UnityEngine.Debug.LogError(($"{ex2.Message}\n{ex2.StackTrace}"));
							}
						}
						num = 0;
						continue;
					}
					}
					break;
				}
				_isRunning = (byte)(0) != 0;
				_resetEvent.Reset();
				_resetEvent.WaitOne();
			}
		}

		public void WaitForComplete()
		{
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (!_isRunning)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
				Thread.Sleep(1);
			}
		}
	}
}
