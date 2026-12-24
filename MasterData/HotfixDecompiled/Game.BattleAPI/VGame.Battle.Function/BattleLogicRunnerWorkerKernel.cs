namespace VGame.Battle.Function
{
	internal sealed class BattleLogicRunnerWorkerKernel : IBattleWorkerKernel, IDisposable, IBattleAutonomousWorkerKernel, IBattleDebugDrainableKernel, IBattleInlineWorkerKernel
	{
		private enum OpeningPhase
		{
			PreBattle,
			StartPending,
			Prepared,
			Started
		}

		private readonly BattlePlayerComponent player;

		private readonly BattleExecutionContext executionContext;

		private readonly BattleWorkerBoundary boundary;

		private readonly BattleFrameMode mode;

		private readonly BattleRecordComponent replay;

		private readonly PvpSyncHashSchedule hashSchedule;

		private readonly List<BattleInputCommand> pendingInput;

		private BattleWorkerRuntimeContext workerContext;

		private volatile bool stopRequested;

		private long autonomousSequence;

		private OpeningPhase opening;

		private bool externalPaused;

		private Action<Evt_PointEvent> pskillPointHandler;

		private bool pvpEndCaptured;

		private bool pvpEndEmitted;

		private int pvpEndWin;

		private int pvpEndRound;

		private bool ReplayEnded
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((BattlePlayerComponent)(player)).HasEndHash;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((mode != (BattleFrameMode)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
				}
			}
		}

		public BattleLogicRunnerWorkerKernel(BattlePlayerComponent player, BattleFrameMode mode)
		{
			int num = 5;
			BattleLogicRunnerWorkerKernel battleLogicRunnerWorkerKernel2 = default;
			BattleExecutionContext battleExecutionContext2 = default;
			BattleLogicRunnerWorkerKernel battleLogicRunnerWorkerKernel = default;
			BattlePlayerComponent battlePlayerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					throw new InvalidOperationException("Battle worker requires an execution context.");
				case 4:
					replay = ((Entity)(((Entity)(player)).DomainScene())).GetComponent<BattleRecordComponent>();
					return;
				case 2:
					throw new System.ArgumentNullException("player");
				case 0:
					battleLogicRunnerWorkerKernel2.executionContext = battleExecutionContext2;
					boundary = BattleWorkerBoundary.Of((BattleExecutionContext)(executionContext));
					this.mode = mode;
					if (mode == (BattleFrameMode)(1))
					{
						num = 4;
						continue;
					}
					return;
				case 3:
				{
					battleLogicRunnerWorkerKernel.player = battlePlayerComponent;
					BattleExecutionContext battleExecutionContext = ((BattlePlayerComponent)(player)).Context;
					if (battleExecutionContext == null)
					{
						battleExecutionContext2 = battleExecutionContext;
						battleLogicRunnerWorkerKernel2 = this;
						num = 1;
					}
					else
					{
						battleExecutionContext2 = battleExecutionContext;
						battleLogicRunnerWorkerKernel2 = this;
						num = 0;
					}
					continue;
				}
				}
				hashSchedule = new PvpSyncHashSchedule();
				pendingInput = new List<BattleInputCommand>();
				base..ctor();
				if (player == null)
				{
					battlePlayerComponent = player;
					battleLogicRunnerWorkerKernel = this;
					num = 2;
				}
				else
				{
					battlePlayerComponent = player;
					battleLogicRunnerWorkerKernel = this;
					num = 3;
				}
			}
		}

		public void Initialize(BattleWorkerRuntimeContext context)
		{
			workerContext = context;
			stopRequested = (byte)(0) != 0;
			opening = (OpeningPhase)(0);
			((BattleExecutionContext)(executionContext)).EnsureRunning();
			((BattleThreadGuard)(((BattleExecutionContext)(executionContext)).ThreadGuard)).BindLogicThread();
			LogicThreadWait.Current = (ILogicThreadWait)(((BattleExecutionContext)(executionContext)).Timer);
			ThreadBoundary.Current = (IThreadBoundary)(boundary);
			((BattleEventBus)(((BattleExecutionContext)(executionContext)).Events)).Subscribe((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(OnPointEvent)), (-2147483648), (((byte)(0))) != 0);
			((BattleEventBus)(((BattleExecutionContext)(executionContext)).Events)).Subscribe((Action<Evt_RealBattleStart>)(new Action<Evt_RealBattleStart>(OnRealBattleStart)), (-2147483648), (((byte)(0))) != 0);
			((BattleLogicRunnerWorkerKernel)(this)).BindPassiveSkillEventBus();
		}

		public unsafe BattleWorkerStep Execute(in BattleWorkerCommand command)
		{
			int num = 27;
			int num3 = default;
			BattleInputCommand[] array3 = default;
			BattleWorldChannel battleWorldChannel2 = default;
			BattleInputCommand[] array2 = default;
			while (true)
			{
				BattleInputCommand[] array;
				BattleInputFrame battleInputFrame;
				switch (num)
				{
				case 8:
					num = 24;
					break;
				case 0:
					return ((BattleLogicRunnerWorkerKernel)(this)).ExecuteTriggerAI((((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Sequence), (((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->FrameIndex), (((((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Kind == (BattleWorkerCommandKind)7) ? ((byte)1) : ((byte)0))) != 0);
				case 29:
					num = ((num3 >= array3.Length) ? 15 : 21);
					break;
				case 30:
					return ((BattleLogicRunnerWorkerKernel)(this)).ExecutePausedPendingInput();
				case 2:
					return new BattleWorkerStep((byte)(0) != 0, default, default, (byte)(1) != 0);
				case 23:
					num = ((((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Kind == (BattleWorkerCommandKind)9) ? 5 : 1);
					break;
				default:
					if (!stopRequested)
					{
						num = 6;
						break;
					}
					goto IL_03be;
				case 21:
					pendingInput.Add(array3[num3]);
					num3 += 1;
					goto IL_015e;
				case 18:
				{
					BattleWorldChannel battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(executionContext));
					if (battleWorldChannel == null)
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 8;
					}
					else
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 19;
					}
					break;
				}
				case 22:
					if (((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Kind == (BattleWorkerCommandKind)7)
					{
						goto IL_041e;
					}
					num = 9;
					break;
				case 11:
					num = ((((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Kind == (BattleWorkerCommandKind)(4)) ? 12 : 26);
					break;
				case 5:
					((BattleLogicRunnerWorkerKernel)(this)).DrainExternalLogic();
					((BattleLogicRunnerWorkerKernel)(this)).PrepareOpening();
					opening = (OpeningPhase)3;
					return new BattleWorkerStep(reliableResult: new BattleWorkerResult(((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Sequence, (BattleWorkerResultKind)8, ((BattlePlayerComponent)(player)).FrameIndex, 0, 0, null, ((BattleWorkerRuntimeContext)(workerContext)).SessionId, (byte)(0) != 0, ExprUtility.Multiply((-1691519837), (0)), 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, ExprUtility.Multiply((-1691519837), (0)), 0, (ulong)(0), (byte)(0) != 0, -1), hasReliableResult: (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, snapshot: ((BattleLogicRunnerWorkerKernel)(this)).BuildSnapshot((((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Sequence)), requestStop: (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
				case 7:
					return new BattleWorkerStep((byte)(0) != 0, default, default, (byte)(0) != 0);
				case 26:
					if (((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Kind != (BattleWorkerCommandKind)6)
					{
						num = 22;
						break;
					}
					goto IL_041e;
				case 15:
					num = (((BattleLogicRunnerWorkerKernel)(this)).IsFrozen() ? 30 : 20);
					break;
				case 4:
					if (!((BattleLogicRunnerWorkerKernel)(this)).IsFrozen())
					{
						num = 25;
						break;
					}
					goto IL_01c8;
				case 10:
					array3 = array2;
					num3 = 0;
					goto IL_015e;
				case 3:
					return new BattleWorkerStep((byte)(0) != 0, default, ((BattleLogicRunnerWorkerKernel)(this)).BuildSnapshot((((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Sequence)), (byte)(0) != 0);
				case 14:
					((BattleLogicRunnerWorkerKernel)(this)).DrainExternalLogic();
					if (opening == OpeningPhase.PreBattle && !EngineRuntime.Pause)
					{
						num = 4;
						break;
					}
					goto IL_01c8;
				case 17:
					return ((BattleLogicRunnerWorkerKernel)(this)).Complete((((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Sequence));
				case 19:
					((BattleWorldChannel)(battleWorldChannel2)).RetryHandOff();
					goto case 8;
				case 13:
					array = Array.Empty<BattleInputCommand>();
					goto IL_0674;
				case 6:
					if (!((BattleWorkerCancellation)(((BattleWorkerRuntimeContext)(workerContext)).Cancellation)).IsCancellationRequested)
					{
						num = 18;
						break;
					}
					goto IL_03be;
				case 12:
					battleInputFrame = ((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->InputFrame;
					array = ((BattleInputFrame*)((nint)(&battleInputFrame)))->Commands;
					if (array == null)
					{
						array2 = array;
						num = 13;
						break;
					}
					goto IL_0674;
				case 24:
					if (((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Kind != (BattleWorkerCommandKind)2)
					{
						num = 28;
						break;
					}
					goto IL_0355;
				case 20:
					return default;
				case 28:
					if (((BattleLogicRunnerWorkerKernel)(this)).ReplayEnded)
					{
						goto IL_0355;
					}
					num = 11;
					break;
				case 9:
					num = ((((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Kind != (BattleWorkerCommandKind)8) ? 23 : 14);
					break;
				case 1:
					num = ((((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Kind != (BattleWorkerCommandKind)(1)) ? 7 : 16);
					break;
				case 25:
					((BattlePlayerComponent)(player)).ExecuteMeasuredTick((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->ExternalTimeScaleRaw), (((byte)(1))) != 0);
					((BattleLogicRunnerWorkerKernel)(this)).PrepareOpeningIfLeading();
					goto IL_01c8;
				case 16:
					{
						long num2 = ((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->Sequence;
						battleInputFrame = ((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->InputFrame;
						return ((BattleLogicRunnerWorkerKernel)(this)).ExecuteFrame((num2), in *(BattleInputFrame*)((UIntPtr)(&battleInputFrame)), ((((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->AdvanceFrame ? ((byte)1) : ((byte)0))) != 0, (((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->ExternalTimeScaleRaw), ((((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->CountRoundTick ? ((byte)1) : ((byte)0))) != 0);
					}
					IL_041e:
					num = 0;
					break;
					IL_0355:
					num = 17;
					break;
					IL_0674:
					array2 = array;
					num = 10;
					break;
					IL_015e:
					num = 29;
					break;
					IL_01c8:
					num = 3;
					break;
					IL_03be:
					num = 2;
					break;
				}
			}
		}

		private void PrepareOpeningIfLeading()
		{
						goto __obf_state_45_default;
			__obf_state_45_0:
				if (((BattleWorldChannel)(BattleWorldChannel.Find((BattleExecutionContext)(executionContext)))).DelayTicks > 0)
				{
					goto __obf_state_45_2;
				}
				return;
			__obf_state_45_default:
				if (opening == (OpeningPhase)(1))
				{
					goto __obf_state_45_0;
				}
				return;
			__obf_state_45_2:
				((BattleLogicRunnerWorkerKernel)(this)).PrepareOpening();
				return;


		}

		private void PrepareOpening()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (opening == (OpeningPhase)3)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (opening != (OpeningPhase)2)
					{
						num = 1;
						break;
					}
					return;
				case 2:
				{
					BattleExecutionContext.ExecutionScope executionScope = ((BattleExecutionContext)(executionContext)).EnterLogicScope((string)("BattleWorkerKernel.StartBattle"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					try
					{
						switch (0)
						{
						default:
							((BattleSessionHost)(BattleSessionHost.Instance)).PerformRealStartBattle((Scene)(((Entity)(player)).DomainScene()));
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)executionScope/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					}
					opening = (OpeningPhase)2;
					return;
				}
				}
			}
		}

		public unsafe BattleWorkerStep ExecuteScheduledTick(long externalTimeScaleRaw, bool externalPaused)
		{
			int num = 24;
			int num2 = default;
			LocalBattleWorkerState localBattleWorkerState = default;
			LocalBattleComponent localBattleComponent = default;
			int frameIndex = default;
			Scene scene = default;
			long num4 = default;
			BattleInputCommand[] array = default;
			BattleWorkerStep result = default;
			object obj4 = default;
			BattleWorldChannel battleWorldChannel2 = default;
			int num3 = default;
			object obj2 = default;
			while (true)
			{
				int num5;
				object obj3;
				object obj;
				switch (num)
				{
				case 12:
					if (num2 >= pendingInput.Count)
					{
						goto IL_02ec;
					}
					num = 19;
					break;
				case 1:
					num5 = (((LocalBattleWorkerState)(localBattleWorkerState)).ResetAfterCloseAiRequested ? 1 : 0);
					goto IL_05ab;
				case 18:
					num = 6;
					break;
				case 2:
					return new BattleWorkerStep((byte)(0) != 0, default, default, (byte)(1) != 0);
				case 4:
					if (((LocalBattleWorkerState)(localBattleWorkerState)).CatchUpEndPending)
					{
						goto IL_00b7;
					}
					goto IL_0127;
				case 21:
					obj3 = null;
					goto IL_058f;
				case 29:
					if (((LocalBattleComponent)(localBattleComponent)).Simulating)
					{
						num = 14;
						break;
					}
					goto IL_02ca;
				case 9:
					frameIndex = ((BattlePlayerComponent)(player)).FrameIndex + (1);
					num = ((pendingInput.Count != 0) ? 25 : 15);
					break;
				case 0:
					if (opening == OpeningPhase.PreBattle)
					{
						num = 7;
						break;
					}
					goto IL_03ee;
				case 7:
					((BattleLogicRunnerWorkerKernel)(this)).DrainExternalLogic();
					((BattlePlayerComponent)(player)).ExecuteMeasuredTick((((byte)(0))) != 0, (externalTimeScaleRaw), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((BattleLogicRunnerWorkerKernel)(this)).ApplyPendingPreBattleInput();
					((BattleLogicRunnerWorkerKernel)(this)).PrepareOpeningIfLeading();
					goto IL_03ee;
				case 22:
					num5 = 0;
					goto IL_05ab;
				case 6:
				{
					this.externalPaused = externalPaused;
					Scene scene2 = ((Entity)(player)).DomainScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 21;
					}
					else
					{
						scene = scene2;
						num = 13;
					}
					break;
				}
				case 11:
					num4 = (autonomousSequence += 1);
					num = ((opening == (OpeningPhase)3) ? 9 : 0);
					break;
				case 15:
					array = Array.Empty<BattleInputCommand>();
					goto IL_02ec;
				case 27:
					return ((BattleLogicRunnerWorkerKernel)(this)).ExecuteCatchUp((LocalBattleComponent)(localBattleComponent), (externalTimeScaleRaw));
				case 25:
					array = new BattleInputCommand[pendingInput.Count];
					num2 = 0;
					goto IL_02d2;
				case 17:
				{
					pendingInput.Clear();
					BattleInputFrame battleInputFrame = new BattleInputFrame(num4, frameIndex, array);
					result = ((BattleLogicRunnerWorkerKernel)(this)).ExecuteFrame((num4), in *(BattleInputFrame*)((UIntPtr)(&battleInputFrame)), (((byte)(1))) != 0, (externalTimeScaleRaw), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (((BattleWorkerStep*)((nint)(&result)))->RequestStop)
					{
						return result;
					}
					num = 26;
					break;
				}
				case 5:
					localBattleWorkerState = (LocalBattleWorkerState)obj4;
					if (((BattleLogicRunnerWorkerKernel)(this)).IsFrozen())
					{
						goto IL_00b7;
					}
					if (localBattleWorkerState != null)
					{
						num = 4;
						break;
					}
					goto IL_0127;
				case 16:
					((BattleWorldChannel)(battleWorldChannel2)).RetryHandOff();
					goto case 18;
				case 23:
					return ((BattleLogicRunnerWorkerKernel)(this)).ExecutePausedPendingInput();
				case 13:
					obj3 = ((Entity)(scene)).GetComponent<LocalBattleComponent>();
					goto IL_058f;
				case 28:
				{
					BattleWorldChannel battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(executionContext));
					if (battleWorldChannel == null)
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 18;
					}
					else
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 16;
					}
					break;
				}
				case 8:
				{
					bool requestStop = (byte)num3 != 0;
					return new BattleWorkerStep((byte)(0) != 0, default, ((BattleLogicRunnerWorkerKernel)(this)).BuildSnapshot((num4)), requestStop);
				}
				case 20:
					localBattleComponent = (LocalBattleComponent)obj2;
					if (mode == BattleFrameMode.LivePve && localBattleComponent != null)
					{
						num = 29;
						break;
					}
					goto IL_02ca;
				case 10:
					if (!((BattleWorkerCancellation)(((BattleWorkerRuntimeContext)(workerContext)).Cancellation)).IsCancellationRequested)
					{
						num = 28;
						break;
					}
					goto IL_0402;
				case 14:
					if (opening == (OpeningPhase)3)
					{
						num = 27;
						break;
					}
					goto IL_02ca;
				case 3:
					obj = ((LocalBattleComponent)(localBattleComponent)).WorkerState;
					goto IL_059d;
				default:
					if (!stopRequested)
					{
						num = 10;
						break;
					}
					goto IL_0402;
				case 19:
				{
					BattleInputCommand battleInputCommand = pendingInput[num2];
					array[num2] = new BattleInputCommand(((BattleInputCommand*)((nint)(&battleInputCommand)))->Sequence, frameIndex, num2, ((BattleInputCommand*)((nint)(&battleInputCommand)))->VKey, ((BattleInputCommand*)((nint)(&battleInputCommand)))->PlayerId, ((BattleInputCommand*)((nint)(&battleInputCommand)))->ClientFrameId, ((BattleInputCommand*)((nint)(&battleInputCommand)))->Arguments);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02d2;
				}
				case 26:
					{
						return new BattleWorkerStep((byte)(0) != 0, default, ((BattleWorkerStep*)((nint)(&result)))->Snapshot, (byte)(0) != 0);
					}
					IL_03ee:
					num = ((localBattleWorkerState == null) ? 22 : 1);
					break;
					IL_0127:
					num = 11;
					break;
					IL_0402:
					num = 2;
					break;
					IL_05ab:
					num3 = num5;
					num = 8;
					break;
					IL_02ca:
					if (localBattleComponent != null)
					{
						num = 3;
						break;
					}
					obj = null;
					goto IL_059d;
					IL_059d:
					obj4 = obj;
					num = 5;
					break;
					IL_02d2:
					num = 12;
					break;
					IL_02ec:
					num = 17;
					break;
					IL_058f:
					obj2 = obj3;
					num = 20;
					break;
					IL_00b7:
					num = 23;
					break;
				}
			}
		}

		private unsafe BattleWorkerStep ExecuteCatchUp(LocalBattleComponent localBattle, long externalTimeScaleRaw)
		{
			int num = 1;
			PVPFrameBuffer pVPFrameBuffer = default;
			int num2 = default;
			BattleExecutionContext.ExecutionScope executionScope4 = default;
			BattleExecutionContext.ExecutionScope executionScope2 = default;
			SyncFrame syncFrame = default;
			while (true)
			{
				BattleExecutionContext.ExecutionScope executionScope3;
				switch (num)
				{
				default:
					pVPFrameBuffer = ((BattlePlayerComponent)(player)).FrameBuffer;
					num2 = BattleFrameDriver.CatchUpAvailable((BattlePlayerComponent)(player));
					if (num2 == 0)
					{
						num = 2;
						continue;
					}
					num = 3;
					break;
				case 2:
					if (!((BattleExecutionContext)(executionContext)).TryEnterLogicScope((string)("BattleWorkerKernel.CatchUpEnd"), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope4)), (((byte)(1))) != 0))
					{
						num = 0;
						continue;
					}
					executionScope3 = executionScope4;
					goto IL_009e;
				case 0:
					executionScope3 = default;
					goto IL_009e;
				case 3:
					{
						BattleExecutionContext.ExecutionScope executionScope = executionScope2;
						try
						{
							switch (0)
							{
							default:
								((BattleRecordFrameSource)(((LocalBattleComponent)(localBattle)).CatchUpInputs)).ApplyPausedInputs((BattlePlayerComponent)(player));
								((PVPFrameBuffer)(pVPFrameBuffer)).TryTake((((BattlePlayerComponent)(player)).FrameIndex), out *(SyncFrame*)((UIntPtr)(&syncFrame)));
								BattleLockstepExecutor.Apply((BattlePlayerComponent)(player), (SyncFrame)(syncFrame));
								((LocalBattleComponent)(localBattle)).FinishCatchUpOnWorker();
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)executionScope/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 2;
						break;
					}
					IL_009e:
					executionScope2 = executionScope3;
					num = 3;
					continue;
				}
				break;
			}
			BattleWorkerStep result = default;
			long num4 = default;
			BattleExecutionContext.ExecutionScope executionScope8 = default;
			BattleExecutionContext.ExecutionScope executionScope6 = default;
			int num3 = default;
			SyncFrame syncFrame2 = default;
			while (true)
			{
				BattleExecutionContext.ExecutionScope executionScope7;
				switch (num)
				{
				case 1:
					executionScope7 = default;
					goto IL_024e;
				case 3:
					result = default;
					num4 = Stopwatch.GetTimestamp();
					localBattle.CatchUpRounds += ExprUtility.Xor((-2097817526), (-2097817525));
					if (((BattleExecutionContext)(executionContext)).TryEnterLogicScope((string)("BattleWorkerKernel.CatchUp"), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope8)), (((byte)(1))) != 0))
					{
						executionScope7 = executionScope8;
						goto IL_024e;
					}
					num = 1;
					break;
				default:
					return new BattleWorkerStep((byte)(0) != 0, default, ((BattleLogicRunnerWorkerKernel)(this)).BuildSnapshot((autonomousSequence += 1)), (byte)(0) != 0);
				case 0:
					{
						BattleExecutionContext.ExecutionScope executionScope5 = executionScope6;
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 4:
									if (num3 < num2)
									{
										num = 5;
										break;
									}
									goto end_IL_0267;
								default:
									num3 = 0;
									goto IL_0292;
								case 5:
									if (!((LocalBattleComponent)(localBattle)).Simulating)
									{
										goto end_IL_0267;
									}
									num = 1;
									break;
								case 2:
									num3 = ExprUtility.Add((num3), (1));
									goto IL_0292;
								case 1:
									((BattleRecordFrameSource)(((LocalBattleComponent)(localBattle)).CatchUpInputs)).ApplyPausedInputs((BattlePlayerComponent)(player));
									((PVPFrameBuffer)(pVPFrameBuffer)).TryTake((((BattlePlayerComponent)(player)).FrameIndex), out *(SyncFrame*)((UIntPtr)(&syncFrame2)));
									result = ((BattleLogicRunnerWorkerKernel)(this)).ExecuteFrame((autonomousSequence += ExprUtility.Xor((-2097817526), (-2097817525))), (SyncFrame)(syncFrame2), (((byte)(1))) != 0, (externalTimeScaleRaw), (((byte)(1))) != 0);
									num = ((!((BattleWorkerStep*)((nint)(&result)))->RequestStop) ? 2 : 3);
									break;
								case 3:
									{
										return result;
									}
									IL_0292:
									num = 4;
									break;
								}
								continue;
								end_IL_0267:
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)executionScope5/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						default:
							localBattle.CatchUpLogicStamp = ExprUtility.Add((localBattle.CatchUpLogicStamp), (ExprUtility.Subtract((Stopwatch.GetTimestamp()), (num4))));
							return new BattleWorkerStep((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, default, ((BattleWorkerStep*)((nint)(&result)))->Snapshot, (byte)(0) != 0);
						}
					}
					IL_024e:
					executionScope6 = executionScope7;
					num = 0;
					break;
				}
			}
		}

		private unsafe BattleWorkerStep ExecuteTriggerAI(long sequence, int ticket, bool onlyInBattle)
		{
			int num = 8;
			object obj3 = default;
			object obj4 = default;
			Scene scene2 = default;
			Scene scene = default;
			LocalBattleWorkerState localBattleWorkerState = default;
			object obj8 = default;
			object obj = default;
			BattleExecutionContext.ExecutionScope executionScope3 = default;
			BattleExecutionContext.ExecutionScope executionScope2 = default;
			int num2 = default;
			while (true)
			{
				object obj5;
				object obj6;
				object obj7;
				switch (num)
				{
				case 7:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						num = 3;
					}
					else
					{
						obj4 = obj2;
						num = 0;
					}
					break;
				}
				default:
				{
					Scene scene4 = ((Entity)(player)).DomainScene();
					if (scene4 == null)
					{
						scene2 = scene4;
						num = 1;
					}
					else
					{
						scene2 = scene4;
						num = 5;
					}
					break;
				}
				case 6:
					obj5 = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
					goto IL_0136;
				case 2:
					obj5 = null;
					goto IL_0136;
				case 9:
				{
					localBattleWorkerState = (LocalBattleWorkerState)obj8;
					Scene scene3 = ((Entity)(player)).DomainScene();
					if (scene3 == null)
					{
						scene = scene3;
						num = 2;
					}
					else
					{
						scene = scene3;
						num = 6;
					}
					break;
				}
				case 1:
					obj6 = null;
					goto IL_00e2;
				case 3:
					obj7 = null;
					goto IL_010c;
				case 0:
					obj7 = ((LocalBattleComponent)(obj4)).WorkerState;
					goto IL_010c;
				case 5:
					obj6 = ((Entity)(scene2)).GetComponent<LocalBattleComponent>();
					goto IL_00e2;
				case 4:
					{
						BattleScriptComponent battleScriptComponent = (BattleScriptComponent)obj;
						try
						{
							num = 3;
							while (true)
							{
								BattleExecutionContext.ExecutionScope executionScope4;
								switch (num)
								{
								case 0:
									if (((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
									{
										goto IL_01b3;
									}
									break;
								default:
									((BattleLogicRunnerWorkerKernel)(this)).DrainExternalLogic();
									if (battleScriptComponent != null)
									{
										if (onlyInBattle)
										{
											num = 0;
											continue;
										}
										goto IL_01b3;
									}
									break;
								case 1:
									executionScope4 = default;
									goto IL_01f8;
								case 4:
									if (!((BattleExecutionContext)(executionContext)).TryEnterLogicScope((string)("BattleWorkerKernel.TriggerAI"), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope3)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
									{
										num = 1;
										continue;
									}
									executionScope4 = executionScope3;
									goto IL_01f8;
								case 2:
									{
										BattleExecutionContext.ExecutionScope executionScope = executionScope2;
										try
										{
											switch (0)
											{
											default:
												((BattleLogicRunnerWorkerKernel)(this)).BindPassiveSkillEventBus();
												((BattleScriptComponent)(battleScriptComponent)).TriggerAIInLogicDomain();
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)executionScope/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									IL_01b3:
									num = 4;
									continue;
									IL_01f8:
									executionScope2 = executionScope4;
									num = 2;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (localBattleWorkerState != null)
							{
								switch (0)
								{
								default:
									((LocalBattleWorkerState)(localBattleWorkerState)).CompleteTriggerAI((ticket));
									break;
								}
							}
						}
						num = ((localBattleWorkerState == null) ? 1 : 0);
						while (true)
						{
							int num3;
							switch (num)
							{
							default:
								num3 = (((LocalBattleWorkerState)(localBattleWorkerState)).ResetAfterCloseAiRequested ? 1 : 0);
								break;
							case 1:
								num3 = 0;
								break;
							case 2:
							{
								bool requestStop = (byte)num2 != 0;
								return new BattleWorkerStep((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, default, ((BattleLogicRunnerWorkerKernel)(this)).BuildSnapshot((sequence)), requestStop);
							}
							}
							num2 = num3;
							num = 2;
						}
					}
					IL_0136:
					obj = obj5;
					num = 4;
					break;
					IL_010c:
					obj8 = obj7;
					num = 9;
					break;
					IL_00e2:
					obj3 = obj6;
					num = 7;
					break;
				}
			}
		}

		private unsafe BattleWorkerStep ExecuteFrame(long sequence, in BattleInputFrame inputFrame, bool advanceFrame, long externalTimeScaleRaw, bool countRoundTick = true)
		{
			int num = 3;
			int num2 = default;
			object obj = default;
			while (true)
			{
				int num3;
				object obj2;
				switch (num)
				{
				case 5:
					num3 = (((nuint)((BattleInputFrame*)((nint)Unsafe.AsPointer(ref inputFrame)))->Commands.LongLength > (nuint)(0)) ? 1 : 0);
					goto IL_0095;
				case 0:
					num3 = 0;
					goto IL_0095;
				case 2:
					if (num2 == 0)
					{
						obj2 = null;
						goto IL_00a1;
					}
					num = 4;
					break;
				default:
					num = ((((BattleInputFrame*)((nint)Unsafe.AsPointer(ref inputFrame)))->Commands == null) ? 0 : 5);
					break;
				case 4:
					obj2 = BattleLogicRunnerWorkerKernel.RestoreFrame(in *(BattleInputFrame*)((UIntPtr)Unsafe.AsPointer(ref inputFrame)));
					goto IL_00a1;
				case 1:
					{
						SyncFrame syncFrame = (SyncFrame)obj;
						return ((BattleLogicRunnerWorkerKernel)(this)).ExecuteFrame((sequence), (SyncFrame)(syncFrame), ((advanceFrame ? ((byte)1) : ((byte)0))) != 0, (externalTimeScaleRaw), ((countRoundTick ? ((byte)1) : ((byte)0))) != 0);
					}
					IL_0095:
					num2 = num3;
					num = 2;
					break;
					IL_00a1:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		private BattleWorkerStep Complete(long sequence)
		{
			return new BattleWorkerStep(reliableResult: new BattleWorkerResult(sequence, (BattleWorkerResultKind)3, ((BattlePlayerComponent)(player)).FrameIndex, 0, 0, null, 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, ExprUtility.Multiply((-1691519837), (0)), 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, ExprUtility.Multiply((-1691519837), (0)), 0, (ulong)ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0, -1), hasReliableResult: (byte)(1) != 0, snapshot: ((BattleLogicRunnerWorkerKernel)(this)).BuildSnapshot((sequence)), requestStop: (byte)(1) != 0);
		}

		private unsafe BattleWorkerStep ExecuteFrame(long sequence, SyncFrame frame, bool advanceFrame, long externalTimeScaleRaw, bool countRoundTick = true)
		{
			object obj = frame?.cmdList;
			int num = 11;
			int num2 = default;
			BattleExecutionContext battleExecutionContext3 = default;
			BattleExecutionContext battleExecutionContext2 = default;
			BattleRecordComponent battleRecordComponent4 = default;
			BattleExecutionContext.ExecutionScope executionScope4 = default;
			BattleExecutionContext.ExecutionScope executionScope2 = default;
			int num3 = default;
			BattleRecordComponent battleRecordComponent = default;
			ref BattleWorkerResult reference3 = default;
			long num7 = default;
			int num9 = default;
			int num11 = default;
			long num13 = default;
			int num15 = default;
			object obj5 = default;
			long num17 = default;
			int num19 = default;
			int num21 = default;
			int num23 = default;
			int num25 = default;
			int num27 = default;
			int num29 = default;
			long num31 = default;
			bool flag3 = default;
			bool flag4 = default;
			int num32 = default;
			long num33 = default;
			int num34 = default;
			int num35 = default;
			int num36 = default;
			int num37 = default;
			int num38 = default;
			int num39 = default;
			long num40 = default;
			object obj6 = default;
			int num41 = default;
			long num42 = default;
			int num43 = default;
			int num44 = default;
			long num45 = default;
			ref BattleWorkerResult reference4 = default;
			object obj13 = default;
			Scene scene2 = default;
			LocalBattleWorkerState localBattleWorkerState = default;
			object obj11 = default;
			ref BattleWorkerResult reference6 = default;
			long num47 = default;
			int num49 = default;
			int num51 = default;
			long num53 = default;
			int num55 = default;
			object obj9 = default;
			long num57 = default;
			int num59 = default;
			int num61 = default;
			int num63 = default;
			int num65 = default;
			int num67 = default;
			int num69 = default;
			object obj2 = default;
			bool flag2 = default;
			int num4 = default;
			int num5 = default;
			bool requestStop = default;
			int num72 = default;
			BattleWorkerResult reliableResult = default;
			ref BattleWorkerResult reference = default;
			long sequence2 = default;
			int kind = default;
			int frameIndex = default;
			long executionTimestampTicks = default;
			int errorCode = default;
			object errorMessage = default;
			long sessionId = default;
			int hasSyncHash = default;
			int syncHashLow = default;
			int syncHashHigh = default;
			int hasPvpEnd = default;
			int pvpWinGroup = default;
			int pvpRoundTick = default;
			long pvpResultDigest = default;
			int markSyncHashFrame = default;
			int pvpEndFrame = default;
			while (true)
			{
				BattleExecutionContext battleExecutionContext;
				BattleExecutionContext.ExecutionScope executionScope3;
				switch (num)
				{
				case 0:
					((BattlePlayerComponent)(player)).RecordInputFrame((SyncFrame)(frame), (((BattlePlayerComponent)(player)).FrameIndex));
					goto IL_008a;
				case 9:
					if (mode == BattleFrameMode.LivePve && frame != null)
					{
						num = 2;
						break;
					}
					goto IL_008a;
				case 2:
					if (!((LocalBattleComponent)(((Entity)(((Entity)(player)).DomainScene())).GetComponent<LocalBattleComponent>())).Simulating)
					{
						num = 0;
						break;
					}
					goto IL_008a;
				default:
					if (obj != null)
					{
						num = 10;
						break;
					}
					goto IL_00be;
				case 6:
					battleExecutionContext = executionContext;
					num2 = ((BattlePlayerComponent)(player)).FrameIndex;
					if (num2 > 0)
					{
						battleExecutionContext3 = battleExecutionContext;
						num = 7;
						break;
					}
					goto IL_01ea;
				case 5:
					battleExecutionContext = battleExecutionContext2;
					((BattleRecordFrameSource)(battleRecordComponent4.FrameSource)).ApplyPausedInputs((BattlePlayerComponent)(player));
					goto IL_01ea;
				case 10:
					if (frame.cmdList.Count == 0)
					{
						goto IL_00be;
					}
					goto IL_00c3;
				case 7:
				{
					BattleExecutionContext battleExecutionContext4 = battleExecutionContext3;
					BattleRecordComponent battleRecordComponent3 = replay;
					if (battleRecordComponent3 == null)
					{
						battleRecordComponent4 = battleRecordComponent3;
						battleExecutionContext2 = battleExecutionContext4;
						num = 8;
					}
					else
					{
						battleRecordComponent4 = battleRecordComponent3;
						battleExecutionContext2 = battleExecutionContext4;
						num = 5;
					}
					break;
				}
				case 4:
					if (!((BattleExecutionContext)(battleExecutionContext3)).TryEnterLogicScope((string)("BattleWorkerKernel.Execute"), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope4)), (((byte)(1))) != 0))
					{
						num = 3;
						break;
					}
					executionScope3 = executionScope4;
					goto IL_01f8;
				case 8:
					battleExecutionContext = battleExecutionContext2;
					goto IL_01ea;
				case 3:
					executionScope3 = default;
					goto IL_01f8;
				case 1:
					{
						BattleExecutionContext.ExecutionScope executionScope = executionScope2;
						try
						{
							num = 6;
							while (true)
							{
								bool flag;
								switch (num)
								{
								case 14:
									((BattlePlayerComponent)(player)).EnterFrame();
									goto IL_0336;
								case 0:
									if (((BattleWorkerBoundary)(boundary)).HasExternalLogicRequests)
									{
										num = 8;
										continue;
									}
									goto IL_0280;
								case 1:
									if (mode == (BattleFrameMode)2)
									{
										goto IL_028b;
									}
									goto IL_02b7;
								case 12:
									BattleLockstepExecutor.Apply((BattlePlayerComponent)(player), (SyncFrame)(frame));
									if (!((BattleLogicRunnerWorkerKernel)(this)).ReplayEnded)
									{
										if (!advanceFrame)
										{
											num = 1;
											continue;
										}
										goto IL_028b;
									}
									goto IL_02b7;
								case 5:
									if (num3 != 0)
									{
										num = 14;
										continue;
									}
									goto IL_0336;
								case 2:
									if (mode != (BattleFrameMode)2)
									{
										num = 0;
										continue;
									}
									goto IL_0280;
								case 11:
									num = 10;
									continue;
								case 9:
								{
									BattleRecordComponent battleRecordComponent2 = replay;
									if (battleRecordComponent2 == null)
									{
										battleRecordComponent = battleRecordComponent2;
										num = 11;
									}
									else
									{
										battleRecordComponent = battleRecordComponent2;
										num = 13;
									}
									continue;
								}
								case 7:
									((BattleLogicRunnerWorkerKernel)(this)).DrainExternalLogic();
									goto IL_02b7;
								default:
									((BattleLogicRunnerWorkerKernel)(this)).BindPassiveSkillEventBus();
									if (num2 == 0)
									{
										num = 2;
										continue;
									}
									goto IL_0280;
								case 13:
									((BattleRecordFrameSource)(battleRecordComponent.FrameSource)).ApplyPausedInputs((BattlePlayerComponent)(player));
									goto case 11;
								case 10:
									flag = ((mode != (BattleFrameMode)2) ? advanceFrame : countRoundTick);
									break;
								case 8:
									((BattleLogicRunnerWorkerKernel)(this)).DrainExternalLogic();
									goto IL_0280;
								case 3:
									BattleLockstepExecutor.Step((BattlePlayerComponent)(player), (BattleFrameMode)((int)mode), (externalTimeScaleRaw));
									goto end_IL_0211;
								case 4:
									{
										if (!((BattleLogicRunnerWorkerKernel)(this)).ReplayEnded)
										{
											num = 3;
											continue;
										}
										goto end_IL_0211;
									}
									IL_0280:
									if (num2 == 0)
									{
										num = 9;
										continue;
									}
									goto case 11;
									IL_0336:
									num = 12;
									continue;
									IL_028b:
									num = 7;
									continue;
									IL_02b7:
									if (advanceFrame)
									{
										num = 4;
										continue;
									}
									goto end_IL_0211;
								}
								num3 = (flag ? 1 : 0);
								num = 5;
								continue;
								end_IL_0211:
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)executionScope/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 1;
						while (true)
						{
							object obj3;
							ref BattleWorkerResult reference7;
							long num82;
							int num83;
							int num84;
							long num85;
							int num86;
							object obj10;
							long num87;
							int num88;
							int num89;
							int num90;
							int num91;
							int num92;
							int num93;
							long num94;
							int num95;
							int num96;
							object obj7;
							int num71;
							ref BattleWorkerResult reference5;
							long num46;
							int num48;
							int num50;
							long num52;
							int num54;
							object obj8;
							long num56;
							int num58;
							int num60;
							int num62;
							int num64;
							int num66;
							int num68;
							long num70;
							switch (num)
							{
							case 8:
							{
								ref BattleWorkerResult reference2 = ref reference3;
								long num6 = num7;
								int num8 = num9;
								int num10 = num11;
								long num12 = num13;
								int num14 = num15;
								object obj4 = obj5;
								long num16 = num17;
								int num18 = num19;
								int num20 = num21;
								int num22 = num23;
								int num24 = num25;
								int num26 = num27;
								int num28 = num29;
								long num30 = num31;
								bool flag5 = flag3;
								if (!flag4)
								{
									num32 = (flag5 ? 1 : 0);
									num33 = num30;
									num34 = num28;
									num35 = num26;
									num36 = num24;
									num37 = num22;
									num38 = num20;
									num39 = num18;
									num40 = num16;
									obj6 = obj4;
									num41 = num14;
									num42 = num12;
									num43 = num10;
									num44 = num8;
									num45 = num6;
									reference4 = ref reference2;
									num = 11;
								}
								else
								{
									num32 = (flag5 ? 1 : 0);
									num33 = num30;
									num34 = num28;
									num35 = num26;
									num36 = num24;
									num37 = num22;
									num38 = num20;
									num39 = num18;
									num40 = num16;
									obj6 = obj4;
									num41 = num14;
									num42 = num12;
									num43 = num10;
									num44 = num8;
									num45 = num6;
									reference4 = ref reference2;
									num = 4;
								}
								break;
							}
							case 7:
								obj3 = ((LocalBattleComponent)(obj13)).WorkerState;
								goto IL_07f3;
							case 4:
								reference7 = ref reference4;
								num82 = num45;
								num83 = num44;
								num84 = num43;
								num85 = num42;
								num86 = num41;
								obj10 = obj6;
								num87 = num40;
								num88 = num39;
								num89 = num38;
								num90 = num37;
								num91 = num36;
								num92 = num35;
								num93 = num34;
								num94 = num33;
								num95 = num32;
								num96 = ((BattlePlayerComponent)(player)).RecordedEndFrame;
								goto IL_08e1;
							case 12:
								obj7 = ((Entity)(scene2)).GetComponent<LocalBattleComponent>();
								goto IL_07c9;
							case 9:
								num71 = (((LocalBattleWorkerState)(localBattleWorkerState)).ResetAfterCloseAiRequested ? 1 : 0);
								goto IL_0801;
							case 0:
								obj7 = null;
								goto IL_07c9;
							default:
								num = ((!((BattleLogicRunnerWorkerKernel)(this)).ReplayEnded) ? 15 : 10);
								break;
							case 5:
								num71 = 0;
								goto IL_0801;
							case 17:
							{
								object obj12 = obj11;
								if (obj12 == null)
								{
									obj13 = obj12;
									num = 20;
								}
								else
								{
									obj13 = obj12;
									num = 7;
								}
								break;
							}
							case 20:
								obj3 = null;
								goto IL_07f3;
							case 16:
								reference5 = ref reference6;
								num46 = num47;
								num48 = num49;
								num50 = num51;
								num52 = num53;
								num54 = num55;
								obj8 = obj9;
								num56 = num57;
								num58 = num59;
								num60 = num61;
								num62 = num63;
								num64 = num65;
								num66 = num67;
								num68 = num69;
								num70 = 0;
								goto IL_085f;
							case 18:
								localBattleWorkerState = (LocalBattleWorkerState)obj2;
								num = ((localBattleWorkerState != null) ? 9 : 5);
								break;
							case 11:
								reference7 = ref reference4;
								num82 = num45;
								num83 = num44;
								num84 = num43;
								num85 = num42;
								num86 = num41;
								obj10 = obj6;
								num87 = num40;
								num88 = num39;
								num89 = num38;
								num90 = num37;
								num91 = num36;
								num92 = num35;
								num93 = num34;
								num94 = num33;
								num95 = num32;
								num96 = -1;
								goto IL_08e1;
							case 10:
								return ((BattleLogicRunnerWorkerKernel)(this)).Complete((sequence));
							case 19:
								((BattleLogicRunnerWorkerKernel)(this)).CollectPvpFrame(out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num5)), out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag4)));
								goto IL_055f;
							case 3:
							{
								requestStop = (byte)num72 != 0;
								int num73 = 2;
								int num74 = ((BattlePlayerComponent)(player)).FrameIndex;
								long num75 = 0;
								int num76 = 0;
								long num77 = 0;
								bool flag6 = flag2;
								int num78 = num4;
								int num79 = num5;
								bool flag7 = flag4;
								int num80 = pvpEndWin;
								int num81 = pvpEndRound;
								if (!flag4)
								{
									num69 = num81;
									num67 = num80;
									num65 = (flag7 ? 1 : 0);
									num63 = num79;
									num61 = num78;
									num59 = (flag6 ? 1 : 0);
									num57 = num77;
									obj9 = null;
									num55 = num76;
									num53 = num75;
									num51 = num74;
									num49 = num73;
									num47 = sequence;
									reference6 = ref reliableResult;
									num = 16;
								}
								else
								{
									num69 = num81;
									num67 = num80;
									num65 = (flag7 ? 1 : 0);
									num63 = num79;
									num61 = num78;
									num59 = (flag6 ? 1 : 0);
									num57 = num77;
									obj9 = null;
									num55 = num76;
									num53 = num75;
									num51 = num74;
									num49 = num73;
									num47 = sequence;
									reference6 = ref reliableResult;
									num = 13;
								}
								break;
							}
							case 6:
								if (((BattlePlayerComponent)(player)).FrameIndex != num2)
								{
									num = 19;
									break;
								}
								goto IL_055f;
							case 13:
								reference5 = ref reference6;
								num46 = num47;
								num48 = num49;
								num50 = num51;
								num52 = num53;
								num54 = num55;
								obj8 = obj9;
								num56 = num57;
								num58 = num59;
								num60 = num61;
								num62 = num63;
								num64 = num65;
								num66 = num67;
								num68 = num69;
								num70 = (long)((BattlePlayerComponent)(player)).EndHash;
								goto IL_085f;
							case 14:
							{
								Scene scene = ((Entity)(player)).DomainScene();
								if (scene == null)
								{
									scene2 = scene;
									num = 0;
								}
								else
								{
									scene2 = scene;
									num = 12;
								}
								break;
							}
							case 15:
								flag2 = (byte)(0) != 0;
								num4 = 0;
								num5 = 0;
								flag3 = (byte)(0) != 0;
								flag4 = (byte)(0) != 0;
								if (mode == (BattleFrameMode)2)
								{
									num = 6;
									break;
								}
								goto IL_055f;
							case 2:
								{
									reference = new BattleWorkerResult(sequence2, (BattleWorkerResultKind)kind, frameIndex, executionTimestampTicks, errorCode, (string)errorMessage, sessionId, (byte)hasSyncHash != 0, syncHashLow, syncHashHigh, (byte)hasPvpEnd != 0, pvpWinGroup, pvpRoundTick, (ulong)pvpResultDigest, (byte)markSyncHashFrame != 0, pvpEndFrame);
									return new BattleWorkerStep((byte)(1) != 0, reliableResult, ((BattleLogicRunnerWorkerKernel)(this)).BuildSnapshot((sequence)), requestStop);
								}
								IL_07f3:
								obj2 = obj3;
								num = 18;
								break;
								IL_0801:
								num72 = num71;
								num = 3;
								break;
								IL_055f:
								num = 14;
								break;
								IL_07c9:
								obj11 = obj7;
								num = 17;
								break;
								IL_085f:
								num31 = num70;
								num29 = num68;
								num27 = num66;
								num25 = num64;
								num23 = num62;
								num21 = num60;
								num19 = num58;
								num17 = num56;
								obj5 = obj8;
								num15 = num54;
								num13 = num52;
								num11 = num50;
								num9 = num48;
								num7 = num46;
								reference3 = ref reference5;
								num = 8;
								break;
								IL_08e1:
								pvpEndFrame = num96;
								markSyncHashFrame = num95;
								pvpResultDigest = num94;
								pvpRoundTick = num93;
								pvpWinGroup = num92;
								hasPvpEnd = num91;
								syncHashHigh = num90;
								syncHashLow = num89;
								hasSyncHash = num88;
								sessionId = num87;
								errorMessage = obj10;
								errorCode = num86;
								executionTimestampTicks = num85;
								frameIndex = num84;
								kind = num83;
								sequence2 = num82;
								reference = ref reference7;
								num = 2;
								break;
							}
						}
					}
					IL_00be:
					frame = null;
					goto IL_00c3;
					IL_00c3:
					num = 9;
					break;
					IL_01f8:
					executionScope2 = executionScope3;
					num = 1;
					break;
					IL_008a:
					num = 6;
					break;
					IL_01ea:
					battleExecutionContext3 = battleExecutionContext;
					num = 4;
					break;
				}
			}
		}

		private unsafe void CollectPvpFrame(out bool hasHash, out int hashLow, out int hashHigh, out bool markHash, out bool hasEnd)
		{
			int num = 2;
			ulong num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					pvpEndEmitted = (byte)(1) != 0;
					hasEnd = (byte)(1) != 0;
					return;
				case 0:
					if (!pvpEndEmitted)
					{
						num = 1;
						continue;
					}
					return;
				}
				hasEnd = (byte)(0) != 0;
				markHash = ((PvpSyncHashSchedule)(hashSchedule)).TryCollect((BattlePlayerComponent)(player), ((pvpEndCaptured ? ((byte)1) : ((byte)0))) != 0, out *(bool*)((UIntPtr)Unsafe.AsPointer(ref hasHash)), out *(ulong*)((UIntPtr)(&num2)));
				hashLow = (int)num2;
				hashHigh = (int)(num2 >> 32);
				if (pvpEndCaptured)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void RequestStop()
		{
			stopRequested = (byte)(1) != 0;
		}

		public void EnterInlineTurn()
		{
			((BattleThreadGuard)(((BattleExecutionContext)(executionContext)).ThreadGuard)).BindLogicThread();
		}

		public void LeaveInlineTurn()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((BattleExecutionContext)(executionContext)).IsRunning)
					{
						return;
					}
					break;
				case 0:
					((BattleWorkerBoundary)(boundary)).InlineHosted = (((byte)(1))) != 0;
					((BattleThreadGuard)(((BattleExecutionContext)(executionContext)).ThreadGuard)).BindLogicThreadId((ExprUtility.Multiply((-1691519837), (0))));
					return;
				}
				num = 0;
			}
		}

		public void Shutdown()
		{
			try
			{
				switch (0)
				{
				}
				((BattleLogicRunnerWorkerKernel)(this)).UnbindPassiveSkillEventBus();
				((BattleExecutionContext)(executionContext)).Stop();
			}
			finally
			{
				switch (0)
				{
				default:
					((BattleWorkerBoundary)(boundary)).InlineHosted = (((byte)(0))) != 0;
					LogicThreadWait.Current = (ILogicThreadWait)(null);
					ThreadBoundary.Current = (IThreadBoundary)(null);
					break;
				}
			}
		}

		public void Dispose()
		{
			workerContext = null;
			pendingInput.Clear();
		}

		private void OnPointEvent(Evt_PointEvent battleEvent)
		{
						goto __obf_state_46_default;
			__obf_state_46_4:
				pvpEndCaptured = (byte)(1) != 0;
				pvpEndWin = battleEvent.TeamId;
				pvpEndRound = ((BattlePlayerComponent)(player)).RoundBattleTick;
				return;
			__obf_state_46_0:
				if (!pvpEndCaptured)
				{
					goto __obf_state_46_4;
				}
				return;
			__obf_state_46_2:
				if (battleEvent.EventID != BPDef.TimeOut)
				{
					return;
				}
				goto IL_00a1;
			__obf_state_46_default:
				if (battleEvent.EventID != BPDef.BattleEnd)
				{
					goto __obf_state_46_2;
				}
				goto IL_00a1;
			__obf_state_46_1:
				{
					((BattlePlayerComponent)(player)).winGroup = (battleEvent.TeamId);
					if (mode == (BattleFrameMode)2)
					{
						goto __obf_state_46_0;
					}
					return;
				}
			IL_00a1:
				goto __obf_state_46_1;


		}

		private void OnRealBattleStart(Evt_RealBattleStart battleEvent)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					opening = (OpeningPhase)(1);
					return;
				}
				if (opening == OpeningPhase.PreBattle)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void BindPassiveSkillEventBus()
		{
			int num = 0;
			Scene scene2 = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
				{
					Scene scene = ((Entity)(player)).DomainScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 3;
					}
					else
					{
						scene2 = scene;
						num = 1;
					}
					break;
				}
				case 1:
					obj2 = ((Entity)(scene2)).GetComponent<PassiveSkillMgrComponent>();
					goto IL_008d;
				default:
					if (pskillPointHandler != null)
					{
						return;
					}
					num = 5;
					break;
				case 3:
					obj2 = null;
					goto IL_008d;
				case 2:
					passiveSkillMgrComponent = (PassiveSkillMgrComponent)obj;
					if (passiveSkillMgrComponent == null)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					{
						pskillPointHandler = passiveSkillMgrComponent.OnBattlePoint;
						((BattleEventBus)(((BattleExecutionContext)(executionContext)).Events)).Subscribe((Action<Evt_PointEvent>)(pskillPointHandler), (-2147483648), (((byte)(0))) != 0);
						((PassiveSkillMgrComponent)(passiveSkillMgrComponent)).EventBusBound = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						return;
					}
					IL_008d:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		private void UnbindPassiveSkillEventBus()
		{
			int num = 5;
			PassiveSkillMgrComponent passiveSkillMgrComponent = default;
			Scene scene2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					((PassiveSkillMgrComponent)(passiveSkillMgrComponent)).EventBusBound = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				case 4:
					obj = ((Entity)(scene2)).GetComponent<PassiveSkillMgrComponent>();
					goto IL_00e9;
				case 3:
					passiveSkillMgrComponent = (PassiveSkillMgrComponent)obj2;
					if (passiveSkillMgrComponent != null)
					{
						num = 1;
						break;
					}
					return;
				case 0:
				{
					((BattleEventBus)(((BattleExecutionContext)(executionContext)).Events)).Unsubscribe((Action<Evt_PointEvent>)(pskillPointHandler));
					pskillPointHandler = null;
					Scene scene = ((Entity)(player)).DomainScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 2;
					}
					else
					{
						scene2 = scene;
						num = 4;
					}
					break;
				}
				default:
					if (pskillPointHandler == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					{
						obj = null;
						goto IL_00e9;
					}
					IL_00e9:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		private BattleWorkerSnapshot BuildSnapshot(long commandSequence)
		{
			return new BattleWorkerSnapshot(commandSequence, ((BattlePlayerComponent)(player)).FrameIndex, ((BattlePlayerComponent)(player)).RoundBattleTick, ((BattlePlayerComponent)(player)).winGroup, ((BattlePlayerComponent)(player)).TacticChangeIndex, ((BattlePlayerComponent)(player)).RoundBegin, ((BattlePlayerComponent)(player)).ControlBegin, ((BattleWorkerRuntimeContext)(workerContext)).SessionId);
		}

		private bool IsFrozen()
		{
			return BattlePlaybackGate.IsFrozen((BattleFrameMode)((int)mode), (BattleExecutionContext)(executionContext), ((externalPaused ? ((byte)1) : ((byte)0))) != 0);
		}

		private BattleWorkerStep ExecutePausedPendingInput()
		{
			long num2 = default;
			bool flag = default;
						goto __obf_state_47_default;
			__obf_state_47_4:
				if (!((BattleWorkerBoundary)(boundary)).HasExternalLogicRequests)
				{
					goto __obf_state_47_5;
				}
				goto IL_0083;
			__obf_state_47_5:
				return default;
			__obf_state_47_0:
				num2 = (autonomousSequence += 1);
				if (flag)
				{
					goto __obf_state_47_2;
				}
				goto IL_007a;
			__obf_state_47_default:
				flag = pendingInput.Count > ExprUtility.Multiply((-1691519837), (0));
				if (!flag)
				{
					goto __obf_state_47_4;
				}
				goto IL_0083;
			__obf_state_47_2:
				((BattleLogicRunnerWorkerKernel)(this)).ApplyPendingInputWithoutAdvancing((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_007a;
			__obf_state_47_3:
				{
					((BattleLogicRunnerWorkerKernel)(this)).DrainExternalLogic();
					return new BattleWorkerStep((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, default, ((BattleLogicRunnerWorkerKernel)(this)).BuildSnapshot((num2)), (byte)(0) != 0);
				}
			IL_0083:
				goto __obf_state_47_0;
			IL_007a:
				goto __obf_state_47_3;


		}

		private unsafe void DrainExternalLogic()
		{
			int num = 1;
			BattleExecutionContext.ExecutionScope executionScope = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					if (!((BattleExecutionContext)(executionContext)).TryEnterLogicScope((string)("BattleWorkerKernel.ExternalLogic"), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope)), (((byte)(1))) != 0))
					{
						break;
					}
					BattleExecutionContext.ExecutionScope executionScope2 = executionScope;
					try
					{
						switch (0)
						{
						default:
							((BattleWorkerBoundary)(boundary)).DrainExternalLogicRequests();
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)executionScope2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				default:
					if (((BattleWorkerBoundary)(boundary)).HasExternalLogicRequests)
					{
						goto IL_005b;
					}
					break;
				}
				break;
				IL_005b:
				num = 0;
			}
			switch (0)
			{
			}
			((BattleWorkerBoundary)(boundary)).DrainDebugActions();
		}

		public void DrainDebugWork(bool editorPaused)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((BattleWorkerBoundary)(boundary)).HasDebugActions)
					{
						return;
					}
					break;
				case 1:
					((BattleWorkerBoundary)(boundary)).DrainDebugActions();
					return;
				}
				num = 1;
			}
		}

		private void ApplyPendingPreBattleInput()
		{
			((BattleLogicRunnerWorkerKernel)(this)).ApplyPendingInputWithoutAdvancing((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private unsafe void ApplyPendingInputWithoutAdvancing(bool duringPause)
		{
			int num = 0;
			SyncFrame syncFrame = default;
			int num2 = default;
			BattleInputCommand[] array = default;
			BattleExecutionContext.ExecutionScope executionScope3 = default;
			BattleExecutionContext.ExecutionScope executionScope2 = default;
			while (true)
			{
				BattleExecutionContext.ExecutionScope executionScope4;
				switch (num)
				{
				case 2:
					executionScope4 = default;
					goto IL_01bd;
				case 3:
					((BattlePlayerComponent)(player)).RecordPausedInput((SyncFrame)(syncFrame));
					BattleSessionLoop.ApplyPausedInput((BattlePlayerComponent)(player), (SyncFrame)(syncFrame));
					return;
				case 7:
					num = ((num2 < pendingInput.Count) ? 6 : 5);
					break;
				default:
					if (pendingInput.Count == 0)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					array = new BattleInputCommand[pendingInput.Count];
					num2 = 0;
					goto IL_0083;
				case 8:
					((BattlePlayerComponent)(player)).RecordInputFrame((SyncFrame)(syncFrame), (((BattlePlayerComponent)(player)).FrameIndex));
					if (((BattleExecutionContext)(executionContext)).TryEnterLogicScope((string)("BattleWorkerKernel.PreBattleInput"), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope3)), (((byte)(1))) != 0))
					{
						executionScope4 = executionScope3;
						goto IL_01bd;
					}
					num = 2;
					break;
				case 6:
					array[num2] = pendingInput[num2];
					num2 += 1;
					goto IL_0083;
				case 5:
				{
					pendingInput.Clear();
					BattleInputFrame battleInputFrame = new BattleInputFrame(autonomousSequence, ((BattlePlayerComponent)(player)).FrameIndex, array);
					syncFrame = BattleLogicRunnerWorkerKernel.RestoreFrame(in *(BattleInputFrame*)((UIntPtr)(&battleInputFrame)));
					num = (duringPause ? 3 : 8);
					break;
				}
				case 1:
					{
						BattleExecutionContext.ExecutionScope executionScope = executionScope2;
						try
						{
							switch (0)
							{
							}
							((BattlePlayerComponent)(player)).ExecFrameCmd((SyncFrame)(syncFrame));
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)executionScope/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_01bd:
					executionScope2 = executionScope4;
					num = 1;
					break;
					IL_0083:
					num = 7;
					break;
				}
			}
		}

		private unsafe static SyncFrame RestoreFrame(in BattleInputFrame inputFrame)
		{
			int num = 1;
			BattleInputCommand[] array4 = default;
			SyncFrame syncFrame = default;
			BattleInputCommand battleInputCommand = default;
			int[] array2 = default;
			int num2 = default;
			BattleInputCommand[] array = default;
			while (true)
			{
				BattleInputCommand[] array3;
				switch (num)
				{
				default:
					array3 = ((BattleInputFrame*)((nint)Unsafe.AsPointer(ref inputFrame)))->Commands;
					if (array3 == null)
					{
						array4 = array3;
						num = 4;
						break;
					}
					goto IL_0194;
				case 3:
					syncFrame.cmdList.Add(new SyncCmd
					{
						vkey = ((BattleInputCommand*)((nint)(&battleInputCommand)))->VKey,
						playerId = ((BattleInputCommand*)((nint)(&battleInputCommand)))->PlayerId,
						clientFrameId = ((BattleInputCommand*)((nint)(&battleInputCommand)))->ClientFrameId,
						args = array2
					});
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00f6;
				case 0:
					array2 = new int[((BattleInputCommand*)((nint)(&battleInputCommand)))->Arguments.Length];
					Array.Copy(((BattleInputCommand*)((nint)(&battleInputCommand)))->Arguments, array2, ((BattleInputCommand*)((nint)(&battleInputCommand)))->Arguments.Length);
					goto IL_0042;
				case 6:
					if (num2 < array.Length)
					{
						num = 2;
						break;
					}
					return syncFrame;
				case 5:
					array = array4;
					syncFrame = new SyncFrame
					{
						frameId = ((BattleInputFrame*)((nint)Unsafe.AsPointer(ref inputFrame)))->FrameIndex,
						cmdList = new List<SyncCmd>(array.Length)
					};
					num2 = 0;
					goto IL_00f6;
				case 4:
					array3 = Array.Empty<BattleInputCommand>();
					goto IL_0194;
				case 2:
					{
						battleInputCommand = array[num2];
						array2 = null;
						if (((BattleInputCommand*)((nint)(&battleInputCommand)))->Arguments != null)
						{
							num = 0;
							break;
						}
						goto IL_0042;
					}
					IL_00f6:
					num = 6;
					break;
					IL_0194:
					array4 = array3;
					num = 5;
					break;
					IL_0042:
					num = 3;
					break;
				}
			}
		}

		unsafe BattleWorkerStep IBattleWorkerKernel.Execute(in BattleWorkerCommand command)
		{
			return ((BattleLogicRunnerWorkerKernel)(this)).Execute(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref command)));
		}
	}
}
