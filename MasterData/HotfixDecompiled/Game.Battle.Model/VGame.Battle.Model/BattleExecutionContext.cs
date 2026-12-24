namespace VGame.Battle.Model
{
	public sealed class BattleExecutionContext : BattleLogicScopeContext, IDisposable
	{
		public readonly struct ExecutionScope : IDisposable
		{
			private readonly BattleExecutionContext context;

			private readonly BattleExecutionContext previous;

			private readonly ILogicThreadWait previousWait;

			private readonly BattleThreadGuard.LogicScope threadScope;

			private readonly bool commitOnExit;

			private readonly bool swappedBoundary;

			private readonly IThreadBoundary previousBoundary;

			internal ExecutionScope(BattleExecutionContext context, BattleExecutionContext previous, ILogicThreadWait previousWait, BattleThreadGuard.LogicScope threadScope, bool commitOnExit, bool swappedBoundary, IThreadBoundary previousBoundary)
			{
				this.context = context;
				this.previous = previous;
				this.previousWait = previousWait;
				this.threadScope = threadScope;
				this.commitOnExit = commitOnExit;
				this.swappedBoundary = swappedBoundary;
				this.previousBoundary = previousBoundary;
			}

			public unsafe void Dispose()
			{
				int num;
				if (TraceRt.On)
				{
					num = 13;
					goto IL_000b;
				}
				goto IL_007f;
				IL_007f:
				num = 4;
				goto IL_000b;
				IL_000b:
				BattleExecutionContext battleExecutionContext2 = default;
				IBattleWorldOutput battleWorldOutput2 = default;
				while (true)
				{
					BattleExecutionContext battleExecutionContext;
					switch (num)
					{
					case 10:
						((BattleThreadGuard.LogicScope*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref threadScope)))->Dispose();
						if (commitOnExit)
						{
							num = 12;
							continue;
						}
						return;
					case 5:
						if (swappedBoundary)
						{
							num = 0;
							continue;
						}
						goto IL_01a4;
					case 1:
						if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope)
						{
							num = 3;
							continue;
						}
						return;
					case 8:
						LogicThreadWait.Current = (ILogicThreadWait)(previousWait);
						goto IL_0052;
					case 4:
						if (BattleLogicScopeContext.activeContext == context)
						{
							num = 2;
							continue;
						}
						goto IL_005a;
					case 12:
						if (context != null)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						battleExecutionContext = previous;
						if (TraceRt.On)
						{
							battleExecutionContext2 = battleExecutionContext;
							num = 14;
							continue;
						}
						goto IL_01f1;
					case 0:
						ThreadBoundary.Current = (IThreadBoundary)(previousBoundary);
						goto IL_01a4;
					case 9:
						((IBattleWorldOutput)(battleWorldOutput2)).Commit();
						return;
					case 11:
						BattleLogicScopeContext.activeContext = battleExecutionContext2;
						goto IL_005a;
					case 6:
						if (context != null)
						{
							num = 8;
							continue;
						}
						goto IL_0052;
					case 7:
						return;
					case 14:
						battleExecutionContext = battleExecutionContext2;
						TraceRt.WO((battleExecutionContext), (119779945));
						goto IL_01f1;
					case 3:
						{
							IBattleWorldOutput battleWorldOutput = ((BattleExecutionContext)(context)).World;
							if (battleWorldOutput == null)
							{
								battleWorldOutput2 = battleWorldOutput;
								num = 7;
							}
							else
							{
								battleWorldOutput2 = battleWorldOutput;
								num = 9;
							}
							continue;
						}
						IL_0052:
						num = 5;
						continue;
						IL_01a4:
						num = 10;
						continue;
						IL_01f1:
						battleExecutionContext2 = battleExecutionContext;
						num = 11;
						continue;
						IL_005a:
						num = 6;
						continue;
					}
					break;
				}
				TraceRt.E0((476066775));
				goto IL_007f;
			}
		}

		internal IThreadBoundary WorkerBoundary;

		private int state;

		private long legacyLoadingWorkerAccessCount;

		private volatile bool workerThreadActive;

		public volatile int RecordedEndFrame;

		private volatile bool deferMainPresentation;

		private int paused;

		public BattleExecutionContextState State => (BattleExecutionContextState)Volatile.Read(ref state);

		public BattleClock Clock { get; }

		public BattleThreadGuard ThreadGuard { get; }

		public BattleEventBus Events { get; }

		public BattleConfigSnapshot Config { get; }

		public BattleRuntimePool Pool { get; }

		public BattleProtocolRuntime Protocol { get; }

		public IBattleTimerService Timer
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				IBattleTimerService battleTimerService = default;
				BattleExecutionContext battleExecutionContext = default;
				while (true)
				{
					BattleExecutionContext battleExecutionContext2;
					IBattleTimerService battleTimerService2;
					switch (num)
					{
					default:
						battleExecutionContext2 = this;
						battleTimerService2 = value;
						if (TraceRt.On)
						{
							battleTimerService = battleTimerService2;
							battleExecutionContext = battleExecutionContext2;
							num = 2;
							break;
						}
						goto IL_0051;
					case 2:
						battleExecutionContext2 = battleExecutionContext;
						battleTimerService2 = battleTimerService;
						TraceRt.WO((battleTimerService2), (393049276));
						goto IL_0051;
					case 0:
						{
							battleExecutionContext.<Timer>k__BackingField = battleTimerService;
							return;
						}
						IL_0051:
						battleTimerService = battleTimerService2;
						battleExecutionContext = battleExecutionContext2;
						num = 0;
						break;
					}
				}
			}
		}

		public IBattleRandomService Random
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				BattleExecutionContext battleExecutionContext = default;
				IBattleRandomService battleRandomService = default;
				while (true)
				{
					BattleExecutionContext battleExecutionContext2;
					IBattleRandomService battleRandomService2;
					switch (num)
					{
					case 1:
						battleExecutionContext2 = battleExecutionContext;
						battleRandomService2 = battleRandomService;
						TraceRt.WO((battleRandomService2), (128883057));
						goto IL_0051;
					default:
						battleExecutionContext2 = this;
						battleRandomService2 = value;
						if (TraceRt.On)
						{
							battleRandomService = battleRandomService2;
							battleExecutionContext = battleExecutionContext2;
							num = 1;
							break;
						}
						goto IL_0051;
					case 0:
						{
							battleExecutionContext.<Random>k__BackingField = battleRandomService;
							return;
						}
						IL_0051:
						battleRandomService = battleRandomService2;
						battleExecutionContext = battleExecutionContext2;
						num = 0;
						break;
					}
				}
			}
		}

		public IBattleWorldOutput World
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				BattleExecutionContext battleExecutionContext = default;
				IBattleWorldOutput battleWorldOutput = default;
				while (true)
				{
					BattleExecutionContext battleExecutionContext2;
					IBattleWorldOutput battleWorldOutput2;
					switch (num)
					{
					case 1:
						battleExecutionContext2 = battleExecutionContext;
						battleWorldOutput2 = battleWorldOutput;
						TraceRt.WO((battleWorldOutput2), (520418571));
						goto IL_0051;
					default:
						battleExecutionContext2 = this;
						battleWorldOutput2 = value;
						if (TraceRt.On)
						{
							battleWorldOutput = battleWorldOutput2;
							battleExecutionContext = battleExecutionContext2;
							num = 1;
							break;
						}
						goto IL_0051;
					case 0:
						{
							battleExecutionContext.<World>k__BackingField = battleWorldOutput;
							return;
						}
						IL_0051:
						battleWorldOutput = battleWorldOutput2;
						battleExecutionContext = battleExecutionContext2;
						num = 0;
						break;
					}
				}
			}
		}

		public IBattleLogService Log
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				IBattleLogService battleLogService = default;
				BattleExecutionContext battleExecutionContext = default;
				while (true)
				{
					BattleExecutionContext battleExecutionContext2;
					IBattleLogService battleLogService2;
					switch (num)
					{
					default:
						battleExecutionContext2 = this;
						battleLogService2 = value;
						if (TraceRt.On)
						{
							battleLogService = battleLogService2;
							battleExecutionContext = battleExecutionContext2;
							num = 2;
							break;
						}
						goto IL_004b;
					case 2:
						battleExecutionContext2 = battleExecutionContext;
						battleLogService2 = battleLogService;
						TraceRt.WO((battleLogService2), (516797557));
						goto IL_004b;
					case 0:
						{
							battleExecutionContext.<Log>k__BackingField = battleLogService;
							return;
						}
						IL_004b:
						battleLogService = battleLogService2;
						battleExecutionContext = battleExecutionContext2;
						num = 0;
						break;
					}
				}
			}
		}

		public BattleLegacyService EnabledLegacyServices
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				BattleExecutionContext battleExecutionContext = default;
				int num2 = default;
				while (true)
				{
					BattleExecutionContext battleExecutionContext2;
					int num3;
					switch (num)
					{
					case 2:
						battleExecutionContext2 = battleExecutionContext;
						num3 = TraceRt.WI((num2), (329714584));
						goto IL_0050;
					default:
						battleExecutionContext2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleExecutionContext = battleExecutionContext2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 1:
						{
							battleExecutionContext.<EnabledLegacyServices>k__BackingField = (BattleLegacyService)num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleExecutionContext = battleExecutionContext2;
						num = 1;
						break;
					}
				}
			}
		}

		public long LegacyEventAccessCount { get; private set; }

		public long LegacyTimerAccessCount { get; private set; }

		public long LegacyTimeAccessCount { get; private set; }

		public long LegacyConfigAccessCount { get; private set; }

		public long LegacyResourceAccessCount { get; private set; }

		public long StartCount { get; private set; }

		public long StopCount { get; private set; }

		public long IgnoredTerminalScopeCount { get; private set; }

		public long IgnoredTailTickCount { get; private set; }

		public long IgnoredTailInputCount { get; private set; }

		public int EventListenerCountAtStop
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				int num2 = default;
				BattleExecutionContext battleExecutionContext = default;
				while (true)
				{
					BattleExecutionContext battleExecutionContext2;
					int num3;
					switch (num)
					{
					default:
						battleExecutionContext2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleExecutionContext = battleExecutionContext2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						battleExecutionContext2 = battleExecutionContext;
						num3 = TraceRt.WI((num2), (65921061));
						goto IL_004a;
					case 2:
						{
							battleExecutionContext.<EventListenerCountAtStop>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleExecutionContext = battleExecutionContext2;
						num = 2;
						break;
					}
				}
			}
		}

		public long PoolOutstandingAtStop
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				BattleExecutionContext battleExecutionContext = default;
				long num2 = default;
				while (true)
				{
					BattleExecutionContext battleExecutionContext2;
					long num3;
					switch (num)
					{
					case 0:
						battleExecutionContext2 = battleExecutionContext;
						num3 = TraceRt.WL((num2), (259217365));
						goto IL_004a;
					default:
						battleExecutionContext2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleExecutionContext = battleExecutionContext2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 1:
						{
							battleExecutionContext.<PoolOutstandingAtStop>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleExecutionContext = battleExecutionContext2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool IsRunning => ((BattleExecutionContext)(this)).State == (BattleExecutionContextState)2;

		public override bool IsOnRunningLogicThread
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((BattleThreadGuard)(((BattleExecutionContext)(this)).ThreadGuard)).IsLogicThread;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((!((BattleExecutionContext)(this)).IsRunning) ? 2 : 0);
				}
			}
		}

		public bool WorkerThreadActive => workerThreadActive;

		public bool DeferMainPresentation => deferMainPresentation;

		public bool MainPresentationDeferred
		{
			get
			{
								goto __obf_state_2436_default;
				__obf_state_2436_2:
					if (!workerThreadActive)
					{
						goto __obf_state_2436_3;
					}
					goto IL_001e;
				__obf_state_2436_3:
					return ((BattleThreadGuard)(((BattleExecutionContext)(this)).ThreadGuard)).IsMainThread;
				__obf_state_2436_default:
					if (deferMainPresentation)
					{
						goto __obf_state_2436_2;
					}
					goto IL_001e;
				__obf_state_2436_1:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_001e:
					goto __obf_state_2436_1;


			}
		}

		public bool IsPaused => (uint)Volatile.Read(ref paused) > (uint)(0);

		public long LogicTickIndex => ((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(this)).Clock)).Logic)).TickIndex;

		public long LegacyLoadingWorkerAccessCount => Interlocked.Read(ref legacyLoadingWorkerAccessCount);

		public bool CanEnterLogicScope
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((BattleExecutionContext)(this)).State == (BattleExecutionContextState)2;
					case 1:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					num = ((((BattleExecutionContext)(this)).State != (BattleExecutionContextState)(1)) ? 0 : 1);
				}
			}
		}

		public static BattleExecutionContext Current => (BattleExecutionContext)BattleLogicScopeContext.activeContext;

		public BattleExecutionContext(BattleProtocolRuntime protocol, long originalFixedDeltaRaw)
		{
			int num = 0;
			BattleExecutionContext battleExecutionContext = default;
			BattleProtocolRuntime battleProtocolRuntime = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					throw new System.ArgumentNullException("protocol");
				case 1:
					battleExecutionContext.Protocol = battleProtocolRuntime;
					ThreadGuard = new BattleThreadGuard();
					Clock = new BattleClock(originalFixedDeltaRaw);
					Events = new BattleEventBus(((BattleExecutionContext)(this)).ThreadGuard);
					Config = new BattleConfigSnapshot();
					Pool = new BattleRuntimePool(((BattleExecutionContext)(this)).ThreadGuard);
					Volatile.Write(ref state, 0);
					return;
				}
				RecordedEndFrame = -1;
				base..ctor();
				if (protocol == null)
				{
					battleProtocolRuntime = protocol;
					battleExecutionContext = this;
					num = 2;
				}
				else
				{
					battleProtocolRuntime = protocol;
					battleExecutionContext = this;
					num = 1;
				}
			}
		}

		public static void ClearThreadLocal()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0055;
			IL_0055:
			num = 3;
			goto IL_0008;
			IL_0008:
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						num = 2;
						continue;
					}
					goto IL_007d;
				case 2:
					obj2 = obj;
					TraceRt.WO((obj2), (164374437));
					goto IL_007d;
				case 1:
					{
						BattleLogicScopeContext.activeContext = (BattleLogicScopeContext)obj;
						return;
					}
					IL_007d:
					obj = obj2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((95135771));
			goto IL_0055;
		}

		public void Prepare(object tables, IBattleTimerService timer, IBattleRandomService random, IBattleLogService log, BattleLegacyService enabledLegacyServices)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0069;
			IL_0069:
			num = 2;
			goto IL_000b;
			IL_000b:
			IBattleTimerService battleTimerService = default;
			BattleExecutionContext battleExecutionContext3 = default;
			BattleExecutionContext battleExecutionContext2 = default;
			IBattleRandomService battleRandomService = default;
			IBattleLogService battleLogService = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((BattleConfigSnapshot)(((BattleExecutionContext)(this)).Config)).Capture((tables));
					if (timer == null)
					{
						battleTimerService = timer;
						battleExecutionContext3 = this;
						num = 5;
					}
					else
					{
						battleTimerService = timer;
						battleExecutionContext3 = this;
						num = 9;
					}
					continue;
				case 7:
					((BattleExecutionContext)(battleExecutionContext2)).Random = (IBattleRandomService)(battleRandomService);
					if (log == null)
					{
						battleLogService = log;
						battleExecutionContext = this;
						num = 4;
					}
					else
					{
						battleLogService = log;
						battleExecutionContext = this;
						num = 8;
					}
					continue;
				case 9:
					((BattleExecutionContext)(battleExecutionContext3)).Timer = (IBattleTimerService)(battleTimerService);
					if (random == null)
					{
						battleRandomService = random;
						battleExecutionContext2 = this;
						num = 3;
					}
					else
					{
						battleRandomService = random;
						battleExecutionContext2 = this;
						num = 7;
					}
					continue;
				case 1:
					throw new InvalidOperationException("Battle execution context can only be prepared once.");
				case 5:
					throw new System.ArgumentNullException("timer");
				case 3:
					throw new System.ArgumentNullException("random");
				case 4:
					throw new System.ArgumentNullException("log");
				case 2:
					num = ((((BattleExecutionContext)(this)).State == BattleExecutionContextState.Created) ? 6 : 1);
					continue;
				case 8:
					((BattleExecutionContext)(battleExecutionContext)).Log = (IBattleLogService)(battleLogService);
					((BattleEventBus)(((BattleExecutionContext)(this)).Events)).ExceptionHandler = (Action<Exception>)((Action<Exception>)((Exception exception) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 0;
							goto IL_0008;
						}
						goto IL_0041;
						IL_0041:
						num2 = 1;
						goto IL_0008;
						IL_0008:
						switch (num2)
						{
						case 1:
							((IBattleLogService)(((BattleExecutionContext)(this)).Log)).Error((string)(ZString.Concat((string)("Battle event listener failed: "), (Exception)(exception))));
							return;
						}
						TraceRt.E0((ExprUtility.Add((-1491778082), (1630170487))));
						goto IL_0041;
					}));
					((BattleExecutionContext)(this)).EnabledLegacyServices = (BattleLegacyService)((int)enabledLegacyServices);
					Volatile.Write(ref state, ExprUtility.Xor((-2097817526), (-2097817525)));
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1405299987), (1529173325))));
			goto IL_0069;
		}

		public void AttachWorld(IBattleWorldOutput world)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0071;
			IL_0071:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					throw new InvalidOperationException("Battle world output must be attached before the context starts.");
				case 0:
					num = ((((BattleExecutionContext)(this)).State != (BattleExecutionContextState)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 1);
					continue;
				case 1:
					((BattleExecutionContext)(this)).World = (IBattleWorldOutput)(world);
					return;
				}
				break;
			}
			TraceRt.E0((274879681));
			goto IL_0071;
		}

		public void EnsureRunning()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_007c;
			IL_007c:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((BattleExecutionContext)(this)).State != (BattleExecutionContextState)(1)) ? 0 : 2);
					continue;
				case 3:
					if (((BattleExecutionContext)(this)).State != (BattleExecutionContextState)2)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					throw new InvalidOperationException("Battle execution context is not ready to start.");
				case 2:
				{
					((BattleThreadGuard)(((BattleExecutionContext)(this)).ThreadGuard)).BindLogicThread();
					((BattleConfigSnapshot)(((BattleExecutionContext)(this)).Config)).Freeze();
					((BattleThreadGuard)(((BattleExecutionContext)(this)).ThreadGuard)).SetRunning((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					Volatile.Write(ref state, 2);
					long num2 = ((BattleExecutionContext)(this)).StartCount;
					((BattleExecutionContext)(this)).StartCount = (ExprUtility.Add((num2), (1)));
					return;
				}
				}
				break;
			}
			TraceRt.E0((409067654));
			goto IL_007c;
		}

		public ExecutionScope EnterLogicScope(string operation, bool commitOnExit = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_019f;
			IL_019f:
			num = 6;
			goto IL_000c;
			IL_000c:
			BattleThreadGuard.LogicScope threadScope = default;
			BattleExecutionContext previous = default;
			ILogicThreadWait previousWait = default;
			BattleExecutionContext battleExecutionContext = default;
			IThreadBoundary threadBoundary = default;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				BattleExecutionContext battleExecutionContext2;
				int num2;
				switch (num)
				{
				case 1:
					if (((BattleExecutionContext)(this)).MainPresentationDeferred)
					{
						num = 8;
						continue;
					}
					goto IL_015c;
				case 6:
					((BattleExecutionContext)(this)).EnsureRunning();
					threadScope = ((BattleThreadGuard)(((BattleExecutionContext)(this)).ThreadGuard)).EnterLogicScope((string)(operation));
					previous = BattleExecutionContext.Current;
					previousWait = LogicThreadWait.Current;
					battleExecutionContext2 = this;
					if (TraceRt.On)
					{
						battleExecutionContext = battleExecutionContext2;
						num = 2;
						continue;
					}
					goto IL_01b9;
				case 8:
					num2 = ((((threadBoundary == WorkerBoundary) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01c7;
				case 7:
					flag = (byte)num3 != 0;
					if (flag)
					{
						num = 0;
						continue;
					}
					goto IL_0058;
				case 2:
					battleExecutionContext2 = battleExecutionContext;
					TraceRt.WO((battleExecutionContext2), (135539257));
					goto IL_01b9;
				case 4:
					BattleLogicScopeContext.activeContext = battleExecutionContext;
					LogicThreadWait.Current = (ILogicThreadWait)(((BattleExecutionContext)(this)).Timer);
					threadBoundary = ThreadBoundary.Current;
					if (WorkerBoundary != null)
					{
						num = 1;
						continue;
					}
					goto IL_015c;
				case 9:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01c7;
				case 0:
					ThreadBoundary.Current = (IThreadBoundary)(WorkerBoundary);
					goto IL_0058;
				case 3:
					{
						return new ExecutionScope(this, previous, previousWait, threadScope, commitOnExit, flag, threadBoundary);
					}
					IL_01b9:
					battleExecutionContext = battleExecutionContext2;
					num = 4;
					continue;
					IL_0058:
					num = 3;
					continue;
					IL_01c7:
					num3 = num2;
					num = 7;
					continue;
					IL_015c:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E1((257302556), (commitOnExit ? 1 : 0));
			goto IL_019f;
		}

		public bool TryEnterLogicScope(string operation, out ExecutionScope scope, bool commitOnExit = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 4;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((BattleExecutionContext)(this)).State != (BattleExecutionContextState)3)
					{
						num = 5;
						continue;
					}
					goto IL_0051;
				case 6:
					num = ((((BattleExecutionContext)(this)).State != (BattleExecutionContextState)5) ? 1 : 8);
					continue;
				case 0:
					throw new InvalidOperationException("Battle execution context is not ready to enter logic.");
				case 8:
					throw new InvalidOperationException("Battle execution context is faulted.");
				case 5:
					if (((BattleExecutionContext)(this)).State == (BattleExecutionContextState)(4))
					{
						goto IL_0051;
					}
					num = 6;
					continue;
				case 1:
					num = ((!((BattleExecutionContext)(this)).CanEnterLogicScope) ? 0 : 7);
					continue;
				case 3:
				{
					long num2 = ((BattleExecutionContext)(this)).IgnoredTerminalScopeCount;
					((BattleExecutionContext)(this)).IgnoredTerminalScopeCount = (num2 + ExprUtility.Xor((-2097817526), (-2097817525)));
					scope = default;
					return (byte)(0) != 0;
				}
				case 7:
					{
						scope = ((BattleExecutionContext)(this)).EnterLogicScope((string)(operation), ((commitOnExit ? ((byte)1) : ((byte)0))) != 0);
						return (byte)(1) != 0;
					}
					IL_0051:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((276207428), (commitOnExit ? 1 : 0));
			goto IL_0049;
		}

		public bool TryAllowLegacyLoadingWorker()
		{
						goto __obf_state_2437_default;
			__obf_state_2437_3:
				if (!((BattleExecutionContext)(this)).CanEnterLogicScope)
				{
					goto IL_0056;
				}
				goto __obf_state_2437_2;
			__obf_state_2437_1:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_2437_4:
				if (((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(this)).Clock)).Logic)).TickIndex == 0L)
				{
					goto __obf_state_2437_3;
				}
				goto IL_0056;
			__obf_state_2437_default:
				if (!((BattleThreadGuard)(((BattleExecutionContext)(this)).ThreadGuard)).IsLogicThread)
				{
					goto __obf_state_2437_4;
				}
				goto IL_0056;
			__obf_state_2437_2:
				{
					Interlocked.Increment(ref legacyLoadingWorkerAccessCount);
					return (byte)(1) != 0;
				}
			IL_0056:
				goto __obf_state_2437_1;


		}

		public void RecordIgnoredTailTick()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				long num2 = ((BattleExecutionContext)(this)).IgnoredTailTickCount;
				((BattleExecutionContext)(this)).IgnoredTailTickCount = (num2 + (1));
				return;
			}
			}
			TraceRt.E0((494897305));
			goto IL_0018;
		}

		public void RecordIgnoredTailInput()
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
			switch (num)
			{
			case 1:
			{
				long num2 = ((BattleExecutionContext)(this)).IgnoredTailInputCount;
				((BattleExecutionContext)(this)).IgnoredTailInputCount = (num2 + (1));
				return;
			}
			}
			TraceRt.E0((ExprUtility.Add((1100877821), (-683267667))));
			goto IL_0041;
		}

		public void SetWorkerThreadActive(bool active)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				workerThreadActive = active;
				return;
			}
			TraceRt.E1((186895066), (active ? 1 : 0));
			goto IL_0030;
		}

		public void SetDeferMainPresentation(bool enabled)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				deferMainPresentation = enabled;
				return;
			}
			TraceRt.E1((469120643), (enabled ? 1 : 0));
			goto IL_0021;
		}

		public void SetPaused(bool value)
		{
			int num = 3;
			ref int reference2 = default;
			ref int location = default;
			int value2 = default;
			while (true)
			{
				ref int reference;
				int num2;
				switch (num)
				{
				case 2:
					reference = ref reference2;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0071;
				case 1:
					reference = ref reference2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0071;
				case 0:
					{
						Volatile.Write(ref location, value2);
						return;
					}
					IL_0071:
					value2 = num2;
					location = ref reference;
					num = 0;
					continue;
				}
				ref int reference3 = ref paused;
				if (!value)
				{
					reference2 = ref reference3;
					num = 1;
				}
				else
				{
					reference2 = ref reference3;
					num = 2;
				}
			}
		}

		public void BeginTick(int expectedFrameIndex, bool advanceFrame, long externalTimeScaleRaw)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0072;
			IL_0072:
			num = 4;
			goto IL_000b;
			IL_000b:
			IBattleLogicTickTimerService battleLogicTickTimerService = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((BattleClock)(((BattleExecutionContext)(this)).Clock)).RecordPreBattleTick((externalTimeScaleRaw));
					goto IL_00c1;
				case 4:
					((BattleThreadGuard)(((BattleExecutionContext)(this)).ThreadGuard)).AssertLogicDomain((string)("BattleExecutionContext.BeginTick"));
					num = ((!advanceFrame) ? 5 : 0);
					continue;
				case 2:
					((IBattleLogicTickTimerService)(battleLogicTickTimerService)).Advance();
					goto IL_00cc;
				case 0:
					((BattleClock)(((BattleExecutionContext)(this)).Clock)).BeginLogicTick((expectedFrameIndex), (externalTimeScaleRaw));
					goto IL_00c1;
				case 3:
					battleLogicTickTimerService = ((BattleExecutionContext)(this)).Timer as IBattleLogicTickTimerService;
					if (battleLogicTickTimerService != null)
					{
						num = 2;
						continue;
					}
					goto IL_00cc;
				case 1:
					{
						((BattleEventBus)(((BattleExecutionContext)(this)).Events)).Publish((new BattleLogicTickDomainEvent(((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(this)).Clock)).Logic)).TickIndex, expectedFrameIndex, (byte)(0) != 0)));
						return;
					}
					IL_00c1:
					num = 3;
					continue;
					IL_00cc:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E3((366114825), (expectedFrameIndex), (advanceFrame ? 1 : 0), ((int)ExprUtility.Xor((externalTimeScaleRaw), (externalTimeScaleRaw >> 32))));
			goto IL_0072;
		}

		public void CompleteTick(int frameIndex)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BattleThreadGuard)(((BattleExecutionContext)(this)).ThreadGuard)).AssertLogicDomain((string)("BattleExecutionContext.CompleteTick"));
				((BattleEventBus)(((BattleExecutionContext)(this)).Events)).Publish((new BattleLogicTickDomainEvent(((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(this)).Clock)).Logic)).TickIndex, frameIndex, (byte)(1) != 0)));
				return;
			}
			TraceRt.E1((71071332), (frameIndex));
			goto IL_0039;
		}

		public void RecordMainFixedPulse(long sourceFrame, long sourceTimeRaw, long fixedDeltaRaw)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BattleThreadGuard)(((BattleExecutionContext)(this)).ThreadGuard)).AssertMainThread((string)("BattleExecutionContext.RecordMainFixedPulse"));
				((BattleClock)(((BattleExecutionContext)(this)).Clock)).RecordMainFixedPulse((sourceFrame), (sourceTimeRaw), (fixedDeltaRaw));
				return;
			}
			TraceRt.E3((125190600), ((int)(sourceFrame ^ (sourceFrame >> 32))), ((int)ExprUtility.Xor((sourceTimeRaw), (sourceTimeRaw >> 32))), ((int)(fixedDeltaRaw ^ ExprUtility.ShiftRight((fixedDeltaRaw), (32)))));
			goto IL_0018;
		}

		public void RecordLegacyAccess(BattleLegacyService service)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					long num2 = ((BattleExecutionContext)(this)).LegacyEventAccessCount;
					((BattleExecutionContext)(this)).LegacyEventAccessCount = (ExprUtility.Add((num2), (1)));
					return;
				}
				case 7:
				{
					long num2 = ((BattleExecutionContext)(this)).LegacyResourceAccessCount;
					((BattleExecutionContext)(this)).LegacyResourceAccessCount = (ExprUtility.Add((num2), (1)));
					return;
				}
				case 6:
					num = ((service != (BattleLegacyService)8) ? 2 : 3);
					continue;
				case 2:
					if (service != (BattleLegacyService)16)
					{
						return;
					}
					num = 7;
					continue;
				case 0:
				{
					long num2 = ((BattleExecutionContext)(this)).LegacyTimeAccessCount;
					((BattleExecutionContext)(this)).LegacyTimeAccessCount = (num2 + (1));
					return;
				}
				case 5:
				{
					long num2 = ((BattleExecutionContext)(this)).LegacyTimerAccessCount;
					((BattleExecutionContext)(this)).LegacyTimerAccessCount = (num2 + (1));
					return;
				}
				case 3:
				{
					long num2 = ((BattleExecutionContext)(this)).LegacyConfigAccessCount;
					((BattleExecutionContext)(this)).LegacyConfigAccessCount = (num2 + ExprUtility.Xor((-2097817526), (-2097817525)));
					return;
				}
				}
				switch (service - (1))
				{
				case BattleLegacyService.EventSystem | BattleLegacyService.LogicTimer:
					num = 0;
					break;
				default:
					num = 6;
					break;
				case BattleLegacyService.EventSystem:
					num = 5;
					break;
				case BattleLegacyService.None:
					num = 4;
					break;
				case BattleLegacyService.LogicTimer:
					return;
				}
			}
		}

		public void Stop()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 5;
			goto IL_0008;
			IL_0008:
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					obj = null;
					if (TraceRt.On)
					{
						obj2 = obj;
						num = 1;
						continue;
					}
					goto IL_01ba;
				case 5:
					if (((BattleExecutionContext)(this)).State != (BattleExecutionContextState)(4))
					{
						num = 3;
						continue;
					}
					return;
				case 7:
					Volatile.Write(ref state, 3);
					((BattleExecutionContext)(this)).EventListenerCountAtStop = (((BattleEventBus)(((BattleExecutionContext)(this)).Events)).ListenerCount);
					((BattleExecutionContext)(this)).PoolOutstandingAtStop = (((BattleRuntimePool)(((BattleExecutionContext)(this)).Pool)).RentCount - ((BattleRuntimePool)(((BattleExecutionContext)(this)).Pool)).ReturnCount);
					((BattleEventBus)(((BattleExecutionContext)(this)).Events)).Clear();
					((BattleRuntimePool)(((BattleExecutionContext)(this)).Pool)).Clear();
					((BattleThreadGuard)(((BattleExecutionContext)(this)).ThreadGuard)).SetRunning((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (BattleLogicScopeContext.activeContext == this)
					{
						num = 6;
						continue;
					}
					goto IL_01a3;
				case 0:
					BattleLogicScopeContext.activeContext = (BattleLogicScopeContext)obj2;
					goto IL_01a3;
				case 3:
					if (((BattleExecutionContext)(this)).State != BattleExecutionContextState.Created)
					{
						num = 7;
						continue;
					}
					return;
				case 1:
					obj = obj2;
					TraceRt.WO((obj), (419319392));
					goto IL_01ba;
				case 4:
					{
						Volatile.Write(ref state, 4);
						long num2 = ((BattleExecutionContext)(this)).StopCount;
						((BattleExecutionContext)(this)).StopCount = (ExprUtility.Add((num2), (1)));
						return;
					}
					IL_01ba:
					obj2 = obj;
					num = 0;
					continue;
					IL_01a3:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((54837287));
			goto IL_0030;
		}

		public void Dispose()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BattleExecutionContext)(this)).Stop();
				return;
			}
			TraceRt.E0((502087906));
			goto IL_0021;
		}
	}
}
