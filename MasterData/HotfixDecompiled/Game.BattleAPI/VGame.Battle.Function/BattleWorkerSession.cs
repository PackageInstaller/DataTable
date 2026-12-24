namespace VGame.Battle.Function
{
	internal sealed class BattleWorkerSession
	{
		private enum BattleStartPhase
		{
			Preparing,
			Ready,
			Submitted,
			Started
		}

		public const int StopWaitMilliseconds = 5000;

		private readonly IBattleWorkerMode mode;

		private IBattleThreadHost host;

		private BattlePlayerComponent player;

		private long sessionId;

		private long submitGapAtAttach;

		private bool faulted;

		private bool closed;

		private BattleStartPhase startPhase;

		private long lastOpeningPulse;

		private BattleControlStartRequest controlStart;

		private bool draining;

		private bool stopEntered;

		private BattleThreadHost leadHost;

		private BattleExecutionContext leadContext;

		public IBattleThreadHost Host => host;

		public BattlePlayerComponent Player => player;

		public long SessionId => sessionId;

		public bool Attached => (ulong)sessionId > (ulong)ExprUtility.Multiply((-1691519837), (0));

		public bool StartRequested => (uint)startPhase > (uint)(0);

		public bool BattleStarted => startPhase == (BattleStartPhase)3;

		public bool AcceptsInput
		{
			get
			{
				int num = 4;
				int num3 = default;
				IBattleThreadHost battleThreadHost2 = default;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 0:
						if (num3 != 0)
						{
							num = 1;
							break;
						}
						goto IL_004b;
					case 5:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00d9;
					case 2:
						num2 = ((((IBattleThreadHost)(battleThreadHost2)).State == (BattleThreadHostState)2) ? 1 : 0);
						goto IL_00d9;
					case 3:
						if (!stopEntered)
						{
							num = 7;
							break;
						}
						goto IL_004b;
					default:
						if (!closed)
						{
							num = 3;
							break;
						}
						goto IL_004b;
					case 7:
					{
						IBattleThreadHost battleThreadHost = host;
						if (battleThreadHost == null)
						{
							battleThreadHost2 = battleThreadHost;
							num = 5;
						}
						else
						{
							battleThreadHost2 = battleThreadHost;
							num = 2;
						}
						break;
					}
					case 1:
						return ((IBattleThreadHost)(host)).SessionState == (BattleWorkerSessionState)2;
					case 6:
						{
							return (byte)(0) != 0;
						}
						IL_00d9:
						num3 = num2;
						num = 0;
						break;
						IL_004b:
						num = 6;
						break;
					}
				}
			}
		}

		public bool StopEntered => stopEntered;

		public BattleWorkerPump Pump { get; set; }

		public bool SessionEnded
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (sessionId != 0L)
						{
							num = 1;
							break;
						}
						goto IL_0052;
					default:
						if (host != null)
						{
							num = 0;
							break;
						}
						goto IL_0052;
					case 4:
						return ((IBattleThreadHost)(host)).SessionState == (BattleWorkerSessionState)(4);
					case 5:
						return (byte)(1) != 0;
					case 1:
						num = ((((IBattleThreadHost)(host)).SessionState != BattleWorkerSessionState.Idle) ? 4 : 5);
						break;
					case 2:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_0052:
						num = 2;
						break;
					}
				}
			}
		}

		private bool CanRunAhead
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (BattleThreadHost.IsEditorDrivenFrame ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					case 2:
						return (byte)(0) != 0;
					}
					num = (((IBattleThreadHost)(host)).ExecutesOnCaller ? 2 : 0);
				}
			}
		}

		public BattleWorkerSession(IBattleWorkerMode mode)
		{
			this.mode = mode;
		}

		public bool TryAttach()
		{
			int num = 5;
			IBattleThreadHost battleThreadHost = default;
			BattlePlayerComponent battlePlayerComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					num = (closed ? 6 : 12);
					break;
				case 13:
					battleThreadHost = ((BattleWorkerSession)(this)).AcquireHost((BattlePlayerComponent)(battlePlayerComponent));
					if (battleThreadHost != null)
					{
						num = 1;
						break;
					}
					goto IL_00fb;
				case 4:
					num = (((IBattleWorkerMode)(mode)).CanRunSession ? 7 : 11);
					break;
				case 12:
					num = ((sessionId != 0L) ? 0 : 4);
					break;
				case 6:
					return (byte)(0) != 0;
				case 9:
					obj = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					goto IL_01e9;
				case 0:
					return (byte)(1) != 0;
				case 3:
					return (byte)(1) != 0;
				case 10:
					num = ((obj2 != null) ? 13 : 2);
					break;
				case 7:
					battlePlayerComponent = ((IBattleWorkerMode)(mode)).Player;
					if (battlePlayerComponent != null)
					{
						num = 9;
						break;
					}
					obj = null;
					goto IL_01e9;
				case 2:
					Log.Error((string)(ZString.Concat((string)("Battle "), (string)(((IBattleWorkerMode)(mode)).Name), (string)(" cannot start without an execution context."))));
					((BattleWorkerSession)(this)).ReportFailure((((byte)(1))) != 0);
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					if (((BattleWorkerSession)(this)).Attach((BattlePlayerComponent)(battlePlayerComponent), (IBattleThreadHost)(battleThreadHost)))
					{
						num = 3;
						break;
					}
					goto IL_00fb;
				case 8:
					{
						((BattleWorkerSession)(this)).ReportFailure((((byte)(1))) != 0);
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00fb:
					num = 8;
					break;
					IL_01e9:
					obj2 = obj;
					num = 10;
					break;
				}
			}
		}

		public void UpdateMainThread()
		{
						goto __obf_state_50_default;
			__obf_state_50_1:
				((BattleWorkerSession)(this)).CollectResults();
				return;
			__obf_state_50_default:
				if (!closed)
				{
					goto __obf_state_50_3;
				}
				return;
			__obf_state_50_2:
				if (((IBattleThreadHost)(host)).SessionFault == null)
				{
					goto IL_004c;
				}
				goto IL_0054;
			__obf_state_50_3:
				if (((BattleWorkerSession)(this)).Attached)
				{
					goto __obf_state_50_4;
				}
				goto IL_004c;
			__obf_state_50_4:
				if (((IBattleThreadHost)(host)).State == (BattleThreadHostState)2)
				{
					goto __obf_state_50_2;
				}
				goto IL_0054;
			__obf_state_50_0:
				{
					((IBattleWorkerMode)(mode)).UpdateMainThread((BattleWorkerSession)(this));
					return;
				}
			IL_0054:
				goto __obf_state_50_1;
			IL_004c:
				goto __obf_state_50_0;


		}

		public bool RequestBattleStart()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((BattleWorkerSession)(this)).StartRequested) ? 1 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					startPhase = (BattleStartPhase)ExprUtility.Xor((-2097817526), (-2097817525));
					return (byte)(1) != 0;
				}
			}
		}

		public void AdvanceOpening(bool advancing = true)
		{
			int num = 1;
			BattleStartPhase battleStartPhase = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (closed)
					{
						return;
					}
					num = 5;
					break;
				case 3:
					if (((BattleWorkerSession)(this)).SubmitOpeningCommand((BattleWorkerCommandKind)(9)))
					{
						num = 7;
						break;
					}
					return;
				case 5:
					if (!stopEntered)
					{
						num = 4;
						break;
					}
					return;
				case 7:
					startPhase = (BattleStartPhase)2;
					return;
				case 0:
					if (!((IBattleWorkerMode)(mode)).CanRunSession)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					battleStartPhase = startPhase;
					num = ((battleStartPhase == BattleStartPhase.Preparing) ? 6 : 2);
					break;
				case 6:
					((BattleWorkerSession)(this)).AdvancePreBattle(((advancing ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 2:
					if (battleStartPhase == (BattleStartPhase)(1) && advancing)
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}

		private void AdvancePreBattle(bool advancing)
		{
			int num = 6;
			int num4 = default;
			long num2 = default;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num4 = ((BattleWorkerSession)(this)).BeginOpeningLead();
					if (((IBattleWorkerMode)(mode)).FrameMode == BattleFrameMode.LivePve)
					{
						return;
					}
					num = 5;
					continue;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0137;
				case 7:
					num3 = 1;
					goto IL_0105;
				case 4:
					if (((BattleWorkerSession)(this)).SubmitOpeningCommand((BattleWorkerCommandKind)(8)))
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					if (BattleThreadHost.IsEditorDrivenFrame)
					{
						num = 7;
						continue;
					}
					goto IL_0105;
				case 0:
					if (num2 < num3 + num4)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					{
						num2 = 0;
						goto IL_0137;
					}
					IL_0105:
					num = 2;
					continue;
					IL_0137:
					num = 0;
					continue;
				}
				long num5 = ((BattleClock)(((BattleExecutionContext)(((BattlePlayerComponent)(player)).Context)).Clock)).MainFixedPulseIndex;
				num3 = num5 - lastOpeningPulse;
				lastOpeningPulse = num5;
				if (!advancing)
				{
					return;
				}
				num = 1;
			}
		}

		private int BeginOpeningLead()
		{
			int num = 16;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleExecutionContext battleExecutionContext = default;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return 0;
				case 0:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).OpEnd)
					{
						num = 7;
						break;
					}
					goto IL_029a;
				case 7:
					return ExprUtility.Multiply((-1691519837), (0));
				case 15:
					battleExecutionContext = ((BattlePlayerComponent)(player)).Context;
					battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(battleExecutionContext));
					num = ((((BattleWorldChannel)(battleWorldChannel)).DelayTicks > 0) ? 11 : 9);
					break;
				case 9:
					battleWorldSnapshot = ((BattleWorldChannel)(battleWorldChannel)).CurrentSnapshot;
					if (battleWorldSnapshot != null)
					{
						num = 3;
						break;
					}
					goto IL_00a4;
				case 17:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).InPreBattle)
					{
						num = 18;
						break;
					}
					goto IL_00a4;
				default:
					if (((IBattleWorkerMode)(mode)).FrameMode != (BattleFrameMode)(1))
					{
						num = 1;
						break;
					}
					goto IL_022c;
				case 11:
					return 0;
				case 3:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
					{
						num = 17;
						break;
					}
					goto IL_00a4;
				case 14:
					return 0;
				case 13:
					if (((BattleStateComponent)(((BattlePlayerComponent)(player)).BattleStateComp)).DungeonRecord == null)
					{
						num = 5;
						break;
					}
					goto IL_0276;
				case 12:
					num = ((((IBattleWorkerMode)(mode)).FrameMode != (BattleFrameMode)2) ? 13 : 0);
					break;
				case 2:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).RealStartBattle)
					{
						num = 12;
						break;
					}
					goto IL_00a4;
				case 4:
					return 0;
				case 5:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).PreBattleType != (EPreBattleType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 10;
						break;
					}
					goto IL_029a;
				case 18:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).SkipOpening)
					{
						num = 2;
						break;
					}
					goto IL_00a4;
				case 1:
					if (((BattleWorkerSession)(this)).CanRunAhead)
					{
						num = 15;
						break;
					}
					goto IL_022c;
				case 10:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).PreBattleType != (EPreBattleType)2)
					{
						goto IL_0276;
					}
					goto IL_029a;
				case 8:
					{
						int num2 = BattleWorldView.LeadFrameCount((((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(battleExecutionContext)).Clock)).Logic)).OriginalFixedDeltaRaw), (1));
						((BattleWorldChannel)(battleWorldChannel)).DelayTicks = (num2);
						return num2;
					}
					IL_022c:
					num = 6;
					break;
					IL_00a4:
					num = 14;
					break;
					IL_0276:
					num = 4;
					break;
					IL_029a:
					num = 8;
					break;
				}
			}
		}

		public bool CanStartBeforePresentation()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((BattleWorkerSession)(this)).BattleLeadTicks() > 0;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((startPhase == BattleStartPhase.Preparing) ? 0 : 1);
			}
		}

		private int BattleLeadTicks()
		{
			return BattleWorldView.PresentationLeadTicks((Scene)(((IBattleWorkerMode)(mode)).Scene), (((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(((BattlePlayerComponent)(player)).Context)).Clock)).Logic)).OriginalFixedDeltaRaw));
		}

		private unsafe bool SubmitOpeningCommand(BattleWorkerCommandKind kind)
		{
			IBattleThreadHost battleThreadHost = host;
			BattleWorkerCommand battleWorkerCommand = new BattleWorkerCommand(0, kind, 0, default, (byte)(0) != 0, sessionId, ((FP*)((nint)Unsafe.AsPointer(ref EngineTime.editorTimeScale)))->RawValue, (byte)(0) != 0);
			return ((IBattleThreadHost)(battleThreadHost)).TrySubmit(in *(BattleWorkerCommand*)((UIntPtr)(&battleWorkerCommand)));
		}

		public void ConfirmBattleStart()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattleWorkerSession)(this)).NotifyBattleStarted();
					return;
				case 2:
					if (!stopEntered)
					{
						num = 1;
						continue;
					}
					return;
				}
				startPhase = (BattleStartPhase)3;
				if (((BattleWorkerSession)(this)).Attached)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private void NotifyBattleStarted()
		{
			BattleWorldView.SetDelayTicks((BattleExecutionContext)(((BattlePlayerComponent)(player)).Context), (((BattleWorkerSession)(this)).BattleLeadTicks()));
			((IBattleWorkerMode)(mode)).OnBattleStarted((BattleWorkerSession)(this));
		}

		public unsafe void RequestControlStart()
		{
			((BattleControlStartRequest*)((nint)Unsafe.AsPointer(ref controlStart)))->Request();
		}

		public void PumpFrame(bool submitInput)
		{
						goto __obf_state_51_default;
			__obf_state_51_0:
				if (((IBattleThreadHost)(host)).State != (BattleThreadHostState)2)
				{
					return;
				}
				goto __obf_state_51_2;
			__obf_state_51_default:
				if (!((BattleWorkerSession)(this)).CollectResults())
				{
					return;
				}
				goto __obf_state_51_0;
			__obf_state_51_2:
				((IBattleWorkerMode)(mode)).Submit((BattleWorkerSession)(this), ((submitInput ? ((byte)1) : ((byte)0))) != 0);
				((BattleWorkerSession)(this)).CollectResults();
				return;


		}

		public bool CollectResults()
		{
						goto __obf_state_52_default;
			__obf_state_52_2:
				if (closed)
				{
					goto IL_007a;
				}
				goto __obf_state_52_1;
			__obf_state_52_0:
				if (!((BattleWorkerSession)(this)).StopEntered)
				{
					goto __obf_state_52_2;
				}
				goto IL_007a;
			__obf_state_52_default:
				if (sessionId != 0L)
				{
					goto __obf_state_52_0;
				}
				goto IL_007a;
			__obf_state_52_3:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_52_1:
				{
					((BattleWorkerSession)(this)).Drain();
					return ((BattleWorkerSession)(this)).AfterDrain();
				}
			IL_007a:
				goto __obf_state_52_3;


		}

		public void RunInlineWork()
		{
						goto __obf_state_53_default;
			__obf_state_53_2:
				((IBattleThreadHost)(host)).RunDueWork((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			__obf_state_53_default:
				if (host != null)
				{
					goto __obf_state_53_0;
				}
				return;
			__obf_state_53_0:
				if (((IBattleThreadHost)(host)).ExecutesOnCaller)
				{
					goto __obf_state_53_2;
				}
				return;


		}

		public unsafe void Drain()
		{
			int num = 0;
			BattleWorkerResult battleWorkerResult = default;
			BattleWorkerSession battleWorkerSession3 = default;
			object obj2 = default;
			BattleWorkerSession battleWorkerSession2 = default;
			Exception ex2 = default;
			BattleWorkerSession battleWorkerSession5 = default;
			object obj4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (host == null)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (!draining)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					draining = (byte)(1) != 0;
					try
					{
						num = 14;
						while (true)
						{
							BattleWorkerSession battleWorkerSession;
							object obj;
							BattleWorkerSession battleWorkerSession4;
							object obj3;
							switch (num)
							{
							case 20:
								if (((BattleWorkerResult*)((nint)(&battleWorkerResult)))->SessionId != sessionId)
								{
									num = 15;
									break;
								}
								goto IL_0237;
							case 18:
								num = ((((BattleWorkerResult*)((nint)(&battleWorkerResult)))->Kind != (BattleWorkerResultKind)(4)) ? 17 : 0);
								break;
							case 3:
								if (((BattleWorkerResult*)((nint)(&battleWorkerResult)))->Kind != (BattleWorkerResultKind)7)
								{
									num = 18;
									break;
								}
								goto IL_024f;
							case 11:
								((BattleWorkerSession)(this)).ConfirmBattleStart();
								goto IL_024f;
							case 0:
								((BattleWorkerSession)(this)).MarkFaulted((string)(((BattleWorkerResult*)((nint)(&battleWorkerResult)))->ErrorMessage));
								goto IL_0141;
							case 4:
								((IBattleWorkerMode)(mode)).OnResult((BattleWorkerSession)(this), in *(BattleWorkerResult*)((UIntPtr)(&battleWorkerResult)));
								goto IL_024f;
							case 17:
								num = ((((BattleWorkerResult*)((nint)(&battleWorkerResult)))->Kind != (BattleWorkerResultKind)8) ? 4 : 19);
								break;
							case 6:
								((BattleWorkerSession)(battleWorkerSession3)).MarkFaulted((string)(obj2));
								return;
							case 1:
								battleWorkerSession = battleWorkerSession2;
								obj = ex2.ToString();
								goto IL_0371;
							case 7:
								if (((BattleWorkerResult*)((nint)(&battleWorkerResult)))->SessionId != 0L)
								{
									num = 20;
									break;
								}
								goto IL_0237;
							case 10:
								if (!faulted)
								{
									num = 16;
									break;
								}
								goto IL_0141;
							case 5:
								battleWorkerSession4 = battleWorkerSession3;
								obj3 = ((IBattleThreadHost)(host)).State.ToString();
								goto IL_038f;
							case 2:
								if (sessionId != 0L)
								{
									num = 12;
									break;
								}
								return;
							case 21:
							{
								Exception ex = ((IBattleThreadHost)(host)).Fault;
								if (ex == null)
								{
									ex2 = ex;
									battleWorkerSession2 = this;
									num = 13;
								}
								else
								{
									ex2 = ex;
									battleWorkerSession2 = this;
									num = 1;
								}
								break;
							}
							case 16:
								if (((IBattleThreadHost)(host)).TryReadOutput(out *(BattleWorkerResult*)((UIntPtr)(&battleWorkerResult))))
								{
									num = 7;
									break;
								}
								goto IL_0141;
							case 15:
								((IBattleThreadHost)(host)).NoteDroppedStaleSession();
								goto IL_024f;
							case 9:
								battleWorkerSession4 = battleWorkerSession5;
								obj3 = obj4;
								if (obj3 == null)
								{
									obj2 = obj3;
									battleWorkerSession3 = battleWorkerSession4;
									num = 5;
									break;
								}
								goto IL_038f;
							case 12:
								if (((IBattleThreadHost)(host)).State != (BattleThreadHostState)2)
								{
									num = 21;
									break;
								}
								return;
							case 8:
								if (((BattleWorkerResult*)((nint)(&battleWorkerResult)))->Kind != (BattleWorkerResultKind)6)
								{
									num = 3;
									break;
								}
								goto IL_024f;
							case 19:
								if (startPhase == (BattleStartPhase)2)
								{
									num = 11;
									break;
								}
								goto IL_024f;
							default:
								if (sessionId != 0L)
								{
									num = 10;
									break;
								}
								goto IL_0141;
							case 13:
								{
									battleWorkerSession = battleWorkerSession2;
									obj = null;
									goto IL_0371;
								}
								IL_0141:
								num = 2;
								break;
								IL_038f:
								obj2 = obj3;
								battleWorkerSession3 = battleWorkerSession4;
								num = 6;
								break;
								IL_0237:
								num = 8;
								break;
								IL_024f:
								num = 14;
								break;
								IL_0371:
								obj4 = obj;
								battleWorkerSession5 = battleWorkerSession;
								num = 9;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							draining = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
					}
				}
			}
		}

		public unsafe bool Stop(bool clearLead = true, bool abortSnapshotWait = true)
		{
			int num = 29;
			object obj4 = default;
			object obj6 = default;
			long num6 = default;
			int num8 = default;
			BattleExecutionContext battleExecutionContext = default;
			bool flag = default;
			BattlePlayerComponent battlePlayerComponent2 = default;
			BattleWorldChannel battleWorldChannel2 = default;
			object obj8 = default;
			BattlePlayerComponent battlePlayerComponent = default;
			object obj = default;
			object obj2 = default;
			long num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				object obj3;
				object obj5;
				long num5;
				int num7;
				int num9;
				object obj7;
				switch (num)
				{
				case 13:
					startPhase = (BattleStartPhase)(1);
					goto IL_0156;
				case 21:
					Log.Error((string)(ZString.Concat((string)("Battle "), (string)(((IBattleWorkerMode)(mode)).Name), (string)(" worker cannot stop from the battle worker thread."))));
					return (byte)(0) != 0;
				case 22:
					if (((BattleWorkerSession)(this)).BattleStarted)
					{
						num = 16;
						break;
					}
					goto IL_030c;
				case 10:
					return (byte)(1) != 0;
				case 0:
					obj3 = obj4;
					obj5 = obj6;
					num5 = num6;
					num7 = num8;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_052c;
				case 30:
					if (((BattleThreadGuard)(((BattleExecutionContext)(battleExecutionContext)).ThreadGuard)).IsMainThread)
					{
						num = 27;
						break;
					}
					goto IL_0140;
				case 15:
					obj7 = null;
					goto IL_04db;
				case 16:
					if (((BattleWorkerSession)(this)).AcceptsInput)
					{
						num = 14;
						break;
					}
					goto IL_030c;
				case 27:
					((BattleThreadGuard)(((BattleExecutionContext)(battleExecutionContext)).ThreadGuard)).BindLogicThread();
					goto IL_0140;
				case 17:
					flag = startPhase == (BattleStartPhase)2;
					if (((IBattleThreadHost)(host)).State == (BattleThreadHostState)2)
					{
						num = 2;
						break;
					}
					goto IL_014b;
				case 23:
					num = (ThreadBoundary.IsHostWorkerThread() ? 21 : 12);
					break;
				case 9:
				{
					stopEntered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					BattlePlayerComponent battlePlayerComponent4 = player;
					if (battlePlayerComponent4 == null)
					{
						battlePlayerComponent2 = battlePlayerComponent4;
						num = 15;
					}
					else
					{
						battlePlayerComponent2 = battlePlayerComponent4;
						num = 24;
					}
					break;
				}
				case 12:
					num = (stopEntered ? 20 : 9);
					break;
				case 28:
					return (byte)(0) != 0;
				case 19:
					((BattleWorkerSession)(this)).ReleaseLead();
					goto IL_01f6;
				case 14:
					((BattleWorkerSession)(this)).NotifyBattleStarted();
					goto IL_030c;
				case 2:
					if (!((BattleWorkerSession)(this)).TryDetach())
					{
						num = 1;
						break;
					}
					goto IL_014b;
				case 7:
					((BattleWorldChannel)(battleWorldChannel2)).AbortSnapshotWait();
					goto case 5;
				case 6:
					battleExecutionContext = (BattleExecutionContext)obj8;
					if (abortSnapshotWait)
					{
						num = 26;
						break;
					}
					goto case 5;
				case 18:
				{
					string text = ((IBattleWorkerMode)(mode)).Name;
					long num10 = sessionId;
					BattleThreadHostState battleThreadHostState = ((IBattleThreadHost)(host)).State;
					BattlePlayerComponent battlePlayerComponent3 = player;
					if (battlePlayerComponent3 == null)
					{
						battlePlayerComponent = battlePlayerComponent3;
						num8 = (int)battleThreadHostState;
						num6 = num10;
						obj6 = text;
						obj4 = "[BattleWorkerDiag] {0} detached session={1} hostState={2} frame={3}";
						num = 0;
					}
					else
					{
						battlePlayerComponent = battlePlayerComponent3;
						num8 = (int)battleThreadHostState;
						num6 = num10;
						obj6 = text;
						obj4 = "[BattleWorkerDiag] {0} detached session={1} hostState={2} frame={3}";
						num = 31;
					}
					break;
				}
				case 24:
					obj7 = ((BattlePlayerComponent)(battlePlayerComponent2)).Context;
					goto IL_04db;
				case 31:
					obj3 = obj4;
					obj5 = obj6;
					num5 = num6;
					num7 = num8;
					num9 = ((BattlePlayerComponent)(battlePlayerComponent)).FrameIndex;
					goto IL_052c;
				default:
					if (sessionId == 0L)
					{
						if (clearLead)
						{
							num = 3;
							break;
						}
						goto IL_00ba;
					}
					num = 23;
					break;
				case 5:
					num = 17;
					break;
				case 11:
					((BattleExecutionContext)(battleExecutionContext)).SetWorkerThreadActive((((byte)(0))) != 0);
					goto IL_0091;
				case 25:
					Log.Info((string)(ZString.Format((string)(obj), (string)(obj2), (num2), (BattleThreadHostState)(num3), (num4))));
					sessionId = 0;
					if (startPhase == (BattleStartPhase)2)
					{
						num = 13;
						break;
					}
					goto IL_0156;
				case 26:
				{
					BattleWorldChannel battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(battleExecutionContext));
					if (battleWorldChannel == null)
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 5;
					}
					else
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 7;
					}
					break;
				}
				case 3:
					((BattleWorkerSession)(this)).ReleaseLead();
					goto IL_00ba;
				case 1:
					stopEntered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (flag)
					{
						num = 22;
						break;
					}
					goto IL_030c;
				case 8:
					leadHost = host as BattleThreadHost;
					leadContext = battleExecutionContext;
					if (clearLead)
					{
						num = 19;
						break;
					}
					goto IL_01f6;
				case 20:
					return (byte)(0) != 0;
				case 4:
					{
						((BattleControlStartRequest*)((nint)Unsafe.AsPointer(ref controlStart)))->TryTake();
						host = null;
						((BattleWorkerSession)(this)).Pump = (VGame.Battle.Function.BattleWorkerPump)(null);
						stopEntered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						((IBattleWorkerMode)(mode)).OnStopped((BattleWorkerSession)(this));
						return (byte)(1) != 0;
					}
					IL_0156:
					num = 4;
					break;
					IL_030c:
					num = 28;
					break;
					IL_00ba:
					num = 10;
					break;
					IL_014b:
					num = 8;
					break;
					IL_04db:
					obj8 = obj7;
					num = 6;
					break;
					IL_01f6:
					if (battleExecutionContext != null)
					{
						num = 11;
						break;
					}
					goto IL_0091;
					IL_0091:
					if (battleExecutionContext != null)
					{
						num = 30;
						break;
					}
					goto IL_0140;
					IL_0140:
					num = 18;
					break;
					IL_052c:
					num4 = num9;
					num3 = num7;
					num2 = num5;
					obj2 = obj5;
					obj = obj3;
					num = 25;
					break;
				}
			}
		}

		private bool TryDetach()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!ThreadBoundary.IsWorkerThread())
					{
						num = 4;
						break;
					}
					goto IL_00e8;
				case 1:
					Log.Error((string)(ZString.Concat((string)("Battle "), (string)(((IBattleWorkerMode)(mode)).Name), (string)(" worker stop timed out with frames still queued."))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!((IBattleThreadHost)(host)).DetachSession((sessionId), (5000))) ? 5 : 3);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					if (!((BattleWorkerSession)(this)).WaitDrained())
					{
						num = 1;
						break;
					}
					goto IL_00e8;
				case 5:
					{
						Log.Error((string)(ZString.Concat((string)("Battle "), (string)(((IBattleWorkerMode)(mode)).Name), (string)(" session did not detach within the timeout."))));
						return (byte)(0) != 0;
					}
					IL_00e8:
					num = 2;
					break;
				}
			}
		}

		public void ResetOpening()
		{
			startPhase = (BattleStartPhase)ExprUtility.Multiply((-1691519837), (0));
			lastOpeningPulse = ExprUtility.Multiply((-1691519837), (0));
		}

		public void ReleaseLead()
		{
			int num = 2;
			BattlePlayerComponent battlePlayerComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					if (((BattleThreadHost)(leadHost)).SessionState != BattleWorkerSessionState.Idle)
					{
						num = 8;
						break;
					}
					goto IL_0063;
				case 6:
				{
					BattlePlayerComponent battlePlayerComponent2 = ((IBattleWorkerMode)(mode)).Player;
					if (battlePlayerComponent2 == null)
					{
						battlePlayerComponent = battlePlayerComponent2;
						num = 1;
					}
					else
					{
						battlePlayerComponent = battlePlayerComponent2;
						num = 0;
					}
					break;
				}
				default:
					obj = leadContext;
					if (obj == null)
					{
						obj2 = obj;
						num = 6;
						break;
					}
					goto IL_0130;
				case 0:
					obj = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					goto IL_0130;
				case 8:
					if (((BattleThreadHost)(leadHost)).SessionState == (BattleWorkerSessionState)(4))
					{
						goto IL_0063;
					}
					goto IL_00c9;
				case 7:
					BattleWorldView.SetDelayTicks((BattleExecutionContext)(obj2), (0));
					if (leadHost != null)
					{
						num = 3;
						break;
					}
					goto IL_00c9;
				case 1:
					obj = null;
					goto IL_0130;
				case 5:
					((BattleThreadHost)(leadHost)).BindPresentationLead((IBattlePresentationLead)(null));
					goto IL_00c9;
				case 4:
					{
						leadHost = null;
						leadContext = null;
						return;
					}
					IL_00c9:
					num = 4;
					break;
					IL_0063:
					num = 5;
					break;
					IL_0130:
					obj2 = obj;
					num = 7;
					break;
				}
			}
		}

		private IBattleThreadHost AcquireHost(BattlePlayerComponent target)
		{
			int num = 5;
			IBattleThreadHost battleThreadHost = default;
			BattleWorkerServiceComponent battleWorkerServiceComponent = default;
			int num2 = default;
			object obj3 = default;
			bool workerThreadRequested = default;
			Scene scene2 = default;
			string text = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				bool flag;
				switch (num)
				{
				case 0:
					battleThreadHost = ((BattleWorkerServiceComponent)(battleWorkerServiceComponent)).Host;
					if (((IBattleThreadHost)(battleThreadHost)).SessionState != BattleWorkerSessionState.Idle)
					{
						num = 9;
						continue;
					}
					return battleThreadHost;
				case 1:
					if (num2 == 0)
					{
						goto IL_01a2;
					}
					num = 0;
					continue;
				case 6:
					battleWorkerServiceComponent = (BattleWorkerServiceComponent)obj3;
					if (battleWorkerServiceComponent != null)
					{
						num = ((!workerThreadRequested) ? 4 : 8);
						continue;
					}
					goto IL_01a2;
				case 10:
					obj = ((Entity)(scene2)).GetOrAddComponent<BattleWorkerServiceComponent>();
					goto IL_01d8;
				case 2:
				{
					text = (string)obj2;
					Scene scene = ((Entity)(target)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 7;
					}
					else
					{
						scene2 = scene;
						num = 10;
					}
					continue;
				}
				default:
					workerThreadRequested = ((BattlePlayerComponent)(target)).Protocol.Settings.WorkerThreadRequested;
					obj2 = (workerThreadRequested ? "shared worker" : "inline host");
					num = 2;
					continue;
				case 8:
					flag = ((BattleWorkerServiceComponent)(battleWorkerServiceComponent)).EnsureRunning();
					break;
				case 9:
					Log.Error((string)(ZString.Format((string)("[BattleWorkerDiag] {0} {1} is busy hostSession={2} frame={3}"), (string)(((IBattleWorkerMode)(mode)).Name), (string)(text), (BattleWorkerSessionState)((int)((IBattleThreadHost)(battleThreadHost)).SessionState), (((BattlePlayerComponent)(target)).FrameIndex))));
					return null;
				case 3:
					Log.Error((string)(ZString.Format((string)("Battle {0} is unavailable for {1}"), (string)(text), (string)(((IBattleWorkerMode)(mode)).Name))));
					return null;
				case 7:
					obj = null;
					goto IL_01d8;
				case 4:
					{
						flag = ((BattleWorkerServiceComponent)(battleWorkerServiceComponent)).EnsureInline();
						break;
					}
					IL_01d8:
					obj3 = obj;
					num = 6;
					continue;
					IL_01a2:
					num = 3;
					continue;
				}
				num2 = (flag ? 1 : 0);
				num = 1;
			}
		}

		private unsafe bool Attach(BattlePlayerComponent target, IBattleThreadHost acquired)
		{
			int num = 5;
			BattleExecutionContext battleExecutionContext = default;
			WorldComponent worldComponent2 = default;
			long num4 = default;
			long num8 = default;
			Scene scene2 = default;
			object obj43 = default;
			object obj42 = default;
			object obj41 = default;
			object obj40 = default;
			object obj39 = default;
			Exception ex2 = default;
			object obj28 = default;
			object obj29 = default;
			object obj30 = default;
			object obj31 = default;
			object obj32 = default;
			object obj33 = default;
			object obj34 = default;
			object obj18 = default;
			object obj16 = default;
			object obj14 = default;
			object obj12 = default;
			object obj10 = default;
			object obj4 = default;
			object obj6 = default;
			object obj8 = default;
			long num6 = default;
			object obj27 = default;
			object obj25 = default;
			BattleThreadHost battleThreadHost = default;
			BattleThreadEligibilityReport battleThreadEligibilityReport = default;
			object obj23 = default;
			object obj22 = default;
			object obj21 = default;
			object obj20 = default;
			BattleThreadHostSnapshot battleThreadHostSnapshot = default;
			BattleWorldChannel battleWorldChannel = default;
			object obj = default;
			object obj2 = default;
			long num2 = default;
			int num3 = default;
			while (true)
			{
				object obj44;
				object obj45;
				object obj46;
				object obj47;
				object obj48;
				object obj49;
				object obj9;
				object obj11;
				object obj13;
				object obj15;
				object obj17;
				object obj19;
				object obj3;
				object obj5;
				object obj7;
				string text;
				object obj24;
				object obj26;
				long num5;
				int num7;
				switch (num)
				{
				default:
					((IBattleWorkerMode)(mode)).PrepareAttach((IBattleThreadHost)(acquired));
					battleExecutionContext = ((BattlePlayerComponent)(target)).Context;
					num = ((battleExecutionContext == null) ? 22 : 2);
					break;
				case 26:
					((WorldComponent)(worldComponent2)).UnregisterMainThreadFixedUpdateTick();
					goto case 3;
				case 18:
					BattleWorldView.SetDelayTicks((BattleExecutionContext)(battleExecutionContext), (0));
					num = ((!((IBattleThreadHost)(acquired)).AttachSession((IBattleWorkerKernel)(new BattleLogicRunnerWorkerKernel(target, ((IBattleWorkerMode)(mode)).FrameMode)), (num4), out *(long*)((UIntPtr)(&num8)), (-1))) ? 8 : 20);
					break;
				case 17:
				{
					WorldComponent worldComponent = ((Entity)(scene2)).GetComponent<WorldComponent>();
					if (worldComponent == null)
					{
						worldComponent2 = worldComponent;
						num = 3;
					}
					else
					{
						worldComponent2 = worldComponent;
						num = 26;
					}
					break;
				}
				case 10:
					obj44 = obj43;
					obj45 = obj42;
					obj46 = obj41;
					obj47 = obj40;
					obj48 = obj39;
					obj49 = ex2.ToString();
					goto IL_0579;
				case 21:
					obj44 = obj43;
					obj45 = obj42;
					obj46 = obj41;
					obj47 = obj40;
					obj48 = obj39;
					obj49 = null;
					goto IL_0579;
				case 22:
					return (byte)(0) != 0;
				case 14:
					obj9 = obj28;
					obj11 = obj29;
					obj13 = obj30;
					obj15 = obj31;
					obj17 = obj32;
					obj19 = obj33;
					if (obj19 == null)
					{
						obj34 = obj19;
						obj18 = obj17;
						obj16 = obj15;
						obj14 = obj13;
						obj12 = obj11;
						obj10 = obj9;
						num = 6;
						break;
					}
					goto IL_05a9;
				case 1:
					obj3 = obj4;
					obj5 = obj6;
					obj7 = obj8;
					text = "1";
					goto IL_0535;
				case 9:
				{
					((IBattleWorkerMode)(mode)).OnAttached((BattleWorkerSession)(this));
					string text3 = ((IBattleWorkerMode)(mode)).Name;
					long num9 = num8;
					if (!((IBattleThreadHost)(acquired)).ExecutesOnCaller)
					{
						num6 = num9;
						obj27 = text3;
						obj25 = "[BattleWorkerDiag] {0} attached session={1} inline={2} threadId={3} frame={4}";
						num = 0;
					}
					else
					{
						num6 = num9;
						obj27 = text3;
						obj25 = "[BattleWorkerDiag] {0} attached session={1} inline={2} threadId={3} frame={4}";
						num = 19;
					}
					break;
				}
				case 12:
					Log.Error((string)(ZString.Concat((string)(obj10), (string)(obj12), (string)(obj14), (string)(obj16), (string)(obj18), (string)(obj34))));
					if (battleThreadHost != null)
					{
						num = 23;
						break;
					}
					goto IL_0166;
				case 25:
					battleThreadEligibilityReport = BattleThreadEligibility.Evaluate((BattleExecutionContext)(battleExecutionContext));
					if (!((BattleThreadEligibilityReport*)((nint)(&battleThreadEligibilityReport)))->Eligible)
					{
						num = 16;
						break;
					}
					goto IL_04e4;
				case 3:
				case 13:
					num = 9;
					break;
				case 19:
					obj24 = obj25;
					obj26 = obj27;
					num5 = num6;
					num7 = 1;
					goto IL_061d;
				case 27:
					BattleWorldView.SetDelayTicks((BattleExecutionContext)(battleExecutionContext), (0));
					((BattleExecutionContext)(battleExecutionContext)).SetWorkerThreadActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return (byte)(0) != 0;
				case 16:
					Log.Error((string)(ZString.Concat((string)("Battle "), (string)(((IBattleWorkerMode)(mode)).Name), (string)(" worker blocked: "), (string)(((BattleThreadEligibilityReport*)((nint)(&battleThreadEligibilityReport)))->Detail))));
					return (byte)(0) != 0;
				case 8:
				{
					string text2 = ((IBattleWorkerMode)(mode)).Name;
					if (!((IBattleThreadHost)(acquired)).ExecutesOnCaller)
					{
						obj8 = " session failed to attach. inline=";
						obj6 = text2;
						obj4 = "Battle ";
						num = 7;
					}
					else
					{
						obj8 = " session failed to attach. inline=";
						obj6 = text2;
						obj4 = "Battle ";
						num = 1;
					}
					break;
				}
				case 15:
				{
					object obj35 = obj23;
					object obj36 = obj22;
					object obj37 = obj21;
					object obj38 = obj20;
					Exception ex = ((IBattleThreadHost)(acquired)).SessionFault;
					if (ex == null)
					{
						ex2 = ex;
						obj39 = " fault=";
						obj40 = obj38;
						obj41 = obj37;
						obj42 = obj36;
						obj43 = obj35;
						num = 21;
					}
					else
					{
						ex2 = ex;
						obj39 = " fault=";
						obj40 = obj38;
						obj41 = obj37;
						obj42 = obj36;
						obj43 = obj35;
						num = 10;
					}
					break;
				}
				case 2:
					if (!((IBattleThreadHost)(acquired)).ExecutesOnCaller)
					{
						num = 25;
						break;
					}
					goto IL_04e4;
				case 20:
				{
					host = acquired;
					player = target;
					sessionId = num8;
					lastOpeningPulse = ((BattleClock)(((BattleExecutionContext)(battleExecutionContext)).Clock)).MainFixedPulseIndex;
					faulted = (byte)(0) != 0;
					((BattleWorkerSession)(this)).Pump = (VGame.Battle.Function.BattleWorkerPump)(null);
					leadHost = null;
					leadContext = null;
					battleThreadHostSnapshot = ((IBattleThreadHost)(acquired)).CaptureStatus();
					submitGapAtAttach = ExprUtility.Subtract((((BattleThreadHostSnapshot*)((nint)(&battleThreadHostSnapshot)))->Submitted), (((BattleThreadHostSnapshot*)((nint)(&battleThreadHostSnapshot)))->Processed));
					Scene scene = ((IBattleWorkerMode)(mode)).Scene;
					if (scene == null)
					{
						scene2 = scene;
						num = 13;
					}
					else
					{
						scene2 = scene;
						num = 17;
					}
					break;
				}
				case 4:
					((BattleThreadHost)(battleThreadHost)).BindPresentationLead((IBattlePresentationLead)(battleWorldChannel));
					goto IL_04f0;
				case 0:
					obj24 = obj25;
					obj26 = obj27;
					num5 = num6;
					num7 = 0;
					goto IL_061d;
				case 24:
					num4 = ((IBattleWorkerMode)(mode)).TickInterval((BattlePlayerComponent)(target));
					battleThreadHost = acquired as BattleThreadHost;
					((BattleExecutionContext)(battleExecutionContext)).EnsureRunning();
					battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(battleExecutionContext));
					((BattleWorldChannel)(battleWorldChannel)).PrepareForWorkerAttach();
					((BattleExecutionContext)(battleExecutionContext)).SetWorkerThreadActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (battleThreadHost != null)
					{
						num = 4;
						break;
					}
					goto IL_04f0;
				case 6:
					obj9 = obj10;
					obj11 = obj12;
					obj13 = obj14;
					obj15 = obj16;
					obj17 = obj18;
					obj19 = "none";
					goto IL_05a9;
				case 23:
					((BattleThreadHost)(battleThreadHost)).BindPresentationLead((IBattlePresentationLead)(null));
					goto IL_0166;
				case 7:
					obj3 = obj4;
					obj5 = obj6;
					obj7 = obj8;
					text = "0";
					goto IL_0535;
				case 11:
					{
						Log.Info((string)(ZString.Format((string)(obj), (string)(obj2), (num2), (num3), (((BattleThreadHostSnapshot*)((nint)(&battleThreadHostSnapshot)))->WorkerThreadId), (((BattlePlayerComponent)(target)).FrameIndex))));
						return (byte)(1) != 0;
					}
					IL_0535:
					obj20 = text;
					obj21 = obj7;
					obj22 = obj5;
					obj23 = obj3;
					num = 15;
					break;
					IL_04f0:
					num = 18;
					break;
					IL_05a9:
					obj34 = obj19;
					obj18 = obj17;
					obj16 = obj15;
					obj14 = obj13;
					obj12 = obj11;
					obj10 = obj9;
					num = 12;
					break;
					IL_0579:
					obj33 = obj49;
					obj32 = obj48;
					obj31 = obj47;
					obj30 = obj46;
					obj29 = obj45;
					obj28 = obj44;
					num = 14;
					break;
					IL_061d:
					num3 = num7;
					num2 = num5;
					obj2 = obj26;
					obj = obj24;
					num = 11;
					break;
					IL_04e4:
					num = 24;
					break;
					IL_0166:
					num = 27;
					break;
				}
			}
		}

		private unsafe bool AfterDrain()
		{
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((BattleWorkerSession)(this)).SessionEnded)
					{
						num = 2;
						break;
					}
					goto IL_022e;
				case 7:
					num = ((!faulted) ? 13 : 5);
					break;
				default:
					num = ((sessionId != 0L) ? 0 : 9);
					break;
				case 2:
					if (((IBattleThreadHost)(host)).SessionFault != null)
					{
						num = 11;
						break;
					}
					goto IL_022e;
				case 12:
					BattleSessionHost.DispatchControlStart((Scene)(((Entity)(player)).DomainScene()));
					goto IL_00e5;
				case 5:
					((BattleWorkerSession)(this)).ReportFailure(((((((BattleWorkerSession)(this)).BattleStarted ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					return (byte)(0) != 0;
				case 1:
					((IBattleWorkerMode)(mode)).OnSessionEnded((BattleWorkerSession)(this));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					if (((BattleControlStartRequest*)((nint)Unsafe.AsPointer(ref controlStart)))->TryTake())
					{
						num = 12;
						break;
					}
					goto IL_00e5;
				case 13:
					((IBattleWorkerMode)(mode)).OnDrained((BattleWorkerSession)(this));
					num = ((sessionId == 0L) ? 6 : 10);
					break;
				case 9:
					return (byte)(0) != 0;
				case 4:
					if (((BattleWorkerSession)(this)).AcceptsInput)
					{
						num = 3;
						break;
					}
					goto IL_00e5;
				case 6:
					return (byte)(0) != 0;
				case 10:
					num = ((!((BattleWorkerSession)(this)).SessionEnded) ? 4 : 1);
					break;
				case 11:
					((BattleWorkerSession)(this)).MarkFaulted((string)(((IBattleThreadHost)(host)).SessionFault.ToString()));
					goto IL_022e;
				case 14:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00e5:
					num = 14;
					break;
					IL_022e:
					num = 7;
					break;
				}
			}
		}

		private void MarkFaulted(string message)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (faulted)
					{
						return;
					}
					break;
				case 0:
					faulted = (byte)(1) != 0;
					Log.Error((string)(ZString.Concat((string)("Battle "), (string)(((IBattleWorkerMode)(mode)).Name), (string)(" worker faulted: "), (string)(message))));
					return;
				}
				num = 0;
			}
		}

		private unsafe void ReportFailure(bool duringStartup)
		{
			int num = 5;
			BattlePlayerComponent battlePlayerComponent2 = default;
			while (true)
			{
				BattlePlayerComponent battlePlayerComponent;
				switch (num)
				{
				case 2:
					FrameSyncDebug.EndRecording((battlePlayerComponent2));
					goto IL_0100;
				case 4:
					battlePlayerComponent = player;
					if (battlePlayerComponent == null)
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 6;
						break;
					}
					goto IL_0117;
				case 0:
					if (!((BattleWorkerSession)(this)).Attached)
					{
						num = 4;
						break;
					}
					goto IL_0100;
				default:
					closed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((BattleControlStartRequest*)((nint)Unsafe.AsPointer(ref controlStart)))->Close();
					if (((BattleWorkerSession)(this)).Attached)
					{
						num = 3;
						break;
					}
					goto IL_00ea;
				case 3:
					((BattleWorkerSession)(this)).Stop((((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_00ea;
				case 6:
					battlePlayerComponent = ((IBattleWorkerMode)(mode)).Player;
					goto IL_0117;
				case 1:
					{
						((IBattleWorkerMode)(mode)).OnFailure(((duringStartup ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0117:
					battlePlayerComponent2 = battlePlayerComponent;
					num = 2;
					break;
					IL_00ea:
					num = 0;
					break;
					IL_0100:
					num = 1;
					break;
				}
			}
		}

		private bool WaitDrained()
		{
			int num = 1;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((BattleWorkerSession)(this)).IsDrained())
					{
						goto IL_0099;
					}
					num = 0;
					break;
				case 0:
					num = ((Stopwatch.GetTimestamp() < num2) ? 5 : 4);
					break;
				case 6:
					((BattleWorkerSession)(this)).RunInlineWork();
					((BattleWorkerSession)(this)).Drain();
					if (((IBattleThreadHost)(host)).State != (BattleThreadHostState)5)
					{
						num = 2;
						break;
					}
					goto IL_0099;
				case 3:
					return (byte)(1) != 0;
				default:
					num2 = Stopwatch.GetTimestamp() + 5000 * Stopwatch.Frequency / (1000);
					goto IL_00ed;
				case 4:
					((BattleWorkerSession)(this)).Drain();
					return ((BattleWorkerSession)(this)).IsDrained();
				case 5:
					{
						Thread.Sleep(1);
						goto IL_00ed;
					}
					IL_00ed:
					num = 6;
					break;
					IL_0099:
					num = 3;
					break;
				}
			}
		}

		private unsafe bool IsDrained()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((IBattleThreadHost)(host)).QueuedInputCount > 0) ? 4 : 2);
					break;
				default:
					num = ((((IBattleThreadHost)(host)).SessionState != (BattleWorkerSessionState)2) ? 1 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
				{
					BattleThreadHostSnapshot battleThreadHostSnapshot = ((IBattleThreadHost)(host)).CaptureStatus();
					return ((((BattleThreadHostSnapshot*)((nint)(&battleThreadHostSnapshot)))->Submitted - ((BattleThreadHostSnapshot*)((nint)(&battleThreadHostSnapshot)))->Processed > submitGapAtAttach) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				}
				}
			}
		}
	}
}
