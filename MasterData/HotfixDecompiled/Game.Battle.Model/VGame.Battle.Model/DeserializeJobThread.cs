namespace VGame.Battle.Model
{
	public static class DeserializeJobThread
	{
		private sealed class Worker
		{
			public readonly int Id;

			public Worker(int id)
			{
				Id = id;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitForComplete>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num != 0)
					{
						goto IL_003a;
					}
					int num2 = 0;
					goto IL_00ee;
					IL_00ee:
					TaskAwaiter awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0168;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						default:
							awaiter = System.Threading.Tasks.Task.Delay(16).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0168;
						case 3:
							break;
							IL_0168:
							num2 = 3;
							continue;
						}
						break;
					}
					awaiter.GetResult();
					goto IL_003a;
					IL_003a:
					switch (0)
					{
					}
					object syncRoot = SyncRoot;
					bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					try
					{
						switch (0)
						{
						default:
							System.Threading.Monitor.Enter(syncRoot, ref lockTaken);
							if (JobQueue.Count != 0 || _activeJobCount != 0)
							{
								break;
							}
							goto end_IL_0024;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							if (num < 0 && lockTaken)
							{
								System.Threading.Monitor.Exit(syncRoot);
							}
							break;
						}
					}
					num2 = 2;
					goto IL_00ee;
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public const int DefaultWorkerCount = 1;

		private static readonly object SyncRoot;

		private static readonly Queue<DeserializeJobBase> JobQueue;

		private static readonly List<Worker> Workers;

		private static int _activeJobCount;

		private static bool _exclusiveJobRunning;

		public static int WorkerCount
		{
			get
			{
				switch (0)
				{
				default:
				{
					object syncRoot = SyncRoot;
					bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					try
					{
						switch (0)
						{
						default:
							System.Threading.Monitor.Enter(syncRoot, ref lockTaken);
							return Workers.Count;
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(syncRoot);
						}
					}
				}
				}
			}
		}

		public static int PendingJobCount
		{
			get
			{
				switch (0)
				{
				default:
				{
					object syncRoot = SyncRoot;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						default:
							System.Threading.Monitor.Enter(syncRoot, ref lockTaken);
							return JobQueue.Count;
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(syncRoot);
						}
					}
				}
				}
			}
		}

		public static int ActiveJobCount
		{
			get
			{
				switch (0)
				{
				default:
				{
					object syncRoot = SyncRoot;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						default:
							System.Threading.Monitor.Enter(syncRoot, ref lockTaken);
							return _activeJobCount;
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(syncRoot);
						}
					}
				}
				}
			}
		}

		static DeserializeJobThread()
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num3 >= num2)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
				{
					Worker worker = new Worker(ExprUtility.Add((num3), (1)));
					Workers.Add(worker);
					Thread thread = new Thread(() =>
					{
						int num4;
						if (TraceRt.On)
						{
							num4 = 1;
							goto IL_0008;
						}
						goto IL_0020;
						IL_0020:
						num4 = 0;
						goto IL_0008;
						IL_0008:
						switch (num4)
						{
						case 0:
							DeserializeJobThread.Run((DeserializeJobThread.Worker)(worker));
							return;
						}
						TraceRt.E0((ExprUtility.Multiply((1750933527), (-80811028))));
						goto IL_0020;
					});
					thread.IsBackground = (byte)(1) != 0;
					thread.Name = ZString.Format((string)("DeserializeThread-{0}"), (worker.Id));
					thread.Start();
					num3 = ExprUtility.Add((num3), (1));
					break;
				}
				default:
					SyncRoot = new object();
					JobQueue = new Queue<DeserializeJobBase>();
					Workers = new List<Worker>();
					num2 = 1;
					num3 = 0;
					break;
				}
				num = 2;
			}
		}

		public static void AddJob(DeserializeJobBase job)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			DeserializeJobBase deserializeJobBase = default;
			Queue<DeserializeJobBase> queue = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					throw new System.ArgumentNullException("job");
				case 1:
					num = ((job == null) ? 2 : 3);
					continue;
				case 3:
				{
					((DeserializeJobBase)(job)).PrepareForSchedule();
					object syncRoot = SyncRoot;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						num = 0;
						while (true)
						{
							Queue<DeserializeJobBase> queue2;
							DeserializeJobBase deserializeJobBase2;
							switch (num)
							{
							default:
								System.Threading.Monitor.Enter(syncRoot, ref lockTaken);
								queue2 = JobQueue;
								deserializeJobBase2 = job;
								if (TraceRt.On)
								{
									deserializeJobBase = deserializeJobBase2;
									queue = queue2;
									num = 1;
									break;
								}
								goto IL_00ec;
							case 1:
								queue2 = queue;
								deserializeJobBase2 = deserializeJobBase;
								TraceRt.WS((268155798));
								goto IL_00ec;
							case 2:
								{
									queue.Enqueue(deserializeJobBase);
									System.Threading.Monitor.Pulse(SyncRoot);
									return;
								}
								IL_00ec:
								deserializeJobBase = deserializeJobBase2;
								queue = queue2;
								num = 2;
								break;
							}
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(syncRoot);
						}
					}
				}
				}
				break;
			}
			TraceRt.E0((237307350));
			goto IL_0041;
		}

		private static void Run(Worker worker)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_003a;
			IL_003a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			default:
				TraceRt.E0((424627477));
				break;
			case 0:
			{
				object syncRoot = SyncRoot;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				bool flag = default;
				DeserializeJobBase deserializeJobBase = default;
				try
				{
					num = 12;
					int num3 = default;
					int num4 = default;
					Queue<DeserializeJobBase> queue2 = default;
					while (true)
					{
						int num2;
						int num5;
						Queue<DeserializeJobBase> queue;
						switch (num)
						{
						case 11:
							if (_activeJobCount <= ExprUtility.Multiply((-1691519837), (0)))
							{
								goto IL_0189;
							}
							goto IL_0222;
						case 1:
							System.Threading.Monitor.Wait(SyncRoot);
							goto IL_0127;
						case 4:
							num2 = 1;
							if (TraceRt.On)
							{
								num3 = num2;
								num = 7;
								continue;
							}
							break;
						default:
							System.Threading.Monitor.Enter(syncRoot, ref lockTaken);
							goto IL_0127;
						case 0:
							System.Threading.Monitor.Wait(SyncRoot);
							goto IL_0127;
						case 8:
							_exclusiveJobRunning = (byte)num3 != 0;
							goto end_IL_0071;
						case 9:
							flag = (((DeserializeJobBase)(JobQueue.Peek())).AllowParallelExecution ? 1 : 0) == 0;
							if (!_exclusiveJobRunning)
							{
								if (flag)
								{
									num = 11;
									continue;
								}
								goto IL_0189;
							}
							goto IL_0222;
						case 6:
							num5 = TraceRt.WI((num4), (75962161));
							goto IL_028f;
						case 13:
							deserializeJobBase = queue2.Dequeue();
							num5 = ExprUtility.Add((_activeJobCount), (ExprUtility.Xor((-2097817526), (-2097817525))));
							if (TraceRt.On)
							{
								num4 = num5;
								num = 6;
								continue;
							}
							goto IL_028f;
						case 10:
							queue = queue2;
							TraceRt.WS((216536858));
							goto IL_0273;
						case 5:
							_activeJobCount = num4;
							if (flag)
							{
								num = 4;
								continue;
							}
							goto end_IL_0071;
						case 7:
							num2 = TraceRt.WI((num3), (121239418));
							break;
						case 3:
							queue = JobQueue;
							if (TraceRt.On)
							{
								queue2 = queue;
								num = 10;
								continue;
							}
							goto IL_0273;
						case 2:
							{
								num = ((JobQueue.Count == 0) ? 1 : 9);
								continue;
							}
							IL_0189:
							num = 3;
							continue;
							IL_0273:
							queue2 = queue;
							num = 13;
							continue;
							IL_0127:
							num = 2;
							continue;
							IL_028f:
							num4 = num5;
							num = 5;
							continue;
							IL_0222:
							num = 0;
							continue;
						}
						num3 = num2;
						num = 8;
						continue;
						end_IL_0071:
						break;
					}
				}
				finally
				{
					if (lockTaken)
					{
						System.Threading.Monitor.Exit(syncRoot);
					}
				}
				try
				{
					switch (0)
					{
					default:
						((DeserializeJobBase)(deserializeJobBase)).Deserialize();
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
					{
						Exception ex2 = ex;
						Log.LogError((string)(ZString.Format((string)("{0}\n{1}"), (string)(ex2.Message), (string)(ex2.StackTrace))));
						break;
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						syncRoot = SyncRoot;
						lockTaken = (byte)(0) != 0;
						try
						{
							num = 3;
							int num8 = default;
							int num6 = default;
							while (true)
							{
								int num9;
								int num7;
								switch (num)
								{
								case 6:
									_activeJobCount = num8;
									if (flag)
									{
										num = 5;
										continue;
									}
									goto IL_0459;
								case 0:
									num9 = TraceRt.WI((num6), (148903019));
									goto IL_048f;
								case 1:
									num7 = TraceRt.WI((num8), (65753296));
									goto IL_0473;
								case 5:
									num9 = ExprUtility.Multiply((-1691519837), (0));
									if (TraceRt.On)
									{
										num6 = num9;
										num = 0;
										continue;
									}
									goto IL_048f;
								default:
									System.Threading.Monitor.Enter(syncRoot, ref lockTaken);
									num7 = ExprUtility.Subtract((_activeJobCount), (1));
									if (TraceRt.On)
									{
										num8 = num7;
										num = 1;
										continue;
									}
									goto IL_0473;
								case 4:
									_exclusiveJobRunning = (byte)num6 != 0;
									goto IL_0459;
								case 2:
									{
										System.Threading.Monitor.PulseAll(SyncRoot);
										break;
									}
									IL_0459:
									num = 2;
									continue;
									IL_0473:
									num8 = num7;
									num = 6;
									continue;
									IL_048f:
									num6 = num9;
									num = 4;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (lockTaken)
							{
								System.Threading.Monitor.Exit(syncRoot);
							}
						}
						break;
					}
				}
				break;
			}
			}
			goto IL_003a;
		}

		[AsyncStateMachine(typeof(<WaitForComplete>d__16))]
		public static System.Threading.Tasks.Task WaitForComplete()
		{
			<WaitForComplete>d__16 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}
	}
}
