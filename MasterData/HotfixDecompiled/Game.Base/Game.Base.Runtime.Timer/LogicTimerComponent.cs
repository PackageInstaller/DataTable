namespace Game.Base.Runtime.Timer
{
	public class LogicTimerComponent : Singleton<LogicTimerComponent>, ISingletonFixedUpdate
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public LogicTimerComponent <>4__this;

			public long timerId;

			public ETTask<bool> tcs;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitAsync>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LogicTimerComponent <>4__this;

			public FP time;

			public ETCancellationToken cancellationToken;

			private <>c__DisplayClass14_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LogicTimerComponent logicTimerComponent = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 6);
					ETTask<bool> eTTask = default;
					ILogicThreadWait logicThreadWait = default;
					ETCancellationToken eTCancellationToken = default;
					ETCancellationToken eTCancellationToken4 = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(LogicTimerComponent.<WaitAsync>d__14*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 0:
							flag = (((ETCancellationToken)(cancellationToken)).IsCancel() ? 1 : 0) == 0;
							goto end_IL_0037;
						case 6:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0125;
						case 9:
							if (((ETCancellationToken)(cancellationToken)).IsCancel())
							{
								goto IL_0265;
							}
							num2 = 5;
							continue;
						default:
							if (num != (1))
							{
								num2 = 2;
								continue;
							}
							break;
						case 1:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							goto end_IL_0037;
						case 7:
							eTTask = ((ETTask<bool>)(((ILogicThreadWait)(logicThreadWait)).WaitSecondsAsync((((FP*)((nint)Unsafe.AsPointer(ref time)))->AsFloat()), (ETCancellationToken)(cancellationToken)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0125;
						case 5:
						{
							<>8__1.tcs = ETTask<bool>.Create((((byte)(1))) != 0);
							LogicTimerAction logicTimerAction = LogicTimerAction.Create((((LogicTimerComponent)(logicTimerComponent)).GetId()), (TimerClass)(2), (logicTimerComponent.frameNow), (time), (ExprUtility.Multiply((-1691519837), (0))), (<>8__1.tcs));
							((LogicTimerComponent)(logicTimerComponent)).AddTimer((LogicTimerAction)(logicTimerAction));
							<>8__1.timerId = logicTimerAction.Id;
							break;
						}
						case 4:
							if (!(time) == ((FP)(0)))
							{
								num2 = 9;
								continue;
							}
							goto IL_0265;
						case 2:
							{
								<>8__1 = new <>c__DisplayClass14_0();
								<>8__1.<>4__this = <>4__this;
								num2 = (LogicTimerComponent.TryRedirectWait(out *(ILogicThreadWait*)((UIntPtr)(&logicThreadWait))) ? 7 : 4);
								continue;
							}
							IL_0265:
							num2 = 0;
							continue;
							IL_0125:
							num2 = 1;
							continue;
						}
						try
						{
							num2 = 4;
							while (true)
							{
								switch (num2)
								{
								default:
									num2 = ((num == (1)) ? 1 : 6);
									continue;
								case 1:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0300;
								case 6:
								{
									ETCancellationToken eTCancellationToken2 = cancellationToken;
									if (eTCancellationToken2 == null)
									{
										eTCancellationToken = eTCancellationToken2;
										num2 = 3;
									}
									else
									{
										eTCancellationToken = eTCancellationToken2;
										num2 = 7;
									}
									continue;
								}
								case 0:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(LogicTimerComponent.<WaitAsync>d__14*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 7:
									((ETCancellationToken)(eTCancellationToken)).Add((Action)(new Action(CancelAction)));
									goto case 3;
								case 2:
									eTTask = ((ETTask<bool>)(<>8__1.tcs)).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0300;
								case 3:
									num2 = 2;
									continue;
								case 5:
									{
										flag = ((ETTask<bool>)(eTTask)).GetResult();
										break;
									}
									IL_0300:
									num2 = 5;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 3;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										num2 = 2;
										continue;
									}
									break;
								case 0:
									((ETCancellationToken)(eTCancellationToken4)).Remove((Action)(new Action(CancelAction)));
									break;
								case 2:
								{
									ETCancellationToken eTCancellationToken3 = cancellationToken;
									if (eTCancellationToken3 == null)
									{
										eTCancellationToken4 = eTCancellationToken3;
										num2 = 1;
									}
									else
									{
										eTCancellationToken4 = eTCancellationToken3;
										num2 = 0;
									}
									continue;
								}
								case 1:
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_0037:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
				void CancelAction()
				{
					int num3 = 0;
					while (true)
					{
						switch (num3)
						{
						default:
							if (!((LogicTimerComponent)(((<>c__DisplayClass14_0)(object)this).<>4__this)).Remove((((<>c__DisplayClass14_0)(object)this).timerId)))
							{
								return;
							}
							break;
						case 1:
							((ETTask<bool>)(((<>c__DisplayClass14_0)(object)this).tcs)).SetResult((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							return;
						}
						num3 = 1;
					}
				}
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly MultiMap<long, long> TimeId = new MultiMap<long, long>(0);

		private readonly Queue<long> timeOutTime = new Queue<long>();

		private readonly Queue<long> timeOutTimerIds = new Queue<long>();

		private readonly Dictionary<long, LogicTimerAction> timerActions = new Dictionary<long, LogicTimerAction>();

		private long idGenerator;

		private long frameNow;

		private long minTime = -1;

		private long GetId()
		{
			return idGenerator = ExprUtility.Add((idGenerator), (1));
		}

		public unsafe void Update()
		{
			int num = 1;
			long key = default;
			int num3 = default;
			List<long> list = default;
			LogicTimerAction value = default;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					frameNow += 1;
					if (frameNow < minTime)
					{
						return;
					}
					num = 0;
					break;
				default:
					if (((ET.SortedDictionary<long, List<long>>)(TimeId)).Count != 0)
					{
						num = 2;
						break;
					}
					return;
				case 0:
				{
					ET.SortedDictionary<long, List<long>>.Enumerator enumerator = TimeId.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00be:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
									break;
								case 1:
									if (((ET.SortedDictionary<long, List<long>>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_008e;
								default:
									key = ((ET.SortedDictionary<long, List<long>>.Enumerator*)((nint)(&enumerator)))->Current.Key;
									num = ((key <= frameNow) ? 3 : 2);
									continue;
								case 2:
									minTime = key;
									goto end_IL_008e;
								}
								timeOutTime.Enqueue(key);
								goto IL_00be;
								continue;
								end_IL_008e:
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
					while (true)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 7:
								num = ((num3 >= list.Count) ? 3 : 5);
								continue;
							case 6:
								((LogicTimerComponent)(this)).Run((LogicTimerAction)(value));
								goto IL_01dc;
							case 1:
								if (timeOutTimerIds.Count <= ExprUtility.Multiply((-1691519837), (0)))
								{
									return;
								}
								num = 4;
								continue;
							case 3:
								break;
							case 0:
								if (timeOutTime.Count > 0)
								{
									num = 2;
									continue;
								}
								goto IL_01dc;
							case 4:
							{
								long key2 = timeOutTimerIds.Dequeue();
								if (timerActions.Remove(key2, out value))
								{
									num = 6;
									continue;
								}
								goto IL_01dc;
							}
							case 5:
							{
								long item = list[num3];
								timeOutTimerIds.Enqueue(item);
								num3 += 1;
								goto IL_01e8;
							}
							default:
								{
									num2 = timeOutTime.Dequeue();
									list = ((MultiMap<long, long>)(TimeId))[(num2)];
									num3 = 0;
									goto IL_01e8;
								}
								IL_01e8:
								num = 7;
								continue;
								IL_01dc:
								num = 1;
								continue;
							}
							break;
						}
						((MultiMap<long, long>)(TimeId)).Remove((num2));
					}
				}
				}
			}
		}

		private void Run(LogicTimerAction timerAction)
		{
			int num = 2;
			ETTask<bool> eTTask = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((ETTask)((ETTask)timerAction.Object)).SetResult();
					goto IL_012b;
				case 3:
					eTTask = timerAction.Object as ETTask<bool>;
					num = ((eTTask == null) ? 5 : 4);
					continue;
				case 1:
					((EventSystem)(Singleton<EventSystem>.Instance)).Invoke((timerAction.Type), (new ET.TimerCallback
					{
						Args = timerAction.Object
					}));
					((LogicTimerAction)(timerAction)).Recycle();
					return;
				case 4:
					((ETTask<bool>)(eTTask)).SetResult((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_012b;
				case 0:
					((LogicTimerAction)(timerAction)).Recycle();
					return;
				case 6:
					{
						timerAction.StartFrame = frameNow;
						((LogicTimerComponent)(this)).AddTimer((LogicTimerAction)(timerAction));
						((EventSystem)(Singleton<EventSystem>.Instance)).Invoke((timerAction.Type), (new ET.TimerCallback
						{
							Args = timerAction.Object
						}));
						return;
					}
					IL_012b:
					num = 0;
					continue;
				}
				TimerClass timerClass = timerAction.TimerClass;
				switch (timerClass - (1))
				{
				default:
					return;
				case TimerClass.OnceWaitTimer:
					num = 6;
					break;
				case TimerClass.OnceTimer:
					num = 3;
					break;
				case TimerClass.None:
					num = 1;
					break;
				}
			}
		}

		private void AddTimer(LogicTimerAction timer)
		{
			int num = 1;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					minTime = num2;
					return;
				}
				num2 = timer.StartFrame + timer.Frame;
				((MultiMap<long, long>)(TimeId)).Add((num2), (timer.Id));
				timerActions.Add(timer.Id, timer);
				if (num2 < minTime)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public bool Remove(ref long id)
		{
			long num = id;
			id = 0;
			return ((LogicTimerComponent)(this)).Remove((num));
		}

		private bool Remove(long id)
		{
			int num = ((id != 0L) ? 3 : 4);
			LogicTimerAction value = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (timerActions.Remove(id, out value) ? 2 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					frameNow = 0;
					goto IL_008b;
				case 2:
					((LogicTimerAction)(value)).Recycle();
					if (timerActions.Count == 0)
					{
						num = 0;
						break;
					}
					goto IL_008b;
				default:
					return (byte)(0) != 0;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_008b:
					num = 1;
					break;
				}
			}
		}

		public unsafe ETTask<bool> WaitFrameAsync(ETCancellationToken cancellationToken = null)
		{
			int num = 0;
			ILogicThreadWait logicThreadWait = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ILogicThreadWait)(logicThreadWait)).WaitFrameAsync((ETCancellationToken)(cancellationToken));
				case 1:
					return ((LogicTimerComponent)(this)).WaitAsync((EngineTime.fixedDeltaTime_Orignal), (ETCancellationToken)(cancellationToken));
				}
				num = (LogicTimerComponent.TryRedirectWait(out *(ILogicThreadWait*)((UIntPtr)(&logicThreadWait))) ? 2 : 1);
			}
		}

		[AsyncStateMachine(typeof(<WaitAsync>d__14))]
		public unsafe ETTask<bool> WaitAsync(FP time, ETCancellationToken cancellationToken = null)
		{
			<WaitAsync>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.time = time;
			obj.cancellationToken = cancellationToken;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LogicTimerComponent.<WaitAsync>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool TryRedirectWait(out ILogicThreadWait logicWait)
		{
			logicWait = LogicThreadWait.Current;
			return logicWait != null;
		}

		public long NewOnceTimer(FP time, int type, object args)
		{
						goto __obf_state_271_default;
			__obf_state_271_default:
				if ((time) <= ((FP)(0)))
				{
					goto __obf_state_271_0;
				}
				goto IL_006a;
			__obf_state_271_0:
				Log.Error((string)($"new once time too small: {time}"));
				goto IL_006a;
			__obf_state_271_2:
				{
					LogicTimerAction logicTimerAction = LogicTimerAction.Create((((LogicTimerComponent)(this)).GetId()), (TimerClass)(1), (frameNow), (time), (type), (args));
					((LogicTimerComponent)(this)).AddTimer((LogicTimerAction)(logicTimerAction));
					return logicTimerAction.Id;
				}
			IL_006a:
				goto __obf_state_271_2;


		}

		public long NewOnceWaitTimer(FP time, int type, object args)
		{
						goto __obf_state_272_default;
			__obf_state_272_default:
				if ((time) <= ((FP)(0)))
				{
					goto __obf_state_272_1;
				}
				goto IL_003e;
			__obf_state_272_1:
				Log.Error((string)($"new once time too small: {time}"));
				goto IL_003e;
			__obf_state_272_2:
				{
					LogicTimerAction logicTimerAction = LogicTimerAction.Create((((LogicTimerComponent)(this)).GetId()), (TimerClass)(2), (frameNow), (time), (type), (args));
					((LogicTimerComponent)(this)).AddTimer((LogicTimerAction)(logicTimerAction));
					return logicTimerAction.Id;
				}
			IL_003e:
				goto __obf_state_272_2;


		}

		public long NewFrameTimer(int type, object args)
		{
			return ((LogicTimerComponent)(this)).NewRepeatedTimerInner((EngineTime.fixedDeltaTime_Orignal), (type), (args));
		}

		private long NewRepeatedTimerInner(FP time, int type, object args)
		{
			LogicTimerAction logicTimerAction = LogicTimerAction.Create((((LogicTimerComponent)(this)).GetId()), (TimerClass)(3), (frameNow), (time), (type), (args));
			((LogicTimerComponent)(this)).AddTimer((LogicTimerAction)(logicTimerAction));
			return logicTimerAction.Id;
		}

		public long NewRepeatedTimer(FP time, int type, object args)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(time) < (EngineTime.fixedDeltaTime_Orignal)) ? 2 : 1);
					break;
				case 1:
					Log.Error((string)($"time too small: {time}"));
					return 0;
				case 2:
					return ((LogicTimerComponent)(this)).NewRepeatedTimerInner((time), (type), (args));
				}
			}
		}

		public void BeforeFixedUpdate()
		{
			if (!EngineRuntime.Pause)
			{
				switch (0)
				{
				}
				((LogicTimerComponent)(this)).Update();
			}
		}

		public void FixedUpdate()
		{
		}

		public void LateFixedUpdate()
		{
		}
	}
}
