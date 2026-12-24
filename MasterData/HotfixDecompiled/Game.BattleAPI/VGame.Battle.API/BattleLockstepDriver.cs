namespace VGame.Battle.API
{
	public static class BattleLockstepDriver
	{
		private sealed class Session : IBattleFrameObserver
		{
			private readonly Scene scene;

			private readonly IBattleLockstepLink link;

			private readonly PvpWorkerState requests;

			private readonly BattleStateComponent battleState;

			private readonly Action<int, int[], int> onLoadProgress;

			private readonly Action<int, int[], int> onOpEnd;

			private readonly Action<int, int[], int> onControlStart;

			private readonly Action<int, int[], int> onRoundBegin;

			private readonly Action<int, int[], int> onRoundEnd;

			private readonly Action<int, int[], int> onBattleEnd;

			private const int MaxPlanSteps = 8;

			private short clientBuffered;

			private bool battleEndRequested;

			private readonly PvpSyncHashSchedule hashSchedule = new PvpSyncHashSchedule();

			private long planStamp;

			private long planCarry;

			internal IBattleLockstepLink Link => link;

			public Session(Scene scene, IBattleLockstepLink link, PvpWorkerState requests)
			{
				this.scene = scene;
				this.link = link;
				this.requests = requests;
				BattlePlayerComponent battlePlayerComponent = BattleLockstepDriver.Player((Scene)(scene));
				((BattlePlayerComponent)(battlePlayerComponent)).EnsureLockstepAdapter();
				battleState = ((BattlePlayerComponent)(battlePlayerComponent)).BattleStateComp;
				onLoadProgress = OnSyncLoadProgress;
				onOpEnd = OnOpEnd;
				onControlStart = OnSyncControlStart;
				onRoundBegin = OnSyncRoundBegin2;
				onRoundEnd = OnSyncRoundEnd;
				onBattleEnd = OnSyncBattleEnd;
				((BattlePlayerComponent)(battlePlayerComponent)).RegisterServerCommandCallback((ExprUtility.Multiply((2061766779), (-1541126557))), (Action<int, int[], int>)(onLoadProgress));
				((BattlePlayerComponent)(battlePlayerComponent)).RegisterServerCommandCallback((406), (Action<int, int[], int>)(onOpEnd));
				((BattlePlayerComponent)(battlePlayerComponent)).RegisterServerCommandCallback((407), (Action<int, int[], int>)(onControlStart));
				((BattlePlayerComponent)(battlePlayerComponent)).RegisterServerCommandCallback((402), (Action<int, int[], int>)(onRoundBegin));
				((BattlePlayerComponent)(battlePlayerComponent)).RegisterServerCommandCallback((403), (Action<int, int[], int>)(onRoundEnd));
				((BattlePlayerComponent)(battlePlayerComponent)).RegisterServerCommandCallback((404), (Action<int, int[], int>)(onBattleEnd));
				((BattlePlayerComponent)(battlePlayerComponent)).SetEnableRecordFrames((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			}

			public unsafe int PlanTicks(int nextFrame, int leadRoom)
			{
				int num = 15;
				int num3 = default;
				int num6 = default;
				int num8 = default;
				int num5 = default;
				int num9 = default;
				BattlePlayerComponent battlePlayerComponent = default;
				int num11 = default;
				int num10 = default;
				bool flag = default;
				while (true)
				{
					int num2;
					int num4;
					switch (num)
					{
					case 11:
						num2 = num3;
						num4 = 1;
						goto IL_0285;
					case 8:
						num = (((IBattleLockstepLink)(link)).StopRecv ? 7 : 2);
						break;
					case 14:
						num6 = 0;
						num8 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_01b8;
					case 10:
						num2 = num3;
						num4 = num5;
						goto IL_0285;
					case 12:
						return 0;
					case 0:
						if (num8 < num9)
						{
							num = 9;
							break;
						}
						goto IL_0243;
					case 1:
						return 0;
					case 17:
						if (((BattlePlayerComponent)(battlePlayerComponent)).RoundBegin)
						{
							num = 14;
							break;
						}
						goto IL_00bf;
					default:
						battlePlayerComponent = BattleLockstepDriver.Player((Scene)(scene));
						num = ((battlePlayerComponent == null) ? 1 : 3);
						break;
					case 16:
						num6 = ExprUtility.Add((num11), (num10));
						num8 += 1;
						goto IL_01b8;
					case 9:
						if (num6 < leadRoom)
						{
							num = 4;
							break;
						}
						goto IL_0243;
					case 6:
						if (num9 > 0)
						{
							num = 8;
							break;
						}
						goto IL_01f7;
					case 7:
						return ((BattleLockstepDriver.Session)(this)).PlanStopRecv((BattlePlayerComponent)(battlePlayerComponent), (nextFrame), (leadRoom), (num9));
					case 13:
						return 0;
					case 5:
						if (num6 <= leadRoom)
						{
							return num6;
						}
						return leadRoom;
					case 3:
						num9 = ((BattleLockstepDriver.Session)(this)).TakePlanSteps((BattlePlayerComponent)(battlePlayerComponent));
						if (leadRoom > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 6;
							break;
						}
						goto IL_01f7;
					case 4:
					{
						num5 = ((BattleLockstepDriver.Session)(this)).PlanBuffered((BattlePlayerComponent)(battlePlayerComponent), (nextFrame + num6), out *(bool*)((UIntPtr)(&flag)));
						int num7 = num6;
						if (!flag)
						{
							num3 = num7;
							num = 10;
						}
						else
						{
							num3 = num7;
							num = 11;
						}
						break;
					}
					case 2:
						{
							if (((IBattleLockstepLink)(link)).Running)
							{
								num = 17;
								break;
							}
							goto IL_00bf;
						}
						IL_0285:
						num10 = num4;
						num11 = num2;
						num = 16;
						break;
						IL_0243:
						num = 5;
						break;
						IL_01f7:
						num = 12;
						break;
						IL_01b8:
						num = 0;
						break;
						IL_00bf:
						num = 13;
						break;
					}
				}
			}

			private int TakePlanSteps(BattlePlayerComponent player)
			{
				int num = 3;
				long num4 = default;
				long num6 = default;
				long num2 = default;
				long num5 = default;
				long num3 = default;
				while (true)
				{
					long num7;
					switch (num)
					{
					case 1:
						num4 = BattleWorldView.LogicFrameInterval((num6));
						num2 = num5 - planStamp + planCarry;
						planStamp = num5;
						num = ((num2 <= 0) ? 4 : 6);
						break;
					default:
						num5 = Stopwatch.GetTimestamp();
						num = ((planStamp != 0L) ? 0 : 7);
						break;
					case 7:
						planStamp = num5;
						planCarry = 0;
						return 1;
					case 4:
						planCarry = ExprUtility.Multiply((-1691519837), (0));
						return 0;
					case 8:
						num7 = ((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(((BattlePlayerComponent)(player)).Context)).Clock)).Logic)).OriginalFixedDeltaRaw;
						goto IL_01b5;
					case 5:
						num7 = 0;
						goto IL_01b5;
					case 0:
						num = ((((BattlePlayerComponent)(player)).Context != null) ? 8 : 5);
						break;
					case 9:
						planCarry = ExprUtility.Multiply((-1691519837), (0));
						return 8;
					case 6:
						num3 = num2 / num4;
						num = ((num3 < 8) ? 2 : 9);
						break;
					case 2:
						{
							planCarry = ExprUtility.Subtract((num2), (num3 * num4));
							return (int)num3;
						}
						IL_01b5:
						num6 = num7;
						num = 1;
						break;
					}
				}
			}

			private int PlanBuffered(BattlePlayerComponent player, int nextFrame, out bool blank)
			{
				int num = 2;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						blank = (byte)(0) != 0;
						num2 = ((PVPFrameBuffer)(((BattlePlayerComponent)(player)).FrameBuffer)).GetFrameCountOnEnterframe((nextFrame));
						num = ((num2 != 0) ? 6 : 3);
						break;
					case 0:
						clientBuffered = (short)ExprUtility.Add((clientBuffered), (ExprUtility.Xor((-2097817526), (-2097817525))));
						return ExprUtility.Multiply((-1691519837), (0));
					case 3:
						num = ((!((IBattleLockstepLink)(link)).BlankFrameTick) ? 0 : 1);
						break;
					case 5:
						((IBattleLockstepLink)(link)).SendBufferingReport((clientBuffered), (((BattlePlayerComponent)(player)).FrameIndex));
						goto IL_002a;
					case 6:
						if (clientBuffered >= 3)
						{
							num = 5;
							break;
						}
						goto IL_002a;
					case 1:
						blank = (byte)(1) != 0;
						return ExprUtility.Multiply((-1691519837), (0));
					case 4:
						{
							clientBuffered = (short)ExprUtility.Multiply((-1691519837), (0));
							return num2;
						}
						IL_002a:
						num = 4;
						break;
					}
				}
			}

			public void NoteHashFrame(int frame)
			{
				((PvpSyncHashSchedule)(hashSchedule)).Note((frame));
			}

			public void SendHashFromWorker(int frame, int low, int high)
			{
				((PvpSyncHashSchedule)(hashSchedule)).Note((frame));
				((IBattleLockstepLink)(link)).SendSyncHash((frame), (low), (high));
			}

			public void FlushDeferred()
			{
								goto __obf_state_116_default;
				__obf_state_116_0:
					((BattleLockstepDriver.Session)(this)).RequestBattleEndOnce();
					goto IL_001e;
				__obf_state_116_1:
					((BattleLockstepDriver.Session)(this)).FinishFromMain();
					return;
				__obf_state_116_3:
					if (((PvpWorkerState)(requests)).TakeCloseRequest())
					{
						goto __obf_state_116_1;
					}
					return;
				__obf_state_116_default:
					{
						if (((PvpWorkerState)(requests)).TakeRoundEndRequest())
						{
							goto __obf_state_116_0;
						}
						goto IL_001e;
					}
				IL_001e:
					goto __obf_state_116_3;


			}

			public unsafe bool Exec()
			{
				int num = 1;
				BattlePlayerComponent battlePlayerComponent = default;
				int num2 = default;
				bool flag = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (((IBattleLockstepLink)(link)).Running)
						{
							num = 0;
							break;
						}
						goto IL_013d;
					default:
						battlePlayerComponent = BattleLockstepDriver.Player((Scene)(scene));
						num = ((!((IBattleLockstepLink)(link)).StopRecv) ? 4 : 3);
						break;
					case 3:
						return BattleFrameDriver.RunAfterStopRecv((BattlePlayerComponent)(battlePlayerComponent), ((((IBattleLockstepLink)(link)).RoundEnd ? ((byte)1) : ((byte)0))) != 0, (BattleFrameMode)(2), (IBattleFrameObserver)(this)) > 0;
					case 2:
						BattleFrameDriver.StepBlank((BattlePlayerComponent)(battlePlayerComponent), (BattleFrameMode)(2), (IBattleFrameObserver)(this));
						return (byte)(1) != 0;
					case 6:
						num2 = ((BattleLockstepDriver.Session)(this)).PlanBuffered((BattlePlayerComponent)(battlePlayerComponent), (((BattlePlayerComponent)(battlePlayerComponent)).FrameIndex), out *(bool*)((UIntPtr)(&flag)));
						num = (flag ? 2 : 5);
						break;
					case 0:
						if (((BattlePlayerComponent)(battlePlayerComponent)).RoundBegin)
						{
							num = 6;
							break;
						}
						goto IL_013d;
					case 7:
						return (byte)(0) != 0;
					case 5:
						{
							BattleFrameDriver.Run((BattlePlayerComponent)(battlePlayerComponent), (IBattleFrameSource)(((BattlePlayerComponent)(battlePlayerComponent)).FrameBuffer), (num2), (BattleFrameMode)(2), (IBattleFrameObserver)(this));
							return (byte)(1) != 0;
						}
						IL_013d:
						num = 7;
						break;
					}
				}
			}

			public unsafe void ApplyOpEnd(int playerId)
			{
				int num = 1;
				HashSet<int> hashSet = default;
				BattlePlayerComponent battlePlayerComponent = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						num = (((BattleStateComponent)(battleState)).IsFrameSyncClientRole((playerId)) ? 0 : 2);
						break;
					case 0:
						hashSet = ((BattlePlayerComponent)(battlePlayerComponent)).PlayerSet;
						((HashSet<int>)(hashSet)).Add((playerId));
						if (!((BattleStateComponent)(battleState)).IsFrameSyncBarrierComplete((HashSet<int>)(hashSet)))
						{
							return;
						}
						num = 3;
						break;
					default:
						Log.Info((string)("[PVP]LockStepComponent.OnOpEnd R_FSP PVP_OPEND"));
						battlePlayerComponent = BattleLockstepDriver.Player((Scene)(this.scene));
						if (!((BattlePlayerComponent)(battlePlayerComponent)).OpEnd)
						{
							num = 4;
							break;
						}
						return;
					case 2:
						Log.Info((string)(ZString.Format((string)("[PVP]Ignore OP_END from non-client role:{0}"), (playerId))));
						return;
					case 3:
					{
						((HashSet<int>)(hashSet)).Clear();
						((BattlePlayerComponent)(battlePlayerComponent)).OpEnd = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene = BattleLockstepDriver.ComponentCurrentScene((Scene)(this.scene));
						Evt_BattleOpRunStart evt_BattleOpRunStart = default;
						evt_BattleOpRunStart = evt_BattleOpRunStart;
						((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_BattleOpRunStart*)((UIntPtr)(&evt_BattleOpRunStart)));
						return;
					}
					}
				}
			}

			public unsafe void OnStepped(BattlePlayerComponent player)
			{
				int num = 0;
				int num2 = default;
				ulong num3 = default;
				bool flag = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						((IBattleLockstepLink)(link)).SendSyncHash((num2), ((int)num3), ((int)ExprUtility.ShiftRightUn(((long)num3), (32))));
						return;
					}
					num2 = ((BattlePlayerComponent)(player)).FrameIndex;
					if (((PvpSyncHashSchedule)(hashSchedule)).TryCollect((BattlePlayerComponent)(player), ((((IBattleLockstepLink)(link)).IsOver ? ((byte)1) : ((byte)0))) != 0, out *(bool*)((UIntPtr)(&flag)), out *(ulong*)((UIntPtr)(&num3))) & flag)
					{
						num = 1;
						continue;
					}
					return;
				}
			}

			private int PlanStopRecv(BattlePlayerComponent player, int nextFrame, int leadRoom, int steps)
			{
				int num = 0;
				int num6 = default;
				int num7 = default;
				int num2 = default;
				int num4 = default;
				int num9 = default;
				int num11 = default;
				int num12 = default;
				while (true)
				{
					int num3;
					int num5;
					int num10;
					switch (num)
					{
					case 5:
					{
						num6 = num7;
						int num8 = num2;
						if (num6 != 0)
						{
							num4 = num8;
							num = 6;
						}
						else
						{
							num4 = num8;
							num = 2;
						}
						break;
					}
					default:
						num2 = 0;
						num9 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0127;
					case 10:
						if (num2 < leadRoom)
						{
							num = 1;
							break;
						}
						goto IL_011c;
					case 2:
						num3 = num4;
						num5 = 1;
						goto IL_0172;
					case 4:
						if (num9 < steps)
						{
							num = 10;
							break;
						}
						goto IL_011c;
					case 7:
						num2 = num11 + num12;
						num9 = ExprUtility.Add((num9), (1));
						goto IL_0127;
					case 9:
						num10 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_014b;
					case 3:
						num10 = ((PVPFrameBuffer)(((BattlePlayerComponent)(player)).FrameBuffer)).GetFrameCountOnEnterframe((nextFrame + num2));
						goto IL_014b;
					case 1:
						num = ((!((IBattleLockstepLink)(link)).RoundEnd) ? 3 : 9);
						break;
					case 6:
						num3 = num4;
						num5 = num6;
						goto IL_0172;
					case 8:
						{
							if (num2 <= leadRoom)
							{
								return num2;
							}
							return leadRoom;
						}
						IL_011c:
						num = 8;
						break;
						IL_014b:
						num7 = num10;
						num = 5;
						break;
						IL_0127:
						num = 4;
						break;
						IL_0172:
						num12 = num5;
						num11 = num3;
						num = 7;
						break;
					}
				}
			}

			private unsafe void PostFlow(EBattleExternalLogicKind kind, int vkey, int playerId, int[] args)
			{
				Scene scene = this.scene;
				BattleExternalLogic battleExternalLogic = new BattleExternalLogic
				{
					Kind = kind,
					Id = vkey,
					Arg = playerId,
					Payload = args
				};
				BattleExternalLogicSystem.Post((Entity)(scene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
			}

			private void OnSyncLoadProgress(int vkey, int[] arg, int playerId)
			{
				((BattleLockstepDriver.Session)(this)).PostFlow((EBattleExternalLogicKind)(((byte)ExprUtility.Xor((-246486711), (-246486657)))), (0), (playerId), (null));
			}

			private void OnOpEnd(int vkey, int[] arg, int playerId)
			{
				((BattleLockstepDriver.Session)(this)).PostFlow((EBattleExternalLogicKind)(((byte)55)), (vkey), (playerId), (arg));
			}

			private void OnSyncControlStart(int vkey, int[] arg, int playerId)
			{
				((BattleLockstepDriver.Session)(this)).PostFlow((EBattleExternalLogicKind)(((byte)56)), (vkey), (playerId), (arg));
			}

			private void OnSyncRoundBegin2(int vkey, int[] arg, int playerId)
			{
				((BattleLockstepDriver.Session)(this)).PostFlow((EBattleExternalLogicKind)(((byte)57)), (vkey), (playerId), (arg));
			}

			private void OnSyncRoundEnd(int vkey, int[] arg, int playerId)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = (ThreadBoundary.IsWorkerThread() ? 3 : 0);
						continue;
					case 3:
						((PvpWorkerState)(requests)).RoundEndRequested = (((byte)(1))) != 0;
						return;
					case 0:
						((BattleLockstepDriver.Session)(this)).RequestBattleEndOnce();
						return;
					}
					Log.Info((string)("[PVP]LockStepComponent.OnSyncRoundEnd R_FSP PVP_ROUND_END, playerid: " + playerId));
					if (!((BattleLockstepDriver.Session)(this)).AcceptEndCommand((playerId)))
					{
						return;
					}
					num = 2;
				}
			}

			private void RequestBattleEndOnce()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (battleEndRequested)
						{
							return;
						}
						break;
					case 1:
						battleEndRequested = (byte)(1) != 0;
						BattleLockstepDriver.PostEndCommand((Scene)(scene), (404), (null));
						return;
					}
					num = 1;
				}
			}

			private unsafe bool AcceptEndCommand(int playerId)
			{
				switch ((playerId == 0) ? 1 : 0)
				{
				default:
				{
					SID sID = ((BattleStateComponent)(battleState)).MyTeamSid;
					return playerId == ((SID*)((nint)(&sID)))->RoleIndex;
				}
				case 1:
					return (byte)(1) != 0;
				}
			}

			private void OnSyncBattleEnd(int vkey, int[] arg, int playerId)
			{
				int num = 1;
				BattlePlayerComponent battlePlayerComponent = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (((BattlePlayerComponent)(battlePlayerComponent)).RoundBegin)
						{
							num = 5;
							break;
						}
						return;
					case 0:
						num = (ThreadBoundary.IsWorkerThread() ? 3 : 2);
						break;
					default:
						Log.Info((string)("[PVP]LockStepComponent.OnSyncBattleEnd R_FSP PVP_BATTLE_END, playerid: " + playerId));
						if (!((BattleLockstepDriver.Session)(this)).AcceptEndCommand((playerId)))
						{
							return;
						}
						num = 0;
						break;
					case 5:
						((BattlePlayerComponent)(battlePlayerComponent)).RoundBegin = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						((PvpWorkerState)(requests)).CloseRequested = (((byte)(1))) != 0;
						return;
					case 3:
						battlePlayerComponent = BattleLockstepDriver.Player((Scene)(scene));
						if (battlePlayerComponent != null)
						{
							num = 4;
							break;
						}
						return;
					case 2:
						((BattleLockstepDriver.Session)(this)).PostFlow((EBattleExternalLogicKind)(((byte)(58))), (0), (0), (null));
						return;
					}
				}
			}

			private void FinishFromMain()
			{
								goto __obf_state_117_default;
				__obf_state_117_default:
					if (((IBattleLockstepLink)(link)).StopRecv)
					{
						goto __obf_state_117_2;
					}
					goto IL_001a;
				__obf_state_117_2:
					if (((IBattleLockstepLink)(link)).RoundEnd)
					{
						return;
					}
					goto IL_001a;
				__obf_state_117_1:
					{
						Log.Info((string)("[PVP]LockStepComponent.OnSyncBattleEnd R_FSP PVP_BATTLE_END"));
						((IBattleLockstepLink)(link)).OnBattleEnd();
						return;
					}
				IL_001a:
					goto __obf_state_117_1;


			}
		}

		[StaticField]
		private static readonly Dictionary<Scene, Session> sessions = new Dictionary<Scene, Session>();

		internal static void Bind(Scene scene, IBattleLockstepLink link, PvpWorkerState requests)
		{
			sessions.Add(scene, new Session(scene, link, requests));
		}

		public static void Unbind(Scene scene)
		{
			sessions.Remove(scene);
		}

		public static bool ExecFrames(Scene scene)
		{
			return ((BattleLockstepDriver.Session)(BattleLockstepDriver.SessionOf((Scene)(scene)))).Exec();
		}

		public static void PreBattleTick(Scene scene)
		{
			int num = 1;
			BattlePlayerComponent battlePlayerComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					battlePlayerComponent = BattleLockstepDriver.Player((Scene)(scene));
					if (((Entity)(battlePlayerComponent)).IsBattlePaused())
					{
						return;
					}
					break;
				case 0:
					((BattlePlayerComponent)(battlePlayerComponent)).PreBattleTick();
					return;
				}
				num = 0;
			}
		}

		public static void RealStartBattle(Scene scene)
		{
			BattleSessionLoop.RealStartBattle((Scene)(scene));
		}

		public static void PlayerEnterFrame(Scene scene)
		{
			((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).EnterFrame();
		}

		public static int FallbackFrameIndex(Scene scene)
		{
			int num = 2;
			int num2 = default;
			BattlePlayerComponent battlePlayerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 0:
					if (((BattlePlayerComponent)(battlePlayerComponent)).ControlBegin)
					{
						num = 1;
						continue;
					}
					break;
				default:
					battlePlayerComponent = BattleLockstepDriver.Player((Scene)(scene));
					num2 = ((BattlePlayerComponent)(battlePlayerComponent)).FrameIndex;
					if (num2 <= 0)
					{
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
			return num2;
		}

		public static void InputFrame(Scene scene, SyncFrame frame, bool input)
		{
			((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).InputFrameData((SyncFrame)(frame), ((input ? ((byte)1) : ((byte)0))) != 0);
		}

		public static void InputFrames(Scene scene, List<SyncFrame> frames)
		{
			((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).InputFrameData((List<SyncFrame>)(frames));
		}

		public static void NotifyRoundBegin(Scene scene, int checkNum)
		{
			int num = 3;
			Session session2 = default;
			IBattleLockstepLink battleLockstepLink = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					IBattleLockstepLink battleLockstepLink2 = ((BattleLockstepDriver.Session)(session2)).Link;
					if (battleLockstepLink2 == null)
					{
						battleLockstepLink = battleLockstepLink2;
						num = 1;
					}
					else
					{
						battleLockstepLink = battleLockstepLink2;
						num = 4;
					}
					break;
				}
				case 1:
					return;
				default:
				{
					Session session = BattleLockstepDriver.SessionOf((Scene)(scene));
					if (session == null)
					{
						session2 = session;
						num = 0;
					}
					else
					{
						session2 = session;
						num = 2;
					}
					break;
				}
				case 0:
					return;
				case 4:
					((IBattleLockstepLink)(battleLockstepLink)).OnRoundBegin((checkNum));
					return;
				}
			}
		}

		public static void NotifyBattleEnd(Scene scene)
		{
			int num = 0;
			Session session = default;
			IBattleLockstepLink battleLockstepLink = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Session session2 = BattleLockstepDriver.SessionOf((Scene)(scene));
					if (session2 == null)
					{
						session = session2;
						num = 3;
					}
					else
					{
						session = session2;
						num = 2;
					}
					break;
				}
				case 2:
				{
					IBattleLockstepLink battleLockstepLink2 = ((BattleLockstepDriver.Session)(session)).Link;
					if (battleLockstepLink2 == null)
					{
						battleLockstepLink = battleLockstepLink2;
						num = 4;
					}
					else
					{
						battleLockstepLink = battleLockstepLink2;
						num = 1;
					}
					break;
				}
				case 3:
					return;
				case 4:
					return;
				case 1:
					((IBattleLockstepLink)(battleLockstepLink)).OnBattleEnd();
					return;
				}
			}
		}

		public static void ApplyOpEnd(Scene scene, int playerId)
		{
			((BattleLockstepDriver.Session)(BattleLockstepDriver.SessionOf((Scene)(scene)))).ApplyOpEnd((playerId));
		}

		public static void ResetFrameBuffer(Scene scene, int mode)
		{
			((PVPFrameBuffer)(((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).FrameBuffer)).Reset((mode));
		}

		public static int FrameIndex(Scene scene)
		{
			return ((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).FrameIndex;
		}

		public static bool ControlBegin(Scene scene)
		{
			return ((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).ControlBegin;
		}

		public static bool RoundBegin(Scene scene)
		{
			return ((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).RoundBegin;
		}

		public static bool OpEnd(Scene scene)
		{
			return ((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).OpEnd;
		}

		public static bool SendOpEnd(Scene scene)
		{
			return ((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).SendOpEnd;
		}

		public static void MarkSendOpEnd(Scene scene)
		{
			((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).SendOpEnd = (((byte)(1))) != 0;
		}

		public static int WinGroup(Scene scene)
		{
			return ((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).winGroup;
		}

		public static void SetWinGroup(Scene scene, int teamId)
		{
			((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).winGroup = (teamId);
		}

		public static int RoundBattleTick(Scene scene)
		{
			return ((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).RoundBattleTick;
		}

		public static bool EnableRecordFrames(Scene scene)
		{
			return ((BattlePlayerComponent)(BattleLockstepDriver.Player((Scene)(scene)))).EnableRecordFrames;
		}

		public static ulong ResultDigest(Scene scene, out int endFrame)
		{
			BattlePlayerComponent battlePlayerComponent = BattleLockstepDriver.Player((Scene)(scene));
			endFrame = ((BattlePlayerComponent)(battlePlayerComponent)).RecordedEndFrame;
			return ((BattlePlayerComponent)(battlePlayerComponent)).EndHash;
		}

		public static int PlanWorkerTicks(Scene scene, int nextFrame, int leadRoom)
		{
			int num = 1;
			Session session = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 2:
					return ((BattleLockstepDriver.Session)(session)).PlanTicks((nextFrame), (leadRoom));
				}
				Session session2 = BattleLockstepDriver.SessionOf((Scene)(scene));
				if (session2 == null)
				{
					session = session2;
					num = 0;
				}
				else
				{
					session = session2;
					num = 2;
				}
			}
		}

		public static void SendWorkerHash(Scene scene, int frame, int low, int high)
		{
			int num = 1;
			Session session = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((BattleLockstepDriver.Session)(session)).SendHashFromWorker((frame), (low), (high));
					return;
				}
				Session session2 = BattleLockstepDriver.SessionOf((Scene)(scene));
				if (session2 == null)
				{
					session = session2;
					num = 2;
				}
				else
				{
					session = session2;
					num = 0;
				}
			}
		}

		public static void NoteWorkerHashFrame(Scene scene, int frame)
		{
			int num = 1;
			Session session = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((BattleLockstepDriver.Session)(session)).NoteHashFrame((frame));
					return;
				}
				Session session2 = BattleLockstepDriver.SessionOf((Scene)(scene));
				if (session2 == null)
				{
					session = session2;
					num = 0;
				}
				else
				{
					session = session2;
					num = 2;
				}
			}
		}

		public static void FlushDeferredMain(Scene scene)
		{
			int num = 1;
			Session session = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((BattleLockstepDriver.Session)(session)).FlushDeferred();
					return;
				}
				Session session2 = BattleLockstepDriver.SessionOf((Scene)(scene));
				if (session2 == null)
				{
					session = session2;
					num = 2;
				}
				else
				{
					session = session2;
					num = 0;
				}
			}
		}

		internal unsafe static void PostEndCommand(Scene scene, int vkey, int[] args = null)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)51,
				Id = vkey,
				Payload = args
			};
			BattleExternalLogicSystem.Post((Entity)(scene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public static void PublishBattleRecord(Scene scene, string fix)
		{
			int num = 4;
			ref Evt_SaveBattleRecord reference3 = default;
			BattlePlayerComponent battlePlayerComponent = default;
			int num2 = default;
			Evt_SaveBattleRecord evt_SaveBattleRecord2 = default;
			ref Evt_SaveBattleRecord reference = default;
			int currentFrame = default;
			Evt_SaveBattleRecord evt_SaveBattleRecord = default;
			while (true)
			{
				ref Evt_SaveBattleRecord reference2;
				int num3;
				switch (num)
				{
				case 3:
					reference2 = ref reference3;
					num3 = ((BattlePlayerComponent)(battlePlayerComponent)).FrameIndex;
					goto IL_0125;
				case 2:
					reference2 = ref reference3;
					num3 = num2;
					goto IL_0125;
				default:
					battlePlayerComponent = BattleLockstepDriver.Player((Scene)(scene));
					num2 = ((BattlePlayerComponent)(battlePlayerComponent)).RecordedEndFrame;
					evt_SaveBattleRecord2 = default;
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						reference3 = ref evt_SaveBattleRecord2;
						num = 3;
					}
					else
					{
						reference3 = ref evt_SaveBattleRecord2;
						num = 2;
					}
					break;
				case 5:
					reference.currentFrame = currentFrame;
					evt_SaveBattleRecord2.frames = ((BattlePlayerComponent)(battlePlayerComponent)).CopyRecordFrames((num2));
					evt_SaveBattleRecord2.productHash = ((BattlePlayerComponent)(battlePlayerComponent)).RecordHash;
					evt_SaveBattleRecord2.winGroup = ((BattlePlayerComponent)(battlePlayerComponent)).winGroup;
					evt_SaveBattleRecord2.frameHashes = new List<DungeonFrameHash>(((BattlePlayerComponent)(battlePlayerComponent)).GetFrameHashes());
					evt_SaveBattleRecord = evt_SaveBattleRecord2;
					if (fix != null)
					{
						num = 1;
						break;
					}
					goto IL_0092;
				case 1:
					evt_SaveBattleRecord.fix = fix;
					goto IL_0092;
				case 0:
					{
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(scene)).DomainScene()), (evt_SaveBattleRecord));
						return;
					}
					IL_0092:
					num = 0;
					break;
					IL_0125:
					currentFrame = num3;
					reference = ref reference2;
					num = 5;
					break;
				}
			}
		}

		private static BattlePlayerComponent Player(Scene battleScene)
		{
			return ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
		}

		private static Session SessionOf(Scene scene)
		{
			sessions.TryGetValue(scene, out var value);
			return value;
		}

		private static Scene ComponentCurrentScene(Scene battleScene)
		{
			return ((Entity)(battleScene)).CurrentScene();
		}
	}
}
