namespace VGame.Battle.Function
{
	[FriendOf(typeof(LockStepComponent))]
	public static class LockStepComponentSystem
	{
		[FriendOf(typeof(LockStepComponent))]
		private sealed class LockstepLink : IBattleLockstepLink
		{
			private readonly LockStepComponent owner;

			public bool Running => ((LockStepComponent)(owner)).Running;

			public bool StopRecv => owner.m_stopRecv;

			public bool RoundEnd => owner.m_RoundEnd;

			public bool BlankFrameTick => owner.m_blankFrameTick;

			public bool IsOver => ((LockStepComponent)(owner)).IsOver;

			public LockstepLink(LockStepComponent owner)
			{
				this.owner = owner;
			}

			public void SendSyncHash(int frame, int low, int high)
			{
				int num = 6;
				VKeyArgPool vKeyArgPool2 = default;
				bool flag = default;
				int[] array = default;
				VKeyArgPool vKeyArgPool3 = default;
				int num3 = default;
				while (true)
				{
					VKeyArgPool vKeyArgPool;
					int num2;
					switch (num)
					{
					case 1:
						vKeyArgPool = vKeyArgPool2;
						num2 = 3;
						goto IL_015e;
					case 0:
					{
						flag = ((owner.m_reportHash == owner._lashSyncErrHash) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
						VKeyArgPool instance = VKeyArgPool.Instance;
						if (!flag)
						{
							vKeyArgPool2 = instance;
							num = 4;
						}
						else
						{
							vKeyArgPool2 = instance;
							num = 1;
						}
						break;
					}
					case 3:
						array = ((VKeyArgPool)(vKeyArgPool3)).GetArgs((num3));
						array[0] = low;
						array[1] = high;
						if (flag)
						{
							num = 5;
							break;
						}
						goto IL_00dd;
					case 5:
						array[2] = (int)owner._lashSyncErrHash;
						goto IL_00dd;
					case 4:
						vKeyArgPool = vKeyArgPool2;
						num2 = 2;
						goto IL_015e;
					default:
						if (owner.Connection != null)
						{
							num = 0;
							break;
						}
						return;
					case 2:
						{
							((IBattleLockstepConnection)(owner.Connection)).Send((((short)502)), (frame), (array));
							owner.m_reportHash = owner._lashSyncErrHash;
							((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((array));
							return;
						}
						IL_015e:
						num3 = num2;
						vKeyArgPool3 = vKeyArgPool;
						num = 3;
						break;
						IL_00dd:
						num = 2;
						break;
					}
				}
			}

			public void SendBufferingReport(int buffered, int frame)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (owner.Connection != null)
						{
							break;
						}
						return;
					case 1:
						((IBattleLockstepConnection)(owner.Connection)).Send((((short)492)), (buffered), (frame));
						return;
					}
					num = 1;
				}
			}

			public void OnRoundBegin(int checkNum)
			{
				owner.m_check_num = checkNum;
				owner.Randomparam = owner.m_check_num;
			}

