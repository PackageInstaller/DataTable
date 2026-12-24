namespace VGame.Battle.Model
{
	internal sealed class BattleWorkerManualResetSignal : IDisposable
	{
		private readonly object gate = new object();

		private readonly ManualResetEvent pulse;

		private bool signaled;

		private bool disposed;

		public BattleWorkerManualResetSignal(bool initialSignaled)
		{
			signaled = initialSignaled;
			pulse = new ManualResetEvent(initialSignaled);
		}

		public void Set()
		{
			switch (0)
			{
			default:
			{
				object obj = gate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							Monitor.Enter(obj, ref lockTaken);
							if (disposed)
							{
								return;
							}
							break;
						case 0:
							signaled = (byte)(1) != 0;
							pulse.Set();
							return;
						}
						num = 0;
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public void Reset()
		{
			switch (0)
			{
			default:
			{
				object obj = gate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							Monitor.Enter(obj, ref lockTaken);
							if (disposed)
							{
								return;
							}
							break;
						case 1:
							signaled = (byte)(0) != 0;
							pulse.Reset();
							return;
						}
						num = 1;
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public void Wait()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				}
				object obj = gate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							Monitor.Enter(obj, ref lockTaken);
							if (disposed)
							{
								return;
							}
							goto IL_0050;
						case 0:
							if (signaled)
							{
								return;
							}
							break;
						}
						break;
						IL_0050:
						num = 0;
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
				try
				{
					switch (0)
					{
					default:
						pulse.WaitOne();
						break;
					}
				}
				catch (ObjectDisposedException)
				{
					switch (0)
					{
					case 0:
						break;
					}
					return;
				}
				num = 0;
			}
		}

		public bool Wait(int millisecondsTimeout)
		{
			int num = 1;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((millisecondsTimeout >= 0) ? 0 : 3);
					continue;
				case 3:
					((BattleWorkerManualResetSignal)(this)).Wait();
					return (byte)(1) != 0;
				case 0:
					num3 = Stopwatch.GetTimestamp() + millisecondsTimeout * Stopwatch.Frequency / (1000);
					break;
				case 2:
				{
					object obj = gate;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (disposed)
								{
									num = 3;
									break;
								}
								goto end_IL_00ab;
							default:
								Monitor.Enter(obj, ref lockTaken);
								num = ((!signaled) ? 0 : 2);
								break;
							case 2:
								return (byte)(1) != 0;
							case 3:
								return (byte)(0) != 0;
							}
							continue;
							end_IL_00ab:
							break;
						}
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(obj);
						}
					}
					num = 0;
					long num2;
					while (true)
					{
						switch (num)
						{
						case 1:
							obj = gate;
							lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							try
							{
								switch (0)
								{
								default:
									Monitor.Enter(obj, ref lockTaken);
									return signaled;
								}
							}
							finally
							{
								if (lockTaken)
								{
									Monitor.Exit(obj);
								}
							}
						}
						num2 = num3 - Stopwatch.GetTimestamp();
						if (num2 > 0)
						{
							break;
						}
						num = 1;
					}
					switch (0)
					{
					}
					Thread.Sleep(Math.Min((int)Math.Max(1, num2 * ExprUtility.Multiply((654786763), (-1431824712)) / Stopwatch.Frequency), 8));
					break;
				}
				}
				num = 2;
			}
		}

		public void Dispose()
		{
			switch (0)
			{
			}
			object obj = gate;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						Monitor.Enter(obj, ref lockTaken);
						if (!disposed)
						{
							goto IL_005f;
						}
						return;
					case 1:
						disposed = (byte)(1) != 0;
						signaled = (byte)(1) != 0;
						pulse.Set();
						break;
					}
					break;
					IL_005f:
					num = 1;
				}
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
			switch (0)
			{
			}
			pulse.Dispose();
		}
	}
}
