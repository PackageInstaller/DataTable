namespace VGame.FunctionView
{
	internal static class PVPBattleEntryHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ConnectLockstepAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene currentScene;

			public bool useLockstep;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
					ETTask<bool> eTTask = default;
					FSPComponent fSPComponent = default;
					BattleStateComponent battleStateComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask<bool>)(((FSPComponent)(fSPComponent)).Connect((string)(((BattleStateComponent)(battleStateComponent)).IP), (((BattleStateComponent)(battleStateComponent)).Port), (string)(((PlayerComponent)(((Entity)(currentScene)).PlayerComp())).OpenID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01e2;
						default:
						{
							battleStateComponent = ((Entity)(currentScene)).GetComponent<BattleStateComponent>();
							Scene scene = currentScene;
							ushort sid = ((BattleStateComponent)(battleStateComponent)).MyTeamSid.sid;
							uint num3 = ((BattleStateComponent)(battleStateComponent)).SecretNum;
							int num4 = 0;
							TraceRt.ViewEnter((517598305));
							FSPComponent fSPComponent2 = ((Entity)(scene)).AddComponent<FSPComponent, ushort, uint>(((sid)), (num3), (((byte)num4)) != 0);
							TraceRt.ViewExit();
							fSPComponent = fSPComponent2;
							Scene scene2 = currentScene;
							FSPLockstepConnection fSPLockstepConnection = new FSPLockstepConnection(fSPComponent);
							TraceRt.ViewEnter((144330951));
							BattleAPI.BootLockstep((Scene)(scene2), (IBattleLockstepConnection)(fSPLockstepConnection));
							TraceRt.ViewExit();
							if (useLockstep)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							BattleAPI.StartLockstep((Scene)(currentScene));
							break;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e2;
						case 5:
							{
								if (((ETTask<bool>)(eTTask)).GetResult())
								{
									num2 = 2;
									continue;
								}
								break;
							}
							IL_01e2:
							num2 = 5;
							continue;
						}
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitAllPlayersLoadedAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene battleScene;

			private BattleStateComponent <battleStateComp>5__2;

			private FSPComponent <fspComp>5__3;

			private int <localRoleIndex>5__4;

			private long <startTicks>5__5;

			private int <i>5__6;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 11 : 12);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask3 = default;
					object obj6 = default;
					int num6 = default;
					object obj4 = default;
					object obj = default;
					int num3 = default;
					object obj2 = default;
					int num4 = default;
					while (true)
					{
						object obj3;
						int num5;
						object obj5;
						int num7;
						switch (num2)
						{
						case 2:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b5;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask3)), ref this);
							return;
						case 13:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 12:
							eTTask3 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02a9;
						case 4:
						{
							Log.Warning((string)(ZString.Format((string)("[PVP][Load] wait_timeout 已等={0}ms local={1} 已到={2} expect={3} {4}"), (PVPBattleEntryHelper.ElapsedMs((<startTicks>5__5))), (<localRoleIndex>5__4), (string)(BattleAPI.JoinedLoadingRoles((Scene)(battleScene))), (string)(PVPBattleEntryHelper.JoinRoleIds((HashSet<int>)(((BattleStateComponent)(<battleStateComp>5__2)).FrameSyncClientRoleIds))), (string)(PVPBattleEntryHelper.FormatClock((DateTime.Now))))));
							Scene scene3 = battleScene;
							TraceRt.ViewEnter((110096160));
							BattleAPI.LockstepFallbackOrAbort((Scene)(scene3), (string)("wait_timeout"));
							TraceRt.ViewExit();
							goto end_IL_0030;
						}
						case 0:
						{
							<battleStateComp>5__2 = ((Entity)(battleScene)).GetComponent<BattleStateComponent>();
							<fspComp>5__3 = ((Entity)(battleScene)).GetComponent<FSPComponent>();
							SID sID = ((BattleStateComponent)(<battleStateComp>5__2)).MyTeamSid;
							<localRoleIndex>5__4 = ((SID*)((nint)(&sID)))->RoleIndex;
							<startTicks>5__5 = DateTime.UtcNow.Ticks;
							int num9 = <localRoleIndex>5__4;
							string text = PVPBattleEntryHelper.JoinRoleIds((HashSet<int>)(((BattleStateComponent)(<battleStateComp>5__2)).FrameSyncClientRoleIds));
							if (<fspComp>5__3 != null)
							{
								obj6 = text;
								num6 = num9;
								obj4 = "[PVP][Load] 本端加载完成，开始等对面 local={0} expect={1} fsp={2} {3}";
								num2 = 6;
							}
							else
							{
								obj6 = text;
								num6 = num9;
								obj4 = "[PVP][Load] 本端加载完成，开始等对面 local={0} expect={1} fsp={2} {3}";
								num2 = 7;
							}
							continue;
						}
						default:
							num2 = ((num == (1)) ? 2 : 0);
							continue;
						case 5:
							((FSPComponent)(<fspComp>5__3)).SendFSP((((short)ExprUtility.Multiply((2061766779), (-1541126557)))), (0), (1));
							eTTask3 = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((16), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask3)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_02a9;
						case 3:
							num2 = (((ETTask<bool>)(eTTask2)).GetResult() ? 10 : 4);
							continue;
						case 10:
						{
							Log.Info((string)(ZString.Format((string)("[PVP][Load] 加载屏障完成 已等={0}ms local={1} 已到={2} {3}"), (PVPBattleEntryHelper.ElapsedMs((<startTicks>5__5))), (<localRoleIndex>5__4), (string)(BattleAPI.JoinedLoadingRoles((Scene)(battleScene))), (string)(PVPBattleEntryHelper.FormatClock((DateTime.Now))))));
							Scene scene2 = battleScene;
							TraceRt.ViewEnter((1037195674 ^ 0x3526E32B));
							BattleAPI.FinishLockstepLoading((Scene)(scene2));
							TraceRt.ViewExit();
							goto end_IL_0030;
						}
						case 8:
							num2 = ((<i>5__6 >= 3) ? 14 : 5);
							continue;
						case 6:
							obj3 = obj4;
							num5 = num6;
							obj5 = obj6;
							num7 = (((FSPComponent)(<fspComp>5__3)).IsRunning() ? 1 : 0);
							break;
						case 15:
						{
							((ETTask)(eTTask3)).GetResult();
							int num10 = <i>5__6;
							<i>5__6 = num10 + ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_045d;
						}
						case 14:
						{
							Scene scene = battleScene;
							BattleStateComponent battleStateComponent = <battleStateComp>5__2;
							int num8 = <localRoleIndex>5__4;
							TraceRt.ViewEnter((ExprUtility.Xor((407729451), (38864227))));
							ETTask<bool> eTTask = BattleAPI.WaitPvpLoadingBarrier((Scene)(scene), (BattleStateComponent)(battleStateComponent), (num8));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask<bool>)(eTTask)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_02b5;
						}
						case 7:
							obj3 = obj4;
							num5 = num6;
							obj5 = obj6;
							num7 = 0;
							break;
						case 1:
							{
								Log.Info((string)(ZString.Format((string)(obj), (num3), (string)(obj2), (((byte)num4)) != 0, (string)(PVPBattleEntryHelper.FormatClock((DateTime.Now))))));
								<i>5__6 = 0;
								goto IL_045d;
							}
							IL_045d:
							num2 = 8;
							continue;
							IL_02b5:
							num2 = 3;
							continue;
							IL_02a9:
							num2 = 15;
							continue;
						}
						num4 = num7;
						obj2 = obj5;
						num3 = num5;
						obj = obj3;
						num2 = 1;
						continue;
						end_IL_0030:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<battleStateComp>5__2 = null;
					<fspComp>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<battleStateComp>5__2 = null;
				<fspComp>5__3 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public unsafe static BattleEntryData PrepareBattleState(Scene scene, int sceneId)
		{
			int num = 5;
			BattleEntryData battleEntryData2 = default;
			BattleSetupData battleSetupData2 = default;
			PVPArenaComponent pVPArenaComponent = default;
			PvpGameSetting pvpGameSetting = default;
			PvpGameFightInfo pvpGameFightInfo = default;
			object obj = default;
			SID sID = default;
			FightPlayer current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
				{
					battleEntryData2 = BattleEntryStateHelper.PrepareCommonBattleState((Scene)(scene), (sceneId));
					BattleEntryData battleEntryData3 = battleEntryData2;
					int num11 = 1;
					TraceRt.ViewEnter((98062551));
					((BattleEntryData)(battleEntryData3)).ExecutionMode = (BattleExecutionMode)(num11);
					TraceRt.ViewExit();
					battleSetupData2 = ((BattleEntryData)(battleEntryData2)).Setup;
					PVPArenaComponent pVPArenaComponent2 = ((Entity)(scene)).PVPArenaComp();
					if (pVPArenaComponent2 == null)
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 4;
					}
					else
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 2;
					}
					continue;
				}
				case 0:
					pvpGameSetting = ((PvpGameFightInfo)(pvpGameFightInfo)).Setting;
					if (!((ByteString)(((PvpGameSetting)(pvpGameSetting)).GamesvrUrl)).IsEmpty)
					{
						num = 3;
						continue;
					}
					goto IL_002c;
				case 4:
					obj2 = null;
					goto IL_01db;
				case 3:
				{
					string[] array2 = ((ByteString)(((PvpGameSetting)(pvpGameSetting)).GamesvrUrl)).ToStringUtf8().Split((char)(58), (StringSplitOptions)(0));
					BattleSetupData battleSetupData10 = battleSetupData2;
					string obj3 = array2[0];
					TraceRt.ViewEnter((233951038));
					((BattleSetupData)(battleSetupData10)).IP = (string)(obj3);
					TraceRt.ViewExit();
					BattleSetupData battleSetupData11 = battleSetupData2;
					int num10 = int.Parse(array2[ExprUtility.Xor((-2097817526), (-2097817525))]);
					TraceRt.ViewEnter((204137328));
					((BattleSetupData)(battleSetupData11)).Port = (num10);
					TraceRt.ViewExit();
					goto IL_002c;
				}
				case 2:
					obj2 = ((PVPArenaComponent)(pVPArenaComponent)).GameBeginFight;
					goto IL_01db;
				case 6:
					pvpGameFightInfo = (PvpGameFightInfo)obj;
					if (pvpGameFightInfo != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					{
						BattleSetupData battleSetupData = battleSetupData2;
						ulong num2 = ((PvpGameSetting)(pvpGameSetting)).GameSid;
						TraceRt.ViewEnter((103572067));
						((BattleSetupData)(battleSetupData)).gameSid = (num2);
						TraceRt.ViewExit();
						BattleSetupData battleSetupData3 = battleSetupData2;
						uint num3 = ((PvpGameSetting)(pvpGameSetting)).GameId;
						TraceRt.ViewEnter((235719364));
						((BattleSetupData)(battleSetupData3)).DungeonBattleId = (num3);
						TraceRt.ViewExit();
						BattleSetupData battleSetupData4 = battleSetupData2;
						int num4 = ((DungeonComponent)(((Entity)(scene)).DungeonComp())).GetDungeonID();
						TraceRt.ViewEnter((ExprUtility.Xor((1221684315), (1345070723))));
						((BattleSetupData)(battleSetupData4)).BattleId = (num4);
						TraceRt.ViewExit();
						BattleSetupData battleSetupData5 = battleSetupData2;
						int num5 = ((PvpGameSetting)(pvpGameSetting)).FightType;
						TraceRt.ViewEnter((5900316));
						((BattleSetupData)(battleSetupData5)).FightType = (num5);
						TraceRt.ViewExit();
						BattleSetupData battleSetupData6 = battleSetupData2;
						int num6 = ((RepeatedField<FightPlayer>)(((PvpGameFightInfo)(pvpGameFightInfo)).PlayerSet)).Count;
						TraceRt.ViewEnter((168771477));
						((BattleSetupData)(battleSetupData6)).PlayerCount = (num6);
						TraceRt.ViewExit();
						BattleEntryData battleEntryData = battleEntryData2;
						int num7 = ((PvpGameSetting)(pvpGameSetting)).RandomSeed;
						TraceRt.ViewEnter((224591178));
						((BattleEntryData)(battleEntryData)).Seed = (num7);
						TraceRt.ViewExit();
						ulong num8 = ((PlayerComponent)(((Entity)(scene)).PlayerComp())).GID;
						using (IEnumerator<FightPlayer> enumerator = ((PvpGameFightInfo)(pvpGameFightInfo)).PlayerSet.GetEnumerator())
						{
							while (true)
							{
								IL_043d:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 0:
									{
										BattleSetupData battleSetupData7 = battleSetupData2;
										SID sID2 = sID;
										TraceRt.ViewEnter((59020114));
										((BattleSetupData)(battleSetupData7)).MyTeamSid = (sID2);
										TraceRt.ViewExit();
										BattleSetupData battleSetupData8 = battleSetupData2;
										uint num9 = ((FightPlayer)(current)).SecretNum;
										TraceRt.ViewEnter((419584261));
										((BattleSetupData)(battleSetupData8)).SecretNum = (num9);
										TraceRt.ViewExit();
										BattleSetupData battleSetupData9 = battleSetupData2;
										byte[] array = ((ByteString)(((FightPlayer)(current)).EncKey)).ToByteArray();
										TraceRt.ViewEnter((0x41386259 ^ 1441856511));
										((BattleSetupData)(battleSetupData9)).EncKey = (array);
										TraceRt.ViewExit();
										break;
									}
									default:
										current = enumerator.Current;
										if (((FightPlayer)(current)).IsRobot == 0)
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0377;
									case 1:
										sID = (SID)((uint)((FightPlayer)(current)).Sid);
										((HashSet<int>)(((BattleSetupData)(battleSetupData2)).FrameSyncClientRoleIds)).Add((((SID*)((nint)(&sID)))->RoleIndex));
										if (((FightPlayer)(current)).Gid == num8)
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_043d;
									continue;
									end_IL_0377:
									break;
								}
								break;
							}
						}
						break;
					}
					IL_002c:
					num = 1;
					continue;
					IL_01db:
					obj = obj2;
					num = 6;
					continue;
				}
				break;
			}
			num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Log.Error((string)(ZString.Format((string)("[PVP] 进战时 FightType 不是 PVP 类型：{0}，按天平赛处理"), (((BattleSetupData)(battleSetupData2)).FightType))));
					BattleSetupData battleSetupData13 = battleSetupData2;
					int num12 = 1;
					TraceRt.ViewEnter((215481257));
					((BattleSetupData)(battleSetupData13)).FightType = (num12);
					TraceRt.ViewExit();
					goto IL_05a7;
				}
				case 0:
					if (((BattleEntryData)(battleEntryData2)).Seed == 0)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					Log.Error((string)("[PVP] 服务端未下发随机种子，按 0 进入战斗"));
					break;
				default:
					{
						int[] array3 = new int[((HashSet<int>)(((BattleSetupData)(battleSetupData2)).FrameSyncClientRoleIds)).Count];
						((HashSet<int>)(((BattleSetupData)(battleSetupData2)).FrameSyncClientRoleIds)).CopyTo((array3));
						BattleSetupData battleSetupData12 = battleSetupData2;
						TraceRt.ViewEnter((164473825));
						((BattleSetupData)(battleSetupData12)).OpeningTacticRoleIds = (array3);
						TraceRt.ViewExit();
						if (!PVPBattleEntryHelper.IsPvpFightType((((BattleSetupData)(battleSetupData2)).FightType)))
						{
							num = 2;
							continue;
						}
						goto IL_05a7;
					}
					IL_05a7:
					num = 0;
					continue;
				}
				break;
			}
			return battleEntryData2;
		}

		private static bool IsPvpFightType(int fightType)
		{
						goto __obf_state_97_default;
			__obf_state_97_3:
				if (fightType != 2)
				{
					goto __obf_state_97_0;
				}
				goto IL_0051;
			__obf_state_97_0:
				return fightType == 3;
			__obf_state_97_default:
				if (fightType != (1))
				{
					goto __obf_state_97_3;
				}
				goto IL_0051;
			__obf_state_97_2:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0051:
				goto __obf_state_97_2;


		}

		[AsyncStateMachine(typeof(<ConnectLockstepAsync>d__2))]
		public unsafe static ETTask ConnectLockstepAsync(Scene currentScene, bool useLockstep)
		{
			<ConnectLockstepAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.currentScene = currentScene;
			obj.useLockstep = useLockstep;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPBattleEntryHelper.<ConnectLockstepAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void BindLockstepDriver(Scene currentScene)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					TraceRt.ViewEnter((83076903));
					bool flag = BattleAPI.BindLockstepDriver((Scene)(currentScene));
					TraceRt.ViewExit();
					if (!flag)
					{
						break;
					}
					return;
				}
				case 0:
					Log.Error((string)("[PVP] 接推帧驱动时 LockStepComponent 缺失"));
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<WaitAllPlayersLoadedAsync>d__4))]
		public unsafe static ETTask WaitAllPlayersLoadedAsync(Scene battleScene)
		{
			<WaitAllPlayersLoadedAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.battleScene = battleScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPBattleEntryHelper.<WaitAllPlayersLoadedAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static long ElapsedMs(long startTicks)
		{
			return ExprUtility.Divide((DateTime.UtcNow.Ticks - startTicks), (10000));
		}

		private static string FormatClock(DateTime now)
		{
			return ZString.Format((string)("{0:00}:{1:00}:{2:00}.{3:000}"), (now.Hour), (now.Minute), (now.Second), (now.Millisecond));
		}

		private unsafe static string JoinRoleIds(HashSet<int> ids)
		{
			if (ids != null)
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
						try
						{
							switch (0)
							{
							default:
							{
								bool flag = (byte)(1) != 0;
								HashSet<int>.Enumerator enumerator = ids.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0110:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
												{
													goto end_IL_008a;
												}
												num = 2;
												continue;
											case 0:
												break;
											case 3:
												((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)ExprUtility.Xor((-1719841873), (-1719841917)))));
												goto IL_00a3;
											default:
												{
													num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
													if (!flag)
													{
														num = 3;
														continue;
													}
													goto IL_00a3;
												}
												IL_00a3:
												num = 0;
												continue;
											}
											flag = (byte)(0) != 0;
											((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((num2));
											goto IL_0110;
											continue;
											end_IL_008a:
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
									_ => utf16ValueStringBuilder.ToString(), 
								};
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
					}
					if (((HashSet<int>)(ids)).Count != 0)
					{
						num = 1;
						continue;
					}
					break;
				}
			}
			return "";
		}
	}
}
