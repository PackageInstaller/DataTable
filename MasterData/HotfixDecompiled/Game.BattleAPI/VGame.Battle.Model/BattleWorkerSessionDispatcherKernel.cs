namespace VGame.Battle.Model
{
	internal sealed class BattleWorkerSessionDispatcherKernel : IBattleSessionWorkerKernel, IBattleWorkerKernel, IDisposable, IBattleAutonomousWorkerKernel, IBattleDebugDrainableKernel
	{
		private readonly object gate = new object();

		private readonly BattleWorkerManualResetSignal attachCompleted = new BattleWorkerManualResetSignal((byte)(0) != 0);

		private readonly BattleWorkerManualResetSignal detachCompleted = new BattleWorkerManualResetSignal((byte)(1) != 0);

		private BattleWorkerRuntimeContext hostContext;

		private IBattleWorkerKernel pendingKernel;

		private IBattleWorkerKernel activeKernel;

		private long nextSessionId;

		private long pendingSessionId;

		private long activeSessionId;

		private long lastDetachedSessionId;

		private long autonomousTickIntervalStopwatchTicks;

		private int sessionState;

		private Exception sessionFault;

		private bool disposed;

		public BattleWorkerSessionState SessionState => (BattleWorkerSessionState)Volatile.Read(ref sessionState);

		public long ActiveSessionId => Interlocked.Read(ref activeSessionId);

		public long LastDetachedSessionId => Interlocked.Read(ref lastDetachedSessionId);

		public long AutonomousTickIntervalStopwatchTicks => Interlocked.Read(ref autonomousTickIntervalStopwatchTicks);

		public Exception SessionFault => Volatile.Read(ref sessionFault);

		private void SetSessionState(BattleWorkerSessionState value)
		{
			Volatile.Write(ref sessionState, (int)value);
		}

		private void SetActiveSessionId(long value)
		{
			Interlocked.Exchange(ref activeSessionId, value);
		}

		private void SetLastDetachedSessionId(long value)
		{
			Interlocked.Exchange(ref lastDetachedSessionId, value);
		}

		private void SetAutonomousTickInterval(long value)
		{
			Interlocked.Exchange(ref autonomousTickIntervalStopwatchTicks, value);
		}

		private void SetSessionFault(Exception value)
		{
			Volatile.Write(ref sessionFault, value);
		}

		private bool TrySetSessionFault(Exception value)
		{
			return Interlocked.CompareExchange(ref sessionFault, value, null) == null;
		}

		public void Initialize(BattleWorkerRuntimeContext context)
		{
			BattleWorkerSessionDispatcherKernel battleWorkerSessionDispatcherKernel = default;
			BattleWorkerRuntimeContext battleWorkerRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					throw new System.ArgumentNullException("context");
				case 2:
					battleWorkerSessionDispatcherKernel.hostContext = battleWorkerRuntimeContext;
					return;
				}
				if (context == null)
				{
					battleWorkerRuntimeContext = context;
					battleWorkerSessionDispatcherKernel = this;
					num = 1;
				}
				else
				{
					battleWorkerRuntimeContext = context;
					battleWorkerSessionDispatcherKernel = this;
					num = 2;
				}
			}
		}

		public bool TryRequestAttach(IBattleWorkerKernel kernel, long tickIntervalStopwatchTicks, out long sessionId)
		{
			int num = ((kernel == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					throw new ArgumentOutOfRangeException("tickIntervalStopwatchTicks");
				default:
					throw new System.ArgumentNullException("kernel");
				case 3:
					num = ((tickIntervalStopwatchTicks >= ExprUtility.Multiply((-1691519837), (0))) ? 2 : 1);
					break;
				case 2:
				{
					object obj = gate;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						num = 3;
												goto __obf_state_79_0;
						__obf_state_79_1:
							sessionId = ExprUtility.Multiply((-1691519837), (0));
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						__obf_state_79_5:
							if (((BattleWorkerSessionDispatcherKernel)(this)).SessionState == BattleWorkerSessionState.Idle)
							{
								goto __obf_state_79_0;
							}
							goto IL_0140;
						__obf_state_79_0:
							if (activeKernel == null)
							{
								goto __obf_state_79_4;
							}
							goto IL_0140;
						__obf_state_79_4:
							if (pendingKernel == null)
							{
								goto __obf_state_79_2;
							}
							goto IL_0140;
						__obf_state_79_default:
							Monitor.Enter(obj, ref lockTaken);
							if (!disposed)
							{
								goto __obf_state_79_5;
							}
							goto IL_0140;
						__obf_state_79_2:
							{
								sessionId = (nextSessionId = ExprUtility.Add((nextSessionId), (ExprUtility.Xor((-2097817526), (-2097817525)))));
								pendingSessionId = sessionId;
								pendingKernel = kernel;
								((BattleWorkerSessionDispatcherKernel)(this)).SetSessionFault((Exception)(null));
								((BattleWorkerSessionDispatcherKernel)(this)).SetAutonomousTickInterval((tickIntervalStopwatchTicks));
								((BattleWorkerManualResetSignal)(attachCompleted)).Reset();
								((BattleWorkerManualResetSignal)(detachCompleted)).Reset();
								((BattleWorkerSessionDispatcherKernel)(this)).SetSessionState((BattleWorkerSessionState)(1));
								Log.Info((string)(ZString.Format((string)("[BattleWorkerSession] Attach({0})"), (sessionId))));
								return (byte)(1) != 0;
							}
						IL_0140:
							goto __obf_state_79_1;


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

		public bool WaitForAttach(long sessionId, int timeoutMilliseconds)
		{
			int num = 6;
			int num2 = default;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num2 = BattleWorkerSessionDispatcherKernel.RemainingWaitMilliseconds((num3));
					num = ((num2 > 0) ? 4 : 11);
					break;
				case 8:
					return ((BattleWorkerSessionDispatcherKernel)(this)).ActiveSessionId == sessionId;
				case 5:
					if (((BattleWorkerSessionDispatcherKernel)(this)).SessionState == (BattleWorkerSessionState)2)
					{
						num = 9;
						break;
					}
					goto IL_018f;
				case 3:
					if (((BattleWorkerSessionDispatcherKernel)(this)).LastDetachedSessionId == sessionId)
					{
						num = 7;
						break;
					}
					goto IL_016e;
				case 7:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((BattleWorkerSessionDispatcherKernel)(this)).SessionState == (BattleWorkerSessionState)2) ? 8 : 1);
					break;
				default:
					num3 = Stopwatch.GetTimestamp() + BattleWorkerSessionDispatcherKernel.TimeoutToStopwatchTicks((timeoutMilliseconds));
					goto IL_0179;
				case 9:
					if (((BattleWorkerSessionDispatcherKernel)(this)).ActiveSessionId == sessionId)
					{
						num = 2;
						break;
					}
					goto IL_018f;
				case 0:
					if (((BattleWorkerSessionDispatcherKernel)(this)).SessionState == BattleWorkerSessionState.Idle)
					{
						num = 3;
						break;
					}
					goto IL_016e;
				case 4:
					{
						((BattleWorkerManualResetSignal)(attachCompleted)).Wait((num2));
						goto IL_0179;
					}
					IL_016e:
					num = 10;
					break;
					IL_0179:
					num = 5;
					break;
					IL_018f:
					num = 0;
					break;
				}
			}
		}

		public bool RequestDetach(long sessionId)
		{
			switch (0)
			{
			default:
			{
				object obj = gate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 14;
					int result = default;
					while (true)
					{
						int num2;
						switch (num)
						{
						case 7:
							((BattleWorkerSessionDispatcherKernel)(this)).SetSessionState((BattleWorkerSessionState)(3));
							return (byte)(1) != 0;
						case 8:
							return (byte)(0) != 0;
						case 16:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 2:
							num = ((((BattleWorkerSessionDispatcherKernel)(this)).SessionState == (BattleWorkerSessionState)3) ? 0 : 13);
							break;
						case 0:
							num = ((((BattleWorkerSessionDispatcherKernel)(this)).ActiveSessionId != sessionId) ? 15 : 3);
							break;
						case 12:
							num = ((((BattleWorkerSessionDispatcherKernel)(this)).SessionState == BattleWorkerSessionState.Idle) ? 11 : 2);
							break;
						case 9:
							if (((BattleWorkerSessionDispatcherKernel)(this)).ActiveSessionId != sessionId)
							{
								num = 6;
								break;
							}
							goto IL_00cd;
						case 11:
							return ((BattleWorkerSessionDispatcherKernel)(this)).LastDetachedSessionId == sessionId;
						case 13:
							num = ((((BattleWorkerSessionDispatcherKernel)(this)).SessionState != (BattleWorkerSessionState)ExprUtility.Add((2018297415), (-2018297411))) ? 9 : 4);
							break;
						case 3:
							num2 = 1;
							goto IL_0298;
						case 1:
							return (byte)result != 0;
						case 6:
							if (pendingSessionId != sessionId)
							{
								num = 8;
								break;
							}
							goto IL_00cd;
						case 4:
							if (((BattleWorkerSessionDispatcherKernel)(this)).ActiveSessionId != sessionId)
							{
								num = 5;
								break;
							}
							goto IL_012d;
						case 17:
							return (byte)(0) != 0;
						case 5:
							if (pendingSessionId != sessionId)
							{
								num = 17;
								break;
							}
							goto IL_012d;
						default:
							Monitor.Enter(obj, ref lockTaken);
							num = ((sessionId > 0) ? 12 : 16);
							break;
						case 15:
							num2 = ((pendingSessionId == sessionId) ? 1 : 0);
							goto IL_0298;
						case 10:
							{
								((BattleWorkerSessionDispatcherKernel)(this)).SetSessionState((BattleWorkerSessionState)(3));
								return (byte)(1) != 0;
							}
							IL_00cd:
							num = 10;
							break;
							IL_012d:
							num = 7;
							break;
							IL_0298:
							result = num2;
							num = 1;
							break;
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

		public bool WaitForDetach(long sessionId, int timeoutMilliseconds)
		{
			int num = 1;
			int num2 = default;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num2 = BattleWorkerSessionDispatcherKernel.RemainingWaitMilliseconds((num3));
					num = ((num2 > 0) ? 2 : 3);
					break;
				case 3:
					num = ((((BattleWorkerSessionDispatcherKernel)(this)).SessionState != BattleWorkerSessionState.Idle) ? 0 : 7);
					break;
				case 7:
					return ((BattleWorkerSessionDispatcherKernel)(this)).LastDetachedSessionId == sessionId;
				case 4:
					return (byte)(1) != 0;
				default:
					num3 = Stopwatch.GetTimestamp() + BattleWorkerSessionDispatcherKernel.TimeoutToStopwatchTicks((timeoutMilliseconds));
					goto IL_00cf;
				case 6:
					if (((BattleWorkerSessionDispatcherKernel)(this)).LastDetachedSessionId == sessionId)
					{
						num = 4;
						break;
					}
					goto IL_00ed;
				case 5:
					if (((BattleWorkerSessionDispatcherKernel)(this)).SessionState == BattleWorkerSessionState.Idle)
					{
						num = 6;
						break;
					}
					goto IL_00ed;
				case 2:
					{
						((BattleWorkerManualResetSignal)(detachCompleted)).Wait((num2));
						goto IL_00cf;
					}
					IL_00ed:
					num = 8;
					break;
					IL_00cf:
					num = 5;
					break;
				}
			}
		}

		public unsafe bool Accepts(in BattleWorkerCommand command)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref command)))->SessionId == ((BattleWorkerSessionDispatcherKernel)(this)).ActiveSessionId;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((((BattleWorkerSessionDispatcherKernel)(this)).SessionState == (BattleWorkerSessionState)2) ? 1 : 2);
			}
		}

		public unsafe bool TryProcessTransition(out BattleWorkerResult result)
		{
			int num = 1;
			BattleWorkerSessionState battleWorkerSessionState = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (battleWorkerSessionState == (BattleWorkerSessionState)(4))
					{
						goto IL_0046;
					}
					num = 3;
					break;
				case 4:
					return ((BattleWorkerSessionDispatcherKernel)(this)).AttachOnWorker(out *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result)));
				case 2:
					return ((BattleWorkerSessionDispatcherKernel)(this)).DetachOnWorker(out *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result)));
				case 5:
					if (battleWorkerSessionState != (BattleWorkerSessionState)3)
					{
						num = 0;
						break;
					}
					goto IL_0046;
				default:
					battleWorkerSessionState = ((BattleWorkerSessionDispatcherKernel)(this)).SessionState;
					num = ((battleWorkerSessionState != (BattleWorkerSessionState)(1)) ? 5 : 4);
					break;
				case 3:
					{
						result = default;
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0046:
					num = 2;
					break;
				}
			}
		}

		public unsafe BattleWorkerStep Execute(in BattleWorkerCommand command)
		{
			int num = 2;
			while (true)
			{
				BattleWorkerStep result;
				switch (num)
				{
				case 1:
					result = default;
					return result;
				default:
					num = (((BattleWorkerSessionDispatcherKernel)(this)).Accepts(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref command))) ? 0 : 1);
					break;
				case 0:
				{
					long num2 = ((BattleWorkerSessionDispatcherKernel)(this)).ActiveSessionId;
					try
					{
						switch (0)
						{
						default:
							result = ((IBattleWorkerKernel)(activeKernel)).Execute(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref command)));
							return ((BattleWorkerSessionDispatcherKernel)(this)).Stamp(in *(BattleWorkerStep*)((UIntPtr)(&result)), (num2));
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							return ((BattleWorkerSessionDispatcherKernel)(this)).FaultSession((Exception)(ex2), (num2));
						}
						}
					}
				}
				}
			}
		}

		public unsafe BattleWorkerStep ExecuteScheduledTick(long externalTimeScaleRaw, bool externalPaused)
		{
			int num = 1;
			IBattleAutonomousWorkerKernel battleAutonomousWorkerKernel = default;
			BattleWorkerStep result = default;
			while (true)
			{
				BattleWorkerStep result2;
				switch (num)
				{
				case 2:
					result2 = default;
					return result2;
				default:
					num = ((((BattleWorkerSessionDispatcherKernel)(this)).SessionState == (BattleWorkerSessionState)2) ? 0 : 2);
					break;
				case 0:
				{
					long num2 = ((BattleWorkerSessionDispatcherKernel)(this)).ActiveSessionId;
					try
					{
						num = 1;
						while (true)
						{
							BattleWorkerStep battleWorkerStep;
							switch (num)
							{
							case 3:
								result2 = ((IBattleAutonomousWorkerKernel)(battleAutonomousWorkerKernel)).ExecuteScheduledTick((externalTimeScaleRaw), ((externalPaused ? ((byte)1) : ((byte)0))) != 0);
								battleWorkerStep = ((BattleWorkerSessionDispatcherKernel)(this)).Stamp(in *(BattleWorkerStep*)((UIntPtr)(&result2)), (num2));
								goto IL_00d6;
							case 2:
								battleWorkerStep = default;
								goto IL_00d6;
							default:
								battleAutonomousWorkerKernel = activeKernel as IBattleAutonomousWorkerKernel;
								num = ((battleAutonomousWorkerKernel == null) ? 2 : 3);
								break;
							case 0:
								{
									return result;
								}
								IL_00d6:
								result = battleWorkerStep;
								num = 0;
								break;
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
							return ((BattleWorkerSessionDispatcherKernel)(this)).FaultSession((Exception)(ex2), (num2));
						}
						}
					}
				}
				}
			}
		}

		public void DrainDebugWork(bool editorPaused)
		{
			int num = 3;
			IBattleDebugDrainableKernel battleDebugDrainableKernel = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattleWorkerSessionDispatcherKernel)(this)).SessionState != (BattleWorkerSessionState)2)
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					IBattleDebugDrainableKernel obj = activeKernel as IBattleDebugDrainableKernel;
					if (obj == null)
					{
						battleDebugDrainableKernel = obj;
						num = 0;
					}
					else
					{
						battleDebugDrainableKernel = obj;
						num = 1;
					}
					break;
				}
				case 0:
					return;
				case 1:
					((IBattleDebugDrainableKernel)(battleDebugDrainableKernel)).DrainDebugWork(((editorPaused ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		public void RequestStop()
		{
			int num = 1;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((BattleWorkerSessionDispatcherKernel)(this)).ActiveSessionId;
					if (num2 != 0L)
					{
						break;
					}
					return;
				case 0:
					((BattleWorkerSessionDispatcherKernel)(this)).RequestDetach((num2));
					return;
				}
				num = 0;
			}
		}

		public unsafe void Shutdown()
		{
			BattleWorkerResult battleWorkerResult = default;
						goto __obf_state_80_default;
			__obf_state_80_1:
				if (pendingKernel != null)
				{
					goto IL_0028;
				}
				goto IL_0038;
			__obf_state_80_2:
				((BattleWorkerSessionDispatcherKernel)(this)).DetachOnWorker(out *(BattleWorkerResult*)((UIntPtr)(&battleWorkerResult)));
				goto IL_0038;
			__obf_state_80_default:
				if (activeKernel == null)
				{
					goto __obf_state_80_1;
				}
				goto IL_0028;
			__obf_state_80_0:
				{
					BattleWorkerSessionDispatcherKernel.ClearWorkerThreadBindings();
					return;
				}
			IL_0038:
				goto __obf_state_80_0;
			IL_0028:
				goto __obf_state_80_2;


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
							goto IL_0045;
						}
						return;
					case 0:
						disposed = (byte)(1) != 0;
						break;
					}
					break;
					IL_0045:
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
			((BattleWorkerManualResetSignal)(attachCompleted)).Dispose();
			((BattleWorkerManualResetSignal)(detachCompleted)).Dispose();
		}

		private bool AttachOnWorker(out BattleWorkerResult result)
		{
			switch (0)
			{
			default:
			{
				object obj = gate;
				bool lockTaken = (byte)(0) != 0;
				IBattleWorkerKernel battleWorkerKernel;
				long num;
				try
				{
					switch (0)
					{
					default:
						Monitor.Enter(obj, ref lockTaken);
						battleWorkerKernel = pendingKernel;
						num = pendingSessionId;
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
					switch ((battleWorkerKernel == null || num == 0L) ? 0 : 1)
					{
					default:
						throw new InvalidOperationException("Battle worker session attach has no pending kernel.");
					case 1:
					{
						BattleWorkerRuntimeContext battleWorkerRuntimeContext = new BattleWorkerRuntimeContext(((BattleWorkerRuntimeContext)(hostContext)).Cancellation);
						((BattleWorkerRuntimeContext)(battleWorkerRuntimeContext)).WorkerThreadId = (((BattleWorkerRuntimeContext)(hostContext)).WorkerThreadId);
						((BattleWorkerRuntimeContext)(battleWorkerRuntimeContext)).SessionId = (num);
						BattleWorkerRuntimeContext battleWorkerRuntimeContext2 = battleWorkerRuntimeContext;
						((IBattleWorkerKernel)(battleWorkerKernel)).Initialize((BattleWorkerRuntimeContext)(battleWorkerRuntimeContext2));
						obj = gate;
						lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						try
						{
							switch (0)
							{
							default:
								Monitor.Enter(obj, ref lockTaken);
								activeKernel = battleWorkerKernel;
								pendingKernel = null;
								pendingSessionId = 0;
								((BattleWorkerSessionDispatcherKernel)(this)).SetActiveSessionId((num));
								((BattleWorkerSessionDispatcherKernel)(this)).SetSessionState((BattleWorkerSessionState)(2));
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
						default:
							Log.Info((string)(ZString.Format((string)("[BattleWorkerSession] Active({0})"), (num))));
							result = new BattleWorkerResult(0, (BattleWorkerResultKind)6, ExprUtility.Multiply((-1691519837), (0)), 0, 0, null, num, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 0, ExprUtility.Multiply((-1691519837), (0)), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 0, ExprUtility.Multiply((-1691519837), (0)), (ulong)(0), (byte)(0) != 0, -1);
							((BattleWorkerManualResetSignal)(attachCompleted)).Set();
							return (byte)(1) != 0;
						}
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
						((BattleWorkerSessionDispatcherKernel)(this)).SetSessionFault((Exception)(ex2));
						BattleWorkerSessionDispatcherKernel.CleanupKernel((IBattleWorkerKernel)(battleWorkerKernel));
						obj = gate;
						bool lockTaken2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						try
						{
							switch (0)
							{
							default:
								Monitor.Enter(obj, ref lockTaken2);
								activeKernel = null;
								pendingKernel = null;
								pendingSessionId = 0;
								((BattleWorkerSessionDispatcherKernel)(this)).SetActiveSessionId((0));
								((BattleWorkerSessionDispatcherKernel)(this)).SetLastDetachedSessionId((num));
								((BattleWorkerSessionDispatcherKernel)(this)).SetSessionState((BattleWorkerSessionState)(0));
								break;
							}
						}
						finally
						{
							if (lockTaken2)
							{
								Monitor.Exit(obj);
							}
						}
						switch (0)
						{
						default:
							BattleWorkerSessionDispatcherKernel.ClearWorkerThreadBindings();
							result = new BattleWorkerResult(0, (BattleWorkerResultKind)ExprUtility.Add((2018297415), (-2018297411)), 0, 0, 1, ex2.ToString(), num, (byte)(0) != 0, 0, 0, (byte)(0) != 0, ExprUtility.Multiply((-1691519837), (0)), 0, (ulong)(0), (byte)(0) != 0, -1);
							((BattleWorkerManualResetSignal)(attachCompleted)).Set();
							((BattleWorkerManualResetSignal)(detachCompleted)).Set();
							return (byte)(1) != 0;
						}
					}
					}
				}
			}
			}
		}

		private bool DetachOnWorker(out BattleWorkerResult result)
		{
			switch (0)
			{
			default:
			{
				object obj = gate;
				bool lockTaken = (byte)(0) != 0;
				long num3 = default;
				IBattleWorkerKernel battleWorkerKernel = default;
				bool flag;
				int num;
				try
				{
					num = 4;
					long num4 = default;
					IBattleWorkerKernel battleWorkerKernel2 = default;
					int num2 = default;
					while (true)
					{
						long num5;
						IBattleWorkerKernel battleWorkerKernel3;
						int num6;
						switch (num)
						{
						case 0:
							num5 = ((BattleWorkerSessionDispatcherKernel)(this)).ActiveSessionId;
							goto IL_013e;
						case 2:
							num3 = num4;
							num = ((pendingKernel == null) ? 1 : 6);
							continue;
						case 5:
							battleWorkerKernel3 = pendingKernel;
							goto IL_0130;
						case 1:
							num6 = ((((BattleWorkerSessionDispatcherKernel)(this)).SessionState == (BattleWorkerSessionState)(1)) ? 1 : 0);
							goto IL_014c;
						default:
							Monitor.Enter(obj, ref lockTaken);
							battleWorkerKernel3 = activeKernel;
							if (battleWorkerKernel3 == null)
							{
								battleWorkerKernel2 = battleWorkerKernel3;
								num = 5;
								continue;
							}
							goto IL_0130;
						case 7:
							num5 = pendingSessionId;
							goto IL_013e;
						case 6:
							num6 = 1;
							goto IL_014c;
						case 3:
							battleWorkerKernel = battleWorkerKernel2;
							num = ((((BattleWorkerSessionDispatcherKernel)(this)).ActiveSessionId != 0L) ? 0 : 7);
							continue;
						case 8:
							{
								flag = (byte)num2 != 0;
								((BattleWorkerSessionDispatcherKernel)(this)).SetSessionState((BattleWorkerSessionState)(3));
								break;
							}
							IL_013e:
							num4 = num5;
							num = 2;
							continue;
							IL_014c:
							num2 = num6;
							num = 8;
							continue;
							IL_0130:
							battleWorkerKernel2 = battleWorkerKernel3;
							num = 3;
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
				num = 1;
				Exception ex = default;
				ref BattleWorkerResult reference3 = default;
				BattleWorkerResult battleWorkerResult2 = default;
				ref BattleWorkerResult reference2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						((BattleWorkerSessionDispatcherKernel)(this)).TrySetSessionFault((Exception)(ex));
						goto IL_01aa;
					default:
						Log.Info((string)(ZString.Format((string)("[BattleWorkerSession] Detach({0})"), (num3))));
						ex = BattleWorkerSessionDispatcherKernel.CleanupKernel((IBattleWorkerKernel)(battleWorkerKernel));
						if (ex != null)
						{
							num = 2;
							break;
						}
						goto IL_01aa;
					case 0:
						{
							BattleWorkerSessionDispatcherKernel.ClearWorkerThreadBindings();
							obj = gate;
							lockTaken = (byte)(0) != 0;
							try
							{
								switch (0)
								{
								default:
									Monitor.Enter(obj, ref lockTaken);
									activeKernel = null;
									pendingKernel = null;
									pendingSessionId = ExprUtility.Multiply((-1691519837), (0));
									((BattleWorkerSessionDispatcherKernel)(this)).SetActiveSessionId((ExprUtility.Multiply((-1691519837), (0))));
									((BattleWorkerSessionDispatcherKernel)(this)).SetLastDetachedSessionId((num3));
									((BattleWorkerSessionDispatcherKernel)(this)).SetAutonomousTickInterval((ExprUtility.Multiply((-1691519837), (0))));
									((BattleWorkerSessionDispatcherKernel)(this)).SetSessionState((BattleWorkerSessionState)(0));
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
							num = 3;
							while (true)
							{
								ref BattleWorkerResult reference;
								BattleWorkerResult battleWorkerResult;
								switch (num)
								{
								case 6:
									reference3 = battleWorkerResult2;
									if (ex == null)
									{
										num = 5;
										break;
									}
									goto IL_03ec;
								case 1:
									reference = ref reference2;
									battleWorkerResult = new BattleWorkerResult(0, (BattleWorkerResultKind)(4), 0, ExprUtility.Multiply((-1691519837), (0)), 1, ex.ToString(), num3, (byte)(0) != 0, 0, 0, (byte)(0) != 0, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), (ulong)(0), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, -1);
									goto IL_0534;
								case 5:
									Log.Info((string)(ZString.Format((string)("[BattleWorkerSession] Ack({0})"), (num3))));
									goto IL_03ec;
								case 2:
									((BattleWorkerManualResetSignal)(attachCompleted)).Set();
									goto IL_03f1;
								default:
									if (ex != null)
									{
										reference2 = ref result;
										num = 1;
									}
									else
									{
										reference2 = ref result;
										num = 4;
									}
									break;
								case 4:
									reference = ref reference2;
									battleWorkerResult = new BattleWorkerResult(0, (BattleWorkerResultKind)7, ExprUtility.Multiply((-1691519837), (0)), 0, ExprUtility.Multiply((-1691519837), (0)), null, num3, (byte)(0) != 0, 0, ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0, 0, ExprUtility.Multiply((-1691519837), (0)), (ulong)ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0, -1);
									goto IL_0534;
								case 0:
									{
										((BattleWorkerManualResetSignal)(detachCompleted)).Set();
										return (ulong)num3 > (ulong)(0);
									}
									IL_03f1:
									num = 0;
									break;
									IL_03ec:
									if (flag)
									{
										num = 2;
										break;
									}
									goto IL_03f1;
									IL_0534:
									battleWorkerResult2 = battleWorkerResult;
									reference3 = ref reference;
									num = 6;
									break;
								}
							}
						}
						IL_01aa:
						num = 0;
						break;
					}
				}
			}
			}
		}

		private static long TimeoutToStopwatchTicks(int timeoutMilliseconds)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return timeoutMilliseconds * Stopwatch.Frequency / ExprUtility.Multiply((654786763), (-1431824712));
				}
				num = ((timeoutMilliseconds > 0) ? 1 : 2);
			}
		}

		private static int RemainingWaitMilliseconds(long deadlineTimestamp)
		{
			int num = 1;
			long num3 = default;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = num2 * (1000) / Stopwatch.Frequency;
					num = ((num3 < ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 6);
					break;
				case 5:
					return (int)num3;
				case 4:
					return 1;
				case 3:
					return 0;
				case 6:
					num = ((num3 <= 2147483647) ? 5 : 0);
					break;
				default:
					num2 = deadlineTimestamp - Stopwatch.GetTimestamp();
					num = ((num2 <= 0) ? 3 : 2);
					break;
				case 0:
					return ExprUtility.Multiply((1818923289), (1456587991));
				}
			}
		}

		private unsafe BattleWorkerStep Stamp(in BattleWorkerStep step, long sessionId)
		{
			int num = 0;
			BattleWorkerSnapshot snapshot = default;
			BattleWorkerResult reliableResult = default;
			BattleWorkerResult battleWorkerResult = default;
			while (true)
			{
				BattleWorkerResult battleWorkerResult3;
				BattleWorkerResult battleWorkerResult2;
				switch (num)
				{
				case 2:
					battleWorkerResult3 = default;
					battleWorkerResult2 = battleWorkerResult3;
					goto IL_0123;
				case 8:
					if (((BattleWorkerStep*)((nint)Unsafe.AsPointer(ref step)))->RequestStop)
					{
						num = 3;
						break;
					}
					goto IL_0118;
				case 4:
					battleWorkerResult3 = ((BattleWorkerStep*)((nint)Unsafe.AsPointer(ref step)))->ReliableResult;
					battleWorkerResult2 = ((BattleWorkerResult*)((nint)(&battleWorkerResult3)))->WithSessionId((sessionId));
					goto IL_0123;
				default:
					num = ((!((BattleWorkerStep*)((nint)Unsafe.AsPointer(ref step)))->HasReliableResult) ? 2 : 4);
					break;
				case 5:
					snapshot = ((BattleWorkerSnapshot*)((nint)(&snapshot)))->WithSessionId((sessionId));
					goto IL_00fe;
				case 6:
					reliableResult = battleWorkerResult;
					snapshot = ((BattleWorkerStep*)((nint)Unsafe.AsPointer(ref step)))->Snapshot;
					if (((BattleWorkerSnapshot*)((nint)(&snapshot)))->IsValid)
					{
						num = 7;
						break;
					}
					goto IL_00fe;
				case 7:
					if (((BattleWorkerSnapshot*)((nint)(&snapshot)))->SessionId != sessionId)
					{
						num = 5;
						break;
					}
					goto IL_00fe;
				case 3:
					((BattleWorkerSessionDispatcherKernel)(this)).RequestDetach((sessionId));
					goto IL_0118;
				case 1:
					{
						return new BattleWorkerStep(((BattleWorkerStep*)((nint)Unsafe.AsPointer(ref step)))->HasReliableResult, reliableResult, snapshot, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
					}
					IL_0123:
					battleWorkerResult = battleWorkerResult2;
					num = 6;
					break;
					IL_00fe:
					num = 8;
					break;
					IL_0118:
					num = 1;
					break;
				}
			}
		}

		private BattleWorkerStep FaultSession(Exception exception, long sessionId)
		{
			switch (0)
			{
			default:
			{
				((BattleWorkerSessionDispatcherKernel)(this)).SetSessionFault((Exception)(exception));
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
							if (((BattleWorkerSessionDispatcherKernel)(this)).SessionState != (BattleWorkerSessionState)2)
							{
								num = 0;
								continue;
							}
							break;
						case 2:
							((BattleWorkerSessionDispatcherKernel)(this)).SetSessionState((BattleWorkerSessionState)(4));
							goto end_IL_0043;
						case 0:
							if (((BattleWorkerSessionDispatcherKernel)(this)).SessionState == (BattleWorkerSessionState)(1))
							{
								break;
							}
							goto end_IL_0043;
						}
						num = 2;
						continue;
						end_IL_0043:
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
				return 0 switch
				{
					_ => new BattleWorkerStep(reliableResult: new BattleWorkerResult(ExprUtility.Multiply((-1691519837), (0)), (BattleWorkerResultKind)ExprUtility.Add((2018297415), (-2018297411)), ExprUtility.Multiply((-1691519837), (0)), 0, 1, exception.ToString(), sessionId, (byte)(0) != 0, 0, ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0, 0, 0, (ulong)ExprUtility.Multiply((-1691519837), (0)), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, -1), hasReliableResult: (byte)(1) != 0, snapshot: default, requestStop: (byte)(0) != 0), 
				};
			}
			}
		}

		private static Exception CleanupKernel(IBattleWorkerKernel kernel)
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

		private static void ClearWorkerThreadBindings()
		{
			LogicThreadWait.Current = (ILogicThreadWait)(null);
			ThreadBoundary.Current = (IThreadBoundary)(null);
			BattleExecutionContext.ClearThreadLocal();
		}

		unsafe bool IBattleSessionWorkerKernel.Accepts(in BattleWorkerCommand command)
		{
			return ((BattleWorkerSessionDispatcherKernel)(this)).Accepts(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref command)));
		}

		unsafe BattleWorkerStep IBattleWorkerKernel.Execute(in BattleWorkerCommand command)
		{
			return ((BattleWorkerSessionDispatcherKernel)(this)).Execute(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref command)));
		}
	}
}
