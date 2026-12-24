namespace VGame.Battle.Model
{
	public sealed class BattleThreadHost : IBattleThreadHost, IDisposable
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass206_0
		{
			public BattleThreadHost <>4__this;

			public IBattleAutonomousWorkerKernel autonomousKernel;

			internal BattleWorkerStep <Run>b__0()
			{
				return ((IBattleAutonomousWorkerKernel)(autonomousKernel)).ExecuteScheduledTick((BattleThreadHost.ExternalTimeScaleRaw), ((((uint)((BattleThreadHost)(<>4__this)).ExternalPausedFlag > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		private static readonly HashSet<BattleThreadHost> activeHosts;

		private static BattleThreadHost[] activeHostArray;

		private static readonly HashSet<BattleThreadHost> liveRunHosts;

		private static readonly HashSet<BattleThreadHost> abandonedHosts;

		private static readonly object activeHostsGate;

		private const int WorkerJoinSlackMilliseconds = 1000;

		private static readonly object logicBorrowGate;

		private static int logicBorrowRequested;

		private static int logicBorrowedByMain;

		private static int logicBorrowOwnerThreadId;

		private static readonly BattleWorkerManualResetSignal logicBorrowParked;

		private static readonly BattleWorkerManualResetSignal logicBorrowReleased;

		private const int LogicBorrowTimeoutMilliseconds = 2000;

		private const int ParkSliceMilliseconds = 8;

		private static int editorTickPaused;

		private static int editorResumePendingFrame;

		private static int editorResumeUnpausedStreak;

		private static int editorPauseAlignFrame;

		private static int editorPauseAlignWaits;

		private static int editorSyncedFrame;

		private static int editorMainPumpFrame;

		private static int editorStepPermitFrame;

		private const int EditorStepWaitMilliseconds = 500;

		private static long externalTimeScaleRaw;

		private readonly object lifecycleGate;

		private readonly IBattleWorkerKernel kernel;

		private readonly BattleThreadHostOptions options;

		private readonly BattleInputTransport input;

		private readonly BattleOutputTransport output;

		private readonly BattleSnapshotBuffer<BattleWorkerSnapshot> snapshots;

		private readonly BattleWorkerCancellation cancellation;

		private readonly BattleWorkerAutoResetSignal inputAvailable;

		private readonly BattleWorkerAutoResetSignal outputSpaceAvailable;

		private readonly ConcurrentQueue<BattleWorkerResult> outputSpill;

		private readonly BattleWorkerManualResetSignal started;

		private readonly BattleWorkerManualResetSignal stopped;

		private readonly BattleWorkerManualResetSignal editorStepTickCompleted;

		private int editorStepPermits;

		private int parkedForLogicBorrow;

		private int externalPaused;

		private IBattlePresentationLead presentationLead;

		private IBattlePresentationLead pacedLead;

		private readonly BattleFramePacer leadPacer;

		private Thread workerThread;

		private bool disposing;

		private int state;

		private Exception fault;

		private long submitted;

		private long processed;

		private long outputBackpressureCount;

		private long outputBackpressureTimeoutCount;

		private long stopTimeoutCount;

		private long droppedStaleSessionCount;

		private int outputSpillCount;

		private static BattleThreadHost[] ActiveHostArray => Volatile.Read(ref activeHostArray);

		private static bool LogicBorrowRequested => (uint)Volatile.Read(ref logicBorrowRequested) > (uint)(0);

		private static bool LogicBorrowedByMain => (uint)Volatile.Read(ref logicBorrowedByMain) > (uint)ExprUtility.Multiply((-1691519837), (0));

		private static int LogicBorrowOwnerThreadId => Volatile.Read(ref logicBorrowOwnerThreadId);

		internal static bool IsEditorTickPaused => (uint)Volatile.Read(ref editorTickPaused) > (uint)(0);

		private static long ExternalTimeScaleRaw => Volatile.Read(ref externalTimeScaleRaw);

		private bool ParkedForLogicBorrow => (uint)Volatile.Read(ref parkedForLogicBorrow) > (uint)ExprUtility.Multiply((-1691519837), (0));

		private int ExternalPausedFlag => Volatile.Read(ref externalPaused);

		private IBattlePresentationLead PresentationLead => Volatile.Read(ref presentationLead);

		public static bool HasActiveBattleWorker
		{
			get
			{
				int num = 6;
				int num2 = default;
				BattleThreadHost[] array = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_00e0;
					default:
						array = BattleThreadHost.CopyActiveHosts();
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00e0;
					case 2:
						return (byte)(1) != 0;
					case 0:
						if (((BattleThreadHost)(array[num2])).SessionState == (BattleWorkerSessionState)2)
						{
							num = 2;
							break;
						}
						goto IL_005f;
					case 5:
						if (((BattleThreadHost)(array[num2])).IsRunning)
						{
							num = 0;
							break;
						}
						goto IL_005f;
					case 3:
						num = ((num2 < array.Length) ? 5 : 1);
						break;
					case 1:
						{
							return (byte)(0) != 0;
						}
						IL_00e0:
						num = 3;
						break;
						IL_005f:
						num = 4;
						break;
					}
				}
			}
		}

		public static bool IsLogicBorrowedByCurrentThread
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (byte)(0) != 0;
					case 1:
						return Thread.CurrentThread.ManagedThreadId == BattleThreadHost.LogicBorrowOwnerThreadId;
					}
					num = (BattleThreadHost.LogicBorrowedByMain ? 1 : 2);
				}
			}
		}

		public static bool IsLogicOwnedByOtherThread
		{
			get
			{
				int num = 1;
				int num2 = default;
				BattleThreadHost[] array = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 3:
						num = ((num2 >= array.Length) ? 4 : 7);
						break;
					case 0:
						num2 += 1;
						goto IL_00df;
					case 7:
						num = ((!((BattleThreadHost)(array[num2])).OwnsWorld) ? 0 : 8);
						break;
					default:
						if (!ThreadBoundary.IsWorkerThread())
						{
							num = 6;
							break;
						}
						goto IL_0100;
					case 6:
						if (BattleThreadHost.IsLogicBorrowedByCurrentThread)
						{
							goto IL_0100;
						}
						num = 5;
						break;
					case 8:
						return (byte)(1) != 0;
					case 5:
						array = BattleThreadHost.CopyActiveHosts();
						num2 = 0;
						goto IL_00df;
					case 4:
						{
							return (byte)(0) != 0;
						}
						IL_00df:
						num = 3;
						break;
						IL_0100:
						num = 2;
						break;
					}
				}
			}
		}

		private bool OwnsWorld
		{
			get
			{
				int num = 4;
				BattleWorkerSessionState battleWorkerSessionState = default;
				IBattleSessionWorkerKernel battleSessionWorkerKernel = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (byte)(1) != 0;
					case 5:
						battleWorkerSessionState = ((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).SessionState;
						if (battleWorkerSessionState != (BattleWorkerSessionState)(1))
						{
							num = 2;
							break;
						}
						goto IL_0093;
					case 1:
						return battleWorkerSessionState == (BattleWorkerSessionState)3;
					default:
						battleSessionWorkerKernel = kernel as IBattleSessionWorkerKernel;
						num = ((battleSessionWorkerKernel == null) ? 0 : 5);
						break;
					case 2:
						if (battleWorkerSessionState != (BattleWorkerSessionState)2)
						{
							num = 1;
							break;
						}
						goto IL_0093;
					case 3:
						{
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
						IL_0093:
						num = 3;
						break;
					}
				}
			}
		}

		public static bool IsEditorDrivenFrame => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public static bool IsEditorMainPumpCompleted => (byte)(0) != 0;

		public bool IsRunLoopActive
		{
			get
			{
				switch (0)
				{
				default:
				{
					object obj = activeHostsGate;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						default:
							Monitor.Enter(obj, ref lockTaken);
							return ((HashSet<BattleThreadHost>)(liveRunHosts)).Contains((BattleThreadHost)(this));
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
		}

		public bool IsAbandoned
		{
			get
			{
				switch (0)
				{
				default:
				{
					object obj = activeHostsGate;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						default:
							Monitor.Enter(obj, ref lockTaken);
							return ((HashSet<BattleThreadHost>)(abandonedHosts)).Contains((BattleThreadHost)(this));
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
		}

		private long SubmittedCount => Interlocked.Read(ref submitted);

		private long ProcessedCount => Interlocked.Read(ref processed);

		private long BackpressureCount => Interlocked.Read(ref outputBackpressureCount);

		private long BackpressureTimeoutCount => Interlocked.Read(ref outputBackpressureTimeoutCount);

		private long StopTimeoutCount => Interlocked.Read(ref stopTimeoutCount);

		private long DroppedStaleSessionCount => Interlocked.Read(ref droppedStaleSessionCount);

		private int OutputSpillCount => Volatile.Read(ref outputSpillCount);

		public BattleThreadHostState State => (BattleThreadHostState)Volatile.Read(ref state);

		public bool IsRunning => ((BattleThreadHost)(this)).State == (BattleThreadHostState)2;

		public Exception Fault => Volatile.Read(ref fault);

		public bool SupportsSessions => kernel is IBattleSessionWorkerKernel;

		public BattleWorkerSessionState SessionState
		{
			get
			{
				int num = 1;
				IBattleSessionWorkerKernel battleSessionWorkerKernel = default;
				while (true)
				{
					switch (num)
					{
					default:
						battleSessionWorkerKernel = kernel as IBattleSessionWorkerKernel;
						if (battleSessionWorkerKernel == null)
						{
							return (BattleWorkerSessionState)2;
						}
						break;
					case 0:
						return ((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).SessionState;
					}
					num = 0;
				}
			}
		}

		public long ActiveSessionId
		{
			get
			{
				int num = 0;
				IBattleSessionWorkerKernel battleSessionWorkerKernel = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return 0;
					case 1:
						return ((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).ActiveSessionId;
					}
					battleSessionWorkerKernel = kernel as IBattleSessionWorkerKernel;
					num = ((battleSessionWorkerKernel == null) ? 2 : 1);
				}
			}
		}

		public long LastDetachedSessionId
		{
			get
			{
				int num = 2;
				IBattleSessionWorkerKernel battleSessionWorkerKernel = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return ((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).LastDetachedSessionId;
					}
					battleSessionWorkerKernel = kernel as IBattleSessionWorkerKernel;
					num = ((battleSessionWorkerKernel == null) ? 1 : 0);
				}
			}
		}

		public Exception SessionFault
		{
			get
			{
				int num = 2;
				IBattleSessionWorkerKernel battleSessionWorkerKernel = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((BattleThreadHost)(this)).Fault;
					case 1:
						return ((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).SessionFault;
					}
					battleSessionWorkerKernel = kernel as IBattleSessionWorkerKernel;
					num = ((battleSessionWorkerKernel != null) ? 1 : 0);
				}
			}
		}

		public bool ExecutesOnCaller => (byte)(0) != 0;

		public int QueuedInputCount => ((BattleInputTransport)(input)).Count;

		private static void SetActiveHostArray(BattleThreadHost[] hosts)
		{
			Volatile.Write(ref activeHostArray, hosts);
		}

		private static void SetLogicBorrowRequested(bool value)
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
				case 1:
					reference = ref reference2;
					num2 = 1;
					goto IL_0067;
				case 2:
					reference = ref reference2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0067;
				case 0:
					{
						Volatile.Write(ref location, value2);
						return;
					}
					IL_0067:
					value2 = num2;
					location = ref reference;
					num = 0;
					continue;
				}
				if (!value)
				{
					reference2 = ref logicBorrowRequested;
					num = 2;
				}
				else
				{
					reference2 = ref logicBorrowRequested;
					num = 1;
				}
			}
		}

		private static void SetLogicBorrowedByMain(bool value)
		{
			int num = 1;
			ref int reference2 = default;
			ref int location = default;
			int value2 = default;
			while (true)
			{
				ref int reference;
				int num2;
				switch (num)
				{
				case 3:
					reference = ref reference2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0067;
				case 2:
					reference = ref reference2;
					num2 = 1;
					goto IL_0067;
				case 0:
					{
						Volatile.Write(ref location, value2);
						return;
					}
					IL_0067:
					value2 = num2;
					location = ref reference;
					num = 0;
					continue;
				}
				if (!value)
				{
					reference2 = ref logicBorrowedByMain;
					num = 3;
				}
				else
				{
					reference2 = ref logicBorrowedByMain;
					num = 2;
				}
			}
		}

		private static void SetLogicBorrowOwnerThreadId(int value)
		{
			Volatile.Write(ref logicBorrowOwnerThreadId, value);
		}

		public static void SetEditorTickPaused(bool paused)
		{
			int num = 2;
			ref int reference2 = default;
			ref int location = default;
			int value = default;
			while (true)
			{
				ref int reference;
				int num2;
				switch (num)
				{
				case 3:
					reference = ref reference2;
					num2 = 0;
					goto IL_0067;
				case 1:
					reference = ref reference2;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0067;
				case 0:
					{
						Volatile.Write(ref location, value);
						return;
					}
					IL_0067:
					value = num2;
					location = ref reference;
					num = 0;
					continue;
				}
				if (!paused)
				{
					reference2 = ref editorTickPaused;
					num = 3;
				}
				else
				{
					reference2 = ref editorTickPaused;
					num = 1;
				}
			}
		}

		private static void SetExternalTimeScaleRaw(long value)
		{
			Volatile.Write(ref externalTimeScaleRaw, value);
		}

		private static void MarkEditorMainPumpCompleted(int frame)
		{
			Volatile.Write(ref editorMainPumpFrame, frame);
		}

		private static bool TryMarkEditorStepPermit(int frame)
		{
			return Interlocked.Exchange(ref editorStepPermitFrame, frame) == frame;
		}

		private void SetParkedForLogicBorrow(bool parked)
		{
			int num = 2;
			ref int reference2 = default;
			ref int location = default;
			int value = default;
			while (true)
			{
				ref int reference;
				int num2;
				switch (num)
				{
				case 1:
					reference = ref reference2;
					num2 = 0;
					goto IL_005f;
				case 3:
					reference = ref reference2;
					num2 = 1;
					goto IL_005f;
				case 0:
					{
						Volatile.Write(ref location, value);
						return;
					}
					IL_005f:
					value = num2;
					location = ref reference;
					num = 0;
					continue;
				}
				ref int reference3 = ref parkedForLogicBorrow;
				if (!parked)
				{
					reference2 = ref reference3;
					num = 1;
				}
				else
				{
					reference2 = ref reference3;
					num = 3;
				}
			}
		}

		private int TakeEditorStepPermits()
		{
			return Interlocked.Exchange(ref editorStepPermits, 0);
		}

		private void AddEditorStepPermit()
		{
			Interlocked.Increment(ref editorStepPermits);
		}

		private void ResetEditorStepPermits()
		{
			Interlocked.Exchange(ref editorStepPermits, 0);
		}

		private void ResetParkedForLogicBorrow()
		{
			Interlocked.Exchange(ref parkedForLogicBorrow, ExprUtility.Multiply((-1691519837), (0)));
		}

		private void SetExternalPausedFlag(bool paused)
		{
			int num = 3;
			ref int reference2 = default;
			ref int location = default;
			int value = default;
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
						Volatile.Write(ref location, value);
						return;
					}
					IL_0071:
					value = num2;
					location = ref reference;
					num = 0;
					continue;
				}
				ref int reference3 = ref externalPaused;
				if (!paused)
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

		private void SetPresentationLead(IBattlePresentationLead lead)
		{
			Volatile.Write(ref presentationLead, lead);
		}

		static BattleThreadHost()
		{
			activeHosts = new HashSet<BattleThreadHost>();
			activeHostArray = Array.Empty<BattleThreadHost>();
			liveRunHosts = new HashSet<BattleThreadHost>();
			abandonedHosts = new HashSet<BattleThreadHost>();
			activeHostsGate = new object();
			logicBorrowGate = new object();
			logicBorrowParked = new BattleWorkerManualResetSignal((byte)(0) != 0);
			logicBorrowReleased = new BattleWorkerManualResetSignal((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
			editorResumePendingFrame = -1;
			editorPauseAlignFrame = -1;
			editorSyncedFrame = -1;
			editorMainPumpFrame = -1;
			editorStepPermitFrame = -1;
			externalTimeScaleRaw = -1777630766 ^ -9010057660333325870L;
		}

		public static void ShutdownAllActiveHosts()
		{
			switch (0)
			{
			default:
			{
				object obj = activeHostsGate;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				BattleThreadHost[] array;
				try
				{
					switch (0)
					{
					default:
						Monitor.Enter(obj, ref lockTaken);
						array = new BattleThreadHost[((HashSet<BattleThreadHost>)(activeHosts)).Count];
						((HashSet<BattleThreadHost>)(activeHosts)).CopyTo((array));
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
				int num = 3;
				BattleThreadHost[] array2 = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						array2 = array;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00dc;
					case 2:
						num = ((num2 >= array2.Length) ? 4 : 1);
						break;
					case 4:
						array2 = array;
						num2 = 0;
						goto IL_020d;
					case 1:
						((BattleThreadHost)(array2[num2])).RequestStop();
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_00dc;
					case 0:
						{
							BattleThreadHost battleThreadHost = array2[num2];
							try
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										((BattleThreadHost)(battleThreadHost)).Dispose();
										goto end_IL_0156;
									case 1:
										((BattleThreadHost)(battleThreadHost)).AbandonWithoutDispose();
										goto end_IL_0156;
									default:
										num = ((!((BattleThreadHost)(battleThreadHost)).Stop((2000))) ? 1 : 2);
										break;
									}
									continue;
									end_IL_0156:
									break;
								}
							}
							catch
							{
								switch (0)
								{
								case 0:
									break;
								}
							}
							num = 0;
							goto IL_01ec;
						}
						IL_020d:
						num = 1;
						goto IL_01ec;
						IL_01ec:
						while (true)
						{
							switch (num)
							{
							case 1:
								break;
							default:
								goto end_IL_01ec;
							case 2:
								BattleThreadHost.TryClearLiveWorkers((string)(null), (2000), (((byte)(1))) != 0);
								return;
							}
							if (num2 >= array2.Length)
							{
								num = 2;
								continue;
							}
							goto IL_00d3;
							continue;
							end_IL_01ec:
							break;
						}
						num2 += 1;
						goto IL_020d;
						IL_00dc:
						num = 2;
						break;
						IL_00d3:
						num = 0;
						break;
					}
				}
			}
			}
		}

		public static bool TryParkWorkersAndRun(System.Action action)
		{
			int num = ((action == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((!BattleThreadHost.IsLogicBorrowedByCurrentThread) ? 2 : 1);
					break;
				case 3:
					action();
					return (byte)(1) != 0;
				case 2:
					num = ((BattleThreadHost.CopyActiveHosts().Length != 0) ? 0 : 3);
					break;
				case 1:
					action();
					return (byte)(1) != 0;
				case 0:
				{
					object obj = logicBorrowGate;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								((BattleWorkerManualResetSignal)(logicBorrowReleased)).Reset();
								((BattleWorkerManualResetSignal)(logicBorrowParked)).Reset();
								BattleThreadHost.SetLogicBorrowRequested((((byte)(1))) != 0);
								BattleThreadHost.PulseAllActiveHosts();
								num = ((!BattleThreadHost.WaitForWorkersParked()) ? 3 : 4);
								break;
							case 3:
								BattleThreadHost.SetLogicBorrowRequested((((byte)(0))) != 0);
								((BattleWorkerManualResetSignal)(logicBorrowReleased)).Set();
								return (byte)(0) != 0;
							case 2:
								action();
								return (byte)(1) != 0;
							default:
								Monitor.Enter(obj, ref lockTaken);
								num = (BattleThreadHost.IsLogicBorrowedByCurrentThread ? 2 : 0);
								break;
							case 4:
								BattleThreadHost.SetLogicBorrowOwnerThreadId((Thread.CurrentThread.ManagedThreadId));
								BattleThreadHost.SetLogicBorrowedByMain((((byte)(1))) != 0);
								try
								{
									switch (0)
									{
									default:
										action();
										return (byte)(1) != 0;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										BattleThreadHost.SetLogicBorrowedByMain((((byte)(0))) != 0);
										BattleThreadHost.SetLogicBorrowOwnerThreadId((0));
										BattleThreadHost.SetLogicBorrowRequested((((byte)(0))) != 0);
										((BattleWorkerManualResetSignal)(logicBorrowReleased)).Set();
										BattleThreadHost.PulseAllActiveHosts();
										break;
									}
								}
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
				}
			}
		}

		private static bool WaitForWorkersParked()
		{
			int num = 4;
			long num4 = default;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num4 = Stopwatch.GetTimestamp();
					goto IL_0053;
				case 2:
					BattleThreadHost.UnblockWorkersForParkWait();
					num = ((!BattleThreadHost.AllWorkersParkedOrInactive()) ? 1 : 5);
					break;
				case 3:
					BattleThreadHost.LogParkWaitTimeout();
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num3 = (Stopwatch.GetTimestamp() - num4) * ExprUtility.Multiply((654786763), (-1431824712)) / Stopwatch.Frequency;
					num = ((num3 < 2000) ? 0 : 3);
					break;
				case 0:
					{
						int num2 = (int)Math.Min(8, 2000 - num3);
						((BattleWorkerManualResetSignal)(logicBorrowParked)).Wait((num2));
						goto IL_0053;
					}
					IL_0053:
					num = 2;
					break;
				}
			}
		}

		private static void UnblockWorkersForParkWait()
		{
			BattleThreadHost[] array = default;
			int num2 = default;
						goto __obf_state_81_default;
			__obf_state_81_1:
				((BattleThreadHost)(array[num2])).SpillOutputForParkWait();
				((BattleThreadHost)(array[num2])).Pulse();
				num2 += 1;
				goto IL_004c;
			__obf_state_81_2:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_81_1;
			__obf_state_81_default:
				{
					array = BattleThreadHost.CopyActiveHosts();
					num2 = 0;
					goto IL_004c;
				}
			IL_004c:
				goto __obf_state_81_2;


		}

		internal static void PulseAllActiveHosts()
		{
			int num = 0;
			int num2 = default;
			BattleThreadHost[] array = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 2;
					continue;
				default:
					array = BattleThreadHost.CopyActiveHosts();
					num2 = 0;
					break;
				case 2:
					((BattleThreadHost)(array[num2])).Pulse();
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				num = 1;
			}
		}

		private static BattleThreadHost[] CopyActiveHosts()
		{
			return BattleThreadHost.ActiveHostArray;
		}

		private static void RebuildActiveHostArray()
		{
			BattleThreadHost[] array = new BattleThreadHost[((HashSet<BattleThreadHost>)(activeHosts)).Count];
			((HashSet<BattleThreadHost>)(activeHosts)).CopyTo((array));
			BattleThreadHost.SetActiveHostArray((array));
		}

		public static bool SyncEditorDrivenTick()
		{
			return (byte)(0) != 0;
		}

		public static void MarkEditorMainPumpCompleted()
		{
		}

		public static void ReleaseEditorDrivenTick()
		{
		}

		private void ReleaseEditorStepPermit()
		{
		}

		private unsafe static bool TryRegister(BattleThreadHost host)
		{
			switch (0)
			{
			default:
			{
				object obj = activeHostsGate;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				try
				{
					BattleThreadHost battleThreadHost = default;
					while (true)
					{
						switch (num)
						{
						default:
							Monitor.Enter(obj, ref lockTaken);
							if (host.options.ThreadName == "BattleLivePveWorker")
							{
								goto IL_0050;
							}
							break;
						case 0:
						{
							HashSet<BattleThreadHost>.Enumerator enumerator = activeHosts.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0134:
									num = 4;
									while (true)
									{
										switch (num)
										{
										case 3:
											if (((BattleThreadHost)(battleThreadHost)).State != (BattleThreadHostState)5)
											{
												num = 1;
												continue;
											}
											break;
										default:
											battleThreadHost = ((HashSet<BattleThreadHost>.Enumerator*)((nint)(&enumerator)))->Current;
											if (battleThreadHost != host)
											{
												num = 0;
												continue;
											}
											break;
										case 0:
											if (battleThreadHost.options.ThreadName == "BattleLivePveWorker")
											{
												num = 2;
												continue;
											}
											break;
										case 1:
											if (((BattleThreadHost)(battleThreadHost)).State != (BattleThreadHostState)(4))
											{
												num = 6;
												continue;
											}
											break;
										case 6:
											return (byte)(0) != 0;
										case 2:
											if (!((BattleThreadHost)(battleThreadHost)).IsAbandoned)
											{
												num = 3;
												continue;
											}
											break;
										case 4:
											if (((HashSet<BattleThreadHost>.Enumerator*)((nint)(&enumerator)))->MoveNext())
											{
												num = 5;
												continue;
											}
											goto end_IL_009d;
										}
										goto IL_0134;
										continue;
										end_IL_009d:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							break;
						}
						}
						break;
						IL_0050:
						num = 0;
					}
					num = 0;
										goto __obf_state_82_1;
					__obf_state_82_default:
						if (((HashSet<BattleThreadHost>)(activeHosts)).Count > 0)
						{
							goto __obf_state_82_1;
						}
						goto IL_022d;
					__obf_state_82_1:
						Log.Warning((string)("BattleThreadHost: more than one active host; park waits until every worker has parked."));
						goto IL_022d;
					__obf_state_82_2:
						{
							((HashSet<BattleThreadHost>)(activeHosts)).Add((BattleThreadHost)(host));
							BattleThreadHost.RebuildActiveHostArray();
							return (byte)(1) != 0;
						}
					IL_022d:
						goto __obf_state_82_2;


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

		private static void Unregister(BattleThreadHost host)
		{
			switch (0)
			{
			}
			object obj = activeHostsGate;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				default:
					Monitor.Enter(obj, ref lockTaken);
					if (((HashSet<BattleThreadHost>)(activeHosts)).Remove((BattleThreadHost)(host)))
					{
						BattleThreadHost.RebuildActiveHostArray();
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
			switch (0)
			{
			}
			if (BattleThreadHost.LogicBorrowRequested)
			{
				BattleThreadHost.SignalParkedIfAllReady();
			}
		}

		private void MarkRunEntered()
		{
			switch (0)
			{
			}
			object obj = activeHostsGate;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				}
				Monitor.Enter(obj, ref lockTaken);
				((HashSet<BattleThreadHost>)(liveRunHosts)).Add((BattleThreadHost)(this));
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
		}

		private void MarkRunExited()
		{
			switch (0)
			{
			}
			object obj = activeHostsGate;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				}
				Monitor.Enter(obj, ref lockTaken);
				((HashSet<BattleThreadHost>)(liveRunHosts)).Remove((BattleThreadHost)(this));
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
		}

		public unsafe static bool HasLiveRunLoop(string threadName = null)
		{
			switch (0)
			{
			default:
			{
				object obj = activeHostsGate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					switch (0)
					{
					default:
					{
						Monitor.Enter(obj, ref lockTaken);
						HashSet<BattleThreadHost>.Enumerator enumerator = liveRunHosts.GetEnumerator();
						try
						{
							BattleThreadHost battleThreadHost = default;
							while (true)
							{
								IL_0081:
								int num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										battleThreadHost = ((HashSet<BattleThreadHost>.Enumerator*)((nint)(&enumerator)))->Current;
										if (threadName != null)
										{
											num = 2;
											continue;
										}
										goto IL_00a5;
									case 2:
										if (!(battleThreadHost.options.ThreadName == threadName))
										{
											goto IL_0081;
										}
										goto IL_00a5;
									case 0:
										if (((HashSet<BattleThreadHost>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 3;
											continue;
										}
										break;
									case 1:
										{
											return (byte)(1) != 0;
										}
										IL_00a5:
										num = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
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
			}
		}

		public void AbandonWithoutDispose()
		{
			switch (0)
			{
			}
			object obj = activeHostsGate;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				}
				Monitor.Enter(obj, ref lockTaken);
				((HashSet<BattleThreadHost>)(abandonedHosts)).Add((BattleThreadHost)(this));
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
		}

		public static bool TryClearLiveWorkers(string threadName, int timeoutMilliseconds, bool stopOwnedWorkers = false)
		{
			int num = 18;
			bool flag = default;
			int num3 = default;
			BattleThreadHost[] array2 = default;
			BattleThreadHost battleThreadHost2 = default;
			BattleThreadHost[] array = default;
			int num2 = default;
			BattleThreadHost battleThreadHost = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_00b0;
				case 13:
					return (BattleThreadHost.HasLiveRunLoop((string)(threadName)) ? 1 : 0) == 0;
				case 17:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01ef;
				case 16:
					flag = (byte)(0) != 0;
					goto IL_02d0;
				case 3:
					array2 = BattleThreadHost.CopyAbandonedHosts((string)(threadName));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01ef;
				case 0:
					num = (((BattleThreadHost)(battleThreadHost2)).Stop((timeoutMilliseconds)) ? 1 : 16);
					break;
				case 7:
					battleThreadHost2 = array[num2];
					num = ((((BattleThreadHost)(battleThreadHost2)).IsAbandoned || stopOwnedWorkers) ? 0 : 15);
					break;
				case 1:
					if (((BattleThreadHost)(battleThreadHost2)).IsAbandoned)
					{
						num = 9;
						break;
					}
					goto IL_02d0;
				case 14:
					BattleThreadHost.TryDisposeAbandoned((BattleThreadHost)(battleThreadHost));
					goto IL_00b0;
				case 11:
					BattleThreadHost.RemoveAbandoned((BattleThreadHost)(battleThreadHost));
					goto IL_00b0;
				case 8:
					battleThreadHost = array2[num3];
					num = ((((BattleThreadHost)(battleThreadHost)).State == (BattleThreadHostState)6) ? 11 : 4);
					break;
				case 10:
					num = ((num2 < array.Length) ? 7 : 3);
					break;
				case 9:
					BattleThreadHost.TryDisposeAbandoned((BattleThreadHost)(battleThreadHost2));
					goto IL_02d0;
				case 5:
					if (num3 < array2.Length)
					{
						num = 8;
					}
					else
					{
						num = ((!flag) ? 12 : 13);
					}
					break;
				default:
					array = BattleThreadHost.CopyLiveRunHosts((string)(threadName));
					flag = (byte)(1) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a4;
				case 15:
					flag = (byte)(0) != 0;
					goto IL_02d0;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a4;
				case 4:
					num = (((BattleThreadHost)(battleThreadHost)).Stop((timeoutMilliseconds)) ? 14 : 2);
					break;
				case 12:
					{
						return (byte)(0) != 0;
					}
					IL_02d0:
					num = 6;
					break;
					IL_00a4:
					num = 10;
					break;
					IL_01ef:
					num = 5;
					break;
					IL_00b0:
					num = 17;
					break;
				}
			}
		}

		private unsafe static BattleThreadHost[] CopyLiveRunHosts(string threadName)
		{
			switch (0)
			{
			default:
			{
				object obj = activeHostsGate;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				try
				{
					switch (0)
					{
					default:
					{
						Monitor.Enter(obj, ref lockTaken);
						int num = 0;
						HashSet<BattleThreadHost>.Enumerator enumerator = liveRunHosts.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d7:
								int num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 2:
										num += 1;
										break;
									default:
										if (BattleThreadHost.MatchesThreadName((BattleThreadHost)(((HashSet<BattleThreadHost>.Enumerator*)((nint)(&enumerator)))->Current), (string)(threadName)))
										{
											num2 = 2;
											continue;
										}
										break;
									case 0:
										if (!((HashSet<BattleThreadHost>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											goto end_IL_007e;
										}
										num2 = 1;
										continue;
									}
									goto IL_00d7;
									continue;
									end_IL_007e:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						default:
						{
							BattleThreadHost[] array = new BattleThreadHost[num];
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							enumerator = liveRunHosts.GetEnumerator();
							try
							{
								BattleThreadHost battleThreadHost = default;
								while (true)
								{
									IL_01be:
									int num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 0:
											if (((HashSet<BattleThreadHost>.Enumerator*)((nint)(&enumerator)))->MoveNext())
											{
												num2 = 1;
												continue;
											}
											goto end_IL_0167;
										case 2:
										{
											int num4 = num3;
											num3 = ExprUtility.Add((num4), (1));
											array[num4] = battleThreadHost;
											break;
										}
										default:
											battleThreadHost = ((HashSet<BattleThreadHost>.Enumerator*)((nint)(&enumerator)))->Current;
											if (BattleThreadHost.MatchesThreadName((BattleThreadHost)(battleThreadHost), (string)(threadName)))
											{
												num2 = 2;
												continue;
											}
											break;
										}
										goto IL_01be;
										continue;
										end_IL_0167:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							return 0 switch
							{
								_ => array, 
							};
						}
						}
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
			}
		}

		private unsafe static BattleThreadHost[] CopyAbandonedHosts(string threadName)
		{
			switch (0)
			{
			default:
			{
				object obj = activeHostsGate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					switch (0)
					{
					default:
					{
						Monitor.Enter(obj, ref lockTaken);
						int num = 0;
						HashSet<BattleThreadHost>.Enumerator enumerator = abandonedHosts.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00c0:
								int num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 1:
										if (!((HashSet<BattleThreadHost>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											goto end_IL_0075;
										}
										num2 = 0;
										continue;
									default:
										if (BattleThreadHost.MatchesThreadName((BattleThreadHost)(((HashSet<BattleThreadHost>.Enumerator*)((nint)(&enumerator)))->Current), (string)(threadName)))
										{
											num2 = 2;
											continue;
										}
										break;
									case 2:
										num += ExprUtility.Xor((-2097817526), (-2097817525));
										break;
									}
									goto IL_00c0;
									continue;
									end_IL_0075:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						default:
						{
							BattleThreadHost[] array = new BattleThreadHost[num];
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							enumerator = abandonedHosts.GetEnumerator();
							try
							{
								BattleThreadHost battleThreadHost = default;
								while (true)
								{
									IL_01ab:
									int num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
											battleThreadHost = ((HashSet<BattleThreadHost>.Enumerator*)((nint)(&enumerator)))->Current;
											if (BattleThreadHost.MatchesThreadName((BattleThreadHost)(battleThreadHost), (string)(threadName)))
											{
												num2 = 2;
												continue;
											}
											break;
										case 1:
											if (!((HashSet<BattleThreadHost>.Enumerator*)((nint)(&enumerator)))->MoveNext())
											{
												goto end_IL_0167;
											}
											num2 = 0;
											continue;
										case 2:
										{
											int num4 = num3;
											num3 = num4 + ExprUtility.Xor((-2097817526), (-2097817525));
											array[num4] = battleThreadHost;
											break;
										}
										}
										goto IL_01ab;
										continue;
										end_IL_0167:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							return 0 switch
							{
								_ => array, 
							};
						}
						}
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
			}
		}

		private static bool MatchesThreadName(BattleThreadHost host, string threadName)
		{
			return ((threadName == null) ? 1 : 0) switch
			{
				1 => (byte)(1) != 0, 
				_ => host.options.ThreadName == threadName, 
			};
		}

		private static void RemoveAbandoned(BattleThreadHost host)
		{
			switch (0)
			{
			}
			object obj = activeHostsGate;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				}
				Monitor.Enter(obj, ref lockTaken);
				((HashSet<BattleThreadHost>)(abandonedHosts)).Remove((BattleThreadHost)(host));
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
		}

		private static void TryDisposeAbandoned(BattleThreadHost host)
		{
			try
			{
				switch (0)
				{
				}
				((BattleThreadHost)(host)).Dispose();
				BattleThreadHost.RemoveAbandoned((BattleThreadHost)(host));
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.Warning((string)(ZString.Concat((string)("BattleThreadHost: abandoned dispose failed: "), (string)(ex2.Message))));
			}
		}

		private static bool AllWorkersParkedOrInactive()
		{
			int num = 2;
			int num2 = default;
			BattleThreadHost[] array = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += 1;
					goto IL_008d;
				default:
					array = BattleThreadHost.CopyActiveHosts();
					num2 = 0;
					goto IL_008d;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (((BattleThreadHost)(array[num2])).IsParkedOrInactive() ? 5 : 4);
					break;
				case 0:
					num = ((num2 < array.Length) ? 3 : 1);
					break;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_008d:
					num = 0;
					break;
				}
			}
		}

		private bool IsParkedOrInactive()
		{
			BattleThreadHostState battleThreadHostState = default;
						goto __obf_state_83_default;
			__obf_state_83_0:
				if (battleThreadHostState != (BattleThreadHostState)6 && battleThreadHostState != BattleThreadHostState.Created)
				{
					goto __obf_state_83_2;
				}
				goto IL_002a;
			__obf_state_83_3:
				if (battleThreadHostState != (BattleThreadHostState)5)
				{
					goto __obf_state_83_0;
				}
				goto IL_002a;
			__obf_state_83_default:
				battleThreadHostState = ((BattleThreadHost)(this)).State;
				if (battleThreadHostState != (BattleThreadHostState)(4))
				{
					goto __obf_state_83_3;
				}
				goto IL_002a;
			__obf_state_83_1:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_83_2:
				{
					return ((BattleThreadHost)(this)).ParkedForLogicBorrow;
				}
			IL_002a:
				goto __obf_state_83_1;


		}

		private unsafe static void LogParkWaitTimeout()
		{
			int num = 5;
			BattleThreadHost battleThreadHost = default;
			BattleThreadHost[] array = default;
			int num2 = default;
			BattleThreadHostSnapshot battleThreadHostSnapshot = default;
			object obj21 = default;
			object obj20 = default;
			long num8 = default;
			object obj18 = default;
			int num6 = default;
			object obj16 = default;
			int num4 = default;
			object obj14 = default;
			object obj12 = default;
			object obj10 = default;
			object obj8 = default;
			object obj6 = default;
			object obj4 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				object obj3;
				object obj5;
				object obj7;
				object obj9;
				object obj11;
				object obj13;
				int num3;
				object obj15;
				int num5;
				object obj17;
				long num7;
				object obj19;
				string text;
				switch (num)
				{
				case 1:
					battleThreadHost = array[num2];
					if (!((BattleThreadHost)(battleThreadHost)).IsParkedOrInactive())
					{
						num = 4;
						continue;
					}
					goto IL_010f;
				case 4:
					battleThreadHostSnapshot = ((BattleThreadHost)(battleThreadHost)).CaptureStatus();
					obj = "BattleThreadHost: park wait timeout, worker not parked: ";
					obj3 = battleThreadHost.options.ThreadName;
					obj5 = " state=";
					obj7 = ((BattleThreadHostSnapshot*)((nint)(&battleThreadHostSnapshot)))->State.ToString();
					obj9 = " session=";
					obj11 = ((BattleThreadHostSnapshot*)((nint)(&battleThreadHostSnapshot)))->SessionState.ToString();
					obj13 = " input=";
					num3 = ((BattleThreadHostSnapshot*)((nint)(&battleThreadHostSnapshot)))->InputCount;
					obj15 = " output=";
					num5 = ((BattleThreadHostSnapshot*)((nint)(&battleThreadHostSnapshot)))->OutputCount;
					obj17 = " backpressure=";
					num7 = ((BattleThreadHostSnapshot*)((nint)(&battleThreadHostSnapshot)))->OutputBackpressureCount;
					obj19 = " fault=";
					text = ((BattleThreadHostSnapshot*)((nint)(&battleThreadHostSnapshot)))->FaultMessage;
					if (text == null)
					{
						obj21 = text;
						obj20 = obj19;
						num8 = num7;
						obj18 = obj17;
						num6 = num5;
						obj16 = obj15;
						num4 = num3;
						obj14 = obj13;
						obj12 = obj11;
						obj10 = obj9;
						obj8 = obj7;
						obj6 = obj5;
						obj4 = obj3;
						obj2 = obj;
						num = 2;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01db;
				case 2:
					obj = obj2;
					obj3 = obj4;
					obj5 = obj6;
					obj7 = obj8;
					obj9 = obj10;
					obj11 = obj12;
					obj13 = obj14;
					num3 = num4;
					obj15 = obj16;
					num5 = num6;
					obj17 = obj18;
					num7 = num8;
					obj19 = obj20;
					text = ((BattleThreadHostSnapshot*)((nint)(&battleThreadHostSnapshot)))->SessionFaultMessage;
					if (text == null)
					{
						obj21 = text;
						obj20 = obj19;
						num8 = num7;
						obj18 = obj17;
						num6 = num5;
						obj16 = obj15;
						num4 = num3;
						obj14 = obj13;
						obj12 = obj11;
						obj10 = obj9;
						obj8 = obj7;
						obj6 = obj5;
						obj4 = obj3;
						obj2 = obj;
						num = 3;
						continue;
					}
					break;
				case 0:
					Log.Warning((string)(ZString.Concat((string)(obj2), (string)(obj4), (string)(obj6), (string)(obj8), (string)(obj10), (string)(obj12), (string)(obj14), (num4), (string)(obj16), (num6), (string)(obj18), (num8), (string)(obj20), (string)(obj21))));
					goto IL_010f;
				case 6:
					if (num2 < array.Length)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					obj = obj2;
					obj3 = obj4;
					obj5 = obj6;
					obj7 = obj8;
					obj9 = obj10;
					obj11 = obj12;
					obj13 = obj14;
					num3 = num4;
					obj15 = obj16;
					num5 = num6;
					obj17 = obj18;
					num7 = num8;
					obj19 = obj20;
					text = "";
					break;
				default:
					{
						array = BattleThreadHost.CopyActiveHosts();
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_01db;
					}
					IL_010f:
					num = 7;
					continue;
					IL_01db:
					num = 6;
					continue;
				}
				obj21 = text;
				obj20 = obj19;
				num8 = num7;
				obj18 = obj17;
				num6 = num5;
				obj16 = obj15;
				num4 = num3;
				obj14 = obj13;
				obj12 = obj11;
				obj10 = obj9;
				obj8 = obj7;
				obj6 = obj5;
				obj4 = obj3;
				obj2 = obj;
				num = 0;
			}
		}

		private static void SignalParkedIfAllReady()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (BattleThreadHost.AllWorkersParkedOrInactive())
					{
						break;
					}
					return;
				case 1:
					((BattleWorkerManualResetSignal)(logicBorrowParked)).Set();
					return;
				}
				num = 1;
			}
		}

		private void ParkForLogicBorrow()
		{
			switch (0)
			{
			default:
				((BattleThreadHost)(this)).SetParkedForLogicBorrow((((byte)(1))) != 0);
				try
				{
					long num2 = default;
					long num3 = default;
					bool flag = default;
										goto __obf_state_84_default;
					__obf_state_84_0:
						num2 = ExprUtility.Divide(((Stopwatch.GetTimestamp() - num3) * (1000)), (Stopwatch.Frequency));
						if (!flag)
						{
							goto __obf_state_84_2;
						}
						goto IL_005d;
					__obf_state_84_4:
						flag = (byte)(1) != 0;
						Log.Warning((string)(ZString.Concat((string)("Battle worker still parked after "), (num2), (string)("ms; main thread may be stuck in RunExclusiveLogic: "), (string)(options.ThreadName))));
						goto IL_005d;
					__obf_state_84_2:
						if (num2 >= 2000)
						{
							goto __obf_state_84_4;
						}
						goto IL_005d;
					__obf_state_84_default:
						BattleThreadHost.SignalParkedIfAllReady();
						num3 = Stopwatch.GetTimestamp();
						flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						goto IL_005d;
					__obf_state_84_1:
						{
							if (!((BattleWorkerManualResetSignal)(logicBorrowReleased)).Wait((8)))
							{
								goto __obf_state_84_0;
							}
							return;
						}
					IL_005d:
						goto __obf_state_84_1;


				}
				finally
				{
					switch (0)
					{
					default:
						((BattleThreadHost)(this)).SetParkedForLogicBorrow((((byte)(0))) != 0);
						break;
					}
				}
			}
		}

		private void CountSubmit()
		{
			Interlocked.Increment(ref submitted);
		}

		private void CountProcess()
		{
			Interlocked.Increment(ref processed);
		}

		private void CountBackpressure()
		{
			Interlocked.Increment(ref outputBackpressureCount);
		}

		private void CountBackpressureTimeout()
		{
			Interlocked.Increment(ref outputBackpressureTimeoutCount);
		}

		private void CountStopTimeout()
		{
			Interlocked.Increment(ref stopTimeoutCount);
		}

		private void CountDroppedStaleSession()
		{
			Interlocked.Increment(ref droppedStaleSessionCount);
		}

		private void AddOutputSpill()
		{
			Interlocked.Increment(ref outputSpillCount);
		}

		private void RemoveOutputSpill()
		{
			Interlocked.Decrement(ref outputSpillCount);
		}

		private void ClearOutputSpillCount()
		{
			Interlocked.Exchange(ref outputSpillCount, 0);
		}

		private void ResetCounters()
		{
			Interlocked.Exchange(ref submitted, 0);
			Interlocked.Exchange(ref processed, 0);
			Interlocked.Exchange(ref outputBackpressureCount, 0);
			Interlocked.Exchange(ref outputBackpressureTimeoutCount, 0);
			Interlocked.Exchange(ref droppedStaleSessionCount, 0);
		}

		public BattleThreadHost(BattleThreadHostOptions options)
			: this(new BattleWorkerSessionDispatcherKernel(), options)
		{
		}

		public BattleThreadHost(IBattleWorkerKernel kernel, BattleThreadHostOptions options = null)
		{
			int num = 1;
			BattleThreadHost battleThreadHost = default;
			BattleThreadHost battleThreadHost2 = default;
			IBattleWorkerKernel battleWorkerKernel = default;
			BattleThreadHostOptions battleThreadHostOptions = default;
			while (true)
			{
				BattleThreadHost battleThreadHost3;
				BattleThreadHostOptions battleThreadHostOptions2;
				switch (num)
				{
				case 4:
					battleThreadHost3 = battleThreadHost;
					battleThreadHostOptions2 = new BattleThreadHostOptions();
					goto IL_0115;
				case 3:
					battleThreadHost2.kernel = battleWorkerKernel;
					battleThreadHost3 = this;
					battleThreadHostOptions2 = options;
					if (battleThreadHostOptions2 == null)
					{
						battleThreadHostOptions = battleThreadHostOptions2;
						battleThreadHost = battleThreadHost3;
						num = 4;
						continue;
					}
					goto IL_0115;
				case 0:
					throw new System.ArgumentNullException("kernel");
				case 2:
					{
						battleThreadHost.options = battleThreadHostOptions;
						BattleThreadHost.ValidateOptions((BattleThreadHostOptions)(this.options));
						input = new BattleInputTransport(this.options.InputCapacity);
						output = new BattleOutputTransport(this.options.OutputCapacity);
						return;
					}
					IL_0115:
					battleThreadHostOptions = battleThreadHostOptions2;
					battleThreadHost = battleThreadHost3;
					num = 2;
					continue;
				}
				lifecycleGate = new object();
				snapshots = new BattleSnapshotBuffer<BattleWorkerSnapshot>();
				cancellation = new BattleWorkerCancellation();
				inputAvailable = new BattleWorkerAutoResetSignal();
				outputSpaceAvailable = new BattleWorkerAutoResetSignal();
				outputSpill = new ConcurrentQueue<BattleWorkerResult>();
				started = new BattleWorkerManualResetSignal((byte)(0) != 0);
				stopped = new BattleWorkerManualResetSignal((byte)(1) != 0);
				editorStepTickCompleted = new BattleWorkerManualResetSignal((byte)(1) != 0);
				leadPacer = new BattleFramePacer();
				base..ctor();
				if (kernel == null)
				{
					battleWorkerKernel = kernel;
					battleThreadHost2 = this;
					num = 0;
				}
				else
				{
					battleWorkerKernel = kernel;
					battleThreadHost2 = this;
					num = 3;
				}
			}
		}

		private void SetState(BattleThreadHostState value)
		{
			Volatile.Write(ref state, (int)value);
		}

		private void SetFault(Exception value)
		{
			Volatile.Write(ref fault, value);
		}

		private bool TrySetFault(Exception value)
		{
			return Interlocked.CompareExchange(ref fault, value, null) == null;
		}

		private bool TryEnterStopRequested(BattleThreadHostState current)
		{
			return Interlocked.CompareExchange(ref state, 3, (int)current) == (int)current;
		}

		public bool Start()
		{
			switch (0)
			{
			default:
			{
				object obj = lifecycleGate;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				Thread thread;
				int num;
				try
				{
					num = 3;
					while (true)
					{
						switch (num)
						{
						case 4:
							throw new ObjectDisposedException("BattleThreadHost");
						case 2:
							num = ((((BattleThreadHost)(this)).State == (BattleThreadHostState)6) ? 4 : 0);
							continue;
						default:
							Monitor.Enter(obj, ref lockTaken);
							num = ((!((BattleThreadHost)(this)).CanStartLocked()) ? 2 : 1);
							continue;
						case 0:
							return (byte)(0) != 0;
						case 1:
							thread = workerThread;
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
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (byte)(0) != 0;
					default:
						num = (((BattleThreadHost)(this)).JoinWorkerThread((Thread)(thread), (options.StopTimeoutMilliseconds)) ? 1 : 2);
						break;
					case 1:
						obj = lifecycleGate;
						lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									Monitor.Enter(obj, ref lockTaken);
									num = ((!((BattleThreadHost)(this)).CanStartLocked()) ? 6 : 0);
									continue;
								case 0:
									num = (((BattleThreadHost)(this)).IsRunLoopActive ? 2 : 4);
									continue;
								case 5:
									return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								case 6:
									num = ((((BattleThreadHost)(this)).State == (BattleThreadHostState)6) ? 3 : 5);
									continue;
								case 2:
									return (byte)(0) != 0;
								case 3:
									throw new ObjectDisposedException("BattleThreadHost");
								case 4:
								{
									((BattleWorkerCancellation)(cancellation)).Reset();
									((BattleInputTransport)(input)).Reset();
									((BattleOutputTransport)(output)).Reset();
									((BattleThreadHost)(this)).ClearOutputSpill();
									((BattleSnapshotBuffer<BattleWorkerSnapshot>)(snapshots)).Reset();
									((BattleThreadHost)(this)).SetFault((Exception)(null));
									((BattleWorkerManualResetSignal)(started)).Reset();
									((BattleWorkerManualResetSignal)(stopped)).Reset();
									((BattleWorkerManualResetSignal)(editorStepTickCompleted)).Set();
									((BattleThreadHost)(this)).TakeEditorStepPermits();
									object obj2 = activeHostsGate;
									bool lockTaken2 = (byte)(0) != 0;
									try
									{
										num = 0;
										while (true)
										{
											switch (num)
											{
											default:
												Monitor.Enter(obj2, ref lockTaken2);
												if (((HashSet<BattleThreadHost>)(activeHosts)).Count == 0)
												{
													goto IL_0314;
												}
												break;
											case 1:
												editorSyncedFrame = -1;
												editorMainPumpFrame = -1;
												editorStepPermitFrame = -1;
												break;
											}
											break;
											IL_0314:
											num = 1;
										}
									}
									finally
									{
										if (lockTaken2)
										{
											Monitor.Exit(obj2);
										}
									}
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 0:
											((BattleThreadHost)(this)).TrySetFault((Exception)(new InvalidOperationException("A BattleLivePveWorker thread is already running for this process.")));
											((BattleThreadHost)(this)).SetState((BattleThreadHostState)(5));
											((BattleWorkerManualResetSignal)(started)).Set();
											((BattleWorkerManualResetSignal)(stopped)).Set();
											return (byte)(0) != 0;
										}
										((BattleThreadHost)(this)).ResetCounters();
										((BattleThreadHost)(this)).ResetParkedForLogicBorrow();
										((BattleThreadHost)(this)).SetState((BattleThreadHostState)(ExprUtility.Xor((-2097817526), (-2097817525))));
										workerThread = new Thread(Run)
										{
											IsBackground = ((byte)(1) != 0),
											Name = options.ThreadName
										};
										if (!BattleThreadHost.TryRegister((BattleThreadHost)(this)))
										{
											num = 0;
											continue;
										}
										try
										{
											switch (0)
											{
											default:
												workerThread.Start();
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
												BattleThreadHost.Unregister((BattleThreadHost)(this));
												((BattleThreadHost)(this)).SetFault((Exception)(ex2));
												((BattleThreadHost)(this)).SetState((BattleThreadHostState)(5));
												((BattleWorkerManualResetSignal)(started)).Set();
												((BattleWorkerManualResetSignal)(stopped)).Set();
												return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
											}
											}
										}
										break;
									}
									break;
								}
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
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								num = ((((BattleThreadHost)(this)).State != (BattleThreadHostState)2) ? 4 : 3);
								break;
							case 4:
								((BattleThreadHost)(this)).Stop((options.StopTimeoutMilliseconds));
								return (byte)(0) != 0;
							case 3:
								return (byte)(1) != 0;
							case 0:
								((BattleThreadHost)(this)).CountStopTimeout();
								((BattleThreadHost)(this)).Stop((options.StopTimeoutMilliseconds));
								return (byte)(0) != 0;
							default:
								num = (((BattleWorkerManualResetSignal)(started)).Wait((options.StartTimeoutMilliseconds)) ? 2 : 0);
								break;
							}
						}
					}
				}
			}
			}
		}

		private bool CanStartLocked()
		{
			BattleThreadHostState battleThreadHostState = default;
						goto __obf_state_85_default;
			__obf_state_85_default:
				battleThreadHostState = ((BattleThreadHost)(this)).State;
				if (battleThreadHostState != (BattleThreadHostState)6)
				{
					goto __obf_state_85_6;
				}
				goto IL_005a;
			__obf_state_85_0:
				if (battleThreadHostState != (BattleThreadHostState)2)
				{
					goto __obf_state_85_4;
				}
				goto IL_005a;
			__obf_state_85_6:
				if (battleThreadHostState != (BattleThreadHostState)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_85_0;
				}
				goto IL_005a;
			__obf_state_85_2:
				if (battleThreadHostState != (BattleThreadHostState)5)
				{
					goto __obf_state_85_1;
				}
				goto IL_005a;
			__obf_state_85_3:
				return (byte)(0) != 0;
			__obf_state_85_4:
				if (battleThreadHostState != (BattleThreadHostState)3)
				{
					goto __obf_state_85_2;
				}
				goto IL_005a;
			__obf_state_85_1:
				{
					return (byte)(1) != 0;
				}
			IL_005a:
				goto __obf_state_85_3;


		}

		private void Pulse()
		{
			((BattleWorkerAutoResetSignal)(inputAvailable)).Set();
		}

		public unsafe bool AttachSession(IBattleWorkerKernel sessionKernel, long tickIntervalStopwatchTicks, out long sessionId, int timeoutMilliseconds = -1)
		{
			return ((BattleThreadHost)(this)).TryAttachSession((IBattleWorkerKernel)(sessionKernel), (tickIntervalStopwatchTicks), out *(long*)((UIntPtr)Unsafe.AsPointer(ref sessionId)), (timeoutMilliseconds));
		}

		public unsafe bool TryAttachSession(IBattleWorkerKernel sessionKernel, long tickIntervalStopwatchTicks, out long sessionId, int timeoutMilliseconds = -1)
		{
			int num = 1;
			IBattleSessionWorkerKernel battleSessionWorkerKernel = default;
			long num2 = default;
			int num5 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					sessionKernel.Dispose();
					sessionId = 0;
					return (byte)(0) != 0;
				default:
					battleSessionWorkerKernel = kernel as IBattleSessionWorkerKernel;
					if (battleSessionWorkerKernel != null)
					{
						num = 8;
						break;
					}
					goto IL_0069;
				case 6:
					num = ((!((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).TryRequestAttach((IBattleWorkerKernel)(sessionKernel), (tickIntervalStopwatchTicks), out *(long*)((UIntPtr)(&num2)))) ? 2 : 5);
					break;
				case 8:
					if (((BattleThreadHost)(this)).State == (BattleThreadHostState)2)
					{
						num = 6;
						break;
					}
					goto IL_0069;
				case 9:
					sessionId = num2;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num3 = options.StartTimeoutMilliseconds;
					goto IL_018e;
				case 4:
					sessionId = ExprUtility.Multiply((-1691519837), (0));
					return (byte)(0) != 0;
				case 7:
				{
					int num4 = num5;
					num = (((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).WaitForAttach((num2), (num4)) ? 9 : 3);
					break;
				}
				case 5:
					((BattleWorkerAutoResetSignal)(inputAvailable)).Set();
					if (timeoutMilliseconds < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					num3 = timeoutMilliseconds;
					goto IL_018e;
				case 3:
					{
						((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).RequestDetach((num2));
						((BattleWorkerAutoResetSignal)(inputAvailable)).Set();
						((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).WaitForDetach((num2), (options.StopTimeoutMilliseconds));
						sessionId = 0;
						return (byte)(0) != 0;
					}
					IL_0069:
					sessionKernel?.Dispose();
					num = 4;
					break;
					IL_018e:
					num5 = num3;
					num = 7;
					break;
				}
			}
		}

		public bool RequestDetachSession(long sessionId)
		{
			IBattleSessionWorkerKernel battleSessionWorkerKernel = default;
						goto __obf_state_86_default;
			__obf_state_86_default:
				battleSessionWorkerKernel = kernel as IBattleSessionWorkerKernel;
				if (battleSessionWorkerKernel != null)
				{
					goto __obf_state_86_2;
				}
				goto IL_001e;
			__obf_state_86_1:
				return (byte)(0) != 0;
			__obf_state_86_2:
				if (((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).RequestDetach((sessionId)))
				{
					goto __obf_state_86_0;
				}
				goto IL_001e;
			__obf_state_86_0:
				{
					((BattleWorkerAutoResetSignal)(inputAvailable)).Set();
					((BattleWorkerAutoResetSignal)(outputSpaceAvailable)).Set();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_001e:
				goto __obf_state_86_1;


		}

		public bool DetachSession(long sessionId, int timeoutMilliseconds = -1)
		{
			int num = 4;
			int num3 = default;
			IBattleSessionWorkerKernel battleSessionWorkerKernel = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
				{
					int num4 = num3;
					num = (((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).WaitForDetach((sessionId), (num4)) ? 0 : 11);
					break;
				}
				case 10:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 2:
					if (timeoutMilliseconds < 0)
					{
						num = 9;
						break;
					}
					num2 = timeoutMilliseconds;
					goto IL_0169;
				default:
					battleSessionWorkerKernel = kernel as IBattleSessionWorkerKernel;
					num = ((battleSessionWorkerKernel == null) ? 10 : 1);
					break;
				case 1:
					if (((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).SessionState == BattleWorkerSessionState.Idle)
					{
						num = 3;
						break;
					}
					goto IL_0149;
				case 3:
					if (((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).LastDetachedSessionId == sessionId)
					{
						num = 7;
						break;
					}
					goto IL_0149;
				case 6:
					num = ((!((BattleThreadHost)(this)).RequestDetachSession((sessionId))) ? 8 : 2);
					break;
				case 9:
					num2 = options.StopTimeoutMilliseconds;
					goto IL_0169;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					{
						((BattleThreadHost)(this)).DrainDetachedSessionOutputs();
						((BattleSnapshotBuffer<BattleWorkerSnapshot>)(snapshots)).Reset();
						return (byte)(1) != 0;
					}
					IL_0169:
					num3 = num2;
					num = 5;
					break;
					IL_0149:
					num = 6;
					break;
				}
			}
		}

		public void SetExternalPaused(bool paused)
		{
			((BattleThreadHost)(this)).SetExternalPausedFlag(((paused ? ((byte)1) : ((byte)0))) != 0);
		}

		internal void BindPresentationLead(IBattlePresentationLead lead)
		{
			((BattleThreadHost)(this)).SetPresentationLead((IBattlePresentationLead)(lead));
		}

		public void RunDueWork(bool runAutonomousTick)
		{
		}

		public unsafe bool TrySubmit(in BattleWorkerCommand command)
		{
			int num = 3;
			IBattleSessionWorkerKernel battleSessionWorkerKernel = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 0:
					battleSessionWorkerKernel = kernel as IBattleSessionWorkerKernel;
					if (battleSessionWorkerKernel != null)
					{
						num = 2;
						break;
					}
					goto IL_00a2;
				case 6:
					num = (((BattleInputTransport)(input)).TryWrite(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref command))) ? 1 : 5);
					break;
				case 4:
					((BattleThreadHost)(this)).CountDroppedStaleSession();
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					num = ((((BattleThreadHost)(this)).State != (BattleThreadHostState)2) ? 7 : 0);
					break;
				case 2:
					if (!((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).Accepts(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref command))))
					{
						num = 4;
						break;
					}
					goto IL_00a2;
				case 1:
					{
						((BattleThreadHost)(this)).CountSubmit();
						((BattleWorkerAutoResetSignal)(inputAvailable)).Set();
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00a2:
					num = 6;
					break;
				}
			}
		}

		public unsafe bool TryReadOutput(out BattleWorkerResult result)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					num3 = (((BattleOutputTransport)(output)).TryRead(out *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result))) ? 1 : 0);
					if (num3 != 0)
					{
						num2 = num3;
						num = 2;
						break;
					}
					goto IL_00a5;
				default:
					num = (outputSpill.TryDequeue(out result) ? 3 : 1);
					break;
				case 2:
					num3 = num2;
					((BattleWorkerAutoResetSignal)(outputSpaceAvailable)).Set();
					goto IL_00a5;
				case 3:
					((BattleThreadHost)(this)).RemoveOutputSpill();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					{
						return (byte)num2 != 0;
					}
					IL_00a5:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}

		private unsafe void SpillOutputForParkWait()
		{
			BattleWorkerResult item = default;
						goto __obf_state_87_default;
			__obf_state_87_0:
				outputSpill.Enqueue(item);
				((BattleThreadHost)(this)).AddOutputSpill();
				((BattleWorkerAutoResetSignal)(outputSpaceAvailable)).Set();
				goto __obf_state_87_default;
			__obf_state_87_default:
				if (((BattleOutputTransport)(output)).TryRead(out *(BattleWorkerResult*)((UIntPtr)(&item))))
				{
					goto __obf_state_87_0;
				}
				return;


		}

		private unsafe void DrainDetachedSessionOutputs()
		{
			int num = 0;
			BattleWorkerResult battleWorkerResult = default;
			while (true)
			{
				switch (num)
				{
				}
				if (((BattleThreadHost)(this)).TryReadOutput(out *(BattleWorkerResult*)((UIntPtr)(&battleWorkerResult))))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void ClearOutputSpill()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					num = ((!outputSpill.TryDequeue(out var _)) ? 1 : 0);
					break;
				}
				case 1:
					((BattleThreadHost)(this)).ClearOutputSpillCount();
					return;
				}
			}
		}

		public unsafe bool TryAcquireLatestSnapshot(out BattleSnapshotReadHandle<BattleWorkerSnapshot> handle)
		{
			return ((BattleSnapshotBuffer<BattleWorkerSnapshot>)(snapshots)).TryAcquireLatest(out *(BattleSnapshotReadHandle<BattleWorkerSnapshot>*)((UIntPtr)Unsafe.AsPointer(ref handle)));
		}

		private void AbortPresentationSnapshotWait()
		{
			int num = 1;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				default:
					battleWorldChannel = ((BattleThreadHost)(this)).PresentationLead as BattleWorldChannel;
					if (battleWorldChannel != null)
					{
						break;
					}
					return;
				case 0:
					((BattleWorldChannel)(battleWorldChannel)).AbortSnapshotWait();
					return;
				}
				num = 0;
			}
		}

		public void RequestStop()
		{
			BattleThreadHostState battleThreadHostState = default;
						goto __obf_state_88_default;
			__obf_state_88_1:
				if (((BattleThreadHost)(this)).TryEnterStopRequested((BattleThreadHostState)((int)battleThreadHostState)))
				{
					goto IL_003e;
				}
				goto __obf_state_88_default;
			__obf_state_88_5:
				if (battleThreadHostState != (BattleThreadHostState)3)
				{
					goto __obf_state_88_1;
				}
				goto IL_003e;
			__obf_state_88_3:
				if (battleThreadHostState == (BattleThreadHostState)5)
				{
					return;
				}
				goto __obf_state_88_0;
			__obf_state_88_default:
				battleThreadHostState = ((BattleThreadHost)(this)).State;
				if (battleThreadHostState == (BattleThreadHostState)ExprUtility.Add((2018297415), (-2018297411)))
				{
					return;
				}
				goto __obf_state_88_3;
			__obf_state_88_0:
				if (battleThreadHostState == (BattleThreadHostState)6 || battleThreadHostState == BattleThreadHostState.Created)
				{
					return;
				}
				goto __obf_state_88_5;
			__obf_state_88_4:
				{
					((BattleThreadHost)(this)).AbortPresentationSnapshotWait();
					((BattleWorkerCancellation)(cancellation)).Request();
					((IBattleWorkerKernel)(kernel)).RequestStop();
					((BattleWorkerAutoResetSignal)(inputAvailable)).Set();
					((BattleWorkerAutoResetSignal)(outputSpaceAvailable)).Set();
					return;
				}
			IL_003e:
				goto __obf_state_88_4;


		}

		public bool Stop(int timeoutMilliseconds = -1)
		{
			switch (0)
			{
			default:
			{
				object obj = lifecycleGate;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				Thread thread;
				int num;
				try
				{
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 3:
							if (((BattleThreadHost)(this)).State == (BattleThreadHostState)6)
							{
								goto IL_005b;
							}
							num = 0;
							continue;
						default:
							Monitor.Enter(obj, ref lockTaken);
							if (((BattleThreadHost)(this)).State != BattleThreadHostState.Created)
							{
								num = 3;
								continue;
							}
							goto IL_005b;
						case 2:
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						case 0:
							{
								thread = workerThread;
								break;
							}
							IL_005b:
							num = 2;
							continue;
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
				num = 4;
				int num11 = default;
				int num12 = default;
				int num7 = default;
				int num8 = default;
				long num9 = default;
				int num3 = default;
				long num5 = default;
				while (true)
				{
					int num2;
					int num4;
					int num6;
					switch (num)
					{
					case 10:
						num = ((((BattleThreadHost)(this)).State != (BattleThreadHostState)ExprUtility.Add((2018297415), (-2018297411))) ? 5 : 7);
						continue;
					case 0:
					{
						int val = num11 - num12;
						int num13 = Math.Max(1000, val);
						num = ((!((BattleThreadHost)(this)).JoinWorkerThread((Thread)(thread), (num13))) ? 9 : 10);
						continue;
					}
					case 3:
						num7 = num8;
						num9 = Stopwatch.GetTimestamp();
						num = (((BattleWorkerManualResetSignal)(stopped)).Wait((num7)) ? 1 : 6);
						continue;
					case 9:
						((BattleThreadHost)(this)).CountStopTimeout();
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 2:
						num2 = num3;
						num4 = 2147483647;
						break;
					case 11:
						num6 = options.StopTimeoutMilliseconds;
						goto IL_02ed;
					case 5:
						return ((BattleThreadHost)(this)).State == (BattleThreadHostState)5;
					case 1:
					{
						num5 = ExprUtility.Multiply((ExprUtility.Subtract((Stopwatch.GetTimestamp()), (num9))), (1000)) / Stopwatch.Frequency;
						int num10 = num7;
						if (num5 <= 2147483647)
						{
							num3 = num10;
							num = 8;
						}
						else
						{
							num3 = num10;
							num = 2;
						}
						continue;
					}
					default:
						((BattleThreadHost)(this)).RequestStop();
						if (timeoutMilliseconds >= 0)
						{
							num6 = timeoutMilliseconds;
							goto IL_02ed;
						}
						num = 11;
						continue;
					case 7:
						return (byte)(1) != 0;
					case 8:
						num2 = num3;
						num4 = (int)num5;
						break;
					case 6:
						{
							((BattleThreadHost)(this)).CountStopTimeout();
							return (byte)(0) != 0;
						}
						IL_02ed:
						num8 = num6;
						num = 3;
						continue;
					}
					num12 = num4;
					num11 = num2;
					num = 0;
				}
			}
			}
		}

		private bool JoinWorkerThread(Thread thread, int timeoutMilliseconds)
		{
			int num;
			if (thread != null)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0095;
			IL_0095:
			num = 4;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!((BattleThreadHost)(this)).IsRunLoopActive)
					{
						break;
					}
					goto IL_0033;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
				{
					int millisecondsTimeout = Math.Max(ExprUtility.Xor((-2097817526), (-2097817525)), timeoutMilliseconds);
					if (!thread.Join(millisecondsTimeout))
					{
						num = 2;
						continue;
					}
					break;
				}
				default:
					num = ((thread.ManagedThreadId == Thread.CurrentThread.ManagedThreadId) ? 0 : 1);
					continue;
				case 1:
					if (!thread.IsAlive)
					{
						num = 5;
						continue;
					}
					goto IL_0033;
				case 2:
					if (thread.IsAlive)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					return (byte)(0) != 0;
				case 4:
					{
						return (((BattleThreadHost)(this)).IsRunLoopActive ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0033:
					num = 6;
					continue;
				}
				break;
			}
			goto IL_0095;
		}

		public BattleThreadHostSnapshot CaptureStatus()
		{
			int num = 4;
			int num234 = default;
			int num236 = default;
			int num238 = default;
			int num240 = default;
			int num242 = default;
			int num244 = default;
			long num246 = default;
			long num248 = default;
			long num250 = default;
			long num252 = default;
			long num254 = default;
			long num256 = default;
			object obj17 = default;
			IBattleSessionWorkerKernel battleSessionWorkerKernel = default;
			object obj18 = default;
			long num257 = default;
			long num258 = default;
			long num259 = default;
			long num260 = default;
			long num261 = default;
			long num262 = default;
			int num263 = default;
			int num264 = default;
			int num265 = default;
			int num266 = default;
			int num267 = default;
			int num268 = default;
			int num70 = default;
			int num71 = default;
			int num72 = default;
			int num73 = default;
			int num74 = default;
			int num75 = default;
			long num76 = default;
			long num77 = default;
			long num78 = default;
			long num79 = default;
			long num80 = default;
			long num81 = default;
			object obj6 = default;
			int num82 = default;
			long num83 = default;
			long num84 = default;
			Exception ex3 = default;
			long num69 = default;
			long num67 = default;
			int num65 = default;
			object obj4 = default;
			long num63 = default;
			long num61 = default;
			long num59 = default;
			long num57 = default;
			long num55 = default;
			long num53 = default;
			int num51 = default;
			int num49 = default;
			int num47 = default;
			int num45 = default;
			int num43 = default;
			int num41 = default;
			int num133 = default;
			Thread thread = default;
			int num38 = default;
			int num101 = default;
			int num103 = default;
			int num105 = default;
			int num107 = default;
			int num109 = default;
			int num111 = default;
			long num113 = default;
			long num115 = default;
			long num117 = default;
			long num119 = default;
			long num121 = default;
			long num123 = default;
			object obj9 = default;
			int num125 = default;
			int num99 = default;
			int num98 = default;
			int num97 = default;
			int num96 = default;
			int num95 = default;
			int num94 = default;
			long num93 = default;
			long num92 = default;
			long num91 = default;
			long num90 = default;
			long num89 = default;
			long num88 = default;
			object obj7 = default;
			int num87 = default;
			long num86 = default;
			long num85 = default;
			int num153 = default;
			int num152 = default;
			int num151 = default;
			int num150 = default;
			int num149 = default;
			int num148 = default;
			long num147 = default;
			long num146 = default;
			long num145 = default;
			long num144 = default;
			long num143 = default;
			long num142 = default;
			Exception ex2 = default;
			int num206 = default;
			int num205 = default;
			int num204 = default;
			int num203 = default;
			int num202 = default;
			int num201 = default;
			long num200 = default;
			long num199 = default;
			long num198 = default;
			long num197 = default;
			long num196 = default;
			long num195 = default;
			object obj13 = default;
			int num194 = default;
			long num193 = default;
			long num35 = default;
			int num33 = default;
			object obj2 = default;
			long num31 = default;
			long num29 = default;
			long num27 = default;
			long num25 = default;
			long num23 = default;
			long num21 = default;
			int num19 = default;
			int num17 = default;
			int num15 = default;
			int num13 = default;
			int num11 = default;
			int num9 = default;
			int num178 = default;
			int num176 = default;
			int num174 = default;
			int num172 = default;
			int num170 = default;
			int num168 = default;
			long num166 = default;
			long num164 = default;
			long num162 = default;
			long num160 = default;
			long num158 = default;
			long num156 = default;
			object obj10 = default;
			int num154 = default;
			int num128 = default;
			int num130 = default;
			int num2 = default;
			int workerThreadId = default;
			int inputCount = default;
			int outputCount = default;
			int inputPeak = default;
			int outputPeak = default;
			long num3 = default;
			long num4 = default;
			long num5 = default;
			long num6 = default;
			long droppedSnapshotCount = default;
			long num7 = default;
			object faultMessage = default;
			int sessionState = default;
			long activeSessionId = default;
			long lastDetachedSessionId = default;
			object sessionFaultMessage = default;
			while (true)
			{
				int num179;
				int num177;
				int num175;
				int num173;
				int num171;
				int num169;
				long num167;
				long num165;
				long num163;
				long num161;
				long num159;
				long num157;
				object obj11;
				int num155;
				int num100;
				int num102;
				int num104;
				int num106;
				int num108;
				int num110;
				long num112;
				long num114;
				long num116;
				long num118;
				long num120;
				long num122;
				object obj8;
				int num124;
				long num126;
				int num207;
				int num208;
				int num209;
				int num210;
				int num211;
				int num212;
				long num213;
				long num214;
				long num215;
				long num216;
				long num217;
				long num218;
				object obj14;
				int num37;
				int num39;
				int num40;
				int num42;
				int num44;
				int num46;
				int num48;
				int num50;
				long num52;
				long num54;
				long num56;
				long num58;
				long num60;
				long num62;
				object obj3;
				int num64;
				long num66;
				long num68;
				object obj5;
				int num8;
				int num10;
				int num12;
				int num14;
				int num16;
				int num18;
				long num20;
				long num22;
				long num24;
				long num26;
				long num28;
				long num30;
				object obj;
				int num32;
				long num34;
				long num36;
				switch (num)
				{
				case 7:
				{
					int num233 = num234;
					int num235 = num236;
					int num237 = num238;
					int num239 = num240;
					int num241 = num242;
					int num243 = num244;
					long num245 = num246;
					long num247 = num248;
					long num249 = num250;
					long num251 = num252;
					long num253 = num254;
					long num255 = num256;
					object obj16 = obj17;
					if (battleSessionWorkerKernel == null)
					{
						obj18 = obj16;
						num257 = num255;
						num258 = num253;
						num259 = num251;
						num260 = num249;
						num261 = num247;
						num262 = num245;
						num263 = num243;
						num264 = num241;
						num265 = num239;
						num266 = num237;
						num267 = num235;
						num268 = num233;
						num = 17;
					}
					else
					{
						obj18 = obj16;
						num257 = num255;
						num258 = num253;
						num259 = num251;
						num260 = num249;
						num261 = num247;
						num262 = num245;
						num263 = num243;
						num264 = num241;
						num265 = num239;
						num266 = num237;
						num267 = num235;
						num268 = num233;
						num = 8;
					}
					break;
				}
				case 8:
					num179 = num268;
					num177 = num267;
					num175 = num266;
					num173 = num265;
					num171 = num264;
					num169 = num263;
					num167 = num262;
					num165 = num261;
					num163 = num260;
					num161 = num259;
					num159 = num258;
					num157 = num257;
					obj11 = obj18;
					num155 = (int)((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).SessionState;
					goto IL_04f3;
				case 2:
				{
					int num284 = num70;
					int num285 = num71;
					int num286 = num72;
					int num287 = num73;
					int num288 = num74;
					int num289 = num75;
					long num290 = num76;
					long num291 = num77;
					long num292 = num78;
					long num293 = num79;
					long num294 = num80;
					long num295 = num81;
					object obj20 = obj6;
					int num296 = num82;
					long num297 = num83;
					long num298 = num84;
					Exception ex4 = ((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).SessionFault;
					if (ex4 == null)
					{
						ex3 = ex4;
						num69 = num298;
						num67 = num297;
						num65 = num296;
						obj4 = obj20;
						num63 = num295;
						num61 = num294;
						num59 = num293;
						num57 = num292;
						num55 = num291;
						num53 = num290;
						num51 = num289;
						num49 = num288;
						num47 = num287;
						num45 = num286;
						num43 = num285;
						num41 = num284;
						num = 9;
					}
					else
					{
						ex3 = ex4;
						num69 = num298;
						num67 = num297;
						num65 = num296;
						obj4 = obj20;
						num63 = num295;
						num61 = num294;
						num59 = num293;
						num57 = num292;
						num55 = num291;
						num53 = num290;
						num51 = num289;
						num49 = num288;
						num47 = num287;
						num45 = num286;
						num43 = num285;
						num41 = num284;
						num = 0;
					}
					break;
				}
				default:
				{
					num133 = Math.Max(0, ((BattleThreadHost)(this)).OutputSpillCount);
					battleSessionWorkerKernel = kernel as IBattleSessionWorkerKernel;
					BattleThreadHostState battleThreadHostState = ((BattleThreadHost)(this)).State;
					Thread thread2 = workerThread;
					if (thread2 == null)
					{
						thread = thread2;
						num38 = (int)battleThreadHostState;
						num = 18;
					}
					else
					{
						thread = thread2;
						num38 = (int)battleThreadHostState;
						num = 16;
					}
					break;
				}
				case 5:
					num100 = num101;
					num102 = num103;
					num104 = num105;
					num106 = num107;
					num108 = num109;
					num110 = num111;
					num112 = num113;
					num114 = num115;
					num116 = num117;
					num118 = num119;
					num120 = num121;
					num122 = num123;
					obj8 = obj9;
					num124 = num125;
					num126 = ((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).ActiveSessionId;
					goto IL_0568;
				case 1:
				{
					int num269 = num99;
					int num270 = num98;
					int num271 = num97;
					int num272 = num96;
					int num273 = num95;
					int num274 = num94;
					long num275 = num93;
					long num276 = num92;
					long num277 = num91;
					long num278 = num90;
					long num279 = num89;
					long num280 = num88;
					object obj19 = obj7;
					int num281 = num87;
					long num282 = num86;
					long num283 = num85;
					if (battleSessionWorkerKernel == null)
					{
						num84 = num283;
						num83 = num282;
						num82 = num281;
						obj6 = obj19;
						num81 = num280;
						num80 = num279;
						num79 = num278;
						num78 = num277;
						num77 = num276;
						num76 = num275;
						num75 = num274;
						num74 = num273;
						num73 = num272;
						num72 = num271;
						num71 = num270;
						num70 = num269;
						num = 11;
					}
					else
					{
						num84 = num283;
						num83 = num282;
						num82 = num281;
						obj6 = obj19;
						num81 = num280;
						num80 = num279;
						num79 = num278;
						num78 = num277;
						num77 = num276;
						num76 = num275;
						num75 = num274;
						num74 = num273;
						num73 = num272;
						num72 = num271;
						num71 = num270;
						num70 = num269;
						num = 2;
					}
					break;
				}
				case 20:
					num207 = num153;
					num208 = num152;
					num209 = num151;
					num210 = num150;
					num211 = num149;
					num212 = num148;
					num213 = num147;
					num214 = num146;
					num215 = num145;
					num216 = num144;
					num217 = num143;
					num218 = num142;
					obj14 = ex2.Message;
					goto IL_0484;
				case 17:
					num179 = num268;
					num177 = num267;
					num175 = num266;
					num173 = num265;
					num171 = num264;
					num169 = num263;
					num167 = num262;
					num165 = num261;
					num163 = num260;
					num161 = num259;
					num159 = num258;
					num157 = num257;
					obj11 = obj18;
					num155 = 2;
					goto IL_04f3;
				case 10:
				{
					int num219 = num206;
					int num220 = num205;
					int num221 = num204;
					int num222 = num203;
					int num223 = num202;
					int num224 = num201;
					long num225 = num200;
					long num226 = num199;
					long num227 = num198;
					long num228 = num197;
					long num229 = num196;
					long num230 = num195;
					object obj15 = obj13;
					int num231 = num194;
					long num232 = num193;
					if (battleSessionWorkerKernel == null)
					{
						num35 = num232;
						num33 = num231;
						obj2 = obj15;
						num31 = num230;
						num29 = num229;
						num27 = num228;
						num25 = num227;
						num23 = num226;
						num21 = num225;
						num19 = num224;
						num17 = num223;
						num15 = num222;
						num13 = num221;
						num11 = num220;
						num9 = num219;
						num = 12;
					}
					else
					{
						num35 = num232;
						num33 = num231;
						obj2 = obj15;
						num31 = num230;
						num29 = num229;
						num27 = num228;
						num25 = num227;
						num23 = num226;
						num21 = num225;
						num19 = num224;
						num17 = num223;
						num15 = num222;
						num13 = num221;
						num11 = num220;
						num9 = num219;
						num = 19;
					}
					break;
				}
				case 13:
					num207 = num153;
					num208 = num152;
					num209 = num151;
					num210 = num150;
					num211 = num149;
					num212 = num148;
					num213 = num147;
					num214 = num146;
					num215 = num145;
					num216 = num144;
					num217 = num143;
					num218 = num142;
					obj14 = null;
					goto IL_0484;
				case 18:
					num37 = num38;
					num39 = 0;
					goto IL_042b;
				case 0:
					num40 = num41;
					num42 = num43;
					num44 = num45;
					num46 = num47;
					num48 = num49;
					num50 = num51;
					num52 = num53;
					num54 = num55;
					num56 = num57;
					num58 = num59;
					num60 = num61;
					num62 = num63;
					obj3 = obj4;
					num64 = num65;
					num66 = num67;
					num68 = num69;
					obj5 = ex3.Message;
					goto IL_06be;
				case 3:
				{
					int num180 = num178;
					int num181 = num176;
					int num182 = num174;
					int num183 = num172;
					int num184 = num170;
					int num185 = num168;
					long num186 = num166;
					long num187 = num164;
					long num188 = num162;
					long num189 = num160;
					long num190 = num158;
					long num191 = num156;
					object obj12 = obj10;
					int num192 = num154;
					if (battleSessionWorkerKernel == null)
					{
						num125 = num192;
						obj9 = obj12;
						num123 = num191;
						num121 = num190;
						num119 = num189;
						num117 = num188;
						num115 = num187;
						num113 = num186;
						num111 = num185;
						num109 = num184;
						num107 = num183;
						num105 = num182;
						num103 = num181;
						num101 = num180;
						num = 14;
					}
					else
					{
						num125 = num192;
						obj9 = obj12;
						num123 = num191;
						num121 = num190;
						num119 = num189;
						num117 = num188;
						num115 = num187;
						num113 = num186;
						num111 = num185;
						num109 = num184;
						num107 = num183;
						num105 = num182;
						num103 = num181;
						num101 = num180;
						num = 5;
					}
					break;
				}
				case 15:
				{
					int num127 = num128;
					int num129 = num130;
					int num131 = ((BattleInputTransport)(input)).Count;
					int num132 = ((BattleOutputTransport)(output)).Count + num133;
					int num134 = ((BattleInputTransport)(input)).PeakCount;
					int num135 = ((BattleOutputTransport)(output)).PeakCount;
					long num136 = ((BattleThreadHost)(this)).SubmittedCount;
					long num137 = ((BattleThreadHost)(this)).ProcessedCount;
					long num138 = ((BattleThreadHost)(this)).BackpressureCount;
					long num139 = ((BattleThreadHost)(this)).BackpressureTimeoutCount;
					long num140 = ((BattleSnapshotBuffer<BattleWorkerSnapshot>)(snapshots)).DroppedSnapshotCount;
					long num141 = ((BattleThreadHost)(this)).StopTimeoutCount;
					Exception ex = ((BattleThreadHost)(this)).Fault;
					if (ex == null)
					{
						ex2 = ex;
						num142 = num141;
						num143 = num140;
						num144 = num139;
						num145 = num138;
						num146 = num137;
						num147 = num136;
						num148 = num135;
						num149 = num134;
						num150 = num132;
						num151 = num131;
						num152 = num129;
						num153 = num127;
						num = 13;
					}
					else
					{
						ex2 = ex;
						num142 = num141;
						num143 = num140;
						num144 = num139;
						num145 = num138;
						num146 = num137;
						num147 = num136;
						num148 = num135;
						num149 = num134;
						num150 = num132;
						num151 = num131;
						num152 = num129;
						num153 = num127;
						num = 20;
					}
					break;
				}
				case 14:
					num100 = num101;
					num102 = num103;
					num104 = num105;
					num106 = num107;
					num108 = num109;
					num110 = num111;
					num112 = num113;
					num114 = num115;
					num116 = num117;
					num118 = num119;
					num120 = num121;
					num122 = num123;
					obj8 = obj9;
					num124 = num125;
					num126 = 0;
					goto IL_0568;
				case 12:
					num8 = num9;
					num10 = num11;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = num19;
					num20 = num21;
					num22 = num23;
					num24 = num25;
					num26 = num27;
					num28 = num29;
					num30 = num31;
					obj = obj2;
					num32 = num33;
					num34 = num35;
					num36 = 0;
					goto IL_05e3;
				case 11:
					num40 = num70;
					num42 = num71;
					num44 = num72;
					num46 = num73;
					num48 = num74;
					num50 = num75;
					num52 = num76;
					num54 = num77;
					num56 = num78;
					num58 = num79;
					num60 = num80;
					num62 = num81;
					obj3 = obj6;
					num64 = num82;
					num66 = num83;
					num68 = num84;
					obj5 = null;
					goto IL_06be;
				case 9:
					num40 = num41;
					num42 = num43;
					num44 = num45;
					num46 = num47;
					num48 = num49;
					num50 = num51;
					num52 = num53;
					num54 = num55;
					num56 = num57;
					num58 = num59;
					num60 = num61;
					num62 = num63;
					obj3 = obj4;
					num64 = num65;
					num66 = num67;
					num68 = num69;
					obj5 = null;
					goto IL_06be;
				case 16:
					num37 = num38;
					num39 = thread.ManagedThreadId;
					goto IL_042b;
				case 19:
					num8 = num9;
					num10 = num11;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = num19;
					num20 = num21;
					num22 = num23;
					num24 = num25;
					num26 = num27;
					num28 = num29;
					num30 = num31;
					obj = obj2;
					num32 = num33;
					num34 = num35;
					num36 = ((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).LastDetachedSessionId;
					goto IL_05e3;
				case 6:
					{
						return new BattleThreadHostSnapshot((BattleThreadHostState)num2, workerThreadId, inputCount, outputCount, inputPeak, outputPeak, num3, num4, num5, num6, droppedSnapshotCount, num7, (string)faultMessage, (BattleWorkerSessionState)sessionState, activeSessionId, lastDetachedSessionId, (string)sessionFaultMessage, ((BattleThreadHost)(this)).DroppedStaleSessionCount);
					}
					IL_05e3:
					num85 = num36;
					num86 = num34;
					num87 = num32;
					obj7 = obj;
					num88 = num30;
					num89 = num28;
					num90 = num26;
					num91 = num24;
					num92 = num22;
					num93 = num20;
					num94 = num18;
					num95 = num16;
					num96 = num14;
					num97 = num12;
					num98 = num10;
					num99 = num8;
					num = 1;
					break;
					IL_04f3:
					num154 = num155;
					obj10 = obj11;
					num156 = num157;
					num158 = num159;
					num160 = num161;
					num162 = num163;
					num164 = num165;
					num166 = num167;
					num168 = num169;
					num170 = num171;
					num172 = num173;
					num174 = num175;
					num176 = num177;
					num178 = num179;
					num = 3;
					break;
					IL_0568:
					num193 = num126;
					num194 = num124;
					obj13 = obj8;
					num195 = num122;
					num196 = num120;
					num197 = num118;
					num198 = num116;
					num199 = num114;
					num200 = num112;
					num201 = num110;
					num202 = num108;
					num203 = num106;
					num204 = num104;
					num205 = num102;
					num206 = num100;
					num = 10;
					break;
					IL_06be:
					sessionFaultMessage = obj5;
					lastDetachedSessionId = num68;
					activeSessionId = num66;
					sessionState = num64;
					faultMessage = obj3;
					num7 = num62;
					droppedSnapshotCount = num60;
					num6 = num58;
					num5 = num56;
					num4 = num54;
					num3 = num52;
					outputPeak = num50;
					inputPeak = num48;
					outputCount = num46;
					inputCount = num44;
					workerThreadId = num42;
					num2 = num40;
					num = 6;
					break;
					IL_042b:
					num130 = num39;
					num128 = num37;
					num = 15;
					break;
					IL_0484:
					obj17 = obj14;
					num256 = num218;
					num254 = num217;
					num252 = num216;
					num250 = num215;
					num248 = num214;
					num246 = num213;
					num244 = num212;
					num242 = num211;
					num240 = num210;
					num238 = num209;
					num236 = num208;
					num234 = num207;
					num = 7;
					break;
				}
			}
		}

		public void NoteDroppedStaleSession()
		{
			((BattleThreadHost)(this)).CountDroppedStaleSession();
		}

		private unsafe void DiscardQueuedCommandsAsStale()
		{
			BattleWorkerCommand battleWorkerCommand = default;
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (!((BattleInputTransport)(input)).TryRead(out *(BattleWorkerCommand*)((UIntPtr)(&battleWorkerCommand))))
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
				((BattleThreadHost)(this)).CountDroppedStaleSession();
			}
		}

		public void Dispose()
		{
			switch (0)
			{
			default:
			{
				object obj = lifecycleGate;
				bool lockTaken = (byte)(0) != 0;
				int num;
				try
				{
					num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							Monitor.Enter(obj, ref lockTaken);
							if (!disposing)
							{
								num = 1;
								continue;
							}
							return;
						case 1:
							if (((BattleThreadHost)(this)).State != (BattleThreadHostState)6)
							{
								num = 2;
								continue;
							}
							return;
						case 2:
							disposing = (byte)(1) != 0;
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
				num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!((BattleThreadHost)(this)).Stop((-1))) ? 2 : 1);
						break;
					case 2:
						throw new TimeoutException("Battle worker did not stop before disposal.");
					case 1:
						obj = lifecycleGate;
						lockTaken = (byte)(0) != 0;
						try
						{
							switch (0)
							{
							}
							Monitor.Enter(obj, ref lockTaken);
							kernel.Dispose();
							((BattleWorkerAutoResetSignal)(inputAvailable)).Dispose();
							((BattleWorkerAutoResetSignal)(outputSpaceAvailable)).Dispose();
							((BattleWorkerManualResetSignal)(started)).Dispose();
							((BattleWorkerManualResetSignal)(stopped)).Dispose();
							((BattleWorkerManualResetSignal)(editorStepTickCompleted)).Dispose();
							((BattleThreadHost)(this)).SetState((BattleThreadHostState)(6));
							BattleThreadHost.Unregister((BattleThreadHost)(this));
							BattleThreadHost.RemoveAbandoned((BattleThreadHost)(this));
							return;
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
			}
		}

		private unsafe void Run()
		{
			switch (0)
			{
			}
			<>c__DisplayClass206_0 CS$<>8__locals7 = new <>c__DisplayClass206_0();
			CS$<>8__locals7.<>4__this = this;
			((BattleThreadHost)(this)).MarkRunEntered();
			BattleWorkerRuntimeContext battleWorkerRuntimeContext = new BattleWorkerRuntimeContext(cancellation);
			((BattleWorkerRuntimeContext)(battleWorkerRuntimeContext)).WorkerThreadId = (Thread.CurrentThread.ManagedThreadId);
			BattleWorkerRuntimeContext battleWorkerRuntimeContext2 = battleWorkerRuntimeContext;
			BattleWorkerResult battleWorkerResult;
			try
			{
				int num = 3;
				long num5 = default;
				long num11 = default;
				IBattleSessionWorkerKernel battleSessionWorkerKernel = default;
				BattleWorkerCommand battleWorkerCommand = default;
				BattleWorkerResult battleWorkerResult2 = default;
				Func<BattleWorkerStep> func = default;
				bool flag2 = default;
				long num6 = default;
				<>c__DisplayClass206_0 obj4 = default;
				object autonomousKernel = default;
				IBattlePresentationLead battlePresentationLead2 = default;
				int num4 = default;
				long num15 = default;
				int num9 = default;
				int num12 = default;
				object obj7 = default;
				int num8 = default;
				IBattlePresentationLead battlePresentationLead6 = default;
				IBattleDebugDrainableKernel battleDebugDrainableKernel = default;
				<>c__DisplayClass206_0 obj2 = default;
				IBattlePresentationLead battlePresentationLead4 = default;
				bool flag = default;
				int num10 = default;
				int num3 = default;
				while (true)
				{
					object obj5;
					<>c__DisplayClass206_0 obj6;
					<>c__DisplayClass206_0 obj;
					object obj3;
					int num7;
					int num2;
					switch (num)
					{
					case 24:
						((BattleWorkerCancellation)(cancellation)).Request();
						goto IL_07d2;
					case 27:
						obj5 = (Func<BattleWorkerStep>)(() => ((IBattleAutonomousWorkerKernel)(CS$<>8__locals7.autonomousKernel)).ExecuteScheduledTick((BattleThreadHost.ExternalTimeScaleRaw), ((((uint)((BattleThreadHost)(CS$<>8__locals7.<>4__this)).ExternalPausedFlag > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0));
						goto IL_0d08;
					case 38:
						if (!((BattleWorkerCancellation)(cancellation)).IsCancellationRequested)
						{
							num = 48;
							break;
						}
						goto IL_0c1c;
					case 45:
						num5 = ExprUtility.Add((num11), (((BattleThreadHost)(this)).ResolveAutonomousTickInterval((IBattleSessionWorkerKernel)(battleSessionWorkerKernel))));
						((BattleFramePacer)(leadPacer)).Hold((num11));
						goto IL_04b6;
					case 65:
						if (((BattleInputTransport)(input)).TryRead(out *(BattleWorkerCommand*)((UIntPtr)(&battleWorkerCommand))))
						{
							num = 50;
							break;
						}
						goto IL_07d2;
					case 56:
						if (((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).SessionState == BattleWorkerSessionState.Idle)
						{
							num = 51;
							break;
						}
						goto IL_0492;
					case 10:
					{
						long num13 = Stopwatch.GetTimestamp();
						BattleWorkerStep battleWorkerStep = ((IBattleWorkerKernel)(kernel)).Execute(in *(BattleWorkerCommand*)((UIntPtr)(&battleWorkerCommand)));
						long num14 = Stopwatch.GetTimestamp() - num13;
						((BattleThreadHost)(this)).CountProcess();
						((BattleThreadHost)(this)).PublishStep(in *(BattleWorkerStep*)((UIntPtr)(&battleWorkerStep)), (num14));
						if (((BattleWorkerStep*)((nint)(&battleWorkerStep)))->RequestStop)
						{
							num = 67;
							break;
						}
						if (battleSessionWorkerKernel != null)
						{
							num = 47;
							break;
						}
						goto IL_0502;
					}
					case 41:
						if (CS$<>8__locals7.autonomousKernel != null)
						{
							num = 37;
							break;
						}
						goto IL_04b6;
					default:
						ThreadBoundary.RegisterHostWorkerThread();
						((IBattleWorkerKernel)(kernel)).Initialize((BattleWorkerRuntimeContext)(battleWorkerRuntimeContext2));
						if (((BattleThreadHost)(this)).State != (BattleThreadHostState)3)
						{
							num = 59;
							break;
						}
						goto IL_0c58;
					case 55:
						((BattleThreadHost)(this)).ParkForLogicBorrow();
						goto IL_0492;
					case 59:
						((BattleThreadHost)(this)).SetState((BattleThreadHostState)(2));
						goto IL_0c58;
					case 31:
						((BattleThreadHost)(this)).PublishTerminalBestEffort(in *(BattleWorkerResult*)((UIntPtr)(&battleWorkerResult2)));
						num5 = Stopwatch.GetTimestamp() + ((BattleThreadHost)(this)).ResolveAutonomousTickInterval((IBattleSessionWorkerKernel)(battleSessionWorkerKernel));
						if (((BattleWorkerResult*)((nint)(&battleWorkerResult2)))->Kind != (BattleWorkerResultKind)7)
						{
							num = 62;
							break;
						}
						goto IL_01d5;
					case 58:
						((BattleThreadHost)(this)).DiscardQueuedCommandsAsStale();
						goto IL_0751;
					case 16:
						if (!((BattleThreadHost)(this)).TryConsumeLeadFrame((IBattleSessionWorkerKernel)(battleSessionWorkerKernel), (Func<BattleWorkerStep>)(func), ref *(long*)((UIntPtr)(&num5)), out *(bool*)((UIntPtr)(&flag2))))
						{
							num = 29;
							break;
						}
						goto IL_04b6;
					case 30:
						if (((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).SessionState != (BattleWorkerSessionState)2)
						{
							num = 40;
							break;
						}
						goto IL_063c;
					case 39:
						num5 = ExprUtility.Add((num6), (((BattleThreadHost)(this)).ResolveAutonomousTickInterval((IBattleSessionWorkerKernel)(battleSessionWorkerKernel))));
						goto IL_04b6;
					case 25:
						obj4.autonomousKernel = (IBattleAutonomousWorkerKernel)autonomousKernel;
						if (CS$<>8__locals7.autonomousKernel != null)
						{
							num = 27;
							break;
						}
						obj5 = null;
						goto IL_0d08;
					case 22:
						if (((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).SessionState == (BattleWorkerSessionState)2)
						{
							goto IL_0365;
						}
						goto IL_0cb6;
					case 9:
					{
						IBattlePresentationLead battlePresentationLead = ((BattleThreadHost)(this)).PresentationLead;
						if (battlePresentationLead == null)
						{
							battlePresentationLead2 = battlePresentationLead;
							num = 15;
						}
						else
						{
							battlePresentationLead2 = battlePresentationLead;
							num = 63;
						}
						break;
					}
					case 0:
						if (!BattleThreadHost.LogicBorrowRequested)
						{
							goto IL_061d;
						}
						goto IL_07d2;
					case 37:
						if (((BattleThreadHost)(this)).ResolveAutonomousTickInterval((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)) > 0)
						{
							num = 2;
							break;
						}
						goto IL_04b6;
					case 1:
						num4 = 0;
						goto IL_061d;
					case 11:
					{
						BattleWorkerStep battleWorkerStep2 = ((BattleThreadHost)(this)).ExecuteMeasured((Func<BattleWorkerStep>)(func), out *(long*)((UIntPtr)(&num15)));
						((BattleThreadHost)(this)).CountProcess();
						((BattleThreadHost)(this)).PublishStep(in *(BattleWorkerStep*)((UIntPtr)(&battleWorkerStep2)), (num15));
						num5 = ExprUtility.Add((num5), (((BattleThreadHost)(this)).ResolveAutonomousTickInterval((IBattleSessionWorkerKernel)(battleSessionWorkerKernel))));
						num9 += ExprUtility.Xor((-2097817526), (-2097817525));
						num = (((BattleWorkerStep*)((nint)(&battleWorkerStep2)))->RequestStop ? 42 : 14);
						break;
					}
					case 46:
						((BattleWorkerAutoResetSignal)(inputAvailable)).Wait((num12));
						goto IL_0492;
					case 34:
						if (!BattleThreadHost.LogicBorrowRequested)
						{
							if (battleSessionWorkerKernel != null)
							{
								num = 52;
								break;
							}
							goto IL_063c;
						}
						num = 55;
						break;
					case 5:
						func = (Func<BattleWorkerStep>)obj7;
						num5 = ExprUtility.Add((Stopwatch.GetTimestamp()), (((BattleThreadHost)(this)).ResolveAutonomousTickInterval((IBattleSessionWorkerKernel)(battleSessionWorkerKernel))));
						goto IL_0492;
					case 47:
						if (((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).SessionState == (BattleWorkerSessionState)2)
						{
							goto IL_0502;
						}
						goto IL_07d2;
					case 68:
						if (num8 == 0)
						{
							goto IL_04b6;
						}
						goto IL_0c28;
					case 53:
						((IBattlePresentationLead)(battlePresentationLead6)).SkipUnrunPaceTime((num11));
						goto case 19;
					case 62:
						if (((BattleWorkerResult*)((nint)(&battleWorkerResult2)))->Kind == (BattleWorkerResultKind)(4))
						{
							goto IL_01d5;
						}
						goto IL_0751;
					case 44:
						((IBattleDebugDrainableKernel)(battleDebugDrainableKernel)).DrainDebugWork((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto IL_01a3;
					case 13:
						obj6 = obj2;
						if (battleSessionWorkerKernel == null)
						{
							obj2 = obj6;
							num = 61;
							break;
						}
						goto IL_0cea;
					case 57:
						if (((BattleWorkerCancellation)(cancellation)).IsCancellationRequested)
						{
							goto IL_0c1c;
						}
						num = 34;
						break;
					case 26:
						if (num9 != options.AutonomousMaxCatchUpTicks)
						{
							num = 9;
							break;
						}
						goto IL_0c28;
					case 48:
						if (!BattleThreadHost.LogicBorrowRequested)
						{
							if (battleSessionWorkerKernel != null)
							{
								num = 18;
								break;
							}
							goto IL_039d;
						}
						goto IL_0492;
					case 14:
						num6 = Stopwatch.GetTimestamp();
						goto IL_042b;
					case 8:
						obj = obj2;
						obj3 = kernel as IBattleAutonomousWorkerKernel;
						goto IL_0cf8;
					case 52:
						if (((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).TryProcessTransition(out *(BattleWorkerResult*)((UIntPtr)(&battleWorkerResult2))))
						{
							num = 31;
							break;
						}
						goto IL_0751;
					case 28:
						((BattleThreadHost)(this)).CountDroppedStaleSession();
						goto IL_061d;
					case 54:
					{
						num11 = Stopwatch.GetTimestamp();
						IBattlePresentationLead battlePresentationLead5 = ((BattleThreadHost)(this)).PresentationLead;
						if (battlePresentationLead5 == null)
						{
							battlePresentationLead6 = battlePresentationLead5;
							num = 19;
						}
						else
						{
							battlePresentationLead6 = battlePresentationLead5;
							num = 53;
						}
						break;
					}
					case 36:
						num12 = ((BattleThreadHost)(this)).ResolveWaitMilliseconds((num5), (((CS$<>8__locals7.autonomousKernel != null) ? ((byte)1) : ((byte)0))) != 0, (((BattleThreadHost)(this)).ResolveAutonomousTickInterval((IBattleSessionWorkerKernel)(battleSessionWorkerKernel))));
						if (num12 > 0)
						{
							num = 46;
							break;
						}
						goto IL_0492;
					case 67:
						((BattleWorkerCancellation)(cancellation)).Request();
						goto IL_07d2;
					case 64:
						num7 = (((((IBattlePresentationLead)(battlePresentationLead4)).CommitWouldWait ? 1 : 0) == 0) ? 1 : 0);
						goto IL_0d4e;
					case 23:
						if (!BattleThreadHost.LogicBorrowRequested)
						{
							num = 43;
							break;
						}
						goto IL_0cb6;
					case 40:
						if (!((BattleWorkerCancellation)(cancellation)).IsCancellationRequested)
						{
							num = 56;
							break;
						}
						goto IL_0c1c;
					case 29:
						num6 = Stopwatch.GetTimestamp();
						num9 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_042b;
					case 49:
						if (!BattleThreadHost.IsEditorTickPaused)
						{
							if (battleSessionWorkerKernel != null)
							{
								num = 22;
								break;
							}
							goto IL_0365;
						}
						goto IL_0cb6;
					case 50:
						flag = (byte)(1) != 0;
						if (((BattleWorkerCommand*)((nint)(&battleWorkerCommand)))->Kind == (BattleWorkerCommandKind)3)
						{
							num = 24;
							break;
						}
						if (battleSessionWorkerKernel != null)
						{
							num = 35;
							break;
						}
						goto IL_0c8d;
					case 66:
						((BattleWorkerManualResetSignal)(started)).Set();
						Log.Info((string)("[BattleWorkerDiag] waitMode=WaitOneInfinite+SleepPoll"));
						battleWorkerResult = new BattleWorkerResult(0, (BattleWorkerResultKind)ExprUtility.Xor((-2097817526), (-2097817525)), 0, 0, 0, null, 0, (byte)(0) != 0, 0, 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 0, 0, (ulong)(0), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, -1);
						((BattleThreadHost)(this)).PublishTerminalBestEffort(in *(BattleWorkerResult*)((UIntPtr)(&battleWorkerResult)));
						battleSessionWorkerKernel = kernel as IBattleSessionWorkerKernel;
						battleDebugDrainableKernel = kernel as IBattleDebugDrainableKernel;
						obj6 = CS$<>8__locals7;
						if (options.AutonomousTickIntervalStopwatchTicks <= 0)
						{
							obj2 = obj6;
							num = 13;
							break;
						}
						goto IL_0cea;
					case 60:
						if (num10 == 0)
						{
							goto IL_0cb6;
						}
						num = 11;
						break;
					case 18:
						if (((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).SessionState == (BattleWorkerSessionState)2)
						{
							goto IL_039d;
						}
						goto IL_0492;
					case 33:
						if (num6 >= num5)
						{
							num = 26;
							break;
						}
						goto IL_04b6;
					case 21:
						if (num9 < options.AutonomousMaxCatchUpTicks)
						{
							num = 7;
							break;
						}
						goto IL_0cb6;
					case 19:
						num = 45;
						break;
					case 63:
						num2 = (((IBattlePresentationLead)(battlePresentationLead2)).CommitWouldWait ? 1 : 0);
						goto IL_0d78;
					case 7:
						if (!((BattleWorkerCancellation)(cancellation)).IsCancellationRequested)
						{
							num = 49;
							break;
						}
						goto IL_0cb6;
					case 43:
					{
						IBattlePresentationLead battlePresentationLead3 = ((BattleThreadHost)(this)).PresentationLead;
						if (battlePresentationLead3 == null)
						{
							battlePresentationLead4 = battlePresentationLead3;
							num = 20;
						}
						else
						{
							battlePresentationLead4 = battlePresentationLead3;
							num = 64;
						}
						break;
					}
					case 20:
						num7 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0d4e;
					case 51:
						((BattleWorkerAutoResetSignal)(inputAvailable)).Wait();
						goto IL_0492;
					case 32:
						if (num6 >= num5)
						{
							num = 21;
							break;
						}
						goto IL_0cb6;
					case 6:
					{
						bool flag3 = ((BattleThreadHost)(this)).RunAutonomousTicks((Func<BattleWorkerStep>)(func), (num3));
						num5 = Stopwatch.GetTimestamp() + ((BattleThreadHost)(this)).ResolveAutonomousTickInterval((IBattleSessionWorkerKernel)(battleSessionWorkerKernel));
						if (!flag3)
						{
							goto IL_0a89;
						}
						goto IL_0c1c;
					}
					case 12:
						flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						flag2 = (byte)(0) != 0;
						if (battleDebugDrainableKernel != null)
						{
							num = 44;
							break;
						}
						goto IL_01a3;
					case 2:
						num3 = num4;
						if (num3 > 0)
						{
							num = 6;
							break;
						}
						goto IL_0a89;
					case 15:
						num2 = 0;
						goto IL_0d78;
					case 35:
						if (!((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).Accepts(in *(BattleWorkerCommand*)((UIntPtr)(&battleWorkerCommand))))
						{
							num = 28;
							break;
						}
						goto IL_0c8d;
					case 17:
						num = (BattleThreadHost.IsEditorTickPaused ? 54 : 16);
						break;
					case 42:
						((BattleWorkerCancellation)(cancellation)).Request();
						goto IL_0cb6;
					case 61:
						obj = obj2;
						obj3 = null;
						goto IL_0cf8;
					case 4:
						{
							((IBattleWorkerKernel)(kernel)).RequestStop();
							return;
						}
						IL_07d2:
						num = 38;
						break;
						IL_061d:
						num = 65;
						break;
						IL_0a89:
						num = 17;
						break;
						IL_0502:
						num = 0;
						break;
						IL_0365:
						num = 23;
						break;
						IL_0d78:
						num8 = num2;
						num = 68;
						break;
						IL_0cb6:
						num = 33;
						break;
						IL_0c1c:
						num = 4;
						break;
						IL_0c8d:
						num = 10;
						break;
						IL_063c:
						num = 12;
						break;
						IL_0d4e:
						num10 = num7;
						num = 60;
						break;
						IL_0751:
						num = 30;
						break;
						IL_04b6:
						if (!flag && !flag2)
						{
							num = 36;
							break;
						}
						goto IL_0492;
						IL_01d5:
						num = 58;
						break;
						IL_0cf8:
						autonomousKernel = obj3;
						obj4 = obj;
						num = 25;
						break;
						IL_042b:
						num = 32;
						break;
						IL_039d:
						num = 41;
						break;
						IL_0d08:
						obj7 = obj5;
						num = 5;
						break;
						IL_0c58:
						num = 66;
						break;
						IL_0cea:
						obj2 = obj6;
						num = 8;
						break;
						IL_01a3:
						num = 1;
						break;
						IL_0c28:
						num = 39;
						break;
						IL_0492:
						num = 57;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				((BattleThreadHost)(this)).SetFault((Exception)(ex2));
				((BattleThreadHost)(this)).SetState((BattleThreadHostState)(5));
				battleWorkerResult = new BattleWorkerResult(ExprUtility.Multiply((-1691519837), (0)), (BattleWorkerResultKind)(4), ExprUtility.Multiply((-1691519837), (0)), 0, ExprUtility.Xor((-2097817526), (-2097817525)), ex2.ToString(), ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0, 0, 0, (byte)(0) != 0, 0, 0, (ulong)ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0, -1);
				((BattleThreadHost)(this)).PublishTerminalBestEffort(in *(BattleWorkerResult*)((UIntPtr)(&battleWorkerResult)));
				((BattleWorkerManualResetSignal)(started)).Set();
			}
			finally
			{
				try
				{
					int num;
					try
					{
						switch (0)
						{
						default:
							((IBattleWorkerKernel)(kernel)).Shutdown();
							break;
						}
					}
					catch (Exception ex3)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((BattleThreadHost)(this)).SetState((BattleThreadHostState)(5));
								break;
							default:
							{
								Exception ex4 = ex3;
								if (((BattleThreadHost)(this)).TrySetFault((Exception)(ex4)))
								{
									num = 1;
									continue;
								}
								break;
							}
							}
							break;
						}
					}
					num = 2;
					while (true)
					{
						switch (num)
						{
						case 1:
							((BattleThreadHost)(this)).SetState((BattleThreadHostState)(ExprUtility.Add((2018297415), (-2018297411))));
							battleWorkerResult = new BattleWorkerResult(ExprUtility.Multiply((-1691519837), (0)), (BattleWorkerResultKind)5, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), 0, null, 0, (byte)(0) != 0, 0, ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0, ExprUtility.Multiply((-1691519837), (0)), 0, (ulong)(0), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, -1);
							((BattleThreadHost)(this)).PublishTerminalBestEffort(in *(BattleWorkerResult*)((UIntPtr)(&battleWorkerResult)));
							goto IL_1092;
						default:
							if (((BattleThreadHost)(this)).Fault == null)
							{
								num = 1;
								continue;
							}
							goto IL_1092;
						case 0:
							{
								((BattleWorkerManualResetSignal)(stopped)).Set();
								BattleThreadHost.Unregister((BattleThreadHost)(this));
								break;
							}
							IL_1092:
							num = 0;
							continue;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((BattleThreadHost)(this)).MarkRunExited();
						ThreadBoundary.UnregisterHostWorkerThread();
						break;
					}
				}
			}
		}

		private unsafe bool TryConsumeLeadFrame(IBattleSessionWorkerKernel sessionKernel, Func<BattleWorkerStep> scheduledTick, ref long nextTick, out bool ranTick)
		{
			int num = 17;
			long num4 = default;
			IBattlePresentationLead battlePresentationLead = default;
			long num6 = default;
			long num7 = default;
			long num11 = default;
			int num5 = default;
			long num9 = default;
			ref long reference3 = default;
			ref long reference = default;
			long num2 = default;
			long num3 = default;
			while (true)
			{
				ref long reference2;
				long num8;
				long num10;
				switch (num)
				{
				case 18:
					return (byte)(0) != 0;
				case 12:
					num = ((((BattleThreadHost)(this)).ExternalPausedFlag == 0) ? 1 : 3);
					break;
				case 11:
				{
					num4 = ((IBattlePresentationLead)(battlePresentationLead)).CompletedTick;
					BattleWorkerStep battleWorkerStep = ((BattleThreadHost)(this)).ExecuteMeasured((Func<BattleWorkerStep>)(scheduledTick), out *(long*)((UIntPtr)(&num6)));
					((BattleThreadHost)(this)).CountProcess();
					((BattleThreadHost)(this)).PublishStep(in *(BattleWorkerStep*)((UIntPtr)(&battleWorkerStep)), (num6));
					nextTick = ExprUtility.Add((Stopwatch.GetTimestamp()), (num7));
					num = ((!((BattleWorkerStep*)((nint)(&battleWorkerStep)))->RequestStop) ? 16 : 5);
					break;
				}
				case 0:
					num7 = ((BattleThreadHost)(this)).ResolveAutonomousTickInterval((IBattleSessionWorkerKernel)(sessionKernel));
					num = ((num7 <= 0) ? 10 : 2);
					break;
				case 20:
					ranTick = (byte)(1) != 0;
					return (byte)(1) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
				{
					long num12 = num11;
					if (num5 <= 0)
					{
						num9 = num12;
						reference3 = ref nextTick;
						num = 22;
					}
					else
					{
						num9 = num12;
						reference3 = ref nextTick;
						num = 6;
					}
					break;
				}
				case 19:
					pacedLead = battlePresentationLead;
					((BattleFramePacer)(leadPacer)).Reset();
					goto IL_0176;
				case 25:
					((IBattlePresentationLead)(battlePresentationLead)).SkipUnrunPaceTime((Stopwatch.GetTimestamp()));
					num5 = ((IBattlePresentationLead)(battlePresentationLead)).FramesUntilLeadLimit((0));
					num = ((num5 != ExprUtility.Multiply((1818923289), (1456587991))) ? 12 : 18);
					break;
				case 1:
					if (!((BattleWorkerCancellation)(cancellation)).IsCancellationRequested)
					{
						num = 7;
						break;
					}
					goto IL_03b7;
				case 4:
					if (((BattleFramePacer)(leadPacer)).TryTakeOne((num7)))
					{
						num = 11;
						break;
					}
					goto IL_027a;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					((BattleWorkerCancellation)(cancellation)).Request();
					ranTick = (byte)(1) != 0;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					if (!BattleThreadHost.LogicBorrowRequested)
					{
						if (sessionKernel != null)
						{
							num = 23;
							break;
						}
						goto IL_009c;
					}
					goto IL_03b7;
				case 14:
					((BattleFramePacer)(leadPacer)).Accrue((num11), (num7));
					if (num5 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_027a;
				case 8:
					((BattleFramePacer)(leadPacer)).Refund((num7));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 15:
					((BattleFramePacer)(leadPacer)).Hold((num11));
					nextTick = ExprUtility.Add((num11), (num7));
					return (byte)(1) != 0;
				case 22:
					reference2 = ref reference3;
					num8 = num9;
					num10 = num7;
					goto IL_0500;
				case 23:
					if (((IBattleSessionWorkerKernel)(sessionKernel)).SessionState == (BattleWorkerSessionState)2)
					{
						goto IL_009c;
					}
					goto IL_03b7;
				case 3:
					((BattleFramePacer)(leadPacer)).Hold((Stopwatch.GetTimestamp()));
					return (byte)(0) != 0;
				default:
					ranTick = (byte)(0) != 0;
					battlePresentationLead = ((BattleThreadHost)(this)).PresentationLead;
					if (battlePresentationLead != pacedLead)
					{
						num = 19;
						break;
					}
					goto IL_0176;
				case 2:
					num11 = Stopwatch.GetTimestamp();
					num = ((!((IBattlePresentationLead)(battlePresentationLead)).CommitWouldWait) ? 14 : 15);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					reference2 = ref reference3;
					num8 = num9;
					num10 = ((BattleFramePacer)(leadPacer)).WaitForOne((num7));
					goto IL_0500;
				case 16:
					num = ((((IBattlePresentationLead)(battlePresentationLead)).CompletedTick != num4) ? 20 : 8);
					break;
				case 21:
					{
						reference = num2 + num3;
						return (byte)(1) != 0;
					}
					IL_0176:
					num = ((battlePresentationLead != null && scheduledTick != null) ? 25 : 13);
					break;
					IL_0500:
					num3 = num10;
					num2 = num8;
					reference = ref reference2;
					num = 21;
					break;
					IL_009c:
					num = 0;
					break;
					IL_027a:
					num = 24;
					break;
					IL_03b7:
					num = 9;
					break;
				}
			}
		}

		private unsafe bool RunAutonomousTicks(Func<BattleWorkerStep> scheduledTick, int tickCount)
		{
			int num = 5;
			long num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((BattleWorkerCancellation)(cancellation)).IsCancellationRequested)
					{
						goto IL_00a2;
					}
					num = 8;
					break;
				case 6:
					return ((BattleWorkerCancellation)(cancellation)).IsCancellationRequested;
				case 7:
				{
					BattleWorkerStep battleWorkerStep = ((BattleThreadHost)(this)).ExecuteMeasured((Func<BattleWorkerStep>)(scheduledTick), out *(long*)((UIntPtr)(&num3)));
					((BattleThreadHost)(this)).CountProcess();
					((BattleThreadHost)(this)).PublishStep(in *(BattleWorkerStep*)((UIntPtr)(&battleWorkerStep)), (num3));
					num = ((!((BattleWorkerStep*)((nint)(&battleWorkerStep)))->RequestStop) ? 3 : 4);
					break;
				}
				default:
					num2 = 0;
					goto IL_0062;
				case 3:
					num2 += 1;
					goto IL_0062;
				case 1:
					if (num2 < tickCount)
					{
						num = 0;
						break;
					}
					goto IL_00a2;
				case 4:
					((BattleWorkerCancellation)(cancellation)).Request();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					num = (BattleThreadHost.LogicBorrowRequested ? 6 : 7);
					break;
				case 2:
					{
						return ((BattleWorkerCancellation)(cancellation)).IsCancellationRequested;
					}
					IL_00a2:
					num = 2;
					break;
					IL_0062:
					num = 1;
					break;
				}
			}
		}

		private BattleWorkerStep ExecuteMeasured(Func<BattleWorkerStep> execute, out long elapsedTicks)
		{
			switch (0)
			{
			default:
			{
				long num = Stopwatch.GetTimestamp();
				try
				{
					return 0 switch
					{
						_ => execute(), 
					};
				}
				finally
				{
					switch (0)
					{
					default:
						elapsedTicks = ExprUtility.Subtract((Stopwatch.GetTimestamp()), (num));
						break;
					}
				}
			}
			}
		}

		private unsafe void PublishStep(in BattleWorkerStep step, long elapsedTicks)
		{
			BattleWorkerSnapshot battleWorkerSnapshot = default;
			BattleWorkerResult battleWorkerResult = default;
						goto __obf_state_89_default;
			__obf_state_89_0:
				((BattleSnapshotBuffer<BattleWorkerSnapshot>)(snapshots)).Publish(in *(BattleWorkerSnapshot*)((UIntPtr)(&battleWorkerSnapshot)));
				goto IL_006a;
			__obf_state_89_4:
				battleWorkerResult = ((BattleWorkerResult*)((nint)(&battleWorkerResult)))->WithExecutionTimestamp((elapsedTicks));
				goto IL_0099;
			__obf_state_89_5:
				((BattleThreadHost)(this)).PublishReliable(in *(BattleWorkerResult*)((UIntPtr)(&battleWorkerResult)));
				return;
			__obf_state_89_default:
				battleWorkerSnapshot = ((BattleWorkerStep*)((nint)Unsafe.AsPointer(ref step)))->Snapshot;
				if (((BattleWorkerSnapshot*)((nint)(&battleWorkerSnapshot)))->IsValid)
				{
					goto __obf_state_89_0;
				}
				goto IL_006a;
			__obf_state_89_3:
				if (((BattleWorkerStep*)((nint)Unsafe.AsPointer(ref step)))->HasReliableResult)
				{
					goto __obf_state_89_2;
				}
				return;
			__obf_state_89_2:
				{
					battleWorkerResult = ((BattleWorkerStep*)((nint)Unsafe.AsPointer(ref step)))->ReliableResult;
					if (((BattleWorkerResult*)((nint)(&battleWorkerResult)))->ExecutionTimestampTicks == 0L)
					{
						goto __obf_state_89_4;
					}
					goto IL_0099;
				}
			IL_0099:
				goto __obf_state_89_5;
			IL_006a:
				goto __obf_state_89_3;


		}

		private long ResolveAutonomousTickInterval(IBattleSessionWorkerKernel sessionKernel)
		{
			return ((sessionKernel != null) ? 0 : 1) switch
			{
				0 => ((IBattleSessionWorkerKernel)(sessionKernel)).AutonomousTickIntervalStopwatchTicks, 
				_ => options.AutonomousTickIntervalStopwatchTicks, 
			};
		}

		private int ResolveWaitMilliseconds(long nextTick, bool autonomous, long tickInterval)
		{
			int num;
			if (autonomous)
			{
				num = 10;
				goto IL_000b;
			}
			goto IL_0180;
			IL_0180:
			num = 7;
			goto IL_000b;
			IL_000b:
			long num3 = default;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num3 <= 2147483647) ? 9 : 4);
					continue;
				case 9:
					return (int)num3;
				case 8:
					num = (BattleThreadHost.IsEditorTickPaused ? 5 : 1);
					continue;
				case 5:
					return Math.Max(ExprUtility.Xor((-2097817526), (-2097817525)), options.IdleWaitMilliseconds);
				case 2:
					return 1;
				case 1:
					return 0;
				case 3:
					num3 = ExprUtility.Divide((ExprUtility.Multiply((num2), (1000))), (Stopwatch.Frequency));
					num = ((num3 < ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 0);
					continue;
				case 6:
					num2 = nextTick - Stopwatch.GetTimestamp();
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 3 : 8);
					continue;
				case 7:
					return options.IdleWaitMilliseconds;
				case 4:
					return 2147483647;
				}
				if (tickInterval > ExprUtility.Multiply((-1691519837), (0)))
				{
					num = 6;
					continue;
				}
				break;
			}
			goto IL_0180;
		}

		private unsafe void PublishReliable(in BattleWorkerResult result)
		{
			int num = 6;
			bool flag = default;
			long num2 = default;
			IBattleSessionWorkerKernel battleSessionWorkerKernel = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((BattleThreadHost)(this)).CountBackpressure();
					goto IL_0072;
				case 1:
					((BattleWorkerAutoResetSignal)(outputSpaceAvailable)).Wait((options.IdleWaitMilliseconds));
					goto IL_009c;
				default:
					num2 = Stopwatch.GetTimestamp();
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_009c;
				case 3:
					if (((IBattleSessionWorkerKernel)(battleSessionWorkerKernel)).SessionState != (BattleWorkerSessionState)2)
					{
						return;
					}
					goto IL_0185;
				case 5:
					num = ((ExprUtility.Subtract((Stopwatch.GetTimestamp()), (num2)) * (1000) / Stopwatch.Frequency >= options.OutputBackpressureTimeoutMilliseconds) ? 8 : 1);
					break;
				case 7:
					if (((BattleOutputTransport)(output)).TryWrite(in *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result))))
					{
						return;
					}
					num = 0;
					break;
				case 8:
					((BattleThreadHost)(this)).CountBackpressureTimeout();
					throw new TimeoutException("Battle worker output backpressure timeout.");
				case 4:
					battleSessionWorkerKernel = kernel as IBattleSessionWorkerKernel;
					if (battleSessionWorkerKernel != null)
					{
						num = 3;
						break;
					}
					goto IL_0185;
				case 0:
					{
						if (((BattleWorkerCancellation)(cancellation)).IsCancellationRequested)
						{
							return;
						}
						num = 4;
						break;
					}
					IL_0072:
					num = 5;
					break;
					IL_009c:
					num = 7;
					break;
					IL_0185:
					if (!flag)
					{
						num = 2;
						break;
					}
					goto IL_0072;
				}
			}
		}

		private unsafe void PublishTerminalBestEffort(in BattleWorkerResult result)
		{
			((BattleOutputTransport)(output)).TryWrite(in *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result)));
		}

		private static void ValidateOptions(BattleThreadHostOptions options)
		{
						goto __obf_state_90_default;
			__obf_state_90_4:
				if (options.StartTimeoutMilliseconds > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_90_1;
				}
				goto IL_0035;
			__obf_state_90_3:
				if (options.IdleWaitMilliseconds >= 0)
				{
					goto __obf_state_90_5;
				}
				goto IL_0035;
			__obf_state_90_0:
				if (options.OutputCapacity >= 2)
				{
					goto __obf_state_90_3;
				}
				goto IL_0035;
			__obf_state_90_6:
				if (options.AutonomousTickIntervalStopwatchTicks >= 0)
				{
					goto __obf_state_90_2;
				}
				goto IL_0035;
			__obf_state_90_1:
				if (options.StopTimeoutMilliseconds > 0)
				{
					goto __obf_state_90_6;
				}
				goto IL_0035;
			__obf_state_90_8:
				throw new ArgumentOutOfRangeException("options");
			__obf_state_90_2:
				if (options.AutonomousMaxCatchUpTicks <= 0)
				{
					goto IL_0035;
				}
				return;
			__obf_state_90_5:
				if (options.OutputBackpressureTimeoutMilliseconds > 0)
				{
					goto __obf_state_90_4;
				}
				goto IL_0035;
			__obf_state_90_default:
				{
					if (options.InputCapacity >= 2)
					{
						goto __obf_state_90_0;
					}
					goto IL_0035;
				}
			IL_0035:
				goto __obf_state_90_8;


		}

		unsafe bool IBattleThreadHost.TrySubmit(in BattleWorkerCommand command)
		{
			return ((BattleThreadHost)(this)).TrySubmit(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref command)));
		}
	}
}