			public void OnBattleEnd()
			{
				((LockStepComponent)(owner)).Stop();
				owner.m_RoundEnd = (byte)(1) != 0;
				owner.m_BattleEnd = (byte)(1) != 0;
				owner.m_stopRecv = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				owner.m_battleEndTicks = DateTime.Now.Ticks;
				((IBattleLockstepConnection)(owner.Connection)).Close();
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_LockStepComponent_VGame_Battle_Model_IBattleLockstepConnection_AwakeSystem : AwakeSystem<LockStepComponent, IBattleLockstepConnection>
		{
			protected override void Awake(LockStepComponent self, IBattleLockstepConnection connection)
			{
				LockStepComponentSystem.Awake((LockStepComponent)(self), (IBattleLockstepConnection)(connection));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_LockStepComponent_DestroySystem : DestroySystem<LockStepComponent>
		{
			protected override void Destroy(LockStepComponent self)
			{
				LockStepComponentSystem.Destroy((LockStepComponent)(self));
			}
		}

		private const int MaxSubmitAttempts = 48;

		[EntitySystem]
		private static void Awake(this LockStepComponent self, IBattleLockstepConnection connection)
		{
			self.battleStateComp = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<BattleStateComponent>();
			self.Connection = connection;
			self.LastMainFixedFrame = ET.Game.FixedFrames;
			((LockStepComponent)(self)).WorkerState = (PvpWorkerState)(new PvpWorkerState());
			((LockStepComponent)(self)).WorkerSession = (BattleWorkerSession)(new BattleWorkerSession(new PvpWorkerMode(self)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent<Evt_RealBattleStart>((System.Action)(new System.Action(self.OnPreBattleEnd)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_BattleOperationReady>)(new Action<Evt_BattleOperationReady>(self.OnBattleOperationReady)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterLogicEvent((Action<Evt_PvpEndCommandRequested>)(new Action<Evt_PvpEndCommandRequested>(self.OnPvpEndCommandRequested)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnPointEvent)), (((byte)(0))) != 0);
		}

		internal static void BindDriver(this LockStepComponent self)
		{
						goto __obf_state_28_default;
			__obf_state_28_1:
				LockStepComponentSystem.ApplyFallbackToDriver((LockStepComponent)(self));
				return;
			__obf_state_28_default:
				if (!self.DriverBound)
				{
					goto __obf_state_28_2;
				}
				return;
			__obf_state_28_2:
				BattleLockstepDriver.Bind((Scene)(((LockStepComponent)(self)).BattleScene), (IBattleLockstepLink)(new LockstepLink(self)), (PvpWorkerState)(((LockStepComponent)(self)).WorkerState));
				self.DriverBound = (byte)(1) != 0;
				Log.Info((string)(ZString.Format((string)("[PVP][LockStepComponent.BindDriver] mode:{0}, running:{1}"), (BattleExecutionMode)((int)((BattleStateComponent)(self.battleStateComp)).ExecutionMode), ((((LockStepComponent)(self)).Running ? ((byte)1) : ((byte)0))) != 0)));
				if (((LockStepComponent)(self)).IsLocalFallback())
				{
					goto __obf_state_28_1;
				}
				return;


		}

		[EntitySystem]
		private unsafe static void Destroy(this LockStepComponent self)
		{
			PvpBattleWorker pvpBattleWorker = new PvpBattleWorker(self);
			((PvpBattleWorker*)((nint)(&pvpBattleWorker)))->Stop();
			self.m_workerEndSent = (byte)(0) != 0;
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent<Evt_RealBattleStart>((System.Action)(new System.Action(self.OnPreBattleEnd)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_BattleOperationReady>)(new Action<Evt_BattleOperationReady>(self.OnBattleOperationReady)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterLogicEvent((Action<Evt_PvpEndCommandRequested>)(new Action<Evt_PvpEndCommandRequested>(self.OnPvpEndCommandRequested)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnPointEvent)));
			BattleLockstepDriver.Unbind((Scene)(((LockStepComponent)(self)).BattleScene));
		}

		private static void OnBattleOperationReady(this LockStepComponent self, Evt_BattleOperationReady _)
		{
			((LockStepComponent)(self)).OnInputVKey((new Evt_InputPlayerVKey
			{
				vkey = 406
			}));
		}

		private static void OnPvpEndCommandRequested(this LockStepComponent self, Evt_PvpEndCommandRequested request)
		{
			((LockStepComponent)(self)).OnInputVKey((new Evt_InputPlayerVKey
			{
				vkey = request.vkey,
				args = request.args
			}));
		}

		internal unsafe static void OnInputVKey(this LockStepComponent self, Evt_InputPlayerVKey arg)
		{
			int num = 13;
			int[] array = default;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					array = ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgs((3));
					TSVector tSVector = (arg.vector) * ((FP)(10000));
					array[0] = ((FP*)((nint)(&tSVector.x)))->AsInt();
					array[1] = ((FP*)((nint)(&tSVector.y)))->AsInt();
					array[2] = ((FP*)((nint)(&tSVector.z)))->AsInt();
					goto IL_02a9;
				}
				case 7:
					scene = ((LockStepComponent)(self)).BattleScene;
					if (arg.vkey != 406)
					{
						num = 3;
						break;
					}
					goto IL_0258;
				default:
					Log.Info((string)(ZString.Format((string)("LockStepComponent OnInputVKey: {0}"), (arg.vkey))));
					if (self.DriverBound)
					{
						num = 7;
						break;
					}
					return;
				case 11:
					((IBattleLockstepConnection)(self.Connection)).Send((((short)arg.vkey)), (BattleLockstepDriver.FrameIndex((Scene)(scene))), (array));
					LockStepComponentSystem.RecordPendingVKey((LockStepComponent)(self), (((short)arg.vkey)), (array));
					goto IL_02b4;
				case 0:
					((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((array));
					return;
				case 1:
					LockStepComponentSystem.InputLocalVKey((LockStepComponent)(self), (((short)arg.vkey)), (array));
					goto IL_02b4;
				case 10:
					array = null;
					num = ((arg.vkey == 18) ? 4 : 12);
					break;
				case 14:
					num = ((!((LockStepComponent)(self)).IsLocalFallback()) ? 11 : 1);
					break;
				case 12:
					if (arg.args != null)
					{
						num = 9;
						break;
					}
					goto IL_02a9;
				case 5:
					if (!BattleLockstepDriver.ControlBegin((Scene)(scene)))
					{
						return;
					}
					goto IL_0258;
				case 3:
					if (arg.vkey != ExprUtility.Add((1638725381), (-1638724979)))
					{
						num = 6;
						break;
					}
					goto IL_0258;
				case 8:
					BattleLockstepDriver.MarkSendOpEnd((Scene)(scene));
					goto IL_00db;
				case 6:
					if (arg.vkey != (407))
					{
						num = 5;
						break;
					}
					goto IL_0258;
				case 2:
					if (arg.vkey == 406)
					{
						num = 8;
						break;
					}
					goto IL_00db;
				case 9:
					{
						array = ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgsClone((arg.args));
						goto IL_02a9;
					}
					IL_00db:
					num = 10;
					break;
					IL_02b4:
					if (array != null)
					{
						num = 0;
						break;
					}
					return;
					IL_0258:
					num = 2;
					break;
					IL_02a9:
					num = 14;
					break;
				}
			}
		}

		private unsafe static void OnPointEvent(this LockStepComponent self, Evt_PointEvent arg)
		{
			Scene scene = default;
						goto __obf_state_29_default;
			__obf_state_29_2:
				{
					self.m_blankFrameTick = (byte)(1) != 0;
					self._isOver = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					ulong num2 = BattleLockstepDriver.ResultDigest((Scene)(scene), out *(int*)((UIntPtr)Unsafe.AsPointer(ref self._battleEndFrame)));
					BattleLockstepDriver.SetWinGroup((Scene)(scene), (arg.TeamId));
					((LockStepComponent)(self)).SendRoundEndErrorHash((BattleLockstepDriver.RoundBattleTick((Scene)(scene))));
					int[] array = ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgs((6));
					BattleSessionLoop.FillRoundEndArgs((array), (arg.TeamId), (self.Randomparam), (num2), (self._battleEndFrame));
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((new Evt_PvpEndCommandRequested
					{
						vkey = (403),
						args = array
					}));
					((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((array));
					BattleLockstepDriver.PublishBattleRecord((Scene)(scene), (string)(null));
					return;
				}
			__obf_state_29_4:
				if (arg.EventID == BPDef.TimeOut)
				{
					goto IL_0114;
				}
				return;
			__obf_state_29_default:
				if (!self.DriverBound)
				{
					return;
				}
				goto __obf_state_29_1;
			__obf_state_29_3:
				scene = ((LockStepComponent)(self)).BattleScene;
				if (self.m_workerEndSent)
				{
					return;
				}
				goto __obf_state_29_2;
			__obf_state_29_1:
				{
					if (arg.EventID != BPDef.BattleEnd)
					{
						goto __obf_state_29_4;
					}
					goto IL_0114;
				}
			IL_0114:
				goto __obf_state_29_3;


		}

		internal static void UpdateLockstep(this LockStepComponent self, BattleWorkerSession session)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((BattleWorkerSession)(session)).StartRequested)
					{
						goto IL_0069;
					}
					if (!EngineRuntime.Pause)
					{
						num = 11;
						break;
					}
					goto IL_01f5;
				case 1:
					num2 += 1;
					goto IL_00d7;
				case 17:
					if (((IBattleLockstepConnection)(self.Connection)).IsTimeout)
					{
						num = 10;
						break;
					}
					goto IL_0069;
				case 5:
					if (!LockStepComponentSystem.PollNetwork((LockStepComponent)(self), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
					{
						return;
					}
					num = 8;
					break;
				case 2:
					if (self.DriverBound)
					{
						num = 14;
						break;
					}
					goto IL_0069;
				case 6:
					((LockStepComponent)(self)).AbortIfHostLost((((byte)(0))) != 0);
					return;
				case 4:
					if (LockStepComponentSystem.PollNetwork((LockStepComponent)(self), (((byte)(0))) != 0))
					{
						num = 12;
						break;
					}
					goto IL_0069;
				default:
				{
					int fixedFrames = ET.Game.FixedFrames;
					num3 = fixedFrames - self.LastMainFixedFrame;
					self.LastMainFixedFrame = fixedFrames;
					if (!self.m_safeStop)
					{
						num = 16;
						break;
					}
					return;
				}
				case 13:
					num = ((!((BattleWorkerSession)(session)).BattleStarted) ? 4 : 6);
					break;
				case 10:
					((LockStepComponent)(self)).FallbackOrAbort((string)("timeout"));
					goto IL_0069;
				case 9:
					if (self.m_safeStop)
					{
						return;
					}
					num = 7;
					break;
				case 16:
					num = ((!((BattleWorkerSession)(session)).Attached) ? 15 : 5);
					break;
				case 0:
					if (num2 < num3)
					{
						num = 9;
						break;
					}
					return;
				case 11:
					BattleLockstepDriver.PreBattleTick((Scene)(((LockStepComponent)(self)).BattleScene));
					goto IL_01f5;
				case 14:
					LockStepComponentSystem.AdvanceLocalFallback((LockStepComponent)(self));
					goto IL_0069;
				case 8:
					((BattleWorkerSession)(session)).AdvanceOpening((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((BattleWorkerSession)(session)).PumpFrame((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 7:
					num = (((LockStepComponent)(self)).IsLocalFallback() ? 2 : 13);
					break;
				case 15:
					{
						num2 = 0;
						goto IL_00d7;
					}
					IL_00d7:
					num = 0;
					break;
					IL_01f5:
					num = 17;
					break;
					IL_0069:
					num = 1;
					break;
				}
			}
		}

		private static bool PollNetwork(this LockStepComponent self, bool hosted)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					((IBattleLockstepConnection)(self.Connection)).Update();
					return (byte)(0) != 0;
				default:
					if (!self.m_BattleEnd)
					{
						num = 1;
						break;
					}
					goto IL_00df;
				case 6:
					LockStepComponentSystem.ReceiveNetworkFrames((LockStepComponent)(self));
					goto IL_0073;
				case 10:
					((LockStepComponent)(self)).FallbackOrAbort((string)("timeout"));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					((IBattleLockstepConnection)(self.Connection)).CheckReconnecting();
					goto IL_0098;
				case 8:
					num = (((IBattleLockstepConnection)(self.Connection)).IsTimeout ? 10 : 2);
					break;
				case 7:
					if (self.m_stopRecv)
					{
						num = 3;
						break;
					}
					goto IL_00fe;
				case 4:
					if (self.DriverBound)
					{
						if (hosted)
						{
							num = 8;
							break;
						}
						goto IL_0098;
					}
					num = 0;
					break;
				case 1:
					LockStepComponentSystem.Ping((LockStepComponent)(self));
					goto IL_00df;
				case 3:
					if (self.m_RoundEnd)
					{
						goto IL_0073;
					}
					goto IL_00fe;
				case 9:
					{
						return (byte)(1) != 0;
					}
					IL_00fe:
					num = 6;
					break;
					IL_0073:
					num = 9;
					break;
					IL_0098:
					if (hosted)
					{
						num = 7;
						break;
					}
					goto IL_00fe;
					IL_00df:
					num = 4;
					break;
				}
			}
		}

		internal static void AttachAfterLoading(this LockStepComponent self)
		{
						goto __obf_state_30_default;
			__obf_state_30_default:
				if (!self.m_safeStop)
				{
					goto __obf_state_30_2;
				}
				return;
			__obf_state_30_2:
				if (!((LockStepComponent)(self)).IsLocalFallback())
				{
					goto __obf_state_30_1;
				}
				return;
			__obf_state_30_1:
				((BattleWorkerSession)(((LockStepComponent)(self)).WorkerSession)).TryAttach();
				return;


		}

		internal static void OnWorkerBattleStarted(this LockStepComponent self)
		{
			((IBattleLockstepConnection)(self.Connection)).RoundBegin();
		}

		private unsafe static void ReceiveNetworkFrames(this LockStepComponent self)
		{
			List<SyncFrame> list = default;
			SyncFrame current = default;
			object obj = default;
			SyncCmd current2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((IBattleLockstepConnection)(self.Connection)).Update();
					list = null;
					if (((IBattleLockstepConnection)(self.Connection)).Receive(out *(List<SyncFrame>*)((UIntPtr)(&list))) > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					num = 0;
					goto IL_025f;
				default:
					if (self.Connection != null)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					{
						BattleLockstepDriver.InputFrames((Scene)(((LockStepComponent)(self)).BattleScene), (List<SyncFrame>)(list));
						List<SyncFrame>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 2;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											obj = current?.cmdList;
											num = 1;
											continue;
										case 1:
											if (obj != null)
											{
												num = 0;
												continue;
											}
											break;
										case 0:
										{
											List<SyncCmd>.Enumerator enumerator2 = current.cmdList.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0143:
													num = 1;
													while (true)
													{
														switch (num)
														{
														case 1:
															if (!enumerator2.MoveNext())
															{
																goto end_IL_0116;
															}
															num = 3;
															continue;
														case 4:
															if (current2.args != null)
															{
																num = 2;
																continue;
															}
															break;
														case 2:
															if (current2.args.Length != 0)
															{
																num = 0;
																continue;
															}
															break;
														default:
															current2 = enumerator2.Current;
															if (current2.vkey == 402)
															{
																num = 4;
																continue;
															}
															break;
														case 0:
															self.m_check_num = current2.args[0];
															self.Randomparam = self.m_check_num;
															break;
														}
														goto IL_0143;
														continue;
														end_IL_0116:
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
										}
										break;
									}
									continue;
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
						num = 2;
						goto IL_025f;
					}
					IL_025f:
										goto __obf_state_31_0;
					__obf_state_31_0:
						if (!self.m_blankFrameTick)
						{
							goto __obf_state_31_3;
						}
						return;
					__obf_state_31_3:
						self.m_framewait += 1;
						if (self.m_framewait > 60)
						{
							goto __obf_state_31_1;
						}
						return;
					__obf_state_31_1:
						((LockStepComponent)(self)).netTipsShow = (((byte)(1))) != 0;
						return;
					__obf_state_31_default:
						LockStepComponentSystem.AckPendingVKeys((LockStepComponent)(self), (List<SyncFrame>)(list));
						self.m_framewait = 0;
						((LockStepComponent)(self)).netTipsShow = (((byte)(0))) != 0;
						return;


				}
			}
		}

		private static void Ping(this LockStepComponent self)
		{
			int num = 2;
			int num3 = default;
			long ticks = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					if (self.m_ping_frames != num3)
					{
						goto IL_003c;
					}
					return;
				default:
					if (self.Connection != null)
					{
						num = 3;
						break;
					}
					return;
				case 7:
					num2 = BattleLockstepDriver.FrameIndex((Scene)(((LockStepComponent)(self)).BattleScene));
					goto IL_0124;
				case 6:
					((IBattleLockstepConnection)(self.Connection)).Ping((num3));
					self.m_ping_frames = num3;
					self.m_lastPingTicks = ticks;
					return;
				case 5:
					num = ((!self.DriverBound) ? 0 : 7);
					break;
				case 3:
					ticks = DateTime.Now.Ticks;
					if (ticks - self.m_lastPingTicks > ExprUtility.Multiply((1217364899), (-1706758400)))
					{
						num = 5;
						break;
					}
					return;
				case 1:
					num3 = num4;
					if (self.m_ping_frames != 0)
					{
						num = 4;
						break;
					}
					goto IL_003c;
				case 0:
					{
						num2 = 0;
						goto IL_0124;
					}
					IL_0124:
					num4 = num2;
					num = 1;
					break;
					IL_003c:
					num = 6;
					break;
				}
			}
		}

		internal static void Start(this LockStepComponent self)
		{
			Log.Info((string)(ZString.Format((string)("[PVP][LockStepComponent.Start], running:{0}"), ((((LockStepComponent)(self)).Running ? ((byte)1) : ((byte)0))) != 0)));
			((LockStepComponent)(self)).Running = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
		}

		internal static void Stop(this LockStepComponent self)
		{
			Log.Info((string)(ZString.Format((string)("[PVP][LockStepComponent.Stop], running:{0}"), ((((LockStepComponent)(self)).Running ? ((byte)1) : ((byte)0))) != 0)));
			((LockStepComponent)(self)).Running = (((byte)(0))) != 0;
		}

		internal static void OnGameEnd(this LockStepComponent self)
		{
			((LockStepComponent)(self)).Stop();
			self.m_RoundEnd = (byte)(1) != 0;
			self.m_BattleEnd = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			self.m_stopRecv = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			self.m_battleEndTicks = DateTime.Now.Ticks;
			((LockStepComponent)(self)).netTipsShow = (((byte)(0))) != 0;
		}

		private static void OnPreBattleEnd(this LockStepComponent self)
		{
			((BattleWorkerSession)(((LockStepComponent)(self)).WorkerSession)).RequestBattleStart();
		}

		internal static void SendRoundEndErrorHash(this LockStepComponent self, int roundtick)
		{
						goto __obf_state_32_default;
			__obf_state_32_default:
				if (self._battleEndErrHash == 0L)
				{
					goto __obf_state_32_1;
				}
				goto IL_001a;
			__obf_state_32_1:
				if (self._serVkeyHash != 0L)
				{
					goto IL_001a;
				}
				return;
			__obf_state_32_2:
				{
					int[] array = ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgs((3));
					array[ExprUtility.Multiply((-1691519837), (0))] = (int)(self._battleEndErrHash & (uint)-1);
					array[1] = (int)(ExprUtility.ShiftRightUn(((long)self._battleEndErrHash), (32)) & (uint)-1);
					array[2] = (int)ExprUtility.And(((long)self._serVkeyHash), ((uint)-1));
					((IBattleLockstepConnection)(self.Connection)).Send((((short)441)), (roundtick), (array));
					((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((array));
					return;
				}
			IL_001a:
				goto __obf_state_32_2;


		}

		internal static void OnVKeyPVPSyncError(this LockStepComponent self, Evt_PVPSaveTrack incident)
		{
			incident.record.frames = ((BattlePlayerComponent)(((Entity)(((LockStepComponent)(self)).BattleScene)).GetComponent<BattlePlayerComponent>())).CopyRecordFrames((incident.record.frameIndex));
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (incident));
			Log.Error((string)("战斗出现不同步！"));
		}

		internal static void LeaveBattle(this LockStepComponent self)
		{
			((IBattleLockstepConnection)(self.Connection)).Close();
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).ClientScene()), (default));
		}

		private unsafe static void ApplyWorkerBattleEnd(this LockStepComponent self, in BattleWorkerResult result)
		{
			Scene scene = ((LockStepComponent)(self)).BattleScene;
			self.m_blankFrameTick = (byte)(1) != 0;
			self._isOver = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			self._battleEndFrame = ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->PvpEndFrame;
			BattleLockstepDriver.SetWinGroup((Scene)(scene), (((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->PvpWinGroup));
			((LockStepComponent)(self)).SendRoundEndErrorHash((((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->PvpRoundTick));
			self.m_workerEndSent = (byte)(1) != 0;
			int[] array = new int[6];
			BattleSessionLoop.FillRoundEndArgs((array), (((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->PvpWinGroup), (self.Randomparam), (((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->PvpResultDigest), (self._battleEndFrame));
			BattleLockstepDriver.PostEndCommand((Scene)(scene), (403), (array));
			BattleLockstepDriver.PublishBattleRecord((Scene)(scene), (string)(null));
		}

		internal static void FallbackOrAbort(this LockStepComponent self, string reason)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					LockStepComponentSystem.SwitchToPVE((LockStepComponent)(self), (string)(reason));
					return;
				case 3:
					if (self.m_safeStop)
					{
						return;
					}
					num = (PvpFallbackSwitch.Enabled ? 0 : 2);
					break;
				default:
					if (((LockStepComponent)(self)).IsLocalFallback())
					{
						return;
					}
					num = 3;
					break;
				case 2:
					LockStepComponentSystem.AbortPvp((LockStepComponent)(self), (string)(reason), (string)(null));
					return;
				}
			}
		}

		internal static bool IsLocalFallback(this LockStepComponent self)
		{
			return ((BattleStateComponent)(self.battleStateComp)).ExecutionMode == (BattleExecutionMode)2;
		}

		private unsafe static void SwitchToPVE(this LockStepComponent self, string reason)
		{
			PvpBattleWorker pvpBattleWorker = default;
						goto __obf_state_33_default;
			__obf_state_33_3:
				self.m_stopRecv = (byte)(1) != 0;
				if (!self.DriverBound)
				{
					return;
				}
				goto __obf_state_33_0;
			__obf_state_33_4:
				((IBattleLockstepConnection)(self.Connection)).Close();
				goto IL_002a;
			__obf_state_33_2:
				if (!((PvpBattleWorker*)((nint)(&pvpBattleWorker)))->StopForFallback())
				{
					goto __obf_state_33_6;
				}
				goto IL_0078;
			__obf_state_33_default:
				pvpBattleWorker = new PvpBattleWorker(self);
				if (((PvpBattleWorker*)((nint)(&pvpBattleWorker)))->IsDriving)
				{
					goto __obf_state_33_2;
				}
				goto IL_0078;
			__obf_state_33_5:
				Log.Warning((string)(ZString.Format((string)("[PVP] SwitchToPVE, reason:{0}"), (string)(reason))));
				((BattleStateComponent)(self.battleStateComp)).ExecutionMode = (BattleExecutionMode)(2);
				if (self.Connection != null)
				{
					goto __obf_state_33_4;
				}
				goto IL_002a;
			__obf_state_33_6:
				Log.Error((string)("[PVP] SwitchToPVE: worker did not stop; staying on the worker path."));
				return;
			__obf_state_33_0:
				{
					FrameSyncDebug.EndRecording((((Entity)(((LockStepComponent)(self)).BattleScene)).GetComponent<BattlePlayerComponent>()));
					LockStepComponentSystem.ApplyFallbackToDriver((LockStepComponent)(self));
					return;
				}
			IL_002a:
				goto __obf_state_33_3;
			IL_0078:
				goto __obf_state_33_5;


		}

		private unsafe static void ApplyFallbackToDriver(this LockStepComponent self)
		{
			switch (0)
			{
			default:
			{
				Scene scene = ((LockStepComponent)(self)).BattleScene;
				BattleLockstepDriver.ResetFrameBuffer((Scene)(scene), (1));
				((SingleFrameFactory)(self.framefactory)).UnBuild();
				SingleFrameFactory framefactory = self.framefactory;
				SID sID = ((BattleStateComponent)(self.battleStateComp)).MyTeamSid;
				framefactory.m_playerId = ((SID*)((nint)(&sID)))->RoleIndex;
				List<(short, int[])>.Enumerator enumerator = self.pendingLocalVKeys.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_009d:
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
								goto end_IL_008c;
							}
							var (num2, array) = enumerator.Current;
							Log.Warning((string)(ZString.Format((string)("[PVP] SwitchToPVE replay pending vkey:{0}"), ((num2)))));
							((SingleFrameFactory)(self.framefactory)).InputVkey((num2), (array));
							((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((array));
							goto IL_009d;
							continue;
							end_IL_008c:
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
				num = 5;
				while (true)
				{
					switch (num)
					{
					case 3:
						((LockStepComponent)(self)).Start();
						goto IL_02ee;
					case 6:
						if (!((LockStepComponent)(self)).Running)
						{
							num = 3;
							continue;
						}
						goto IL_02ee;
					case 1:
					{
						Log.Info((string)("[PVP]SwitchToPVE OpEnd"));
						sID = ((BattleStateComponent)(self.battleStateComp)).MyTeamSid;
						ushort num3 = ((SID*)((nint)(&sID)))->RoleIndex;
						BattleLockstepDriver.ApplyOpEnd((Scene)(scene), (num3));
						return;
					}
					case 7:
						if (!BattleLockstepDriver.RoundBegin((Scene)(scene)))
						{
							num = 4;
							continue;
						}
						goto IL_0259;
					case 2:
						if (!BattleLockstepDriver.OpEnd((Scene)(scene)))
						{
							num = 1;
							continue;
						}
						return;
					case 0:
						if (BattleLockstepDriver.SendOpEnd((Scene)(scene)))
						{
							num = 2;
							continue;
						}
						return;
					case 4:
						{
							((LockStepComponent)(self)).OnInputVKey((new Evt_InputPlayerVKey
							{
								vkey = 402
							}));
							DateTime now = DateTime.Now;
							Log.Warning((string)(ZString.Format((string)("[PVP][Round] 退回本地补回合开始，未发给服务器 {0:00}:{1:00}:{2:00}.{3:000}"), (now.Hour), (now.Minute), (now.Second), (now.Millisecond))));
							goto IL_0259;
						}
						IL_02ee:
						num = 7;
						continue;
						IL_0259:
						num = 0;
						continue;
					}
					self.pendingLocalVKeys.Clear();
					((LockStepComponent)(self)).netTipsShow = (((byte)(0))) != 0;
					if (self.m_BattleEnd)
					{
						return;
					}
					num = 6;
				}
			}
			}
		}

		private static void AdvanceLocalFallback(this LockStepComponent self)
		{
			int num = 0;
			Scene scene = default;
			BattleWorkerSession battleWorkerSession = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					BattleLockstepDriver.RealStartBattle((Scene)(scene));
					((BattleWorkerSession)(battleWorkerSession)).ConfirmBattleStart();
					goto IL_0050;
				case 5:
					if (!((BattleWorkerSession)(battleWorkerSession)).BattleStarted)
					{
						num = 1;
						break;
					}
					goto IL_0050;
				case 4:
					LockStepComponentSystem.ReceiveLocalFrame((LockStepComponent)(self));
					if (!BattleLockstepDriver.ExecFrames((Scene)(scene)) && !EngineRuntime.Pause)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					BattleLockstepDriver.PreBattleTick((Scene)(scene));
					return;
				default:
					scene = ((LockStepComponent)(self)).BattleScene;
					battleWorkerSession = ((LockStepComponent)(self)).WorkerSession;
					num = ((!((BattleWorkerSession)(battleWorkerSession)).StartRequested) ? 4 : 5);
					break;
				case 3:
					{
						LockStepComponentSystem.TickLocalFallback((LockStepComponent)(self));
						return;
					}
					IL_0050:
					num = 3;
					break;
				}
			}
		}

		private static void TickLocalFallback(this LockStepComponent self)
		{
			BattleLockstepDriver.PlayerEnterFrame((Scene)(((LockStepComponent)(self)).BattleScene));
			LockStepComponentSystem.ReceiveLocalFrame((LockStepComponent)(self));
			BattleLockstepDriver.ExecFrames((Scene)(((LockStepComponent)(self)).BattleScene));
		}

		private static void ReceiveLocalFrame(this LockStepComponent self)
		{
			int num = 1;
			Scene scene = default;
			int num2 = default;
			SyncFrame syncFrame = default;
			while (true)
			{
				switch (num)
				{
				default:
					scene = ((LockStepComponent)(self)).BattleScene;
					num2 = BattleLockstepDriver.FallbackFrameIndex((Scene)(scene));
					syncFrame = ((SingleFrameFactory)(self.framefactory)).GetFrameAndTick((num2));
					if (syncFrame != null)
					{
						break;
					}
					return;
				case 0:
					syncFrame.frameId = num2;
					BattleLockstepDriver.InputFrame((Scene)(scene), (SyncFrame)(syncFrame), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				num = 0;
			}
		}

		private static void InputLocalVKey(this LockStepComponent self, short vkey, int[] args)
		{
			((SingleFrameFactory)(self.framefactory)).InputVkey((vkey), (args));
		}

		private static void RecordPendingVKey(this LockStepComponent self, short vkey, int[] args)
		{
			if (PvpFallbackSwitch.Enabled)
			{
				switch (0)
				{
				}
				self.pendingLocalVKeys.Add((vkey, ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgsClone((args))));
			}
		}

		private unsafe static void AckPendingVKeys(this LockStepComponent self, List<SyncFrame> frames)
		{
			int num = 0;
			object obj = default;
			SyncFrame current = default;
			SyncCmd current2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.pendingLocalVKeys.Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					SID sID = ((BattleStateComponent)(self.battleStateComp)).MyTeamSid;
					ushort num2 = ((SID*)((nint)(&sID)))->RoleIndex;
					List<SyncFrame>.Enumerator enumerator = frames.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							}
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (obj != null)
									{
										num = 2;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									obj = current?.cmdList;
									num = 1;
									continue;
								case 2:
								{
									List<SyncCmd>.Enumerator enumerator2 = current.cmdList.GetEnumerator();
									try
									{
										while (true)
										{
											IL_01f7:
											num = 2;
											while (true)
											{
												switch (num)
												{
												default:
													current2 = enumerator2.Current;
													if (current2.playerId == num2)
													{
														num = 8;
														continue;
													}
													break;
												case 0:
													if (num4 >= self.pendingLocalVKeys.Count)
													{
														goto IL_022a;
													}
													num = 6;
													continue;
												case 2:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_00d9;
													}
													num = 4;
													continue;
												case 6:
													num = ((self.pendingLocalVKeys[num4].vkey == current2.vkey) ? 1 : 5);
													continue;
												case 7:
													((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((self.pendingLocalVKeys[num3].args));
													Log.Error((string)(ZString.Concat((string)("RemoveVKey "), (string)(current2.vkey.ToString()))));
													self.pendingLocalVKeys.RemoveAt(num3);
													break;
												case 1:
													num3 = num4;
													goto IL_022a;
												case 5:
													num4 += ExprUtility.Xor((-2097817526), (-2097817525));
													goto IL_021e;
												case 8:
													num3 = -1;
													num4 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_021e;
												case 3:
													{
														if (num3 >= 0)
														{
															num = 7;
															continue;
														}
														break;
													}
													IL_021e:
													num = 0;
													continue;
													IL_022a:
													num = 3;
													continue;
												}
												goto IL_01f7;
												continue;
												end_IL_00d9:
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
				num = 1;
			}
		}

		internal static void AbortIfHostLost(this LockStepComponent self, bool duringStartup = false)
		{
			int num = 1;
			LockStepComponent lockStepComponent3 = default;
			object obj = default;
			LockStepComponent lockStepComponent2 = default;
			while (true)
			{
				LockStepComponent lockStepComponent;
				string text;
				switch (num)
				{
				case 2:
					LockStepComponentSystem.AbortPvp((LockStepComponent)(lockStepComponent3), (string)(obj), (string)(BattleSessionLoop.HostFailureText(((duringStartup ? ((byte)1) : ((byte)0))) != 0)));
					return;
				case 3:
					if (!duringStartup)
					{
						lockStepComponent2 = self;
						num = 5;
					}
					else
					{
						lockStepComponent2 = self;
						num = 0;
					}
					break;
				case 5:
					lockStepComponent = lockStepComponent2;
					text = "host_lost";
					goto IL_009e;
				case 4:
					if (!((LockStepComponent)(self)).IsLocalFallback())
					{
						num = 3;
						break;
					}
					return;
				default:
					if (!self.m_BattleEnd)
					{
						num = 4;
						break;
					}
					return;
				case 0:
					{
						lockStepComponent = lockStepComponent2;
						text = "host_start_failed";
						goto IL_009e;
					}
					IL_009e:
					obj = text;
					lockStepComponent3 = lockStepComponent;
					num = 2;
					break;
				}
			}
		}

		private static void AbortPvp(this LockStepComponent self, string reason, string message = null)
		{
			int num = 4;
			IBattleLockstepConnection battleLockstepConnection = default;
			Scene scene = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((IBattleLockstepConnection)(battleLockstepConnection)).Close();
					goto case 3;
				case 3:
					num = 2;
					break;
				default:
					if (!self.m_safeStop)
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					Log.Error((string)(ZString.Format((string)("[PVP] 帧同步无法继续，中止对局 reason:{0}"), (string)(reason))));
					self.m_safeStop = (byte)(1) != 0;
					((LockStepComponent)(self)).Stop();
					self.m_stopRecv = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					IBattleLockstepConnection connection = self.Connection;
					if (connection == null)
					{
						battleLockstepConnection = connection;
						num = 3;
					}
					else
					{
						battleLockstepConnection = connection;
						num = 0;
					}
					break;
				}
				case 2:
				{
					List<(short, int[])>.Enumerator enumerator = self.pendingLocalVKeys.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0119:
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
									goto end_IL_00e0;
								}
								int[] item = enumerator.Current.Item2;
								((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((item));
								goto IL_0119;
								continue;
								end_IL_00e0:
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
						Scene scene2;
						string text;
						switch (num)
						{
						case 1:
							scene2 = scene;
							text = LockStepComponentSystem.AbortReasonText((string)(reason));
							goto IL_01c8;
						default:
							self.pendingLocalVKeys.Clear();
							((LockStepComponent)(self)).netTipsShow = (((byte)(0))) != 0;
							scene2 = ((Entity)(self)).ClientScene();
							text = message;
							if (text == null)
							{
								obj = text;
								scene = scene2;
								num = 1;
								break;
							}
							goto IL_01c8;
						case 2:
							{
								BattleSessionLoop.ShowAbort((Scene)(scene), (string)(ZString.Concat((string)(obj), (string)("，对局已中止"))), (((byte)(0))) != 0);
								return;
							}
							IL_01c8:
							obj = text;
							scene = scene2;
							num = 2;
							break;
						}
					}
				}
				}
			}
		}

		private static string AbortReasonText(string reason)
		{
						goto __obf_state_34_default;
			__obf_state_34_0:
				if (reason == "wait_timeout")
				{
					return "等待对手加载超时";
				}
				goto __obf_state_34_1;
			__obf_state_34_1:
				if (reason == "offline")
				{
					return "对局已被服务器结束";
				}
				return "对战网络异常";
			__obf_state_34_default:
				if (!(reason == "timeout"))
				{
					goto __obf_state_34_2;
				}
				return "与对战服务器连接超时";
			__obf_state_34_2:
				if (!(reason == "unsync"))
				{
					goto __obf_state_34_0;
				}
				return "对战数据不同步";


		}

		internal static void OnWorkerAttached(this LockStepComponent self, BattleWorkerSession session)
		{
			int num = 1;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BattleWorldChannel)(battleWorldChannel)).ServerPacedDecision = (((byte)(1))) != 0;
					return;
				}
				((PvpWorkerState)(((LockStepComponent)(self)).WorkerState)).ResetForSession();
				((BattleWorkerSession)(session)).Pump = (VGame.Battle.Function.BattleWorkerPump)(new BattleWorkerPump(((BattleWorkerSession)(session)).Host, ((BattlePlayerComponent)(((BattleWorkerSession)(session)).Player)).FrameIndex, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, ((BattleWorkerSession)(session)).SessionId));
				battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(((BattlePlayerComponent)(((BattleWorkerSession)(session)).Player)).Context));
				if (battleWorldChannel != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		internal static void DisableWorker(this LockStepComponent self)
		{
			int num = 1;
			Scene scene = default;
			BattlePlayerComponent battlePlayerComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_0092;
				case 4:
					obj = ((Entity)(scene)).GetComponent<BattlePlayerComponent>();
					goto IL_0092;
				case 2:
					battlePlayerComponent = (BattlePlayerComponent)obj2;
					if (battlePlayerComponent != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					{
						((BattlePlayerComponent)(battlePlayerComponent)).Protocol.Settings.WorkerThreadRequested = (byte)(0) != 0;
						return;
					}
					IL_0092:
					obj2 = obj;
					num = 2;
					continue;
				}
				Scene scene2 = ((LockStepComponent)(self)).BattleScene;
				if (scene2 == null)
				{
					scene = scene2;
					num = 0;
				}
				else
				{
					scene = scene2;
					num = 4;
				}
			}
		}

		internal unsafe static void OnWorkerResult(this LockStepComponent self, BattleWorkerSession session, in BattleWorkerResult result)
		{
			Scene scene = default;
						goto __obf_state_35_default;
			__obf_state_35_6:
				LockStepComponentSystem.ApplyWorkerBattleEnd((LockStepComponent)(self), in *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result)));
				return;
			__obf_state_35_4:
				if (((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->HasSyncHash)
				{
					goto __obf_state_35_1;
				}
				goto IL_0108;
			__obf_state_35_1:
				BattleLockstepDriver.SendWorkerHash((Scene)(scene), (((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->FrameIndex), (((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->SyncHashLow), (((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->SyncHashHigh));
				goto IL_0108;
			__obf_state_35_3:
				if (!((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->HasSyncHash)
				{
					goto __obf_state_35_2;
				}
				goto IL_00a3;
			__obf_state_35_0:
				if (((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->HasPvpEnd)
				{
					goto __obf_state_35_5;
				}
				return;
			__obf_state_35_5:
				if (!((BattleWorkerSession)(session)).StopEntered)
				{
					goto __obf_state_35_7;
				}
				return;
			__obf_state_35_7:
				if (!self.m_workerEndSent)
				{
					goto __obf_state_35_6;
				}
				return;
			__obf_state_35_default:
				scene = ((LockStepComponent)(self)).BattleScene;
				if (((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->MarkSyncHashFrame)
				{
					goto __obf_state_35_3;
				}
				goto IL_00a3;
			__obf_state_35_2:
				{
					BattleLockstepDriver.NoteWorkerHashFrame((Scene)(scene), (((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->FrameIndex));
					goto IL_00a3;
				}
			IL_00a3:
				goto __obf_state_35_4;
			IL_0108:
				goto __obf_state_35_0;


		}

		internal static void SubmitWorkerFrames(this LockStepComponent self, BattleWorkerSession session)
		{
			BattlePlayerComponent battlePlayerComponent = ((BattleWorkerSession)(session)).Player;
			BattleWorkerPump battleWorkerPump = ((BattleWorkerSession)(session)).Pump;
			int num = ((VGame.Battle.Function.BattleWorkerPump)(battleWorkerPump)).LeadRoom((BattleExecutionContext)(((BattlePlayerComponent)(battlePlayerComponent)).Context));
			int num2 = BattleLockstepDriver.PlanWorkerTicks((Scene)(((LockStepComponent)(self)).BattleScene), (((VGame.Battle.Function.BattleWorkerPump)(battleWorkerPump)).NextFrame), (num));
			((VGame.Battle.Function.BattleWorkerPump)(battleWorkerPump)).Submit((IBattleFrameSource)(((BattlePlayerComponent)(battlePlayerComponent)).FrameBuffer), (num2), (2107430259 ^ 0x7D9CD543), (((num > 0) ? ((byte)1) : ((byte)0))) != 0, (null));
			((BattleWorkerSession)(session)).RunInlineWork();
		}
	}
}
