namespace VGame.Battle.Model
{
	internal sealed class BattleWorkerAutoResetSignal : IDisposable
	{
		private readonly object gate = new object();

		private readonly AutoResetEvent pulse = new AutoResetEvent((byte)(0) != 0);

		private bool signaled;

		private bool disposed;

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
							signaled = (byte)(1) != 0;
							pulse.Set();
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
					num = 0;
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
							num = 1;
							continue;
						case 2:
							signaled = (byte)(0) != 0;
							return;
						case 1:
							if (signaled)
							{
								num = 2;
								continue;
							}
							break;
						}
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
			int num = 0;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattleWorkerAutoResetSignal)(this)).Wait();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					num = ((millisecondsTimeout < 0) ? 1 : 3);
					break;
				case 3:
					num3 = Stopwatch.GetTimestamp() + millisecondsTimeout * Stopwatch.Frequency / (1000);
					goto IL_0029;
				case 2:
					{
						object obj = gate;
						bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						try
						{
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (disposed)
									{
										num = 2;
										break;
									}
									goto end_IL_00bd;
								case 1:
									signaled = (byte)(0) != 0;
									return (byte)(1) != 0;
								case 2:
									return (byte)(0) != 0;
								default:
									Monitor.Enter(obj, ref lockTaken);
									num = (signaled ? 1 : 0);
									break;
								}
								continue;
								end_IL_00bd:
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
						num = 1;
						long num2;
						while (true)
						{
							switch (num)
							{
							case 0:
								obj = gate;
								lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								try
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 2:
											signaled = (byte)(0) != 0;
											return (byte)(1) != 0;
										default:
											Monitor.Enter(obj, ref lockTaken);
											num = ((!signaled) ? 0 : 2);
											break;
										case 0:
											return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										}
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
							num2 = ExprUtility.Subtract((num3), (Stopwatch.GetTimestamp()));
							if (num2 > 0)
							{
								break;
							}
							num = 0;
						}
						switch (0)
						{
						}
						Thread.Sleep(Math.Min((int)Math.Max(ExprUtility.Xor((-2097817526), (-2097817525)), ExprUtility.Multiply((num2), (1000)) / Stopwatch.Frequency), 1));
						goto IL_0029;
					}
					IL_0029:
					num = 2;
					break;
				}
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						Monitor.Enter(obj, ref lockTaken);
						if (!disposed)
						{
							goto IL_0043;
						}
						return;
					case 0:
						disposed = (byte)(1) != 0;
						signaled = (byte)(1) != 0;
						pulse.Set();
						break;
					}
					break;
					IL_0043:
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
			switch (0)
			{
			}
			pulse.Dispose();
		}
	}
}
