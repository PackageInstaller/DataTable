namespace VGame.Battle.Model
{
	public sealed class InlineBattleHost : IBattleThreadHost, IDisposable
	{
		private const int MaxCommandsPerTurn = 64;

		private readonly Queue<BattleWorkerCommand> commands;

		private readonly Queue<BattleWorkerResult> results;

		private readonly BattleSnapshotBuffer<BattleWorkerSnapshot> snapshots;

		private readonly BattleWorkerCancellation cancellation;

		private readonly int inputCapacity;

		private IBattleWorkerKernel sessionKernel;

		private IThreadBoundary logicBoundary;

		private ILogicThreadWait logicWait;

		private long nextSessionId;

		private long sessionId;

		private long lastDetachedSessionId;

		private long submitted;

		private long processed;

		private long droppedStaleSessionCount;

		private int externalPaused;

		private bool inRun;

		private bool detachAfterRun;

		private Exception fault;

		private Exception sessionFault;

		private BattleThreadHostState state;

		private BattleWorkerSessionState sessionState;

		public BattleThreadHostState State => state;

		public Exception Fault => fault;

		public BattleWorkerSessionState SessionState => sessionState;

		public Exception SessionFault => sessionFault;

		public bool ExecutesOnCaller => (byte)(1) != 0;

		public int QueuedInputCount => commands.Count;

		public InlineBattleHost(int inputCapacity = 256)
		{
			int num = 1;
			InlineBattleHost inlineBattleHost3 = default;
			InlineBattleHost inlineBattleHost = default;
			int num2 = default;
			while (true)
			{
				InlineBattleHost inlineBattleHost2;
				int num3;
				switch (num)
				{
				case 2:
					inlineBattleHost2 = inlineBattleHost3;
					num3 = inputCapacity;
					goto IL_0090;
				case 0:
					inlineBattleHost2 = inlineBattleHost3;
					num3 = 1;
					goto IL_0090;
				case 3:
					{
						inlineBattleHost.inputCapacity = num2;
						return;
					}
					IL_0090:
					num2 = num3;
					inlineBattleHost = inlineBattleHost2;
					num = 3;
					continue;
				}
				commands = new Queue<BattleWorkerCommand>();
				results = new Queue<BattleWorkerResult>();
				snapshots = new BattleSnapshotBuffer<BattleWorkerSnapshot>();
				cancellation = new BattleWorkerCancellation();
				base..ctor();
				if (inputCapacity >= (1))
				{
					inlineBattleHost3 = this;
					num = 2;
				}
				else
				{
					inlineBattleHost3 = this;
					num = 0;
				}
			}
		}

		public bool Start()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (state != BattleThreadHostState.Created)
					{
						num = 5;
						break;
					}
					goto IL_0083;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					if (state != (BattleThreadHostState)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 2;
						break;
					}
					goto IL_0083;
				default:
					num = ((state != (BattleThreadHostState)2) ? 4 : 3);
					break;
				case 1:
					{
						((BattleWorkerCancellation)(cancellation)).Reset();
						state = (BattleThreadHostState)2;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0083:
					num = 1;
					break;
				}
			}
		}

		public void RequestStop()
		{
			int num = 3;
			IBattleWorkerKernel battleWorkerKernel = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (sessionId != 0L)
					{
						num = 8;
						continue;
					}
					goto IL_0044;
				case 4:
				{
					state = (BattleThreadHostState)3;
					((BattleWorkerCancellation)(cancellation)).Request();
					IBattleWorkerKernel battleWorkerKernel2 = sessionKernel;
					if (battleWorkerKernel2 == null)
					{
						battleWorkerKernel = battleWorkerKernel2;
						num = 7;
					}
					else
					{
						battleWorkerKernel = battleWorkerKernel2;
						num = 6;
					}
					continue;
				}
				case 1:
					if (state != (BattleThreadHostState)3)
					{
						return;
					}
					goto IL_005c;
				case 5:
					state = (BattleThreadHostState)ExprUtility.Add((2018297415), (-2018297411));
					return;
				case 8:
					((InlineBattleHost)(this)).DetachSession((sessionId), (-1));
					goto IL_0044;
				case 0:
					if (state == (BattleThreadHostState)3)
					{
						num = 5;
						continue;
					}
					return;
				default:
					if (state != (BattleThreadHostState)2)
					{
						num = 1;
						continue;
					}
					goto IL_005c;
				case 7:
					break;
				case 6:
					{
						((IBattleWorkerKernel)(battleWorkerKernel)).RequestStop();
						break;
					}
					IL_0044:
					num = 0;
					continue;
					IL_005c:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		public bool Stop(int timeoutMilliseconds = -1)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (state == BattleThreadHostState.Created)
					{
						goto IL_0048;
					}
					num = 2;
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				default:
					num = ((state != (BattleThreadHostState)6) ? 7 : 0);
					break;
				case 7:
					num = ((state == (BattleThreadHostState)5) ? 4 : 3);
					break;
				case 3:
					if (state != (BattleThreadHostState)(4))
					{
						num = 6;
						break;
					}
					goto IL_0048;
				case 0:
					return (byte)(0) != 0;
				case 2:
					{
						((InlineBattleHost)(this)).RequestStop();
						return state == (BattleThreadHostState)(4);
					}
					IL_0048:
					num = 1;
					break;
				}
			}
		}

		public void AbandonWithoutDispose()
		{
			sessionKernel = null;
			sessionId = 0;
			sessionState = (BattleWorkerSessionState)ExprUtility.Multiply((-1691519837), (0));
			commands.Clear();
			InlineBattleHost.Park();
			state = (BattleThreadHostState)(4);
		}

		public unsafe bool TrySubmit(in BattleWorkerCommand command)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 7:
					if (((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->SessionId != 0L)
					{
						num = 1;
						break;
					}
					goto IL_0096;
				case 3:
					num = ((commands.Count < inputCapacity) ? 5 : 0);
					break;
				case 2:
					if (sessionState == (BattleWorkerSessionState)2)
					{
						num = 7;
						break;
					}
					goto IL_00a1;
				case 0:
					return (byte)(0) != 0;
				default:
					if (state == (BattleThreadHostState)2)
					{
						num = 2;
						break;
					}
					goto IL_00a1;
				case 4:
					droppedStaleSessionCount += ExprUtility.Xor((-2097817526), (-2097817525));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					if (((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->SessionId == sessionId)
					{
						num = 3;
						break;
					}
					goto IL_0096;
				case 5:
					{
						commands.Enqueue(command);
						submitted = ExprUtility.Add((submitted), (1));
						return (byte)(1) != 0;
					}
					IL_0096:
					num = 4;
					break;
					IL_00a1:
					num = 8;
					break;
				}
			}
		}

		public bool TryReadOutput(out BattleWorkerResult result)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((results.Count != 0) ? 2 : 0);
					break;
				case 0:
					result = default;
					return (byte)(0) != 0;
				case 2:
					result = results.Dequeue();
					return (byte)(1) != 0;
				}
			}
		}

		public unsafe bool TryAcquireLatestSnapshot(out BattleSnapshotReadHandle<BattleWorkerSnapshot> handle)
		{
			return ((BattleSnapshotBuffer<BattleWorkerSnapshot>)(snapshots)).TryAcquireLatest(out *(BattleSnapshotReadHandle<BattleWorkerSnapshot>*)((UIntPtr)Unsafe.AsPointer(ref handle)));
		}

		public void NoteDroppedStaleSession()
		{
			droppedStaleSessionCount += ExprUtility.Xor((-2097817526), (-2097817525));
		}

		public bool DetachSession(long sessionId, int timeoutMilliseconds = -1)
		{
			int num;
			if (sessionId != 0L)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_011a;
			IL_011a:
			if (sessionId != 0L)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_010f;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 7:
					break;
				case 5:
					goto IL_0064;
				default:
					goto IL_0079;
				case 0:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 2:
					goto IL_00a9;
				case 6:
					detachAfterRun = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return (byte)(1) != 0;
				case 8:
					return (byte)(1) != 0;
				case 3:
					goto IL_00f6;
				case 4:
					results.Clear();
					((BattleSnapshotBuffer<BattleWorkerSnapshot>)(snapshots)).Reset();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				if (sessionId != this.sessionId)
				{
					goto IL_010f;
				}
				num = 5;
				continue;
				IL_00f6:
				if (lastDetachedSessionId != sessionId)
				{
					break;
				}
				num = 8;
				continue;
				IL_0079:
				if (sessionState != BattleWorkerSessionState.Idle)
				{
					break;
				}
				num = 3;
				continue;
				IL_00a9:
				num = ((!((InlineBattleHost)(this)).DetachNow((sessionId))) ? 9 : 4);
				continue;
				IL_0064:
				num = ((!inRun) ? 2 : 6);
			}
			goto IL_011a;
			IL_010f:
			num = 0;
			goto IL_000b;
		}

		public bool AttachSession(IBattleWorkerKernel sessionKernel, long tickIntervalStopwatchTicks, out long sessionId, int timeoutMilliseconds = -1)
		{
			int num = 6;
			IBattleInlineWorkerKernel battleInlineWorkerKernel = default;
			while (true)
			{
				switch (num)
				{
				default:
					sessionId = ExprUtility.Multiply((-1691519837), (0));
					if (state == (BattleThreadHostState)2)
					{
						num = 1;
						break;
					}
					goto IL_0146;
				case 1:
					if (this.sessionKernel == null)
					{
						num = 2;
						break;
					}
					goto IL_0146;
				case 4:
					sessionId = (nextSessionId = ExprUtility.Add((nextSessionId), (1)));
					if (sessionId == 0L)
					{
						num = 8;
						break;
					}
					goto IL_015f;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((tickIntervalStopwatchTicks >= 0) ? 4 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 8:
					sessionId = (nextSessionId = ExprUtility.Add((nextSessionId), (ExprUtility.Xor((-2097817526), (-2097817525)))));
					goto IL_015f;
				case 2:
					if (sessionState == BattleWorkerSessionState.Idle)
					{
						num = 5;
						break;
					}
					goto IL_0146;
				case 7:
					{
						BattleWorkerRuntimeContext battleWorkerRuntimeContext = new BattleWorkerRuntimeContext(cancellation);
						((BattleWorkerRuntimeContext)(battleWorkerRuntimeContext)).WorkerThreadId = (Thread.CurrentThread.ManagedThreadId);
						((BattleWorkerRuntimeContext)(battleWorkerRuntimeContext)).SessionId = (sessionId);
						BattleWorkerRuntimeContext battleWorkerRuntimeContext2 = battleWorkerRuntimeContext;
						sessionState = (BattleWorkerSessionState)(1);
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
									((IBattleInlineWorkerKernel)(battleInlineWorkerKernel)).LeaveInlineTurn();
									goto case 2;
								case 2:
									num = 0;
									continue;
								case 0:
									InlineBattleHost.Park();
									this.sessionKernel = sessionKernel;
									this.sessionId = sessionId;
									sessionFault = null;
									sessionState = (BattleWorkerSessionState)2;
									results.Enqueue(new BattleWorkerResult(0, (BattleWorkerResultKind)6, 0, 0, 0, null, sessionId, (byte)(0) != 0, 0, 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 0, 0, (ulong)(0), (byte)(0) != 0, -1));
									return (byte)(1) != 0;
								}
								((IBattleWorkerKernel)(sessionKernel)).Initialize((BattleWorkerRuntimeContext)(battleWorkerRuntimeContext2));
								logicBoundary = ThreadBoundary.Current;
								logicWait = LogicThreadWait.Current;
								IBattleInlineWorkerKernel obj = sessionKernel as IBattleInlineWorkerKernel;
								if (obj == null)
								{
									battleInlineWorkerKernel = obj;
									num = 2;
								}
								else
								{
									battleInlineWorkerKernel = obj;
									num = 3;
								}
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception ex2 = ex;
								sessionFault = ex2;
								sessionState = (BattleWorkerSessionState)(4);
								InlineBattleHost.Cleanup((IBattleWorkerKernel)(sessionKernel));
								InlineBattleHost.Park();
								this.sessionKernel = null;
								this.sessionId = 0;
								sessionState = (BattleWorkerSessionState)(0);
								sessionId = ExprUtility.Multiply((-1691519837), (0));
								return (byte)(0) != 0;
							}
							}
						}
					}
					IL_015f:
					num = 7;
					break;
					IL_0146:
					num = 0;
					break;
				}
			}
		}

		public void SetExternalPaused(bool paused)
		{
			int num = 1;
			InlineBattleHost inlineBattleHost3 = default;
			InlineBattleHost inlineBattleHost = default;
			int num2 = default;
			while (true)
			{
				InlineBattleHost inlineBattleHost2;
				int num3;
				switch (num)
				{
				case 0:
					inlineBattleHost2 = inlineBattleHost3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0063;
				case 2:
					inlineBattleHost2 = inlineBattleHost3;
					num3 = 1;
					goto IL_0063;
				case 3:
					{
						inlineBattleHost.externalPaused = num2;
						return;
					}
					IL_0063:
					num2 = num3;
					inlineBattleHost = inlineBattleHost2;
					num = 3;
					continue;
				}
				if (!paused)
				{
					inlineBattleHost3 = this;
					num = 0;
				}
				else
				{
					inlineBattleHost3 = this;
					num = 2;
				}
			}
		}

		public unsafe void RunDueWork(bool runAutonomousTick)
		{
			int num = 2;
			IBattleInlineWorkerKernel battleInlineWorkerKernel = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (inRun)
					{
						return;
					}
					num = 5;
					continue;
				case 4:
					if (sessionKernel != null)
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					if (state != (BattleThreadHostState)2)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					if (sessionState != (BattleWorkerSessionState)2)
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					inRun = (byte)(1) != 0;
					((InlineBattleHost)(this)).Install();
					battleInlineWorkerKernel = sessionKernel as IBattleInlineWorkerKernel;
					if (battleInlineWorkerKernel != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					((IBattleInlineWorkerKernel)(battleInlineWorkerKernel)).EnterInlineTurn();
					break;
				}
				break;
			}
			try
			{
				num = 2;
				BattleWorkerCommand battleWorkerCommand = default;
				int num4 = default;
				IBattleAutonomousWorkerKernel battleAutonomousWorkerKernel = default;
				while (true)
				{
					switch (num)
					{
					case 9:
						if (commands.Count <= 0)
						{
							goto IL_02b1;
						}
						num = 10;
						break;
					case 4:
						runAutonomousTick = (byte)(0) != 0;
						goto IL_02b1;
					case 10:
					{
						battleWorkerCommand = commands.Dequeue();
						BattleWorkerStep battleWorkerStep2 = ((InlineBattleHost)(this)).Execute((IBattleWorkerKernel)(sessionKernel), in *(BattleWorkerCommand*)((UIntPtr)(&battleWorkerCommand)));
						((InlineBattleHost)(this)).Publish(in *(BattleWorkerStep*)((UIntPtr)(&battleWorkerStep2)), (0));
						processed = ExprUtility.Add((processed), (1));
						num4 += 1;
						if (BattleThreadHost.IsEditorDrivenFrame)
						{
							num = 6;
							break;
						}
						goto IL_0254;
					}
					case 6:
						if (((BattleWorkerCommand*)((nint)(&battleWorkerCommand)))->AdvanceFrame)
						{
							num = 4;
							break;
						}
						goto IL_0254;
					case 0:
						if (!detachAfterRun)
						{
							goto IL_0220;
						}
						goto IL_02b1;
					case 8:
						if (ExprUtility.And((((detachAfterRun ? 1 : 0) == 0) ? 1 : 0), (runAutonomousTick ? 1 : 0)) != 0)
						{
							num = 5;
							break;
						}
						return;
					case 1:
						if (num4 < 64)
						{
							num = 9;
							break;
						}
						goto IL_02b1;
					case 5:
						if (commands.Count == 0)
						{
							num = 3;
							break;
						}
						return;
					case 3:
						battleAutonomousWorkerKernel = sessionKernel as IBattleAutonomousWorkerKernel;
						if (battleAutonomousWorkerKernel != null)
						{
							num = 7;
							break;
						}
						return;
					default:
						num4 = 0;
						goto IL_0220;
					case 7:
						{
							long num2 = Stopwatch.GetTimestamp();
							BattleWorkerStep battleWorkerStep;
							try
							{
								battleWorkerStep = 0 switch
								{
									_ => ((IBattleAutonomousWorkerKernel)(battleAutonomousWorkerKernel)).ExecuteScheduledTick((((FP*)((nint)Unsafe.AsPointer(ref EngineTime.editorTimeScale)))->RawValue), ((((uint)externalPaused > (uint)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0), 
								};
							}
							catch (Exception ex)
							{
								switch (0)
								{
								default:
								{
									Exception ex2 = ex;
									battleWorkerStep = ((InlineBattleHost)(this)).FaultStep((Exception)(ex2));
									break;
								}
								}
							}
							switch (0)
							{
							}
							long num3 = Stopwatch.GetTimestamp() - num2;
							((InlineBattleHost)(this)).Publish(in *(BattleWorkerStep*)((UIntPtr)(&battleWorkerStep)), (num3));
							return;
						}
						IL_02b1:
						num = 8;
						break;
						IL_0254:
						num = 0;
						break;
						IL_0220:
						num = 1;
						break;
					}
				}
			}
			finally
			{
				if (battleInlineWorkerKernel != null)
				{
					num = 1;
					goto IL_03b2;
				}
				goto IL_0420;
				IL_0420:
				num = 3;
				goto IL_03b2;
				IL_03b2:
				long num5 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						InlineBattleHost.Park();
						inRun = (byte)(0) != 0;
						if (detachAfterRun)
						{
							num = 0;
							continue;
						}
						goto end_IL_03b2;
					case 2:
						((InlineBattleHost)(this)).DetachNow((num5));
						goto end_IL_03b2;
					default:
						((IBattleInlineWorkerKernel)(battleInlineWorkerKernel)).LeaveInlineTurn();
						break;
					case 0:
						detachAfterRun = (byte)(0) != 0;
						num5 = sessionId;
						if (num5 != 0L)
						{
							num = 2;
							continue;
						}
						goto end_IL_03b2;
					}
					goto IL_0420;
					continue;
					end_IL_03b2:
					break;
				}
			}
		}

		public BattleThreadHostSnapshot CaptureStatus()
		{
			int num = 1;
			int num8 = default;
			int num10 = default;
			int num12 = default;
			int num14 = default;
			int num16 = default;
			int num18 = default;
			long num20 = default;
			long num22 = default;
			long num24 = default;
			long num26 = default;
			long num28 = default;
			long num30 = default;
			Exception ex4 = default;
			int num32 = default;
			int num34 = default;
			int num36 = default;
			int num38 = default;
			int num40 = default;
			int num42 = default;
			long num44 = default;
			long num46 = default;
			long num48 = default;
			long num50 = default;
			long num52 = default;
			long num54 = default;
			object obj3 = default;
			int num56 = default;
			long num58 = default;
			long num60 = default;
			int num62 = default;
			int num64 = default;
			int num66 = default;
			int num68 = default;
			int num70 = default;
			int num72 = default;
			long num74 = default;
			long num76 = default;
			long num78 = default;
			long num80 = default;
			long num82 = default;
			long num84 = default;
			object obj6 = default;
			Exception ex = default;
			int num2 = default;
			int workerThreadId = default;
			int inputCount = default;
			int outputCount = default;
			int inputPeak = default;
			int outputPeak = default;
			long num3 = default;
			long num4 = default;
			long outputBackpressureCount = default;
			long outputBackpressureTimeoutCount = default;
			long droppedSnapshotCount = default;
			long stopTimeoutCount = default;
			object faultMessage = default;
			int num5 = default;
			long activeSessionId = default;
			long num6 = default;
			object sessionFaultMessage = default;
			while (true)
			{
				int num7;
				int num9;
				int num11;
				int num13;
				int num15;
				int num17;
				long num19;
				long num21;
				long num23;
				long num25;
				long num27;
				long num29;
				object obj;
				int num31;
				int num33;
				int num35;
				int num37;
				int num39;
				int num41;
				long num43;
				long num45;
				long num47;
				long num49;
				long num51;
				long num53;
				object obj2;
				int num55;
				long num57;
				long num59;
				object obj4;
				switch (num)
				{
				case 0:
					num7 = num8;
					num9 = num10;
					num11 = num12;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					num19 = num20;
					num21 = num22;
					num23 = num24;
					num25 = num26;
					num27 = num28;
					num29 = num30;
					obj = ex4.Message;
					goto IL_01dd;
				case 4:
					num31 = num32;
					num33 = num34;
					num35 = num36;
					num37 = num38;
					num39 = num40;
					num41 = num42;
					num43 = num44;
					num45 = num46;
					num47 = num48;
					num49 = num50;
					num51 = num52;
					num53 = num54;
					obj2 = obj3;
					num55 = num56;
					num57 = num58;
					num59 = num60;
					obj4 = null;
					goto IL_025c;
				default:
				{
					BattleThreadHostState battleThreadHostState = state;
					int managedThreadId = Thread.CurrentThread.ManagedThreadId;
					int count = commands.Count;
					int count2 = results.Count;
					int num87 = 0;
					int num88 = 0;
					long num89 = submitted;
					long num90 = processed;
					long num91 = 0;
					long num92 = 0;
					long num93 = ((BattleSnapshotBuffer<BattleWorkerSnapshot>)(snapshots)).DroppedSnapshotCount;
					long num94 = ExprUtility.Multiply((-1691519837), (0));
					Exception ex3 = fault;
					if (ex3 == null)
					{
						ex4 = ex3;
						num30 = num94;
						num28 = num93;
						num26 = num92;
						num24 = num91;
						num22 = num90;
						num20 = num89;
						num18 = num88;
						num16 = num87;
						num14 = count2;
						num12 = count;
						num10 = managedThreadId;
						num8 = (int)battleThreadHostState;
						num = 3;
					}
					else
					{
						ex4 = ex3;
						num30 = num94;
						num28 = num93;
						num26 = num92;
						num24 = num91;
						num22 = num90;
						num20 = num89;
						num18 = num88;
						num16 = num87;
						num14 = count2;
						num12 = count;
						num10 = managedThreadId;
						num8 = (int)battleThreadHostState;
						num = 0;
					}
					break;
				}
				case 5:
				{
					int num61 = num62;
					int num63 = num64;
					int num65 = num66;
					int num67 = num68;
					int num69 = num70;
					int num71 = num72;
					long num73 = num74;
					long num75 = num76;
					long num77 = num78;
					long num79 = num80;
					long num81 = num82;
					long num83 = num84;
					object obj5 = obj6;
					BattleWorkerSessionState battleWorkerSessionState = sessionState;
					long num85 = sessionId;
					long num86 = lastDetachedSessionId;
					Exception ex2 = sessionFault;
					if (ex2 == null)
					{
						ex = ex2;
						num60 = num86;
						num58 = num85;
						num56 = (int)battleWorkerSessionState;
						obj3 = obj5;
						num54 = num83;
						num52 = num81;
						num50 = num79;
						num48 = num77;
						num46 = num75;
						num44 = num73;
						num42 = num71;
						num40 = num69;
						num38 = num67;
						num36 = num65;
						num34 = num63;
						num32 = num61;
						num = 4;
					}
					else
					{
						ex = ex2;
						num60 = num86;
						num58 = num85;
						num56 = (int)battleWorkerSessionState;
						obj3 = obj5;
						num54 = num83;
						num52 = num81;
						num50 = num79;
						num48 = num77;
						num46 = num75;
						num44 = num73;
						num42 = num71;
						num40 = num69;
						num38 = num67;
						num36 = num65;
						num34 = num63;
						num32 = num61;
						num = 6;
					}
					break;
				}
				case 6:
					num31 = num32;
					num33 = num34;
					num35 = num36;
					num37 = num38;
					num39 = num40;
					num41 = num42;
					num43 = num44;
					num45 = num46;
					num47 = num48;
					num49 = num50;
					num51 = num52;
					num53 = num54;
					obj2 = obj3;
					num55 = num56;
					num57 = num58;
					num59 = num60;
					obj4 = ex.Message;
					goto IL_025c;
				case 3:
					num7 = num8;
					num9 = num10;
					num11 = num12;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					num19 = num20;
					num21 = num22;
					num23 = num24;
					num25 = num26;
					num27 = num28;
					num29 = num30;
					obj = null;
					goto IL_01dd;
				case 2:
					{
						return new BattleThreadHostSnapshot((BattleThreadHostState)num2, workerThreadId, inputCount, outputCount, inputPeak, outputPeak, num3, num4, outputBackpressureCount, outputBackpressureTimeoutCount, droppedSnapshotCount, stopTimeoutCount, (string)faultMessage, (BattleWorkerSessionState)num5, activeSessionId, num6, (string)sessionFaultMessage, droppedStaleSessionCount);
					}
					IL_025c:
					sessionFaultMessage = obj4;
					num6 = num59;
					activeSessionId = num57;
					num5 = num55;
					faultMessage = obj2;
					stopTimeoutCount = num53;
					droppedSnapshotCount = num51;
					outputBackpressureTimeoutCount = num49;
					outputBackpressureCount = num47;
					num4 = num45;
					num3 = num43;
					outputPeak = num41;
					inputPeak = num39;
					outputCount = num37;
					inputCount = num35;
					workerThreadId = num33;
					num2 = num31;
					num = 2;
					break;
					IL_01dd:
					obj6 = obj;
					num84 = num29;
					num82 = num27;
					num80 = num25;
					num78 = num23;
					num76 = num21;
					num74 = num19;
					num72 = num17;
					num70 = num15;
					num68 = num13;
					num66 = num11;
					num64 = num9;
					num62 = num7;
					num = 5;
					break;
				}
			}
		}

		public void Dispose()
		{
						goto __obf_state_100_default;
			__obf_state_100_0:
				if (sessionId != 0L)
				{
					goto __obf_state_100_3;
				}
				goto IL_001e;
			__obf_state_100_3:
				detachAfterRun = (byte)(0) != 0;
				inRun = (byte)(0) != 0;
				((InlineBattleHost)(this)).DetachNow((sessionId));
				goto IL_001e;
			__obf_state_100_default:
				if (state != (BattleThreadHostState)6)
				{
					goto __obf_state_100_0;
				}
				return;
			__obf_state_100_1:
				{
					commands.Clear();
					results.Clear();
					InlineBattleHost.Park();
					state = (BattleThreadHostState)6;
					return;
				}
			IL_001e:
				goto __obf_state_100_1;


		}

		private bool DetachNow(long detaching)
		{
			int num;
			if (detaching != 0L)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_005d;
			IL_005d:
			num = 10;
			goto IL_000b;
			IL_000b:
			InlineBattleHost inlineBattleHost = default;
			InlineBattleHost inlineBattleHost2 = default;
			int num3 = default;
			Exception ex = default;
			Queue<BattleWorkerResult> queue3 = default;
			long num2 = default;
			Queue<BattleWorkerResult> queue = default;
			BattleWorkerResult item = default;
			while (true)
			{
				InlineBattleHost inlineBattleHost3;
				int num4;
				Queue<BattleWorkerResult> queue4;
				BattleWorkerResult battleWorkerResult;
				switch (num)
				{
				case 8:
					inlineBattleHost3 = inlineBattleHost;
					num4 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0305;
				case 4:
					inlineBattleHost2.sessionState = (BattleWorkerSessionState)num3;
					if (ex != null)
					{
						num = 2;
						continue;
					}
					goto IL_0065;
				case 0:
					inlineBattleHost3 = inlineBattleHost;
					num4 = 0;
					goto IL_0305;
				case 6:
					queue4 = queue3;
					battleWorkerResult = new BattleWorkerResult(0, (BattleWorkerResultKind)7, 0, ExprUtility.Multiply((-1691519837), (0)), 0, null, num2, (byte)(0) != 0, 0, ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0, ExprUtility.Multiply((-1691519837), (0)), 0, (ulong)(0), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, -1);
					goto IL_032e;
				case 3:
					queue4 = queue3;
					battleWorkerResult = new BattleWorkerResult(ExprUtility.Multiply((-1691519837), (0)), (BattleWorkerResultKind)ExprUtility.Add((2018297415), (-2018297411)), 0, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Xor((-2097817526), (-2097817525)), ex.ToString(), num2, (byte)(0) != 0, 0, 0, (byte)(0) != 0, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), (ulong)ExprUtility.Multiply((-1691519837), (0)), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, -1);
					goto IL_032e;
				case 10:
					return (byte)(0) != 0;
				case 1:
				{
					Queue<BattleWorkerResult> queue2 = results;
					if (ex != null)
					{
						queue3 = queue2;
						num = 3;
					}
					else
					{
						queue3 = queue2;
						num = 6;
					}
					continue;
				}
				case 5:
				{
					IBattleWorkerKernel battleWorkerKernel = sessionKernel;
					sessionKernel = null;
					num2 = sessionId;
					sessionId = 0;
					commands.Clear();
					ex = ((InlineBattleHost)(this)).CleanupInTurn((IBattleWorkerKernel)(battleWorkerKernel));
					lastDetachedSessionId = num2;
					if (ex != null)
					{
						inlineBattleHost = this;
						num = 8;
					}
					else
					{
						inlineBattleHost = this;
						num = 0;
					}
					continue;
				}
				case 2:
					sessionFault = ex;
					goto IL_0065;
				case 7:
					{
						queue.Enqueue(item);
						return ex == null;
					}
					IL_0305:
					num3 = num4;
					inlineBattleHost2 = inlineBattleHost3;
					num = 4;
					continue;
					IL_0065:
					num = 1;
					continue;
					IL_032e:
					item = battleWorkerResult;
					queue = queue4;
					num = 7;
					continue;
				}
				if (detaching == sessionId)
				{
					num = 5;
					continue;
				}
				break;
			}
			goto IL_005d;
		}

		private unsafe BattleWorkerStep Execute(IBattleWorkerKernel kernel, in BattleWorkerCommand command)
		{
			try
			{
				BattleWorkerStep result = default;
								goto __obf_state_101_default;
				__obf_state_101_default:
					result = ((IBattleWorkerKernel)(kernel)).Execute(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref command)));
					if (((BattleWorkerStep*)((nint)(&result)))->RequestStop)
					{
						goto __obf_state_101_1;
					}
					goto IL_0037;
				__obf_state_101_1:
					detachAfterRun = (byte)(1) != 0;
					goto IL_0037;
				__obf_state_101_0:
					{
						return result;
					}
				IL_0037:
					goto __obf_state_101_0;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					return ((InlineBattleHost)(this)).FaultStep((Exception)(ex2));
				}
				}
			}
		}

		private BattleWorkerStep FaultStep(Exception exception)
		{
			sessionFault = exception;
			fault = exception;
			state = (BattleThreadHostState)5;
			detachAfterRun = (byte)(1) != 0;
			return new BattleWorkerStep((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, new BattleWorkerResult(ExprUtility.Multiply((-1691519837), (0)), (BattleWorkerResultKind)(4), ExprUtility.Multiply((-1691519837), (0)), 0, 1, exception.ToString(), sessionId, (byte)(0) != 0, 0, 0, (byte)(0) != 0, 0, ExprUtility.Multiply((-1691519837), (0)), (ulong)(0), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, -1), default, (byte)(1) != 0);
		}

		private unsafe void Publish(in BattleWorkerStep step, long elapsedTicks = 0L)
		{
			int num = 3;
			BattleWorkerSnapshot battleWorkerSnapshot = default;
			BattleWorkerResult item = default;
			BattleWorkerResult battleWorkerResult3 = default;
			while (true)
			{
				BattleWorkerResult battleWorkerResult2;
				BattleWorkerResult battleWorkerResult;
				switch (num)
				{
				case 12:
					battleWorkerSnapshot = ((BattleWorkerSnapshot*)((nint)(&battleWorkerSnapshot)))->WithSessionId((sessionId));
					goto IL_00e1;
				case 5:
					battleWorkerResult2 = ((BattleWorkerStep*)((nint)Unsafe.AsPointer(ref step)))->ReliableResult;
					goto IL_01f1;
				case 0:
					if (sessionId != 0L)
					{
						num = 12;
						break;
					}
					goto IL_00e1;
				case 13:
					battleWorkerResult = ((BattleWorkerStep*)((nint)Unsafe.AsPointer(ref step)))->ReliableResult;
					if (((BattleWorkerResult*)((nint)(&battleWorkerResult)))->SessionId == 0L)
					{
						num = 6;
						break;
					}
					goto IL_00d6;
				case 7:
					item = battleWorkerResult3;
					if (((BattleWorkerResult*)((nint)(&item)))->ExecutionTimestampTicks == 0L && elapsedTicks != 0L)
					{
						num = 11;
						break;
					}
					goto IL_0049;
				case 8:
					((BattleSnapshotBuffer<BattleWorkerSnapshot>)(snapshots)).Publish(in *(BattleWorkerSnapshot*)((UIntPtr)(&battleWorkerSnapshot)));
					goto IL_0166;
				case 9:
					if (!((BattleWorkerStep*)((nint)Unsafe.AsPointer(ref step)))->HasReliableResult)
					{
						return;
					}
					num = 13;
					break;
				default:
					battleWorkerSnapshot = ((BattleWorkerStep*)((nint)Unsafe.AsPointer(ref step)))->Snapshot;
					if (((BattleWorkerSnapshot*)((nint)(&battleWorkerSnapshot)))->IsValid)
					{
						num = 4;
						break;
					}
					goto IL_00e1;
				case 6:
					if (sessionId != 0L)
					{
						num = 2;
						break;
					}
					goto IL_00d6;
				case 4:
					if (((BattleWorkerSnapshot*)((nint)(&battleWorkerSnapshot)))->SessionId != sessionId)
					{
						num = 0;
						break;
					}
					goto IL_00e1;
				case 11:
					item = ((BattleWorkerResult*)((nint)(&item)))->WithExecutionTimestamp((elapsedTicks));
					goto IL_0049;
				case 2:
					battleWorkerResult = ((BattleWorkerStep*)((nint)Unsafe.AsPointer(ref step)))->ReliableResult;
					battleWorkerResult2 = ((BattleWorkerResult*)((nint)(&battleWorkerResult)))->WithSessionId((sessionId));
					goto IL_01f1;
				case 10:
					if (((BattleWorkerSnapshot*)((nint)(&battleWorkerSnapshot)))->IsValid)
					{
						num = 8;
						break;
					}
					goto IL_0166;
				case 1:
					{
						results.Enqueue(item);
						return;
					}
					IL_00d6:
					num = 5;
					break;
					IL_00e1:
					num = 10;
					break;
					IL_0166:
					num = 9;
					break;
					IL_01f1:
					battleWorkerResult3 = battleWorkerResult2;
					num = 7;
					break;
					IL_0049:
					num = 1;
					break;
				}
			}
		}

		private void Install()
		{
			ThreadBoundary.Current = (IThreadBoundary)(logicBoundary);
			LogicThreadWait.Current = (ILogicThreadWait)(logicWait);
		}

		private static void Park()
		{
			ThreadBoundary.Current = (IThreadBoundary)(null);
			LogicThreadWait.Current = (ILogicThreadWait)(null);
		}

		private Exception CleanupInTurn(IBattleWorkerKernel kernel)
		{
			int num = 1;
			IBattleInlineWorkerKernel battleInlineWorkerKernel = default;
			while (true)
			{
				switch (num)
				{
				default:
					((InlineBattleHost)(this)).Install();
					battleInlineWorkerKernel = kernel as IBattleInlineWorkerKernel;
					if (battleInlineWorkerKernel != null)
					{
						goto IL_0042;
					}
					break;
				case 0:
					((IBattleInlineWorkerKernel)(battleInlineWorkerKernel)).EnterInlineTurn();
					break;
				}
				break;
				IL_0042:
				num = 0;
			}
			try
			{
				return 0 switch
				{
					_ => InlineBattleHost.Cleanup((IBattleWorkerKernel)(kernel)), 
				};
			}
			finally
			{
				if (battleInlineWorkerKernel != null)
				{
					num = 0;
					goto IL_007b;
				}
				goto IL_00a5;
				IL_00a5:
				num = 1;
				goto IL_007b;
				IL_007b:
				switch (num)
				{
				default:
					((IBattleInlineWorkerKernel)(battleInlineWorkerKernel)).LeaveInlineTurn();
					break;
				case 1:
					InlineBattleHost.Park();
					goto end_IL_0073;
				}
				goto IL_00a5;
				end_IL_0073:;
			}
		}

		private static Exception Cleanup(IBattleWorkerKernel kernel)
		{
			if (kernel == null)
			{
				return null;
			}
			Exception ex = null;
			try
			{
				switch (0)
				{
				default:
					((IBattleWorkerKernel)(kernel)).RequestStop();
					break;
				}
			}
			catch (Exception ex2)
			{
				ex = 0 switch
				{
					_ => ex2, 
				};
			}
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
				switch (0)
				{
				default:
				{
					Exception ex4 = ex3;
					if (ex == null)
					{
						ex = ex4;
					}
					break;
				}
				}
			}
			try
			{
				switch (0)
				{
				default:
					kernel.Dispose();
					break;
				}
			}
			catch (Exception ex5)
			{
				switch (0)
				{
				default:
				{
					Exception ex6 = ex5;
					if (ex == null)
					{
						ex = ex6;
					}
					break;
				}
				}
			}
			return ex;
		}

		unsafe bool IBattleThreadHost.TrySubmit(in BattleWorkerCommand command)
		{
			return ((InlineBattleHost)(this)).TrySubmit(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref command)));
		}
	}
}
