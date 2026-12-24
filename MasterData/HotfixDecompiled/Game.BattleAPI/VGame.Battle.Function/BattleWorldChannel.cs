namespace VGame.Battle.Function
{
	internal sealed class BattleWorldChannel : IBattleWorldOutput, IBattleScenePresentationOutput, IBattlePresentationLead
	{
		private static class SceneEventBufferPolicy<T> where T : struct
		{
			internal static readonly bool UseTypedBuffer = (RuntimeHelpers.IsReferenceOrContainsReferences<T>() ? ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0) : ((typeof(T).IsDefined(typeof(ReplayAfterCatchUpAttribute), (byte)(1) != 0) ? 1 : 0) == 0));
		}

		private struct TeamBuildCache
		{
			public BattleTeamBuild Build;

			public int Version;
		}

		private sealed class BatchQueue
		{
			private readonly BattleWorldEventBatch[] items;

			private readonly int capacity;

			private long head;

			private long tail;

			public int Count
			{
				get
				{
					int num = 3;
					long num2 = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							return items.Length;
						case 4:
							num = ((num2 <= items.Length) ? 1 : 0);
							continue;
						case 2:
							return 0;
						case 1:
							return (int)num2;
						}
						long num3 = ((BattleWorldChannel.BatchQueue)(this)).HeadPosition;
						num2 = ((BattleWorldChannel.BatchQueue)(this)).TailPosition - num3;
						num = ((num2 > 0) ? 4 : 2);
					}
				}
			}

			public unsafe long HeadPosition => BattleWorldChannel.ReadQueuePosition(ref *(long*)((UIntPtr)Unsafe.AsPointer(ref head)));

			public unsafe long TailPosition => BattleWorldChannel.ReadQueuePosition(ref *(long*)((UIntPtr)Unsafe.AsPointer(ref tail)));

			public BatchQueue(int capacity, int reserve = 0)
			{
				this.capacity = capacity;
				items = new BattleWorldEventBatch[capacity + reserve];
			}

			public BattleWorldEventBatch PeekAt(long position)
			{
				return items[position % items.Length];
			}

			public unsafe bool TryEnqueue(BattleWorldEventBatch batch, bool useReserve = false)
			{
				int num = 2;
				long num6 = default;
				long num3 = default;
				int num4 = default;
				long num2 = default;
				while (true)
				{
					long num5;
					int num7;
					switch (num)
					{
					case 0:
						return (byte)(0) != 0;
					case 1:
						num5 = num6;
						num7 = items.Length;
						goto IL_00a3;
					case 4:
						num5 = num6;
						num7 = capacity;
						goto IL_00a3;
					case 3:
						num = ((num3 < num4) ? 5 : 0);
						continue;
					case 5:
						{
							items[ExprUtility.Rem((num2), (items.Length))] = batch;
							BattleWorldChannel.PublishQueuePosition(ref *(long*)((UIntPtr)Unsafe.AsPointer(ref tail)), (ExprUtility.Add((num2), (1))));
							return (byte)(1) != 0;
						}
						IL_00a3:
						num4 = num7;
						num3 = num5;
						num = 3;
						continue;
					}
					num2 = tail;
					long num8 = ExprUtility.Subtract((num2), (((BattleWorldChannel.BatchQueue)(this)).HeadPosition));
					if (!useReserve)
					{
						num6 = num8;
						num = 4;
					}
					else
					{
						num6 = num8;
						num = 1;
					}
				}
			}

			public bool TryPeek(out BattleWorldEventBatch batch)
			{
				int num = 0;
				long num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = head;
						num = ((num2 < ((BattleWorldChannel.BatchQueue)(this)).TailPosition) ? 1 : 2);
						break;
					case 2:
						batch = null;
						return (byte)(0) != 0;
					case 1:
						batch = items[num2 % items.Length];
						return (byte)(1) != 0;
					}
				}
			}

			public unsafe void Dequeue()
			{
				long num = head;
				items[num % items.Length] = null;
				BattleWorldChannel.PublishQueuePosition(ref *(long*)((UIntPtr)Unsafe.AsPointer(ref head)), (ExprUtility.Add((num), (1))));
			}

			public unsafe bool TryDequeue(out BattleWorldEventBatch batch)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (byte)(0) != 0;
					default:
						num = ((!((BattleWorldChannel.BatchQueue)(this)).TryPeek(out *(BattleWorldEventBatch*)((UIntPtr)Unsafe.AsPointer(ref batch)))) ? 0 : 2);
						break;
					case 2:
						((BattleWorldChannel.BatchQueue)(this)).Dequeue();
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				}
			}
		}

		private const int SnapshotSlots = 16;

		private static int eventBufferTypes;

		private const int BatchQueueCapacity = 512;

		private const int UnreliableCommandLimit = 8192;

		private const int WarningInterval = 128;

		private const int DecisionLeadTicks = 2;

		internal const int DefaultHoldTimeoutMilliseconds = 3000;

		private const int ResWaitLimitMilliseconds = 3000;

		private const int ResWaitLogMilliseconds = 100;

		private const int ClosedWaitCap = 8;

		private readonly BattleExecutionContext context;

		private readonly Scene scene;

		private readonly BattleWorldSnapshotRing snapshots;

		private readonly BatchQueue committed;

		private readonly BatchQueue recycled;

		private long commitSequence;

		private long lastBatchSequence;

		private long tick;

		private long lastClockTick;

		private long mergedCommitCount;

		private long droppedUnreliableCount;

		private long completedSequence;

		private long completedTick;

		private int delayTicks;

		private int logicDeciding;

		private int logicLocalEditing;

		private long presentTick;

		private long presentRemainder;

		private long lastDeliverStamp;

		private Action<Scene> forceExitNotify;

		private bool forceExitReady;

		private bool forceExitDelivered;

		private readonly long tickIntervalStamp;

		private long paceOriginStamp;

		private long paceOriginTick;

		private long paceSampleStamp;

		private long paceSampleTick;

		private int paceLeadHeld;

		private long catchupLeadTicks;

		private readonly BattleFramePacer submitPacer;

		internal readonly BattlePlaybackGate Playback;

		private BattleWorldEventBatch blockedBatch;

		private IBattleAheadReader aheadReader;

		private long scanCursor;

		private long resWaitSince;

		private long resWaitTick;

		private long resReleasedTick;

		private int resWaits;

		private int resWaitTimeouts;

		private long resWaitTicks;

		private readonly int[] closedWaitMs;

		private readonly long[] closedWaitTick;

		private readonly bool[] closedWaitTimeout;

		private int closedWaitWrite;

		private int closedWaitSeq;

		private bool leadArmed;

		private bool leadSummaryLogged;

		private long leadMin;

		private long leadMax;

		private long leadSum;

		private int leadSamples;

		private long lastLeadSampleStamp;

		private int batchPeak;

		private int flushPendingCount;

		private bool logicFinished;

		private long drainReportAt;

		private bool handOffPending;

		private long restoreSequence;

		private int dropPresentation;

		private int catchUpWindow;

		private readonly List<PresentationCommand> keptCommands;

		private readonly Dictionary<Type, bool> replayTaskTypes;

		private int leasedSlot;

		private bool delivering;

		private bool replayingUncommitted;

		private int[] numericIds;

		private int[] numericSlot;

		private int[] fullNumericIds;

		private int[] fullNumericSlot;

		private int[] activeNumericIds;

		private int fullNumericRequests;

		private int turnDebugRequests;

		private bool? bonusSceneRequest;

		private int[] bonusSceneCache;

		private int bonusSceneVersion;

		private int teamDataVersion;

		private readonly Dictionary<int, TeamBuildCache> teamBuilds;

		private BattleWorldSnapshot mainSnapshot;

		private BattleWorldSnapshot previewTickSnapshot;

		private long previewTickCount;

		public long CompletedSequence => Volatile.Read(ref completedSequence);

		public long CompletedTick => Volatile.Read(ref completedTick);

		private Action<Scene> ForceExitNotify
		{
			get
			{
				return Volatile.Read(ref forceExitNotify);
			}
			set
			{
				Volatile.Write(ref forceExitNotify, value);
			}
		}

		private bool ForceExiting => ((BattleWorldChannel)(this)).ForceExitNotify != null;

		private bool ForceExitReady
		{
			get
			{
				return Volatile.Read(ref forceExitReady);
			}
			set
			{
				Volatile.Write(ref forceExitReady, value);
			}
		}

		internal BattleWorldEventBatch BlockedBatch
		{
			get
			{
				return Volatile.Read(ref blockedBatch);
			}
			set
			{
				Volatile.Write(ref blockedBatch, value);
			}
		}

		private bool LogicDeciding
		{
			get
			{
				return (uint)Volatile.Read(ref logicDeciding) > (uint)(0);
			}
			set
			{
				int num = 2;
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
						num2 = 0;
						goto IL_005f;
					case 1:
						reference = ref reference2;
						num2 = 1;
						goto IL_005f;
					case 0:
						{
							Volatile.Write(ref location, value2);
							return;
						}
						IL_005f:
						value2 = num2;
						location = ref reference;
						num = 0;
						continue;
					}
					ref int reference3 = ref logicDeciding;
					if (!value)
					{
						reference2 = ref reference3;
						num = 3;
					}
					else
					{
						reference2 = ref reference3;
						num = 1;
					}
				}
			}
		}

		private bool LogicLocalEditing => (uint)Volatile.Read(ref logicLocalEditing) > (uint)(0);

		private int BatchPeak => Volatile.Read(ref batchPeak);

		private int FullNumericRequests => Volatile.Read(ref fullNumericRequests);

		private int TurnDebugRequests => Volatile.Read(ref turnDebugRequests);

		private long RestoreSequence => Volatile.Read(ref restoreSequence);

		public int DelayTicks
		{
			get
			{
				return Volatile.Read(ref delayTicks);
			}
			set
			{
				((BattleWorldChannel)(this)).ApplyDelayTicks((value));
			}
		}

		private long PresentTick
		{
			get
			{
				return Volatile.Read(ref presentTick);
			}
			set
			{
				Volatile.Write(ref presentTick, value);
			}
		}

		public bool DropPresentation
		{
			get
			{
				return (uint)Volatile.Read(ref dropPresentation) > (uint)ExprUtility.Multiply((-1691519837), (0));
			}
			private set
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
					case 0:
						reference = ref reference2;
						num2 = 0;
						goto IL_005f;
					case 2:
						reference = ref reference2;
						num2 = 1;
						goto IL_005f;
					case 3:
						{
							Volatile.Write(ref location, value2);
							return;
						}
						IL_005f:
						value2 = num2;
						location = ref reference;
						num = 3;
						continue;
					}
					ref int reference3 = ref dropPresentation;
					if (!value)
					{
						reference2 = ref reference3;
						num = 0;
					}
					else
					{
						reference2 = ref reference3;
						num = 2;
					}
				}
			}
		}

		public bool InCatchUpWindow
		{
			get
			{
				return (uint)Volatile.Read(ref catchUpWindow) > (uint)(0);
			}
			private set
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
					case 2:
						reference = ref reference2;
						num2 = 0;
						goto IL_005f;
					case 0:
						reference = ref reference2;
						num2 = 1;
						goto IL_005f;
					case 3:
						{
							Volatile.Write(ref location, value2);
							return;
						}
						IL_005f:
						value2 = num2;
						location = ref reference;
						num = 3;
						continue;
					}
					ref int reference3 = ref catchUpWindow;
					if (!value)
					{
						reference2 = ref reference3;
						num = 2;
					}
					else
					{
						reference2 = ref reference3;
						num = 0;
					}
				}
			}
		}

		private long PaceOriginStamp => Volatile.Read(ref paceOriginStamp);

		private long PaceOriginTick => Volatile.Read(ref paceOriginTick);

		private long PaceSampleTick => Volatile.Read(ref paceSampleTick);

		private long PaceSampleStamp => Volatile.Read(ref paceSampleStamp);

		public Scene Scene => scene;

		private BattleWorldEventBatch Pending { get; set; }

		private bool HostBatching
		{
			get
			{
								goto __obf_state_54_default;
				__obf_state_54_default:
					if (((BattleExecutionContext)(context)).WorkerThreadActive)
					{
						goto __obf_state_54_3;
					}
					goto IL_0058;
				__obf_state_54_3:
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsLogicThread)
					{
						goto __obf_state_54_2;
					}
					goto IL_0058;
				__obf_state_54_2:
					return (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread ? 1 : 0) == 0;
				__obf_state_54_0:
					{
						return (byte)(0) != 0;
					}
				IL_0058:
					goto __obf_state_54_0;


			}
		}

		private bool InlineBatching
		{
			get
			{
								goto __obf_state_55_default;
				__obf_state_55_2:
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread)
					{
						goto __obf_state_55_0;
					}
					goto IL_007b;
				__obf_state_55_0:
					return ((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope;
				__obf_state_55_1:
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsLogicThread)
					{
						goto __obf_state_55_2;
					}
					goto IL_007b;
				__obf_state_55_default:
					if (((BattleExecutionContext)(context)).WorkerThreadActive)
					{
						goto __obf_state_55_1;
					}
					goto IL_007b;
				__obf_state_55_4:
					{
						return (byte)(0) != 0;
					}
				IL_007b:
					goto __obf_state_55_4;


			}
		}

		internal bool IsBatching
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!((BattleWorldChannel)(this)).HostBatching)
						{
							num = 4;
							break;
						}
						goto IL_0045;
					case 3:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 4:
						if (!((BattleWorldChannel)(this)).InlineBatching)
						{
							num = 2;
							break;
						}
						goto IL_0045;
					case 2:
						num = ((!((BattleExecutionContext)(context)).MainPresentationDeferred) ? 3 : 1);
						break;
					case 1:
						return ((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope;
					case 5:
						{
							return (byte)(1) != 0;
						}
						IL_0045:
						num = 5;
						break;
					}
				}
			}
		}

		private bool OwnsPending
		{
			get
			{
								goto __obf_state_56_default;
				__obf_state_56_3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				__obf_state_56_4:
					return ((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread;
				__obf_state_56_default:
					if (!((BattleWorldChannel)(this)).HostBatching)
					{
						goto __obf_state_56_5;
					}
					goto IL_0047;
				__obf_state_56_5:
					if (!((BattleExecutionContext)(context)).MainPresentationDeferred)
					{
						goto __obf_state_56_6;
					}
					goto IL_0047;
				__obf_state_56_6:
					if (((BattleExecutionContext)(context)).WorkerThreadActive)
					{
						goto __obf_state_56_2;
					}
					goto IL_00dd;
				__obf_state_56_2:
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsLogicThread)
					{
						goto __obf_state_56_4;
					}
					goto IL_00dd;
				__obf_state_56_0:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				IL_0047:
					goto __obf_state_56_0;
				IL_00dd:
					goto __obf_state_56_3;


			}
		}

		public bool ServerPacedDecision { get; set; }

		public BattleWorldSnapshot CurrentSnapshot
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (leasedSlot < 0)
						{
							return null;
						}
						break;
					case 1:
						return ((BattleWorldSnapshotRing)(snapshots))[(leasedSlot)];
					}
					num = 1;
				}
			}
		}

		internal bool ReplayingUncommitted => replayingUncommitted;

		internal bool ExternalPaused { get; private set; }

		internal bool SnapshotUpdatesPaused { get; private set; }

		public bool CommitWouldWait => (((BattleWorldSnapshotRing)(snapshots)).HasSlotForScheduledTick() ? 1 : 0) == 0;

		internal bool LogicFinished => logicFinished;

		private void SetRestoreSequence(long sequence)
		{
			Volatile.Write(ref restoreSequence, sequence);
		}

		private void ClearRestoreSequence(long sequence)
		{
			Interlocked.CompareExchange(ref restoreSequence, 0, sequence);
		}

		private void PublishCompleted(long completedTickValue, long completedSequenceValue)
		{
			Volatile.Write(ref completedTick, completedTickValue);
			Volatile.Write(ref completedSequence, completedSequenceValue);
		}

		private void SetLogicLocalEditing(bool editing)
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
				case 0:
					reference = ref reference2;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0068;
				case 1:
					reference = ref reference2;
					num2 = 0;
					goto IL_0068;
				case 2:
					{
						Volatile.Write(ref location, value);
						return;
					}
					IL_0068:
					value = num2;
					location = ref reference;
					num = 2;
					continue;
				}
				ref int reference3 = ref logicLocalEditing;
				if (!editing)
				{
					reference2 = ref reference3;
					num = 1;
				}
				else
				{
					reference2 = ref reference3;
					num = 0;
				}
			}
		}

		private void SetDelayTicks(int value)
		{
			Volatile.Write(ref delayTicks, value);
		}

		private void ResetBatchPeak()
		{
			Volatile.Write(ref batchPeak, 0);
		}

		private void AddFullNumericRequests(int delta)
		{
			Interlocked.Add(ref fullNumericRequests, delta);
		}

		private void RaiseBatchPeak(int depth)
		{
			int num = 2;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (depth <= num3)
					{
						return;
					}
					num = 1;
					continue;
				default:
					num3 = ((BattleWorldChannel)(this)).BatchPeak;
					break;
				case 1:
				{
					int num2 = Interlocked.CompareExchange(ref batchPeak, depth, num3);
					if (num2 != num3)
					{
						num3 = num2;
						break;
					}
					return;
				}
				}
				num = 0;
			}
		}

		internal static int AllocateEventBufferIndex()
		{
			return Interlocked.Increment(ref eventBufferTypes) - ExprUtility.Xor((-2097817526), (-2097817525));
		}

		internal void RequestTurnDebug(bool on)
		{
			int num = 0;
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a3;
				case 4:
					if (Interlocked.Add(ref location, value) < 0)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					Interlocked.Exchange(ref turnDebugRequests, 0);
					return;
				case 2:
					{
						reference = ref reference2;
						num2 = -1;
						goto IL_00a3;
					}
					IL_00a3:
					value = num2;
					location = ref reference;
					num = 4;
					continue;
				}
				ref int reference3 = ref turnDebugRequests;
				if (!on)
				{
					reference2 = ref reference3;
					num = 2;
				}
				else
				{
					reference2 = ref reference3;
					num = 1;
				}
			}
		}

		private static long ReadQueuePosition(ref long position)
		{
			return Volatile.Read(ref position);
		}

		private static void PublishQueuePosition(ref long position, long next)
		{
			Volatile.Write(ref position, next);
		}

		private void MarkLeadHeld()
		{
			Volatile.Write(ref paceLeadHeld, 1);
		}

		private bool TakeLeadHeld()
		{
			return (uint)Interlocked.Exchange(ref paceLeadHeld, 0) > (uint)(0);
		}

		private void PublishPaceSample(long tick, long stamp)
		{
			Volatile.Write(ref paceSampleTick, tick);
			Volatile.Write(ref paceSampleStamp, stamp);
		}

		private void PublishPaceOrigin(long tick, long stamp)
		{
			Volatile.Write(ref paceOriginTick, tick);
			((BattleWorldChannel)(this)).PublishPaceSample((tick), (stamp));
			Volatile.Write(ref paceLeadHeld, ExprUtility.Multiply((-1691519837), (0)));
			Volatile.Write(ref paceOriginStamp, stamp);
		}

		private void ShiftPaceStamp(long origin, long extra, long sample)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (Interlocked.CompareExchange(ref paceOriginStamp, origin + extra, origin) == origin)
					{
						break;
					}
					return;
				case 0:
					Volatile.Write(ref paceSampleStamp, sample);
					return;
				}
				num = 0;
			}
		}

		private void AdvancePaceOrigin(long originTick, long missing)
		{
			Interlocked.CompareExchange(ref paceOriginTick, originTick + missing, originTick);
		}

		public BattleWorldChannel(BattleExecutionContext context, Scene scene)
		{
			int num = 2;
			BattleWorldChannel battleWorldChannel3 = default;
			BattleWorldChannel battleWorldChannel = default;
			long num2 = default;
			while (true)
			{
				BattleWorldChannel battleWorldChannel2;
				long num3;
				switch (num)
				{
				case 1:
					battleWorldChannel2 = battleWorldChannel3;
					num3 = 0;
					goto IL_0183;
				case 3:
					battleWorldChannel2 = battleWorldChannel3;
					num3 = ((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(context)).Clock)).Logic)).OriginalFixedDeltaRaw;
					goto IL_0183;
				case 0:
					{
						battleWorldChannel.tickIntervalStamp = BattleWorldView.LogicFrameInterval((num2));
						Playback = new BattlePlaybackGate(this);
						return;
					}
					IL_0183:
					num2 = num3;
					battleWorldChannel = battleWorldChannel2;
					num = 0;
					continue;
				}
				snapshots = new BattleWorldSnapshotRing(16);
				committed = new BatchQueue(512, 1);
				recycled = new BatchQueue(514, 0);
				lastClockTick = -1;
				submitPacer = new BattleFramePacer();
				resReleasedTick = 0;
				closedWaitMs = new int[8];
				closedWaitTick = new long[8];
				closedWaitTimeout = new bool[8];
				leadMin = -1;
				keptCommands = new List<PresentationCommand>();
				replayTaskTypes = new Dictionary<Type, bool>();
				leasedSlot = -1;
				teamBuilds = new Dictionary<int, TeamBuildCache>(4);
				previewTickCount = -1;
				Pending = new BattleWorldEventBatch();
				base..ctor();
				this.context = context;
				this.scene = scene;
				if (context == null)
				{
					battleWorldChannel3 = this;
					num = 1;
				}
				else
				{
					battleWorldChannel3 = this;
					num = 3;
				}
			}
		}

		public void BlockPresentation(IBattlePresentationBlock block)
		{
			LocalBattleComponent localBattleComponent = default;
						goto __obf_state_57_default;
			__obf_state_57_4:
				if (((LocalBattleComponent)(localBattleComponent)).Simulating)
				{
					return;
				}
				goto __obf_state_57_2;
			__obf_state_57_3:
				if (((BattleWorldChannel)(this)).IsBatching)
				{
					goto __obf_state_57_0;
				}
				return;
			__obf_state_57_0:
				localBattleComponent = ((Entity)(scene)).GetComponent<LocalBattleComponent>();
				if (localBattleComponent != null)
				{
					goto __obf_state_57_4;
				}
				return;
			__obf_state_57_5:
				if (!((BattleExecutionContext)(context)).WorkerThreadActive)
				{
					return;
				}
				goto __obf_state_57_3;
			__obf_state_57_default:
				if (((BattlePlaybackGate)(Playback)).WaitingForPresentation)
				{
					return;
				}
				goto __obf_state_57_6;
			__obf_state_57_6:
				if (((BattleWorldChannel)(this)).DropPresentation)
				{
					return;
				}
				goto __obf_state_57_5;
			__obf_state_57_2:
				((BattlePlaybackGate)(Playback)).Block((BattleWorldEventBatch)(((BattleWorldChannel)(this)).Pending), (IBattlePresentationBlock)(block));
				return;


		}

		public bool TryPublishPresentation<T>(Scene target, in T evt) where T : struct
		{
			if (!SceneEventBufferPolicy<T>.UseTypedBuffer || target != scene)
			{
				return (byte)(0) != 0;
			}
			if (((BattleWorldChannel)(this)).DropPresentation)
			{
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			if (!((BattleWorldChannel)(this)).IsBatching)
			{
				if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread)
				{
					((BattleWorldChannel)(this)).DeliverPending();
				}
				Singleton<EventSystem>.Instance.Publish(((BattleWorldChannel)(this)).Scene, evt);
				return (byte)(1) != 0;
			}
			((BattleWorldChannel)(this)).Pending.Add(in evt);
			if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope)
			{
				((BattleWorldChannel)(this)).Commit();
			}
			return (byte)(1) != 0;
		}

		public void CommitOutsideLogic()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattleWorldChannel)(this)).Commit();
					return;
				}
				if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		internal unsafe void PrepareForWorkerAttach()
		{
			int num = 0;
			BattleWorldChannel battleWorldChannel2 = default;
			BattleWorldEventBatch battleWorldEventBatch = default;
			BattleWorldChannel battleWorldChannel3 = default;
			int num3 = default;
			while (true)
			{
				BattleWorldChannel battleWorldChannel;
				int num2;
				switch (num)
				{
				case 4:
					battleWorldChannel = battleWorldChannel2;
					num2 = ((BattleWorldSnapshotRing)(snapshots)).AcquireOldest();
					goto IL_00cf;
				default:
					((BattleWorldChannel)(this)).CommitOutsideLogic();
					if (leasedSlot < 0)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					if (!((BattleWorldChannel.BatchQueue)(committed)).TryPeek(out *(BattleWorldEventBatch*)((UIntPtr)(&battleWorldEventBatch))))
					{
						battleWorldChannel2 = this;
						num = 1;
					}
					else
					{
						battleWorldChannel2 = this;
						num = 4;
					}
					break;
				case 2:
					battleWorldChannel3.leasedSlot = num3;
					return;
				case 1:
					{
						battleWorldChannel = battleWorldChannel2;
						num2 = ((BattleWorldSnapshotRing)(snapshots)).Acquire((-1), (((BattleWorldChannel)(this)).CompletedSequence), (-1));
						goto IL_00cf;
					}
					IL_00cf:
					num3 = num2;
					battleWorldChannel3 = battleWorldChannel;
					num = 2;
					break;
				}
			}
		}

		public void CommitAndPresent()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope)
					{
						return;
					}
					break;
				case 0:
					((BattleWorldChannel)(this)).Commit();
					((BattleWorldChannel)(this)).DeliverPending();
					return;
				}
				num = 0;
			}
		}

		public static BattleWorldChannel Find(BattleExecutionContext context)
		{
			object obj;
			if (context == null)
			{
				obj = null;
				goto IL_0035;
			}
			int num = 1;
			goto IL_0008;
			IL_0008:
			object obj2 = default;
			switch (num)
			{
			case 0:
				return obj2 as BattleWorldChannel;
			}
			obj = ((BattleExecutionContext)(context)).World;
			goto IL_0035;
			IL_0035:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		public void Commit()
		{
			((BattleWorldChannel)(this)).Commit((((byte)(0))) != 0);
		}

		internal void FinishPreparation()
		{
			((BattleWorldChannel)(this)).Commit((((byte)(1))) != 0);
		}

		private unsafe void Commit(bool finishPreparation)
		{
			int num = 16;
			BattleWorldEventBatch battleWorldEventBatch4 = default;
			long num2 = default;
			BattleWorldEventBatch battleWorldEventBatch3 = default;
			BattleWorldChannel battleWorldChannel3 = default;
			IBattleLogService battleLogService2 = default;
			BattleWorldChannel battleWorldChannel = default;
			BattleWorldEventBatch battleWorldEventBatch = default;
			while (true)
			{
				BattleWorldChannel battleWorldChannel2;
				BattleWorldEventBatch battleWorldEventBatch2;
				switch (num)
				{
				case 17:
					((BattleWorldChannel)(this)).Pending = (BattleWorldEventBatch)(new BattleWorldEventBatch());
					goto IL_02e4;
				case 2:
					if (!((BattleWorldChannel)(this)).DropPresentation)
					{
						num = 12;
						break;
					}
					goto IL_00aa;
				case 6:
					((BattleWorldEventBatch)(battleWorldEventBatch4)).CommitSequence = (num2);
					((BattleWorldEventBatch)(battleWorldEventBatch4)).Tick = (tick);
					lastBatchSequence = num2;
					num = ((!((BattleWorldChannel.BatchQueue)(committed)).TryEnqueue((BattleWorldEventBatch)(battleWorldEventBatch4), ((finishPreparation ? ((byte)1) : ((byte)0))) != 0)) ? 18 : 13);
					break;
				default:
					num2 = (commitSequence += 1);
					((BattleWorldChannel)(this)).AdvanceTick();
					((BattleWorldChannel)(this)).PublishSnapshot((num2));
					if (((BattleWorldChannel)(this)).ForceExiting)
					{
						num = 21;
						break;
					}
					goto IL_0151;
				case 7:
					if (!((BattleWorldChannel.BatchQueue)(recycled)).TryDequeue(out *(BattleWorldEventBatch*)((UIntPtr)(&battleWorldEventBatch3))))
					{
						battleWorldChannel3 = this;
						num = 4;
					}
					else
					{
						battleWorldChannel3 = this;
						num = 1;
					}
					break;
				case 21:
					((BattleWorldChannel)(this)).ForceExitReady = (((byte)(1))) != 0;
					goto IL_0151;
				case 18:
					if ((mergedCommitCount += 1) % (128) == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto case 19;
				case 11:
					((BattleWorldChannel)(this)).NoteBatchDepth();
					goto IL_031a;
				case 9:
					if (keptCommands.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_00aa;
				case 4:
					battleWorldChannel2 = battleWorldChannel3;
					battleWorldEventBatch2 = new BattleWorldEventBatch();
					goto IL_03f2;
				case 8:
					((IBattleLogService)(battleLogService2)).Warning((string)(ZString.Concat((string)("Battle presentation backlog: main thread is behind. queued="), (512), (string)(" pending="), (((BattleWorldEventBatch)(battleWorldEventBatch4)).Count), (string)(" merged="), (mergedCommitCount))));
					goto case 19;
				case 12:
					((BattleWorldChannel)(this)).FlushKeptCommands();
					goto IL_00aa;
				case 0:
					handOffPending = (byte)(1) != 0;
					((BattleWorldChannel)(this)).NoteBatchDepth();
					return;
				case 20:
					battleWorldEventBatch4 = ((BattleWorldChannel)(this)).Pending;
					if (!((BattleWorldEventBatch)(battleWorldEventBatch4)).IsEmpty)
					{
						num = 10;
						break;
					}
					goto IL_031a;
				case 19:
					num = 0;
					break;
				case 3:
					if (((BattleWorldChannel)(this)).OwnsPending)
					{
						num = 9;
						break;
					}
					goto IL_00aa;
				case 14:
				{
					IBattleLogService battleLogService = ((BattleExecutionContext)(context)).Log;
					if (battleLogService == null)
					{
						battleLogService2 = battleLogService;
						num = 19;
					}
					else
					{
						battleLogService2 = battleLogService;
						num = 8;
					}
					break;
				}
				case 13:
					handOffPending = (byte)(0) != 0;
					if (!finishPreparation)
					{
						num = 7;
						break;
					}
					goto IL_0092;
				case 10:
					if (((BattleWorldChannel)(this)).OwnsPending || finishPreparation)
					{
						num = 6;
						break;
					}
					return;
				case 1:
					battleWorldChannel2 = battleWorldChannel3;
					battleWorldEventBatch2 = battleWorldEventBatch3;
					goto IL_03f2;
				case 5:
					((BattleWorldChannel)(battleWorldChannel)).Pending = (BattleWorldEventBatch)(battleWorldEventBatch);
					goto IL_0092;
				case 15:
					{
						((BattleWorldChannel)(this)).PublishCompleted((tick), (num2));
						return;
					}
					IL_0092:
					num = 11;
					break;
					IL_02e4:
					num = 15;
					break;
					IL_03f2:
					battleWorldEventBatch = battleWorldEventBatch2;
					battleWorldChannel = battleWorldChannel2;
					num = 5;
					break;
					IL_0151:
					num = 3;
					break;
					IL_031a:
					if (finishPreparation)
					{
						num = 17;
						break;
					}
					goto IL_02e4;
					IL_00aa:
					num = 20;
					break;
				}
			}
		}

		public unsafe void RetryHandOff()
		{
			int num = 5;
			BattleWorldChannel battleWorldChannel2 = default;
			BattleWorldEventBatch battleWorldEventBatch2 = default;
			long num2 = default;
			long num3 = default;
			BattleWorldChannel battleWorldChannel = default;
			BattleWorldEventBatch battleWorldEventBatch = default;
			while (true)
			{
				BattleWorldChannel battleWorldChannel3;
				BattleWorldEventBatch battleWorldEventBatch3;
				switch (num)
				{
				case 3:
					battleWorldChannel3 = battleWorldChannel2;
					battleWorldEventBatch3 = battleWorldEventBatch2;
					goto IL_0110;
				case 1:
					handOffPending = (byte)(0) != 0;
					if (!((BattleWorldChannel.BatchQueue)(recycled)).TryDequeue(out *(BattleWorldEventBatch*)((UIntPtr)(&battleWorldEventBatch2))))
					{
						battleWorldChannel2 = this;
						num = 2;
					}
					else
					{
						battleWorldChannel2 = this;
						num = 3;
					}
					break;
				default:
					if (handOffPending)
					{
						num = 0;
						break;
					}
					return;
				case 4:
				{
					BattleWorldEventBatch battleWorldEventBatch4 = ((BattleWorldChannel)(this)).Pending;
					num2 = ((BattleWorldEventBatch)(battleWorldEventBatch4)).Tick;
					num3 = ((BattleWorldEventBatch)(battleWorldEventBatch4)).CommitSequence;
					if (!((BattleWorldChannel.BatchQueue)(committed)).TryEnqueue((BattleWorldEventBatch)(battleWorldEventBatch4), (((byte)(0))) != 0))
					{
						return;
					}
					num = 1;
					break;
				}
				case 2:
					battleWorldChannel3 = battleWorldChannel2;
					battleWorldEventBatch3 = new BattleWorldEventBatch();
					goto IL_0110;
				case 0:
					if (!((BattleWorldChannel)(this)).OwnsPending)
					{
						return;
					}
					num = 4;
					break;
				case 6:
					{
						((BattleWorldChannel)(battleWorldChannel)).Pending = (BattleWorldEventBatch)(battleWorldEventBatch);
						((BattleWorldChannel)(this)).NoteBatchDepth();
						((BattleWorldChannel)(this)).PublishCompleted((num2), (num3));
						return;
					}
					IL_0110:
					battleWorldEventBatch = battleWorldEventBatch3;
					battleWorldChannel = battleWorldChannel3;
					num = 6;
					break;
				}
			}
		}

		public unsafe bool AppendCommand(in PresentationCommand command, bool reliable)
		{
			int num = 6;
			BattleWorldEventBatch battleWorldEventBatch = default;
			IBattleLogService battleLogService2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (ExprUtility.Rem((droppedUnreliableCount += 1), (128)) == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					goto case 2;
				case 3:
					keptCommands.Add(command);
					goto IL_00f4;
				case 14:
					((BattleWorldEventBatch)(battleWorldEventBatch)).AddCommand(in *(PresentationCommand*)((UIntPtr)Unsafe.AsPointer(ref command)));
					if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope)
					{
						num = 7;
						break;
					}
					goto IL_0206;
				default:
					num = (((BattleWorldChannel)(this)).DropPresentation ? 11 : 13);
					break;
				case 11:
					num = (((BattleWorldChannel)(this)).ReplayAfterCatchUp(in *(PresentationCommand*)((UIntPtr)Unsafe.AsPointer(ref command))) ? 3 : 1);
					break;
				case 1:
					BattleWorldChannel.DiscardCommand(in *(PresentationCommand*)((UIntPtr)Unsafe.AsPointer(ref command)));
					goto IL_00f4;
				case 12:
					((IBattleLogService)(battleLogService2)).Warning((string)(ZString.Concat((string)("Battle presentation backlog: dropping unreliable commands. dropped="), (droppedUnreliableCount))));
					goto case 2;
				case 13:
					battleWorldEventBatch = ((BattleWorldChannel)(this)).Pending;
					if (!reliable)
					{
						num = 9;
						break;
					}
					goto IL_004d;
				case 7:
					((BattleWorldChannel)(this)).Commit();
					goto IL_0206;
				case 0:
				{
					IBattleLogService battleLogService = ((BattleExecutionContext)(context)).Log;
					if (battleLogService == null)
					{
						battleLogService2 = battleLogService;
						num = 2;
					}
					else
					{
						battleLogService2 = battleLogService;
						num = 12;
					}
					break;
				}
				case 4:
					BattleWorldChannel.DiscardCommand(in *(PresentationCommand*)((UIntPtr)Unsafe.AsPointer(ref command)));
					return (byte)(1) != 0;
				case 2:
					num = 4;
					break;
				case 9:
					if (((BattleWorldEventBatch)(battleWorldEventBatch)).Count >= 8192)
					{
						num = 10;
						break;
					}
					goto IL_004d;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_00f4:
					num = 8;
					break;
					IL_004d:
					num = 14;
					break;
					IL_0206:
					num = 5;
					break;
				}
			}
		}

		public void AppendDispatch<T>(EventDispatcher target, int viewId, in T evt)
		{
			if (!((BattleWorldChannel)(this)).DropPresentation)
			{
				((BattleWorldChannel)(this)).Pending.AddDispatch(target, viewId, in evt);
				if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope)
				{
					((BattleWorldChannel)(this)).Commit();
				}
			}
		}

		public void RequestForceExit(Action<Scene> notify)
		{
			((BattleWorldChannel)(this)).ForceExitNotify = (Action<Scene>)(notify);
		}

		internal void SetExternalPaused(bool paused, bool pauseSnapshotUpdates = false)
		{
			int num = 1;
			BattleWorldChannel battleWorldChannel3 = default;
			int num4 = default;
			long num2 = default;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				BattleWorldChannel battleWorldChannel2;
				int num3;
				switch (num)
				{
				case 3:
					((BattleWorldChannel)(battleWorldChannel3)).SnapshotUpdatesPaused = (((byte)num4)) != 0;
					if (((BattleWorldChannel)(this)).ExternalPaused == paused)
					{
						return;
					}
					num = 6;
					break;
				case 6:
					((BattleWorldChannel)(this)).ExternalPaused = ((paused ? ((byte)1) : ((byte)0))) != 0;
					num = (paused ? 4 : 7);
					break;
				case 5:
					((BattleWorldChannel)(this)).PublishPaceOrigin((((BattleWorldChannel)(this)).PresentTick), (num2));
					return;
				case 0:
					battleWorldChannel2 = battleWorldChannel;
					num3 = ((((BattleWorldChannel)(this)).SnapshotUpdatesPaused | pauseSnapshotUpdates) ? 1 : 0);
					goto IL_0128;
				case 4:
					drainReportAt = 0;
					return;
				case 7:
					num2 = (lastDeliverStamp = Stopwatch.GetTimestamp());
					if (((BattleWorldChannel)(this)).DelayTicks > 0)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					battleWorldChannel2 = battleWorldChannel;
					num3 = 0;
					goto IL_0128;
				default:
					{
						if (paused)
						{
							battleWorldChannel = this;
							num = 0;
						}
						else
						{
							battleWorldChannel = this;
							num = 2;
						}
						break;
					}
					IL_0128:
					num4 = num3;
					battleWorldChannel3 = battleWorldChannel2;
					num = 3;
					break;
				}
			}
		}

		public unsafe bool Deliver(int maxEntries, bool ignoreDelay = false, bool skipWait = false)
		{
			int num = 2;
			long num2 = default;
			bool flag3 = default;
			BattleWorldEventBatch battleWorldEventBatch = default;
			long num15 = default;
			long? num14 = default;
			BattleWorldEventBatch battleWorldEventBatch2 = default;
			int num7 = default;
			long num4 = default;
			long num5 = default;
			bool result = default;
			bool flag2 = default;
			int num16 = default;
			int num8 = default;
			long num10 = default;
			int num9 = default;
			long num3 = default;
			IBattleAheadReader battleAheadReader = default;
			long num17 = default;
			BattleWorldEventBatch battleWorldEventBatch3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).AssertMainThread((string)("BattleWorldChannel.Deliver"));
					num = ((!delivering) ? 1 : 0);
					break;
				case 1:
					delivering = (byte)(1) != 0;
					try
					{
						num = 5;
						while (true)
						{
							int num12;
							int num11;
							int num6;
							long num13;
							switch (num)
							{
							case 27:
								num2 = ((BattleWorldChannel)(this)).PresentTick;
								if (((BattleWorldChannel)(this)).CompletedTick > num2)
								{
									num = 18;
									continue;
								}
								goto IL_0501;
							default:
								num = (((BattleWorldChannel)(this)).ForceExiting ? 29 : 7);
								continue;
							case 11:
								num12 = ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0764;
							case 20:
								flag3 = ((BattleWorldEventBatch)(battleWorldEventBatch)).Block != null;
								if (flag3 && !skipWait)
								{
									num = 0;
									continue;
								}
								goto IL_06d0;
							case 0:
								if (((BattlePlaybackGate)(Playback)).WaitForReplay((BattleWorldEventBatch)(battleWorldEventBatch), (Scene)(scene), (IBattleLogService)(((BattleExecutionContext)(context)).Log)))
								{
									goto IL_0132;
								}
								goto IL_06d0;
							case 30:
								num15 = num14.Value;
								if (((BattleWorldChannel.BatchQueue)(committed)).TryPeek(out *(BattleWorldEventBatch*)((UIntPtr)(&battleWorldEventBatch2))))
								{
									num = 4;
									continue;
								}
								goto IL_0773;
							case 10:
								num11 = 0;
								goto IL_0756;
							case 23:
								if (num7 + ((BattleWorldEventBatch)(battleWorldEventBatch)).Count > maxEntries)
								{
									num = 28;
									continue;
								}
								goto IL_0251;
							case 37:
								if (num14.HasValue)
								{
									num = 30;
									continue;
								}
								break;
							case 38:
								if (num4 >= num5)
								{
									num = 24;
									continue;
								}
								goto IL_044a;
							case 16:
								num6 = (((skipWait ? 1 : 0) == 0) ? 1 : 0);
								goto IL_073a;
							case 9:
								leasedSlot = ((BattleWorldSnapshotRing)(snapshots)).Acquire((leasedSlot), (num4), (num2));
								((BattlePlaybackGate)(Playback)).Replay((BattleWorldEventBatch)(battleWorldEventBatch), (Scene)(scene), (IBattleLogService)(((BattleExecutionContext)(context)).Log));
								((BattleWorldChannel.BatchQueue)(committed)).Dequeue();
								num7 = ExprUtility.Add((num7), (((BattleWorldEventBatch)(battleWorldEventBatch)).Count));
								num14 = ((BattleWorldEventBatch)(battleWorldEventBatch)).Tick;
								((BattleWorldEventBatch)(battleWorldEventBatch)).Clear();
								((BattleWorldChannel.BatchQueue)(recycled)).TryEnqueue((BattleWorldEventBatch)(battleWorldEventBatch), (((byte)(0))) != 0);
								num = ((!((BattleWorldChannel)(this)).ExternalPaused) ? 10 : 25);
								continue;
							case 21:
								if (((BattleWorldChannel.BatchQueue)(committed)).TryPeek(out *(BattleWorldEventBatch*)((UIntPtr)(&battleWorldEventBatch))))
								{
									num = 22;
									continue;
								}
								goto IL_0132;
							case 31:
								num12 = (((BattlePlaybackGate)(Playback)).Holding ? 1 : 0);
								goto IL_0764;
							case 29:
								((BattleWorldChannel)(this)).DeliverForceExit();
								return (byte)(0) != 0;
							case 22:
								num = ((!((BattleWorldChannel)(this)).ForceExiting) ? 36 : 35);
								continue;
							case 28:
								result = (byte)(1) != 0;
								goto IL_0132;
							case 2:
								num = (((BattleWorldChannel)(this)).ExternalPaused ? 16 : 14);
								continue;
							case 35:
								((BattleWorldChannel)(this)).DeliverForceExit();
								return (byte)(0) != 0;
							case 14:
								num6 = 0;
								goto IL_073a;
							case 24:
								((BattleWorldChannel)(this)).RestorePresentation((num5));
								goto IL_044a;
							case 34:
								num15 = ((BattleWorldEventBatch)(battleWorldEventBatch2)).Tick - (1);
								goto IL_0773;
							case 12:
								num13 = ((BattleWorldChannel)(this)).ResolveTargetTick();
								goto IL_0748;
							case 19:
								((BattleWorldChannel)(this)).ScanAhead();
								goto IL_047e;
							case 6:
								num12 = 0;
								goto IL_0764;
							case 13:
								flag2 = (byte)num16 != 0;
								if (ignoreDelay)
								{
									num = 6;
								}
								else
								{
									num = (flag3 ? 11 : 31);
								}
								continue;
							case 4:
								if (((BattleWorldEventBatch)(battleWorldEventBatch2)).Tick <= num15)
								{
									num = 34;
									continue;
								}
								goto IL_0773;
							case 18:
								return (byte)(0) != 0;
							case 26:
								num7 = 0;
								result = (byte)(0) != 0;
								num14 = null;
								goto IL_0518;
							case 36:
								if (((BattleWorldEventBatch)(battleWorldEventBatch)).Tick <= num2)
								{
									num = 3;
									continue;
								}
								goto IL_0132;
							case 33:
								return (byte)(0) != 0;
							case 15:
								flag2 = (byte)num8 != 0;
								if (flag2)
								{
									num = 27;
									continue;
								}
								if (!ignoreDelay)
								{
									num = 12;
									continue;
								}
								num13 = -1;
								goto IL_0748;
							case 7:
								num10 = ((BattleWorldChannel)(this)).CompletedSequence;
								if (aheadReader != null)
								{
									num = 19;
									continue;
								}
								goto IL_047e;
							case 25:
								num11 = (((skipWait ? 1 : 0) == 0) ? 1 : 0);
								goto IL_0756;
							case 17:
							{
								bool flag = (byte)num9 != 0;
								if (flag2 | flag)
								{
									num10 = num4;
									goto IL_0132;
								}
								goto IL_0518;
							}
							case 3:
								if (num7 > 0)
								{
									num = 23;
									continue;
								}
								goto IL_0251;
							case 8:
								num4 = ((BattleWorldEventBatch)(battleWorldEventBatch)).CommitSequence;
								num5 = ((BattleWorldChannel)(this)).RestoreSequence;
								if (num5 > 0)
								{
									num = 38;
									continue;
								}
								goto IL_044a;
							case 32:
								num2 = num3;
								goto IL_0501;
							case 1:
								{
									if (((BattlePlaybackGate)(Playback)).Holding)
									{
										num = 33;
										continue;
									}
									goto IL_06dc;
								}
								IL_06d0:
								num = 8;
								continue;
								IL_073a:
								num8 = num6;
								num = 15;
								continue;
								IL_044a:
								num = 9;
								continue;
								IL_0764:
								num9 = num12;
								num = 17;
								continue;
								IL_0518:
								num = 21;
								continue;
								IL_0251:
								num = 20;
								continue;
								IL_06dc:
								num = 26;
								continue;
								IL_0756:
								num16 = num11;
								num = 13;
								continue;
								IL_047e:
								num = 2;
								continue;
								IL_0748:
								num3 = num13;
								num = 32;
								continue;
								IL_0773:
								try
								{
									num = 0;
									while (true)
									{
										switch (num)
										{
										default:
										{
											IBattleAheadReader battleAheadReader2 = aheadReader;
											if (battleAheadReader2 == null)
											{
												battleAheadReader = battleAheadReader2;
												num = 1;
											}
											else
											{
												battleAheadReader = battleAheadReader2;
												num = 2;
											}
											continue;
										}
										case 2:
											((IBattleAheadReader)(battleAheadReader)).Replayed((num15));
											break;
										case 1:
											break;
										}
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
										((BattleWorldChannel)(this)).DropAheadReader((Exception)(ex2));
										break;
									}
									}
								}
								break;
								IL_0132:
								num = 37;
								continue;
								IL_0501:
								if (!ignoreDelay)
								{
									num = 1;
									continue;
								}
								goto IL_06dc;
							}
							break;
						}
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 4:
								if (num17 <= num10)
								{
									num = 6;
									break;
								}
								goto IL_08ea;
							default:
								if (((BattleWorldChannel.BatchQueue)(committed)).TryPeek(out *(BattleWorldEventBatch*)((UIntPtr)(&battleWorldEventBatch3))))
								{
									num = 1;
									break;
								}
								goto IL_08a2;
							case 5:
								num17 = ((BattleWorldChannel)(this)).RestoreSequence;
								if (num17 > 0)
								{
									num = 4;
									break;
								}
								goto IL_08ea;
							case 1:
								if (((BattleWorldEventBatch)(battleWorldEventBatch3)).CommitSequence <= num10)
								{
									num = 2;
									break;
								}
								goto IL_08a2;
							case 2:
								num10 = ((BattleWorldEventBatch)(battleWorldEventBatch3)).CommitSequence - (1);
								goto IL_08a2;
							case 6:
								((BattleWorldChannel)(this)).RestorePresentation((num17));
								goto IL_08ea;
							case 0:
								{
									leasedSlot = ((BattleWorldSnapshotRing)(snapshots)).Acquire((leasedSlot), (num10), (num2));
									((BattleWorldChannel)(this)).NotePresentTick((num14), ((flag2 ? ((byte)1) : ((byte)0))) != 0);
									return result;
								}
								IL_08a2:
								num = 5;
								break;
								IL_08ea:
								num = 0;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							delivering = (byte)(0) != 0;
							break;
						}
					}
				}
			}
		}

		private unsafe void DeliverForceExit()
		{
			BattleWorldEventBatch battleWorldEventBatch = default;
						goto __obf_state_58_default;
			__obf_state_58_4:
				forceExitDelivered = (byte)(1) != 0;
				((BattleWorldChannel)(this)).ForceExitNotify(scene);
				goto IL_0066;
			__obf_state_58_0:
				if (((BattleWorldChannel.BatchQueue)(committed)).TryDequeue(out *(BattleWorldEventBatch*)((UIntPtr)(&battleWorldEventBatch))))
				{
					goto __obf_state_58_3;
				}
				return;
			__obf_state_58_3:
				((BattleWorldChannel)(this)).DiscardBatch((BattleWorldEventBatch)(battleWorldEventBatch));
				((BattleWorldEventBatch)(battleWorldEventBatch)).Clear();
				((BattleWorldChannel.BatchQueue)(recycled)).TryEnqueue((BattleWorldEventBatch)(battleWorldEventBatch), (((byte)(0))) != 0);
				goto IL_0066;
			__obf_state_58_default:
				{
					aheadReader = null;
					bool flag = ((BattleWorldChannel)(this)).ForceExitReady;
					leasedSlot = ((BattleWorldSnapshotRing)(snapshots)).Acquire((leasedSlot), (-1), (-1));
					if (flag)
					{
						goto __obf_state_58_2;
					}
					goto IL_0066;
				}
			__obf_state_58_2:
				{
					if (!forceExitDelivered)
					{
						goto __obf_state_58_4;
					}
					goto IL_0066;
				}
			IL_0066:
				goto __obf_state_58_0;


		}

		private unsafe void DiscardBatch(BattleWorldEventBatch batch)
		{
			int num2 = default;
						goto __obf_state_59_default;
			__obf_state_59_0:
				((BattlePlaybackGate)(Playback)).ReleaseBlock((IBattleLogService)(((BattleExecutionContext)(context)).Log));
				goto IL_009b;
			__obf_state_59_4:
				if (num2 >= ((BattleWorldEventBatch)(batch)).CommandCount)
				{
					return;
				}
				goto __obf_state_59_1;
			__obf_state_59_1:
				BattleWorldChannel.DiscardCommand(in *(PresentationCommand*)((UIntPtr)Unsafe.AsPointer(ref ((BattleWorldEventBatch)(batch)).CommandAt((num2)))));
				num2 += 1;
				goto IL_0090;
			__obf_state_59_default:
				if (((BattleWorldEventBatch)(batch)).Block != null)
				{
					goto __obf_state_59_0;
				}
				goto IL_009b;
			__obf_state_59_2:
				{
					num2 = 0;
					goto IL_0090;
				}
			IL_0090:
				goto __obf_state_59_4;
			IL_009b:
				goto __obf_state_59_2;


		}

		internal void CatchUpForEditorPause()
		{
						goto __obf_state_60_default;
			__obf_state_60_0:
				if (!delivering)
				{
					goto __obf_state_60_3;
				}
				return;
			__obf_state_60_3:
				if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread)
				{
					return;
				}
				goto __obf_state_60_1;
			__obf_state_60_default:
				if (context != null)
				{
					goto __obf_state_60_0;
				}
				return;
			__obf_state_60_1:
				((BattleWorldChannel)(this)).Deliver((2147483647), (((byte)(0))) != 0, (((byte)(0))) != 0);
				return;


		}

		public unsafe void DeliverPending()
		{
			int num = 7;
			bool flag = default;
			int num5 = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			BattleWorldEventBatch battleWorldEventBatch = default;
			long num2 = default;
			while (true)
			{
				int num4;
				long num3;
				switch (num)
				{
				case 13:
					if (!BattleThreadHost.IsLogicBorrowedByCurrentThread)
					{
						return;
					}
					goto IL_021f;
				case 14:
					num4 = (((((BattleWorldEventBatch)(((BattleWorldChannel)(this)).Pending)).IsEmpty ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0310;
				case 18:
					((BattleWorldChannel)(this)).DiscardUncommitted();
					return;
				case 5:
					flag = (byte)num5 != 0;
					if (!flag)
					{
						num = 16;
						break;
					}
					goto IL_0149;
				case 9:
					((BattleWorldChannel)(this)).Deliver((2147483647), (((byte)(1))) != 0, (((byte)(0))) != 0);
					num = ((!((BattleWorldChannel)(this)).ForceExiting) ? 17 : 18);
					break;
				case 10:
					if (((BattleWorldChannel)(this)).DelayTicks > 0)
					{
						num = 3;
						break;
					}
					goto IL_0197;
				case 1:
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).Sequence;
					goto IL_0336;
				case 16:
				{
					BattleWorldSnapshot battleWorldSnapshot = ((BattleWorldChannel)(this)).CurrentSnapshot;
					if (battleWorldSnapshot == null)
					{
						battleWorldSnapshot2 = battleWorldSnapshot;
						num = 0;
					}
					else
					{
						battleWorldSnapshot2 = battleWorldSnapshot;
						num = 1;
					}
					break;
				}
				case 3:
					flushPendingCount += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0197;
				case 0:
					num3 = 0;
					goto IL_0336;
				case 4:
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread)
					{
						num = 15;
						break;
					}
					return;
				case 17:
					if (!((BattleWorldChannel)(this)).ExternalPaused)
					{
						num = 6;
						break;
					}
					return;
				case 19:
					num = (((BattleWorldChannel.BatchQueue)(committed)).TryPeek(out *(BattleWorldEventBatch*)((UIntPtr)(&battleWorldEventBatch))) ? 11 : 14);
					break;
				case 6:
					if (((BattlePlaybackGate)(Playback)).WaitingForPresentation)
					{
						return;
					}
					num = 2;
					break;
				case 8:
					if (num2 >= ((BattleWorldChannel)(this)).CompletedSequence)
					{
						return;
					}
					goto IL_0149;
				case 15:
					if (((BattleExecutionContext)(context)).WorkerThreadActive)
					{
						num = 13;
						break;
					}
					goto IL_021f;
				case 12:
					if (!((BattleWorldChannel)(this)).ForceExiting)
					{
						num = 20;
						break;
					}
					goto IL_0197;
				case 11:
					num4 = 1;
					goto IL_0310;
				case 20:
					if (((BattleWorldChannel)(this)).ExternalPaused)
					{
						return;
					}
					num = 19;
					break;
				default:
					if (delivering)
					{
						return;
					}
					num = 4;
					break;
				case 2:
					{
						((BattleWorldChannel)(this)).ReplayUncommitted();
						((BattleWorldChannel)(this)).SnapPresentToCompleted();
						return;
					}
					IL_0336:
					num2 = num3;
					num = 8;
					break;
					IL_0310:
					num5 = num4;
					num = 5;
					break;
					IL_0149:
					if (flag)
					{
						num = 10;
						break;
					}
					goto IL_0197;
					IL_021f:
					num = 12;
					break;
					IL_0197:
					num = 9;
					break;
				}
			}
		}

		internal void BeginCatchUp()
		{
			((BattleWorldChannel)(this)).SetRestoreSequence((0));
			((BattleWorldChannel)(this)).DiscardKeptCommands();
			((BattleWorldChannel)(this)).InCatchUpWindow = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
			((BattleWorldChannel)(this)).DropPresentation = (((byte)(1))) != 0;
		}

		internal void EndCatchUp()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattleWorldChannel)(this)).SetRestoreSequence((((BattleWorldChannel)(this)).CompletedSequence + ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				case 10:
					if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsLogicThread)
					{
						num = 1;
						break;
					}
					goto IL_0045;
				case 9:
					((BattleWorldChannel)(this)).Commit();
					((BattleWorldChannel)(this)).SetRestoreSequence((commitSequence));
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread)
					{
						num = 7;
						break;
					}
					return;
				case 3:
					if (((BattleExecutionContext)(context)).WorkerThreadActive)
					{
						num = 10;
						break;
					}
					goto IL_0045;
				case 0:
					num = ((!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope) ? 3 : 8);
					break;
				case 5:
					((BattleWorldChannel)(this)).DropPresentation = (((byte)(0))) != 0;
					if (((BattleWorldChannel)(this)).DelayTicks > 0)
					{
						num = 6;
						break;
					}
					goto IL_016f;
				case 7:
					if (!delivering)
					{
						num = 2;
						break;
					}
					return;
				default:
					if (!((BattleWorldChannel)(this)).DropPresentation)
					{
						return;
					}
					num = 5;
					break;
				case 2:
					((BattleWorldChannel)(this)).Deliver((ExprUtility.Multiply((1818923289), (1456587991))), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((BattleWorldChannel)(this)).SnapPresentToCompleted();
					return;
				case 8:
					((BattleWorldChannel)(this)).SetRestoreSequence((commitSequence + (1)));
					return;
				case 6:
					{
						((BattleWorldChannel)(this)).ResetPaceOrigin();
						goto IL_016f;
					}
					IL_016f:
					num = 0;
					break;
					IL_0045:
					num = 9;
					break;
				}
			}
		}

		private void RestorePresentation(long sequence)
		{
			switch (0)
			{
			default:
			{
				((BattleWorldChannel)(this)).ClearRestoreSequence((sequence));
				leasedSlot = ((BattleWorldSnapshotRing)(snapshots)).Acquire((leasedSlot), (sequence), (-1));
				int num;
				try
				{
					switch (0)
					{
					default:
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (default));
						break;
					}
				}
				catch (Exception ex)
				{
					num = 2;
					IBattleLogService battleLogService2 = default;
					Exception ex2 = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							((IBattleLogService)(battleLogService2)).Error((string)(ZString.Concat((string)("Battle presentation restore failed: "), (Exception)(ex2))));
							break;
						case 1:
							break;
						default:
						{
							ex2 = ex;
							IBattleLogService battleLogService = ((BattleExecutionContext)(context)).Log;
							if (battleLogService == null)
							{
								battleLogService2 = battleLogService;
								num = 1;
							}
							else
							{
								battleLogService2 = battleLogService;
								num = 0;
							}
							continue;
						}
						}
						break;
					}
				}
				num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						((BattleWorldChannel)(this)).InCatchUpWindow = (((byte)(0))) != 0;
						return;
					}
					if (((BattleWorldChannel)(this)).RestoreSequence == 0L)
					{
						num = 0;
						continue;
					}
					return;
				}
			}
			}
		}

		private bool ReplayAfterCatchUp(in PresentationCommand command)
		{
			int num = 0;
			IPresentationCommandPayload presentationCommandPayload = default;
			bool value;
			Type type = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					IPresentationCommandPayload obj3 = command.Invoker as IPresentationCommandPayload;
					if (obj3 == null)
					{
						presentationCommandPayload = obj3;
						num = 4;
					}
					else
					{
						presentationCommandPayload = obj3;
						num = 5;
					}
					continue;
				}
				case 3:
					value = type.IsDefined(typeof(ReplayAfterCatchUpAttribute), (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
					replayTaskTypes[type] = value;
					break;
				case 1:
					type = (Type)obj2;
					num = ((!(type == null)) ? 2 : 6);
					continue;
				case 6:
					return (byte)(0) != 0;
				case 2:
					if (!replayTaskTypes.TryGetValue(type, out value))
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					obj = ((IPresentationCommandPayload)(presentationCommandPayload)).PayloadType((command.Argument));
					goto IL_00ff;
				case 4:
					{
						obj = null;
						goto IL_00ff;
					}
					IL_00ff:
					obj2 = obj;
					num = 1;
					continue;
				}
				break;
			}
			return value;
		}

		private unsafe void FlushKeptCommands()
		{
			int num = 2;
			int num2 = default;
			BattleWorldEventBatch battleWorldEventBatch = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 < keptCommands.Count) ? 1 : 0);
					break;
				case 1:
				{
					BattleWorldEventBatch battleWorldEventBatch2 = battleWorldEventBatch;
					PresentationCommand presentationCommand = keptCommands[num2];
					((BattleWorldEventBatch)(battleWorldEventBatch2)).AddCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)));
					num2 += 1;
					goto IL_002e;
				}
				default:
					battleWorldEventBatch = ((BattleWorldChannel)(this)).Pending;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002e;
				case 0:
					{
						keptCommands.Clear();
						return;
					}
					IL_002e:
					num = 3;
					break;
				}
			}
		}

		private unsafe void DiscardKeptCommands()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 < keptCommands.Count) ? 2 : 1);
					break;
				case 2:
				{
					PresentationCommand presentationCommand = keptCommands[num2];
					BattleWorldChannel.DiscardCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)));
					num2 += 1;
					goto IL_007d;
				}
				default:
					num2 = 0;
					goto IL_007d;
				case 1:
					{
						keptCommands.Clear();
						return;
					}
					IL_007d:
					num = 3;
					break;
				}
			}
		}

		private static void DiscardCommand(in PresentationCommand command)
		{
			int num = 1;
			IPresentationCommandDiscard presentationCommandDiscard = default;
			while (true)
			{
				switch (num)
				{
				default:
					presentationCommandDiscard = command.Invoker as IPresentationCommandDiscard;
					if (presentationCommandDiscard != null)
					{
						break;
					}
					return;
				case 0:
					((IPresentationCommandDiscard)(presentationCommandDiscard)).Discard((command.Argument));
					return;
				}
				num = 0;
			}
		}

		internal unsafe void ResetPresentationQueue()
		{
			int num = 3;
			BattleWorldEventBatch battleWorldEventBatch = default;
			while (true)
			{
				switch (num)
				{
				default:
					((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).AssertMainThread((string)("BattleWorldChannel.ResetPresentationQueue"));
					((BattlePlaybackGate)(Playback)).ReleaseBlock((IBattleLogService)(((BattleExecutionContext)(context)).Log));
					((BattleWorldChannel)(this)).ExternalPaused = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((BattleWorldChannel)(this)).SnapshotUpdatesPaused = (((byte)(0))) != 0;
					((BattleWorldChannel)(this)).ForceExitNotify = (Action<Scene>)(null);
					((BattleWorldChannel)(this)).ForceExitReady = (((byte)(0))) != 0;
					forceExitDelivered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					aheadReader = null;
					goto IL_001e;
				case 1:
					num = (((BattleWorldChannel.BatchQueue)(committed)).TryDequeue(out *(BattleWorldEventBatch*)((UIntPtr)(&battleWorldEventBatch))) ? 2 : 0);
					break;
				case 2:
					((BattleWorldEventBatch)(battleWorldEventBatch)).Clear();
					((BattleWorldChannel.BatchQueue)(recycled)).TryEnqueue((BattleWorldEventBatch)(battleWorldEventBatch), (((byte)(0))) != 0);
					goto IL_001e;
				case 0:
					{
						((BattleWorldEventBatch)(((BattleWorldChannel)(this)).Pending)).Clear();
						((BattleWorldChannel)(this)).DropPresentation = (((byte)(0))) != 0;
						((BattleWorldChannel)(this)).DiscardKeptCommands();
						((BattleWorldChannel)(this)).SetRestoreSequence((0));
						((BattleWorldChannel)(this)).InCatchUpWindow = (((byte)(0))) != 0;
						handOffPending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						((BattleWorldChannel)(this)).DelayTicks = (0);
						((BattleWorldChannel)(this)).SnapPresentToCompleted();
						return;
					}
					IL_001e:
					num = 1;
					break;
				}
			}
		}

		public void Flush()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					aheadReader = null;
					((BattleWorldChannel)(this)).Deliver((2147483647), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
					num = ((!((BattleWorldChannel)(this)).ForceExiting) ? 0 : 1);
					break;
				case 0:
					((BattleWorldChannel)(this)).ReplayUncommitted();
					goto IL_002e;
				case 1:
					((BattleWorldChannel)(this)).DiscardUncommitted();
					goto IL_002e;
				case 2:
					{
						((BattleWorldChannel)(this)).SnapPresentToCompleted();
						((BattleWorldChannel)(this)).DelayTicks = (0);
						((BattleWorldSnapshotRing)(snapshots)).Release((leasedSlot));
						leasedSlot = -1;
						return;
					}
					IL_002e:
					num = 2;
					break;
				}
			}
		}

		public int FramesUntilLeadLimit(int inFlight)
		{
			int num = 1;
			long num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (inFlight < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					goto IL_0182;
				case 2:
					return 0;
				case 5:
				{
					long num4 = ((BattleWorldChannel)(this)).PresentTick;
					num3 = 2 - ExprUtility.Subtract((ExprUtility.Add((((BattleWorldChannel)(this)).CompletedTick), (inFlight))), (num4));
					num = ((num3 > 0) ? 4 : 2);
					break;
				}
				case 3:
					inFlight = 0;
					goto IL_0182;
				case 6:
					if (!((BattleWorldChannel)(this)).ServerPacedDecision)
					{
						num = 5;
						break;
					}
					goto IL_0103;
				case 9:
					if (((BattleWorldChannel)(this)).DropPresentation)
					{
						goto IL_01a3;
					}
					num = 11;
					break;
				default:
					num2 = ((BattleWorldChannel)(this)).DelayTicks;
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 9;
						break;
					}
					goto IL_01a3;
				case 10:
					return (int)num3;
				case 7:
					return ExprUtility.Multiply((1818923289), (1456587991));
				case 4:
					if (num3 >= 2147483647)
					{
						return 2147483646;
					}
					num = 10;
					break;
				case 0:
					if (((BattleWorldChannel)(this)).LogicDeciding)
					{
						num = 6;
						break;
					}
					goto IL_0103;
				case 8:
					{
						return ((BattleWorldChannel)(this)).WallClockRoom((num2), (inFlight));
					}
					IL_0103:
					num = 8;
					break;
					IL_01a3:
					num = 7;
					break;
					IL_0182:
					num = 0;
					break;
				}
			}
		}

		public void SkipUnrunPaceTime(long now)
		{
			int num = 3;
			long num2 = default;
			long num5 = default;
			long num4 = default;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					num2 = ((BattleWorldChannel)(this)).PaceOriginStamp;
					num5 = ((BattleWorldChannel)(this)).CompletedTick;
					long num6 = ((BattleWorldChannel)(this)).PaceSampleTick;
					num4 = ((BattleWorldChannel)(this)).PaceSampleStamp;
					bool flag = ((BattleWorldChannel)(this)).TakeLeadHeld();
					num = ((ExprUtility.Or(((((num5 == num6) ? 1 : 0) == 0) ? 1 : 0), (flag ? 1 : 0)) == 0) ? 0 : 1);
					break;
				}
				default:
					if (((BattleWorldChannel)(this)).DelayTicks <= 0)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					((BattleWorldChannel)(this)).PublishPaceSample((num5), (now));
					return;
				case 0:
					num3 = ExprUtility.Subtract((now - num4), (tickIntervalStamp));
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					break;
				case 2:
					((BattleWorldChannel)(this)).ShiftPaceStamp((num2), (num3), (ExprUtility.Subtract((now), (tickIntervalStamp))));
					return;
				}
			}
		}

		private int WallClockRoom(int target, int inFlight)
		{
			int num = 5;
			long num7 = default;
			long num5 = default;
			long num4 = default;
			long num6 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num7 = target - (ExprUtility.Add((((BattleWorldChannel)(this)).CompletedTick), (inFlight)) - num5);
					num = ((num7 > 0) ? 3 : 1);
					break;
				case 3:
					if (num7 < 2147483647)
					{
						num = 0;
						break;
					}
					return 2147483646;
				case 4:
					((BattleWorldChannel)(this)).AdvancePaceOrigin((num4), (num6 - num5));
					num5 = num6;
					goto IL_002b;
				case 0:
					return (int)num7;
				case 1:
					((BattleWorldChannel)(this)).MarkLeadHeld();
					return 0;
				default:
					{
						long num2 = ((BattleWorldChannel)(this)).PaceOriginStamp;
						long num3 = Math.Max(0, Stopwatch.GetTimestamp() - num2);
						num4 = ((BattleWorldChannel)(this)).PaceOriginTick;
						num5 = ExprUtility.Add((num4), (num3 / tickIntervalStamp));
						num6 = ((BattleWorldChannel)(this)).PresentTick;
						if (num6 > num5)
						{
							num = 4;
							break;
						}
						goto IL_002b;
					}
					IL_002b:
					num = 2;
					break;
				}
			}
		}

		private void ResetPaceOrigin()
		{
			((BattleWorldChannel)(this)).PublishPaceOrigin((((BattleWorldChannel)(this)).CompletedTick), (Stopwatch.GetTimestamp()));
		}

		internal int TakeSubmitFrames(int room, long tickInterval)
		{
						goto __obf_state_61_default;
			__obf_state_61_default:
				if (room > 0)
				{
					goto __obf_state_61_4;
				}
				goto IL_006d;
			__obf_state_61_0:
				if (((BattleWorldChannel)(this)).DelayTicks > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_61_1;
				}
				goto IL_006d;
			__obf_state_61_4:
				if (tickInterval > 0)
				{
					goto __obf_state_61_0;
				}
				goto IL_006d;
			__obf_state_61_2:
				return 0;
			__obf_state_61_1:
				{
					((BattleFramePacer)(submitPacer)).Accrue((Stopwatch.GetTimestamp()), (tickInterval));
					return ((BattleFramePacer)(submitPacer)).Take((room), (tickInterval));
				}
			IL_006d:
				goto __obf_state_61_2;


		}

		internal void HoldSubmitPace(long now)
		{
			((BattleFramePacer)(submitPacer)).Hold((now));
		}

		internal void ReadLead(out PresentationLeadInfo info)
		{
			int num = 10;
			ref PresentationLeadInfo reference3 = default;
			long num9 = default;
			long num3 = default;
			ref PresentationLeadInfo reference5 = default;
			ref PresentationLeadInfo reference6 = default;
			long num6 = default;
			ref PresentationLeadInfo reference12 = default;
			int holding = default;
			long num2 = default;
			ref PresentationLeadInfo reference8 = default;
			long leadTicks = default;
			ref PresentationLeadInfo reference11 = default;
			long resWaitMilliseconds = default;
			ref PresentationLeadInfo reference10 = default;
			int currentResWaitMilliseconds = default;
			ref PresentationLeadInfo reference = default;
			while (true)
			{
				ref PresentationLeadInfo reference2;
				int num4;
				ref PresentationLeadInfo reference7;
				long num7;
				ref PresentationLeadInfo reference9;
				long num8;
				ref PresentationLeadInfo reference4;
				int num5;
				switch (num)
				{
				case 5:
					if (Stopwatch.Frequency > 0)
					{
						num = 15;
						break;
					}
					return;
				case 9:
					reference2 = ref reference3;
					num4 = (((BattlePlaybackGate)(Playback)).Holding ? 1 : 0);
					goto IL_0359;
				case 15:
					num9 = ExprUtility.Multiply((num3 - resWaitSince), (1000)) / Stopwatch.Frequency;
					if (num9 <= 2147483647)
					{
						reference5 = ref info;
						num = 8;
					}
					else
					{
						reference5 = ref info;
						num = 12;
					}
					break;
				case 1:
					reference7 = ref reference6;
					num7 = num6;
					goto IL_032d;
				case 3:
					reference12.Holding = (byte)holding != 0;
					info.HoldSessions = ((BattlePlaybackGate)(Playback)).HoldSessions;
					info.HoldTimeouts = ((BattlePlaybackGate)(Playback)).HoldTimeouts;
					info.HoldMilliseconds = ((BattlePlaybackGate)(Playback)).HoldMilliseconds;
					info.WaitingRes = resWaitSince > 0;
					info.ResWaits = resWaits;
					info.ResWaitTimeouts = resWaitTimeouts;
					num2 = resWaitTicks;
					num3 = Stopwatch.GetTimestamp();
					if (resWaitSince > 0)
					{
						num = 11;
						break;
					}
					goto IL_00ce;
				case 13:
					reference8.LeadTicks = leadTicks;
					if (!((BattleWorldChannel)(this)).ExternalPaused)
					{
						reference3 = ref info;
						num = 9;
					}
					else
					{
						reference3 = ref info;
						num = 4;
					}
					break;
				case 16:
					reference7 = ref reference6;
					num7 = 0;
					goto IL_032d;
				case 6:
					reference11.ResWaitMilliseconds = resWaitMilliseconds;
					info.CurrentResWaitMilliseconds = 0;
					if (resWaitSince > 0)
					{
						num = 5;
						break;
					}
					return;
				case 4:
					reference2 = ref reference3;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0359;
				case 2:
					reference10.CurrentResWaitMilliseconds = currentResWaitMilliseconds;
					return;
				case 14:
					reference9 = ref reference;
					num8 = ExprUtility.Multiply((num2), (1000)) / Stopwatch.Frequency;
					goto IL_0385;
				case 8:
					reference4 = ref reference5;
					num5 = (int)num9;
					goto IL_03b1;
				case 7:
					reference9 = ref reference;
					num8 = 0;
					goto IL_0385;
				default:
					info.TargetTicks = ((BattleWorldChannel)(this)).DelayTicks;
					num6 = ((BattleWorldChannel)(this)).CompletedTick - ((BattleWorldChannel)(this)).PresentTick;
					if (num6 <= 0)
					{
						reference6 = ref info;
						num = 16;
					}
					else
					{
						reference6 = ref info;
						num = 1;
					}
					break;
				case 12:
					reference4 = ref reference5;
					num5 = ExprUtility.Multiply((1818923289), (1456587991));
					goto IL_03b1;
				case 0:
					if (Stopwatch.Frequency <= ExprUtility.Multiply((-1691519837), (0)))
					{
						reference = ref info;
						num = 7;
					}
					else
					{
						reference = ref info;
						num = 14;
					}
					break;
				case 11:
					{
						num2 += num3 - resWaitSince;
						goto IL_00ce;
					}
					IL_00ce:
					num = 0;
					break;
					IL_032d:
					leadTicks = num7;
					reference8 = ref reference7;
					num = 13;
					break;
					IL_03b1:
					currentResWaitMilliseconds = num5;
					reference10 = ref reference4;
					num = 2;
					break;
					IL_0385:
					resWaitMilliseconds = num8;
					reference11 = ref reference9;
					num = 6;
					break;
					IL_0359:
					holding = num4;
					reference12 = ref reference2;
					num = 3;
					break;
				}
			}
		}

		internal bool TryPresentPhase(out long tick, out float phase)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (phase > 1908845755)
					{
						num = 4;
						break;
					}
					goto IL_0087;
				default:
					tick = ((BattleWorldChannel)(this)).PresentTick;
					phase = 1913848805;
					num = ((((BattleWorldChannel)(this)).DelayTicks <= ExprUtility.Multiply((-1691519837), (0))) ? 6 : 1);
					break;
				case 4:
					phase = 1908845755;
					goto IL_0087;
				case 5:
					phase = 1913848805;
					goto IL_002a;
				case 1:
				{
					long num2 = tickIntervalStamp * (10);
					phase = (float)presentRemainder / (float)num2;
					if (phase < 1913848805)
					{
						num = 5;
						break;
					}
					goto IL_002a;
				}
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_0087:
					num = 3;
					break;
					IL_002a:
					num = 0;
					break;
				}
			}
		}

		internal int CopyClosedResWaits(PresentationResWaitClose[] dest)
		{
			int num;
			if (dest != null)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_008b;
			IL_008b:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			int num4 = default;
			int num2 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (closedWaitSeq <= 0)
					{
						break;
					}
					num = 1;
					continue;
				case 1:
					num3 = ((closedWaitSeq < 8) ? closedWaitSeq : 8);
					num = 10;
					continue;
				case 0:
					if (num4 < num2)
					{
						num = 4;
						continue;
					}
					return num2;
				case 6:
					return ExprUtility.Multiply((-1691519837), (0));
				case 9:
					num2 = dest.Length;
					goto IL_0107;
				case 8:
					num4 = 0;
					goto IL_00dd;
				default:
					if (dest.Length != 0)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num5 = ExprUtility.Subtract((closedWaitWrite), (num2)) + num4;
					num5 %= 8;
					if (num5 < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					goto IL_0042;
				case 7:
					dest[num4].Sequence = closedWaitSeq - num2 + num4 + (1);
					dest[num4].Milliseconds = closedWaitMs[num5];
					dest[num4].Tick = closedWaitTick[num5];
					dest[num4].Timeout = closedWaitTimeout[num5];
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00dd;
				case 3:
					num5 += 8;
					goto IL_0042;
				case 10:
					{
						num2 = num3;
						if (num2 > dest.Length)
						{
							num = 9;
							continue;
						}
						goto IL_0107;
					}
					IL_0042:
					num = 7;
					continue;
					IL_00dd:
					num = 0;
					continue;
					IL_0107:
					num = 8;
					continue;
				}
				break;
			}
			goto IL_008b;
		}

		internal void SetAheadReader(IBattleAheadReader reader)
		{
			((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).AssertMainThread((string)("BattleWorldChannel.SetAheadReader"));
			aheadReader = reader;
			scanCursor = ((BattleWorldChannel.BatchQueue)(committed)).HeadPosition;
			((BattleWorldChannel)(this)).EndResWait((Stopwatch.GetTimestamp()), (((byte)(0))) != 0);
			resReleasedTick = 0;
		}

		internal IDisposable HoldPresentation(int timeoutMilliseconds)
		{
			int num = 4;
			BattlePlaybackGate battlePlaybackGate3 = default;
			BattlePlaybackGate battlePlaybackGate = default;
			int num2 = default;
			while (true)
			{
				BattlePlaybackGate battlePlaybackGate2;
				int num3;
				switch (num)
				{
				case 2:
				{
					BattlePlaybackGate playback = Playback;
					if (timeoutMilliseconds <= ExprUtility.Multiply((-1691519837), (0)))
					{
						battlePlaybackGate3 = playback;
						num = 1;
					}
					else
					{
						battlePlaybackGate3 = playback;
						num = 3;
					}
					break;
				}
				case 3:
					battlePlaybackGate2 = battlePlaybackGate3;
					num3 = timeoutMilliseconds;
					goto IL_009a;
				default:
					if (((BattleWorldChannel)(this)).DelayTicks <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return null;
					}
					num = 2;
					break;
				case 1:
					battlePlaybackGate2 = battlePlaybackGate3;
					num3 = 3000;
					goto IL_009a;
				case 0:
					{
						return ((BattlePlaybackGate)(battlePlaybackGate)).HoldPresentation((num2));
					}
					IL_009a:
					num2 = num3;
					battlePlaybackGate = battlePlaybackGate2;
					num = 0;
					break;
				}
			}
		}

		internal void AbortSnapshotWait()
		{
			((BattleWorldSnapshotRing)(snapshots)).Abort();
		}

		internal void NoteLogicFinished()
		{
			((BattleWorldSnapshotRing)(snapshots)).Abort();
			logicFinished = (byte)(1) != 0;
		}

		internal bool TearDownAllowed()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 6:
					return forceExitDelivered;
				case 0:
					drainReportAt = 0;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					if (((BattleWorldChannel)(this)).PresentationCaughtUp())
					{
						goto IL_008e;
					}
					num = 2;
					break;
				case 7:
					num = ((((BattleWorldChannel)(this)).DelayTicks <= 0) ? 3 : 1);
					break;
				default:
					num = (((BattleWorldChannel)(this)).ForceExiting ? 6 : 7);
					break;
				case 1:
					if (logicFinished)
					{
						num = 4;
						break;
					}
					goto IL_008e;
				case 3:
					return (byte)(1) != 0;
				case 2:
					{
						((BattleWorldChannel)(this)).ReportDrainWait((5));
						return (byte)(0) != 0;
					}
					IL_008e:
					num = 0;
					break;
				}
			}
		}

		internal bool PresentationQueueDrained()
		{
						goto __obf_state_62_default;
			__obf_state_62_default:
				if (((BattleWorldChannel.BatchQueue)(committed)).Count == 0)
				{
					goto __obf_state_62_1;
				}
				goto IL_0060;
			__obf_state_62_3:
				drainReportAt = 0;
				return (byte)(1) != 0;
			__obf_state_62_1:
				if (((BattleWorldEventBatch)(((BattleWorldChannel)(this)).Pending)).IsEmpty)
				{
					goto __obf_state_62_3;
				}
				goto IL_0060;
			__obf_state_62_2:
				{
					((BattleWorldChannel)(this)).ReportDrainWait((ExprUtility.Xor((-2097817526), (-2097817525))));
					return (byte)(0) != 0;
				}
			IL_0060:
				goto __obf_state_62_2;


		}

		private void ReportDrainWait(int seconds)
		{
			int num = 1;
			long num2 = default;
			IBattleLogService battleLogService = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (drainReportAt != -1)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					num2 = Stopwatch.GetTimestamp();
					num = ((drainReportAt == 0L) ? 5 : 6);
					break;
				case 3:
					if (num2 >= drainReportAt)
					{
						num = 0;
						break;
					}
					return;
				case 5:
					drainReportAt = num2 + seconds * Stopwatch.Frequency;
					return;
				default:
					if (((BattleWorldChannel)(this)).ExternalPaused)
					{
						return;
					}
					num = 2;
					break;
				case 0:
				{
					drainReportAt = -1;
					IBattleLogService battleLogService2 = ((BattleExecutionContext)(context)).Log;
					if (battleLogService2 == null)
					{
						battleLogService = battleLogService2;
						num = 7;
					}
					else
					{
						battleLogService = battleLogService2;
						num = 4;
					}
					break;
				}
				case 4:
					((IBattleLogService)(battleLogService)).Error((string)(ZString.Concat((string)("[PresentationLead] still waiting for presentation. present="), (((BattleWorldChannel)(this)).PresentTick), (string)(" completed="), (((BattleWorldChannel)(this)).CompletedTick), (string)(" committed="), (((BattleWorldChannel.BatchQueue)(committed)).Count), (string)(" pending="), (((BattleWorldEventBatch)(((BattleWorldChannel)(this)).Pending)).Count))));
					return;
				case 7:
					return;
				}
			}
		}

		internal void AcceptStragglerBatch()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattleWorldChannel)(this)).DelayTicks <= 0)
					{
						return;
					}
					break;
				case 0:
					((BattleWorldChannel)(this)).RetryHandOff();
					return;
				}
				num = 0;
			}
		}

		private void ApplyDelayTicks(int ticks)
		{
			int num = 10;
			int num2 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num2 = num4;
					num5 = ((BattleWorldChannel)(this)).DelayTicks;
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 2 : 8);
					break;
				case 5:
					catchupLeadTicks = num2 + ((BattleWorldChannel)(this)).HalfSecondFrames();
					goto IL_0125;
				case 9:
					if (num2 != num5)
					{
						num = 1;
						break;
					}
					return;
				case 4:
					num3 = 0;
					goto IL_018c;
				case 6:
					((BattleWorldChannel)(this)).LogLeadSummary();
					((BattlePlaybackGate)(Playback)).ResetHolds();
					goto IL_0125;
				case 2:
					if (num5 > 0)
					{
						num = 6;
						break;
					}
					goto IL_0125;
				case 0:
					((BattleWorldChannel)(this)).ArmLead((num2));
					goto IL_0125;
				case 8:
					((BattleWorldSnapshotRing)(snapshots)).EnsureSlots((16 + num2));
					num = ((num5 > 0) ? 7 : 0);
					break;
				case 7:
					if (num2 != num5)
					{
						num = 5;
						break;
					}
					goto IL_0125;
				default:
					if (ticks >= 0)
					{
						num3 = ticks;
						goto IL_018c;
					}
					num = 4;
					break;
				case 1:
					{
						((BattleWorldChannel)(this)).SetDelayTicks((num2));
						return;
					}
					IL_018c:
					num4 = num3;
					num = 3;
					break;
					IL_0125:
					num = 9;
					break;
				}
			}
		}

		private void ArmLead(int target)
		{
			catchupLeadTicks = target + ((BattleWorldChannel)(this)).HalfSecondFrames();
			((BattleWorldChannel)(this)).PresentTick = (((BattleWorldChannel)(this)).CompletedTick);
			((BattleWorldChannel)(this)).LogicDeciding = (((byte)(0))) != 0;
			presentRemainder = 0;
			lastDeliverStamp = ExprUtility.Multiply((-1691519837), (0));
			((BattleFramePacer)(submitPacer)).Reset();
			((BattlePlaybackGate)(Playback)).ResetHolds();
			resWaits = 0;
			resWaitTimeouts = 0;
			resWaitTicks = ExprUtility.Multiply((-1691519837), (0));
			resWaitSince = ExprUtility.Multiply((-1691519837), (0));
			closedWaitWrite = 0;
			closedWaitSeq = ExprUtility.Multiply((-1691519837), (0));
			resReleasedTick = 0;
			leadMin = -1;
			leadMax = 0;
			leadSum = ExprUtility.Multiply((-1691519837), (0));
			leadSamples = 0;
			lastLeadSampleStamp = ExprUtility.Multiply((-1691519837), (0));
			((BattleWorldChannel)(this)).ResetBatchPeak();
			flushPendingCount = ExprUtility.Multiply((-1691519837), (0));
			logicFinished = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			drainReportAt = 0;
			leadArmed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			leadSummaryLogged = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((BattleWorldChannel)(this)).ResetPaceOrigin();
		}

		private unsafe long HalfSecondFrames()
		{
			int num = 2;
			long num2 = default;
			long num4 = default;
			while (true)
			{
				long num3;
				switch (num)
				{
				default:
					num = ((context == null) ? 3 : 1);
					break;
				case 5:
					return 0;
				case 0:
					num2 = num4;
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 5 : 4);
					break;
				case 3:
					num3 = 0;
					goto IL_00b5;
				case 1:
					num3 = ((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(context)).Clock)).Logic)).OriginalFixedDeltaRaw;
					goto IL_00b5;
				case 4:
					{
						FP one = FP.One;
						return ((FP*)((nint)(&one)))->RawValue / (num2 * 2);
					}
					IL_00b5:
					num4 = num3;
					num = 0;
					break;
				}
			}
		}

		private void ScanAhead()
		{
			switch (0)
			{
			}
			if (aheadReader == null)
			{
				return;
			}
			try
			{
				int num = 1;
				long num2 = default;
				IBattleAheadReader battleAheadReader = default;
				long num4 = default;
				long num3 = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						long num5 = ((BattleWorldChannel.BatchQueue)(committed)).HeadPosition;
						num2 = ((BattleWorldChannel.BatchQueue)(committed)).TailPosition;
						battleAheadReader = aheadReader;
						num4 = ((scanCursor > num5) ? scanCursor : num5);
						num = 0;
						break;
					}
					case 4:
						num = ((num3 >= num2) ? 2 : 3);
						break;
					case 0:
						num3 = num4;
						goto IL_00a1;
					case 3:
					{
						BattleWorldEventBatch battleWorldEventBatch = ((BattleWorldChannel.BatchQueue)(committed)).PeekAt((num3));
						BattleWorldChannel.ReadAhead((IBattleAheadReader)(battleAheadReader), (BattleWorldEventBatch)(battleWorldEventBatch), (((BattleWorldEventBatch)(battleWorldEventBatch)).Tick));
						num3 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_00a1;
					}
					case 2:
						{
							scanCursor = num2;
							return;
						}
						IL_00a1:
						num = 4;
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
				((BattleWorldChannel)(this)).DropAheadReader((Exception)(ex2));
			}
		}

		private unsafe static void ReadAhead(IBattleAheadReader reader, BattleWorldEventBatch batch, long frame)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_63_default;
			__obf_state_63_3:
				((IBattleAheadReader)(reader)).ReadBatch((frame));
				goto IL_0026;
			__obf_state_63_default:
				num3 = ((BattleWorldEventBatch)(batch)).CommandCount;
				if (num3 <= 0)
				{
					goto __obf_state_63_4;
				}
				goto IL_0044;
			__obf_state_63_1:
				if (num2 < num3)
				{
					goto __obf_state_63_0;
				}
				return;
			__obf_state_63_4:
				if (!((BattleWorldEventBatch)(batch)).HasSceneEvents)
				{
					goto IL_0026;
				}
				goto IL_0044;
			__obf_state_63_0:
				((IBattleAheadReader)(reader)).Read(in *(PresentationCommand*)((UIntPtr)Unsafe.AsPointer(ref ((BattleWorldEventBatch)(batch)).CommandAt((num2)))), (frame));
				num2 = ExprUtility.Add((num2), (1));
				goto IL_006e;
			__obf_state_63_5:
				{
					num2 = 0;
					goto IL_006e;
				}
			IL_006e:
				goto __obf_state_63_1;
			IL_0026:
				goto __obf_state_63_5;
			IL_0044:
				goto __obf_state_63_3;


		}

		private long ResolveTargetTick()
		{
			int num = 0;
			long num2 = default;
			long num3 = default;
			long num14 = default;
			long num4 = default;
			long num5 = default;
			int num13 = default;
			long num16 = default;
			BattlePlaybackGate battlePlaybackGate2 = default;
			long num8 = default;
			BattleExecutionContext battleExecutionContext = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			long num6 = default;
			BattlePlaybackGate battlePlaybackGate3 = default;
			long num10 = default;
			object obj2 = default;
			int num12 = default;
			while (true)
			{
				BattlePlaybackGate battlePlaybackGate;
				long num7;
				object obj;
				int num11;
				switch (num)
				{
				case 7:
					((BattleWorldChannel)(this)).EndResWait((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((BattleWorldChannel)(this)).PresentTick = (num3);
					presentRemainder = ExprUtility.Multiply((-1691519837), (0));
					((BattleWorldChannel)(this)).SampleLead((num2), (num3), (num3));
					return -1;
				case 6:
					num14 = num4;
					presentRemainder += ExprUtility.Multiply((num5), (num13));
					num16 = ExprUtility.Multiply((tickIntervalStamp), (10));
					if (presentRemainder >= num16)
					{
						num = 11;
						break;
					}
					goto IL_0149;
				default:
					num = ((((BattleWorldChannel)(this)).DelayTicks <= ExprUtility.Multiply((-1691519837), (0))) ? 16 : 2);
					break;
				case 13:
					battlePlaybackGate = battlePlaybackGate2;
					num7 = num8;
					obj = ((BattleExecutionContext)(battleExecutionContext)).Log;
					goto IL_0568;
				case 25:
				{
					BattleWorldSnapshot battleWorldSnapshot2 = ((BattleWorldChannel)(this)).CurrentSnapshot;
					if (battleWorldSnapshot2 == null)
					{
						battleWorldSnapshot = battleWorldSnapshot2;
						num = 29;
					}
					else
					{
						battleWorldSnapshot = battleWorldSnapshot2;
						num = 27;
					}
					break;
				}
				case 9:
					if (num14 != num4)
					{
						num = 15;
						break;
					}
					goto IL_04bc;
				case 23:
					if (num5 < 0)
					{
						num = 5;
						break;
					}
					goto IL_0246;
				case 10:
					num6 = 1;
					goto IL_0357;
				case 22:
					((BattlePlaybackGate)(battlePlaybackGate3)).ExpireHolds((num10), (IBattleLogService)(obj2));
					num5 = 0;
					if (lastDeliverStamp > 0)
					{
						num = 19;
						break;
					}
					goto IL_0246;
				case 12:
					if (((BattleWorldChannel)(this)).LogicLocalEditing)
					{
						num = 25;
						break;
					}
					goto IL_00e6;
				case 8:
					battlePlaybackGate = battlePlaybackGate2;
					num7 = num8;
					obj = null;
					goto IL_0568;
				case 16:
					if (resWaitSince != 0L)
					{
						num = 21;
						break;
					}
					goto IL_03ec;
				case 20:
					num14 = ((BattleWorldChannel)(this)).GateByRes((num2), (num4), (num14));
					if (num14 < num4)
					{
						num14 = num4;
					}
					num = 9;
					break;
				case 21:
					((BattleWorldChannel)(this)).EndResWait((Stopwatch.GetTimestamp()), (((byte)(0))) != 0);
					goto IL_03ec;
				case 3:
					num13 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0155;
				case 14:
					if (num14 > num3)
					{
						num14 = num3;
					}
					num = 20;
					break;
				case 11:
				{
					long num15 = ExprUtility.Divide((presentRemainder), (num16));
					presentRemainder %= num16;
					num14 = num4 + num15;
					goto IL_0149;
				}
				case 18:
					lastDeliverStamp = num2;
					num3 = ((BattleWorldChannel)(this)).CompletedTick;
					num4 = ((BattleWorldChannel)(this)).PresentTick;
					if (((BattleWorldChannel)(this)).ServerPacedDecision)
					{
						num = 12;
						break;
					}
					goto IL_00e6;
				case 24:
					if (num5 > num6)
					{
						num5 = num6;
					}
					num = 23;
					break;
				case 29:
					num11 = 1;
					goto IL_0596;
				case 15:
					num4 = num14;
					((BattleWorldChannel)(this)).PresentTick = (num4);
					goto IL_04bc;
				case 17:
					((BattleWorldChannel)(this)).EndResWait((num2), (((byte)(0))) != 0);
					((BattleWorldChannel)(this)).SampleLead((num2), (num3), (num4));
					return num4;
				case 28:
					num13 = 10;
					if (num3 - num4 > catchupLeadTicks)
					{
						num = 3;
						break;
					}
					goto IL_0155;
				case 1:
					if (num12 != 0)
					{
						num = 7;
						break;
					}
					goto IL_00e6;
				case 5:
					num5 = 0;
					goto IL_0246;
				case 26:
					num = (((BattlePlaybackGate)(Playback)).Holding ? 17 : 28);
					break;
				case 27:
					num11 = (((((BattleWorldSnapshot)(battleWorldSnapshot)).LocalEditing ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0596;
				case 2:
				{
					num2 = Stopwatch.GetTimestamp();
					BattlePlaybackGate playback = Playback;
					long num9 = num2;
					BattleExecutionContext battleExecutionContext2 = context;
					if (battleExecutionContext2 == null)
					{
						battleExecutionContext = battleExecutionContext2;
						num8 = num9;
						battlePlaybackGate2 = playback;
						num = 8;
					}
					else
					{
						battleExecutionContext = battleExecutionContext2;
						num8 = num9;
						battlePlaybackGate2 = playback;
						num = 13;
					}
					break;
				}
				case 19:
					num5 = ExprUtility.Subtract((num2), (lastDeliverStamp));
					num6 = (long)((double)Time.maximumDeltaTime * (double)Stopwatch.Frequency);
					if (num6 < (1))
					{
						num = 10;
						break;
					}
					goto IL_0357;
				case 4:
					{
						((BattleWorldChannel)(this)).SampleLead((num2), (num3), (num4));
						return num4;
					}
					IL_00e6:
					num = 26;
					break;
					IL_0568:
					obj2 = obj;
					num10 = num7;
					battlePlaybackGate3 = battlePlaybackGate;
					num = 22;
					break;
					IL_0357:
					num = 24;
					break;
					IL_0596:
					num12 = num11;
					num = 1;
					break;
					IL_0246:
					num = 18;
					break;
					IL_04bc:
					num = 4;
					break;
					IL_0155:
					num = 6;
					break;
					IL_0149:
					num = 14;
					break;
					IL_03ec:
					return -1;
				}
			}
		}

		private unsafe long GateByRes(long now, long present, long next)
		{
			int num = 0;
			BattleExecutionContext battleExecutionContext = default;
			IBattleLogService battleLogService = default;
			object obj2 = default;
			int num5 = default;
			int num6 = default;
			int num4 = default;
			string text = default;
			ref Utf16ValueStringBuilder reference2 = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattleWorldChannel)(this)).EndResWait((now), (((byte)(0))) != 0);
					return next;
				}
				IBattleAheadReader battleAheadReader = aheadReader;
				if (battleAheadReader == null)
				{
					num = 1;
					continue;
				}
				long num2;
				try
				{
					num2 = 0 switch
					{
						_ => ((IBattleAheadReader)(battleAheadReader)).FirstUnreadyTick((present)), 
					};
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
					{
						Exception ex2 = ex;
						((BattleWorldChannel)(this)).DropAheadReader((Exception)(ex2));
						((BattleWorldChannel)(this)).EndResWait((now), (((byte)(0))) != 0);
						return next;
					}
					}
				}
				num = 7;
				while (true)
				{
					object obj3;
					switch (num)
					{
					case 4:
					{
						resWaitTimeouts = ExprUtility.Add((resWaitTimeouts), (ExprUtility.Xor((-2097817526), (-2097817525))));
						resReleasedTick = num2;
						BattleExecutionContext battleExecutionContext2 = context;
						if (battleExecutionContext2 == null)
						{
							battleExecutionContext = battleExecutionContext2;
							num = 8;
						}
						else
						{
							battleExecutionContext = battleExecutionContext2;
							num = 1;
						}
						continue;
					}
					case 6:
					{
						long num7 = ExprUtility.Multiply((3000), (Stopwatch.Frequency)) / ExprUtility.Multiply((654786763), (-1431824712));
						if (ExprUtility.Subtract((now), (resWaitSince)) >= num7)
						{
							num = 4;
							continue;
						}
						num = 2;
						break;
					}
					case 3:
						if (resWaitSince == 0L)
						{
							num = 2;
							continue;
						}
						goto IL_0202;
					case 11:
						battleLogService = (IBattleLogService)obj2;
						if (battleLogService != null)
						{
							num = 9;
							continue;
						}
						goto IL_0670;
					case 10:
						if (num2 <= resReleasedTick)
						{
							goto IL_02a4;
						}
						num = 5;
						continue;
					case 12:
						if (num2 <= present + (1))
						{
							goto IL_02be;
						}
						num = 0;
						break;
					case 8:
						obj3 = null;
						goto IL_02e6;
					default:
						if (num2 != -1)
						{
							num = 10;
							continue;
						}
						goto IL_02a4;
					case 2:
						resWaitSince = now;
						resWaitTick = num2;
						resWaits = ExprUtility.Add((resWaits), (1));
						goto IL_0202;
					case 0:
						((BattleWorldChannel)(this)).EndResWait((now), (((byte)(0))) != 0);
						return next;
					case 5:
						if (next < num2)
						{
							num = 12;
							continue;
						}
						goto IL_02be;
					case 1:
						obj3 = ((BattleExecutionContext)(battleExecutionContext)).Log;
						goto IL_02e6;
					case 9:
						{
							int num3 = 0;
							try
							{
								num3 = 0 switch
								{
									_ => ((IBattleAheadReader)(battleAheadReader)).UnreadyPathCount(), 
								};
							}
							catch (Exception ex3)
							{
								switch (0)
								{
								default:
								{
									Exception ex4 = ex3;
									((BattleWorldChannel)(this)).DropAheadReader((Exception)(ex4));
									break;
								}
								}
							}
							switch (0)
							{
							}
							Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
							try
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("[PresentationLead] res wait timed out, play without res tick="));
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((num2));
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" count="));
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((num3));
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" path="));
										num5 = ((num3 <= 16) ? num3 : 16);
										num = 2;
										break;
									case 2:
										num6 = num5;
										num4 = 0;
										goto IL_0599;
									case 3:
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(0x7D30D9B4 ^ 2100353423))));
										goto IL_0483;
									case 0:
										{
											if (num4 > 0)
											{
												num = 3;
												break;
											}
											goto IL_0483;
										}
										IL_0579:
										num = 5;
										goto IL_04f2;
										IL_0483:
										text = null;
										try
										{
											text = 0 switch
											{
												_ => ((IBattleAheadReader)(battleAheadReader)).UnreadyPathAt((num4)), 
											};
										}
										catch (Exception ex5)
										{
											switch (0)
											{
											default:
											{
												Exception ex6 = ex5;
												((BattleWorldChannel)(this)).DropAheadReader((Exception)(ex6));
												break;
											}
											}
											goto IL_0579;
										}
										num = 6;
										goto IL_04f2;
										IL_0599:
										num = 0;
										goto IL_04f2;
										IL_04f2:
										while (true)
										{
											ref Utf16ValueStringBuilder reference;
											string text2;
											switch (num)
											{
											case 4:
												((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(";..."));
												goto IL_0517;
											case 5:
												if (num3 > num6)
												{
													num = 4;
													continue;
												}
												goto IL_0517;
											case 2:
												break;
											case 3:
												reference = ref reference2;
												text2 = "";
												goto IL_05b5;
											default:
												reference = ref utf16ValueStringBuilder;
												text2 = text;
												if (text2 == null)
												{
													obj = text2;
													reference2 = ref reference;
													num = 3;
													continue;
												}
												goto IL_05b5;
											case 0:
												goto IL_058e;
											case 1:
												{
													((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" timeouts="));
													((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((resWaitTimeouts));
													((IBattleLogService)(battleLogService)).Warning((string)(utf16ValueStringBuilder.ToString()));
													goto end_IL_0391;
												}
												IL_05b5:
												obj = text2;
												reference2 = ref reference;
												num = 2;
												continue;
												IL_0517:
												num = 1;
												continue;
											}
											break;
										}
										((Utf16ValueStringBuilder*)((nint)Unsafe.AsPointer(ref reference2)))->Append((string)(obj));
										num4 += 1;
										goto IL_0599;
										IL_058e:
										if (num4 < num6)
										{
											num = 0;
											break;
										}
										goto IL_0579;
									}
									continue;
									end_IL_0391:
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							goto IL_0670;
						}
						IL_0670:
						num = 1;
						break;
						IL_02e6:
						obj2 = obj3;
						num = 11;
						continue;
						IL_02be:
						num = 3;
						continue;
						IL_02a4:
						num = 0;
						continue;
						IL_0202:
						num = 6;
						continue;
					}
					break;
				}
				switch (num)
				{
				default:
					((BattleWorldChannel)(this)).EndResWait((now), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (next > num2)
					{
						return next;
					}
					return num2;
				case 2:
				{
					long num8 = num2 - ExprUtility.Xor((-2097817526), (-2097817525));
					if (num8 < present)
					{
						num8 = present;
					}
					return num8;
				}
				case 0:
					((BattleWorldChannel)(this)).EndResWait((now), (((byte)(0))) != 0);
					return next;
				}
			}
		}

		private void EndResWait(long now, bool timedOut = false)
		{
			int num = 13;
			int num3 = default;
			long num5 = default;
			IBattleLogService battleLogService = default;
			object obj = default;
			BattleExecutionContext battleExecutionContext = default;
			int num7 = default;
			long num4 = default;
			while (true)
			{
				int num6;
				object obj2;
				switch (num)
				{
				case 9:
					num3 = 0;
					if (Stopwatch.Frequency > 0)
					{
						num = 5;
						break;
					}
					goto IL_00c6;
				case 11:
					resWaitTicks += num5;
					goto IL_004b;
				case 2:
					battleLogService = (IBattleLogService)obj;
					if (battleLogService != null)
					{
						num = 4;
						break;
					}
					goto IL_00c6;
				case 1:
					num6 = 2147483647;
					goto IL_01d9;
				case 6:
				{
					BattleExecutionContext battleExecutionContext2 = context;
					if (battleExecutionContext2 == null)
					{
						battleExecutionContext = battleExecutionContext2;
						num = 3;
					}
					else
					{
						battleExecutionContext = battleExecutionContext2;
						num = 7;
					}
					break;
				}
				default:
					if (resWaitSince != 0L)
					{
						num = 8;
						break;
					}
					return;
				case 10:
					num3 = num7;
					if (num3 >= 100)
					{
						num = 6;
						break;
					}
					goto IL_00c6;
				case 4:
					((IBattleLogService)(battleLogService)).Info((string)(ZString.Concat((string)("[PresentationLead] waited for res ms="), (num3), (string)(" tick="), (resWaitTick))));
					goto IL_00c6;
				case 3:
					obj2 = null;
					goto IL_0203;
				case 7:
					obj2 = ((BattleExecutionContext)(battleExecutionContext)).Log;
					goto IL_0203;
				case 8:
					num5 = now - resWaitSince;
					if (num5 > 0)
					{
						num = 11;
						break;
					}
					goto IL_004b;
				case 12:
					num6 = (int)num4;
					goto IL_01d9;
				case 5:
					num4 = num5 * (1000) / Stopwatch.Frequency;
					num = ((num4 > ExprUtility.Multiply((1818923289), (1456587991))) ? 1 : 12);
					break;
				case 0:
					{
						int num2 = closedWaitWrite % 8;
						closedWaitMs[num2] = num3;
						closedWaitTick[num2] = resWaitTick;
						closedWaitTimeout[num2] = timedOut;
						closedWaitWrite += ExprUtility.Xor((-2097817526), (-2097817525));
						closedWaitSeq += 1;
						resWaitSince = 0;
						return;
					}
					IL_01d9:
					num7 = num6;
					num = 10;
					break;
					IL_0203:
					obj = obj2;
					num = 2;
					break;
					IL_00c6:
					num = 0;
					break;
					IL_004b:
					num = 9;
					break;
				}
			}
		}

		private void DropAheadReader(Exception error)
		{
			int num = 0;
			IBattleLogService battleLogService = default;
			BattleExecutionContext battleExecutionContext = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					((IBattleLogService)(battleLogService)).Error((string)(ZString.Concat((string)("[PresentationLead] ahead read failed: "), (Exception)(error))));
					return;
				case 4:
					obj = ((BattleExecutionContext)(battleExecutionContext)).Log;
					goto IL_008f;
				case 1:
					battleLogService = (IBattleLogService)obj2;
					if (battleLogService != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					{
						obj = null;
						goto IL_008f;
					}
					IL_008f:
					obj2 = obj;
					num = 1;
					continue;
				}
				aheadReader = null;
				BattleExecutionContext battleExecutionContext2 = context;
				if (battleExecutionContext2 == null)
				{
					battleExecutionContext = battleExecutionContext2;
					num = 3;
				}
				else
				{
					battleExecutionContext = battleExecutionContext2;
					num = 4;
				}
			}
		}

		private void SampleLead(long now, long logicTick, long present)
		{
			long num2 = default;
						goto __obf_state_64_default;
			__obf_state_64_8:
				if (num2 < leadMin)
				{
					goto __obf_state_64_2;
				}
				goto IL_008b;
			__obf_state_64_5:
				if (ExprUtility.Subtract((now), (lastLeadSampleStamp)) < Stopwatch.Frequency)
				{
					return;
				}
				goto IL_0045;
			__obf_state_64_6:
				leadMax = num2;
				goto IL_007a;
			__obf_state_64_7:
				if (num2 > leadMax)
				{
					goto __obf_state_64_6;
				}
				goto IL_007a;
			__obf_state_64_0:
				lastLeadSampleStamp = now;
				num2 = logicTick - present;
				if (num2 < ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_64_4;
				}
				goto IL_00a2;
			__obf_state_64_4:
				num2 = 0;
				goto IL_00a2;
			__obf_state_64_default:
				if (lastLeadSampleStamp != 0L)
				{
					goto __obf_state_64_5;
				}
				goto IL_0045;
			__obf_state_64_2:
				leadMin = num2;
				goto IL_008b;
			__obf_state_64_1:
				{
					leadSum = ExprUtility.Add((leadSum), (num2));
					leadSamples += 1;
					return;
				}
			IL_0045:
				goto __obf_state_64_0;
			IL_00a2:
				goto __obf_state_64_8;
			IL_008b:
				goto __obf_state_64_7;
			IL_007a:
				goto __obf_state_64_1;


		}

		private bool PresentationCaughtUp()
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!((BattleWorldEventBatch)(((BattleWorldChannel)(this)).Pending)).IsEmpty) ? 4 : 1);
					break;
				default:
					num = ((((BattleWorldChannel)(this)).DelayTicks <= 0) ? 3 : 2);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((BattleWorldChannel.BatchQueue)(committed)).Count > 0) ? 5 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					return ((((BattleWorldChannel)(this)).PresentTick < ((BattleWorldChannel)(this)).CompletedTick) ? 1 : 0) == 0;
				}
			}
		}

		private void SnapPresentToCompleted()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattleWorldChannel)(this)).DelayTicks <= 0)
					{
						return;
					}
					break;
				case 0:
					((BattleWorldChannel)(this)).PresentTick = (((BattleWorldChannel)(this)).CompletedTick);
					presentRemainder = 0;
					lastDeliverStamp = 0;
					return;
				}
				num = 0;
			}
		}

		private unsafe void NotePresentTick(long? lastTick, bool paused)
		{
			int num = (paused ? 5 : 1);
			BattleWorldChannel battleWorldChannel2 = default;
			long num3 = default;
			BattleWorldEventBatch battleWorldEventBatch = default;
			BattleWorldChannel battleWorldChannel = default;
			long? num2 = default;
			while (true)
			{
				BattleWorldChannel battleWorldChannel3;
				long num4;
				switch (num)
				{
				case 1:
					if (((BattleWorldChannel)(this)).DelayTicks > 0)
					{
						return;
					}
					num = 7;
					break;
				case 4:
					((BattleWorldChannel)(battleWorldChannel2)).PresentTick = (num3);
					return;
				case 7:
					num = ((!((BattleWorldChannel.BatchQueue)(committed)).TryPeek(out *(BattleWorldEventBatch*)((UIntPtr)(&battleWorldEventBatch)))) ? 0 : 8);
					break;
				case 6:
					battleWorldChannel3 = battleWorldChannel;
					num4 = Math.Max(0, ((BattleWorldEventBatch)(battleWorldEventBatch)).Tick - (1));
					goto IL_0149;
				default:
					if (lastTick.HasValue)
					{
						num = 2;
						break;
					}
					return;
				case 3:
					battleWorldChannel3 = battleWorldChannel;
					num4 = num2.GetValueOrDefault();
					goto IL_0149;
				case 2:
					((BattleWorldChannel)(this)).PresentTick = (lastTick.Value);
					return;
				case 8:
					num2 = lastTick;
					if (!num2.HasValue)
					{
						battleWorldChannel = this;
						num = 6;
					}
					else
					{
						battleWorldChannel = this;
						num = 3;
					}
					break;
				case 0:
					{
						((BattleWorldChannel)(this)).PresentTick = (((BattleWorldChannel)(this)).CompletedTick);
						return;
					}
					IL_0149:
					num3 = num4;
					battleWorldChannel2 = battleWorldChannel3;
					num = 4;
					break;
				}
			}
		}

		private void NoteBatchDepth()
		{
			((BattleWorldChannel)(this)).RaiseBatchPeak((((BattleWorldChannel.BatchQueue)(committed)).Count));
		}

		private unsafe void LogLeadSummary()
		{
			int num = 6;
			long num12 = default;
			long num5 = default;
			long num9 = default;
			int num6 = default;
			long num7 = default;
			long num4 = default;
			long num13 = default;
			long num3 = default;
			IBattleLogService battleLogService = default;
			while (true)
			{
				long num11;
				long num8;
				long num10;
				switch (num)
				{
				case 10:
					if (!leadSummaryLogged)
					{
						num = 2;
						break;
					}
					return;
				default:
					if (leadArmed)
					{
						num = 10;
						break;
					}
					return;
				case 2:
					leadSummaryLogged = (byte)(1) != 0;
					if (context == null)
					{
						return;
					}
					num = 1;
					break;
				case 8:
					num11 = num12 * (1000) / Stopwatch.Frequency;
					goto IL_0255;
				case 9:
					num8 = 0;
					goto IL_0247;
				case 4:
					num5 = num9;
					((BattleWorldSnapshotRing)(snapshots)).ReadMemory(out *(int*)((UIntPtr)(&num6)), out *(long*)((UIntPtr)(&num7)));
					num12 = resWaitTicks;
					if (resWaitSince > 0)
					{
						num = 13;
						break;
					}
					goto IL_016d;
				case 3:
					num8 = leadSum / leadSamples;
					goto IL_0247;
				case 5:
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0255;
				case 13:
					num12 += ExprUtility.Subtract((Stopwatch.GetTimestamp()), (resWaitSince));
					goto IL_016d;
				case 0:
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0239;
				case 7:
					num4 = num13;
					num = ((leadSamples > 0) ? 3 : 9);
					break;
				case 1:
					if (leadSamples > ExprUtility.Multiply((-1691519837), (0)))
					{
						num10 = leadMin;
						goto IL_0239;
					}
					num = 0;
					break;
				case 11:
					num = ((Stopwatch.Frequency > ExprUtility.Multiply((-1691519837), (0))) ? 8 : 5);
					break;
				case 12:
					{
						long num2 = num3;
						Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									return;
								case 0:
									((IBattleLogService)(battleLogService)).Info((string)(utf16ValueStringBuilder.ToString()));
									return;
								}
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("[PresentationLead] leadMin="));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((num4));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" leadAvg="));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((num5));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" leadMax="));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((leadMax));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" slots="));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((num6));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" bytes="));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((num7));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" batchPeak="));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((((BattleWorldChannel)(this)).BatchPeak));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" holds="));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((((BattlePlaybackGate)(Playback)).HoldSessions));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" holdMs="));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((((BattlePlaybackGate)(Playback)).HoldMilliseconds));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" holdTimeouts="));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((((BattlePlaybackGate)(Playback)).HoldTimeouts));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" flushPending="));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((flushPendingCount));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" resWaits="));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((resWaits));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" resWaitMs="));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((num2));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" resWaitTimeouts="));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((resWaitTimeouts));
								IBattleLogService battleLogService2 = ((BattleExecutionContext)(context)).Log;
								if (battleLogService2 == null)
								{
									battleLogService = battleLogService2;
									num = 2;
								}
								else
								{
									battleLogService = battleLogService2;
									num = 0;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0247:
					num9 = num8;
					num = 4;
					break;
					IL_0255:
					num3 = num11;
					num = 12;
					break;
					IL_0239:
					num13 = num10;
					num = 7;
					break;
					IL_016d:
					num = 11;
					break;
				}
			}
		}

		private void DiscardUncommitted()
		{
			int num = 1;
			BattleWorldEventBatch battleWorldEventBatch = default;
			while (true)
			{
				switch (num)
				{
				default:
					battleWorldEventBatch = ((BattleWorldChannel)(this)).Pending;
					if (((BattleWorldEventBatch)(battleWorldEventBatch)).IsEmpty)
					{
						return;
					}
					break;
				case 0:
					((BattleWorldChannel)(this)).DiscardBatch((BattleWorldEventBatch)(battleWorldEventBatch));
					((BattleWorldChannel)(this)).ClearUncommitted((BattleWorldEventBatch)(battleWorldEventBatch));
					return;
				}
				num = 0;
			}
		}

		private void ClearUncommitted(BattleWorldEventBatch pending)
		{
			((BattleWorldEventBatch)(pending)).Clear();
			handOffPending = (byte)(0) != 0;
			((BattleWorldChannel)(this)).PublishCompleted((tick), (commitSequence));
		}

		private unsafe void ReplayUncommitted()
		{
			int num = 0;
			BattleWorldEventBatch battleWorldEventBatch = default;
			BattleWorldEventBatch battleWorldEventBatch2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					battleWorldEventBatch = ((BattleWorldChannel)(this)).Pending;
					if (((BattleWorldEventBatch)(battleWorldEventBatch)).IsEmpty)
					{
						return;
					}
					break;
				case 1:
				{
					long num2 = tick;
					IBattleAheadReader battleAheadReader = aheadReader;
					if (battleAheadReader != null)
					{
						try
						{
							switch (0)
							{
							default:
								BattleWorldChannel.ReadAhead((IBattleAheadReader)(battleAheadReader), (BattleWorldEventBatch)(battleWorldEventBatch), (num2));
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
								((BattleWorldChannel)(this)).DropAheadReader((Exception)(ex2));
								battleAheadReader = null;
								break;
							}
							}
						}
					}
					switch (0)
					{
					default:
						replayingUncommitted = (byte)(1) != 0;
						try
						{
							switch (0)
							{
							default:
								((BattlePlaybackGate)(Playback)).Replay((BattleWorldEventBatch)(battleWorldEventBatch), (Scene)(scene), (IBattleLogService)(((BattleExecutionContext)(context)).Log));
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								replayingUncommitted = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								((BattleWorldChannel)(this)).ClearUncommitted((BattleWorldEventBatch)(battleWorldEventBatch));
								if (battleAheadReader != null)
								{
									break;
								}
								return;
							case 0:
								if (((BattleWorldChannel.BatchQueue)(committed)).TryPeek(out *(BattleWorldEventBatch*)((UIntPtr)(&battleWorldEventBatch2))))
								{
									return;
								}
								try
								{
									switch (0)
									{
									}
									((IBattleAheadReader)(battleAheadReader)).Replayed((num2));
									return;
								}
								catch (Exception ex3)
								{
									switch (0)
									{
									}
									Exception ex4 = ex3;
									((BattleWorldChannel)(this)).DropAheadReader((Exception)(ex4));
									return;
								}
							}
							num = 0;
						}
					}
				}
				}
				num = 1;
			}
		}

		private void AdvanceTick()
		{
			int num = 1;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					BattleLogicClock battleLogicClock = ((BattleClock)(((BattleExecutionContext)(context)).Clock)).Logic;
					num2 = ((BattleLogicClock)(battleLogicClock)).TickIndex + ((BattleLogicClock)(battleLogicClock)).PreBattleTickCount;
					if (num2 != lastClockTick)
					{
						break;
					}
					return;
				}
				case 0:
					lastClockTick = num2;
					tick += ExprUtility.Xor((-2097817526), (-2097817525));
					return;
				}
				num = 0;
			}
		}

		private void PublishSnapshot(long sequence)
		{
			int num2 = default;
			IBattleLogService battleLogService2 = default;
			Exception ex2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((BattleExecutionContext)(context)).IsRunning)
					{
						return;
					}
					num = 1;
					break;
				case 1:
				{
					bool flag3 = (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread ? 1 : 0) == 0;
					num2 = ((BattleWorldSnapshotRing)(snapshots)).BeginWrite(((flag3 ? ((byte)1) : ((byte)0))) != 0, (tick), (lastBatchSequence + (1)));
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					break;
				}
				case 2:
				{
					BattleWorldSnapshot battleWorldSnapshot = ((BattleWorldSnapshotRing)(snapshots))[(num2)];
					try
					{
						switch (0)
						{
						default:
						{
							BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
							try
							{
								switch (0)
								{
								default:
									((BattleWorldChannel)(this)).Extract((BattleWorldSnapshot)(battleWorldSnapshot));
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							break;
						}
						}
					}
					catch (Exception ex)
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								((IBattleLogService)(battleLogService2)).Error((string)(ZString.Concat((string)("Battle world snapshot failed: "), (Exception)(ex2))));
								break;
							case 0:
								break;
							default:
							{
								ex2 = ex;
								IBattleLogService battleLogService = ((BattleExecutionContext)(context)).Log;
								if (battleLogService == null)
								{
									battleLogService2 = battleLogService;
									num = 0;
								}
								else
								{
									battleLogService2 = battleLogService;
									num = 1;
								}
								continue;
							}
							}
							break;
						}
					}
					num = 2;
										goto __obf_state_65_0;
					__obf_state_65_0:
						((BattleWorldChannel)(this)).ResetPaceOrigin();
						goto IL_0222;
					__obf_state_65_1:
						if (((BattleWorldChannel)(this)).DelayTicks > ExprUtility.Multiply((-1691519837), (0)))
						{
							goto __obf_state_65_0;
						}
						goto IL_0222;
					__obf_state_65_default:
						{
							((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence = (sequence);
							((BattleWorldSnapshot)(battleWorldSnapshot)).Tick = (tick);
							bool flag = ((BattleWorldChannel)(this)).LogicDeciding;
							bool flag2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).DecisionState == (EBattleState)ExprUtility.Xor((-2097817526), (-2097817525));
							((BattleWorldChannel)(this)).LogicDeciding = ((flag2 ? ((byte)1) : ((byte)0))) != 0;
							if (flag && !flag2)
							{
								goto __obf_state_65_1;
							}
							goto IL_0222;
						}
					__obf_state_65_3:
						{
							((BattleWorldChannel)(this)).SetLogicLocalEditing(((((BattleWorldSnapshot)(battleWorldSnapshot)).LocalEditing ? ((byte)1) : ((byte)0))) != 0);
							((BattleWorldSnapshotRing)(snapshots)).EndWrite((num2));
							return;
						}
					IL_0222:
						goto __obf_state_65_3;


				}
				}
			}
		}

		internal BattleWorldSnapshot CopyOnMainThread()
		{
						goto __obf_state_66_default;
			__obf_state_66_1:
				if (((BattleWorldChannel)(this)).ExtractOnMainThread((BattleWorldSnapshot)(mainSnapshot)))
				{
					goto __obf_state_66_3;
				}
				return null;
			__obf_state_66_2:
				mainSnapshot = new BattleWorldSnapshot();
				goto IL_003b;
			__obf_state_66_default:
				if (mainSnapshot == null)
				{
					goto __obf_state_66_2;
				}
				goto IL_003b;
			__obf_state_66_3:
				{
					return mainSnapshot;
				}
			IL_003b:
				goto __obf_state_66_1;


		}

		private bool ExtractOnMainThread(BattleWorldSnapshot target)
		{
			int num = 1;
			Exception ex2 = default;
			IBattleLogService battleLogService = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Entity)(scene)).IsDisposed)
					{
						goto IL_001a;
					}
					try
					{
						switch (0)
						{
						default:
						{
							BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
							try
							{
								switch (0)
								{
								default:
									((BattleWorldChannel)(this)).Extract((BattleWorldSnapshot)(target));
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							break;
						}
						}
					}
					catch (Exception ex)
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							default:
								ex2 = ex;
								num = ((context != null) ? 4 : 5);
								break;
							case 2:
								num = 1;
								break;
							case 4:
							{
								IBattleLogService battleLogService2 = ((BattleExecutionContext)(context)).Log;
								if (battleLogService2 == null)
								{
									battleLogService = battleLogService2;
									num = 2;
								}
								else
								{
									battleLogService = battleLogService2;
									num = 0;
								}
								break;
							}
							case 5:
								Log.Error((string)(ZString.Concat((string)("Battle preview snapshot failed: "), (Exception)(ex2))));
								goto case 2;
							case 0:
								((IBattleLogService)(battleLogService)).Error((string)(ZString.Concat((string)("Battle world snapshot failed: "), (Exception)(ex2))));
								goto case 2;
							case 1:
								return (byte)(0) != 0;
							}
						}
					}
					return 0 switch
					{
						_ => (byte)(1) != 0, 
					};
				case 2:
					return (byte)(0) != 0;
				default:
					{
						if (scene != null)
						{
							num = 0;
							break;
						}
						goto IL_001a;
					}
					IL_001a:
					num = 2;
					break;
				}
			}
		}

		private static BattleWorldChannel PreviewChannelOf(Scene scene)
		{
			if (scene != null)
			{
				int num = 4;
				TeamComponent teamComponent = default;
				TeamComponent teamComponent2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						teamComponent = ((Entity)(scene)).GetComponent<TeamComponent>();
						if (teamComponent == null)
						{
							return null;
						}
						num = 1;
						continue;
					case 1:
						teamComponent2 = teamComponent;
						if (((TeamComponent)(teamComponent2)).PreviewChannel == null)
						{
							num = 2;
							continue;
						}
						goto IL_0034;
					case 2:
					{
						IBattleWorldOutput battleWorldOutput;
						((TeamComponent)(teamComponent2)).PreviewChannel = (IBattleWorldOutput)(battleWorldOutput = new BattleWorldChannel(null, scene));
						goto IL_0034;
					}
					case 0:
						{
							return (BattleWorldChannel)((TeamComponent)(teamComponent)).PreviewChannel;
						}
						IL_0034:
						num = 0;
						continue;
					}
					if (!((Entity)(scene)).IsDisposed)
					{
						num = 3;
						continue;
					}
					break;
				}
			}
			return null;
		}

		internal static void ClearPreviewChannel(Scene scene)
		{
			int num = 1;
			TeamComponent teamComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					teamComponent = ((Entity)(scene)).GetComponent<TeamComponent>();
					if (teamComponent != null)
					{
						break;
					}
					return;
				case 0:
					((TeamComponent)(teamComponent)).PreviewChannel = (IBattleWorldOutput)(null);
					return;
				}
				num = 0;
			}
		}

		internal static BattleWorldSnapshot CopyPreview(Scene scene)
		{
			int num = 0;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 1:
					return ((BattleWorldChannel)(battleWorldChannel)).CopyOnMainThread();
				}
				BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.PreviewChannelOf((Scene)(scene));
				if (battleWorldChannel2 == null)
				{
					battleWorldChannel = battleWorldChannel2;
					num = 2;
				}
				else
				{
					battleWorldChannel = battleWorldChannel2;
					num = 1;
				}
			}
		}

		internal static BattleWorldSnapshot CurrentPreview(Scene scene)
		{
			int num = ((scene != null) ? 0 : 8);
			BattleWorldChannel battleWorldChannel = default;
			long valueOrDefault = default;
			WorldComponent worldComponent = default;
			long? num4 = default;
			while (true)
			{
				long? num2;
				switch (num)
				{
				case 9:
					if (battleWorldChannel.previewTickCount != valueOrDefault)
					{
						num = 3;
						break;
					}
					goto IL_0090;
				case 0:
				{
					WorldComponent worldComponent2 = ((Entity)(scene)).GetComponent<WorldComponent>();
					if (worldComponent2 == null)
					{
						worldComponent = worldComponent2;
						num = 1;
					}
					else
					{
						worldComponent = worldComponent2;
						num = 10;
					}
					break;
				}
				default:
					num2 = null;
					goto IL_01c1;
				case 6:
					num = (((BattleWorldChannel)(battleWorldChannel)).ExtractOnMainThread((BattleWorldSnapshot)(battleWorldChannel.previewTickSnapshot)) ? 5 : 2);
					break;
				case 2:
					battleWorldChannel.previewTickSnapshot = null;
					return null;
				case 4:
				{
					long? num3 = num4;
					valueOrDefault = num3.GetValueOrDefault();
					if (valueOrDefault > 0)
					{
						num = 11;
						break;
					}
					return null;
				}
				case 10:
					num2 = ((WorldComponent)(worldComponent)).GetTickCount();
					goto IL_01c1;
				case 1:
					num2 = null;
					goto IL_01c1;
				case 11:
					battleWorldChannel = BattleWorldChannel.PreviewChannelOf((Scene)(scene));
					if (battleWorldChannel == null)
					{
						return null;
					}
					num = 9;
					break;
				case 3:
					battleWorldChannel.previewTickCount = valueOrDefault;
					if (battleWorldChannel.previewTickSnapshot == null)
					{
						num = 12;
						break;
					}
					goto IL_0149;
				case 12:
					battleWorldChannel.previewTickSnapshot = new BattleWorldSnapshot();
					goto IL_0149;
				case 5:
					((BattleWorldSnapshot)(battleWorldChannel.previewTickSnapshot)).Sequence = (valueOrDefault);
					((BattleWorldSnapshot)(battleWorldChannel.previewTickSnapshot)).Tick = (valueOrDefault);
					goto IL_0090;
				case 7:
					{
						return battleWorldChannel.previewTickSnapshot;
					}
					IL_0149:
					num = 6;
					break;
					IL_0090:
					num = 7;
					break;
					IL_01c1:
					num4 = num2;
					num = 4;
					break;
				}
			}
		}

		internal void RequestBonusScenes(bool enemy)
		{
			bonusSceneRequest = enemy;
		}

		internal void RequestFullNumerics(bool on)
		{
			int num = 2;
			BattleWorldChannel battleWorldChannel3 = default;
			BattleWorldChannel battleWorldChannel = default;
			int num2 = default;
			while (true)
			{
				BattleWorldChannel battleWorldChannel2;
				int num3;
				switch (num)
				{
				case 0:
					battleWorldChannel2 = battleWorldChannel3;
					num3 = -1;
					goto IL_005d;
				case 1:
					battleWorldChannel2 = battleWorldChannel3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_005d;
				case 3:
					{
						((BattleWorldChannel)(battleWorldChannel)).AddFullNumericRequests((num2));
						return;
					}
					IL_005d:
					num2 = num3;
					battleWorldChannel = battleWorldChannel2;
					num = 3;
					continue;
				}
				if (!on)
				{
					battleWorldChannel3 = this;
					num = 0;
				}
				else
				{
					battleWorldChannel3 = this;
					num = 1;
				}
			}
		}

		private void ExtractTurnDebug(BattleWorldSnapshot snapshot, Scene scene)
		{
			int num = 2;
			int num3 = default;
			BattleScriptComponent battleScriptComponent = default;
			object obj2 = default;
			Unit unit = default;
			int num2 = default;
			List<Unit> list = default;
			BattleTurnDebugSample battleTurnDebugSample = default;
			BattleTurnInfo battleTurnInfo = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 16:
					num = ((num3 >= ((BattleScriptComponent)(battleScriptComponent)).BattleTeamList.Count) ? 13 : 11);
					break;
				case 12:
					battleScriptComponent = (BattleScriptComponent)obj2;
					if (battleScriptComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_0242;
				case 17:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 10;
						break;
					}
					goto IL_0236;
				case 9:
					if (num2 < list.Count)
					{
						num = 7;
						break;
					}
					goto IL_0276;
				case 4:
					battleTurnDebugSample.Valid = (byte)(1) != 0;
					battleTurnDebugSample.Frame = ((BattleScriptComponent)(battleScriptComponent)).curFrame;
					battleTurnDebugSample.Turn = battleScriptComponent.CurTurn;
					battleTurnDebugSample.Distance = ((BattleScriptComponent)(battleScriptComponent)).GetAttackDistance();
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo((battleTurnDebugSample.Turn));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01ab;
				case 6:
					if (!((Entity)(battleScriptComponent)).IsDisposed)
					{
						num = 15;
						break;
					}
					goto IL_0242;
				case 14:
					obj = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
					goto IL_02ee;
				case 18:
					list = ((TeamEntity)(teamEntity)).TeamMember;
					if (list != null)
					{
						num = 8;
						break;
					}
					goto IL_0276;
				default:
					battleTurnDebugSample = new BattleTurnDebugSample();
					if (scene == null)
					{
						obj = null;
						goto IL_02ee;
					}
					num = 14;
					break;
				case 7:
					unit = list[num2];
					if (unit != null)
					{
						num = 17;
						break;
					}
					goto IL_0236;
				case 11:
					teamEntity = ((BattleScriptComponent)(battleScriptComponent)).BattleTeamList[num3];
					if (teamEntity != null)
					{
						num = 0;
						break;
					}
					goto IL_0276;
				case 5:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01ab;
				case 15:
					if (((BattleScriptComponent)(battleScriptComponent)).BInit)
					{
						num = 4;
						break;
					}
					goto IL_0242;
				case 1:
					((BattleWorldSnapshot)(snapshot)).TurnDebug = (BattleTurnDebugSample)(battleTurnDebugSample);
					return;
				case 8:
					num2 = 0;
					goto IL_02a7;
				case 3:
					num2 += 1;
					goto IL_02a7;
				case 0:
					if (!((Entity)(teamEntity)).IsDisposed)
					{
						num = 18;
						break;
					}
					goto IL_0276;
				case 10:
					((BattleWorldChannel)(this)).AppendTurnDebugUnit((BattleTurnDebugSample)(battleTurnDebugSample), (BattleScriptComponent)(battleScriptComponent), (TeamEntity)(teamEntity), (Unit)(unit), (BattleTurnInfo)(battleTurnInfo));
					goto IL_0236;
				case 13:
					{
						battleTurnDebugSample.Pool = BattleWorldChannel.ExtractTurnDebugPool((BattleScriptComponent)(battleScriptComponent), (BattleTurnDebugPerformPool)(new BattleTurnDebugPerformPool()));
						((BattleWorldSnapshot)(snapshot)).TurnDebug = (BattleTurnDebugSample)(battleTurnDebugSample);
						return;
					}
					IL_01ab:
					num = 16;
					break;
					IL_02a7:
					num = 9;
					break;
					IL_0276:
					num = 5;
					break;
					IL_0242:
					num = 1;
					break;
					IL_0236:
					num = 3;
					break;
					IL_02ee:
					obj2 = obj;
					num = 12;
					break;
				}
			}
		}

		private void AppendTurnDebugUnit(BattleTurnDebugSample sample, BattleScriptComponent battle, TeamEntity team, Unit unit, BattleTurnInfo currentTurn)
		{
			int num = 17;
			BattleTurnDebugUnit battleTurnDebugUnit10 = default;
			Graph graph3 = default;
			object obj4 = default;
			BattleTurnDebugUnit battleTurnDebugUnit11 = default;
			BattleTurnDebugUnit battleTurnDebugUnit = default;
			GS_PlayTimeline gS_PlayTimeline = default;
			TimelineComponent timelineComponent = default;
			BattleTurnDebugUnit battleTurnDebugUnit8 = default;
			CAttackCombo cAttackCombo = default;
			CPerformAction cPerformAction = default;
			BattleTurnDebugUnit battleTurnDebugUnit7 = default;
			CPerformAction cPerformAction2 = default;
			BattleTurnDebugUnit battleTurnDebugUnit3 = default;
			BattleTurnDebugUnit battleTurnDebugUnit4 = default;
			Timeline timeline = default;
			object obj7 = default;
			object obj6 = default;
			Graph graph2 = default;
			BattleTurnDebugUnit battleTurnDebugUnit5 = default;
			object turn = default;
			while (true)
			{
				BattleTurnDebugUnit battleTurnDebugUnit9;
				object obj;
				object obj5;
				object obj2;
				object obj3;
				switch (num)
				{
				case 20:
					if (unit == ((TeamEntity)(team)).GetCurMainMember())
					{
						num = 25;
						continue;
					}
					goto IL_0124;
				case 6:
					battleTurnDebugUnit9 = battleTurnDebugUnit10;
					obj = null;
					goto IL_050c;
				case 9:
					graph3 = (Graph)obj4;
					if (graph3 != null)
					{
						num = 1;
						continue;
					}
					goto IL_02f0;
				case 10:
					battleTurnDebugUnit9 = battleTurnDebugUnit11;
					obj = null;
					goto IL_050c;
				case 1:
					battleTurnDebugUnit.GraphId = ((Graph)(graph3)).graphId;
					battleTurnDebugUnit.GraphType = graph3.GetType().FullName;
					battleTurnDebugUnit.NodeId = ((Node)(gS_PlayTimeline)).UID;
					goto IL_02f0;
				case 4:
					obj5 = ((TimelineComponent)(timelineComponent)).ActiveTimeline;
					goto IL_0412;
				case 2:
					battleTurnDebugUnit9 = battleTurnDebugUnit8;
					obj = null;
					goto IL_050c;
				case 14:
					battleTurnDebugUnit9 = battleTurnDebugUnit10;
					obj = ((CAttackCombo)(cAttackCombo)).Name;
					goto IL_050c;
				case 5:
					obj5 = null;
					goto IL_0412;
				case 16:
					obj2 = null;
					goto IL_044a;
				case 11:
					battleTurnDebugUnit9 = battleTurnDebugUnit8;
					obj = ((CPerformAction)(cPerformAction)).Name;
					goto IL_050c;
				case 24:
				{
					BattleTurnDebugUnit battleTurnDebugUnit15 = battleTurnDebugUnit7;
					CPerformAction performDefInfo = currentTurn.performDefInfo;
					if (performDefInfo == null)
					{
						cPerformAction2 = performDefInfo;
						battleTurnDebugUnit11 = battleTurnDebugUnit15;
						num = 10;
					}
					else
					{
						cPerformAction2 = performDefInfo;
						battleTurnDebugUnit11 = battleTurnDebugUnit15;
						num = 19;
					}
					continue;
				}
				case 25:
				{
					BattleTurnDebugUnit battleTurnDebugUnit14 = battleTurnDebugUnit;
					if (!((BattleTurnInfo)(currentTurn)).bPerform)
					{
						battleTurnDebugUnit3 = battleTurnDebugUnit14;
						num = 8;
					}
					else
					{
						battleTurnDebugUnit3 = battleTurnDebugUnit14;
						num = 13;
					}
					continue;
				}
				case 22:
				{
					BattleTurnDebugUnit battleTurnDebugUnit13 = battleTurnDebugUnit4;
					CAttackCombo comboInfo = currentTurn.comboInfo;
					if (comboInfo == null)
					{
						cAttackCombo = comboInfo;
						battleTurnDebugUnit10 = battleTurnDebugUnit13;
						num = 6;
					}
					else
					{
						cAttackCombo = comboInfo;
						battleTurnDebugUnit10 = battleTurnDebugUnit13;
						num = 14;
					}
					continue;
				}
				case 23:
					battleTurnDebugUnit9 = battleTurnDebugUnit4;
					obj = null;
					goto IL_050c;
				case 21:
					timeline = (Timeline)obj7;
					if (((Unit)(unit)).Pause)
					{
						goto IL_02f0;
					}
					if (timeline == null)
					{
						obj3 = null;
						goto IL_0420;
					}
					num = 3;
					continue;
				case 15:
					gS_PlayTimeline = obj6 as GS_PlayTimeline;
					if (gS_PlayTimeline != null)
					{
						num = 0;
						continue;
					}
					goto IL_02f0;
				case 13:
				{
					BattleTurnDebugUnit battleTurnDebugUnit12 = battleTurnDebugUnit3;
					if (currentTurn.AttackerTeamID != ((TeamEntity)(team)).TeamId)
					{
						battleTurnDebugUnit7 = battleTurnDebugUnit12;
						num = 24;
					}
					else
					{
						battleTurnDebugUnit7 = battleTurnDebugUnit12;
						num = 26;
					}
					continue;
				}
				case 3:
					obj3 = ((Timeline)(timeline)).Parent;
					goto IL_0420;
				case 12:
					obj2 = ((Graph)(graph2)).rootGraph;
					goto IL_044a;
				case 0:
				{
					battleTurnDebugUnit.Skill = ((Node)(gS_PlayTimeline)).name;
					battleTurnDebugUnit.SkillFrame = ((Timeline)(timeline)).currentFrame;
					Graph graph = ((Node)(gS_PlayTimeline)).graph;
					if (graph == null)
					{
						graph2 = graph;
						num = 16;
					}
					else
					{
						graph2 = graph;
						num = 12;
					}
					continue;
				}
				case 19:
					battleTurnDebugUnit9 = battleTurnDebugUnit11;
					obj = ((CPerformAction)(cPerformAction2)).Name;
					goto IL_050c;
				case 26:
				{
					BattleTurnDebugUnit battleTurnDebugUnit6 = battleTurnDebugUnit7;
					CPerformAction performAtkInfo = currentTurn.performAtkInfo;
					if (performAtkInfo == null)
					{
						cPerformAction = performAtkInfo;
						battleTurnDebugUnit8 = battleTurnDebugUnit6;
						num = 2;
					}
					else
					{
						cPerformAction = performAtkInfo;
						battleTurnDebugUnit8 = battleTurnDebugUnit6;
						num = 11;
					}
					continue;
				}
				case 18:
					battleTurnDebugUnit5.Turn = (string)turn;
					goto IL_0124;
				case 8:
				{
					BattleTurnDebugUnit battleTurnDebugUnit2 = battleTurnDebugUnit3;
					if (currentTurn.AttackerTeamID != ((TeamEntity)(team)).TeamId)
					{
						battleTurnDebugUnit4 = battleTurnDebugUnit2;
						num = 23;
					}
					else
					{
						battleTurnDebugUnit4 = battleTurnDebugUnit2;
						num = 22;
					}
					continue;
				}
				case 7:
					{
						sample.Units.Add(battleTurnDebugUnit);
						return;
					}
					IL_0124:
					num = 7;
					continue;
					IL_050c:
					turn = obj;
					battleTurnDebugUnit5 = battleTurnDebugUnit9;
					num = 18;
					continue;
					IL_044a:
					obj4 = obj2;
					num = 9;
					continue;
					IL_0420:
					obj6 = obj3;
					num = 15;
					continue;
					IL_0412:
					obj7 = obj5;
					num = 21;
					continue;
					IL_02f0:
					if (currentTurn != null)
					{
						num = 20;
						continue;
					}
					goto IL_0124;
				}
				battleTurnDebugUnit = new BattleTurnDebugUnit
				{
					EntityId = ((Unit)(unit)).Id,
					LogicId = ((Unit)(unit)).LogicId,
					Side = ((TeamEntity)(team)).TeamId,
					Actor = ((Unit)(unit)).Name(),
					Input = Log.GetLogState((LogKey.InputKey((((Unit)(unit)).Id)))),
					State = Log.GetLogState((LogKey.StateKey((((Unit)(unit)).Id)))),
					Token = Log.GetLogState((LogKey.TokenKey((((Unit)(unit)).Id)))),
					Skill = null,
					SkillFrame = -1,
					GraphId = 0,
					GraphType = null,
					NodeId = null,
					Turn = null
				};
				TimelineComponent timelineComponent2 = ((Entity)(unit)).GetComponent<TimelineComponent>();
				if (timelineComponent2 == null)
				{
					timelineComponent = timelineComponent2;
					num = 5;
				}
				else
				{
					timelineComponent = timelineComponent2;
					num = 4;
				}
			}
		}

		private static BattleTurnDebugPerformPool ExtractTurnDebugPool(BattleScriptComponent battle, BattleTurnDebugPerformPool pool)
		{
			int num = 8;
			PerformTrigger performTrigger = default;
			BattleTurnDebugPerformPool battleTurnDebugPerformPool = default;
			Unit unit = default;
			List<EPerformType> valueList = default;
			int num3 = default;
			PerformBPTrigger performBPTrigger = default;
			int num7 = default;
			int num5 = default;
			Unit unit3 = default;
			BattleScriptComponent battleScriptComponent2 = default;
			BattleTurnDebugPerformPool battleTurnDebugPerformPool6 = default;
			CAttackCombo cAttackCombo = default;
			int num10 = default;
			BattleTurnInfo battleTurnInfo = default;
			int num12 = default;
			List<PerformTrigger> performTriggerList = default;
			BattleTurnDebugPerformPool battleTurnDebugPerformPool5 = default;
			object scheduledAction = default;
			List<PerformBPTrigger> performTriggerList_BP = default;
			int num2 = default;
			BattleTurnDebugPerformPool battleTurnDebugPerformPool7 = default;
			int hasScheduledTurn = default;
			BattleScriptComponent battleScriptComponent3 = default;
			Unit unit4 = default;
			int num9 = default;
			int num8 = default;
			object obj2 = default;
			BattleTurnDebugPerformPool battleTurnDebugPerformPool4 = default;
			object obj4 = default;
			while (true)
			{
				BattleTurnDebugPerformPool battleTurnDebugPerformPool2;
				int num11;
				BattleTurnDebugPerformPool battleTurnDebugPerformPool8;
				object obj5;
				BattleTurnDebugPerformPool battleTurnDebugPerformPool3;
				object obj3;
				BattleScriptComponent battleScriptComponent;
				Unit unit2;
				int num4;
				int num6;
				object obj;
				switch (num)
				{
				case 0:
				{
					BattleTurnDebugPerformEntry battleTurnDebugPerformEntry2 = BattleWorldChannel.TurnDebugEntryOf((BattleScriptComponent)(battle), (Unit)(((BattleScriptComponent)(battle)).GetUnitByID((performTrigger.unitID))), (EPerformType)((int)performTrigger.value), (performTrigger.regID), (CPerformActionPriority)(performTrigger.conf), (string)("注册暂存"));
					battleTurnDebugPerformEntry2.BoundTurn = performTrigger.turnNum;
					battleTurnDebugPerformEntry2.ContinueRequested = performTrigger.bContinue;
					pool.Pending.Add(battleTurnDebugPerformEntry2);
					goto IL_01ad;
				}
				case 22:
					battleTurnDebugPerformPool2 = battleTurnDebugPerformPool;
					num11 = 0;
					goto IL_04db;
				case 26:
				{
					Unit unit5 = unit;
					EPerformType ePerformType = valueList[num3];
					int regID = performBPTrigger.regID;
					if (unit != null)
					{
						num7 = regID;
						num5 = (int)ePerformType;
						unit3 = unit5;
						battleScriptComponent2 = battle;
						num = 4;
					}
					else
					{
						num7 = regID;
						num5 = (int)ePerformType;
						unit3 = unit5;
						battleScriptComponent2 = battle;
						num = 13;
					}
					break;
				}
				case 14:
					battleTurnDebugPerformPool8 = battleTurnDebugPerformPool6;
					obj5 = ((CAttackCombo)(cAttackCombo)).Name;
					goto IL_050b;
				case 24:
				{
					BattleTurnInfo battleTurnInfo2 = battle.turnList[num10];
					pool.ScheduledIsPerform = ((BattleTurnInfo)(battleTurnInfo2)).bPerform;
					pool.Scheduled = BattleWorldChannel.TurnDebugEntryOf((BattleScriptComponent)(battle), (BattleTurnInfo)(battleTurnInfo2), (string)("已排定"));
					CAttackCombo comboInfo = battleTurnInfo2.comboInfo;
					if (comboInfo == null)
					{
						cAttackCombo = comboInfo;
						battleTurnDebugPerformPool6 = pool;
						num = 27;
					}
					else
					{
						cAttackCombo = comboInfo;
						battleTurnDebugPerformPool6 = pool;
						num = 14;
					}
					break;
				}
				case 3:
					battleTurnDebugPerformPool2 = battleTurnDebugPerformPool;
					num11 = ((num10 < battle.turnList.Count) ? 1 : 0);
					goto IL_04db;
				case 17:
					pool.Executing = BattleWorldChannel.TurnDebugEntryOf((BattleScriptComponent)(battle), (BattleTurnInfo)(battleTurnInfo), (string)("执行中"));
					goto IL_02d6;
				case 25:
					battleTurnInfo = ((BattleScriptComponent)(battle)).GetTurnInfo((battle.CurTurn));
					if (battleTurnInfo != null)
					{
						num = 23;
						break;
					}
					goto IL_02d6;
				case 20:
					num12 = ExprUtility.Add((num12), (1));
					goto IL_010c;
				case 6:
					performTrigger = performTriggerList[num12];
					if (performTrigger != null)
					{
						num = 0;
						break;
					}
					goto IL_01ad;
				case 11:
					battleTurnDebugPerformPool5.ScheduledAction = (string)scheduledAction;
					goto IL_025e;
				case 1:
					performTriggerList_BP = battle.PerformTriggerList_BP;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0361;
				case 16:
					performTriggerList = battle.PerformTriggerList;
					num12 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_010c;
				case 19:
					battleTurnDebugPerformPool7.HasScheduledTurn = (byte)hasScheduledTurn != 0;
					if (pool.HasScheduledTurn)
					{
						num = 24;
						break;
					}
					goto IL_025e;
				case 28:
					num = ((num12 >= performTriggerList.Count) ? 1 : 6);
					break;
				case 27:
					battleTurnDebugPerformPool8 = battleTurnDebugPerformPool6;
					obj5 = null;
					goto IL_050b;
				case 12:
				{
					BattleTurnDebugPerformEntry battleTurnDebugPerformEntry = BattleWorldChannel.TurnDebugEntryOf((BattleScriptComponent)(battleScriptComponent3), (Unit)(unit4), (EPerformType)(num9), (num8), (CPerformActionPriority)(obj2), (string)("BattlePoint 待检查"));
					battleTurnDebugPerformEntry.BattlePoint = (byte)(1) != 0;
					pool.Pending.Add(battleTurnDebugPerformEntry);
					num3 += 1;
					goto IL_02e2;
				}
				case 15:
					performBPTrigger = performTriggerList_BP[num2];
					valueList = performBPTrigger.valueList;
					if (valueList != null)
					{
						num = 9;
						break;
					}
					goto IL_0118;
				case 21:
					if (num3 >= valueList.Count)
					{
						goto IL_0118;
					}
					num = 26;
					break;
				case 5:
					battleTurnDebugPerformPool3 = battleTurnDebugPerformPool5;
					obj3 = "普通行动";
					goto IL_052b;
				case 7:
					battleTurnDebugPerformPool3 = battleTurnDebugPerformPool4;
					obj3 = obj4;
					if (obj3 == null)
					{
						scheduledAction = obj3;
						battleTurnDebugPerformPool5 = battleTurnDebugPerformPool3;
						num = 5;
						break;
					}
					goto IL_052b;
				case 23:
					if (battleTurnInfo.bAtkStart)
					{
						num = 18;
						break;
					}
					goto IL_02d6;
				default:
					num10 = (pool.NextTurn = ((BattleScriptComponent)(battle)).GetNextUnusedTurn());
					if (num10 >= 0)
					{
						battleTurnDebugPerformPool = pool;
						num = 3;
					}
					else
					{
						battleTurnDebugPerformPool = pool;
						num = 22;
					}
					break;
				case 13:
					battleScriptComponent = battleScriptComponent2;
					unit2 = unit3;
					num4 = num5;
					num6 = num7;
					obj = null;
					goto IL_0563;
				case 4:
					battleScriptComponent = battleScriptComponent2;
					unit2 = unit3;
					num4 = num5;
					num6 = num7;
					obj = BattleScriptComponentSystem.GetPerformActionPriority((Unit)(unit), (EPerformType)((int)valueList[num3]));
					goto IL_0563;
				case 9:
					unit = ((BattleScriptComponent)(battle)).GetUnitByID((performBPTrigger.unitID));
					num3 = 0;
					goto IL_02e2;
				case 2:
					if (num2 < performTriggerList_BP.Count)
					{
						num = 15;
						break;
					}
					return pool;
				case 10:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0361;
				case 18:
					{
						if (!battleTurnInfo.bEnd)
						{
							num = 17;
							break;
						}
						goto IL_02d6;
					}
					IL_010c:
					num = 28;
					break;
					IL_01ad:
					num = 20;
					break;
					IL_0563:
					obj2 = obj;
					num8 = num6;
					num9 = num4;
					unit4 = unit2;
					battleScriptComponent3 = battleScriptComponent;
					num = 12;
					break;
					IL_02d6:
					num = 16;
					break;
					IL_052b:
					scheduledAction = obj3;
					battleTurnDebugPerformPool5 = battleTurnDebugPerformPool3;
					num = 11;
					break;
					IL_04db:
					hasScheduledTurn = num11;
					battleTurnDebugPerformPool7 = battleTurnDebugPerformPool2;
					num = 19;
					break;
					IL_0118:
					num = 10;
					break;
					IL_02e2:
					num = 21;
					break;
					IL_050b:
					obj4 = obj5;
					battleTurnDebugPerformPool4 = battleTurnDebugPerformPool8;
					num = 7;
					break;
					IL_0361:
					num = 2;
					break;
					IL_025e:
					num = 25;
					break;
				}
			}
		}

		private static BattleTurnDebugPerformEntry TurnDebugEntryOf(BattleScriptComponent battle, BattleTurnInfo turn, string source)
		{
			int num = ((turn == null) ? 2 : 5);
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					if (num2 == 0)
					{
						num = 1;
						break;
					}
					goto IL_0028;
				default:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a3;
				case 5:
					num3 = (((((BattleTurnInfo)(turn)).bPerform ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00a3;
				case 1:
					if (turn.PerformInfo != null)
					{
						num = 0;
						break;
					}
					goto IL_0028;
				case 0:
					if (turn.PerformAtker == null)
					{
						goto IL_0028;
					}
					num = 4;
					break;
				case 4:
					{
						BattleTurnDebugPerformEntry battleTurnDebugPerformEntry = BattleWorldChannel.TurnDebugEntryOf((BattleScriptComponent)(battle), (Unit)(turn.PerformAtker), (EPerformType)((int)((CPerform)(turn.PerformInfo)).Type), (turn.performRegID), (CPerformActionPriority)(BattleScriptComponentSystem.GetPerformActionPriority((Unit)(turn.PerformAtker), (EPerformType)((int)((CPerform)(turn.PerformInfo)).Type))), (string)(source));
						battleTurnDebugPerformEntry.ContinueRequested = turn.bContinue;
						return battleTurnDebugPerformEntry;
					}
					IL_0028:
					return null;
					IL_00a3:
					num2 = num3;
					num = 3;
					break;
				}
			}
		}

		private static BattleTurnDebugPerformEntry TurnDebugEntryOf(BattleScriptComponent battle, Unit unit, EPerformType type, int regId, CPerformActionPriority config, string source)
		{
			int num = 19;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry21 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry20 = default;
			CPerform cPerform2 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry8 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry7 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry31 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry30 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry37 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry39 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry16 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry15 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry23 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry24 = default;
			int mustContinue = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry25 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry26 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry12 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry14 = default;
			object obj2 = default;
			object name = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry57 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry56 = default;
			int unitId = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry49 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry47 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry42 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry41 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry50 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry51 = default;
			object obj6 = default;
			object actor = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry6 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry5 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry28 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry29 = default;
			int priority = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry18 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry19 = default;
			int side = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry2 = default;
			BattleTurnDebugPerformEntry battleTurnDebugPerformEntry3 = default;
			int configOwner = default;
			while (true)
			{
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry32;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry33;
				object obj3;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry9;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry10;
				int num2;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry52;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry53;
				int num5;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry36;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry38;
				int num4;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry11;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry13;
				object obj;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry54;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry55;
				int num6;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry46;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry48;
				object obj5;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry44;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry45;
				object obj4;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry34;
				BattleTurnDebugPerformEntry battleTurnDebugPerformEntry35;
				int num3;
				switch (num)
				{
				case 6:
					battleTurnDebugPerformEntry32 = battleTurnDebugPerformEntry21;
					battleTurnDebugPerformEntry33 = battleTurnDebugPerformEntry20;
					obj3 = ((CPerform)(cPerform2)).Name;
					goto IL_0386;
				case 14:
					battleTurnDebugPerformEntry9 = battleTurnDebugPerformEntry8;
					battleTurnDebugPerformEntry10 = battleTurnDebugPerformEntry7;
					num2 = -1;
					goto IL_0353;
				case 4:
					battleTurnDebugPerformEntry52 = battleTurnDebugPerformEntry31;
					battleTurnDebugPerformEntry53 = battleTurnDebugPerformEntry30;
					num5 = 0;
					goto IL_0406;
				case 12:
					battleTurnDebugPerformEntry36 = battleTurnDebugPerformEntry37;
					battleTurnDebugPerformEntry38 = battleTurnDebugPerformEntry39;
					num4 = 0;
					goto IL_03d7;
				case 8:
					battleTurnDebugPerformEntry11 = battleTurnDebugPerformEntry16;
					battleTurnDebugPerformEntry13 = battleTurnDebugPerformEntry15;
					obj = type.ToString();
					goto IL_03a8;
				case 7:
				{
					BattleTurnDebugPerformEntry battleTurnDebugPerformEntry22 = battleTurnDebugPerformEntry23;
					battleTurnDebugPerformEntry24.MustContinue = (byte)mustContinue != 0;
					battleTurnDebugPerformEntry22.HasConfig = config != null;
					if (config == null)
					{
						battleTurnDebugPerformEntry25 = battleTurnDebugPerformEntry22;
						battleTurnDebugPerformEntry26 = battleTurnDebugPerformEntry22;
						num = 9;
					}
					else
					{
						battleTurnDebugPerformEntry25 = battleTurnDebugPerformEntry22;
						battleTurnDebugPerformEntry26 = battleTurnDebugPerformEntry22;
						num = 11;
					}
					break;
				}
				case 22:
					battleTurnDebugPerformEntry11 = battleTurnDebugPerformEntry12;
					battleTurnDebugPerformEntry13 = battleTurnDebugPerformEntry14;
					obj = obj2;
					if (obj == null)
					{
						name = obj;
						battleTurnDebugPerformEntry15 = battleTurnDebugPerformEntry13;
						battleTurnDebugPerformEntry16 = battleTurnDebugPerformEntry11;
						num = 8;
						break;
					}
					goto IL_03a8;
				case 15:
					battleTurnDebugPerformEntry9 = battleTurnDebugPerformEntry8;
					battleTurnDebugPerformEntry10 = battleTurnDebugPerformEntry7;
					num2 = ((TeamEntity)(((BattleScriptComponent)(battle)).GetTeam((Unit)(unit)))).TeamId;
					goto IL_0353;
				case 23:
				{
					BattleTurnDebugPerformEntry battleTurnDebugPerformEntry58 = battleTurnDebugPerformEntry57;
					battleTurnDebugPerformEntry56.UnitId = unitId;
					if (unit == null)
					{
						battleTurnDebugPerformEntry49 = battleTurnDebugPerformEntry58;
						battleTurnDebugPerformEntry47 = battleTurnDebugPerformEntry58;
						num = 13;
					}
					else
					{
						battleTurnDebugPerformEntry49 = battleTurnDebugPerformEntry58;
						battleTurnDebugPerformEntry47 = battleTurnDebugPerformEntry58;
						num = 20;
					}
					break;
				}
				case 10:
					battleTurnDebugPerformEntry52 = battleTurnDebugPerformEntry31;
					battleTurnDebugPerformEntry53 = battleTurnDebugPerformEntry30;
					num5 = (((CPerformActionPriority)(config)).BMustContinue ? 1 : 0);
					goto IL_0406;
				case 17:
					battleTurnDebugPerformEntry54 = battleTurnDebugPerformEntry42;
					battleTurnDebugPerformEntry55 = battleTurnDebugPerformEntry41;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02d4;
				case 0:
					battleTurnDebugPerformEntry32 = battleTurnDebugPerformEntry21;
					battleTurnDebugPerformEntry33 = battleTurnDebugPerformEntry20;
					obj3 = null;
					goto IL_0386;
				case 20:
					battleTurnDebugPerformEntry46 = battleTurnDebugPerformEntry47;
					battleTurnDebugPerformEntry48 = battleTurnDebugPerformEntry49;
					obj5 = ((Unit)(unit)).Name();
					goto IL_0302;
				case 2:
					battleTurnDebugPerformEntry54 = battleTurnDebugPerformEntry42;
					battleTurnDebugPerformEntry55 = battleTurnDebugPerformEntry41;
					num6 = ((Unit)(unit)).LogicId;
					goto IL_02d4;
				case 5:
					battleTurnDebugPerformEntry44 = battleTurnDebugPerformEntry50;
					battleTurnDebugPerformEntry45 = battleTurnDebugPerformEntry51;
					obj4 = obj6;
					if (obj4 == null)
					{
						actor = obj4;
						battleTurnDebugPerformEntry6 = battleTurnDebugPerformEntry45;
						battleTurnDebugPerformEntry5 = battleTurnDebugPerformEntry44;
						num = 21;
						break;
					}
					goto IL_0324;
				case 13:
					battleTurnDebugPerformEntry46 = battleTurnDebugPerformEntry47;
					battleTurnDebugPerformEntry48 = battleTurnDebugPerformEntry49;
					obj5 = null;
					goto IL_0302;
				case 21:
					battleTurnDebugPerformEntry44 = battleTurnDebugPerformEntry5;
					battleTurnDebugPerformEntry45 = battleTurnDebugPerformEntry6;
					obj4 = "角色未记录";
					goto IL_0324;
				case 11:
					battleTurnDebugPerformEntry34 = battleTurnDebugPerformEntry26;
					battleTurnDebugPerformEntry35 = battleTurnDebugPerformEntry25;
					num3 = ((CPerformActionPriority)(config)).OwnerID;
					goto IL_0435;
				case 25:
				{
					BattleTurnDebugPerformEntry battleTurnDebugPerformEntry43 = battleTurnDebugPerformEntry16;
					battleTurnDebugPerformEntry15.Name = (string)name;
					if (config == null)
					{
						battleTurnDebugPerformEntry39 = battleTurnDebugPerformEntry43;
						battleTurnDebugPerformEntry37 = battleTurnDebugPerformEntry43;
						num = 12;
					}
					else
					{
						battleTurnDebugPerformEntry39 = battleTurnDebugPerformEntry43;
						battleTurnDebugPerformEntry37 = battleTurnDebugPerformEntry43;
						num = 18;
					}
					break;
				}
				default:
				{
					BattleTurnDebugPerformEntry battleTurnDebugPerformEntry40 = new BattleTurnDebugPerformEntry
					{
						RegId = regId
					};
					if (unit == null)
					{
						battleTurnDebugPerformEntry41 = battleTurnDebugPerformEntry40;
						battleTurnDebugPerformEntry42 = battleTurnDebugPerformEntry40;
						num = 17;
					}
					else
					{
						battleTurnDebugPerformEntry41 = battleTurnDebugPerformEntry40;
						battleTurnDebugPerformEntry42 = battleTurnDebugPerformEntry40;
						num = 2;
					}
					break;
				}
				case 18:
					battleTurnDebugPerformEntry36 = battleTurnDebugPerformEntry37;
					battleTurnDebugPerformEntry38 = battleTurnDebugPerformEntry39;
					num4 = ((CPerformActionPriority)(config)).Priority;
					goto IL_03d7;
				case 9:
					battleTurnDebugPerformEntry34 = battleTurnDebugPerformEntry26;
					battleTurnDebugPerformEntry35 = battleTurnDebugPerformEntry25;
					num3 = 0;
					goto IL_0435;
				case 16:
				{
					BattleTurnDebugPerformEntry battleTurnDebugPerformEntry27 = battleTurnDebugPerformEntry28;
					battleTurnDebugPerformEntry29.Priority = priority;
					if (config == null)
					{
						battleTurnDebugPerformEntry30 = battleTurnDebugPerformEntry27;
						battleTurnDebugPerformEntry31 = battleTurnDebugPerformEntry27;
						num = 4;
					}
					else
					{
						battleTurnDebugPerformEntry30 = battleTurnDebugPerformEntry27;
						battleTurnDebugPerformEntry31 = battleTurnDebugPerformEntry27;
						num = 10;
					}
					break;
				}
				case 3:
				{
					BattleTurnDebugPerformEntry battleTurnDebugPerformEntry17 = battleTurnDebugPerformEntry18;
					battleTurnDebugPerformEntry19.Side = side;
					battleTurnDebugPerformEntry17.Type = (int)type;
					CPerform cPerform = ((TbPerform)(((Tables)(CfgManager.tables)).TbPerform)).GetOrDefault((EPerformType)((int)type));
					if (cPerform == null)
					{
						cPerform2 = cPerform;
						battleTurnDebugPerformEntry20 = battleTurnDebugPerformEntry17;
						battleTurnDebugPerformEntry21 = battleTurnDebugPerformEntry17;
						num = 0;
					}
					else
					{
						cPerform2 = cPerform;
						battleTurnDebugPerformEntry20 = battleTurnDebugPerformEntry17;
						battleTurnDebugPerformEntry21 = battleTurnDebugPerformEntry17;
						num = 6;
					}
					break;
				}
				case 24:
				{
					BattleTurnDebugPerformEntry battleTurnDebugPerformEntry4 = battleTurnDebugPerformEntry5;
					battleTurnDebugPerformEntry6.Actor = (string)actor;
					if (unit != null)
					{
						battleTurnDebugPerformEntry7 = battleTurnDebugPerformEntry4;
						battleTurnDebugPerformEntry8 = battleTurnDebugPerformEntry4;
						num = 15;
					}
					else
					{
						battleTurnDebugPerformEntry7 = battleTurnDebugPerformEntry4;
						battleTurnDebugPerformEntry8 = battleTurnDebugPerformEntry4;
						num = 14;
					}
					break;
				}
				case 1:
					{
						BattleTurnDebugPerformEntry battleTurnDebugPerformEntry = battleTurnDebugPerformEntry2;
						battleTurnDebugPerformEntry3.ConfigOwner = configOwner;
						battleTurnDebugPerformEntry.Source = source;
						battleTurnDebugPerformEntry.BoundTurn = -1;
						return battleTurnDebugPerformEntry;
					}
					IL_0353:
					side = num2;
					battleTurnDebugPerformEntry19 = battleTurnDebugPerformEntry10;
					battleTurnDebugPerformEntry18 = battleTurnDebugPerformEntry9;
					num = 3;
					break;
					IL_0386:
					obj2 = obj3;
					battleTurnDebugPerformEntry14 = battleTurnDebugPerformEntry33;
					battleTurnDebugPerformEntry12 = battleTurnDebugPerformEntry32;
					num = 22;
					break;
					IL_03a8:
					name = obj;
					battleTurnDebugPerformEntry15 = battleTurnDebugPerformEntry13;
					battleTurnDebugPerformEntry16 = battleTurnDebugPerformEntry11;
					num = 25;
					break;
					IL_03d7:
					priority = num4;
					battleTurnDebugPerformEntry29 = battleTurnDebugPerformEntry38;
					battleTurnDebugPerformEntry28 = battleTurnDebugPerformEntry36;
					num = 16;
					break;
					IL_0435:
					configOwner = num3;
					battleTurnDebugPerformEntry3 = battleTurnDebugPerformEntry35;
					battleTurnDebugPerformEntry2 = battleTurnDebugPerformEntry34;
					num = 1;
					break;
					IL_0324:
					actor = obj4;
					battleTurnDebugPerformEntry6 = battleTurnDebugPerformEntry45;
					battleTurnDebugPerformEntry5 = battleTurnDebugPerformEntry44;
					num = 24;
					break;
					IL_0302:
					obj6 = obj5;
					battleTurnDebugPerformEntry51 = battleTurnDebugPerformEntry48;
					battleTurnDebugPerformEntry50 = battleTurnDebugPerformEntry46;
					num = 5;
					break;
					IL_02d4:
					unitId = num6;
					battleTurnDebugPerformEntry56 = battleTurnDebugPerformEntry55;
					battleTurnDebugPerformEntry57 = battleTurnDebugPerformEntry54;
					num = 23;
					break;
					IL_0406:
					mustContinue = num5;
					battleTurnDebugPerformEntry24 = battleTurnDebugPerformEntry53;
					battleTurnDebugPerformEntry23 = battleTurnDebugPerformEntry52;
					num = 7;
					break;
				}
			}
		}

		public void MarkTeamDataChanged(int teamId)
		{
			teamDataVersion += 1;
		}

		private unsafe void Extract(BattleWorldSnapshot snapshot)
		{
			int num = 14;
			BattleWorldSnapshot battleWorldSnapshot6 = default;
			BattlePlayerComponent battlePlayerComponent = default;
			BattleScriptComponent battleScriptComponent = default;
			BattleWorldSnapshot battleWorldSnapshot4 = default;
			int num18 = default;
			TeamComponent teamComponent = default;
			UnitComponent unitComponent = default;
			BattleStatisticComponent battleStatisticComponent = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num16 = default;
			ref BattleWorldUnit reference31 = default;
			int silenced = default;
			BuffComponent buffComponent = default;
			ref BattleWorldUnit reference2 = default;
			NumericComponent numericComponent = default;
			Unit unit = default;
			ref BattleWorldUnit reference6 = default;
			ref BattleWorldUnit reference22 = default;
			ref BattleWorldUnit reference35 = default;
			int rootLogicId = default;
			ref BattleWorldUnit reference4 = default;
			UnitTimeComponent unitTimeComponent = default;
			ref BattleWorldUnit reference15 = default;
			ref BattleWorldUnit reference24 = default;
			Timeline timeline = default;
			ref BattleWorldUnit reference7 = default;
			int hasAttackVals = default;
			ref BattleWorldUnit reference9 = default;
			ref BattleWorldUnit reference11 = default;
			Unit unit2 = default;
			TimelineComponent timelineComponent = default;
			ref BattleWorldUnit reference40 = default;
			FP fixedTime = default;
			ref BattleWorldUnit reference19 = default;
			ref BattleWorldUnit reference41 = default;
			int numericStart = default;
			ref BattleWorldUnit reference38 = default;
			ref BattleWorldUnit reference29 = default;
			FP timelineTime = default;
			bool flag = default;
			ref BattleWorldUnit reference28 = default;
			ref BattleWorldUnit reference33 = default;
			object timeline2 = default;
			object obj2 = default;
			int num9 = default;
			ref BattleWorldUnit reference25 = default;
			FP attrTotalScore = default;
			Unit unit3 = default;
			ref BattleWorldUnit reference12 = default;
			int parentLogicId = default;
			ref BattleWorldUnit reference = default;
			int timelinePaused = default;
			ref BattleWorldUnit reference48 = default;
			ref BattleWorldUnit reference47 = default;
			int parentLogicId2 = default;
			KeyValuePair<Unit, int> current = default;
			Unit key = default;
			Unit unit4 = default;
			ref BattleWorldUnit reference46 = default;
			ref BattleWorldUnit reference44 = default;
			while (true)
			{
				BattleWorldSnapshot battleWorldSnapshot5;
				int num19;
				BattleWorldSnapshot battleWorldSnapshot3;
				int num17;
				switch (num)
				{
				case 2:
					battleWorldSnapshot5 = battleWorldSnapshot6;
					num19 = (((BattlePlayerComponent)(battlePlayerComponent)).OpEnd ? 1 : 0);
					goto IL_036c;
				case 3:
					((BattleWorldSnapshot)(snapshot)).FrameIndex = (((BattlePlayerComponent)(battlePlayerComponent)).FrameIndex);
					((BattleWorldSnapshot)(snapshot)).RoundBattleTick = (((BattlePlayerComponent)(battlePlayerComponent)).RoundBattleTick);
					((BattleWorldSnapshot)(snapshot)).WinGroup = (((BattlePlayerComponent)(battlePlayerComponent)).winGroup);
					((BattleWorldSnapshot)(snapshot)).TacticChangeIndex = (((BattlePlayerComponent)(battlePlayerComponent)).TacticChangeIndex);
					((BattleWorldSnapshot)(snapshot)).RoundBegin = ((((BattlePlayerComponent)(battlePlayerComponent)).RoundBegin ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).ControlBegin = ((((BattlePlayerComponent)(battlePlayerComponent)).ControlBegin ? ((byte)1) : ((byte)0))) != 0;
					goto IL_01ab;
				case 1:
					if (((Entity)(battleScriptComponent)).IsDisposed)
					{
						battleScriptComponent = null;
					}
					goto IL_0220;
				case 16:
					battleScriptComponent = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_0220;
				default:
					((BattleWorldSnapshot)(snapshot)).Clear();
					((BattleWorldChannel)(this)).EnsureNumericMap();
					if (((BattleWorldChannel)(this)).FullNumericRequests > 0)
					{
						num = 6;
						continue;
					}
					goto IL_01fc;
				case 15:
					((BattleWorldSnapshot)(battleWorldSnapshot4)).Paused = (((byte)num18)) != 0;
					battlePlayerComponent = ((Entity)(scene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent != null)
					{
						battleWorldSnapshot6 = snapshot;
						num = 2;
					}
					else
					{
						battleWorldSnapshot6 = snapshot;
						num = 8;
					}
					continue;
				case 12:
					teamComponent = ((Entity)(scene)).GetComponent<TeamComponent>();
					unitComponent = ((Entity)(scene)).GetComponent<UnitComponent>();
					if (unitComponent != null)
					{
						num = 5;
						continue;
					}
					break;
				case 6:
					if (fullNumericIds != null)
					{
						num = 17;
						continue;
					}
					goto IL_01fc;
				case 17:
					activeNumericIds = fullNumericIds;
					((BattleWorldSnapshot)(snapshot)).BindNumericMap((fullNumericSlot));
					goto IL_00f6;
				case 11:
					activeNumericIds = numericIds;
					((BattleWorldSnapshot)(snapshot)).BindNumericMap((numericSlot));
					goto IL_00f6;
				case 4:
					battleStatisticComponent = ((Entity)(scene)).GetComponent<BattleStatisticComponent>();
					if (battleStatisticComponent != null)
					{
						num = 13;
						continue;
					}
					goto IL_0214;
				case 13:
					if (((Entity)(battleStatisticComponent)).IsDisposed)
					{
						battleStatisticComponent = null;
					}
					goto IL_0214;
				case 8:
					battleWorldSnapshot5 = battleWorldSnapshot6;
					num19 = 0;
					goto IL_036c;
				case 10:
					battleWorldSnapshot3 = battleWorldSnapshot2;
					num17 = 0;
					goto IL_0340;
				case 9:
					battleWorldSnapshot3 = battleWorldSnapshot2;
					num17 = (((BattleExecutionContext)(context)).IsPaused ? 1 : 0);
					goto IL_0340;
				case 7:
					if (context != null)
					{
						battleWorldSnapshot2 = snapshot;
						num = 9;
					}
					else
					{
						battleWorldSnapshot2 = snapshot;
						num = 10;
					}
					continue;
				case 0:
					((BattleWorldSnapshot)(battleWorldSnapshot)).OpEnd = (((byte)num16)) != 0;
					if (battlePlayerComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_01ab;
				case 5:
					{
						DeterministicDictionary<int, Unit>.ValueEnumerator enumerator = ((DeterministicDictionary<int, Unit>)(((UnitComponent)(unitComponent)).AllUnits)).Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0a09:
								num = 43;
								while (true)
								{
									ref BattleWorldUnit reference16;
									ref BattleWorldUnit reference21;
									ref BattleWorldUnit reference26;
									FP fP2;
									int num10;
									ref BattleWorldUnit reference14;
									int num5;
									ref BattleWorldUnit reference30;
									FP fP3;
									ref BattleWorldUnit reference23;
									FP fP;
									ref BattleWorldUnit reference13;
									int num4;
									object obj;
									ref BattleWorldUnit reference5;
									int num2;
									ref BattleWorldUnit reference8;
									int num3;
									ref BattleWorldUnit reference32;
									ref BattleWorldUnit reference37;
									int num11;
									ref BattleWorldUnit reference36;
									object obj3;
									ref BattleWorldUnit reference18;
									int num8;
									ref BattleWorldUnit reference20;
									switch (num)
									{
									case 8:
									{
										reference31.Silenced = (byte)silenced != 0;
										int num14 = ((BattleWorldSnapshot)(snapshot)).LogicBuffCount;
										BattleWorldChannel.AppendLogicBuffs((BattleWorldSnapshot)(snapshot), (BuffComponent)(buffComponent));
										reference2.LogicBuffStart = num14;
										reference2.LogicBuffCount = ExprUtility.Subtract((((BattleWorldSnapshot)(snapshot)).LogicBuffCount), (num14));
										numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
										BattleWorldChannel.ReadNumeric((NumericComponent)(numericComponent), (ENumericId)(2), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref reference2.Guard)), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref reference2.GuardMax)));
										ref BattleWorldUnit reference42 = ref reference2;
										FP fP4 = BattleWorldChannel.ReadFinal((NumericComponent)(numericComponent), (ENumericId)(202));
										reference42.FormState = ((FP*)((nint)(&fP4)))->AsInt();
										BattleWorldChannel.ReadMana((NumericComponent)(numericComponent), ref *(BattleWorldUnit*)((UIntPtr)Unsafe.AsPointer(ref reference2)));
										reference2.ForceBackStage = BattleWorldChannel.ReadFinal((NumericComponent)(numericComponent), (ENumericId)(160));
										reference2.FocusVal = BattleWorldChannel.ReadFinal((NumericComponent)(numericComponent), (ENumericId)(110));
										reference2.CrushVal = BattleWorldChannel.ReadFinal((NumericComponent)(numericComponent), (ENumericId)(116));
										reference2.DodgeVal = BattleWorldChannel.ReadFinal((NumericComponent)(numericComponent), (ENumericId)(112));
										reference2.BlockVal = BattleWorldChannel.ReadFinal((NumericComponent)(numericComponent), (ENumericId)(114));
										reference16 = ref reference2;
										if (BattleWorldChannel.NumericOf((NumericComponent)(numericComponent), (ENumericId)(110)) != null)
										{
											reference6 = ref reference16;
											num = 11;
											continue;
										}
										goto IL_0e1e;
									}
									case 15:
										reference21 = ref reference22;
										if (((Entity)(numericComponent)).IsDisposed)
										{
											goto IL_0e84;
										}
										reference22 = ref reference21;
										num = 32;
										continue;
									case 11:
										reference16 = ref reference6;
										if (BattleWorldChannel.NumericOf((NumericComponent)(numericComponent), (ENumericId)(116)) != null)
										{
											reference6 = ref reference16;
											num = 5;
											continue;
										}
										goto IL_0e1e;
									case 16:
									{
										reference35.RootLogicId = rootLogicId;
										reference2.AvgVelocity = BattleWorldChannel.ReadAvgVelocity((Unit)(unit));
										int num12 = ((BattleWorldSnapshot)(snapshot)).TokenStateCount;
										BattleWorldChannel.AppendTokenStates((BattleWorldSnapshot)(snapshot), (NumericComponent)(numericComponent));
										reference2.TokenStateStart = num12;
										reference2.TokenStateCount = ((BattleWorldSnapshot)(snapshot)).TokenStateCount - num12;
										int num13 = ((BattleWorldSnapshot)(snapshot)).StateTagCount;
										BattleWorldChannel.AppendStateTags((BattleWorldSnapshot)(snapshot), (BattleScriptComponent)(battleScriptComponent), (((Unit)(unit)).Id));
										reference2.StateTagStart = num13;
										reference2.StateTagCount = ((BattleWorldSnapshot)(snapshot)).StateTagCount - num13;
										break;
									}
									case 42:
										reference26 = ref reference4;
										fP2 = ((UnitTimeComponent)(unitTimeComponent)).FixedTime;
										goto IL_0daa;
									case 25:
										num10 = 0;
										goto IL_0cfc;
									case 2:
										reference14 = ref reference15;
										num5 = ((Unit)(unit)).LogicId;
										goto IL_0eda;
									case 32:
										reference30 = ref reference22;
										fP3 = ((NumericComponent)(numericComponent)).综合能力();
										goto IL_0ea0;
									case 44:
										reference23 = ref reference24;
										fP = ((Timeline)(timeline)).currentTime;
										goto IL_0d52;
									default:
										unit = ((DeterministicDictionary<int, Unit>.ValueEnumerator*)((nint)(&enumerator)))->Current;
										if (unit != null)
										{
											num = 34;
											continue;
										}
										break;
									case 0:
									{
										reference7.HasAttackVals = (byte)hasAttackVals != 0;
										int num6 = ((BattleWorldSnapshot)(snapshot)).BuffCount;
										BattleWorldChannel.AppendBuffs((BattleWorldSnapshot)(snapshot), (Entity)(unit));
										reference2.BuffStart = num6;
										reference2.BuffCount = ((BattleWorldSnapshot)(snapshot)).BuffCount - num6;
										int num7 = ((BattleWorldSnapshot)(snapshot)).SkillCount;
										BattleWorldChannel.AppendSkills((BattleWorldSnapshot)(snapshot), (PassiveSlot)(BattleWorldChannel.FindSlot((Entity)(unit), (EPSkillSlotType)(ExprUtility.Xor((-2097817526), (-2097817525))))), (BattleStatisticComponent)(battleStatisticComponent), (((Unit)(unit)).Group), (((Unit)(unit)).ConfigId));
										reference2.SkillStart = num7;
										reference2.SkillCount = ((BattleWorldSnapshot)(snapshot)).SkillCount - num7;
										ref BattleWorldUnit reference17 = ref reference2;
										if (((Unit)(unit)).Type != (EEntityType)(1))
										{
											reference9 = ref reference17;
											num = 3;
										}
										else
										{
											reference9 = ref reference17;
											num = 13;
										}
										continue;
									}
									case 27:
										reference13 = ref reference11;
										num4 = ((Unit)(unit2)).LogicId;
										goto IL_0cc2;
									case 4:
										obj = ((TimelineComponent)(timelineComponent)).ActiveTimeline;
										goto IL_0cee;
									case 7:
										reference5 = ref reference6;
										num2 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_0e2c;
									case 19:
										reference30 = ref reference22;
										fP3 = FP.Zero;
										goto IL_0ea0;
									case 45:
										obj = null;
										goto IL_0cee;
									case 13:
										reference8 = ref reference9;
										num3 = ((BattleWorldChannel)(this)).CopyNumerics((BattleWorldSnapshot)(snapshot), (NumericComponent)(numericComponent));
										goto IL_0e58;
									case 14:
										reference40.FixedTime = fixedTime;
										reference2.Style = ((Unit)(unit)).Style;
										reference2.TeamId = 0;
										reference2.MemberIndex = -1;
										reference2.ChessId = ExprUtility.Multiply((-1691519837), (0));
										buffComponent = ((Entity)(unit)).GetComponent<BuffComponent>();
										reference32 = ref reference2;
										if (buffComponent != null)
										{
											reference19 = ref reference32;
											num = 35;
											continue;
										}
										goto IL_0dd6;
									case 34:
										if (!((Entity)(unit)).IsDisposed)
										{
											num = 18;
											continue;
										}
										break;
									case 22:
										reference41.NumericStart = numericStart;
										reference21 = ref reference2;
										if (((Unit)(unit)).Type == (EEntityType)(1))
										{
											reference22 = ref reference21;
											num = 39;
											continue;
										}
										goto IL_0e84;
									case 30:
										reference37 = ref reference38;
										num11 = (((Timeline)(timeline)).isPaused ? 1 : 0);
										goto IL_0d7e;
									case 24:
									{
										reference29.TimelineTime = timelineTime;
										ref BattleWorldUnit reference39 = ref reference2;
										if (flag)
										{
											reference38 = ref reference39;
											num = 30;
										}
										else
										{
											reference38 = ref reference39;
											num = 26;
										}
										continue;
									}
									case 36:
										reference36 = ref reference28;
										obj3 = null;
										goto IL_0d26;
									case 26:
										reference37 = ref reference38;
										num11 = 0;
										goto IL_0d7e;
									case 1:
										num10 = (((Timeline)(timeline)).isActive ? 1 : 0);
										goto IL_0cfc;
									case 43:
										if (((DeterministicDictionary<int, Unit>.ValueEnumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 31;
											continue;
										}
										goto end_IL_03a9;
									case 40:
										reference36 = ref reference28;
										obj3 = timeline;
										goto IL_0d26;
									case 9:
									{
										reference33.Timeline = (Timeline)timeline2;
										ref BattleWorldUnit reference34 = ref reference2;
										if (!flag)
										{
											reference24 = ref reference34;
											num = 17;
										}
										else
										{
											reference24 = ref reference34;
											num = 44;
										}
										continue;
									}
									case 35:
										reference32 = ref reference19;
										if (!((Entity)(buffComponent)).IsDisposed)
										{
											reference19 = ref reference32;
											num = 33;
											continue;
										}
										goto IL_0dd6;
									case 33:
										reference18 = ref reference19;
										num8 = (((BuffComponent)(buffComponent)).bSilenced ? 1 : 0);
										goto IL_0de4;
									case 46:
										timeline = (Timeline)obj2;
										num = ((timeline != null) ? 1 : 25);
										continue;
									case 29:
									{
										flag = (byte)num9 != 0;
										ref BattleWorldUnit reference27 = ref reference2;
										if (!flag)
										{
											reference28 = ref reference27;
											num = 36;
										}
										else
										{
											reference28 = ref reference27;
											num = 40;
										}
										continue;
									}
									case 28:
										reference26 = ref reference4;
										fP2 = FP.Zero;
										goto IL_0daa;
									case 39:
										reference21 = ref reference22;
										if (numericComponent != null)
										{
											reference22 = ref reference21;
											num = 15;
											continue;
										}
										goto IL_0e84;
									case 37:
										reference25.AttrTotalScore = attrTotalScore;
										unit3 = ((Unit)(unit)).RootUnit;
										reference20 = ref reference2;
										if (unit3 != null)
										{
											reference15 = ref reference20;
											num = 38;
											continue;
										}
										goto IL_0ebe;
									case 20:
										reference13 = ref reference11;
										num4 = 0;
										goto IL_0cc2;
									case 17:
										reference23 = ref reference24;
										fP = FP.Zero;
										goto IL_0d52;
									case 18:
										if (((Unit)(unit)).LogicId != 0)
										{
											num = 41;
											continue;
										}
										break;
									case 38:
										reference20 = ref reference15;
										if (((Entity)(unit3)).IsDisposed)
										{
											goto IL_0ebe;
										}
										reference15 = ref reference20;
										num = 23;
										continue;
									case 12:
										reference18 = ref reference19;
										num8 = 0;
										goto IL_0de4;
									case 5:
										reference16 = ref reference6;
										if (BattleWorldChannel.NumericOf((NumericComponent)(numericComponent), (ENumericId)(112)) != null)
										{
											reference6 = ref reference16;
											num = 6;
											continue;
										}
										goto IL_0e1e;
									case 23:
										reference14 = ref reference15;
										num5 = ((Unit)(unit3)).LogicId;
										goto IL_0eda;
									case 10:
									{
										reference12.ParentLogicId = parentLogicId;
										reference2.SyncTransform = ((Entity)(unit)).GetComponent<PhysicsComponent>() != null;
										TimelineComponent timelineComponent2 = ((Entity)(unit)).GetComponent<TimelineComponent>();
										if (timelineComponent2 == null)
										{
											timelineComponent = timelineComponent2;
											num = 45;
										}
										else
										{
											timelineComponent = timelineComponent2;
											num = 4;
										}
										continue;
									}
									case 41:
									{
										reference2 = ref result = ref ((BattleWorldSnapshot)(snapshot)).AddUnit((((Unit)(unit)).LogicId));
										reference2.LogicId = ((Unit)(unit)).LogicId;
										reference2.ConfigId = ((Unit)(unit)).ConfigId;
										reference2.bLogicActive = ((Unit)(unit)).bLogicActive;
										reference2.bSetLogicActive = ((Unit)(unit)).bSetLogicActive;
										ref BattleWorldUnit reference10 = ref reference2;
										unit2 = ((Entity)(unit)).Parent as Unit;
										if (unit2 == null)
										{
											reference11 = ref reference10;
											num = 20;
										}
										else
										{
											reference11 = ref reference10;
											num = 27;
										}
										continue;
									}
									case 6:
										reference5 = ref reference6;
										num2 = ((BattleWorldChannel.NumericOf((NumericComponent)(numericComponent), (ENumericId)(114)) != null) ? 1 : 0);
										goto IL_0e2c;
									case 3:
										reference8 = ref reference9;
										num3 = -1;
										goto IL_0e58;
									case 21:
										{
											reference.TimelinePaused = (byte)timelinePaused != 0;
											reference2.Type = ((Unit)(unit)).Type;
											reference2.Group = ((Unit)(unit)).Group;
											reference2.TeamCode = ((Unit)(unit)).TeamCode;
											reference2.Position = ((Unit)(unit)).Position;
											reference2.Rotation = ((Unit)(unit)).Rotation;
											reference2.Scale = ((Unit)(unit)).LocalScale;
											reference2.Pause = ((Unit)(unit)).Pause;
											reference2.Freeze = ((Unit)(unit)).Freeze;
											unitTimeComponent = ((Entity)(unit)).GetComponent<UnitTimeComponent>();
											ref BattleWorldUnit reference3 = ref reference2;
											if (unitTimeComponent == null)
											{
												reference4 = ref reference3;
												num = 28;
											}
											else
											{
												reference4 = ref reference3;
												num = 42;
											}
											continue;
										}
										IL_0e2c:
										hasAttackVals = num2;
										reference7 = ref reference5;
										num = 0;
										continue;
										IL_0cee:
										obj2 = obj;
										num = 46;
										continue;
										IL_0cc2:
										parentLogicId = num4;
										reference12 = ref reference13;
										num = 10;
										continue;
										IL_0e84:
										reference22 = ref reference21;
										num = 19;
										continue;
										IL_0ebe:
										reference15 = ref reference20;
										num = 2;
										continue;
										IL_0e1e:
										reference6 = ref reference16;
										num = 7;
										continue;
										IL_0d52:
										timelineTime = fP;
										reference29 = ref reference23;
										num = 24;
										continue;
										IL_0ea0:
										attrTotalScore = fP3;
										reference25 = ref reference30;
										num = 37;
										continue;
										IL_0de4:
										silenced = num8;
										reference31 = ref reference18;
										num = 8;
										continue;
										IL_0eda:
										rootLogicId = num5;
										reference35 = ref reference14;
										num = 16;
										continue;
										IL_0cfc:
										num9 = num10;
										num = 29;
										continue;
										IL_0d26:
										timeline2 = obj3;
										reference33 = ref reference36;
										num = 9;
										continue;
										IL_0daa:
										fixedTime = fP2;
										reference40 = ref reference26;
										num = 14;
										continue;
										IL_0d7e:
										timelinePaused = num11;
										reference = ref reference37;
										num = 21;
										continue;
										IL_0dd6:
										reference19 = ref reference32;
										num = 12;
										continue;
										IL_0e58:
										numericStart = num3;
										reference41 = ref reference8;
										num = 22;
										continue;
									}
									goto IL_0a09;
									continue;
									end_IL_03a9:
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
						}
						Dictionary<Unit, int>.Enumerator enumerator2 = ((UnitComponent)(unitComponent)).RecycledLogicIds.GetEnumerator();
						try
						{
							while (true)
							{
								IL_10d9:
								num = 3;
								while (true)
								{
									ref BattleWorldUnit reference43;
									ref BattleWorldUnit reference45;
									int num15;
									switch (num)
									{
									case 6:
									{
										ref BattleWorldUnit reference50 = ref reference48;
										reference47.ParentLogicId = parentLogicId2;
										reference50.RootLogicId = current.Value;
										reference50.SyncTransform = ((Entity)(key)).GetComponent<PhysicsComponent>() != null;
										break;
									}
									case 3:
										if (enumerator2.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0f53;
									case 4:
										if (!((Entity)(key)).IsDisposed)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
									{
										ref BattleWorldUnit reference49 = ref ((BattleWorldSnapshot)(snapshot)).AddRecycledUnit();
										reference49 = default;
										reference49.LogicId = current.Value;
										reference49.ConfigId = ((Unit)(key)).ConfigId;
										reference49.Type = ((Unit)(key)).Type;
										reference49.Group = ((Unit)(key)).Group;
										reference49.TeamCode = ((Unit)(key)).TeamCode;
										reference49.Position = ((Unit)(key)).Position;
										reference49.Rotation = ((Unit)(key)).Rotation;
										reference49.Scale = ((Unit)(key)).LocalScale;
										unit4 = ((Entity)(key)).Parent as Unit;
										if (unit4 == null)
										{
											reference46 = ref reference49;
											reference44 = ref reference49;
											num = 5;
										}
										else
										{
											reference46 = ref reference49;
											reference44 = ref reference49;
											num = 2;
										}
										continue;
									}
									default:
										current = enumerator2.Current;
										key = current.Key;
										if (key != null)
										{
											num = 4;
											continue;
										}
										break;
									case 5:
										reference43 = ref reference44;
										reference45 = ref reference46;
										num15 = 0;
										goto IL_1111;
									case 2:
										{
											reference43 = ref reference44;
											reference45 = ref reference46;
											num15 = ((Unit)(unit4)).LogicId;
											goto IL_1111;
										}
										IL_1111:
										parentLogicId2 = num15;
										reference47 = ref reference45;
										reference48 = ref reference43;
										num = 6;
										continue;
									}
									goto IL_10d9;
									continue;
									end_IL_0f53:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						break;
					}
					IL_0220:
					num = 12;
					continue;
					IL_01ab:
					num = 4;
					continue;
					IL_01fc:
					num = 11;
					continue;
					IL_0340:
					num18 = num17;
					battleWorldSnapshot4 = battleWorldSnapshot3;
					num = 15;
					continue;
					IL_0214:
					num = 16;
					continue;
					IL_00f6:
					num = 7;
					continue;
					IL_036c:
					num16 = num19;
					battleWorldSnapshot = battleWorldSnapshot5;
					num = 0;
					continue;
				}
				break;
			}
			num = 26;
			BattleComponent battleComponent = default;
			BattleWorldSnapshot battleWorldSnapshot14 = default;
			TimeScaleComponent timeScaleComponent = default;
			BattleWorldSnapshot battleWorldSnapshot24 = default;
			int num26 = default;
			BattleWorldSnapshot battleWorldSnapshot22 = default;
			object obj5 = default;
			BattleWorldSnapshot battleWorldSnapshot16 = default;
			BattleWorldSnapshot battleWorldSnapshot10 = default;
			BattleWorldSnapshot battleWorldSnapshot25 = default;
			int num27 = default;
			BattleWorldSnapshot battleWorldSnapshot17 = default;
			int num22 = default;
			BattleWorldSnapshot battleWorldSnapshot8 = default;
			TeamEntity teamEntity2 = default;
			BattleWorldSnapshot battleWorldSnapshot20 = default;
			BattleWorldSnapshot battleWorldSnapshot12 = default;
			BattleWorldSnapshot battleWorldSnapshot21 = default;
			int num24 = default;
			TeamEntity teamEntity = default;
			WorldComponent worldComponent = default;
			bool valueOrDefault = default;
			bool? flag2 = default;
			BattleWorldSnapshot battleWorldSnapshot18 = default;
			FP fP6 = default;
			while (true)
			{
				BattleWorldSnapshot battleWorldSnapshot23;
				int num25;
				BattleWorldSnapshot battleWorldSnapshot9;
				object obj4;
				BattleWorldSnapshot battleWorldSnapshot13;
				BattleWorldSnapshot battleWorldSnapshot7;
				int num20;
				BattleWorldSnapshot battleWorldSnapshot19;
				int num23;
				BattleWorldSnapshot battleWorldSnapshot11;
				FP fP5;
				BattleWorldSnapshot battleWorldSnapshot15;
				int num21;
				switch (num)
				{
				case 9:
					if (!((Entity)(battleComponent)).IsDisposed)
					{
						num = 11;
						break;
					}
					goto IL_159d;
				case 15:
					battleWorldSnapshot23 = battleWorldSnapshot14;
					num25 = (((TimeScaleComponent)(timeScaleComponent)).IsInTimeScale() ? 1 : 0);
					goto IL_16a2;
				case 23:
					((BattleWorldSnapshot)(battleWorldSnapshot24)).OpponentTeamId = (num26);
					if (((BattleWorldChannel)(this)).TurnDebugRequests > 0)
					{
						num = 1;
						break;
					}
					goto IL_128d;
				case 16:
					if (bonusSceneCache != null)
					{
						num = 28;
						break;
					}
					return;
				case 27:
					((BattleWorldSnapshot)(battleWorldSnapshot22)).Settle = (BattleSettleSource)(obj5);
					if (teamComponent != null)
					{
						battleWorldSnapshot16 = snapshot;
						num = 31;
					}
					else
					{
						battleWorldSnapshot16 = snapshot;
						num = 29;
					}
					break;
				case 20:
					battleWorldSnapshot9 = battleWorldSnapshot10;
					obj4 = null;
					goto IL_16fe;
				case 11:
				{
					BattleRoundTableDebugState battleRoundTableDebugState = ((BattleComponent)(battleComponent)).RoundTable;
					((BattleWorldSnapshot)(snapshot)).RoundTableSelfResult = (EAttackResult)((int)((BattleRoundTableDebugState)(battleRoundTableDebugState)).SelfResult);
					((BattleWorldSnapshot)(snapshot)).RoundTableEnemyResult = (EAttackResult)((int)((BattleRoundTableDebugState)(battleRoundTableDebugState)).EnemyResult);
					((BattleWorldSnapshot)(snapshot)).RoundTableSelfSuppressed = (EBattleRoundTableDebugResultMask)(((byte)((BattleRoundTableDebugState)(battleRoundTableDebugState)).SelfSuppressedResults));
					((BattleWorldSnapshot)(snapshot)).RoundTableEnemySuppressed = (EBattleRoundTableDebugResultMask)(((byte)((BattleRoundTableDebugState)(battleRoundTableDebugState)).EnemySuppressedResults));
					goto IL_159d;
				}
				case 0:
					battleWorldSnapshot13 = battleWorldSnapshot14;
					if (!((Entity)(timeScaleComponent)).IsDisposed)
					{
						battleWorldSnapshot14 = battleWorldSnapshot13;
						num = 15;
						break;
					}
					goto IL_1694;
				case 1:
					((BattleWorldChannel)(this)).ExtractTurnDebug((BattleWorldSnapshot)(snapshot), (Scene)(scene));
					goto IL_128d;
				case 21:
					battleWorldSnapshot23 = battleWorldSnapshot14;
					num25 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_16a2;
				case 6:
					if (battleStatisticComponent == null)
					{
						battleWorldSnapshot10 = snapshot;
						num = 20;
					}
					else
					{
						battleWorldSnapshot10 = snapshot;
						num = 25;
					}
					break;
				case 28:
					((BattleWorldSnapshot)(snapshot)).BonusSceneIds = (bonusSceneCache);
					((BattleWorldSnapshot)(snapshot)).BonusSceneVersion = (bonusSceneVersion);
					return;
				case 5:
					((BattleWorldSnapshot)(battleWorldSnapshot25)).InTimeScale = (((byte)num27)) != 0;
					if (context != null)
					{
						num = 19;
						break;
					}
					goto IL_1540;
				case 4:
					((BattleWorldSnapshot)(battleWorldSnapshot17)).ManualInput = (((byte)num22)) != 0;
					battleComponent = ((Entity)(scene)).GetComponent<BattleComponent>();
					if (battleComponent != null)
					{
						num = 9;
						break;
					}
					goto IL_159d;
				case 30:
					battleWorldSnapshot7 = battleWorldSnapshot8;
					num20 = ((TeamEntity)(teamEntity2)).TeamId;
					goto IL_1756;
				case 7:
					battleWorldSnapshot19 = battleWorldSnapshot20;
					num23 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_1782;
				case 13:
					teamEntity2 = BattleLocalTeams.Mine((TeamComponent)(teamComponent));
					if (teamEntity2 == null)
					{
						battleWorldSnapshot8 = snapshot;
						num = 14;
					}
					else
					{
						battleWorldSnapshot8 = snapshot;
						num = 30;
					}
					break;
				case 17:
					battleWorldSnapshot11 = battleWorldSnapshot12;
					fP5 = FP.Zero;
					goto IL_16d2;
				case 2:
					((BattleWorldSnapshot)(battleWorldSnapshot21)).MyTeamId = (num24);
					teamEntity = BattleLocalTeams.Opponent((TeamComponent)(teamComponent));
					if (teamEntity == null)
					{
						battleWorldSnapshot20 = snapshot;
						num = 7;
					}
					else
					{
						battleWorldSnapshot20 = snapshot;
						num = 10;
					}
					break;
				case 19:
				{
					((BattleWorldSnapshot)(snapshot)).FixedDeltaRaw = (((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(context)).Clock)).Logic)).CurrentFixedDeltaRaw);
					((BattleWorldSnapshot)(snapshot)).OriginalFixedDeltaRaw = (((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(context)).Clock)).Logic)).OriginalFixedDeltaRaw);
					WorldComponent worldComponent2 = ((Entity)(scene)).GetComponent<WorldComponent>();
					if (worldComponent2 == null)
					{
						worldComponent = worldComponent2;
						battleWorldSnapshot12 = snapshot;
						num = 17;
					}
					else
					{
						worldComponent = worldComponent2;
						battleWorldSnapshot12 = snapshot;
						num = 22;
					}
					break;
				}
				case 12:
					bonusSceneRequest = null;
					bonusSceneCache = BattleWorldChannel.CollectBonusScenes((BattleScriptComponent)(battleScriptComponent), ((valueOrDefault ? ((byte)1) : ((byte)0))) != 0);
					bonusSceneVersion += 1;
					goto IL_1281;
				case 10:
					battleWorldSnapshot19 = battleWorldSnapshot20;
					num23 = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_1782;
				case 18:
					valueOrDefault = flag2 == true;
					if (((BattleScriptComponent)(battleScriptComponent)).BattleTeamList.Count >= 2)
					{
						num = 12;
						break;
					}
					goto IL_1281;
				case 3:
					flag2 = bonusSceneRequest;
					if (flag2.HasValue)
					{
						num = 18;
						break;
					}
					goto IL_1281;
				case 8:
					((BattleWorldSnapshot)(battleWorldSnapshot18)).WorldFrameRemainder = (fP6);
					goto IL_1540;
				case 29:
					battleWorldSnapshot15 = battleWorldSnapshot16;
					num21 = 0;
					goto IL_172a;
				case 31:
					battleWorldSnapshot15 = battleWorldSnapshot16;
					num21 = (((TeamComponent)(teamComponent)).ManualInput ? 1 : 0);
					goto IL_172a;
				default:
					((BattleWorldChannel)(this)).CopyTeams((BattleWorldSnapshot)(snapshot), (BattleScriptComponent)(battleScriptComponent), (TeamComponent)(teamComponent), (BattleStatisticComponent)(battleStatisticComponent));
					BattleWorldChannel.CopyScript((BattleWorldSnapshot)(snapshot), (BattleScriptComponent)(battleScriptComponent));
					timeScaleComponent = ((Entity)(scene)).GetComponent<TimeScaleComponent>();
					battleWorldSnapshot13 = snapshot;
					if (timeScaleComponent != null)
					{
						battleWorldSnapshot14 = battleWorldSnapshot13;
						num = 0;
						break;
					}
					goto IL_1694;
				case 22:
					battleWorldSnapshot11 = battleWorldSnapshot12;
					fP5 = ((WorldComponent)(worldComponent)).WorldFrameRemainder;
					goto IL_16d2;
				case 25:
					battleWorldSnapshot9 = battleWorldSnapshot10;
					obj4 = battleStatisticComponent.SettleSource;
					goto IL_16fe;
				case 24:
					if (!((Entity)(battleScriptComponent)).IsDisposed)
					{
						num = 3;
						break;
					}
					return;
				case 14:
					{
						battleWorldSnapshot7 = battleWorldSnapshot8;
						num20 = 0;
						goto IL_1756;
					}
					IL_172a:
					num22 = num21;
					battleWorldSnapshot17 = battleWorldSnapshot15;
					num = 4;
					break;
					IL_128d:
					if (battleScriptComponent != null)
					{
						num = 24;
						break;
					}
					return;
					IL_1694:
					battleWorldSnapshot14 = battleWorldSnapshot13;
					num = 21;
					break;
					IL_1281:
					num = 16;
					break;
					IL_16fe:
					obj5 = obj4;
					battleWorldSnapshot22 = battleWorldSnapshot9;
					num = 27;
					break;
					IL_16d2:
					fP6 = fP5;
					battleWorldSnapshot18 = battleWorldSnapshot11;
					num = 8;
					break;
					IL_159d:
					num = 13;
					break;
					IL_1782:
					num26 = num23;
					battleWorldSnapshot24 = battleWorldSnapshot19;
					num = 23;
					break;
					IL_1756:
					num24 = num20;
					battleWorldSnapshot21 = battleWorldSnapshot7;
					num = 2;
					break;
					IL_16a2:
					num27 = num25;
					battleWorldSnapshot25 = battleWorldSnapshot23;
					num = 5;
					break;
					IL_1540:
					num = 6;
					break;
				}
			}
		}

		private unsafe static int[] CollectBonusScenes(BattleScriptComponent script, bool enemy)
		{
			int num = 0;
			List<int> list = default;
			int num3 = default;
			int num5 = default;
			CBonusScene current = default;
			int[] result = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattleStateComponent)(((BattleScriptComponent)(script)).GetBattleStateComp())).IsPvp())
					{
						return Array.Empty<int>();
					}
					break;
				case 1:
				{
					PooledObject<List<int>> pooledObject = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
					try
					{
						num = (enemy ? 0 : 2);
						while (true)
						{
							int num6;
							switch (num)
							{
							default:
								num6 = 0;
								break;
							case 0:
								num6 = 1;
								break;
							case 1:
							{
								int num2 = num3;
								List<CBonusScene>.Enumerator enumerator = ((TbBonusScene)(((Tables)(CfgManager.tables)).TbBonusScene)).DataList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_018f:
										num = 4;
										while (true)
										{
											int num4;
											switch (num)
											{
											case 7:
												if (num5 != 0)
												{
													num = 5;
													continue;
												}
												break;
											default:
												current = enumerator.Current;
												if (((CBonusScene)(current)).BCheckBattleID)
												{
													num = 1;
													continue;
												}
												goto IL_0260;
											case 1:
												if (Array.IndexOf(((CBonusScene)(current)).BattleIDList, ((BattleScriptComponent)(script)).BattleId) < ExprUtility.Multiply((-1691519837), (0)))
												{
													break;
												}
												goto IL_0260;
											case 5:
												list.Add(((CBonusScene)(current)).Id);
												break;
											case 4:
												if (enumerator.MoveNext())
												{
													num = 3;
													continue;
												}
												goto end_IL_00e3;
											case 2:
												num4 = (((TeamEntity)(((BattleScriptComponent)(script)).BattleTeamList[(1) - num2])).IsSameMember((((CBonusScene)(current)).EnemyTeam), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (CheckTeamType)(2)) ? 1 : 0);
												goto IL_0282;
											case 6:
												num = (((TeamEntity)(((BattleScriptComponent)(script)).BattleTeamList[num2])).IsSameMember((((CBonusScene)(current)).SelfTeam), (((byte)(1))) != 0, (CheckTeamType)(2)) ? 2 : 0);
												continue;
											case 0:
												{
													num4 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_0282;
												}
												IL_0282:
												num5 = num4;
												num = 7;
												continue;
												IL_0260:
												num = 6;
												continue;
											}
											goto IL_018f;
											continue;
											end_IL_00e3:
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
								num = 0;
								while (true)
								{
									int[] array;
									switch (num)
									{
									default:
										if (list.Count != 0)
										{
											num = 1;
											break;
										}
										array = Array.Empty<int>();
										goto IL_0304;
									case 1:
										array = list.ToArray();
										goto IL_0304;
									case 2:
										{
											return result;
										}
										IL_0304:
										result = array;
										num = 2;
										break;
									}
								}
							}
							}
							num3 = num6;
							num = 1;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private void EnsureNumericMap()
		{
			int num = 20;
			int numericIdMax = default;
			int num9 = default;
			int[] array7 = default;
			Tables tables = default;
			int[] array5 = default;
			int[] array = default;
			int[] array2 = default;
			int num4 = default;
			List<CCharacterAttrShowConf> list2 = default;
			int num2 = default;
			int[] array8 = default;
			int num7 = default;
			int num3 = default;
			int num10 = default;
			bool[] array3 = default;
			int num8 = default;
			List<CToken> list = default;
			int num5 = default;
			Tables tables2 = default;
			while (true)
			{
				object obj;
				int[] array6;
				switch (num)
				{
				case 26:
					numericIdMax = NumericComponent.NumericIdMax;
					num = ((numericIdMax > ExprUtility.Multiply((-1691519837), (0))) ? 7 : 29);
					break;
				case 5:
					num = ((num9 >= array7.Length) ? 4 : 21);
					break;
				case 32:
					if (((Tables)(tables)).TbToken == null)
					{
						return;
					}
					num = 6;
					break;
				case 22:
					obj = ((BattleConfigSnapshot)(((BattleExecutionContext)(context)).Config)).Tables as Tables;
					goto IL_0a59;
				case 21:
					array7[num9] = -1;
					num9 += 1;
					goto IL_02c4;
				case 3:
					array6 = new int[num8];
					goto IL_0a67;
				case 12:
					numericIds = array5;
					numericSlot = array7;
					array = new int[ExprUtility.Subtract((numericIdMax), (1))];
					array2 = new int[numericIdMax];
					array2[ExprUtility.Multiply((-1691519837), (0))] = -1;
					num4 = 1;
					goto IL_096b;
				case 0:
					list2 = ((TbCharacterAttrShowConf)(((Tables)(tables)).TbCharacterAttrShowConf)).DataList;
					if (list2 != null)
					{
						num = 23;
						break;
					}
					goto IL_0826;
				case 11:
					array[num4 - (1)] = num4;
					array2[num4] = num4 - ExprUtility.Xor((-2097817526), (-2097817525));
					num4 += 1;
					goto IL_096b;
				case 10:
					num2 = 0;
					goto IL_02e3;
				case 24:
					array5 = array8;
					num7 = 0;
					num3 = 0;
					goto IL_08ea;
				case 13:
				{
					int num11 = (int)((CCharacterAttrShowConf)(list2[num10])).Numeric;
					num8 += BattleWorldChannel.MarkNumeric((array3), (num11));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (num11 - ExprUtility.Xor((-2097817526), (-2097817525))))));
					num10 = ExprUtility.Add((num10), (1));
					goto IL_082e;
				}
				case 17:
					if (num10 >= list2.Count)
					{
						goto IL_0826;
					}
					num = 13;
					break;
				case 7:
					array3 = new bool[numericIdMax];
					num8 = 0;
					num8 += BattleWorldChannel.MarkNumeric((array3), (2));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (ExprUtility.Add((-2060908889), (2060908989))))));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (160))));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (110))));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (ExprUtility.Multiply((279410775), (1201556140))))));
					num8 += BattleWorldChannel.MarkNumeric((array3), (112));
					num8 += BattleWorldChannel.MarkNumeric((array3), (114));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (20))));
					num8 += BattleWorldChannel.MarkNumeric((array3), (80));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (1))));
					num8 += BattleWorldChannel.MarkNumeric((array3), (79));
					num8 += BattleWorldChannel.MarkNumeric((array3), (36));
					num8 += BattleWorldChannel.MarkNumeric((array3), (85));
					num8 += BattleWorldChannel.MarkNumeric((array3), (10));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (3))));
					num8 += BattleWorldChannel.MarkNumeric((array3), (11));
					num8 += BattleWorldChannel.MarkNumeric((array3), (8));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (9))));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (13))));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (94))));
					num8 += BattleWorldChannel.MarkNumeric((array3), (98));
					num8 += BattleWorldChannel.MarkNumeric((array3), (0x7C58273A ^ 2086152043));
					num8 += BattleWorldChannel.MarkNumeric((array3), (89));
					num8 += BattleWorldChannel.MarkNumeric((array3), (ExprUtility.Add((1343776737), (-1343776723))));
					num8 += BattleWorldChannel.MarkNumeric((array3), (0x7FE0CA88 ^ 2145438343));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (95))));
					num8 += BattleWorldChannel.MarkNumeric((array3), (537900291 ^ 0x200FB563));
					num8 += BattleWorldChannel.MarkNumeric((array3), (125));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (184))));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (185))));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (186))));
					num8 += BattleWorldChannel.MarkNumeric((array3), (187));
					num8 += BattleWorldChannel.MarkNumeric((array3), (134));
					num8 += BattleWorldChannel.MarkNumeric((array3), (135));
					num8 += BattleWorldChannel.MarkNumeric((array3), (136));
					num8 += BattleWorldChannel.MarkNumeric((array3), (137));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (ExprUtility.Add((-474565112), (474565255))))));
					num8 += BattleWorldChannel.MarkNumeric((array3), (ExprUtility.Xor((399458781), (399458647))));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (139))));
					num8 += BattleWorldChannel.MarkNumeric((array3), (140));
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), (141))));
					list = ((TbToken)(((Tables)(tables)).TbToken)).DataList;
					if (list != null)
					{
						num = 10;
						break;
					}
					goto IL_0937;
				default:
					if (numericIds != null)
					{
						return;
					}
					num = 27;
					break;
				case 6:
					if (((Tables)(tables)).TbCharacterAttrShowConf == null)
					{
						return;
					}
					num = 26;
					break;
				case 31:
					array7 = new int[numericIdMax];
					num9 = 0;
					goto IL_02c4;
				case 23:
					num10 = 0;
					goto IL_082e;
				case 29:
					numericIds = Array.Empty<int>();
					numericSlot = Array.Empty<int>();
					return;
				case 8:
					num = ((num5 < array5.Length) ? 9 : 12);
					break;
				case 27:
					num = ((context != null) ? 22 : 2);
					break;
				case 25:
					num8 = ExprUtility.Add((num8), (BattleWorldChannel.MarkNumeric((array3), ((int)((CToken)(list[num2])).HoldNum))));
					num2 += 1;
					goto IL_02e3;
				case 18:
					tables = tables2;
					if (tables != null)
					{
						num = 32;
						break;
					}
					return;
				case 2:
					obj = CfgManager.tables;
					goto IL_0a59;
				case 9:
					array7[array5[num5]] = num5;
					num5 = ExprUtility.Add((num5), (1));
					goto IL_07dc;
				case 1:
					num = ((num3 < array3.Length) ? 30 : 31);
					break;
				case 28:
				{
					int[] array4 = array5;
					int num6 = num7;
					num7 = num6 + ExprUtility.Xor((-2097817526), (-2097817525));
					array4[num6] = num3;
					goto IL_0a4d;
				}
				case 14:
					num = ((num4 < numericIdMax) ? 11 : 16);
					break;
				case 4:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07dc;
				case 30:
					if (array3[num3])
					{
						num = 28;
						break;
					}
					goto IL_0a4d;
				case 15:
					num3 += 1;
					goto IL_08ea;
				case 19:
					if (num2 < list.Count)
					{
						num = 25;
						break;
					}
					goto IL_0937;
				case 16:
					{
						fullNumericIds = array;
						fullNumericSlot = array2;
						return;
					}
					IL_02e3:
					num = 19;
					break;
					IL_0a4d:
					num = 15;
					break;
					IL_0826:
					if (num8 == 0)
					{
						array6 = Array.Empty<int>();
						goto IL_0a67;
					}
					num = 3;
					break;
					IL_07dc:
					num = 8;
					break;
					IL_096b:
					num = 14;
					break;
					IL_0a67:
					array8 = array6;
					num = 24;
					break;
					IL_02c4:
					num = 5;
					break;
					IL_0937:
					num = 0;
					break;
					IL_0a59:
					tables2 = (Tables)obj;
					num = 18;
					break;
					IL_082e:
					num = 17;
					break;
					IL_08ea:
					num = 1;
					break;
				}
			}
		}

		private static int MarkNumeric(bool[] seen, int id)
		{
						goto __obf_state_67_default;
			__obf_state_67_default:
				if ((uint)id < (uint)seen.Length && id != 0)
				{
					goto __obf_state_67_3;
				}
				goto IL_002e;
			__obf_state_67_1:
				return 0;
			__obf_state_67_3:
				if (!seen[id])
				{
					goto __obf_state_67_2;
				}
				goto IL_002e;
			__obf_state_67_2:
				{
					seen[id] = (byte)(1) != 0;
					return 1;
				}
			IL_002e:
				goto __obf_state_67_1;


		}

		private unsafe void CopyTeams(BattleWorldSnapshot snapshot, BattleScriptComponent script, TeamComponent teamComponent, BattleStatisticComponent statistics)
		{
			int num;
			if (script != null)
			{
				num = 10;
				goto IL_000c;
			}
			goto IL_020c;
			IL_0911:
			object obj = teamComponent.teamList;
			goto IL_09f3;
			IL_000c:
			ref BattleWorldTeam reference4 = default;
			TeamEntity teamEntity = default;
			Unit unit = default;
			BattleWorldSnapshot battleWorldSnapshot3 = default;
			BattleStatisticComponent battleStatisticComponent3 = default;
			TeamEntity teamEntity4 = default;
			BattleCharacterConf battleCharacterConf = default;
			List<BattleCharacterConf> list2 = default;
			int num9 = default;
			int num13 = default;
			int num14 = default;
			int num2 = default;
			ref BattleWorldTeam reference2 = default;
			int num3 = default;
			int num4 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleStatisticComponent battleStatisticComponent = default;
			TeamEntity teamEntity2 = default;
			int num5 = default;
			int num12 = default;
			BattleBuildConf battleBuildConf = default;
			List<TeamEntity> list = default;
			int num7 = default;
			int num8 = default;
			object obj2 = default;
			int canGetAttackChance = default;
			ref BattleWorldTeam reference6 = default;
			List<Unit> list3 = default;
			NumericComponent numericComponent = default;
			int tacticFeatureStart = default;
			while (true)
			{
				ref BattleWorldTeam reference3;
				int num10;
				int num11;
				BattleWorldSnapshot battleWorldSnapshot2;
				BattleStatisticComponent battleStatisticComponent2;
				TeamEntity teamEntity3;
				int num6;
				switch (num)
				{
				case 11:
					break;
				case 2:
					reference3 = ref reference4;
					num10 = (((TeamEntity)(teamEntity)).CanGetAttackChance() ? 1 : 0);
					goto IL_0a1d;
				case 22:
					num11 = ((Unit)(unit)).LogicId;
					goto IL_0a2d;
				case 18:
					battleWorldSnapshot2 = battleWorldSnapshot3;
					battleStatisticComponent2 = battleStatisticComponent3;
					teamEntity3 = teamEntity4;
					num6 = ((BattleScriptComponent)(script)).CurRound;
					goto IL_0a5f;
				case 32:
					battleCharacterConf = list2[num9];
					if (battleCharacterConf != null)
					{
						num = 27;
						continue;
					}
					goto IL_0472;
				case 14:
					num9 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0313;
				case 3:
					goto IL_0136;
				case 4:
					num13 = num14;
					((BattleWorldSnapshot)(snapshot)).AddMember((num13));
					if (num13 != 0)
					{
						num = 25;
						continue;
					}
					goto IL_08bc;
				case 28:
					goto IL_0234;
				case 27:
				{
					ref BattleWorldBackupConf reference5 = ref ((BattleWorldSnapshot)(snapshot)).AddBackupConf();
					reference5.ConfigId = ((BattleCharacterConf)(battleCharacterConf)).ID;
					reference5.ChessId = battleCharacterConf.ChessID;
					reference5.TeamCode = battleCharacterConf.TeamCode;
					reference5.Style = battleCharacterConf.Info.StyleID;
					goto IL_0472;
				}
				case 31:
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0a2d;
				case 17:
					num2 = 0;
					goto IL_095f;
				case 19:
					goto end_IL_000c;
				case 15:
					goto IL_036c;
				case 0:
					reference2.BoardId = 0;
					reference2.TotalCost = 0;
					reference2.TotalStar = 0;
					reference2.BlockFeatureCount = 0;
					reference2.DodgeFeatureCount = 0;
					reference2.FocusFeatureCount = 0;
					reference2.CrushFeatureCount = 0;
					reference2.Build = null;
					goto IL_0420;
				case 30:
					num3 += 1;
					goto IL_0522;
				case 25:
					if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((num13), out *(int*)((UIntPtr)(&num4))))
					{
						num = 16;
						continue;
					}
					goto IL_08bc;
				case 23:
					BattleWorldChannel.AppendAgainstWins((BattleWorldSnapshot)(battleWorldSnapshot), (BattleStatisticComponent)(battleStatisticComponent), (TeamEntity)(teamEntity2), (num5));
					reference2.AgainstWinStart = num12;
					reference2.AgainstWinCount = ExprUtility.Subtract((((BattleWorldSnapshot)(snapshot)).AgainstWinCount), (num12));
					reference2.ViewForceIdx = ((TeamEntity)(teamEntity)).ViewForceIndex;
					reference2.Human = ((TeamEntity)(teamEntity)).HumanTeam;
					reference2.InForceChange = ((TeamEntity)(teamEntity)).bInForceChange;
					goto IL_08d4;
				case 34:
					goto IL_04f9;
				case 35:
					reference2.BoardId = battleBuildConf.boardID;
					reference2.TotalCost = battleBuildConf.TotalCost;
					reference2.TotalStar = battleBuildConf.TotalStar;
					reference2.Build = ((BattleWorldChannel)(this)).BuildOf((TeamEntity)(teamEntity), (BattleBuildConf)(battleBuildConf));
					BattleWorldChannel.FillChessIds((BattleWorldSnapshot)(snapshot), (TeamEntity)(teamEntity), (reference2.MemberStart), (reference2.MemberCount));
					reference2.BlockFeatureCount = BattleWorldChannel.AppendTacticFeatures((BattleWorldSnapshot)(snapshot), (BattleBuildConf)(battleBuildConf), (EAgainstTag)(1));
					reference2.DodgeFeatureCount = BattleWorldChannel.AppendTacticFeatures((BattleWorldSnapshot)(snapshot), (BattleBuildConf)(battleBuildConf), (EAgainstTag)(2));
					reference2.FocusFeatureCount = BattleWorldChannel.AppendTacticFeatures((BattleWorldSnapshot)(snapshot), (BattleBuildConf)(battleBuildConf), (EAgainstTag)(3));
					reference2.CrushFeatureCount = BattleWorldChannel.AppendTacticFeatures((BattleWorldSnapshot)(snapshot), (BattleBuildConf)(battleBuildConf), (EAgainstTag)(4));
					goto IL_0420;
				case 29:
					goto IL_05f2;
				case 12:
					goto IL_0616;
				default:
					goto IL_0632;
				case 9:
					if (num3 < list.Count)
					{
						num = 26;
						continue;
					}
					return;
				case 6:
					reference3 = ref reference4;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0a1d;
				case 7:
					battleWorldSnapshot2 = battleWorldSnapshot3;
					battleStatisticComponent2 = battleStatisticComponent3;
					teamEntity3 = teamEntity4;
					num6 = -1;
					goto IL_0a5f;
				case 1:
					goto IL_06b7;
				case 21:
					reference2.MemberStart = num7;
					reference2.MemberCount = ((BattleWorldSnapshot)(snapshot)).MemberCount - num7;
					num8 = ((BattleWorldSnapshot)(snapshot)).BackupConfCount;
					list2 = ((TeamEntity)(teamEntity)).BackupConfs;
					num9 = 0;
					goto IL_0313;
				case 26:
					goto IL_08ec;
				case 8:
					goto IL_0911;
				case 24:
					reference2 = default;
					reference2.NumericStart = -1;
					reference2.ViewForceIdx = -1;
					goto IL_08d4;
				case 13:
					list = (List<TeamEntity>)obj2;
					if (list != null)
					{
						num = 20;
						continue;
					}
					return;
				case 33:
					goto IL_0984;
				case 16:
				{
					ref BattleWorldUnit reference = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitRef((num4));
					reference.TeamId = ((TeamEntity)(teamEntity)).TeamId;
					reference.MemberIndex = num2;
					goto IL_08bc;
				}
				case 20:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0522;
				case 5:
					{
						num2 += 1;
						goto IL_095f;
					}
					IL_0a5f:
					num5 = num6;
					teamEntity2 = teamEntity3;
					battleStatisticComponent = battleStatisticComponent2;
					battleWorldSnapshot = battleWorldSnapshot2;
					num = 23;
					continue;
					IL_08d4:
					num = 30;
					continue;
					IL_0a2d:
					num14 = num11;
					num = 4;
					continue;
					IL_0522:
					num = 9;
					continue;
					IL_0420:
					num = 29;
					continue;
					IL_095f:
					num = 34;
					continue;
					IL_08bc:
					num = 5;
					continue;
					IL_0313:
					num = 12;
					continue;
					IL_0a1d:
					canGetAttackChance = num10;
					reference6 = ref reference3;
					num = 28;
					continue;
					IL_0472:
					num = 14;
					continue;
				}
				unit = list3[num2];
				if (unit != null)
				{
					num = 33;
					continue;
				}
				goto IL_0626;
				IL_0984:
				if (!((Entity)(unit)).IsDisposed)
				{
					num = 22;
					continue;
				}
				goto IL_0626;
				IL_04f9:
				if (num2 >= list3.Count)
				{
					goto IL_042c;
				}
				num = 11;
				continue;
				IL_08ec:
				teamEntity = list[num3];
				reference2 = ref ((BattleWorldSnapshot)(snapshot)).AddTeam();
				if (teamEntity != null)
				{
					num = 15;
					continue;
				}
				goto IL_0928;
				IL_0136:
				reference2.TeamId = ((TeamEntity)(teamEntity)).TeamId;
				reference2.State = ((TeamEntity)(teamEntity)).state;
				reference2.InInit = ((TeamEntity)(teamEntity)).IsInInit();
				numericComponent = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
				BattleWorldChannel.ReadNumeric((NumericComponent)(numericComponent), (ENumericId)(1), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref reference2.Hp)), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref reference2.HpMax)));
				BattleWorldChannel.ReadNumeric((NumericComponent)(numericComponent), (ENumericId)(80), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref reference2.Pp)), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref reference2.PpMax)));
				BattleWorldChannel.ReadNumeric((NumericComponent)(numericComponent), (ENumericId)(2), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref reference2.Guard)), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref reference2.GuardMax)));
				BattleWorldChannel.ReadNumeric((NumericComponent)(numericComponent), (ENumericId)(20), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref reference2.Ap)), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref reference2.ApMax)));
				ref BattleWorldTeam reference7 = ref reference2;
				if (((TeamEntity)(teamEntity)).GetCurMainMember() != null)
				{
					reference4 = ref reference7;
					num = 2;
				}
				else
				{
					reference4 = ref reference7;
					num = 6;
				}
				continue;
				IL_06b7:
				reference2.BackupConfStart = num8;
				reference2.BackupConfCount = ((BattleWorldSnapshot)(snapshot)).BackupConfCount - num8;
				int num15 = ((BattleWorldSnapshot)(snapshot)).TacticCount;
				BattleWorldChannel.AppendTactics((BattleWorldSnapshot)(snapshot), (List<TacticInfo>)(((TeamEntity)(teamEntity)).GetTacticList()));
				reference2.TacticStart = num15;
				reference2.TacticCount = ExprUtility.Subtract((((BattleWorldSnapshot)(snapshot)).TacticCount), (num15));
				int num16 = ((BattleWorldSnapshot)(snapshot)).TacticCount;
				BattleWorldChannel.AppendTactics((BattleWorldSnapshot)(snapshot), (List<TacticInfo>)(((TeamEntity)(teamEntity)).GetBackUpTacticList()));
				reference2.BackUpTacticStart = num16;
				reference2.BackUpTacticCount = ((BattleWorldSnapshot)(snapshot)).TacticCount - num16;
				reference2.BoardSize = ((TeamEntity)(teamEntity)).BoardSizeLimit;
				int num17 = ((BattleWorldSnapshot)(snapshot)).BuffCount;
				BattleWorldChannel.AppendBuffs((BattleWorldSnapshot)(snapshot), (Entity)(teamEntity));
				reference2.BuffStart = num17;
				reference2.BuffCount = ((BattleWorldSnapshot)(snapshot)).BuffCount - num17;
				int num18 = ((BattleWorldSnapshot)(snapshot)).SkillCount;
				BattleWorldChannel.AppendSkills((BattleWorldSnapshot)(snapshot), (PassiveSlot)(BattleWorldChannel.FindSlot((Entity)(teamEntity), (EPSkillSlotType)(2))), (BattleStatisticComponent)(null), (0), (0));
				reference2.FeatureSkillStart = num18;
				reference2.FeatureSkillCount = ((BattleWorldSnapshot)(snapshot)).SkillCount - num18;
				reference2.NumericStart = ((BattleWorldChannel)(this)).CopyNumerics((BattleWorldSnapshot)(snapshot), (NumericComponent)(numericComponent));
				int num19 = ((BattleWorldSnapshot)(snapshot)).TokenStateCount;
				BattleWorldChannel.AppendTokenStates((BattleWorldSnapshot)(snapshot), (NumericComponent)(numericComponent));
				reference2.TokenStateStart = num19;
				reference2.TokenStateCount = ExprUtility.Subtract((((BattleWorldSnapshot)(snapshot)).TokenStateCount), (num19));
				battleBuildConf = ((TeamEntity)(teamEntity)).BuildConf;
				tacticFeatureStart = ((BattleWorldSnapshot)(snapshot)).TacticFeatureCount;
				num = ((battleBuildConf != null) ? 35 : 0);
				continue;
				IL_036c:
				if (((Entity)(teamEntity)).IsDisposed)
				{
					goto IL_0928;
				}
				num = 3;
				continue;
				IL_0928:
				num = 24;
				continue;
				IL_0632:
				if (((BattleScriptComponent)(script)).BattleTeamList.Count > 0)
				{
					num = 19;
					continue;
				}
				goto IL_020c;
				IL_0626:
				num = 31;
				continue;
				IL_0616:
				num = ((num9 >= list2.Count) ? 1 : 32);
				continue;
				IL_0234:
				reference6.CanGetAttackChance = (byte)canGetAttackChance != 0;
				BattleWorldChannel.ReadNumeric((NumericComponent)(numericComponent), (ENumericId)(ExprUtility.Xor((-1379296056), (-1379296121))), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref reference2.PauseTime)), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref reference2.PauseTimeMax)));
				reference2.RoundScore = BattleWorldChannel.ReadFinal((NumericComponent)(numericComponent), (ENumericId)(36));
				reference2.AgainstNum = BattleWorldChannel.ReadFinal((NumericComponent)(numericComponent), (ENumericId)(85));
				num7 = ((BattleWorldSnapshot)(snapshot)).MemberCount;
				list3 = ((TeamEntity)(teamEntity)).TeamMember;
				if (list3 != null)
				{
					num = 17;
					continue;
				}
				goto IL_042c;
				IL_042c:
				num = 21;
				continue;
				IL_05f2:
				reference2.TacticFeatureStart = tacticFeatureStart;
				num12 = ((BattleWorldSnapshot)(snapshot)).AgainstWinCount;
				TeamEntity teamEntity5 = teamEntity;
				if (script == null)
				{
					teamEntity4 = teamEntity5;
					battleStatisticComponent3 = statistics;
					battleWorldSnapshot3 = snapshot;
					num = 7;
				}
				else
				{
					teamEntity4 = teamEntity5;
					battleStatisticComponent3 = statistics;
					battleWorldSnapshot3 = snapshot;
					num = 18;
				}
				continue;
				end_IL_000c:
				break;
			}
			obj = ((BattleScriptComponent)(script)).BattleTeamList;
			goto IL_09f3;
			IL_09f3:
			obj2 = obj;
			num = 13;
			goto IL_000c;
			IL_020c:
			if (teamComponent == null)
			{
				obj = null;
				goto IL_09f3;
			}
			num = 8;
			goto IL_000c;
		}

		private unsafe static void CopyScript(BattleWorldSnapshot snapshot, BattleScriptComponent script)
		{
			if (script == null)
			{
				return;
			}
			int num = 27;
			BattleWorldSnapshot battleWorldSnapshot24 = default;
			int num13 = default;
			BattleStateComponent battleStateComponent = default;
			BattleWorldSnapshot battleWorldSnapshot13 = default;
			BattleWorldSnapshot battleWorldSnapshot16 = default;
			BattleWorldSnapshot battleWorldSnapshot10 = default;
			DecisionContext decisionContext = default;
			PassiveSkillInstance passiveSkillInstance = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			BattleWorldSnapshot battleWorldSnapshot18 = default;
			int num9 = default;
			object obj2 = default;
			BattleWorldSnapshot battleWorldSnapshot11 = default;
			Dictionary<int, int> dictionary = default;
			int num5 = default;
			int num6 = default;
			object obj3 = default;
			object obj = default;
			BattleWorldSnapshot battleWorldSnapshot5 = default;
			BattleWorldSnapshot battleWorldSnapshot25 = default;
			int num14 = default;
			BattleWorldSnapshot battleWorldSnapshot8 = default;
			TeamEntity teamEntity = default;
			int num7 = default;
			List<TeamEntity> list = default;
			List<int> list3 = default;
			BattleWorldSnapshot battleWorldSnapshot4 = default;
			BattleGuide value = default;
			BattleWorldSnapshot battleWorldSnapshot21 = default;
			int num11 = default;
			BattleWorldSnapshot battleWorldSnapshot20 = default;
			int num10 = default;
			while (true)
			{
				BattleWorldSnapshot battleWorldSnapshot12;
				string text2;
				BattleWorldSnapshot battleWorldSnapshot15;
				int num8;
				BattleWorldSnapshot battleWorldSnapshot9;
				int num4;
				BattleWorldSnapshot battleWorldSnapshot23;
				BattleWorldSnapshot battleWorldSnapshot17;
				BattleWorldSnapshot battleWorldSnapshot19;
				string text3;
				BattleWorldSnapshot battleWorldSnapshot6;
				string text;
				BattleWorldSnapshot battleWorldSnapshot7;
				int num3;
				BattleWorldSnapshot battleWorldSnapshot;
				int num2;
				BattleWorldSnapshot battleWorldSnapshot3;
				BattleWorldSnapshot battleWorldSnapshot22;
				int num12;
				BattleWorldSnapshot battleWorldSnapshot14;
				switch (num)
				{
				case 22:
					((BattleWorldSnapshot)(battleWorldSnapshot24)).SceneId = (num13);
					((BattleWorldSnapshot)(snapshot)).EnemyTeamChangePending = ((BattleWorldChannel.IsEnemyTeamChangePending((BattleScriptComponent)(script), (BattleStateComponent)(battleStateComponent)) ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).ShownUnlockRoundMask = (BattleWorldChannel.RoundMask((List<int>)(((BattleScriptComponent)(script)).ExtraUnlockedFeatureIds)));
					if (battleStateComponent != null)
					{
						num = 26;
						continue;
					}
					goto IL_015e;
				case 12:
					battleWorldSnapshot12 = battleWorldSnapshot13;
					text2 = "";
					goto IL_0a59;
				case 1:
					battleWorldSnapshot15 = battleWorldSnapshot16;
					num8 = 0;
					break;
				case 6:
					battleWorldSnapshot9 = battleWorldSnapshot10;
					num4 = 0;
					goto IL_0afb;
				case 32:
					((BattleWorldSnapshot)(snapshot)).InitTeam = ((((BattleScriptComponent)(script)).BInitTeam ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).Inited = ((((BattleScriptComponent)(script)).BInit ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).AutoReplayOperations = ((((BattleScriptComponent)(script)).AutoReplayOperations ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).ResetRandSeed = ((((BattleScriptComponent)(script)).ResetRandSeed ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).ReplayPauseFrame = (((BattleScriptComponent)(script)).ReplayStopFrame);
					((BattleWorldSnapshot)(snapshot)).ScriptType = (VGame.Battle.Model.EScriptType)((int)((BattleScriptComponent)(script)).ScriptType);
					((BattleWorldSnapshot)(snapshot)).Fake = ((((BattleScriptComponent)(script)).bFake ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).FakeTurnStartFrame = (((BattleScriptComponent)(script)).fakeTurnStartFrame);
					((BattleWorldSnapshot)(snapshot)).CurFakeTurn = (((BattleScriptComponent)(script)).CurFakeTurn);
					((BattleWorldSnapshot)(snapshot)).DebugPerform = ((((BattleScriptComponent)(script)).DebugPerformLog ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).DebugStartDis = (((BattleScriptComponent)(script)).DebugStartDistance);
					decisionContext = ((BattleScriptComponent)(script)).DecisionCtx;
					if (decisionContext != null)
					{
						num = 30;
						continue;
					}
					goto IL_00c7;
				case 29:
					passiveSkillInstance = ((BattleScriptComponent)(script)).RoundFeature;
					battleWorldSnapshot23 = snapshot;
					if (passiveSkillInstance != null)
					{
						battleWorldSnapshot2 = battleWorldSnapshot23;
						num = 35;
						continue;
					}
					goto IL_09fd;
				case 13:
					battleWorldSnapshot17 = battleWorldSnapshot16;
					if (decisionContext.decisionSubState == (EDecisionSubState)2)
					{
						battleWorldSnapshot16 = battleWorldSnapshot17;
						num = 5;
						continue;
					}
					goto IL_0b35;
				case 38:
					((BattleWorldSnapshot)(battleWorldSnapshot18)).CurFeatureId = (num9);
					((BattleWorldSnapshot)(snapshot)).CurFeatureType = ((int)((BattleScriptComponent)(script)).curRoundFeatureType);
					battleWorldSnapshot19 = snapshot;
					text3 = ((BattleScriptComponent)(script)).RoundFeatureName;
					if (text3 == null)
					{
						obj2 = text3;
						battleWorldSnapshot11 = battleWorldSnapshot19;
						num = 8;
						continue;
					}
					goto IL_0a39;
				case 18:
				{
					if (dictionary.TryGetValue(num5, out var value2))
					{
						num6 = value2;
					}
					goto IL_0973;
				}
				case 19:
					((BattleWorldSnapshot)(battleWorldSnapshot13)).CurFeatureIcon = (string)(obj3);
					battleWorldSnapshot6 = snapshot;
					text = ((BattleScriptComponent)(script)).RoundFeatureDesc;
					if (text == null)
					{
						obj = text;
						battleWorldSnapshot5 = battleWorldSnapshot6;
						num = 0;
						continue;
					}
					goto IL_0a79;
				case 8:
					battleWorldSnapshot19 = battleWorldSnapshot11;
					text3 = "";
					goto IL_0a39;
				case 0:
					battleWorldSnapshot6 = battleWorldSnapshot5;
					text = "";
					goto IL_0a79;
				case 39:
					((BattleWorldSnapshot)(battleWorldSnapshot25)).LocalEditing = (((byte)num14)) != 0;
					goto IL_00c7;
				case 14:
					battleWorldSnapshot7 = battleWorldSnapshot8;
					num3 = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_09df;
				case 11:
					battleWorldSnapshot = battleWorldSnapshot2;
					num2 = ((PassiveSkillInstance)(passiveSkillInstance)).skill.skillID;
					goto IL_0a19;
				case 26:
					((BattleWorldSnapshot)(snapshot)).Fail = ((((BattleStateComponent)(battleStateComponent)).bFail ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).Seed = (((BattleStateComponent)(battleStateComponent)).Seed);
					((BattleWorldSnapshot)(snapshot)).BattleMode = (ePVEMode)((int)((BattleStateComponent)(battleStateComponent)).BattleMode);
					goto IL_015e;
				case 25:
					if ((uint)num7 < (uint)list.Count)
					{
						num = 16;
						continue;
					}
					goto IL_03e5;
				case 15:
					((BattleWorldSnapshot)(snapshot)).DecisionCountDownTime = (((BattleScriptComponent)(script)).DecisionCountDownTime);
					((BattleWorldSnapshot)(snapshot)).DecisionForceOpen = ((((BattleScriptComponent)(script)).DecisionForceOpen ? ((byte)1) : ((byte)0))) != 0;
					list3 = ((BattleScriptComponent)(script)).SceneFeatureIds;
					if (list3 == null)
					{
						return;
					}
					num = 31;
					continue;
				case 33:
					battleWorldSnapshot3 = battleWorldSnapshot4;
					if (((Entity)(((Entity)(script)).CurrentScene())).GetComponent<BattleGuideComponent>() != null)
					{
						battleWorldSnapshot4 = battleWorldSnapshot3;
						num = 21;
						continue;
					}
					goto IL_0ac1;
				case 28:
					if (num5 < list3.Count)
					{
						num = 2;
						continue;
					}
					return;
				default:
					((BattleWorldSnapshot)(snapshot)).CurRound = (((BattleScriptComponent)(script)).CurRound);
					((BattleWorldSnapshot)(snapshot)).RoundTotal = (((BattleScriptComponent)(script)).RoundTotal);
					((BattleWorldSnapshot)(snapshot)).RoundStarted = ((((BattleScriptComponent)(script)).IsRoundStart() ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).InBattle = ((((BattleScriptComponent)(script)).IsInBattle() ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).WaitPauseTeamId = (((BattleScriptComponent)(script)).WaitPauseTeamId);
					((BattleWorldSnapshot)(snapshot)).CurRoundScore0 = (BattleWorldChannel.ScoreAt((List<int>)(((BattleScriptComponent)(script)).RoundScore), (ExprUtility.Multiply((-1691519837), (0)))));
					((BattleWorldSnapshot)(snapshot)).CurRoundScore1 = (BattleWorldChannel.ScoreAt((List<int>)(((BattleScriptComponent)(script)).RoundScore), (1)));
					((BattleWorldSnapshot)(snapshot)).TotalRoundScore0 = (BattleWorldChannel.ScoreAt((List<int>)(((BattleScriptComponent)(script)).TotalScore), (0)));
					((BattleWorldSnapshot)(snapshot)).TotalRoundScore1 = (BattleWorldChannel.ScoreAt((List<int>)(((BattleScriptComponent)(script)).TotalScore), (1)));
					((BattleWorldSnapshot)(snapshot)).LastAgainstNid = ((int)((BattleScriptComponent)(script)).LastAgainstNumericId);
					list = ((BattleScriptComponent)(script)).BattleTeamList;
					num7 = ((BattleScriptComponent)(script)).ExecutantTeamIndex;
					if (list != null)
					{
						num = 25;
						continue;
					}
					goto IL_03e5;
				case 9:
					battleWorldSnapshot22 = battleWorldSnapshot4;
					num12 = ((value.Timing == (EBattleGuideTiming)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
					goto IL_0acf;
				case 30:
					((BattleWorldSnapshot)(snapshot)).DecisionState = (EBattleState)((int)decisionContext.battleState);
					((BattleWorldSnapshot)(snapshot)).DecisionSubState = (EDecisionSubState)((int)decisionContext.decisionSubState);
					battleWorldSnapshot17 = snapshot;
					if (decisionContext.battleState == (EBattleState)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						battleWorldSnapshot16 = battleWorldSnapshot17;
						num = 13;
						continue;
					}
					goto IL_0b35;
				case 23:
					battleWorldSnapshot14 = battleWorldSnapshot8;
					if (((Entity)(teamEntity)).IsDisposed)
					{
						goto IL_09c3;
					}
					battleWorldSnapshot8 = battleWorldSnapshot14;
					num = 14;
					continue;
				case 21:
					battleWorldSnapshot3 = battleWorldSnapshot4;
					if (BattleGuideComponent.StaticRoundGuides.TryGetValue(((BattleWorldSnapshot)(snapshot)).CurRound, out value))
					{
						battleWorldSnapshot4 = battleWorldSnapshot3;
						num = 7;
						continue;
					}
					goto IL_0ac1;
				case 35:
					battleWorldSnapshot23 = battleWorldSnapshot2;
					if (((Entity)(passiveSkillInstance)).IsDisposed)
					{
						goto IL_09fd;
					}
					battleWorldSnapshot2 = battleWorldSnapshot23;
					num = 11;
					continue;
				case 34:
					((BattleWorldSnapshot)(snapshot)).AddFeature((list3[num5]), (num6));
					num5 = ExprUtility.Add((num5), (1));
					goto IL_0966;
				case 24:
					((BattleWorldSnapshot)(battleWorldSnapshot5)).CurFeatureDesc = (string)(obj);
					((BattleWorldSnapshot)(snapshot)).BattleEnd = ((((BattleScriptComponent)(script)).BBattleEnd ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).LastAgainstIsFirst = ((((BattleScriptComponent)(script)).LastAgainstWasFirst ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).LastAgainstWinnerTeamId = (BattleWorldChannel.WinnerTeamId((BattleScriptComponent)(script)));
					((BattleWorldSnapshot)(snapshot)).CurSpChapterId = (((BattleScriptComponent)(script)).CurSpChapterID);
					((BattleWorldSnapshot)(snapshot)).InPreBattle = ((((BattleScriptComponent)(script)).bInPreBattle ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).RealStartBattle = ((((BattleScriptComponent)(script)).RealStartBattle ? ((byte)1) : ((byte)0))) != 0;
					((BattleWorldSnapshot)(snapshot)).CurTurn = (((BattleScriptComponent)(script)).TurnIndex);
					((BattleWorldSnapshot)(snapshot)).ScriptFrame = (((BattleScriptComponent)(script)).curFrame);
					((BattleWorldSnapshot)(snapshot)).AgainstMidPoint = (((BattleScriptComponent)(script)).AgainstMidPointPosition);
					((BattleWorldSnapshot)(snapshot)).DirectorSkillTeamId = (((BattleScriptComponent)(script)).DirectorSkillTeamId);
					((BattleWorldSnapshot)(snapshot)).BattleId = (((BattleScriptComponent)(script)).BattleId);
					battleWorldSnapshot3 = snapshot;
					if (((BattleScriptComponent)(script)).BattleId == ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0DungeonID)
					{
						battleWorldSnapshot4 = battleWorldSnapshot3;
						num = 33;
						continue;
					}
					goto IL_0ac1;
				case 3:
					battleWorldSnapshot22 = battleWorldSnapshot4;
					num12 = 0;
					goto IL_0acf;
				case 10:
					((BattleWorldSnapshot)(battleWorldSnapshot21)).ExecutantTeamId = (num11);
					goto IL_03e5;
				case 40:
					((BattleWorldSnapshot)(battleWorldSnapshot20)).ShowTeamEditorGuide = (((byte)num10)) != 0;
					((BattleWorldSnapshot)(snapshot)).PreBattleType = (EPreBattleType)((int)((BattleScriptComponent)(script)).preBattleType);
					((BattleWorldSnapshot)(snapshot)).SkipOpening = ((((BattleScriptComponent)(script)).SkipOpening ? ((byte)1) : ((byte)0))) != 0;
					battleStateComponent = ((BattleScriptComponent)(script)).GetBattleStateComp();
					if (battleStateComponent == null)
					{
						battleWorldSnapshot10 = snapshot;
						num = 6;
					}
					else
					{
						battleWorldSnapshot10 = snapshot;
						num = 17;
					}
					continue;
				case 5:
					battleWorldSnapshot17 = battleWorldSnapshot16;
					if (battleStateComponent != null)
					{
						battleWorldSnapshot16 = battleWorldSnapshot17;
						num = 37;
						continue;
					}
					goto IL_0b35;
				case 37:
				{
					battleWorldSnapshot15 = battleWorldSnapshot16;
					List<int> list2 = ((BattleScriptComponent)(script)).EditingTeamIds;
					SID sID = ((BattleStateComponent)(battleStateComponent)).MyTeamSid;
					num8 = (list2.Contains(((SID*)((nint)(&sID)))->RoleIndex) ? 1 : 0);
					break;
				}
				case 31:
					dictionary = ((BattleScriptComponent)(script)).SceneFeatureResults;
					num5 = 0;
					goto IL_0966;
				case 2:
					num6 = -1;
					if (dictionary != null)
					{
						num = 18;
						continue;
					}
					goto IL_0973;
				case 16:
					teamEntity = list[num7];
					battleWorldSnapshot14 = snapshot;
					if (teamEntity != null)
					{
						battleWorldSnapshot8 = battleWorldSnapshot14;
						num = 23;
						continue;
					}
					goto IL_09c3;
				case 36:
					((BattleWorldSnapshot)(battleWorldSnapshot11)).CurFeatureName = (string)(obj2);
					battleWorldSnapshot12 = snapshot;
					text2 = ((BattleScriptComponent)(script)).RoundFeatureIcon;
					if (text2 == null)
					{
						obj3 = text2;
						battleWorldSnapshot13 = battleWorldSnapshot12;
						num = 12;
						continue;
					}
					goto IL_0a59;
				case 17:
					battleWorldSnapshot9 = battleWorldSnapshot10;
					num4 = ((BattleStateComponent)(battleStateComponent)).SceneId;
					goto IL_0afb;
				case 20:
					battleWorldSnapshot7 = battleWorldSnapshot8;
					num3 = 0;
					goto IL_09df;
				case 7:
					battleWorldSnapshot3 = battleWorldSnapshot4;
					if (value.Type == (EBattleGuideType)2)
					{
						battleWorldSnapshot4 = battleWorldSnapshot3;
						num = 9;
						continue;
					}
					goto IL_0ac1;
				case 4:
					{
						battleWorldSnapshot = battleWorldSnapshot2;
						num2 = 0;
						goto IL_0a19;
					}
					IL_0a79:
					obj = text;
					battleWorldSnapshot5 = battleWorldSnapshot6;
					num = 24;
					continue;
					IL_0973:
					num = 34;
					continue;
					IL_0a39:
					obj2 = text3;
					battleWorldSnapshot11 = battleWorldSnapshot19;
					num = 36;
					continue;
					IL_0966:
					num = 28;
					continue;
					IL_0a59:
					obj3 = text2;
					battleWorldSnapshot13 = battleWorldSnapshot12;
					num = 19;
					continue;
					IL_0b35:
					battleWorldSnapshot16 = battleWorldSnapshot17;
					num = 1;
					continue;
					IL_09c3:
					battleWorldSnapshot8 = battleWorldSnapshot14;
					num = 20;
					continue;
					IL_0acf:
					num10 = num12;
					battleWorldSnapshot20 = battleWorldSnapshot22;
					num = 40;
					continue;
					IL_09fd:
					battleWorldSnapshot2 = battleWorldSnapshot23;
					num = 4;
					continue;
					IL_015e:
					num = 32;
					continue;
					IL_0ac1:
					battleWorldSnapshot4 = battleWorldSnapshot3;
					num = 3;
					continue;
					IL_00c7:
					num = 15;
					continue;
					IL_03e5:
					num = 29;
					continue;
					IL_0a19:
					num9 = num2;
					battleWorldSnapshot18 = battleWorldSnapshot;
					num = 38;
					continue;
					IL_09df:
					num11 = num3;
					battleWorldSnapshot21 = battleWorldSnapshot7;
					num = 10;
					continue;
					IL_0afb:
					num13 = num4;
					battleWorldSnapshot24 = battleWorldSnapshot9;
					num = 22;
					continue;
				}
				num14 = num8;
				battleWorldSnapshot25 = battleWorldSnapshot15;
				num = 39;
			}
		}

		private static bool IsEnemyTeamChangePending(BattleScriptComponent script, BattleStateComponent battleState)
		{
			int num = 4;
			EnemyTeamChangeComponent enemyTeamChangeComponent = default;
			int num3 = default;
			int num2 = default;
			object obj = default;
			List<TeamEntity> list = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					obj2 = null;
					goto IL_023a;
				case 2:
					if (((EnemyTeamChangeComponent)(enemyTeamChangeComponent)).IsEnemySide((BattleStateComponent)(battleState)))
					{
						num = 0;
						break;
					}
					goto IL_0060;
				case 7:
					num3 = 0;
					goto IL_0151;
				case 0:
					if (!((EnemyTeamChangeComponent)(enemyTeamChangeComponent)).IsApplied((num2)))
					{
						num = 3;
						break;
					}
					goto IL_0060;
				case 15:
					enemyTeamChangeComponent = (EnemyTeamChangeComponent)obj;
					if (enemyTeamChangeComponent != null)
					{
						num = 2;
						break;
					}
					goto IL_0060;
				case 1:
				{
					TeamEntity teamEntity2 = list[num3];
					if (teamEntity2 == null)
					{
						teamEntity = teamEntity2;
						num = 6;
					}
					else
					{
						teamEntity = teamEntity2;
						num = 8;
					}
					break;
				}
				case 8:
					obj2 = ((Entity)(teamEntity)).GetComponent<EnemyTeamChangeComponent>();
					goto IL_023a;
				case 16:
					if (((BattleStateComponent)(battleState)).IsPvp())
					{
						goto IL_0057;
					}
					num = 11;
					break;
				default:
					list = ((BattleScriptComponent)(script)).BattleTeamList;
					if (list != null && battleState != null)
					{
						num = 16;
						break;
					}
					goto IL_0057;
				case 10:
					if (num2 <= 3)
					{
						num = 7;
						break;
					}
					goto IL_01e1;
				case 12:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num3 += 1;
					goto IL_0151;
				case 9:
					num = ((num3 < list.Count) ? 1 : 13);
					break;
				case 11:
					num2 = ((BattleScriptComponent)(script)).CurRound + (1);
					if (num2 >= 2)
					{
						num = 10;
						break;
					}
					goto IL_01e1;
				case 13:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_01e1:
					num = 14;
					break;
					IL_023a:
					obj = obj2;
					num = 15;
					break;
					IL_0151:
					num = 9;
					break;
					IL_0057:
					num = 12;
					break;
					IL_0060:
					num = 5;
					break;
				}
			}
		}

		private static int RoundMask(List<int> rounds)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = 0;
					goto IL_00af;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00af;
				case 5:
					num3 |= (1) << (rounds[num2] & (31));
					goto IL_005f;
				case 3:
					if (num2 < rounds.Count)
					{
						num = 1;
						continue;
					}
					return num3;
				case 1:
					{
						if ((uint)rounds[num2] < (uint)32)
						{
							num = 5;
							continue;
						}
						goto IL_005f;
					}
					IL_00af:
					num = 3;
					continue;
					IL_005f:
					num = 2;
					continue;
				}
				num3 = 0;
				if (rounds != null)
				{
					num = 4;
					continue;
				}
				return num3;
			}
		}

		private static int ScoreAt(List<int> scores, int index)
		{
			int num;
			if (scores != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0048;
			IL_0048:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 1:
					return scores[index];
				}
				if ((uint)index >= (uint)scores.Count)
				{
					break;
				}
				num = 1;
			}
			goto IL_0048;
		}

		private int CopyNumerics(BattleWorldSnapshot snapshot, NumericComponent numeric)
		{
			int[] array = default;
			int num3 = default;
			int num2 = default;
						goto __obf_state_68_default;
			__obf_state_68_default:
				array = activeNumericIds;
				if (array != null)
				{
					goto __obf_state_68_5;
				}
				goto IL_0060;
			__obf_state_68_5:
				if (array.Length != 0 && numeric != null)
				{
					goto __obf_state_68_2;
				}
				goto IL_0060;
			__obf_state_68_3:
				if (num3 < array.Length)
				{
					goto __obf_state_68_0;
				}
				return num2;
			__obf_state_68_4:
				num2 = ((BattleWorldSnapshot)(snapshot)).BeginNumerics((array.Length));
				num3 = 0;
				goto IL_00da;
			__obf_state_68_0:
				((BattleWorldSnapshot)(snapshot)).SetNumeric((ExprUtility.Add((num2), (num3))), (BattleWorldChannel.ReadFinal((NumericComponent)(numeric), (ENumericId)(array[num3]))));
				num3 += 1;
				goto IL_00da;
			__obf_state_68_2:
				{
					if (!((Entity)(numeric)).IsDisposed)
					{
						goto __obf_state_68_4;
					}
					goto IL_0060;
				}
			IL_00da:
				goto __obf_state_68_3;
			IL_0060:
				return -1;


		}

		private static PassiveSlot FindSlot(Entity owner, EPSkillSlotType type)
		{
			if (owner != null)
			{
				int num = 1;
				PassiveSlotComponent passiveSlotComponent = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (((PassiveSlotComponent)(passiveSlotComponent)).Slots != null)
						{
							num = 3;
							continue;
						}
						goto IL_002c;
					case 0:
						passiveSlotComponent = ((Entity)(owner)).GetComponent<PassiveSlotComponent>();
						if (passiveSlotComponent != null)
						{
							num = 4;
							continue;
						}
						goto IL_002c;
					case 4:
						if (!((Entity)(passiveSlotComponent)).IsDisposed)
						{
							num = 2;
							continue;
						}
						goto IL_002c;
					case 3:
						{
							return ((PassiveSlotComponent)(passiveSlotComponent)).GetSlot((EPSkillSlotType)((int)type));
						}
						IL_002c:
						return null;
					}
					if (((Entity)(owner)).IsDisposed)
					{
						break;
					}
					num = 0;
				}
			}
			return null;
		}

		private static void AppendBuffs(BattleWorldSnapshot snapshot, Entity owner)
		{
			if (owner == null)
			{
				return;
			}
			int num = 3;
			BuffViewComponent buffViewComponent = default;
			Dictionary<long, BuffViewInfo> dictionary = default;
			KeyValuePair<long, BuffViewInfo> current = default;
			BuffViewInfo value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					buffViewComponent = ((Entity)(owner)).GetComponent<BuffViewComponent>();
					if (buffViewComponent == null)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					dictionary = ((BuffViewComponent)(buffViewComponent)).GetAllBuffs();
					if (dictionary == null)
					{
						return;
					}
					num = 0;
					break;
				default:
					if (!((Entity)(owner)).IsDisposed)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					if (!((Entity)(buffViewComponent)).IsDisposed)
					{
						num = 1;
						break;
					}
					return;
				case 0:
				{
					Dictionary<long, BuffViewInfo>.Enumerator enumerator = dictionary.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									value = current.Value;
									if (value != null)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
								{
									ref BattleWorldBuff reference = ref ((BattleWorldSnapshot)(snapshot)).AddBuff();
									reference.Handler = current.Key;
									reference.BuffId = value.id;
									reference.Level = value.level;
									reference.ViewState = value.viewState;
									reference.ValueState = value.valueState;
									reference.ValueInt = value.value_int;
									reference.ValueFp = value.value_fp;
									break;
								}
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return;
								}
								break;
							}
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
				}
				}
			}
		}

		private unsafe static void AppendSkills(BattleWorldSnapshot snapshot, PassiveSlot slot, BattleStatisticComponent statistics, int group, int configId)
		{
			if (slot == null)
			{
				return;
			}
			int num = 2;
			int num2 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			List<PassiveSkillInstance> list = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_019e;
				case 1:
					passiveSkillInstance = list[num2];
					if (passiveSkillInstance != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					if (num2 >= list.Count)
					{
						return;
					}
					num = 1;
					continue;
				default:
					if (((Entity)(slot)).IsDisposed)
					{
						return;
					}
					num = 6;
					continue;
				case 7:
					if (!((Entity)(passiveSkillInstance)).IsDisposed)
					{
						num = 5;
						continue;
					}
					break;
				case 6:
					list = ((PassiveSlot)(slot)).Skills;
					if (list != null)
					{
						num = 3;
						continue;
					}
					return;
				case 5:
				{
					ref BattleWorldSkill reference = ref ((BattleWorldSnapshot)(snapshot)).AddSkill();
					PassiveSkillInfo passiveSkillInfo = ((PassiveSkillInstance)(passiveSkillInstance)).skill;
					reference.SkillId = passiveSkillInfo.skillID;
					reference.Level = passiveSkillInfo.level;
					reference.SourceId = passiveSkillInfo.SourceID;
					reference.SourceType = passiveSkillInfo.sourceType;
					FP fP = ((PassiveSkillInstance)(passiveSkillInstance)).CurCharge;
					reference.CurCharge = ((FP*)((nint)(&fP)))->AsInt();
					fP = ((PassiveSkillInstance)(passiveSkillInstance)).GetCostCharge();
					reference.CostCharge = ((FP*)((nint)(&fP)))->AsInt();
					reference.AttrInsufficient = ((PassiveSkillInstance)(passiveSkillInstance)).bAttrInsufficient;
					reference.UseCount = BattleWorldChannel.SkillUseCount((BattleStatisticComponent)(statistics), (group), (configId), (passiveSkillInfo.skillID));
					reference.Rarity = passiveSkillInfo.rarity;
					break;
				}
				case 3:
					{
						num2 = 0;
						goto IL_019e;
					}
					IL_019e:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		private static int SkillUseCount(BattleStatisticComponent statistics, int group, int configId, int skillId)
		{
			int num;
			if (statistics != null)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_003c;
			IL_003c:
			num = 3;
			goto IL_000c;
			IL_000c:
			Dictionary<int, TeamStatisticData> dictionary = default;
			Dictionary<int, CharacterStatisticData> characterData = default;
			CharacterStatisticData value = default;
			TeamStatisticData value2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					dictionary = ((BattleStatisticComponent)(statistics)).TeamStatistics;
					if (dictionary != null)
					{
						num = 5;
						continue;
					}
					goto IL_0089;
				case 3:
					return ExprUtility.Multiply((-1691519837), (0));
				case 8:
					if (!characterData.TryGetValue(configId, out value) || value == null)
					{
						goto IL_0077;
					}
					num = 7;
					continue;
				case 6:
					return 0;
				case 5:
					if (dictionary.TryGetValue(group, out value2) && value2 != null)
					{
						num = 1;
						continue;
					}
					goto IL_0089;
				case 2:
					return 0;
				case 1:
					characterData = value2.CharacterData;
					if (characterData != null)
					{
						num = 8;
						continue;
					}
					goto IL_0077;
				case 7:
					{
						return ((CharacterStatisticData)(value)).GetSkillUseCount((skillId));
					}
					IL_0089:
					num = 2;
					continue;
					IL_0077:
					num = 6;
					continue;
				}
				if (((Entity)(statistics)).IsDisposed)
				{
					break;
				}
				num = 4;
			}
			goto IL_003c;
		}

		private static FP ReadAvgVelocity(Unit unit)
		{
			VelocityOnceComponent velocityOnceComponent = default;
			SimpleMoveComponent simpleMoveComponent = default;
						goto __obf_state_69_default;
			__obf_state_69_3:
				velocityOnceComponent = ((Entity)(simpleMoveComponent)).GetComponent<VelocityOnceComponent>();
				if (velocityOnceComponent != null)
				{
					goto __obf_state_69_2;
				}
				goto IL_008c;
			__obf_state_69_4:
				if (((VelocityOnceComponent)(velocityOnceComponent)).VelocityQueue == null)
				{
					goto IL_008c;
				}
				goto __obf_state_69_1;
			__obf_state_69_default:
				simpleMoveComponent = ((Entity)(unit)).GetComponent<SimpleMoveComponent>();
				if (simpleMoveComponent != null)
				{
					goto __obf_state_69_0;
				}
				goto IL_0086;
			__obf_state_69_2:
				if (!((Entity)(velocityOnceComponent)).IsDisposed)
				{
					goto __obf_state_69_4;
				}
				goto IL_008c;
			__obf_state_69_0:
				if (!((Entity)(simpleMoveComponent)).IsDisposed)
				{
					goto __obf_state_69_3;
				}
				goto IL_0086;
			__obf_state_69_1:
				{
					return ((VelocityOnceComponent)(velocityOnceComponent)).CalcAvgVelocity();
				}
			IL_008c:
				return FP.Zero;
			IL_0086:
				return FP.Zero;


		}

		private static void AppendTokenStates(BattleWorldSnapshot snapshot, NumericComponent numeric)
		{
			if (numeric == null)
			{
				return;
			}
			int num = 1;
			Dictionary<ETokenType, int> dictionary = default;
			KeyValuePair<ETokenType, int> current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					dictionary = ((NumericComponent)(numeric)).TokenStates;
					if (dictionary == null)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (((Entity)(numeric)).IsDisposed)
					{
						return;
					}
					num = 0;
					break;
				case 2:
				{
					Dictionary<ETokenType, int>.Enumerator enumerator = dictionary.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									((BattleWorldSnapshot)(snapshot)).AddTokenState((ETokenType)((int)current.Key), (current.Value));
									break;
								default:
									current = enumerator.Current;
									if (current.Value != 0)
									{
										num = 1;
										continue;
									}
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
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
				}
				}
			}
		}

		private static void AppendStateTags(BattleWorldSnapshot snapshot, BattleScriptComponent script, long unitId)
		{
			if (script == null)
			{
				return;
			}
			int num = 2;
			Dictionary<long, Dictionary<EStateTag, int>> dictionary = default;
			Dictionary<EStateTag, int> value = default;
			KeyValuePair<EStateTag, int> current = default;
			while (true)
			{
				switch (num)
				{
				default:
					dictionary = ((BattleScriptComponent)(script)).StateTagCounts;
					if (dictionary == null)
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if (dictionary.TryGetValue(unitId, out value) && value != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
				{
					Dictionary<EStateTag, int>.Enumerator enumerator = value.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								default:
									current = enumerator.Current;
									if (current.Value > 0)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									((BattleWorldSnapshot)(snapshot)).AddStateTag((EStateTag)((int)current.Key), (current.Value));
									break;
								}
								break;
							}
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
				}
				}
			}
		}

		private static void AppendTactics(BattleWorldSnapshot snapshot, List<TacticInfo> tactics)
		{
			if (tactics == null)
			{
				return;
			}
			int num2 = default;
						goto __obf_state_70_default;
			__obf_state_70_default:
				num2 = 0;
				goto IL_0040;
			__obf_state_70_1:
				if (num2 < tactics.Count)
				{
					goto __obf_state_70_2;
				}
				return;
			__obf_state_70_2:
				{
					((BattleWorldSnapshot)(snapshot)).AddTactic(((int)tactics[num2].type), (tactics[num2].idx));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0040;
				}
			IL_0040:
				goto __obf_state_70_1;


		}

		private BattleTeamBuild BuildOf(TeamEntity team, BattleBuildConf conf)
		{
			int num = 3;
			TeamBuildCache value = default;
			TeamSaveData teamSaveData = default;
			BattleBuildConf battleBuildConf2 = default;
			BattleBuildConf source = default;
			object dataSource = default;
			while (true)
			{
				BattleBuildConf battleBuildConf;
				object obj;
				switch (num)
				{
				case 5:
					if (value.Version == teamDataVersion)
					{
						num = 7;
						break;
					}
					goto IL_0049;
				case 7:
					return value.Build;
				case 4:
				{
					TeamSaveData teamSaveData2 = ((TeamEntity)(team)).SaveData;
					if (teamSaveData2 == null)
					{
						teamSaveData = teamSaveData2;
						battleBuildConf2 = conf;
						num = 1;
					}
					else
					{
						teamSaveData = teamSaveData2;
						battleBuildConf2 = conf;
						num = 0;
					}
					break;
				}
				case 1:
					battleBuildConf = battleBuildConf2;
					obj = null;
					goto IL_00f1;
				case 2:
					if (((BattleTeamBuild)(value.Build)).Source == conf)
					{
						num = 5;
						break;
					}
					goto IL_0049;
				case 0:
					battleBuildConf = battleBuildConf2;
					obj = ((TeamSaveData)(teamSaveData)).Clone();
					goto IL_00f1;
				default:
					if (teamBuilds.TryGetValue(((TeamEntity)(team)).TeamId, out value))
					{
						num = 2;
						break;
					}
					goto IL_0049;
				case 6:
					{
						BattleTeamBuild battleTeamBuild = new BattleTeamBuild(source, (TeamSaveData)dataSource, ((TeamEntity)(team)).ExtraBuildData);
						teamBuilds[((TeamEntity)(team)).TeamId] = new TeamBuildCache
						{
							Build = battleTeamBuild,
							Version = teamDataVersion
						};
						return battleTeamBuild;
					}
					IL_0049:
					num = 4;
					break;
					IL_00f1:
					dataSource = obj;
					source = battleBuildConf;
					num = 6;
					break;
				}
			}
		}

		private unsafe static void FillChessIds(BattleWorldSnapshot snapshot, TeamEntity team, int start, int count)
		{
			int num4 = default;
			int num3 = default;
			int num2 = default;
						goto __obf_state_71_default;
			__obf_state_71_1:
				num4 += 1;
				goto IL_0028;
			__obf_state_71_default:
				num4 = start;
				goto IL_0028;
			__obf_state_71_0:
				if (num4 >= start + count)
				{
					return;
				}
				goto __obf_state_71_3;
			__obf_state_71_5:
				if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((num3), out *(int*)((UIntPtr)(&num2))))
				{
					goto __obf_state_71_4;
				}
				goto IL_0062;
			__obf_state_71_3:
				num3 = ((BattleWorldSnapshot)(snapshot)).MemberLogicIdAt((num4));
				if (num3 != 0)
				{
					goto __obf_state_71_5;
				}
				goto IL_0062;
			__obf_state_71_4:
				{
					ref BattleWorldUnit reference = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitRef((num2));
					reference.ChessId = ((TeamEntity)(team)).GetChessIDByTeamCode((reference.TeamCode));
					goto IL_0062;
				}
			IL_0062:
				goto __obf_state_71_1;
			IL_0028:
				goto __obf_state_71_0;


		}

		private static void AppendLogicBuffs(BattleWorldSnapshot snapshot, BuffComponent buffComp)
		{
			if (buffComp == null)
			{
				return;
			}
			int num = 2;
			SimpleBuff simpleBuff = default;
			List<SimpleBuff> list = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				VGame.Battle.Model.BuffGraph buffGraph;
				switch (num)
				{
				default:
					if (((Entity)(buffComp)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 5:
				{
					ref BattleWorldLogicBuff reference = ref ((BattleWorldSnapshot)(snapshot)).AddLogicBuff();
					reference.ConfigId = simpleBuff.buffConfigId;
					reference.Level = simpleBuff.level;
					reference.Name = simpleBuff.graph.name;
					goto IL_009d;
				}
				case 6:
					simpleBuff = list[num2];
					buffGraph = simpleBuff?.graph;
					break;
				case 0:
					if (num2 < list.Count)
					{
						num = 6;
						continue;
					}
					return;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a8;
				case 4:
					if (obj != null)
					{
						num = 5;
						continue;
					}
					goto IL_009d;
				case 3:
					{
						list = ((BuffComponent)(buffComp)).buffs;
						num2 = 0;
						goto IL_00a8;
					}
					IL_00a8:
					num = 0;
					continue;
					IL_009d:
					num = 1;
					continue;
				}
				obj = buffGraph;
				num = 4;
			}
		}

		private static int AppendTacticFeatures(BattleWorldSnapshot snapshot, BattleBuildConf conf, EAgainstTag tag)
		{
			int num3 = default;
			List<int> value = default;
			Dictionary<EAgainstTag, List<int>> tacticFeatureDic = default;
			int num2 = default;
						goto __obf_state_72_default;
			__obf_state_72_4:
				num3 = 0;
				goto IL_0034;
			__obf_state_72_5:
				((BattleWorldSnapshot)(snapshot)).AddTacticFeature((value[num3]));
				num3 += 1;
				goto IL_0034;
			__obf_state_72_0:
				if (num3 >= value.Count)
				{
					goto IL_002b;
				}
				goto __obf_state_72_5;
			__obf_state_72_2:
				if (tacticFeatureDic.TryGetValue(tag, out value) && value != null)
				{
					goto __obf_state_72_4;
				}
				goto IL_002b;
			__obf_state_72_default:
				num2 = ((BattleWorldSnapshot)(snapshot)).TacticFeatureCount;
				tacticFeatureDic = conf.TacticFeatureDic;
				if (tacticFeatureDic != null)
				{
					goto __obf_state_72_2;
				}
				goto IL_002b;
			__obf_state_72_1:
				{
					return ((BattleWorldSnapshot)(snapshot)).TacticFeatureCount - num2;
				}
			IL_0034:
				goto __obf_state_72_0;
			IL_002b:
				goto __obf_state_72_1;


		}

		private static void AppendAgainstWins(BattleWorldSnapshot snapshot, BattleStatisticComponent statistics, TeamEntity team, int curRound)
		{
			if (statistics == null)
			{
				return;
			}
			int num = 0;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			int num4 = default;
			int num5 = default;
			TeamStatisticData value = default;
			TeamRoundData teamRoundData = default;
			Dictionary<int, TeamStatisticData> dictionary = default;
			BattleWorldSnapshot battleWorldSnapshot3 = default;
			int num3 = default;
			while (true)
			{
				BattleWorldSnapshot battleWorldSnapshot;
				int num2;
				switch (num)
				{
				case 5:
					battleWorldSnapshot = battleWorldSnapshot2;
					num2 = 0;
					break;
				case 10:
					num4 = 0;
					goto IL_0113;
				case 1:
					num5 = value.RoundData.Count;
					if (num5 > curRound)
					{
						num5 = curRound;
					}
					num = 10;
					continue;
				case 7:
					if (num4 >= num5)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					teamRoundData = value.RoundData[num4];
					if (teamRoundData != null)
					{
						battleWorldSnapshot2 = snapshot;
						num = 3;
					}
					else
					{
						battleWorldSnapshot2 = snapshot;
						num = 5;
					}
					continue;
				default:
					if (curRound <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 9;
					continue;
				case 8:
					if (dictionary.TryGetValue(((TeamEntity)(team)).TeamId, out value) && value != null)
					{
						num = 6;
						continue;
					}
					return;
				case 3:
					battleWorldSnapshot = battleWorldSnapshot2;
					num2 = (teamRoundData.bWinAgainst ? 1 : 0);
					break;
				case 2:
					((BattleWorldSnapshot)(battleWorldSnapshot3)).AddAgainstWin((((byte)num3)) != 0);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0113;
				case 9:
					dictionary = ((BattleStatisticComponent)(statistics)).TeamStatistics;
					if (dictionary != null)
					{
						num = 8;
						continue;
					}
					return;
				case 6:
					{
						if (value.RoundData != null)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_0113:
					num = 7;
					continue;
				}
				num3 = num2;
				battleWorldSnapshot3 = battleWorldSnapshot;
				num = 2;
			}
		}

		private static int WinnerTeamId(BattleScriptComponent script)
		{
			int num2 = default;
			List<TeamEntity> list = default;
			TeamEntity teamEntity = default;
						goto __obf_state_73_default;
			__obf_state_73_default:
				num2 = ((BattleScriptComponent)(script)).LastAgainstWinnerTeam;
				list = ((BattleScriptComponent)(script)).BattleTeamList;
				if (num2 >= 0 && list != null)
				{
					goto __obf_state_73_3;
				}
				goto IL_0022;
			__obf_state_73_3:
				if ((uint)num2 >= (uint)list.Count)
				{
					goto IL_0022;
				}
				goto __obf_state_73_0;
			__obf_state_73_0:
				teamEntity = list[num2];
				if (teamEntity != null)
				{
					goto __obf_state_73_1;
				}
				goto IL_0073;
			__obf_state_73_1:
				if (!((Entity)(teamEntity)).IsDisposed)
				{
					goto __obf_state_73_4;
				}
				goto IL_0073;
			__obf_state_73_4:
				{
					return ((TeamEntity)(teamEntity)).TeamId;
				}
			IL_0022:
				return -1;
			IL_0073:
				return -1;


		}

		private static void ReadMana(NumericComponent numeric, ref BattleWorldUnit state)
		{
			int num = 9;
			ref BattleWorldUnit reference9 = default;
			NumericInfo numericInfo = default;
			ref BattleWorldUnit reference4 = default;
			FP manaMax = default;
			ref BattleWorldUnit reference6 = default;
			ref BattleWorldUnit reference10 = default;
			FP mana = default;
			ref BattleWorldUnit reference3 = default;
			ref BattleWorldUnit reference = default;
			FP manaPercent = default;
			while (true)
			{
				ref BattleWorldUnit reference8;
				FP fP3;
				ref BattleWorldUnit reference7;
				ref BattleWorldUnit reference5;
				FP fP2;
				ref BattleWorldUnit reference2;
				FP fP;
				switch (num)
				{
				case 7:
					reference8 = ref reference9;
					fP3 = FP.Zero;
					goto IL_012c;
				default:
					numericInfo = BattleWorldChannel.NumericOf((NumericComponent)(numeric), (ENumericId)(ExprUtility.Add((-2060908889), (2060908989))));
					if (numericInfo == null)
					{
						reference9 = ref state;
						num = 7;
					}
					else
					{
						reference9 = ref state;
						num = 1;
					}
					break;
				case 5:
					reference4.ManaMax = manaMax;
					reference7 = ref state;
					if (numericInfo != null)
					{
						reference6 = ref reference7;
						num = 2;
						break;
					}
					goto IL_0170;
				case 6:
					reference5 = ref reference6;
					fP2 = FP.Zero;
					goto IL_018a;
				case 10:
					reference10.Mana = mana;
					if (numericInfo == null)
					{
						reference3 = ref state;
						num = 0;
					}
					else
					{
						reference3 = ref state;
						num = 8;
					}
					break;
				case 1:
					reference8 = ref reference9;
					fP3 = ((NumericInfo)(numericInfo)).Final;
					goto IL_012c;
				case 2:
					reference7 = ref reference6;
					if (!(((NumericInfo)(numericInfo)).Max) != (FP.Zero))
					{
						goto IL_0170;
					}
					reference6 = ref reference7;
					num = 3;
					break;
				case 3:
					reference5 = ref reference6;
					fP2 = ((NumericInfo)(numericInfo)).CurrentPercent;
					goto IL_018a;
				case 0:
					reference2 = ref reference3;
					fP = FP.Zero;
					goto IL_0154;
				case 8:
					reference2 = ref reference3;
					fP = ((NumericInfo)(numericInfo)).GetPartTotal((ENumericPart)(7));
					goto IL_0154;
				case 4:
					{
						reference.ManaPercent = manaPercent;
						return;
					}
					IL_0154:
					manaMax = fP;
					reference4 = ref reference2;
					num = 5;
					break;
					IL_0170:
					reference6 = ref reference7;
					num = 6;
					break;
					IL_018a:
					manaPercent = fP2;
					reference = ref reference5;
					num = 4;
					break;
					IL_012c:
					mana = fP3;
					reference10 = ref reference8;
					num = 10;
					break;
				}
			}
		}

		private static void ReadNumeric(NumericComponent numeric, ENumericId id, out FP value, out FP max)
		{
			int num = 6;
			ref FP reference5 = default;
			NumericInfo numericInfo = default;
			ref FP reference3 = default;
			ref FP reference4 = default;
			FP fP3 = default;
			ref FP reference = default;
			FP fP = default;
			while (true)
			{
				ref FP reference6;
				FP fP4;
				ref FP reference2;
				FP fP2;
				switch (num)
				{
				case 3:
					reference6 = ref reference5;
					fP4 = ((NumericInfo)(numericInfo)).GetPartTotal((ENumericPart)(7));
					goto IL_00c9;
				default:
					numericInfo = BattleWorldChannel.NumericOf((NumericComponent)(numeric), (ENumericId)((int)id));
					if (numericInfo == null)
					{
						reference3 = ref value;
						num = 5;
					}
					else
					{
						reference3 = ref value;
						num = 0;
					}
					break;
				case 4:
					reference6 = ref reference5;
					fP4 = FP.Zero;
					goto IL_00c9;
				case 5:
					reference2 = ref reference3;
					fP2 = FP.Zero;
					goto IL_00a1;
				case 2:
					reference4 = fP3;
					if (numericInfo == null)
					{
						reference5 = ref max;
						num = 4;
					}
					else
					{
						reference5 = ref max;
						num = 3;
					}
					break;
				case 0:
					reference2 = ref reference3;
					fP2 = ((NumericInfo)(numericInfo)).Final;
					goto IL_00a1;
				case 1:
					{
						reference = fP;
						return;
					}
					IL_00c9:
					fP = fP4;
					reference = ref reference6;
					num = 1;
					break;
					IL_00a1:
					fP3 = fP2;
					reference4 = ref reference2;
					num = 2;
					break;
				}
			}
		}

		private static FP ReadFinal(NumericComponent numeric, ENumericId id)
		{
			int num = 0;
			NumericInfo numericInfo = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return FP.Zero;
				case 1:
					return ((NumericInfo)(numericInfo)).Final;
				}
				NumericInfo numericInfo2 = BattleWorldChannel.NumericOf((NumericComponent)(numeric), (ENumericId)((int)id));
				if (numericInfo2 == null)
				{
					numericInfo = numericInfo2;
					num = 2;
				}
				else
				{
					numericInfo = numericInfo2;
					num = 1;
				}
			}
		}

		private unsafe static NumericInfo NumericOf(NumericComponent numeric, ENumericId id)
		{
			if (numeric != null)
			{
				int num = 1;
				int num2 = default;
				NumericInfoArray numericInfoArray = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						num2 = (int)id;
						numericInfoArray = ((NumericComponent)(numeric)).NumericInfos;
						if ((uint)num2 < (uint)((NumericInfoArray*)((nint)(&numericInfoArray)))->Length)
						{
							num = 0;
							continue;
						}
						return null;
					case 0:
						return (*(NumericInfoArray*)((nint)(&numericInfoArray)))[(num2)];
					}
					if (((Entity)(numeric)).IsDisposed)
					{
						break;
					}
					num = 2;
				}
			}
			return null;
		}

		bool IBattleScenePresentationOutput.TryPublishPresentation<T>(Scene scene, in T value)
		{
			return TryPublishPresentation(scene, in value);
		}
	}
}
