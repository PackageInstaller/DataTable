namespace VGame.Battle.Function
{
	public sealed class BattleLogicTimerService : IBattleTimerService, ILogicThreadWait, IBattleLogicTickTimerService
	{
		private sealed class TimerEntry
		{
			public long Id;

			public long DueTick;

			public ETTask<bool> Completion;
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct DueOrder : IComparer<TimerEntry>
		{
			public int Compare(TimerEntry x, TimerEntry y)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
					{
						int num2 = x.DueTick.CompareTo(y.DueTick);
						if (num2 == 0)
						{
							break;
						}
						return num2;
					}
					case 0:
						return x.Id.CompareTo(y.Id);
					}
					num = 0;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass26_0
		{
			public BattleLogicTimerService <>4__this;

			public long id;

			public ETTask<bool> completion;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AwaitCompletion>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleLogicTimerService <>4__this;

			public long id;

			public ETTask<bool> completion;

			public ETCancellationToken cancellationToken;

			private <>c__DisplayClass26_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<>8__1 = new <>c__DisplayClass26_0();
						<>8__1.<>4__this = <>4__this;
						<>8__1.id = id;
						<>8__1.completion = completion;
						((ETCancellationToken)(cancellationToken)).Add((System.Action)(new System.Action(Cancel)));
					}
					try
					{
						int num2 = ((num != 0) ? 2 : 1);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00f7;
							default:
								eTTask = ((ETTask<bool>)(<>8__1.completion)).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00f7;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(BattleLogicTimerService.<AwaitCompletion>d__26*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							case 3:
								{
									flag = ((ETTask<bool>)(eTTask)).GetResult();
									break;
								}
								IL_00f7:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_01a9;
								}
								break;
							case 1:
								((ETCancellationToken)(cancellationToken)).Remove((System.Action)(new System.Action(Cancel)));
								break;
							}
							break;
							IL_01a9:
							num2 = 1;
						}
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
				void Cancel()
				{
					int num3;
					if (TraceRt.On)
					{
						num3 = 1;
						goto IL_0008;
					}
					goto IL_0057;
					IL_0057:
					num3 = 0;
					goto IL_0008;
					IL_0008:
					while (true)
					{
						switch (num3)
						{
						case 0:
							if (((BattleLogicTimerService)(((<>c__DisplayClass26_0)(object)this).<>4__this)).RemoveEntry((((<>c__DisplayClass26_0)(object)this).id)))
							{
								goto IL_008d;
							}
							return;
						case 2:
							((ETTask<bool>)(((<>c__DisplayClass26_0)(object)this).completion)).SetResult((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							return;
						}
						break;
						IL_008d:
						num3 = 2;
					}
					TraceRt.E0((260436378));
					goto IL_0057;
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

		private readonly BattleExecutionContext context;

		private readonly FP originalFixedDelta;

		private readonly Dictionary<long, TimerEntry> entries;

		private readonly List<TimerEntry> due;

		private long nextId;

		private long currentTick;

		private bool cancelingOpeningWaits;

		public long WaitCount
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				BattleLogicTimerService battleLogicTimerService = default;
				long num2 = default;
				while (true)
				{
					BattleLogicTimerService battleLogicTimerService2;
					long num3;
					switch (num)
					{
					case 2:
						battleLogicTimerService2 = battleLogicTimerService;
						num3 = TraceRt.WL((num2), (426582535));
						goto IL_004a;
					default:
						battleLogicTimerService2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleLogicTimerService = battleLogicTimerService2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 1:
						{
							battleLogicTimerService.<WaitCount>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleLogicTimerService = battleLogicTimerService2;
						num = 1;
						break;
					}
				}
			}
		}

		public BattleLogicTimerService(BattleExecutionContext context)
		{
			int num = 2;
			BattleLogicTimerService battleLogicTimerService = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					throw new ArgumentOutOfRangeException("context", "Battle original fixed delta must be positive.");
				case 1:
					throw new System.ArgumentNullException("context");
				case 0:
					battleLogicTimerService.context = battleExecutionContext;
					originalFixedDelta = FP.FromRaw((((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(context)).Clock)).Logic)).OriginalFixedDeltaRaw));
					if ((originalFixedDelta) <= ((0)))
					{
						num = 3;
						continue;
					}
					return;
				}
				entries = new Dictionary<long, TimerEntry>();
				due = new List<TimerEntry>();
				base..ctor();
				if (context == null)
				{
					battleExecutionContext = context;
					battleLogicTimerService = this;
					num = 1;
				}
				else
				{
					battleExecutionContext = context;
					battleLogicTimerService = this;
					num = 0;
				}
			}
		}

		public ETTask<bool> WaitFrameAsync(ETCancellationToken cancellationToken = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				((BattleLogicTimerService)(this)).AssertLogicOrLoadingWorker((string)("BattleTimer.WaitFrameAsync"));
				long num2 = ((BattleLogicTimerService)(this)).WaitCount;
				((BattleLogicTimerService)(this)).WaitCount = (num2 + (1));
				return ((BattleLogicTimerService)(this)).WaitUntil((ExprUtility.Add((currentTick), (1))), (ETCancellationToken)(cancellationToken));
			}
			}
			TraceRt.E0((149928879));
			goto IL_0029;
		}

		public ETTask<bool> WaitSecondsAsync(float seconds, ETCancellationToken cancellationToken = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((BattleLogicTimerService)(this)).WaitAsync(((FP)(seconds)), (ETCancellationToken)(cancellationToken));
			}
			TraceRt.E1((16376146), ((int)seconds));
			goto IL_0031;
		}

		public unsafe ETTask<bool> WaitAsync(FP time, ETCancellationToken cancellationToken = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00bf;
			IL_00bf:
			num = 3;
			goto IL_000b;
			IL_000b:
			ETTask<bool> eTTask6 = default;
			ETTask<bool> eTTask7 = default;
			int num4 = default;
			ETTask<bool> eTTask4 = default;
			ETTask<bool> eTTask2 = default;
			while (true)
			{
				ETTask<bool> eTTask;
				ETTask<bool> eTTask3;
				int num2;
				switch (num)
				{
				case 0:
				{
					ETTask<bool> result = eTTask6;
					((ETTask<bool>)(eTTask7)).SetResult((((byte)num4)) != 0);
					return result;
				}
				case 6:
				{
					ETTask<bool> eTTask5 = ETTask<bool>.Create((((byte)(1))) != 0);
					if (!cancelingOpeningWaits)
					{
						eTTask4 = eTTask5;
						eTTask2 = eTTask5;
						num = 1;
					}
					else
					{
						eTTask4 = eTTask5;
						eTTask2 = eTTask5;
						num = 5;
					}
					continue;
				}
				case 1:
					eTTask = eTTask2;
					eTTask3 = eTTask4;
					num2 = (((((ETCancellationToken)(cancellationToken)).IsCancel() ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0158;
				case 3:
				{
					((BattleLogicTimerService)(this)).AssertLogicOrLoadingWorker((string)("BattleTimer.WaitAsync"));
					long num3 = ((BattleLogicTimerService)(this)).WaitCount;
					((BattleLogicTimerService)(this)).WaitCount = (num3 + (1));
					num = ((((FP*)((nint)(&time)))->RawValue != 0L) ? 2 : 6);
					continue;
				}
				case 5:
					eTTask = eTTask2;
					eTTask3 = eTTask4;
					num2 = 0;
					goto IL_0158;
				case 2:
					{
						return ((BattleLogicTimerService)(this)).WaitUntil((currentTick + ((BattleLogicTimerService)(this)).ToFrames((time))), (ETCancellationToken)(cancellationToken));
					}
					IL_0158:
					num4 = num2;
					eTTask7 = eTTask3;
					eTTask6 = eTTask;
					num = 0;
					continue;
				}
				break;
			}
			int num5 = 356555407;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num5), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_00bf;
		}

		public long NewOnceWaitTimer(FP time, int type, ETTask<bool> completion)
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
				((BattleLogicTimerService)(this)).AssertLogicOrLoadingWorker((string)("BattleTimer.NewOnceWaitTimer"));
				long num2 = ((BattleLogicTimerService)(this)).WaitCount;
				((BattleLogicTimerService)(this)).WaitCount = (num2 + (1));
				return ((BattleLogicTimerService)(this)).AddEntry((currentTick + ((BattleLogicTimerService)(this)).ToFrames((time))), (ETTask<bool>)(completion));
			}
			}
			int num3 = 56475614;
			long serializedValue = time._serializedValue;
			TraceRt.E2((num3), ((int)(serializedValue ^ (serializedValue >> 32))), (type));
			goto IL_0018;
		}

		public bool Remove(ref long timerId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				((BattleLogicTimerService)(this)).AssertLogicOrLoadingWorker((string)("BattleTimer.Remove"));
				long num2 = timerId;
				timerId = ExprUtility.Multiply((-1691519837), (0));
				return ((BattleLogicTimerService)(this)).RemoveEntry((num2));
			}
			}
			TraceRt.E0((185928615));
			goto IL_003a;
		}

		public void BeginBattle()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00f7;
			IL_00f7:
			num = 2;
			goto IL_0008;
			IL_0008:
			BattleLogicTimerService battleLogicTimerService5 = default;
			long num6 = default;
			int num2 = default;
			BattleLogicTimerService battleLogicTimerService = default;
			Dictionary<long, TimerEntry> dictionary2 = default;
			BattleLogicTimerService battleLogicTimerService2 = default;
			int num3 = default;
			while (true)
			{
				BattleLogicTimerService battleLogicTimerService4;
				long num5;
				BattleLogicTimerService battleLogicTimerService6;
				int num7;
				switch (num)
				{
				case 6:
					battleLogicTimerService5.currentTick = num6;
					if (cancelingOpeningWaits)
					{
						return;
					}
					num = 1;
					continue;
				case 5:
					battleLogicTimerService4 = battleLogicTimerService5;
					num5 = TraceRt.WL((num6), (168006373));
					goto IL_0122;
				case 3:
					battleLogicTimerService6 = this;
					num7 = 1;
					if (TraceRt.On)
					{
						num2 = num7;
						battleLogicTimerService = battleLogicTimerService6;
						num = 7;
						continue;
					}
					goto IL_013f;
				case 7:
					battleLogicTimerService6 = battleLogicTimerService;
					num7 = TraceRt.WI((num2), (21579604));
					goto IL_013f;
				case 2:
					battleLogicTimerService4 = this;
					num5 = 0;
					if (TraceRt.On)
					{
						num6 = num5;
						battleLogicTimerService5 = battleLogicTimerService4;
						num = 5;
						continue;
					}
					goto IL_0122;
				case 1:
					if (entries.Count == 0)
					{
						return;
					}
					num = 3;
					continue;
				case 4:
					{
						battleLogicTimerService.cancelingOpeningWaits = (byte)num2 != 0;
						try
						{
							switch (0)
							{
							default:
							{
								Dictionary<long, TimerEntry>.Enumerator enumerator = entries.GetEnumerator();
								try
								{
									while (true)
									{
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (enumerator.MoveNext())
												{
													num = 0;
													continue;
												}
												return;
											}
											break;
										}
										((ETTask<bool>)(enumerator.Current.Value.Completion)).SetResult((((byte)(0))) != 0);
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
						finally
						{
							num = 0;
							while (true)
							{
								Dictionary<long, TimerEntry> dictionary;
								BattleLogicTimerService battleLogicTimerService3;
								int num4;
								switch (num)
								{
								case 1:
									dictionary = dictionary2;
									TraceRt.WS((518549602));
									goto IL_02a0;
								case 2:
									battleLogicTimerService3 = battleLogicTimerService2;
									num4 = TraceRt.WI((num3), (512148872));
									goto IL_02bc;
								case 4:
									dictionary2.Clear();
									battleLogicTimerService3 = this;
									num4 = 0;
									if (TraceRt.On)
									{
										num3 = num4;
										battleLogicTimerService2 = battleLogicTimerService3;
										num = 2;
										continue;
									}
									goto IL_02bc;
								default:
									dictionary = entries;
									if (TraceRt.On)
									{
										dictionary2 = dictionary;
										num = 1;
										continue;
									}
									goto IL_02a0;
								case 3:
									{
										battleLogicTimerService2.cancelingOpeningWaits = (byte)num3 != 0;
										break;
									}
									IL_02a0:
									dictionary2 = dictionary;
									num = 4;
									continue;
									IL_02bc:
									num3 = num4;
									battleLogicTimerService2 = battleLogicTimerService3;
									num = 3;
									continue;
								}
								break;
							}
						}
					}
					IL_0122:
					num6 = num5;
					battleLogicTimerService5 = battleLogicTimerService4;
					num = 6;
					continue;
					IL_013f:
					num2 = num7;
					battleLogicTimerService = battleLogicTimerService6;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((285188632));
			goto IL_00f7;
		}

		public void Advance()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0009;
			}
			goto IL_00a5;
			IL_00a5:
			num = 2;
			goto IL_0009;
			IL_0009:
			long num2 = default;
			BattleLogicTimerService battleLogicTimerService = default;
			List<TimerEntry> list = default;
			TimerEntry timerEntry = default;
			TimerEntry current = default;
			Dictionary<long, TimerEntry> dictionary = default;
			long num4 = default;
			TimerEntry timerEntry3 = default;
			int num3 = default;
			List<TimerEntry> list3 = default;
			while (true)
			{
				BattleLogicTimerService battleLogicTimerService2;
				long num6;
				switch (num)
				{
				case 0:
					battleLogicTimerService2 = this;
					num6 = currentTick + ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num6;
						battleLogicTimerService = battleLogicTimerService2;
						num = 3;
						continue;
					}
					goto IL_00c1;
				case 3:
					battleLogicTimerService2 = battleLogicTimerService;
					num6 = TraceRt.WL((num2), (0x701CDD00 ^ 2015628743));
					goto IL_00c1;
				case 2:
					if (!cancelingOpeningWaits)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					{
						battleLogicTimerService.currentTick = num2;
						Dictionary<long, TimerEntry>.ValueCollection.Enumerator enumerator = entries.Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_016d:
								num = 2;
								while (true)
								{
									List<TimerEntry> list2;
									TimerEntry timerEntry2;
									switch (num)
									{
									case 0:
										list.Add(timerEntry);
										break;
									case 3:
										list2 = due;
										timerEntry2 = current;
										if (TraceRt.On)
										{
											timerEntry = timerEntry2;
											list = list2;
											num = 1;
											continue;
										}
										goto IL_0194;
									default:
										current = enumerator.Current;
										if (current.DueTick <= currentTick)
										{
											num = 3;
											continue;
										}
										break;
									case 1:
										list2 = list;
										timerEntry2 = timerEntry;
										TraceRt.WS((267725639));
										goto IL_0194;
									case 2:
										{
											if (enumerator.MoveNext())
											{
												num = 4;
												continue;
											}
											goto end_IL_00f4;
										}
										IL_0194:
										timerEntry = timerEntry2;
										list = list2;
										num = 0;
										continue;
									}
									goto IL_016d;
									continue;
									end_IL_00f4:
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
							switch (num)
							{
							case 1:
								InsertionSort.Sort<BattleLogicTimerService.TimerEntry, BattleLogicTimerService.DueOrder>((IList<BattleLogicTimerService.TimerEntry>)(due));
								break;
							default:
								if (due.Count > (1))
								{
									goto IL_021e;
								}
								break;
							}
							break;
							IL_021e:
							num = 1;
						}
						try
						{
							num = 1;
							while (true)
							{
								Dictionary<long, TimerEntry> dictionary2;
								long num5;
								switch (num)
								{
								case 0:
									if (dictionary.Remove(num4))
									{
										num = 3;
										continue;
									}
									goto IL_025d;
								case 2:
									dictionary2 = dictionary;
									num5 = num4;
									TraceRt.WS((522426818));
									break;
								case 3:
									((ETTask<bool>)(timerEntry3.Completion)).SetResult((((byte)(1))) != 0);
									goto IL_025d;
								default:
									num3 = 0;
									goto IL_02c2;
								case 4:
									timerEntry3 = due[num3];
									dictionary2 = entries;
									num5 = timerEntry3.Id;
									if (TraceRt.On)
									{
										num4 = num5;
										dictionary = dictionary2;
										num = 2;
										continue;
									}
									break;
								case 6:
									if (num3 >= due.Count)
									{
										return;
									}
									num = 4;
									continue;
								case 5:
									{
										num3 += 1;
										goto IL_02c2;
									}
									IL_025d:
									num = 5;
									continue;
									IL_02c2:
									num = 6;
									continue;
								}
								num4 = num5;
								dictionary = dictionary2;
								num = 0;
							}
						}
						finally
						{
							num = 2;
							while (true)
							{
								List<TimerEntry> list4;
								switch (num)
								{
								case 0:
									list4 = list3;
									TraceRt.WS((ExprUtility.Multiply((1588340603), (-1415756189))));
									goto IL_039f;
								default:
									list4 = due;
									if (TraceRt.On)
									{
										list3 = list4;
										num = 0;
										continue;
									}
									goto IL_039f;
								case 1:
									{
										list3.Clear();
										break;
									}
									IL_039f:
									list3 = list4;
									num = 1;
									continue;
								}
								break;
							}
						}
					}
					IL_00c1:
					num2 = num6;
					battleLogicTimerService = battleLogicTimerService2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((173693065));
			goto IL_00a5;
		}

		private int ToFrames(FP time)
		{
			return TSMath.RoundToInt(((time) / (originalFixedDelta)));
		}

		private long AddEntry(long dueTick, ETTask<bool> completion)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_0008;
			}
			goto IL_0062;
			IL_0062:
			num = 5;
			goto IL_0008;
			IL_0008:
			BattleLogicTimerService battleLogicTimerService2 = default;
			long num13 = default;
			Dictionary<long, TimerEntry> dictionary5 = default;
			long num7 = default;
			TimerEntry timerEntry6 = default;
			TimerEntry timerEntry8 = default;
			long num9 = default;
			Dictionary<long, TimerEntry> dictionary = default;
			long num2 = default;
			TimerEntry timerEntry = default;
			long num15 = default;
			TimerEntry timerEntry12 = default;
			TimerEntry timerEntry11 = default;
			long num14 = default;
			Dictionary<long, TimerEntry> dictionary7 = default;
			long num3 = default;
			long num11 = default;
			ETTask<bool> eTTask = default;
			TimerEntry timerEntry4 = default;
			TimerEntry timerEntry3 = default;
			long num5 = default;
			Dictionary<long, TimerEntry> dictionary3 = default;
			while (true)
			{
				BattleLogicTimerService battleLogicTimerService;
				long num12;
				Dictionary<long, TimerEntry> dictionary4;
				long num6;
				TimerEntry timerEntry5;
				TimerEntry timerEntry7;
				long num8;
				Dictionary<long, TimerEntry> dictionary2;
				long num4;
				TimerEntry timerEntry2;
				Dictionary<long, TimerEntry> dictionary8;
				long num16;
				TimerEntry timerEntry13;
				TimerEntry timerEntry14;
				long num17;
				Dictionary<long, TimerEntry> dictionary6;
				long num10;
				TimerEntry timerEntry9;
				TimerEntry timerEntry10;
				ETTask<bool> eTTask2;
				switch (num)
				{
				case 8:
					battleLogicTimerService = battleLogicTimerService2;
					num12 = TraceRt.WL((num13), (398795366));
					goto IL_0228;
				case 5:
					num = ((!cancelingOpeningWaits) ? 13 : 3);
					continue;
				case 2:
					dictionary4 = dictionary5;
					num6 = num7;
					timerEntry5 = timerEntry6;
					timerEntry7 = timerEntry8;
					num8 = TraceRt.WL((num9), (216975821));
					goto IL_024b;
				case 3:
					((ETTask<bool>)(completion)).SetResult((((byte)(0))) != 0);
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
					dictionary2 = dictionary;
					num4 = num2;
					timerEntry2 = timerEntry;
					TraceRt.WS((201319801));
					goto IL_02c5;
				case 6:
					dictionary8 = dictionary5;
					num16 = num7;
					timerEntry13 = timerEntry6;
					timerEntry8.Id = num9;
					timerEntry14 = timerEntry13;
					num17 = dueTick;
					if (TraceRt.On)
					{
						num15 = num17;
						timerEntry12 = timerEntry14;
						timerEntry11 = timerEntry13;
						num14 = num16;
						dictionary7 = dictionary8;
						num = 10;
						continue;
					}
					goto IL_0275;
				case 4:
					battleLogicTimerService2.nextId = num13;
					num3 = num11;
					dictionary4 = entries;
					num6 = num3;
					timerEntry5 = new TimerEntry();
					timerEntry7 = timerEntry5;
					num8 = num3;
					if (TraceRt.On)
					{
						num9 = num8;
						timerEntry8 = timerEntry7;
						timerEntry6 = timerEntry5;
						num7 = num6;
						dictionary5 = dictionary4;
						num = 2;
						continue;
					}
					goto IL_024b;
				case 10:
					dictionary8 = dictionary7;
					num16 = num14;
					timerEntry13 = timerEntry11;
					timerEntry14 = timerEntry12;
					num17 = TraceRt.WL((num15), (479871233));
					goto IL_0275;
				case 12:
					dictionary6 = dictionary7;
					num10 = num14;
					timerEntry9 = timerEntry11;
					timerEntry12.DueTick = num15;
					timerEntry10 = timerEntry9;
					eTTask2 = completion;
					if (TraceRt.On)
					{
						eTTask = eTTask2;
						timerEntry4 = timerEntry10;
						timerEntry3 = timerEntry9;
						num5 = num10;
						dictionary3 = dictionary6;
						num = 11;
						continue;
					}
					goto IL_029f;
				case 13:
					battleLogicTimerService = this;
					num11 = nextId + (1);
					num12 = num11;
					if (TraceRt.On)
					{
						num13 = num12;
						battleLogicTimerService2 = battleLogicTimerService;
						num = 8;
						continue;
					}
					goto IL_0228;
				case 11:
					dictionary6 = dictionary3;
					num10 = num5;
					timerEntry9 = timerEntry3;
					timerEntry10 = timerEntry4;
					eTTask2 = eTTask;
					TraceRt.WO((eTTask2), (514332834));
					goto IL_029f;
				case 0:
					dictionary2 = dictionary3;
					num4 = num5;
					timerEntry2 = timerEntry3;
					timerEntry4.Completion = eTTask;
					if (TraceRt.On)
					{
						timerEntry = timerEntry2;
						num2 = num4;
						dictionary = dictionary2;
						num = 1;
						continue;
					}
					goto IL_02c5;
				case 7:
					{
						dictionary.Add(num2, timerEntry);
						return num3;
					}
					IL_024b:
					num9 = num8;
					timerEntry8 = timerEntry7;
					timerEntry6 = timerEntry5;
					num7 = num6;
					dictionary5 = dictionary4;
					num = 6;
					continue;
					IL_029f:
					eTTask = eTTask2;
					timerEntry4 = timerEntry10;
					timerEntry3 = timerEntry9;
					num5 = num10;
					dictionary3 = dictionary6;
					num = 0;
					continue;
					IL_0228:
					num13 = num12;
					battleLogicTimerService2 = battleLogicTimerService;
					num = 4;
					continue;
					IL_0275:
					num15 = num17;
					timerEntry12 = timerEntry14;
					timerEntry11 = timerEntry13;
					num14 = num16;
					dictionary7 = dictionary8;
					num = 12;
					continue;
					IL_02c5:
					timerEntry = timerEntry2;
					num2 = num4;
					dictionary = dictionary2;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E1((403463764), ((int)(dueTick ^ (dueTick >> 32))));
			goto IL_0062;
		}

		private bool RemoveEntry(long id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0079;
			IL_0079:
			num = 4;
			goto IL_0008;
			IL_0008:
			Dictionary<long, TimerEntry> dictionary = default;
			long num2 = default;
			while (true)
			{
				Dictionary<long, TimerEntry> dictionary2;
				long num3;
				switch (num)
				{
				case 3:
					dictionary2 = dictionary;
					num3 = num2;
					TraceRt.WS((442989041));
					goto IL_00cc;
				case 4:
					if (id != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_0068;
				case 1:
					dictionary2 = entries;
					num3 = id;
					if (TraceRt.On)
					{
						num2 = num3;
						dictionary = dictionary2;
						num = 3;
						continue;
					}
					goto IL_00cc;
				case 6:
					if (!cancelingOpeningWaits)
					{
						num = 1;
						continue;
					}
					goto IL_0068;
				case 5:
					return dictionary.Remove(num2);
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0068:
					num = 2;
					continue;
					IL_00cc:
					num2 = num3;
					dictionary = dictionary2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((46778161), ((int)(id ^ (id >> 32))));
			goto IL_0079;
		}

		private void AssertLogicOrLoadingWorker(string operation)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_008f;
			IL_008f:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsLogicThread)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					if (((BattleExecutionContext)(context)).TryAllowLegacyLoadingWorker())
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).AssertLogicDomain((string)(operation));
					return;
				}
				break;
			}
			TraceRt.E0((383456284));
			goto IL_008f;
		}

		private ETTask<bool> WaitUntil(long dueTick, ETCancellationToken cancellationToken)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005d;
			IL_005d:
			num = 3;
			goto IL_0008;
			IL_0008:
			long num2 = default;
			ETTask<bool> eTTask = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ((BattleLogicTimerService)(this)).AddEntry((dueTick), (ETTask<bool>)(eTTask));
					if (num2 != 0L && cancellationToken != null)
					{
						num = 2;
						continue;
					}
					return eTTask;
				case 2:
					return ((BattleLogicTimerService)(this)).AwaitCompletion((num2), (ETTask<bool>)(eTTask), (ETCancellationToken)(cancellationToken));
				case 3:
					eTTask = ETTask<bool>.Create((((byte)(1))) != 0);
					num = (((ETCancellationToken)(cancellationToken)).IsCancel() ? 1 : 4);
					continue;
				case 1:
					((ETTask<bool>)(eTTask)).SetResult((((byte)(0))) != 0);
					return eTTask;
				}
				break;
			}
			TraceRt.E1((60514844), ((int)(dueTick ^ ExprUtility.ShiftRight((dueTick), (32)))));
			goto IL_005d;
		}

		[AsyncStateMachine(typeof(<AwaitCompletion>d__26))]
		private unsafe ETTask<bool> AwaitCompletion(long id, ETTask<bool> completion, ETCancellationToken cancellationToken)
		{
			<AwaitCompletion>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.id = id;
			obj.completion = completion;
			obj.cancellationToken = cancellationToken;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleLogicTimerService.<AwaitCompletion>d__26*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
