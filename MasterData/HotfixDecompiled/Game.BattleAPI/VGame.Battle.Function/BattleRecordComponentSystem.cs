namespace VGame.Battle.Function
{
	[FriendOf(typeof(BattleRecordComponent))]
	public static class BattleRecordComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_BattleRecordComponent_AwakeSystem : AwakeSystem<BattleRecordComponent>
		{
			protected override void Awake(BattleRecordComponent self)
			{
				BattleRecordComponentSystem.Awake((BattleRecordComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_BattleRecordComponent_DestroySystem : DestroySystem<BattleRecordComponent>
		{
			protected override void Destroy(BattleRecordComponent self)
			{
				BattleRecordComponentSystem.Destroy((BattleRecordComponent)(self));
			}
		}

		private const int MaxSubmitPerPump = 64;

		[EntitySystem]
		private static void Awake(this BattleRecordComponent self)
		{
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterLogicEvent((Action<Evt_BattleOperationReady>)(new Action<Evt_BattleOperationReady>(self.OnBattleOperationReady)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent<Evt_RealBattleStart>((System.Action)(new System.Action(self.OnPreBattleEnd)), (((byte)(0))) != 0);
			self.battlePlayerComp = ((Entity)(((Entity)(self)).Parent)).GetComponent<BattlePlayerComponent>();
			((BattleRecordComponent)(self)).WorkerState = (BattleRecordWorkerState)(new BattleRecordWorkerState());
			((BattleRecordComponent)(self)).WorkerSession = (BattleWorkerSession)(new BattleWorkerSession(new RecordWorkerMode(self)));
			((BattlePlayerComponent)(self.battlePlayerComp)).RegisterServerCommandCallback((406), (Action<int, int[], int>)(new Action<int, int[], int>(self.OnSyncOpEnd)));
			((BattlePlayerComponent)(self.battlePlayerComp)).RegisterServerCommandCallback((407), (Action<int, int[], int>)(new Action<int, int[], int>(self.OnSyncControllStart)));
			((BattlePlayerComponent)(self.battlePlayerComp)).RegisterServerCommandCallback((ExprUtility.Add((1638725381), (-1638724979))), (Action<int, int[], int>)(new Action<int, int[], int>(self.OnSyncRoundBegin2)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnPointEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnLogicPointEvent)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_RealBattleNeedPause>)(new Action<Evt_RealBattleNeedPause>(self.OnBattleNeedPause)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent<Evt_RealBattleNeedResume>((System.Action)(new System.Action(self.OnBattleNeedResume)), (((byte)(0))) != 0);
		}

		[EntitySystem]
		private unsafe static void Destroy(this BattleRecordComponent self)
		{
			BattleRecordWorker battleRecordWorker = new BattleRecordWorker(self);
			((BattleRecordWorker*)((nint)(&battleRecordWorker)))->Stop();
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterLogicEvent((Action<Evt_BattleOperationReady>)(new Action<Evt_BattleOperationReady>(self.OnBattleOperationReady)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent<Evt_RealBattleStart>((System.Action)(new System.Action(self.OnPreBattleEnd)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnPointEvent)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnLogicPointEvent)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_RealBattleNeedPause>)(new Action<Evt_RealBattleNeedPause>(self.OnBattleNeedPause)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent<Evt_RealBattleNeedResume>((System.Action)(new System.Action(self.OnBattleNeedResume)));
		}

		private static void OnPointEvent(this BattleRecordComponent self, Evt_PointEvent arg)
		{
						goto __obf_state_41_default;
			__obf_state_41_1:
				if (arg.EventID == BPDef.TimeOut)
				{
					goto IL_003b;
				}
				return;
			__obf_state_41_default:
				if (arg.EventID != BPDef.BattleEnd)
				{
					goto __obf_state_41_1;
				}
				goto IL_003b;
			__obf_state_41_2:
				{
					self._isOver = (byte)(1) != 0;
					self._battleEndFrame = ((BattlePlayerComponent)(self.battlePlayerComp)).RecordedEndFrame;
					self._battleLimitFrame = self._battleEndFrame;
					((BattlePlayerComponent)(self.battlePlayerComp)).winGroup = (arg.TeamId);
					Log.Info((string)(ZString.Concat((string)("hash: "), (((BattlePlayerComponent)(self.battlePlayerComp)).EndHash))));
					return;
				}
			IL_003b:
				goto __obf_state_41_2;


		}

		private static void OnLogicPointEvent(this BattleRecordComponent self, Evt_PointEvent arg)
		{
						goto __obf_state_42_default;
			__obf_state_42_default:
				if (arg.EventID != BPDef.BattleEnd)
				{
					goto __obf_state_42_3;
				}
				goto IL_005c;
			__obf_state_42_6:
				BattleRecordComponentSystem.LogFrameHashDivergence((BattleRecordComponent)(self));
				return;
			__obf_state_42_0:
				Log.Error((string)(ZString.Format((string)("回放在第 {0} 帧结算，录像末帧为 {1}"), (((BattlePlayerComponent)(self.battlePlayerComp)).FrameIndex), (((BattleRecordComponent)(self)).LastRecordedFrame))));
				goto IL_0110;
			__obf_state_42_2:
				if (((BattlePlayerComponent)(self.battlePlayerComp)).FrameIndex != ((BattleRecordComponent)(self)).LastRecordedFrame)
				{
					goto __obf_state_42_0;
				}
				goto IL_0110;
			__obf_state_42_5:
				if (!self.dungeonRecord.PlayUntilSettlement)
				{
					goto __obf_state_42_2;
				}
				goto IL_0110;
			__obf_state_42_1:
				if (((BattleRecordComponent)(self)).Running)
				{
					goto __obf_state_42_5;
				}
				goto IL_0110;
			__obf_state_42_3:
				{
					if (arg.EventID == BPDef.TimeOut)
					{
						goto IL_005c;
					}
					return;
				}
			IL_005c:
				goto __obf_state_42_1;
			IL_0110:
				goto __obf_state_42_6;


		}

		private static void LogFrameHashDivergence(this BattleRecordComponent self)
		{
			int num = 5;
			List<DungeonFrameHash> list = default;
			DungeonRecord dungeonRecord2 = default;
			object obj4 = default;
			int num13 = default;
			int num11 = default;
			int num9 = default;
			int num7 = default;
			object obj3 = default;
			IReadOnlyList<DungeonFrameHash> readOnlyList = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				object obj5;
				switch (num)
				{
				case 3:
					obj5 = null;
					goto IL_0086;
				case 1:
					if (list.Count == 0)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					obj5 = dungeonRecord2.frameHashes;
					goto IL_0086;
				default:
				{
					DungeonRecord dungeonRecord = self.dungeonRecord;
					if (dungeonRecord == null)
					{
						dungeonRecord2 = dungeonRecord;
						num = 3;
					}
					else
					{
						dungeonRecord2 = dungeonRecord;
						num = 0;
					}
					break;
				}
				case 4:
					list = (List<DungeonFrameHash>)obj4;
					if (list != null)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					{
						BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
						try
						{
							num = 3;
							while (true)
							{
								object obj2;
								int num6;
								int num8;
								int num10;
								int num12;
								switch (num)
								{
								case 2:
								{
									DungeonFrameHash dungeonFrameHash = list[num13];
									int num14 = num13;
									int frameId = dungeonFrameHash.frameId;
									int point = dungeonFrameHash.point;
									if (num13 <= 0)
									{
										num11 = point;
										num9 = frameId;
										num7 = num14;
										obj3 = "录像回放分叉：第 {0} 条，帧 {1}，节点 {2}，上一条对得上的帧 {3}";
										num = 0;
									}
									else
									{
										num11 = point;
										num9 = frameId;
										num7 = num14;
										obj3 = "录像回放分叉：第 {0} 条，帧 {1}，节点 {2}，上一条对得上的帧 {3}";
										num = 5;
									}
									break;
								}
								case 0:
									obj2 = obj3;
									num6 = num7;
									num8 = num9;
									num10 = num11;
									num12 = -1;
									goto IL_024f;
								case 4:
									if (num13 < readOnlyList.Count)
									{
										num = 7;
										break;
									}
									goto IL_0185;
								case 7:
									Log.Warning((string)(ZString.Concat((string)("录像缺少后续哈希，首个缺失帧 "), (readOnlyList[num13].frameId))));
									return;
								default:
									readOnlyList = ((BattlePlayerComponent)(self.battlePlayerComp)).GetFrameHashes();
									num13 = BattleUtil.CountMatchedFrameHashes((IReadOnlyList<DungeonFrameHash>)(list), (IReadOnlyList<DungeonFrameHash>)(readOnlyList));
									num = ((num13 == list.Count) ? 8 : 2);
									break;
								case 8:
									if (self.dungeonRecord.winGroup >= 0)
									{
										num = 4;
										break;
									}
									goto IL_0185;
								case 6:
									Log.Info((string)(ZString.Concat((string)("frame hash match: "), (num13))));
									return;
								case 5:
									obj2 = obj3;
									num6 = num7;
									num8 = num9;
									num10 = num11;
									num12 = list[num13 - (1)].frameId;
									goto IL_024f;
								case 1:
									{
										Log.Error((string)(ZString.Format((string)(obj), (num2), (num3), (num4), (num5))));
										return;
									}
									IL_0185:
									num = 6;
									break;
									IL_024f:
									num5 = num12;
									num4 = num10;
									num3 = num8;
									num2 = num6;
									obj = obj2;
									num = 1;
									break;
								}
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
					}
					IL_0086:
					obj4 = obj5;
					num = 4;
					break;
				}
			}
		}

		private static void OnBattleOperationReady(this BattleRecordComponent self, Evt_BattleOperationReady _)
		{
			BattleRecordComponentSystem.CompleteOperationEnd((BattleRecordComponent)(self));
		}

		private static void OnBattleNeedPause(this BattleRecordComponent self, Evt_RealBattleNeedPause args)
		{
			((BattleWorldChannel)(BattleWorldChannel.Find((BattleExecutionContext)(((BattlePlayerComponent)(self.battlePlayerComp)).Context)))).SetExternalPaused((((byte)(1))) != 0, ((args.PauseSnapshotUpdates ? ((byte)1) : ((byte)0))) != 0);
			((BattleRecordComponent)(self)).ExternalPauseCamera = (((byte)ExprUtility.Or((((BattleRecordComponent)(self)).ExternalPauseCamera ? 1 : 0), (args.PauseCamera ? 1 : 0)))) != 0;
			((BattleRecordComponent)(self)).NotifyExternalPause();
		}

		private static void OnBattleNeedResume(this BattleRecordComponent self)
		{
						goto __obf_state_43_default;
			__obf_state_43_1:
				if (((BattleWorkerSession)(((BattleRecordComponent)(self)).WorkerSession)).Attached)
				{
					goto __obf_state_43_0;
				}
				goto IL_0029;
			__obf_state_43_0:
				((BattleRecordComponent)(self)).WorkerState.LastFixedPulse = ((BattleClock)(((BattleExecutionContext)(((BattlePlayerComponent)(self.battlePlayerComp)).Context)).Clock)).MainFixedPulseIndex;
				((BattleRecordComponent)(self)).WorkerState.PendingFrames = 0;
				goto IL_0029;
			__obf_state_43_default:
				if (((BattleRecordComponent)(self)).ExternalPaused)
				{
					goto __obf_state_43_1;
				}
				goto IL_0029;
			__obf_state_43_2:
				{
					((BattleWorldChannel)(BattleWorldChannel.Find((BattleExecutionContext)(((BattlePlayerComponent)(self.battlePlayerComp)).Context)))).SetExternalPaused((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((BattleRecordComponent)(self)).ExternalPauseCamera = (((byte)(0))) != 0;
					((BattleRecordComponent)(self)).NotifyExternalPause();
					return;
				}
			IL_0029:
				goto __obf_state_43_2;


		}

		internal static void NotifyExternalPause(this BattleRecordComponent self)
		{
			int num = 0;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					flag = ((BattleRecordComponent)(self)).ExternalPaused;
					if (flag == self.ExternalPauseNotified)
					{
						return;
					}
					break;
				case 1:
					self.ExternalPauseNotified = flag;
					BattlePlaybackGate.NotifyViewPause((Scene)(((Entity)(self)).CurrentScene()), ((flag ? ((byte)1) : ((byte)0))) != 0, ((((BattleRecordComponent)(self)).ExternalPauseCamera ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private static void OnSyncOpEnd(this BattleRecordComponent self, int vkey, int[] arg, int playerID)
		{
			BattleRecordComponentSystem.CompleteOperationEnd((BattleRecordComponent)(self));
		}

		private unsafe static void CompleteOperationEnd(this BattleRecordComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattlePlayerComponent)(((BattleRecordComponent)(self)).BattlePlayerComp)).OpEnd)
					{
						return;
					}
					break;
				case 0:
				{
					Log.Info((string)("BattleRecordComponent.OnOpEnd replay alignment complete"));
					((BattlePlayerComponent)(((BattleRecordComponent)(self)).BattlePlayerComp)).OpEnd = (((byte)(1))) != 0;
					((HashSet<int>)(((BattlePlayerComponent)(((BattleRecordComponent)(self)).BattlePlayerComp)).PlayerSet)).Clear();
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).CurrentScene();
					Evt_BattleOpRunStart evt_BattleOpRunStart = default;
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_BattleOpRunStart*)((UIntPtr)(&evt_BattleOpRunStart)));
					return;
				}
				}
				num = 0;
			}
		}

		private static void OnPreBattleEnd(this BattleRecordComponent self)
		{
			((BattleWorkerSession)(((BattleRecordComponent)(self)).WorkerSession)).RequestBattleStart();
		}

		internal static void SetRecord(this BattleRecordComponent self, DungeonRecord record)
		{
			self.dungeonRecord = record;
			self.FrameSource = new BattleRecordFrameSource(record.framelst, ((BattleRecordComponent)(self)).LastRecordedFrame);
		}

		internal static void PerformRealStartBattle(this BattleRecordComponent self)
		{
			BattleSessionLoop.RealStartBattle((Scene)(((Entity)(self)).DomainScene()));
			BattleRecordFrameSource.ApplyOpening((BattlePlayerComponent)(self.battlePlayerComp), (DungeonRecord)(self.dungeonRecord));
		}

		internal unsafe static void Stop(this BattleRecordComponent self)
		{
			Log.Info((string)(ZString.Format((string)("[PVP][BattleRecordComponent.Stop], running:{0}"), ((((BattleRecordComponent)(self)).Running ? ((byte)1) : ((byte)0))) != 0)));
			((BattleRecordComponent)(self)).Running = (((byte)(0))) != 0;
			BattleRecordWorker battleRecordWorker = new BattleRecordWorker(self);
			((BattleRecordWorker*)((nint)(&battleRecordWorker)))->Stop();
		}

		private static void FinishPlayback(this BattleRecordComponent self)
		{
						goto __obf_state_44_default;
			__obf_state_44_1:
				if (!((BattlePlayerComponent)(self.battlePlayerComp)).HasEndHash)
				{
					goto __obf_state_44_3;
				}
				goto IL_0055;
			__obf_state_44_default:
				if (((BattleRecordComponent)(self)).Running)
				{
					goto __obf_state_44_1;
				}
				goto IL_0055;
			__obf_state_44_4:
				UIHelper.ShowTips((string)(ZString.Format((string)("已播到录像末尾（第 {0} 帧）"), (((BattleRecordComponent)(self)).LastRecordedFrame))), (TipsMode)(0), (0));
				goto IL_0055;
			__obf_state_44_3:
				FrameSyncDebug.EndRecording((self.battlePlayerComp));
				if (self.dungeonRecord.winGroup < 0)
				{
					goto __obf_state_44_4;
				}
				goto IL_0055;
			__obf_state_44_2:
				{
					((BattleRecordComponent)(self)).Running = (((byte)(0))) != 0;
					return;
				}
			IL_0055:
				goto __obf_state_44_2;


		}

		private static void OnSyncRoundBegin2(this BattleRecordComponent self, int vkey, int[] arg, int playerID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					Log.Info((string)(ZString.Format((string)("BattleRecordComponent.OnSyncRoundBegin2 R_FSP PVP_ROUND_BEGIN, roundBegin:{0}"), ((((BattlePlayerComponent)(((BattleRecordComponent)(self)).BattlePlayerComp)).RoundBegin ? ((byte)1) : ((byte)0))) != 0)));
					if (((BattlePlayerComponent)(((BattleRecordComponent)(self)).BattlePlayerComp)).RoundBegin)
					{
						return;
					}
					break;
				case 1:
					((BattlePlayerComponent)(((BattleRecordComponent)(self)).BattlePlayerComp)).RoundBegin = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					BattlePlayerComponentSystem.RoundBegin((BattlePlayerComponent)(((BattleRecordComponent)(self)).BattlePlayerComp), (vkey), (arg), (playerID));
					return;
				}
				num = 1;
			}
		}

		private static void OnSyncControllStart(this BattleRecordComponent self, int vkey, int[] arg, int playerID)
		{
			((BattlePlayerComponent)(self.battlePlayerComp)).OpStart((vkey), (arg), (playerID));
		}

		private static void OnSyncBattleEnd(this BattleRecordComponent self, int vkey, int[] arg, int playerID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					Log.Info((string)("BattleRecordComponent.OnSyncBattleEnd R_FSP PVP_BATTLE_END"));
					if (!((BattlePlayerComponent)(((BattleRecordComponent)(self)).BattlePlayerComp)).IsRoundBegin)
					{
						return;
					}
					break;
				case 1:
					((BattlePlayerComponent)(((BattleRecordComponent)(self)).BattlePlayerComp)).IsRoundBegin = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((BattleRecordComponent)(self)).Stop();
					self.m_RoundEnd = (byte)(1) != 0;
					self.m_BattleEnd = (byte)(1) != 0;
					self.m_battleEndTicks = DateTime.Now.Ticks;
					return;
				}
				num = 1;
			}
		}

		internal static bool IsWorkerReady(this BattleRecordComponent self)
		{
			return self.dungeonRecord != null;
		}

		internal static void AdvanceWorkerOpening(this BattleRecordComponent self, BattleWorkerSession session)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a3;
				default:
					((BattleRecordComponent)(self)).NotifyExternalPause();
					num = (((BattleRecordComponent)(self)).Running ? 1 : 0);
					break;
				case 1:
					num3 = (((((BattleFrameMode)(1)).Frozen(((((BattleRecordComponent)(self)).ExternalPaused ? ((byte)1) : ((byte)0))) != 0, ((((Entity)(self)).IsBattlePaused() ? ((byte)1) : ((byte)0))) != 0) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00a3;
				case 3:
					{
						bool flag = (byte)num2 != 0;
						((BattleWorkerSession)(session)).AdvanceOpening(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00a3:
					num2 = num3;
					num = 3;
					break;
				}
			}
		}

		internal static void OnWorkerAttached(this BattleRecordComponent self, BattleWorkerSession session)
		{
			BattleRecordWorkerState battleRecordWorkerState = ((BattleRecordComponent)(self)).WorkerState;
			battleRecordWorkerState.CompleteSubmitted = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			battleRecordWorkerState.PendingFrames = 0;
			((BattleWorkerSession)(session)).Pump = (VGame.Battle.Function.BattleWorkerPump)(new BattleWorkerPump(((BattleWorkerSession)(session)).Host, ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0, ((BattleWorkerSession)(session)).SessionId));
			Log.Info((string)(ZString.Concat((string)("Battle offline replay started. rdHash="), (self.dungeonRecord.hash_code), (string)(" seed="), (self.dungeonRecord.seed), (string)(" lastFrame="), (((BattleRecordComponent)(self)).LastRecordedFrame))));
		}

		internal unsafe static void OnWorkerResult(this BattleRecordComponent self, BattleWorkerSession session, in BattleWorkerResult result)
		{
			int num = 7;
			BattleWorldChannel battleWorldChannel2 = default;
			BattlePlayerComponent battlePlayerComponent2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					((BattleWorldChannel)(battleWorldChannel2)).NoteLogicFinished();
					goto case 6;
				case 4:
				{
					BattlePlayerComponent battlePlayerComponent = ((BattleWorkerSession)(session)).Player;
					if (battlePlayerComponent == null)
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 5;
					}
					else
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 0;
					}
					break;
				}
				case 0:
					obj = ((BattlePlayerComponent)(battlePlayerComponent2)).Context;
					goto IL_00b6;
				case 6:
					num = 1;
					break;
				default:
					if (((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->Kind == (BattleWorkerResultKind)3)
					{
						num = 4;
						break;
					}
					return;
				case 2:
				{
					BattleWorldChannel battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(obj2));
					if (battleWorldChannel == null)
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 6;
					}
					else
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 3;
					}
					break;
				}
				case 5:
					obj = null;
					goto IL_00b6;
				case 1:
					{
						((BattleRecordComponent)(self)).TryFinishPresentedBattle();
						return;
					}
					IL_00b6:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}

		internal static void SubmitWorkerFrames(this BattleRecordComponent self, BattleWorkerSession session)
		{
			int num = 2;
			BattleWorkerPump battleWorkerPump = default;
			int num3 = default;
			BattlePlayerComponent battlePlayerComponent = default;
			BattleRecordWorkerState battleRecordWorkerState = default;
			long num4 = default;
			BattleWorldChannel battleWorldChannel = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					battleWorkerPump = ((BattleWorkerSession)(session)).Pump;
					num3 = ((VGame.Battle.Function.BattleWorkerPump)(battleWorkerPump)).LeadRoom((BattleExecutionContext)(((BattlePlayerComponent)(battlePlayerComponent)).Context));
					num = ((num3 != 2147483647) ? 7 : 4);
					break;
				case 5:
				{
					((BattleRecordComponent)(self)).NotifyExternalPause();
					battleRecordWorkerState = ((BattleRecordComponent)(self)).WorkerState;
					long num5 = ((BattleClock)(((BattleExecutionContext)(((BattlePlayerComponent)(battlePlayerComponent)).Context)).Clock)).MainFixedPulseIndex;
					num4 = num5 - battleRecordWorkerState.LastFixedPulse;
					battleRecordWorkerState.LastFixedPulse = num5;
					num = (((BattleFrameMode)(1)).Frozen(((((BattleRecordComponent)(self)).ExternalPaused ? ((byte)1) : ((byte)0))) != 0, ((((BattleExecutionContext)(((BattlePlayerComponent)(battlePlayerComponent)).Context)).IsPaused ? ((byte)1) : ((byte)0))) != 0) ? 0 : 3);
					break;
				}
				case 4:
				{
					BattleRecordWorkerState battleRecordWorkerState2 = battleRecordWorkerState;
					battleRecordWorkerState2.PendingFrames = ExprUtility.Add((battleRecordWorkerState2.PendingFrames), (num4));
					goto IL_02e0;
				}
				case 9:
					if (((BattleWorldChannel)(battleWorldChannel)).LogicFinished)
					{
						num = 12;
						break;
					}
					goto IL_0222;
				case 0:
					battleRecordWorkerState.PendingFrames = 0;
					return;
				case 12:
					if (((BattleWorldChannel)(battleWorldChannel)).DelayTicks > 0)
					{
						num = 14;
						break;
					}
					goto IL_0222;
				case 6:
					if (!battleRecordWorkerState.CompleteSubmitted)
					{
						num = 1;
						break;
					}
					goto IL_031d;
				case 14:
					((BattleRecordComponent)(self)).TryFinishPresentedBattle();
					return;
				case 1:
					battleRecordWorkerState.CompleteSubmitted = ((VGame.Battle.Function.BattleWorkerPump)(battleWorkerPump)).TrySubmitComplete((((BattleRecordComponent)(self)).LastRecordedFrame));
					goto IL_031d;
				default:
					battlePlayerComponent = ((BattleWorkerSession)(session)).Player;
					battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(((BattlePlayerComponent)(battlePlayerComponent)).Context));
					if (battleWorldChannel != null)
					{
						num = 9;
						break;
					}
					goto IL_0222;
				case 11:
					battleRecordWorkerState.PendingFrames -= ((VGame.Battle.Function.BattleWorkerPump)(battleWorkerPump)).Submit((IBattleFrameSource)(self.FrameSource), (num2), (num2), (((byte)(0))) != 0, (((BattleRecordComponent)(self)).LastRecordedFrame));
					goto IL_0329;
				case 7:
					battleRecordWorkerState.PendingFrames = Math.Min(num3, ExprUtility.Add((battleRecordWorkerState.PendingFrames), (num4 * ExprUtility.Add((2018297415), (-2018297411)))));
					goto IL_02e0;
				case 13:
					if (((VGame.Battle.Function.BattleWorkerPump)(battleWorkerPump)).NextFrame > ((BattleRecordComponent)(self)).LastRecordedFrame)
					{
						num = 6;
						break;
					}
					goto IL_031d;
				case 10:
					num2 = (int)Math.Min(battleRecordWorkerState.PendingFrames, 64);
					if (num2 > 0)
					{
						num = 11;
						break;
					}
					goto IL_0329;
				case 8:
					{
						((BattleWorkerSession)(session)).RunInlineWork();
						return;
					}
					IL_0222:
					num = 5;
					break;
					IL_0329:
					num = 13;
					break;
					IL_02e0:
					num = 10;
					break;
					IL_031d:
					num = 8;
					break;
				}
			}
		}

		internal static void TryFinishPresentedBattle(this BattleRecordComponent self)
		{
			int num = 0;
			BattleWorldChannel battleWorldChannel = default;
			BattlePlayerComponent battlePlayerComponent = default;
			object obj2 = default;
			BattleWorkerSession battleWorkerSession = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					if (!((BattleWorldChannel)(battleWorldChannel)).TearDownAllowed())
					{
						return;
					}
					goto IL_0074;
				case 7:
					if (((BattleWorldChannel)(battleWorldChannel)).LogicFinished)
					{
						num = 1;
						continue;
					}
					goto IL_00fb;
				case 5:
					((BattleWorldChannel)(battleWorldChannel)).AcceptStragglerBatch();
					goto IL_00fb;
				case 1:
					if (((BattleWorldChannel)(battleWorldChannel)).DelayTicks > 0)
					{
						num = 5;
						continue;
					}
					goto IL_00fb;
				case 8:
					obj = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					goto IL_0126;
				case 6:
					battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(obj2));
					if (battleWorldChannel != null)
					{
						num = 7;
						continue;
					}
					goto IL_00fb;
				case 2:
					obj = null;
					goto IL_0126;
				case 4:
					{
						BattleRecordComponentSystem.FinishPlayback((BattleRecordComponent)(self));
						((BattleWorkerSession)(battleWorkerSession)).Stop((((byte)(1))) != 0, (((byte)(1))) != 0);
						return;
					}
					IL_00fb:
					if (battleWorldChannel != null)
					{
						num = 3;
						continue;
					}
					goto IL_0074;
					IL_0126:
					obj2 = obj;
					num = 6;
					continue;
					IL_0074:
					num = 4;
					continue;
				}
				battleWorkerSession = ((BattleRecordComponent)(self)).WorkerSession;
				BattlePlayerComponent battlePlayerComponent2 = ((BattleWorkerSession)(battleWorkerSession)).Player;
				if (battlePlayerComponent2 == null)
				{
					battlePlayerComponent = battlePlayerComponent2;
					num = 2;
				}
				else
				{
					battlePlayerComponent = battlePlayerComponent2;
					num = 8;
				}
			}
		}
	}
}
