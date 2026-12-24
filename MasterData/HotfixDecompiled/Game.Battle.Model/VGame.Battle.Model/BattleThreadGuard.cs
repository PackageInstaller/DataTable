namespace VGame.Battle.Model
{
	public sealed class BattleThreadGuard
	{
		public readonly struct LogicScope : IDisposable
		{
			private readonly BattleThreadGuard guard;

			internal LogicScope(BattleThreadGuard guard)
			{
				this.guard = guard;
			}

			public void Dispose()
			{
				int num = 0;
				BattleThreadGuard battleThreadGuard = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					case 2:
						((BattleThreadGuard)(battleThreadGuard)).ExitLogicScope();
						return;
					}
					BattleThreadGuard battleThreadGuard2 = guard;
					if (battleThreadGuard2 == null)
					{
						battleThreadGuard = battleThreadGuard2;
						num = 1;
					}
					else
					{
						battleThreadGuard = battleThreadGuard2;
						num = 2;
					}
				}
			}
		}

		private int logicScopeDepth;

		private volatile int logicThreadId;

		public int MainThreadId { get; }

		public int LogicThreadId => logicThreadId;

		public bool Running { get; private set; }

		public long LogicAssertionCount { get; private set; }

		public long MainAssertionCount { get; private set; }

		public long ViolationCount { get; private set; }

		public bool IsInLogicScope => logicScopeDepth > 0;

		public bool IsLogicThread => Thread.CurrentThread.ManagedThreadId == ((BattleThreadGuard)(this)).LogicThreadId;

		public bool IsMainThread => Thread.CurrentThread.ManagedThreadId == ((BattleThreadGuard)(this)).MainThreadId;

		public bool IsLogicDomainThread
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					default:
						num = (((BattleThreadGuard)(this)).IsLogicThread ? 4 : 1);
						break;
					case 2:
						return ((BattleThreadGuard)(this)).IsMainThread;
					case 0:
						return (byte)(0) != 0;
					case 1:
						num = (BattleThreadHostGate.IsLogicBorrowedByCurrentThread ? 2 : 0);
						break;
					case 4:
						return (byte)(1) != 0;
					}
				}
			}
		}

		public BattleThreadGuard()
		{
			MainThreadId = Thread.CurrentThread.ManagedThreadId;
			logicThreadId = ((BattleThreadGuard)(this)).MainThreadId;
		}

		public void BindLogicThread()
		{
			((BattleThreadGuard)(this)).BindLogicThreadId((Thread.CurrentThread.ManagedThreadId));
		}

		public void BindLogicThreadId(int threadId)
		{
			logicThreadId = threadId;
		}

		public void SetRunning(bool running)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					logicScopeDepth = ExprUtility.Multiply((-1691519837), (0));
					logicThreadId = ((BattleThreadGuard)(this)).MainThreadId;
					return;
				}
				((BattleThreadGuard)(this)).Running = ((running ? ((byte)1) : ((byte)0))) != 0;
				if (!running)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void AssertLogicDomain(string operation)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					long num2 = ((BattleThreadGuard)(this)).LogicAssertionCount;
					((BattleThreadGuard)(this)).LogicAssertionCount = (num2 + ExprUtility.Xor((-2097817526), (-2097817525)));
					if (((BattleThreadGuard)(this)).IsLogicDomainThread)
					{
						return;
					}
					break;
				}
				case 0:
				{
					long num2 = ((BattleThreadGuard)(this)).ViolationCount;
					((BattleThreadGuard)(this)).ViolationCount = (num2 + (1));
					object[] array = new object[5];
					array[ExprUtility.Multiply((-1691519837), (0))] = operation;
					array[1] = Thread.CurrentThread.ManagedThreadId;
					array[2] = ((BattleThreadGuard)(this)).LogicThreadId;
					array[3] = ((BattleThreadGuard)(this)).MainThreadId;
					array[4] = ((BattleThreadGuard)(this)).Running;
					throw new InvalidOperationException(string.Format("{0} (current={1}, logic={2}, main={3}, running={4})", array));
				}
				}
				num = 0;
			}
		}

		public void AssertMainThread(string operation)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					long num2 = ((BattleThreadGuard)(this)).MainAssertionCount;
					((BattleThreadGuard)(this)).MainAssertionCount = (num2 + (1));
					if (((BattleThreadGuard)(this)).IsMainThread)
					{
						return;
					}
					break;
				}
				case 1:
				{
					long num2 = ((BattleThreadGuard)(this)).ViolationCount;
					((BattleThreadGuard)(this)).ViolationCount = (num2 + (1));
					throw new InvalidOperationException(operation);
				}
				}
				num = 1;
			}
		}

		public LogicScope EnterLogicScope(string operation)
		{
			((BattleThreadGuard)(this)).AssertLogicDomain((string)(operation));
			logicScopeDepth += ExprUtility.Xor((-2097817526), (-2097817525));
			return new LogicScope(this);
		}

		private void ExitLogicScope()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (logicScopeDepth > ExprUtility.Multiply((-1691519837), (0)))
					{
						break;
					}
					return;
				case 0:
					logicScopeDepth = ExprUtility.Subtract((logicScopeDepth), (1));
					return;
				}
				num = 0;
			}
		}
	}
}
