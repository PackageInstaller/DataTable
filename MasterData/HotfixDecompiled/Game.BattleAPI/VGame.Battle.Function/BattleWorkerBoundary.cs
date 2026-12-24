namespace VGame.Battle.Function
{
	internal sealed class BattleWorkerBoundary : IThreadBoundary, IBattleViewEventSink
	{
		private readonly struct DebugActionEntry(System.Action action, bool commitOnExit)
		{
			public readonly System.Action Action = action;

			public readonly bool CommitOnExit = commitOnExit;
		}

		private const int MaxExternalLogicPerDrain = 64;

		private readonly BattleExecutionContext context;

		private readonly ConcurrentQueue<BattleDirectInput> directInputs = new ConcurrentQueue<BattleDirectInput>();

		private readonly ConcurrentQueue<BattleExternalLogic> externalLogicRequests = new ConcurrentQueue<BattleExternalLogic>();

		private readonly ConcurrentQueue<DebugActionEntry> debugActions = new ConcurrentQueue<DebugActionEntry>();

		private int externalLogicQueued;

		private int debugActionQueued;

		private volatile bool inlineHosted;

		private static readonly object debugFrameEndGate = new object();

		private static volatile Action<Scene, int>[] debugFrameEndListeners = Array.Empty<Action<Scene, int>>();

		[ThreadStatic]
		private static bool notifyingDebugFrameEnd;

		public bool IsWorkerThreadActive => ((BattleExecutionContext)(context)).WorkerThreadActive;

		internal bool InlineHosted
		{
			get
			{
				return inlineHosted;
			}
			set
			{
				inlineHosted = value;
			}
		}

		public bool DefersPresentation
		{
			get
			{
				int num = 2;
				BattleWorldChannel battleWorldChannel = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 1:
						return ((BattleWorldChannel)(battleWorldChannel)).IsBatching;
					}
					BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(context));
					if (battleWorldChannel2 == null)
					{
						battleWorldChannel = battleWorldChannel2;
						num = 0;
					}
					else
					{
						battleWorldChannel = battleWorldChannel2;
						num = 1;
					}
				}
			}
		}

		public long LogicTickIndex => ((BattleExecutionContext)(context)).LogicTickIndex;

		public bool HasExternalLogicRequests => (uint)Volatile.Read(ref externalLogicQueued) > (uint)ExprUtility.Multiply((-1691519837), (0));

		public bool HasDebugActions => (uint)Volatile.Read(ref debugActionQueued) > (uint)(0);

		private BattleWorkerBoundary(BattleExecutionContext context)
		{
			this.context = context;
		}

		public static void RegisterDebugFrameEnd(Action<Scene, int> listener)
		{
			if (listener == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				object obj = debugFrameEndGate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 3;
					Action<Scene, int>[] array2 = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							if (array2[num2] != listener)
							{
								num = 4;
								break;
							}
							return;
						default:
							Monitor.Enter(obj, ref lockTaken);
							array2 = debugFrameEndListeners;
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_00ae;
						case 4:
							num2 += 1;
							goto IL_00ae;
						case 1:
							num = ((num2 >= array2.Length) ? 0 : 2);
							break;
						case 0:
							{
								Action<Scene, int>[] array = new Action<Scene, int>[array2.Length + (1)];
								Array.Copy(array2, array, array2.Length);
								array[array2.Length] = listener;
								debugFrameEndListeners = array;
								return;
							}
							IL_00ae:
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

		public static void UnregisterDebugFrameEnd(Action<Scene, int> listener)
		{
			if (listener == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				object obj = debugFrameEndGate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 1;
					Action<Scene, int>[] array = default;
					int num2 = default;
					Action<Scene, int>[] destinationArray = default;
					while (true)
					{
						switch (num)
						{
						case 6:
							Array.Copy(array, num2 + (1), destinationArray, num2, ExprUtility.Subtract((array.Length), (num2)) - ExprUtility.Xor((-2097817526), (-2097817525)));
							goto IL_0078;
						case 5:
							if (num2 < array.Length - ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num = 6;
								continue;
							}
							goto IL_0078;
						case 2:
							Array.Copy(array, 0, destinationArray, 0, num2);
							goto IL_01b6;
						case 4:
							destinationArray = new Action<Scene, int>[array.Length - (1)];
							if (num2 > ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 2;
								continue;
							}
							goto IL_01b6;
						case 3:
							num = ((array.Length != ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 7);
							continue;
						case 7:
							debugFrameEndListeners = Array.Empty<Action<Scene, int>>();
							return;
						case 0:
							{
								debugFrameEndListeners = destinationArray;
								return;
							}
							IL_0078:
							num = 0;
							continue;
							IL_01b6:
							num = 5;
							continue;
						}
						Monitor.Enter(obj, ref lockTaken);
						array = debugFrameEndListeners;
						num2 = Array.IndexOf(array, listener);
						if (num2 < 0)
						{
							return;
						}
						num = 3;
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

		public static void NotifyDebugFrameEnd(Scene scene, int frame)
		{
			int num = 1;
			Action<Scene, int>[] array = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Entity)(scene)).IsDisposed)
					{
						return;
					}
					num = 0;
					break;
				default:
					array = debugFrameEndListeners;
					if (array.Length == 0 || notifyingDebugFrameEnd || scene == null)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					notifyingDebugFrameEnd = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					try
					{
						switch (0)
						{
						default:
						{
							int num2 = ExprUtility.Multiply((-1691519837), (0));
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (num2 >= array.Length)
										{
											return;
										}
										try
										{
											switch (0)
											{
											default:
												array[num2](scene, frame);
												break;
											}
										}
										catch (Exception ex)
										{
											switch (0)
											{
											default:
												Log.Error((Exception)(ex));
												break;
											}
										}
										num = 0;
										continue;
									}
									break;
								}
								num2 += ExprUtility.Xor((-2097817526), (-2097817525));
							}
						}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							notifyingDebugFrameEnd = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
					}
				}
			}
		}

		public static BattleWorkerBoundary Of(BattleExecutionContext context)
		{
			int num = 2;
			BattleWorkerBoundary battleWorkerBoundary = default;
			BattleWorkerBoundary result = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = battleWorkerBoundary;
					goto IL_006d;
				default:
					if (context.WorkerBoundary is BattleWorkerBoundary result2)
					{
						return result2;
					}
					num = 1;
					break;
				case 1:
					battleWorkerBoundary = new BattleWorkerBoundary(context);
					obj = Interlocked.CompareExchange(ref context.WorkerBoundary, battleWorkerBoundary, null) as BattleWorkerBoundary;
					if (obj == null)
					{
						result = (BattleWorkerBoundary)obj;
						num = 0;
						break;
					}
					goto IL_006d;
				case 3:
					{
						return result;
					}
					IL_006d:
					result = (BattleWorkerBoundary)obj;
					num = 3;
					break;
				}
			}
		}

		public static BattleWorkerBoundary Find(BattleExecutionContext context)
		{
			object obj = context?.WorkerBoundary;
			return 0 switch
			{
				_ => obj as BattleWorkerBoundary, 
			};
		}

		internal unsafe void RunInlineTurn(string operation, System.Action action, bool commitOnExit)
		{
			switch (0)
			{
			}
			IThreadBoundary threadBoundary = ThreadBoundary.Current;
			ILogicThreadWait logicThreadWait = LogicThreadWait.Current;
			ThreadBoundary.Current = (IThreadBoundary)(this);
			LogicThreadWait.Current = (ILogicThreadWait)(((BattleExecutionContext)(context)).Timer);
			((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).BindLogicThread();
			try
			{
				int num = 0;
				BattleExecutionContext.ExecutionScope executionScope = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (((BattleExecutionContext)(context)).State == (BattleExecutionContextState)2)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
					{
						if (!((BattleExecutionContext)(context)).TryEnterLogicScope((string)(operation), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope)), ((commitOnExit ? ((byte)1) : ((byte)0))) != 0))
						{
							break;
						}
						BattleExecutionContext.ExecutionScope executionScope2 = executionScope;
						try
						{
							switch (0)
							{
							}
							action();
							return;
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
					}
					}
					break;
				}
				switch (0)
				{
				}
				action();
			}
			finally
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).BindLogicThreadId((0));
						goto IL_01e5;
					default:
						if (((BattleExecutionContext)(context)).IsRunning)
						{
							num = 3;
							continue;
						}
						goto IL_01e5;
					case 3:
						if (inlineHosted)
						{
							num = 0;
							continue;
						}
						goto IL_01e5;
					case 1:
						{
							ThreadBoundary.Current = (IThreadBoundary)(threadBoundary);
							LogicThreadWait.Current = (ILogicThreadWait)(logicThreadWait);
							break;
						}
						IL_01e5:
						num = 1;
						continue;
					}
					break;
				}
			}
		}

		public unsafe bool TryEnqueuePresentationEvent(System.Action replay, bool reliable)
		{
			switch ((replay == null) ? 0 : 1)
			{
			default:
			{
				PresentationCommand presentationCommand = PresentationCommand.FromAction((System.Action)(replay));
				return ((BattleWorkerBoundary)(this)).TryEnqueuePresentationCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), ((reliable ? ((byte)1) : ((byte)0))) != 0);
			}
			case 0:
				return (byte)(0) != 0;
			}
		}

		public unsafe bool TryEnqueuePresentationCommand(in PresentationCommand command, bool reliable)
		{
			int num = 2;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 1:
					((BattleWorldChannel)(battleWorldChannel)).DeliverPending();
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!((BattleWorldChannel)(battleWorldChannel)).IsBatching) ? 1 : 3);
					continue;
				case 3:
					return ((BattleWorldChannel)(battleWorldChannel)).AppendCommand(in *(PresentationCommand*)((UIntPtr)Unsafe.AsPointer(ref command)), ((reliable ? ((byte)1) : ((byte)0))) != 0);
				}
				battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(context));
				PresentationCommand presentationCommand = command;
				num = ((((PresentationCommand*)((nint)(&presentationCommand)))->CanExecute && battleWorldChannel != null) ? 0 : 4);
			}
		}

		public bool TryEnqueue<T>(EventDispatcher target, int viewId, in T evt)
		{
			BattleWorldChannel battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(context));
			if (battleWorldChannel == null)
			{
				return (byte)(0) != 0;
			}
			if (!((BattleWorldChannel)(battleWorldChannel)).IsBatching)
			{
				((BattleWorldChannel)(battleWorldChannel)).DeliverPending();
				return (byte)(0) != 0;
			}
			battleWorldChannel.AppendDispatch(target, viewId, in evt);
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public bool TryPublishGlobal<T>(T battleEvent)
		{
			if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsLogicDomainThread)
			{
				return (byte)(0) != 0;
			}
			((BattleExecutionContext)(context)).Events.Publish(battleEvent);
			return (byte)(1) != 0;
		}

		public bool TryPublishGlobal(Type eventType, object battleEvent)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					num = ((!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsLogicDomainThread) ? 2 : 1);
					break;
				case 1:
					((BattleEventBus)(((BattleExecutionContext)(context)).Events)).Publish((Type)(eventType), (battleEvent));
					return (byte)(1) != 0;
				}
			}
		}

		public void EnqueueExternalLogic(in BattleExternalLogic request)
		{
			externalLogicRequests.Enqueue(request);
			Interlocked.Increment(ref externalLogicQueued);
		}

		public void EnqueueDirectInput(in BattleDirectInput input)
		{
			directInputs.Enqueue(input);
			Interlocked.Increment(ref externalLogicQueued);
		}

		public void EnqueueDebugAction(System.Action action, bool commitOnExit)
		{
			if (action != null)
			{
				switch (0)
				{
				}
				debugActions.Enqueue(new DebugActionEntry(action, commitOnExit));
				Interlocked.Increment(ref debugActionQueued);
				BattleThreadHost.PulseAllActiveHosts();
			}
		}

		public unsafe bool DrainDebugActions()
		{
			int num = 0;
			int num2 = default;
			bool result = default;
			DebugActionEntry result2 = default;
			BattleExecutionContext.ExecutionScope executionScope = default;
			IBattleLogService battleLogService2 = default;
			Exception ex2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 < 64)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).AssertLogicDomain((string)("BattleWorkerBoundary.DrainDebugActions"));
					result = (byte)(0) != 0;
					num2 = 0;
					goto IL_00a3;
				case 3:
					if (debugActions.TryDequeue(out result2))
					{
						num = 4;
						continue;
					}
					break;
				default:
					num = (((BattleWorkerBoundary)(this)).HasDebugActions ? 1 : 5);
					continue;
				case 5:
					return (byte)(0) != 0;
				case 4:
					{
						Interlocked.Decrement(ref debugActionQueued);
						num2 += 1;
						result = (byte)(1) != 0;
						try
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								default:
									num = (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope ? 1 : 0);
									continue;
								case 1:
									result2.Action();
									break;
								case 0:
								{
									if (!((BattleExecutionContext)(context)).TryEnterLogicScope((string)("BattleWorkerBoundary.Debug"), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope)), ((result2.CommitOnExit ? ((byte)1) : ((byte)0))) != 0))
									{
										break;
									}
									BattleExecutionContext.ExecutionScope executionScope2 = executionScope;
									try
									{
										switch (0)
										{
										default:
											result2.Action();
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
								}
								break;
							}
						}
						catch (Exception ex)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									((IBattleLogService)(battleLogService2)).Error((string)(ZString.Concat((string)("Debug logic action failed: "), (Exception)(ex2))));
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
										num = 2;
									}
									continue;
								}
								case 0:
									break;
								}
								break;
							}
						}
						goto IL_00a3;
					}
					IL_00a3:
					num = 2;
					continue;
				}
				break;
			}
			return result;
		}

		public unsafe void DrainExternalLogicRequests()
		{
			int num = 4;
			IBattleWorldOutput battleWorldOutput = default;
			BattleExternalLogic result = default;
			int num2 = default;
			Scene scene = default;
			object obj2 = default;
			IBattleLogService battleLogService2 = default;
			Exception ex2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).AssertLogicDomain((string)("BattleWorkerBoundary.DrainExternalLogicRequests"));
					IBattleWorldOutput battleWorldOutput2 = ((BattleExecutionContext)(context)).World;
					if (battleWorldOutput2 == null)
					{
						battleWorldOutput = battleWorldOutput2;
						num = 6;
					}
					else
					{
						battleWorldOutput = battleWorldOutput2;
						num = 3;
					}
					continue;
				}
				case 5:
					if (externalLogicRequests.TryDequeue(out result))
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					if (num2 < 64)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					scene = (Scene)obj2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f8;
				case 6:
					obj = null;
					goto IL_0120;
				case 2:
					Interlocked.Decrement(ref externalLogicQueued);
					num2 += 1;
					if (scene != null)
					{
						try
						{
							switch (0)
							{
							default:
								BattleExternalLogicSystem.Apply((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)(&result)));
								break;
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
									((IBattleLogService)(battleLogService2)).Error((string)(ZString.Concat((string)("External logic request failed: "), (Exception)(ex2))));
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
					}
					goto IL_00f8;
				case 3:
					{
						obj = ((IBattleWorldOutput)(battleWorldOutput)).Scene;
						goto IL_0120;
					}
					IL_0120:
					obj2 = obj;
					num = 0;
					continue;
					IL_00f8:
					num = 1;
					continue;
				}
				break;
			}
			num = 5;
			bool flag = default;
			int num3 = default;
			BattleDirectInput result2 = default;
			IBattleLogService battleLogService4 = default;
			Exception ex4 = default;
			BattleWorldChannel battleWorldChannel2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 1:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02ac;
				case 0:
					flag = (byte)num3 != 0;
					goto IL_022e;
				case 2:
					if (directInputs.TryDequeue(out result2))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					Interlocked.Decrement(ref externalLogicQueued);
					if (!((scene == null) | flag))
					{
						try
						{
							switch (0)
							{
							default:
								BattleDirectInputSystem.Apply((Scene)(scene), in *(BattleDirectInput*)((UIntPtr)(&result2)));
								break;
							}
						}
						catch (Exception ex3)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									((IBattleLogService)(battleLogService4)).Error((string)(ZString.Concat((string)("Direct input failed: "), (Exception)(ex4))));
									break;
								case 1:
									break;
								default:
								{
									ex4 = ex3;
									IBattleLogService battleLogService3 = ((BattleExecutionContext)(context)).Log;
									if (battleLogService3 == null)
									{
										battleLogService4 = battleLogService3;
										num = 1;
									}
									else
									{
										battleLogService4 = battleLogService3;
										num = 0;
									}
									continue;
								}
								}
								break;
							}
						}
					}
					goto IL_022e;
				case 3:
					num4 = (((BattleWorldChannel)(battleWorldChannel2)).InCatchUpWindow ? 1 : 0);
					goto IL_02ac;
				default:
					{
						BattleWorldChannel battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(context));
						if (battleWorldChannel == null)
						{
							battleWorldChannel2 = battleWorldChannel;
							num = 1;
						}
						else
						{
							battleWorldChannel2 = battleWorldChannel;
							num = 3;
						}
						break;
					}
					IL_022e:
					num = 2;
					break;
					IL_02ac:
					num3 = num4;
					num = 0;
					break;
				}
			}
		}

		unsafe bool IThreadBoundary.TryEnqueuePresentationCommand(in PresentationCommand command, bool reliable)
		{
			return ((BattleWorkerBoundary)(this)).TryEnqueuePresentationCommand(in *(PresentationCommand*)((UIntPtr)Unsafe.AsPointer(ref command)), ((reliable ? ((byte)1) : ((byte)0))) != 0);
		}

		bool IBattleViewEventSink.TryEnqueue<T>(EventDispatcher target, int viewId, in T evt)
		{
			return TryEnqueue(target, viewId, in evt);
		}
	}
}
