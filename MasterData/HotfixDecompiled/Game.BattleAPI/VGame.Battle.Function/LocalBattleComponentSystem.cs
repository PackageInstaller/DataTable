namespace VGame.Battle.Function
{
	[LogTrackIgnore]
	[FriendOf(typeof(LocalBattleComponent))]
	[FriendOf(typeof(BattlePlayerComponent))]
	public static class LocalBattleComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_LocalBattleComponent_AwakeSystem : AwakeSystem<LocalBattleComponent>
		{
			protected override void Awake(LocalBattleComponent self)
			{
				LocalBattleComponentSystem.Awake((LocalBattleComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_LocalBattleComponent_DestroySystem : DestroySystem<LocalBattleComponent>
		{
			protected override void Destroy(LocalBattleComponent self)
			{
				LocalBattleComponentSystem.Destroy((LocalBattleComponent)(self));
			}
		}

		private const int PeriodicRecordSaveFrames = 1200;

		[EntitySystem]
		private static void Awake(this LocalBattleComponent self)
		{
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent<Evt_RealBattleStart>((System.Action)(new System.Action(self.OnPreBattleEnd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterLogicEvent<Evt_RealBattleEnd>((System.Action)(new System.Action(self.OnLogicBattleEnd)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_RealBattleNeedPause>)(new Action<Evt_RealBattleNeedPause>(self.OnBattleNeedPause)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent<Evt_RealBattleNeedResume>((System.Action)(new System.Action(self.OnBattleNeedResume)), (((byte)(0))) != 0);
			self.battlePlayerComp = ((Entity)(((Entity)(self)).Parent)).GetComponent<BattlePlayerComponent>();
			((LocalBattleComponent)(self)).WorkerState = (LocalBattleWorkerState)(new LocalBattleWorkerState());
			((LocalBattleComponent)(self)).WorkerSession = (BattleWorkerSession)(new BattleWorkerSession(new LocalWorkerMode(self)));
			((BattlePlayerComponent)(self.battlePlayerComp)).RecordStepCompleted = (Action<int>)(new Action<int>(self.OnRecordStepCompleted));
			((BattlePlayerComponent)(self.battlePlayerComp)).RecordInputProcessed = (Action<int>)(new Action<int>(self.OnAfterProcessVKey));
			((BattlePlayerComponent)(self.battlePlayerComp)).RegisterServerCommandCallback((406), (Action<int, int[], int>)(new Action<int, int[], int>(self.OnOpEnd)));
			((BattlePlayerComponent)(self.battlePlayerComp)).RegisterServerCommandCallback((407), (Action<int, int[], int>)(new Action<int, int[], int>(self.OnSyncControlStart)));
			((BattlePlayerComponent)(self.battlePlayerComp)).RegisterServerCommandCallback((402), (Action<int, int[], int>)(new Action<int, int[], int>(self.OnSyncRoundBegin2)));
			((BattlePlayerComponent)(self.battlePlayerComp)).RegisterServerCommandCallback((403), (Action<int, int[], int>)(new Action<int, int[], int>(self.OnSyncRoundEnd)));
			((BattlePlayerComponent)(self.battlePlayerComp)).RegisterServerCommandCallback((404), (Action<int, int[], int>)(new Action<int, int[], int>(self.OnSyncBattleEnd)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterLogicEvent((Action<Evt_BattleOperationReady>)(new Action<Evt_BattleOperationReady>(self.OnBattleOperationReady)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnPointEvent)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnLogicPointEvent)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnLogicPointEventFirst)), (((byte)(1))) != 0);
			self._paramHash = (ulong)(0);
			((BattlePlayerComponent)(self.battlePlayerComp)).SetEnableRecordFrames((((byte)(1))) != 0);
		}

		[EntitySystem]
		private static void Destroy(this LocalBattleComponent self)
		{
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent<Evt_RealBattleStart>((System.Action)(new System.Action(self.OnPreBattleEnd)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterLogicEvent<Evt_RealBattleEnd>((System.Action)(new System.Action(self.OnLogicBattleEnd)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_RealBattleNeedPause>)(new Action<Evt_RealBattleNeedPause>(self.OnBattleNeedPause)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent<Evt_RealBattleNeedResume>((System.Action)(new System.Action(self.OnBattleNeedResume)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterLogicEvent((Action<Evt_BattleOperationReady>)(new Action<Evt_BattleOperationReady>(self.OnBattleOperationReady)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnPointEvent)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnLogicPointEvent)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnLogicPointEventFirst)));
			LocalBattleComponentSystem.ReleaseLiveHoldAfterLoading((LocalBattleComponent)(self), (((byte)(0))) != 0);
			((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).Stop((((byte)(1))) != 0, (((byte)(1))) != 0);
			((BattlePlayerComponent)(self.battlePlayerComp)).RecordStepCompleted = (Action<int>)(null);
			((BattlePlayerComponent)(self.battlePlayerComp)).RecordInputProcessed = (Action<int>)(null);
			((LocalBattleComponent)(self)).DropAllTriggerAI();
		}

		internal static void HoldLiveUntilLoadingClosed(this LocalBattleComponent self)
		{
			int num = 5;
			Scene scene2 = default;
			SceneComponent sceneComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = ((Entity)(scene2)).GetComponent<SceneComponent>();
					goto IL_00a4;
				case 1:
					obj2 = null;
					goto IL_00a4;
				default:
					if (self.HoldLiveAfterCatchUp)
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					Scene scene = ((Entity)(self)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 1;
					}
					else
					{
						scene2 = scene;
						num = 2;
					}
					break;
				}
				case 4:
					if (!sceneComponent.IsLoading)
					{
						return;
					}
					num = 3;
					break;
				case 6:
					sceneComponent = (SceneComponent)obj;
					if (sceneComponent != null)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					{
						self.HoldLiveAfterCatchUp = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<EVT_HideLoading>)(new Action<EVT_HideLoading>(self.OnEntryLoadingClosed)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((LocalBattleComponent)(self)).PushLivePauseToHost();
						((LocalBattleComponent)(self)).NotifyExternalPause((((byte)(0))) != 0);
						return;
					}
					IL_00a4:
					obj = obj2;
					num = 6;
					break;
				}
			}
		}

		private static void OnEntryLoadingClosed(this LocalBattleComponent self, EVT_HideLoading evt)
		{
			LocalBattleComponentSystem.ReleaseLiveHoldAfterLoading((LocalBattleComponent)(self), (((byte)(1))) != 0);
		}

		private static void ReleaseLiveHoldAfterLoading(this LocalBattleComponent self, bool resume)
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			Scene scene2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<EVT_HideLoading>)(new Action<EVT_HideLoading>(self.OnEntryLoadingClosed)));
					goto case 1;
				case 6:
				{
					self.HoldLiveAfterCatchUp = (byte)(0) != 0;
					Scene scene = ((Entity)(self)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 5;
					}
					else
					{
						scene2 = scene;
						num = 2;
					}
					break;
				}
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(scene2)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 1;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 4;
					}
					break;
				}
				case 1:
				case 5:
					if (!resume)
					{
						return;
					}
					num = 0;
					break;
				default:
					if (self.HoldLiveAfterCatchUp)
					{
						num = 6;
						break;
					}
					return;
				case 0:
					((LocalBattleComponent)(self)).PushLivePauseToHost();
					((LocalBattleComponent)(self)).NotifyExternalPause((((byte)(0))) != 0);
					LocalBattleComponentSystem.StartPresentationAfterCatchUp((LocalBattleComponent)(self));
					return;
				}
			}
		}

		internal static bool LiveAdvancePaused(this LocalBattleComponent self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return self.HoldLiveAfterCatchUp;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((!((LocalBattleComponent)(self)).ExternalPaused) ? 1 : 0);
			}
		}

		internal static void PushLivePauseToHost(this LocalBattleComponent self)
		{
			int num = 0;
			IBattleThreadHost battleThreadHost = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((IBattleThreadHost)(battleThreadHost)).SetExternalPaused(((((LocalBattleComponent)(self)).LiveAdvancePaused() ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				IBattleThreadHost battleThreadHost2 = ((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).Host;
				if (battleThreadHost2 == null)
				{
					battleThreadHost = battleThreadHost2;
					num = 1;
				}
				else
				{
					battleThreadHost = battleThreadHost2;
					num = 2;
				}
			}
		}

		private static void OnPreBattleEnd(this LocalBattleComponent self)
		{
			int num = 2;
			SingleFrameFactory singleFrameFactory3 = default;
			List<TeamEntity> list = default;
			SingleFrameFactory singleFrameFactory = default;
			int playerId = default;
			while (true)
			{
				SingleFrameFactory singleFrameFactory4;
				SingleFrameFactory singleFrameFactory2;
				int num2;
				switch (num)
				{
				default:
					if (!((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).RequestBattleStart())
					{
						return;
					}
					num = 1;
					break;
				case 5:
					singleFrameFactory4 = singleFrameFactory3;
					if (list[0] == null)
					{
						goto IL_00ee;
					}
					singleFrameFactory3 = singleFrameFactory4;
					num = 0;
					break;
				case 1:
					list = ((TeamComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<TeamComponent>())).TeamList;
					singleFrameFactory4 = self.m_framefactory;
					if (list.Count > 0)
					{
						singleFrameFactory3 = singleFrameFactory4;
						num = 5;
						break;
					}
					goto IL_00ee;
				case 4:
					singleFrameFactory2 = singleFrameFactory3;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0106;
				case 0:
					singleFrameFactory2 = singleFrameFactory3;
					num2 = ((TeamEntity)(list[0])).TeamId;
					goto IL_0106;
				case 3:
					{
						singleFrameFactory.m_playerId = playerId;
						return;
					}
					IL_0106:
					playerId = num2;
					singleFrameFactory = singleFrameFactory2;
					num = 3;
					break;
					IL_00ee:
					singleFrameFactory3 = singleFrameFactory4;
					num = 4;
					break;
				}
			}
		}

		private static void OnLogicBattleEnd(this LocalBattleComponent self)
		{
			int num = 1;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((BattleWorldChannel)(battleWorldChannel)).EndCatchUp();
					return;
				}
				BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(((BattlePlayerComponent)(self.battlePlayerComp)).Context));
				if (battleWorldChannel2 == null)
				{
					battleWorldChannel = battleWorldChannel2;
					num = 0;
				}
				else
				{
					battleWorldChannel = battleWorldChannel2;
					num = 2;
				}
			}
		}

		private static void OnBattleNeedPause(this LocalBattleComponent self, Evt_RealBattleNeedPause args)
		{
			((BattleWorldChannel)(BattleWorldChannel.Find((BattleExecutionContext)(((BattlePlayerComponent)(self.battlePlayerComp)).Context)))).SetExternalPaused((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((args.PauseSnapshotUpdates ? ((byte)1) : ((byte)0))) != 0);
			((LocalBattleComponent)(self)).PushLivePauseToHost();
			((LocalBattleComponent)(self)).NotifyExternalPause(((args.PauseCamera ? ((byte)1) : ((byte)0))) != 0);
		}

		private static void OnBattleNeedResume(this LocalBattleComponent self)
		{
			((BattleWorldChannel)(BattleWorldChannel.Find((BattleExecutionContext)(((BattlePlayerComponent)(self.battlePlayerComp)).Context)))).SetExternalPaused((((byte)(0))) != 0, (((byte)(0))) != 0);
			((LocalBattleComponent)(self)).PushLivePauseToHost();
			((LocalBattleComponent)(self)).NotifyExternalPause((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private static void OnBattleOperationReady(this LocalBattleComponent self, Evt_BattleOperationReady _)
		{
			int num = 1;
			LocalBattleComponent localBattleComponent3 = default;
			int num5 = default;
			object obj3 = default;
			int playerId = default;
			LocalBattleComponent localBattleComponent = default;
			int num2 = default;
			object obj = default;
			int num3 = default;
			while (true)
			{
				LocalBattleComponent localBattleComponent2;
				int num4;
				object obj2;
				int num6;
				switch (num)
				{
				case 2:
					localBattleComponent2 = localBattleComponent3;
					num4 = num5;
					obj2 = obj3;
					num6 = 1;
					goto IL_006e;
				case 0:
					localBattleComponent2 = localBattleComponent3;
					num4 = num5;
					obj2 = obj3;
					num6 = playerId;
					goto IL_006e;
				case 3:
					{
						LocalBattleComponentSystem.OnOpEnd((LocalBattleComponent)(localBattleComponent), (num2), ((int[])obj), (num3));
						return;
					}
					IL_006e:
					num3 = num6;
					obj = obj2;
					num2 = num4;
					localBattleComponent = localBattleComponent2;
					num = 3;
					continue;
				}
				playerId = self.m_framefactory.m_playerId;
				int num7 = 406;
				if (playerId == 0)
				{
					obj3 = null;
					num5 = num7;
					localBattleComponent3 = self;
					num = 2;
				}
				else
				{
					obj3 = null;
					num5 = num7;
					localBattleComponent3 = self;
					num = 0;
				}
			}
		}

		internal unsafe static void OnInputVKey(this LocalBattleComponent self, Evt_InputPlayerVKey arg)
		{
			int num = 2;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					flag = (byte)num3 != 0;
					if (arg.vkey != 406)
					{
						num = 3;
						break;
					}
					goto IL_0071;
				default:
					num = ((!((BattlePlayerComponent)(self.battlePlayerComp)).ControlBegin) ? 1 : 5);
					break;
				case 1:
					num2 = (((BattleWorkerSnapshot*)((nint)Unsafe.AsPointer(ref self.battlePlayerComp.PublishedWorkerSnapshot)))->ControlBegin ? 1 : 0);
					goto IL_0249;
				case 5:
					num2 = 1;
					goto IL_0249;
				case 7:
				{
					TSVector tSVector = (arg.vector) * ((FP)(10000));
					tSVector.x = (FP)(((FP*)((nint)(&tSVector.x)))->AsInt());
					tSVector.y = (FP)(((FP*)((nint)(&tSVector.y)))->AsInt());
					tSVector.z = (FP)(((FP*)((nint)(&tSVector.z)))->AsInt());
					int vkey = arg.vkey;
					int[] array = new int[3];
					array[0] = ((FP*)((nint)(&tSVector.x)))->AsInt();
					array[1] = ((FP*)((nint)(&tSVector.y)))->AsInt();
					array[2] = ((FP*)((nint)(&tSVector.z)))->AsInt();
					((LocalBattleComponent)(self)).InputVKey((vkey), (array));
					return;
				}
				case 4:
					Log.Warning((string)(ZString.Format((string)("[Tactic][Drop] 尚未开始控制，丢弃指令 vkey={0}"), (arg.vkey))));
					return;
				case 6:
					if (VKeyDef.IsTacticChange((arg.vkey)))
					{
						num = 4;
						break;
					}
					return;
				case 9:
					num = ((arg.vkey != 18) ? 0 : 7);
					break;
				case 3:
					if (arg.vkey != (407) && !flag)
					{
						num = 6;
						break;
					}
					goto IL_0071;
				case 0:
					{
						((LocalBattleComponent)(self)).InputVKey((arg.vkey), (arg.args));
						return;
					}
					IL_0249:
					num3 = num2;
					num = 8;
					break;
					IL_0071:
					num = 9;
					break;
				}
			}
		}

		private static void OnAfterProcessVKey(this LocalBattleComponent self, int vkey)
		{
						goto __obf_state_14_default;
			__obf_state_14_default:
				if (vkey != ExprUtility.Add((-2060908889), (2060908989)))
				{
					goto __obf_state_14_0;
				}
				goto IL_0047;
			__obf_state_14_0:
				if (vkey != 101)
				{
					goto __obf_state_14_2;
				}
				goto IL_0047;
			__obf_state_14_2:
				if (vkey == 105)
				{
					goto IL_0047;
				}
				return;
			__obf_state_14_1:
				{
					self.RecordSavePending = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
			IL_0047:
				goto __obf_state_14_1;


		}

		private static void OnLogicPointEvent(this LocalBattleComponent self, Evt_PointEvent arg)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					self.RecordSavePending = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 1:
					if (arg.EventID == BPDef.TimeOut)
					{
						goto IL_003d;
					}
					return;
				default:
					num = ((arg.EventID == BPDef.RoundEndEvtID) ? 3 : 2);
					break;
				case 2:
					if (arg.EventID != BPDef.BattleEnd)
					{
						num = 1;
						break;
					}
					goto IL_003d;
				case 0:
					{
						LocalBattleComponentSystem.QueueRecordSave((LocalBattleComponent)(self), (arg.TeamId), (((byte)(1))) != 0);
						return;
					}
					IL_003d:
					num = 0;
					break;
				}
			}
		}

		private static void OnLogicPointEventFirst(this LocalBattleComponent self, Evt_PointEvent arg)
		{
			int num = 3;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BattleWorldChannel)(battleWorldChannel)).EndCatchUp();
					return;
				case 4:
				{
					BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(((BattlePlayerComponent)(self.battlePlayerComp)).Context));
					if (battleWorldChannel2 == null)
					{
						battleWorldChannel = battleWorldChannel2;
						num = 2;
					}
					else
					{
						battleWorldChannel = battleWorldChannel2;
						num = 0;
					}
					break;
				}
				default:
					if (arg.EventID != BPDef.BattleEnd)
					{
						num = 1;
						break;
					}
					goto IL_006c;
				case 1:
					if (arg.EventID == BPDef.TimeOut)
					{
						goto IL_006c;
					}
					return;
				case 2:
					return;
					IL_006c:
					num = 4;
					break;
				}
			}
		}

		private static void OnRecordStepCompleted(this LocalBattleComponent self, int frameIndex)
		{
						goto __obf_state_15_default;
			__obf_state_15_0:
				if (self.LogicStarted)
				{
					goto __obf_state_15_2;
				}
				return;
			__obf_state_15_default:
				if (!self.RecordSavePending)
				{
					goto __obf_state_15_0;
				}
				goto IL_003a;
			__obf_state_15_2:
				if (ExprUtility.Subtract((frameIndex), (self.LastRecordSaveFrame)) >= 1200)
				{
					goto IL_003a;
				}
				return;
			__obf_state_15_1:
				{
					LocalBattleComponentSystem.QueueRecordSave((LocalBattleComponent)(self), (((BattlePlayerComponent)(self.battlePlayerComp)).winGroup), (((byte)(0))) != 0);
					return;
				}
			IL_003a:
				goto __obf_state_15_1;


		}

		private static void QueueRecordSave(this LocalBattleComponent self, int winGroup, bool final = false)
		{
			BattleRecordSnapshot battleRecordSnapshot = default;
						goto __obf_state_16_default;
			__obf_state_16_2:
				((LocalBattleComponent)(self)).SaveRecord((BattleRecordSnapshot)(battleRecordSnapshot));
				return;
			__obf_state_16_1:
				if (!self.simulating || final)
				{
					goto __obf_state_16_0;
				}
				return;
			__obf_state_16_default:
				self.RecordSavePending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if (self.RecordClosed)
				{
					return;
				}
				goto __obf_state_16_1;
			__obf_state_16_3:
				battleRecordSnapshot = ((BattlePlayerComponent)(self.battlePlayerComp)).CaptureRecordSnapshot((winGroup));
				battleRecordSnapshot.isFinal = final;
				self.LastRecordSaveFrame = battleRecordSnapshot.frameIndex;
				if (!((LocalBattleComponent)(self)).TryDeferRecordSave((BattleRecordSnapshot)(battleRecordSnapshot)))
				{
					goto __obf_state_16_2;
				}
				return;
			__obf_state_16_0:
				self.RecordClosed = final;
				if (((BattlePlayerComponent)(self.battlePlayerComp)).FrameIndex >= self.LastRecordSaveFrame)
				{
					goto __obf_state_16_3;
				}
				return;


		}

		internal static void InputVKey(this LocalBattleComponent self, int vkey, int[] args)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.simulating)
					{
						return;
					}
					break;
				case 0:
					((SingleFrameFactory)(self.m_framefactory)).InputVkey((vkey), (args));
					return;
				}
				num = 0;
			}
		}

		internal static bool SubmitBattleTestInput(this LocalBattleComponent self, int teamId, EInputKey key, EBattleTestInputAction action, long runId, int sequence)
		{
			int num = 4;
			TeamComponent teamComponent2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					obj2 = ((TeamComponent)(teamComponent2)).GetTeamByTeamID((teamId));
					goto IL_012c;
				case 9:
					obj2 = null;
					goto IL_012c;
				case 6:
					return (byte)(0) != 0;
				default:
					if (!self.simulating)
					{
						num = 0;
						break;
					}
					goto IL_0070;
				case 0:
					if (BattleTestRuntimeContext.IsActiveRun((runId)) && key != EInputKey.None)
					{
						num = 7;
						break;
					}
					goto IL_0070;
				case 2:
					num = ((obj == null) ? 6 : 5);
					break;
				case 3:
				{
					TeamComponent teamComponent = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<TeamComponent>();
					if (teamComponent == null)
					{
						teamComponent2 = teamComponent;
						num = 9;
					}
					else
					{
						teamComponent2 = teamComponent;
						num = 8;
					}
					break;
				}
				case 7:
					if (Enum.IsDefined(typeof(EBattleTestInputAction), action))
					{
						num = 3;
						break;
					}
					goto IL_0070;
				case 5:
					{
						int[] array = ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgs((5));
						array[0] = (int)key;
						array[1] = (int)action;
						array[2] = (int)runId;
						array[3] = (int)(runId >> 32);
						array[4] = sequence;
						((SingleFrameFactory)(self.m_framefactory)).InputVkey((ExprUtility.Add((446772154), (-446770153))), (array), (teamId));
						((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((array));
						return (byte)(1) != 0;
					}
					IL_0070:
					num = 1;
					break;
					IL_012c:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		private static void OnPointEvent(this LocalBattleComponent self, Evt_PointEvent arg)
		{
						goto __obf_state_17_default;
			__obf_state_17_2:
				self.simulating = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if (self._tcs != null)
				{
					goto __obf_state_17_0;
				}
				goto IL_0112;
			__obf_state_17_3:
				{
					self._isOver = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					BattlePlayerComponent battlePlayerComp = self.battlePlayerComp;
					((BattlePlayerComponent)(battlePlayerComp)).winGroup = (arg.TeamId);
					int[] array = ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgs((6));
					BattleSessionLoop.FillRoundEndArgs((array), (arg.TeamId), (self.Randomparam), (((BattlePlayerComponent)(battlePlayerComp)).EndHash), (((BattlePlayerComponent)(battlePlayerComp)).RecordedEndFrame));
					((LocalBattleComponent)(self)).InputVKey((403), (array));
					((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((array));
					return;
				}
			__obf_state_17_default:
				if (arg.EventID != BPDef.BattleEnd)
				{
					goto __obf_state_17_6;
				}
				goto IL_0057;
			__obf_state_17_5:
				((LocalBattleComponent)(self)).SimulateFinish = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				goto IL_005f;
			__obf_state_17_1:
				if (self.simulating)
				{
					goto __obf_state_17_5;
				}
				goto IL_005f;
			__obf_state_17_6:
				if (arg.EventID == BPDef.TimeOut)
				{
					goto IL_0057;
				}
				return;
			__obf_state_17_0:
				{
					((ETTask)(self._tcs)).SetResult();
					self._tcs = null;
					goto IL_0112;
				}
			IL_005f:
				goto __obf_state_17_2;
			IL_0112:
				goto __obf_state_17_3;
			IL_0057:
				goto __obf_state_17_1;


		}

		internal static void Start(this LocalBattleComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((LocalBattleWorkerState)(((LocalBattleComponent)(self)).WorkerState)).RequestRoundBegin();
					return;
				case 2:
					((LocalBattleComponent)(self)).InputVKey((402), (null));
					return;
				}
				Log.Info((string)(ZString.Format((string)("[PVP][LocalBattleComponent.Start], running:{0}"), ((((LocalBattleComponent)(self)).Running ? ((byte)1) : ((byte)0))) != 0)));
				((LocalBattleComponent)(self)).Running = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				num = ((!ThreadBoundary.IsHostWorkerThread()) ? 2 : 1);
			}
		}

		internal static void Simulate(this LocalBattleComponent self, DungeonRecord record)
		{
			int num = 4;
			BattleWorldChannel battleWorldChannel2 = default;
			SyncFrame syncFrame = default;
			DungeonSyncFrame current = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((BattleWorldChannel)(battleWorldChannel2)).BeginCatchUp();
					goto case 0;
				default:
					Log.Info((string)(ZString.Format((string)("[PVP][LocalBattleComponent.Start], catch up:{0}"), ((((LocalBattleComponent)(self)).Running ? ((byte)1) : ((byte)0))) != 0)));
					num = ((record == null) ? 2 : 5);
					break;
				case 0:
					num = 1;
					break;
				case 3:
					((ETTask)(self._tcs)).SetResult();
					self._tcs = null;
					goto IL_003c;
				case 5:
				{
					((LocalBattleComponent)(self)).Running = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					self.simulating = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					self.LastRecordSaveFrame = record.currentFrame;
					self.CatchUpStartStamp = Stopwatch.GetTimestamp();
					self.CatchUpStartFrame = ((BattlePlayerComponent)(self.battlePlayerComp)).FrameIndex;
					self.CatchUpLogicStamp = ExprUtility.Multiply((-1691519837), (0));
					self.CatchUpRounds = 0;
					BattleWorldChannel battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(((BattlePlayerComponent)(self.battlePlayerComp)).Context));
					if (battleWorldChannel == null)
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 0;
					}
					else
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 7;
					}
					break;
				}
				case 2:
					if (self._tcs != null)
					{
						num = 3;
						break;
					}
					goto IL_003c;
				case 6:
					((LocalBattleComponent)(self)).Start();
					return;
				case 1:
					{
						((LocalBattleComponent)(self)).CatchUpInputs = (BattleRecordFrameSource)(new BattleRecordFrameSource(record.framelst, record.currentFrame));
						List<DungeonSyncFrame>.Enumerator enumerator = record.framelst.GetEnumerator();
						try
						{
							while (true)
							{
								IL_023d:
								num = 5;
								while (true)
								{
									switch (num)
									{
									case 1:
										((BattlePlayerComponent)(self.battlePlayerComp)).InputFrameData((SyncFrame)(syncFrame), (((byte)(0))) != 0);
										break;
									case 3:
										num = ((current.frameId != 0) ? 1 : 0);
										continue;
									case 5:
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										goto end_IL_01d8;
									case 2:
										((BattlePlayerComponent)(self.battlePlayerComp)).CaptureInput((SyncFrame)(syncFrame), (current.frameId), (((byte)(1))) != 0);
										break;
									case 0:
										((BattlePlayerComponent)(self.battlePlayerComp)).RecordInputFrame((SyncFrame)(syncFrame), (0));
										BattleLockstepExecutor.Apply((BattlePlayerComponent)(self.battlePlayerComp), (SyncFrame)(syncFrame));
										break;
									default:
										current = enumerator.Current;
										syncFrame = BattleRecordFrameSource.Restore((DungeonSyncFrame)(current));
										num = ((!current.duringPause) ? 3 : 2);
										continue;
									}
									goto IL_023d;
									continue;
									end_IL_01d8:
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
						((PVPFrameBuffer)(((BattlePlayerComponent)(self.battlePlayerComp)).FrameBuffer)).SetMaxClientFrameIndex((record.currentFrame));
						return;
					}
					IL_003c:
					num = 6;
					break;
				}
			}
		}

		private static void StartPresentationAfterCatchUp(this LocalBattleComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.HoldLiveAfterCatchUp)
					{
						return;
					}
					break;
				case 0:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_SimulateEnd
					{
						dungeonRecord = ((BattleStateComponent)(((LocalBattleComponent)(self)).BattleStateComp)).DungeonRecord
					}));
					return;
				}
				num = 0;
			}
		}

		internal static void FinishCatchUpOnWorker(this LocalBattleComponent self)
		{
			int num = 2;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BattleWorldChannel)(battleWorldChannel)).EndCatchUp();
					goto case 1;
				case 1:
					num = 3;
					continue;
				case 3:
					((LocalBattleWorkerState)(((LocalBattleComponent)(self)).WorkerState)).MarkCatchUpEnded();
					return;
				}
				long frequency = Stopwatch.Frequency;
				long num2 = ExprUtility.Divide(((Stopwatch.GetTimestamp() - self.CatchUpStartStamp) * ExprUtility.Multiply((654786763), (-1431824712))), (frequency));
				long num3 = self.CatchUpLogicStamp * (1000) / frequency;
				Log.Info((string)(ZString.Format((string)("追帧结束，当前帧: {0}，追了 {1} 帧，耗时 {2} 毫秒，其中跑逻辑 {3} 毫秒，共 {4} 轮"), (((BattlePlayerComponent)(self.battlePlayerComp)).FrameIndex), (((BattlePlayerComponent)(self.battlePlayerComp)).FrameIndex - self.CatchUpStartFrame), (num2), (num3), (self.CatchUpRounds))));
				self.RecordSavePending = (byte)(0) != 0;
				self.simulating = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((LocalBattleComponent)(self)).SimulateFinish = (((byte)(1))) != 0;
				((LocalBattleComponent)(self)).CatchUpInputs = (BattleRecordFrameSource)(null);
				BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(((BattlePlayerComponent)(self.battlePlayerComp)).Context));
				if (battleWorldChannel2 == null)
				{
					battleWorldChannel = battleWorldChannel2;
					num = 1;
				}
				else
				{
					battleWorldChannel = battleWorldChannel2;
					num = 0;
				}
			}
		}

		internal static void SettleWorkerCatchUp(this LocalBattleComponent self)
		{
			LocalBattleWorkerState localBattleWorkerState = default;
						goto __obf_state_18_default;
			__obf_state_18_1:
				LocalBattleComponentSystem.CompleteCatchUpWait((LocalBattleComponent)(self));
				return;
			__obf_state_18_0:
				localBattleWorkerState.CatchUpSettled = (byte)(1) != 0;
				((LocalBattleComponent)(self)).HoldLiveUntilLoadingClosed();
				((LocalBattleWorkerState)(localBattleWorkerState)).TakeCatchUpEnded();
				LocalBattleComponentSystem.StartPresentationAfterCatchUp((LocalBattleComponent)(self));
				goto IL_002b;
			__obf_state_18_3:
				if (localBattleWorkerState.CatchUpSettled)
				{
					goto __obf_state_18_1;
				}
				return;
			__obf_state_18_default:
				{
					localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
					if (((LocalBattleWorkerState)(localBattleWorkerState)).CatchUpEndPending)
					{
						goto __obf_state_18_0;
					}
					goto IL_002b;
				}
			IL_002b:
				goto __obf_state_18_3;


		}

		private static void CompleteCatchUpWait(this LocalBattleComponent self)
		{
			int num = 1;
			ETTask eTTask = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((ETTask)(eTTask)).SetResult();
					return;
				}
				ETTask tcs = self._tcs;
				self._tcs = null;
				if (tcs == null)
				{
					eTTask = tcs;
					num = 2;
				}
				else
				{
					eTTask = tcs;
					num = 0;
				}
			}
		}

		internal static ETTask WaitCatchUpFrames(this LocalBattleComponent self)
		{
			BattleStateComponent battleStateComponent = default;
						goto __obf_state_19_default;
			__obf_state_19_3:
				if (((BattleStateComponent)(battleStateComponent)).IsDungeonRecordBrokenOrTooLong())
				{
					goto IL_0050;
				}
				goto __obf_state_19_0;
			__obf_state_19_2:
				if (((BattleStateComponent)(battleStateComponent)).IsSimulateMode())
				{
					goto __obf_state_19_3;
				}
				goto IL_0050;
			__obf_state_19_1:
				return ETTask.CompletedTask;
			__obf_state_19_default:
				battleStateComponent = ((LocalBattleComponent)(self)).BattleStateComp;
				if (!((LocalBattleComponent)(self)).WorkerState.CatchUpSettled)
				{
					goto __obf_state_19_2;
				}
				goto IL_0050;
			__obf_state_19_0:
				{
					self._tcs = ETTask.Create((((byte)(0))) != 0);
					return self._tcs;
				}
			IL_0050:
				goto __obf_state_19_1;


		}

		internal static void Stop(this LocalBattleComponent self)
		{
			Log.Info((string)(ZString.Format((string)("[PVP][LocalBattleComponent.Stop], running:{0}"), ((((LocalBattleComponent)(self)).Running ? ((byte)1) : ((byte)0))) != 0)));
			((LocalBattleComponent)(self)).Running = (((byte)(0))) != 0;
		}

		private unsafe static void OnOpEnd(this LocalBattleComponent self, int vkey, int[] arg, int playerID)
		{
			int num = 3;
			BattleWorldChannel battleWorldChannel2 = default;
			int num8 = default;
			Scene scene9 = default;
			int num7 = default;
			int num3 = default;
			Scene scene7 = default;
			TeamComponent teamComponent4 = default;
			TeamEntity teamEntity3 = default;
			Scene scene2 = default;
			Scene scene4 = default;
			TeamComponent teamComponent2 = default;
			int num4 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				int num9;
				Scene scene6;
				TeamComponent teamComponent3;
				int num5;
				Scene scene;
				int num2;
				switch (num)
				{
				case 12:
					num9 = ((((BattleWorldChannel)(battleWorldChannel2)).DelayTicks > 0) ? 1 : 0);
					goto IL_02f0;
				case 1:
					if (num8 != 0)
					{
						num = 5;
						break;
					}
					goto IL_0265;
				case 2:
				{
					Scene scene8 = scene9;
					int num6 = num7;
					BattleDirectInputSystem.PostTeamKey((Scene)(scene8), (num3), (EInputKey)(ExprUtility.Multiply((868736453), (2025853738))), (((byte)(1))) != 0, (((byte)(1))) != 0, (0), (((byte)(1))) != 0);
					BattleDirectInputSystem.PostTeamKey((Scene)(scene8), (num6), (EInputKey)(ExprUtility.Multiply((83852859), (1658391011))), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				case 11:
					scene6 = scene7;
					teamComponent3 = teamComponent4;
					num5 = ((TeamEntity)(teamEntity3)).TeamId;
					goto IL_031f;
				case 10:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene5 = ((Entity)(self)).CurrentScene();
					Evt_BattleOpRunStart evt_BattleOpRunStart = default;
					evt_BattleOpRunStart = evt_BattleOpRunStart;
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene5), in *(Evt_BattleOpRunStart*)((UIntPtr)(&evt_BattleOpRunStart)));
					return;
				}
				case 13:
					scene6 = scene7;
					teamComponent3 = teamComponent4;
					num5 = 0;
					goto IL_031f;
				case 9:
					((HashSet<int>)(((BattlePlayerComponent)(self.battlePlayerComp)).PlayerSet)).Clear();
					if (!self.LogicStarted)
					{
						num = 8;
						break;
					}
					goto IL_0265;
				default:
					Log.Info((string)("LocalBattleComponent.OnOpEnd R_FSP PVP_OPEND"));
					((HashSet<int>)(((BattlePlayerComponent)(self.battlePlayerComp)).PlayerSet)).Add((playerID));
					if (((HashSet<int>)(((BattlePlayerComponent)(self.battlePlayerComp)).PlayerSet)).Count >= ((BattleStateComponent)(((LocalBattleComponent)(self)).BattleStateComp)).PlayerCount)
					{
						num = 9;
						break;
					}
					return;
				case 6:
					num9 = 0;
					goto IL_02f0;
				case 5:
				{
					Scene scene10 = ((Entity)(self)).DomainScene();
					TeamComponent teamComponent5 = ((Entity)(scene10)).GetComponent<TeamComponent>();
					TeamEntity teamEntity4 = BattleLocalTeams.Mine((TeamComponent)(teamComponent5));
					if (teamEntity4 == null)
					{
						teamEntity3 = teamEntity4;
						teamComponent4 = teamComponent5;
						scene7 = scene10;
						num = 13;
					}
					else
					{
						teamEntity3 = teamEntity4;
						teamComponent4 = teamComponent5;
						scene7 = scene10;
						num = 11;
					}
					break;
				}
				case 7:
					scene = scene2;
					num2 = 0;
					goto IL_034e;
				case 8:
				{
					BattleWorldChannel battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(((BattlePlayerComponent)(self.battlePlayerComp)).Context));
					if (battleWorldChannel == null)
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 6;
					}
					else
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 12;
					}
					break;
				}
				case 4:
				{
					Scene scene3 = scene4;
					TeamComponent teamComponent = teamComponent2;
					num3 = num4;
					TeamEntity teamEntity2 = BattleLocalTeams.Opponent((TeamComponent)(teamComponent));
					if (teamEntity2 == null)
					{
						teamEntity = teamEntity2;
						scene2 = scene3;
						num = 7;
					}
					else
					{
						teamEntity = teamEntity2;
						scene2 = scene3;
						num = 0;
					}
					break;
				}
				case 0:
					{
						scene = scene2;
						num2 = ((TeamEntity)(teamEntity)).TeamId;
						goto IL_034e;
					}
					IL_031f:
					num4 = num5;
					teamComponent2 = teamComponent3;
					scene4 = scene6;
					num = 4;
					break;
					IL_034e:
					num7 = num2;
					scene9 = scene;
					num = 2;
					break;
					IL_02f0:
					num8 = num9;
					num = 1;
					break;
					IL_0265:
					num = 10;
					break;
				}
			}
		}

		private static void OnSyncControlStart(this LocalBattleComponent self, int vkey, int[] arg, int playerID)
		{
			((BattlePlayerComponent)(self.battlePlayerComp)).OpStart((vkey), (arg), (playerID));
		}

		private static void OnSyncRoundBegin2(this LocalBattleComponent self, int vkey, int[] arg, int playerID)
		{
			int num = 3;
			LocalBattleComponent localBattleComponent2 = default;
			LocalBattleComponent localBattleComponent4 = default;
			int check_num = default;
			while (true)
			{
				LocalBattleComponent localBattleComponent3;
				int num2;
				LocalBattleComponent localBattleComponent;
				switch (num)
				{
				case 6:
					localBattleComponent3 = localBattleComponent2;
					num2 = arg[0];
					goto IL_0152;
				case 1:
					((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).RequestControlStart();
					return;
				case 2:
					localBattleComponent3 = localBattleComponent2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0152;
				case 5:
					localBattleComponent4.m_check_num = check_num;
					self.Randomparam = self.m_check_num;
					BattlePlayerComponentSystem.RoundBegin((BattlePlayerComponent)(self.battlePlayerComp), (vkey), (arg), (playerID));
					if (!self.simulating)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					((BattlePlayerComponent)(self.battlePlayerComp)).RoundBegin = (((byte)(1))) != 0;
					localBattleComponent = self;
					if (arg != null)
					{
						localBattleComponent2 = localBattleComponent;
						num = 4;
						break;
					}
					goto IL_013a;
				default:
					Log.Info((string)(ZString.Format((string)("LocalBattleComponent.OnSyncRoundBegin2 R_FSP PVP_ROUND_BEGIN, roundBegin:{0}"), ((((BattlePlayerComponent)(self.battlePlayerComp)).RoundBegin ? ((byte)1) : ((byte)0))) != 0)));
					if (!((BattlePlayerComponent)(self.battlePlayerComp)).RoundBegin)
					{
						num = 0;
						break;
					}
					return;
				case 4:
					{
						localBattleComponent = localBattleComponent2;
						if (arg.Length == 0)
						{
							goto IL_013a;
						}
						localBattleComponent2 = localBattleComponent;
						num = 6;
						break;
					}
					IL_013a:
					localBattleComponent2 = localBattleComponent;
					num = 2;
					break;
					IL_0152:
					check_num = num2;
					localBattleComponent4 = localBattleComponent3;
					num = 5;
					break;
				}
			}
		}

		private static void OnSyncRoundEnd(this LocalBattleComponent self, int vkey, int[] arg, int playerID)
		{
			int num = 3;
			int num2 = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					if (num2 == 0)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					num3 = 0;
					goto IL_0084;
				case 4:
					num3 = (((BattleExecutionContext)(battleExecutionContext)).WorkerThreadActive ? 1 : 0);
					goto IL_0084;
				case 1:
					{
						((LocalBattleComponent)(self)).InputVKey((404), (null));
						return;
					}
					IL_0084:
					num2 = num3;
					num = 2;
					continue;
				}
				Log.Info((string)("LocalBattleComponent.OnSyncRoundEnd R_FSP PVP_ROUND_END"));
				BattleExecutionContext battleExecutionContext2 = BattleExecutionContext.Current;
				if (battleExecutionContext2 == null)
				{
					battleExecutionContext = battleExecutionContext2;
					num = 0;
				}
				else
				{
					battleExecutionContext = battleExecutionContext2;
					num = 4;
				}
			}
		}

		private static void OnSyncBattleEnd(this LocalBattleComponent self, int vkey, int[] arg, int playerID)
		{
			int num = 2;
			BattleExecutionContext battleExecutionContext = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					Log.Info((string)("LocalBattleComponent.OnSyncBattleEnd R_FSP PVP_BATTLE_END"));
					if (!((BattlePlayerComponent)(self.battlePlayerComp)).RoundBegin)
					{
						return;
					}
					num = 4;
					break;
				case 4:
				{
					BattleExecutionContext battleExecutionContext2 = ((BattlePlayerComponent)(self.battlePlayerComp)).Context;
					if (battleExecutionContext2 == null)
					{
						battleExecutionContext = battleExecutionContext2;
						num = 1;
					}
					else
					{
						battleExecutionContext = battleExecutionContext2;
						num = 0;
					}
					break;
				}
				case 1:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00bd;
				case 0:
					num3 = (((BattleExecutionContext)(battleExecutionContext)).WorkerThreadActive ? 1 : 0);
					goto IL_00bd;
				case 5:
					if (num2 == 0)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					{
						((BattlePlayerComponent)(self.battlePlayerComp)).RoundBegin = (((byte)(0))) != 0;
						((LocalBattleComponent)(self)).Stop();
						((LocalBattleComponent)(self)).EndAndResetAll();
						self.m_battleEndTicks = DateTime.Now.Ticks;
						return;
					}
					IL_00bd:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}

		internal static void ChangeTacticStart(this LocalBattleComponent self, int changeType, int timeoutMS, int changeIndex)
		{
			Log.Info((string)(ZString.Format((string)("LocalBattleComponent PVP_CHANGE_TACTIC_START, type: {0}, timeout: {1}, index: {2}"), (changeType), (timeoutMS), (changeIndex))));
			int[] array = ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgs((3));
			array[ExprUtility.Multiply((-1691519837), (0))] = changeType;
			array[1] = timeoutMS;
			array[2] = changeIndex;
			((LocalBattleComponent)(self)).InputVKey((ExprUtility.Add((-2060908889), (2060908989))), (array));
			((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((array));
		}

		internal static void ChangeTacticEnd(this LocalBattleComponent self, int changeType, int changeIndex)
		{
			Log.Info((string)(ZString.Format((string)("LocalBattleComponent PVP_CHANGE_TACTIC_END, type: {0} index: {1}"), (changeType), (changeIndex))));
			int[] array = ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgs((2));
			array[0] = changeType;
			array[1] = changeIndex;
			((LocalBattleComponent)(self)).InputVKey((ExprUtility.Multiply((-1393431985), (-46309109))), (array));
			((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((array));
		}

		internal static void EndAndResetAll(this LocalBattleComponent self)
		{
			int num = 3;
			BattlePlayerComponent battlePlayerComponent3 = default;
			BattleStateComponent battleStateComponent = default;
			BattlePlayerComponent battlePlayerComponent = default;
			int num2 = default;
			while (true)
			{
				BattlePlayerComponent battlePlayerComponent2;
				int num3;
				switch (num)
				{
				case 1:
					battlePlayerComponent2 = battlePlayerComponent3;
					num3 = ((BattleStateComponent)(battleStateComponent)).Seed;
					goto IL_0188;
				case 2:
					battlePlayerComponent2 = battlePlayerComponent3;
					num3 = 0;
					goto IL_0188;
				case 0:
					{
						((BattlePlayerComponent)(battlePlayerComponent)).TryConfigureLivePveWorkerIfEnabled((num2));
						self.battlePlayerComp.PublishedWorkerSnapshot = default;
						return;
					}
					IL_0188:
					num2 = num3;
					battlePlayerComponent = battlePlayerComponent2;
					num = 0;
					continue;
				}
				((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).ResetOpening();
				((LocalBattleComponent)(self)).WorkerState.Completed = (byte)(0) != 0;
				self.LogicStarted = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				self.m_RoundEnd = (byte)(0) != 0;
				self.m_stopRecv = (byte)(0) != 0;
				((LocalBattleWorkerState)(((LocalBattleComponent)(self)).WorkerState)).TakeCatchUpEnded();
				((LocalBattleWorkerState)(((LocalBattleComponent)(self)).WorkerState)).TakeRoundBegin();
				((LocalBattleComponent)(self)).WorkerState.CatchUpSettled = (byte)(0) != 0;
				self.LastRecordSaveFrame = ExprUtility.Multiply((-1691519837), (0));
				self.RecordClosed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				self.RecordSavePending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((BattlePlayerComponent)(self.battlePlayerComp)).Reset();
				BattlePlayerComponent battlePlayerComp = self.battlePlayerComp;
				BattleStateComponent battleStateComponent2 = ((LocalBattleComponent)(self)).BattleStateComp;
				if (battleStateComponent2 == null)
				{
					battleStateComponent = battleStateComponent2;
					battlePlayerComponent3 = battlePlayerComp;
					num = 2;
				}
				else
				{
					battleStateComponent = battleStateComponent2;
					battlePlayerComponent3 = battlePlayerComp;
					num = 1;
				}
			}
		}

		internal static void OnInitPreBattleCompleted(this LocalBattleComponent self)
		{
			if (self != null)
			{
				switch (0)
				{
				}
				self.PreBattleInitialized = (byte)(1) != 0;
				((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).TryAttach();
			}
		}

		internal static void PerformRealStartBattle(this LocalBattleComponent self)
		{
			int num = 5;
			WorldComponent worldComponent2 = default;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((WorldComponent)(worldComponent2)).UnregisterMainThreadFixedUpdateTick();
					goto case 3;
				default:
					if (self.LogicStarted)
					{
						return;
					}
					num = 6;
					break;
				case 6:
				{
					self.LogicStarted = (byte)(1) != 0;
					((LocalBattleComponent)(self)).SimulateFinish = (((byte)(1))) != 0;
					Scene scene2 = ((Entity)(self)).CurrentScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 3;
					}
					else
					{
						scene = scene2;
						num = 0;
					}
					break;
				}
				case 0:
				{
					WorldComponent worldComponent = ((Entity)(scene)).GetComponent<WorldComponent>();
					if (worldComponent == null)
					{
						worldComponent2 = worldComponent;
						num = 4;
					}
					else
					{
						worldComponent2 = worldComponent;
						num = 1;
					}
					break;
				}
				case 3:
				case 4:
					num = 2;
					break;
				case 2:
				{
					BattleSessionLoop.RealStartBattle((Scene)(((Entity)(self)).DomainScene()));
					BattleStateComponent battleStateComponent = ((LocalBattleComponent)(self)).BattleStateComp;
					((LocalBattleComponent)(self)).Simulate((DungeonRecord)(((BattleStateComponent)(battleStateComponent)).DungeonRecord));
					return;
				}
				}
			}
		}

		internal static void NotifyExternalPause(this LocalBattleComponent self, bool pauseCamera = false)
		{
			int num = 0;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					flag = ((LocalBattleComponent)(self)).LiveAdvancePaused();
					if (flag == self.ExternalPauseNotified)
					{
						return;
					}
					break;
				case 1:
					self.ExternalPauseNotified = flag;
					BattlePlaybackGate.NotifyViewPause((Scene)(((Entity)(self)).CurrentScene()), ((flag ? ((byte)1) : ((byte)0))) != 0, ((pauseCamera ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		internal static void SaveRecord(this LocalBattleComponent self, BattleRecordSnapshot snapshot)
		{
			int num = 6;
			BattleTestSession battleTestSession = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
				{
					BattleTestSession battleTestSession2 = BattleTestSession.Current;
					if (battleTestSession2 == null)
					{
						battleTestSession = battleTestSession2;
						num = 2;
					}
					else
					{
						battleTestSession = battleTestSession2;
						num = 7;
					}
					break;
				}
				case 1:
					if (((BattleStateComponent)(((LocalBattleComponent)(self)).BattleStateComp)).DungeonType == ExprUtility.Add((2018297415), (-2018297411)))
					{
						return;
					}
					num = 4;
					break;
				case 5:
					num = ((((LocalBattleComponent)(self)).BattleStateComp != null) ? 1 : 0);
					break;
				case 2:
					num2 = 0;
					goto IL_00ff;
				case 0:
					Log.Error((string)("LocalBattleComponent SaveRecord battleStateComp is null"));
					return;
				case 3:
					if (num3 != 0)
					{
						return;
					}
					num = 5;
					break;
				case 7:
					num2 = (((BattleTestSession)(battleTestSession)).Owns((Entity)(self)) ? 1 : 0);
					goto IL_00ff;
				case 4:
					{
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_SaveBattleRecord
						{
							currentFrame = snapshot.frameIndex,
							frames = snapshot.frames,
							winGroup = snapshot.winGroup,
							productHash = snapshot.hash,
							frameHashes = snapshot.frameHashes,
							keepForFeedback = snapshot.isFinal,
							nameWithoutTime = ((byte)(1) != 0)
						}));
						return;
					}
					IL_00ff:
					num3 = num2;
					num = 3;
					break;
				}
			}
		}

		internal static bool IsWorkerReady(this LocalBattleComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (((LocalBattleWorkerState)(((LocalBattleComponent)(self)).WorkerState)).WaitingForReset ? 1 : 0) == 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (self.PreBattleInitialized ? 0 : 2);
			}
		}

		internal static void PrepareWorkerAttach(this LocalBattleComponent self, IBattleThreadHost host)
		{
			int num = 9;
			BattleExecutionContext battleExecutionContext = default;
			BattlePlayerComponent battlePlayerComp = default;
			BattleStateComponent battleStateComponent = default;
			BattlePlayerComponent battlePlayerComponent2 = default;
			BattlePlayerComponent battlePlayerComponent3 = default;
			int num3 = default;
			while (true)
			{
				BattlePlayerComponent battlePlayerComponent;
				int num2;
				switch (num)
				{
				case 8:
					if (((BattleExecutionContext)(battleExecutionContext)).State != (BattleExecutionContextState)5)
					{
						goto IL_0084;
					}
					goto IL_00e3;
				case 6:
					if (((BattleExecutionContext)(battleExecutionContext)).State != (BattleExecutionContextState)(4))
					{
						num = 8;
						break;
					}
					goto IL_00e3;
				case 2:
					((BattleThreadGuard)(((BattleExecutionContext)(battleExecutionContext)).ThreadGuard)).BindLogicThread();
					goto IL_012f;
				case 3:
				{
					((BattlePlayerComponent)(battlePlayerComp)).InitializeExecutionContext();
					BattlePlayerComponent battlePlayerComponent4 = battlePlayerComp;
					BattleStateComponent battleStateComponent2 = ((LocalBattleComponent)(self)).BattleStateComp;
					if (battleStateComponent2 == null)
					{
						battleStateComponent = battleStateComponent2;
						battlePlayerComponent2 = battlePlayerComponent4;
						num = 5;
					}
					else
					{
						battleStateComponent = battleStateComponent2;
						battlePlayerComponent2 = battlePlayerComponent4;
						num = 7;
					}
					break;
				}
				default:
					battlePlayerComp = self.battlePlayerComp;
					battleExecutionContext = ((BattlePlayerComponent)(battlePlayerComp)).Context;
					if (((BattleExecutionContext)(battleExecutionContext)).State != (BattleExecutionContextState)3)
					{
						num = 6;
						break;
					}
					goto IL_00e3;
				case 1:
					((BattlePlayerComponent)(battlePlayerComponent3)).TryConfigureLivePveWorkerIfEnabled((num3));
					battleExecutionContext = ((BattlePlayerComponent)(battlePlayerComp)).Context;
					goto IL_0084;
				case 4:
					((BattleExecutionContext)(battleExecutionContext)).SetWorkerThreadActive((((byte)(0))) != 0);
					if (((BattleThreadGuard)(((BattleExecutionContext)(battleExecutionContext)).ThreadGuard)).IsMainThread)
					{
						num = 2;
						break;
					}
					goto IL_012f;
				case 7:
					battlePlayerComponent = battlePlayerComponent2;
					num2 = ((BattleStateComponent)(battleStateComponent)).Seed;
					goto IL_01bc;
				case 5:
					battlePlayerComponent = battlePlayerComponent2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01bc;
				case 0:
					{
						((IBattleThreadHost)(host)).SetExternalPaused(((((LocalBattleComponent)(self)).LiveAdvancePaused() ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_01bc:
					num3 = num2;
					battlePlayerComponent3 = battlePlayerComponent;
					num = 1;
					break;
					IL_012f:
					num = 0;
					break;
					IL_00e3:
					num = 3;
					break;
					IL_0084:
					if (battleExecutionContext != null)
					{
						num = 4;
						break;
					}
					goto IL_012f;
				}
			}
		}

		internal static void OnWorkerAttached(this LocalBattleComponent self, BattleWorkerSession session)
		{
			int num = 1;
			object obj3 = default;
			long num5 = default;
			BattleStateComponent battleStateComponent = default;
			object obj = default;
			long num2 = default;
			int num3 = default;
			while (true)
			{
				object obj2;
				long num4;
				int num6;
				switch (num)
				{
				case 0:
					obj2 = obj3;
					num4 = num5;
					num6 = 0;
					goto IL_0102;
				case 2:
					obj2 = obj3;
					num4 = num5;
					num6 = ((BattleStateComponent)(battleStateComponent)).Seed;
					goto IL_0102;
				case 3:
					{
						Log.Info((string)(ZString.Format((string)(obj), (num2), (num3))));
						return;
					}
					IL_0102:
					num3 = num6;
					num2 = num4;
					obj = obj2;
					num = 3;
					continue;
				}
				BattlePlayerComponent battlePlayerComp = self.battlePlayerComp;
				LocalBattleWorkerState localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
				localBattleWorkerState.CommandSequence = 0;
				localBattleWorkerState.LastFixedPulse = ((BattleClock)(((BattleExecutionContext)(((BattlePlayerComponent)(battlePlayerComp)).Context)).Clock)).MainFixedPulseIndex;
				localBattleWorkerState.PendingCommand = default;
				localBattleWorkerState.HasPendingCommand = (byte)(0) != 0;
				((LocalBattleWorkerState)(localBattleWorkerState)).TakeRecordSnapshot();
				((LocalBattleWorkerState)(localBattleWorkerState)).ClearResetAfterCloseAiRequest();
				long num7 = ((BattleWorkerSession)(session)).SessionId;
				BattleStateComponent battleStateComponent2 = ((LocalBattleComponent)(self)).BattleStateComp;
				if (battleStateComponent2 == null)
				{
					battleStateComponent = battleStateComponent2;
					num5 = num7;
					obj3 = "[BattleWorkerDiag] live PVE session={0} seed={1}";
					num = 0;
				}
				else
				{
					battleStateComponent = battleStateComponent2;
					num5 = num7;
					obj3 = "[BattleWorkerDiag] live PVE session={0} seed={1}";
					num = 2;
				}
			}
		}

		internal unsafe static void OnWorkerResult(this LocalBattleComponent self, BattleWorkerSession session, in BattleWorkerResult result)
		{
			int num = 0;
			BattleSnapshotReadHandle<BattleWorkerSnapshot> battleSnapshotReadHandle = default;
			BattlePlayerComponent battlePlayerComponent = default;
			object obj2 = default;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref result)))->Kind != (BattleWorkerResultKind)3)
					{
						return;
					}
					break;
				case 1:
					((LocalBattleComponent)(self)).WorkerState.Completed = (byte)(1) != 0;
					LocalBattleComponentSystem.FlushWorkerRecordSnapshot((LocalBattleComponent)(self));
					if (((IBattleThreadHost)(((BattleWorkerSession)(session)).Host)).TryAcquireLatestSnapshot(out *(BattleSnapshotReadHandle<BattleWorkerSnapshot>*)((UIntPtr)(&battleSnapshotReadHandle))))
					{
						BattleSnapshotReadHandle<BattleWorkerSnapshot> battleSnapshotReadHandle2 = battleSnapshotReadHandle;
						try
						{
							switch (0)
							{
							default:
								self.battlePlayerComp.PublishedWorkerSnapshot = ((BattleSnapshotReadHandle<BattleWorkerSnapshot>*)((nint)(&battleSnapshotReadHandle)))->Value;
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)battleSnapshotReadHandle2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					num = 1;
					while (true)
					{
						object obj;
						switch (num)
						{
						default:
						{
							BattlePlayerComponent battlePlayerComp = self.battlePlayerComp;
							if (battlePlayerComp == null)
							{
								battlePlayerComponent = battlePlayerComp;
								num = 0;
							}
							else
							{
								battlePlayerComponent = battlePlayerComp;
								num = 2;
							}
							break;
						}
						case 4:
						{
							BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(obj2));
							if (battleWorldChannel2 == null)
							{
								battleWorldChannel = battleWorldChannel2;
								num = 6;
							}
							else
							{
								battleWorldChannel = battleWorldChannel2;
								num = 5;
							}
							break;
						}
						case 0:
							obj = null;
							goto IL_016c;
						case 6:
							num = 3;
							break;
						case 5:
							((BattleWorldChannel)(battleWorldChannel)).NoteLogicFinished();
							goto case 6;
						case 2:
							obj = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
							goto IL_016c;
						case 3:
							{
								((BattleWorkerSession)(session)).Stop(((LocalBattleComponentSystem.PresentationReadyToTearDown((LocalBattleComponent)(self)) ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
								return;
							}
							IL_016c:
							obj2 = obj;
							num = 4;
							break;
						}
					}
				}
				num = 1;
			}
		}

		internal unsafe static void OnWorkerDrained(this LocalBattleComponent self, BattleWorkerSession session)
		{
			switch (0)
			{
			}
			LocalBattleComponentSystem.FlushWorkerRecordSnapshot((LocalBattleComponent)(self));
			IBattleThreadHost battleThreadHost = ((BattleWorkerSession)(session)).Host;
			BattleSnapshotReadHandle<BattleWorkerSnapshot> battleSnapshotReadHandle = default;
			if (!((IBattleThreadHost)(battleThreadHost)).TryAcquireLatestSnapshot(out *(BattleSnapshotReadHandle<BattleWorkerSnapshot>*)((UIntPtr)(&battleSnapshotReadHandle))))
			{
				return;
			}
			BattleSnapshotReadHandle<BattleWorkerSnapshot> battleSnapshotReadHandle2 = battleSnapshotReadHandle;
			try
			{
				int num = 2;
				BattleWorkerSnapshot publishedWorkerSnapshot = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (((BattleWorkerSnapshot*)((nint)(&publishedWorkerSnapshot)))->SessionId != 0L)
						{
							num = 0;
							break;
						}
						return;
					case 0:
						((IBattleThreadHost)(battleThreadHost)).NoteDroppedStaleSession();
						return;
					default:
						publishedWorkerSnapshot = ((BattleSnapshotReadHandle<BattleWorkerSnapshot>*)((nint)(&battleSnapshotReadHandle)))->Value;
						num = ((((BattleWorkerSnapshot*)((nint)(&publishedWorkerSnapshot)))->SessionId == ((BattleWorkerSession)(session)).SessionId) ? 3 : 1);
						break;
					case 3:
						self.battlePlayerComp.PublishedWorkerSnapshot = publishedWorkerSnapshot;
						return;
					}
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)battleSnapshotReadHandle2/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}

		internal static void OnWorkerSessionEnded(this LocalBattleComponent self, BattleWorkerSession session)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattleWorkerSession)(session)).Stop((((byte)(1))) != 0, (((byte)(1))) != 0);
					return;
				}
				if (!LocalBattleComponentSystem.TryCompleteDeferredCloseAiReset((LocalBattleComponent)(self)))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		internal static void AbortHostFailure(this LocalBattleComponent self, bool duringStartup)
		{
						goto __obf_state_20_default;
			__obf_state_20_default:
				((LocalBattleComponent)(self)).Stop();
				self.simulating = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((LocalBattleWorkerState)(((LocalBattleComponent)(self)).WorkerState)).TakeCatchUpEnded();
				((LocalBattleComponent)(self)).WorkerState.CatchUpSettled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				((LocalBattleWorkerState)(((LocalBattleComponent)(self)).WorkerState)).ClearResetAfterCloseAiRequest();
				LocalBattleComponentSystem.ReleaseLiveHoldAfterLoading((LocalBattleComponent)(self), (((byte)(0))) != 0);
				if (!((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).Attached)
				{
					goto __obf_state_20_2;
				}
				goto IL_00d0;
			__obf_state_20_2:
				((LocalBattleComponent)(self)).OnWorkerStopped();
				((SingleFrameFactory)(self.m_framefactory)).UnBuild();
				((LocalBattleComponent)(self)).CatchUpInputs = (BattleRecordFrameSource)(null);
				goto IL_00d0;
			__obf_state_20_0:
				{
					BattleSessionLoop.ShowAbort((Scene)(((Entity)(self)).ClientScene()), (string)(BattleSessionLoop.HostFailureText(((duringStartup ? ((byte)1) : ((byte)0))) != 0)), (((byte)(1))) != 0);
					LocalBattleComponentSystem.CompleteAbortedTriggerAI((LocalBattleComponent)(self));
					LocalBattleComponentSystem.CompleteCatchUpWait((LocalBattleComponent)(self));
					return;
				}
			IL_00d0:
				goto __obf_state_20_0;


		}

		internal unsafe static void SubmitWorkerFrames(this LocalBattleComponent self, BattleWorkerSession session, bool submitInput)
		{
			IBattleThreadHost battleThreadHost = default;
			LocalBattleWorkerState localBattleWorkerState = default;
						goto __obf_state_21_default;
			__obf_state_21_2:
				LocalBattleComponentSystem.PumpTriggerAI((LocalBattleComponent)(self), (IBattleThreadHost)(battleThreadHost));
				if (submitInput)
				{
					goto __obf_state_21_0;
				}
				return;
			__obf_state_21_0:
				LocalBattleComponentSystem.TrySubmitGeneratedWorkerInput((LocalBattleComponent)(self), (IBattleThreadHost)(battleThreadHost));
				return;
			__obf_state_21_3:
				if (!((IBattleThreadHost)(battleThreadHost)).TrySubmit(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref localBattleWorkerState.PendingCommand))))
				{
					return;
				}
				goto __obf_state_21_4;
			__obf_state_21_4:
				localBattleWorkerState.PendingCommand = default;
				localBattleWorkerState.HasPendingCommand = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				goto IL_0099;
			__obf_state_21_default:
				{
					localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
					battleThreadHost = ((BattleWorkerSession)(session)).Host;
					if (localBattleWorkerState.HasPendingCommand)
					{
						goto __obf_state_21_3;
					}
					goto IL_0099;
				}
			IL_0099:
				goto __obf_state_21_2;


		}

		internal static void OnWorkerStopped(this LocalBattleComponent self)
		{
			LocalBattleWorkerState localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
			localBattleWorkerState.PendingCommand = default;
			localBattleWorkerState.HasPendingCommand = (byte)(0) != 0;
		}

		internal static void PumpWorkerFrame(this LocalBattleComponent self)
		{
			int num = 10;
			long num4 = default;
			long num2 = default;
			BattleWorkerSession battleWorkerSession = default;
			long num3 = default;
			IBattleThreadHost battleThreadHost = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					LocalBattleComponentSystem.TryFinishPresentedBattle((LocalBattleComponent)(self));
					return;
				case 12:
					num4 = 1;
					goto IL_01f4;
				case 8:
					num2 = ((BattleWorkerSession)(battleWorkerSession)).SessionId;
					num3 = 0;
					goto IL_0260;
				case 2:
					((IBattleThreadHost)(battleThreadHost)).SetExternalPaused(((((LocalBattleComponent)(self)).LiveAdvancePaused() ? ((byte)1) : ((byte)0))) != 0);
					goto IL_01dc;
				case 5:
					if (num3 < num4)
					{
						num = 7;
						break;
					}
					goto IL_01e8;
				case 9:
					LocalBattleComponentSystem.StepInlineWorker((LocalBattleComponent)(self), (BattleWorkerSession)(battleWorkerSession));
					num3 += 1;
					goto IL_0260;
				case 13:
				{
					long num5 = ((BattleClock)(((BattleExecutionContext)(((BattlePlayerComponent)(((BattleWorkerSession)(battleWorkerSession)).Player)).Context)).Clock)).MainFixedPulseIndex;
					num4 = num5 - ((LocalBattleComponent)(self)).WorkerState.LastFixedPulse;
					((LocalBattleComponent)(self)).WorkerState.LastFixedPulse = num5;
					if (BattleThreadHost.IsEditorDrivenFrame)
					{
						num = 12;
						break;
					}
					goto IL_01f4;
				}
				case 6:
					battleWorkerSession = ((LocalBattleComponent)(self)).WorkerSession;
					num = ((!((IBattleThreadHost)(((BattleWorkerSession)(battleWorkerSession)).Host)).ExecutesOnCaller) ? 0 : 13);
					break;
				case 3:
					num = (((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).Attached ? 6 : 11);
					break;
				default:
					((LocalBattleComponent)(self)).SettleWorkerCatchUp();
					((LocalBattleComponent)(self)).NotifyExternalPause((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					battleThreadHost = ((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).Host;
					if (battleThreadHost != null)
					{
						num = 2;
						break;
					}
					goto IL_01dc;
				case 11:
					LocalBattleComponentSystem.PumpTriggerAI((LocalBattleComponent)(self), (IBattleThreadHost)(battleThreadHost));
					LocalBattleComponentSystem.TryFinishPresentedBattle((LocalBattleComponent)(self));
					return;
				case 7:
					if (((BattleWorkerSession)(battleWorkerSession)).SessionId == num2)
					{
						num = 9;
						break;
					}
					goto IL_01e8;
				case 1:
					if (!LocalBattleComponentSystem.TryCompleteDeferredCloseAiReset((LocalBattleComponent)(self)))
					{
						num = 3;
						break;
					}
					return;
				case 0:
					{
						LocalBattleComponentSystem.EnterWorkerFrame((LocalBattleComponent)(self));
						return;
					}
					IL_01e8:
					num = 4;
					break;
					IL_01dc:
					num = 1;
					break;
					IL_0260:
					num = 5;
					break;
					IL_01f4:
					num = 8;
					break;
				}
			}
		}

		private static void StepInlineWorker(this LocalBattleComponent self, BattleWorkerSession session)
		{
			int num = 3;
			IBattleThreadHost battleThreadHost = default;
			int num2 = default;
			int num3 = default;
			int num5 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 5:
					num4 = 1;
					goto IL_0157;
				case 0:
					((IBattleThreadHost)(battleThreadHost)).RunDueWork((((byte)(1))) != 0);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0074;
				case 1:
					num3 = num5;
					((IBattleThreadHost)(battleThreadHost)).RunDueWork((((num3 > 0) ? ((byte)1) : ((byte)0))) != 0);
					num2 = 1;
					goto IL_0074;
				case 4:
					num4 = LocalBattleComponentSystem.InlineAutonomousTicks((LocalBattleComponent)(self));
					goto IL_0157;
				default:
					battleThreadHost = ((BattleWorkerSession)(session)).Host;
					((BattleWorkerSession)(session)).AdvanceOpening(((((((LocalBattleComponent)(self)).ExternalPaused ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((LocalBattleComponent)(self)).PumpWorker(((((self.simulating ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					num = ((!self.simulating) ? 4 : 5);
					break;
				case 2:
					num = ((num2 < num3) ? 0 : 6);
					break;
				case 6:
					{
						((LocalBattleComponent)(self)).PumpWorker((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_0074:
					num = 2;
					break;
					IL_0157:
					num5 = num4;
					num = 1;
					break;
				}
			}
		}

		private static void TryFinishPresentedBattle(this LocalBattleComponent self)
		{
			int num = 1;
			BattleWorldChannel battleWorldChannel = default;
			object obj2 = default;
			BattlePlayerComponent battlePlayerComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					if (!((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).Attached)
					{
						num = 8;
						break;
					}
					return;
				case 2:
					if (!((BattleWorldChannel)(battleWorldChannel)).TearDownAllowed())
					{
						return;
					}
					goto IL_00c2;
				case 0:
					((BattleWorldChannel)(battleWorldChannel)).AcceptStragglerBatch();
					goto IL_0073;
				case 6:
					obj = null;
					goto IL_00fe;
				case 3:
					battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(obj2));
					if (battleWorldChannel != null)
					{
						num = 0;
						break;
					}
					goto IL_0073;
				case 8:
					if (!((LocalBattleComponent)(self)).WorkerState.Completed)
					{
						return;
					}
					num = 7;
					break;
				case 7:
				{
					BattlePlayerComponent battlePlayerComp = self.battlePlayerComp;
					if (battlePlayerComp == null)
					{
						battlePlayerComponent = battlePlayerComp;
						num = 6;
					}
					else
					{
						battlePlayerComponent = battlePlayerComp;
						num = 4;
					}
					break;
				}
				case 4:
					obj = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					goto IL_00fe;
				case 5:
					{
						((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).ReleaseLead();
						((LocalBattleComponent)(self)).Stop();
						((BattleStateComponent)(((LocalBattleComponent)(self)).BattleStateComp)).ClearDynamicData();
						((LocalBattleComponent)(self)).EndAndResetAll();
						return;
					}
					IL_0073:
					if (battleWorldChannel != null)
					{
						num = 2;
						break;
					}
					goto IL_00c2;
					IL_00c2:
					num = 5;
					break;
					IL_00fe:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		internal static void PumpWorker(this LocalBattleComponent self, bool submitInput)
		{
			int num = 3;
			BattleWorkerSession battleWorkerSession = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					battleWorkerSession = ((LocalBattleComponent)(self)).WorkerSession;
					num = ((!((BattleWorkerSession)(battleWorkerSession)).Attached) ? 2 : 1);
					continue;
				case 2:
					LocalBattleComponentSystem.FlushWorkerRecordSnapshot((LocalBattleComponent)(self));
					LocalBattleComponentSystem.PumpTriggerAI((LocalBattleComponent)(self), (IBattleThreadHost)(null));
					return;
				case 1:
					((BattleWorkerSession)(battleWorkerSession)).PumpFrame(((submitInput ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if (LocalBattleComponentSystem.TryCompleteDeferredCloseAiReset((LocalBattleComponent)(self)))
				{
					return;
				}
				num = 0;
			}
		}

		private static void EnterWorkerFrame(this LocalBattleComponent self)
		{
			BattleWorkerSession battleWorkerSession = default;
						goto __obf_state_22_default;
			__obf_state_22_4:
				if (((BattleWorkerSession)(battleWorkerSession)).CanStartBeforePresentation())
				{
					goto __obf_state_22_1;
				}
				goto IL_0026;
			__obf_state_22_2:
				battleWorkerSession = ((LocalBattleComponent)(self)).WorkerSession;
				if (((LocalBattleWorkerState)(((LocalBattleComponent)(self)).WorkerState)).RoundBeginPending)
				{
					goto __obf_state_22_4;
				}
				goto IL_0026;
			__obf_state_22_1:
				LocalBattleComponentSystem.OnPreBattleEnd((LocalBattleComponent)(self));
				goto IL_0026;
			__obf_state_22_default:
				if (!((LocalBattleComponent)(self)).ExternalPaused)
				{
					goto __obf_state_22_2;
				}
				goto IL_0055;
			__obf_state_22_0:
				((BattleWorkerSession)(battleWorkerSession)).AdvanceOpening((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_0055;
			__obf_state_22_3:
				{
					((LocalBattleComponent)(self)).PumpWorker((((byte)(1))) != 0);
					LocalBattleComponentSystem.TryFinishPresentedBattle((LocalBattleComponent)(self));
					return;
				}
			IL_0055:
				goto __obf_state_22_3;
			IL_0026:
				goto __obf_state_22_0;


		}

		private static int InlineAutonomousTicks(this LocalBattleComponent self)
		{
			int num = 9;
			BattlePlayerComponent battlePlayerComponent = default;
			BattleWorldChannel battleWorldChannel = default;
			BattleExecutionContext battleExecutionContext = default;
			object obj = default;
			long num4 = default;
			int num3 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 7:
					obj2 = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					goto IL_0225;
				case 1:
				{
					BattlePlayerComponent battlePlayerComp = self.battlePlayerComp;
					if (battlePlayerComp == null)
					{
						battlePlayerComponent = battlePlayerComp;
						num = 10;
					}
					else
					{
						battlePlayerComponent = battlePlayerComp;
						num = 7;
					}
					break;
				}
				case 12:
					num = ((!((BattleWorldChannel)(battleWorldChannel)).CommitWouldWait) ? 4 : 2);
					break;
				case 0:
					return 1;
				case 3:
					num = ((!BattlePlaybackGate.IsFrozen((BattleFrameMode)(ExprUtility.Multiply((-1691519837), (0))), (BattleExecutionContext)(battleExecutionContext), ((((LocalBattleComponent)(self)).LiveAdvancePaused() ? ((byte)1) : ((byte)0))) != 0)) ? 12 : 5);
					break;
				case 11:
					battleExecutionContext = (BattleExecutionContext)obj;
					battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(battleExecutionContext));
					num = ((battleWorldChannel != null) ? 13 : 8);
					break;
				case 8:
					return 1;
				case 13:
					num4 = Stopwatch.GetTimestamp();
					((BattleWorldChannel)(battleWorldChannel)).SkipUnrunPaceTime((num4));
					num3 = ((BattleWorldChannel)(battleWorldChannel)).FramesUntilLeadLimit((ExprUtility.Multiply((-1691519837), (0))));
					num = ((num3 == 2147483647) ? 0 : 3);
					break;
				case 5:
					((BattleWorldChannel)(battleWorldChannel)).HoldSubmitPace((num4));
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 10:
					obj2 = null;
					goto IL_0225;
				case 6:
					return 1;
				case 2:
					((BattleWorldChannel)(battleWorldChannel)).HoldSubmitPace((num4));
					return 0;
				default:
					num = (BattleThreadHost.IsEditorDrivenFrame ? 6 : 1);
					break;
				case 4:
					{
						long num2 = BattleWorldView.LogicFrameInterval((((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(battleExecutionContext)).Clock)).Logic)).OriginalFixedDeltaRaw));
						return ((BattleWorldChannel)(battleWorldChannel)).TakeSubmitFrames((num3), (num2));
					}
					IL_0225:
					obj = obj2;
					num = 11;
					break;
				}
			}
		}

		private static bool PresentationReadyToTearDown(this LocalBattleComponent self)
		{
			int num = 1;
			BattleWorldChannel battleWorldChannel = default;
			BattlePlayerComponent battlePlayerComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					return ((BattleWorldChannel)(battleWorldChannel)).TearDownAllowed();
				case 0:
					obj = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					goto IL_008d;
				case 2:
					battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(obj2));
					num = ((battleWorldChannel != null) ? 3 : 5);
					continue;
				case 4:
					obj = null;
					goto IL_008d;
				case 5:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_008d:
					obj2 = obj;
					num = 2;
					continue;
				}
				BattlePlayerComponent battlePlayerComp = self.battlePlayerComp;
				if (battlePlayerComp == null)
				{
					battlePlayerComponent = battlePlayerComp;
					num = 4;
				}
				else
				{
					battlePlayerComponent = battlePlayerComp;
					num = 0;
				}
			}
		}

		private static bool PresentationQueueDrained(this LocalBattleComponent self)
		{
			int num = 2;
			BattlePlayerComponent battlePlayerComponent = default;
			BattleWorldChannel battleWorldChannel = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					goto IL_008d;
				case 5:
					battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(obj2));
					num = ((battleWorldChannel != null) ? 3 : 0);
					continue;
				case 3:
					return ((BattleWorldChannel)(battleWorldChannel)).PresentationQueueDrained();
				case 4:
					obj = null;
					goto IL_008d;
				case 0:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_008d:
					obj2 = obj;
					num = 5;
					continue;
				}
				BattlePlayerComponent battlePlayerComp = self.battlePlayerComp;
				if (battlePlayerComp == null)
				{
					battlePlayerComponent = battlePlayerComp;
					num = 4;
				}
				else
				{
					battlePlayerComponent = battlePlayerComp;
					num = 1;
				}
			}
		}

		private unsafe static bool TrySubmitGeneratedWorkerInput(this LocalBattleComponent self, IBattleThreadHost host)
		{
			int num = 7;
			LocalBattleWorkerState localBattleWorkerState = default;
			SyncFrame syncFrame = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!self.simulating)
					{
						num = 5;
						break;
					}
					goto IL_019d;
				case 5:
					if (((LocalBattleWorkerState)(localBattleWorkerState)).TakeRoundBegin())
					{
						num = 8;
						break;
					}
					goto IL_019d;
				case 8:
					((LocalBattleComponent)(self)).InputVKey((ExprUtility.Add((1638725381), (-1638724979))), (null));
					goto IL_019d;
				case 11:
					if (syncFrame.cmdList.Count == 0)
					{
						goto IL_021e;
					}
					num = 4;
					break;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
				{
					BattleInputFrame inputFrame = LocalBattleComponentSystem.BuildLiveInputFrame((SyncFrame)(syncFrame), (ExprUtility.Multiply((-1691519837), (0))), ref *(long*)((UIntPtr)Unsafe.AsPointer(ref localBattleWorkerState.CommandSequence)));
					LocalBattleWorkerState localBattleWorkerState2 = localBattleWorkerState;
					localBattleWorkerState.PendingCommand = new BattleWorkerCommand(localBattleWorkerState2.CommandSequence = ExprUtility.Add((localBattleWorkerState2.CommandSequence), (1)), (BattleWorkerCommandKind)(4), 0, inputFrame, (byte)(0) != 0, ((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).SessionId, -1777630766 ^ -9010057660333325870L, (byte)(1) != 0);
					localBattleWorkerState.HasPendingCommand = (byte)(1) != 0;
					goto IL_0270;
				}
				case 1:
					if (obj != null)
					{
						num = 11;
						break;
					}
					goto IL_021e;
				case 0:
					return (byte)(0) != 0;
				case 3:
					syncFrame = ((SingleFrameFactory)(self.m_framefactory)).GetFrameAndTick((0));
					obj = syncFrame?.cmdList;
					num = 1;
					break;
				case 12:
					num = (((IBattleThreadHost)(host)).TrySubmit(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref localBattleWorkerState.PendingCommand))) ? 9 : 0);
					break;
				case 6:
					if (((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).StartRequested)
					{
						num = 2;
						break;
					}
					goto IL_019d;
				default:
					localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
					if (!localBattleWorkerState.HasPendingCommand)
					{
						num = 6;
						break;
					}
					goto IL_0270;
				case 9:
					{
						localBattleWorkerState.PendingCommand = default;
						localBattleWorkerState.HasPendingCommand = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						return (byte)(1) != 0;
					}
					IL_0270:
					num = 12;
					break;
					IL_021e:
					num = 10;
					break;
					IL_019d:
					num = 3;
					break;
				}
			}
		}

		private static BattleInputFrame BuildLiveInputFrame(SyncFrame source, int frameIndex, ref long sequence)
		{
			int num = ((source == null) ? 1 : 3);
			BattleInputCommand[] array = default;
			BattleInputCommand[] array4 = default;
			int num2 = default;
			SyncCmd syncCmd = default;
			int valueOrDefault = default;
			List<SyncCmd> list = default;
			int[] array2 = default;
			int? num4 = default;
			while (true)
			{
				int? num5;
				BattleInputCommand[] array3;
				switch (num)
				{
				case 7:
					array = array4;
					num2 = 0;
					goto IL_0164;
				case 6:
					if (syncCmd.args.Length != 0)
					{
						num = 9;
						break;
					}
					goto IL_014c;
				case 2:
					num = ((num2 >= valueOrDefault) ? 8 : 5);
					break;
				case 11:
					num5 = list.Count;
					goto IL_0206;
				case 4:
					num5 = null;
					goto IL_0206;
				default:
					num5 = null;
					goto IL_0206;
				case 9:
					array2 = new int[syncCmd.args.Length];
					Array.Copy(syncCmd.args, array2, syncCmd.args.Length);
					goto IL_014c;
				case 5:
					syncCmd = source.cmdList[num2];
					array2 = null;
					if (syncCmd.args != null)
					{
						num = 6;
						break;
					}
					goto IL_014c;
				case 0:
					array3 = new BattleInputCommand[valueOrDefault];
					goto IL_0214;
				case 12:
				{
					int? num3 = num4;
					valueOrDefault = num3.GetValueOrDefault();
					if (valueOrDefault != 0)
					{
						num = 0;
						break;
					}
					array3 = Array.Empty<BattleInputCommand>();
					goto IL_0214;
				}
				case 10:
					array[num2] = new BattleInputCommand(sequence += 1, frameIndex, num2, syncCmd.vkey, syncCmd.playerId, syncCmd.clientFrameId, array2);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0164;
				case 3:
				{
					List<SyncCmd> cmdList = source.cmdList;
					if (cmdList == null)
					{
						list = cmdList;
						num = 4;
					}
					else
					{
						list = cmdList;
						num = 11;
					}
					break;
				}
				case 8:
					{
						return new BattleInputFrame(sequence = ExprUtility.Add((sequence), (1)), frameIndex, array);
					}
					IL_014c:
					num = 10;
					break;
					IL_0214:
					array4 = array3;
					num = 7;
					break;
					IL_0164:
					num = 2;
					break;
					IL_0206:
					num4 = num5;
					num = 12;
					break;
				}
			}
		}

		internal static bool TryDeferRecordSave(this LocalBattleComponent self, BattleRecordSnapshot snapshot)
		{
			int num = 1;
			int num3 = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((num3 != 0) ? 4 : 5);
					continue;
				case 2:
					num2 = (((((BattleExecutionContext)(battleExecutionContext)).WorkerThreadActive ? 1 : 0) == 0) ? 1 : 0);
					goto IL_009f;
				case 3:
					num2 = 1;
					goto IL_009f;
				case 5:
					{
						((LocalBattleWorkerState)(((LocalBattleComponent)(self)).WorkerState)).SetRecordSnapshot((BattleRecordSnapshot)(snapshot));
						return (byte)(1) != 0;
					}
					IL_009f:
					num3 = num2;
					num = 0;
					continue;
				}
				BattleExecutionContext battleExecutionContext2 = BattleExecutionContext.Current;
				if (battleExecutionContext2 == null)
				{
					battleExecutionContext = battleExecutionContext2;
					num = 3;
				}
				else
				{
					battleExecutionContext = battleExecutionContext2;
					num = 2;
				}
			}
		}

		private static void FlushWorkerRecordSnapshot(this LocalBattleComponent self)
		{
			int num = 0;
			BattleRecordSnapshot battleRecordSnapshot = default;
			while (true)
			{
				switch (num)
				{
				default:
					battleRecordSnapshot = ((LocalBattleWorkerState)(((LocalBattleComponent)(self)).WorkerState)).TakeRecordSnapshot();
					if (battleRecordSnapshot != null)
					{
						break;
					}
					return;
				case 1:
					((LocalBattleComponent)(self)).SaveRecord((BattleRecordSnapshot)(battleRecordSnapshot));
					return;
				}
				num = 1;
			}
		}

		internal static void StopWorkerAndResetForNewBattle(this LocalBattleComponent self)
		{
			if (self == null)
			{
				return;
			}
			int num = 1;
			LocalBattleWorkerState localBattleWorkerState = default;
			BattleWorldChannel battleWorldChannel2 = default;
			object obj = default;
			BattlePlayerComponent battlePlayerComponent = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					num = (((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).Stop((((byte)(0))) != 0, (((byte)(1))) != 0) ? 3 : 7);
					break;
				case 6:
					obj2 = null;
					goto IL_01bb;
				case 0:
					((LocalBattleWorkerState)(localBattleWorkerState)).RequestResetAfterCloseAi();
					return;
				default:
					localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
					num = (ThreadBoundary.IsWorkerThread() ? 0 : 8);
					break;
				case 9:
					num = 4;
					break;
				case 3:
					if (LocalBattleComponentSystem.PresentationReadyToTearDown((LocalBattleComponent)(self)))
					{
						num = 12;
						break;
					}
					goto IL_00e7;
				case 13:
					((BattleWorldChannel)(battleWorldChannel2)).NoteLogicFinished();
					goto case 9;
				case 2:
				{
					BattleWorldChannel battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(obj));
					if (battleWorldChannel == null)
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 9;
					}
					else
					{
						battleWorldChannel2 = battleWorldChannel;
						num = 13;
					}
					break;
				}
				case 7:
					Log.Error((string)("Close AI: live PVE worker did not stop; skip context reset."));
					((LocalBattleWorkerState)(localBattleWorkerState)).RequestResetAfterCloseAi();
					return;
				case 10:
					obj2 = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					goto IL_01bb;
				case 8:
				{
					BattlePlayerComponent battlePlayerComp = self.battlePlayerComp;
					if (battlePlayerComp == null)
					{
						battlePlayerComponent = battlePlayerComp;
						num = 6;
					}
					else
					{
						battlePlayerComponent = battlePlayerComp;
						num = 10;
					}
					break;
				}
				case 11:
					((LocalBattleWorkerState)(localBattleWorkerState)).RequestResetAfterCloseAi();
					return;
				case 12:
					if (LocalBattleComponentSystem.PresentationQueueDrained((LocalBattleComponent)(self)))
					{
						num = 5;
						break;
					}
					goto IL_00e7;
				case 5:
					{
						((LocalBattleWorkerState)(localBattleWorkerState)).ClearResetAfterCloseAiRequest();
						((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).ReleaseLead();
						((LocalBattleComponent)(self)).EndAndResetAll();
						((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).TryAttach();
						return;
					}
					IL_01bb:
					obj = obj2;
					num = 2;
					break;
					IL_00e7:
					num = 11;
					break;
				}
			}
		}

		private static bool TryCompleteDeferredCloseAiReset(this LocalBattleComponent self)
		{
			int num;
			if (self != null)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0098;
			IL_0098:
			num = 4;
			goto IL_0008;
			IL_0008:
			LocalBattleWorkerState localBattleWorkerState = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
					num = ((!((LocalBattleWorkerState)(localBattleWorkerState)).ResetAfterCloseAiRequested) ? 3 : 0);
					continue;
				case 4:
					return (byte)(0) != 0;
				case 5:
					LocalBattleComponentSystem.TryCompleteInFlightTriggerAI((LocalBattleComponent)(self), (((byte)(1))) != 0);
					goto IL_0031;
				case 3:
					return (byte)(0) != 0;
				case 0:
					((LocalBattleComponent)(self)).StopWorkerAndResetForNewBattle();
					if (!((LocalBattleWorkerState)(localBattleWorkerState)).ResetAfterCloseAiRequested)
					{
						num = 5;
						continue;
					}
					goto IL_0031;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_0031:
					num = 1;
					continue;
				}
				if (ThreadBoundary.IsWorkerThread())
				{
					break;
				}
				num = 2;
			}
			goto IL_0098;
		}

		internal static bool TryQueueTriggerAIFromOutside(this LocalBattleComponent self, bool onlyInBattle, out ETTask task)
		{
			int num = 10;
			ref ETTask reference3 = default;
			BattleExecutionContext battleExecutionContext = default;
			object obj2 = default;
			int num3 = default;
			BattlePlayerComponent battlePlayerComponent = default;
			ref ETTask reference = default;
			ETTask eTTask = default;
			while (true)
			{
				ref ETTask reference2;
				ETTask eTTask2;
				int num2;
				ref ETTask reference4;
				object obj;
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					reference2 = ref reference3;
					eTTask2 = ETTask.CompletedTask;
					goto IL_021b;
				case 13:
					num2 = (((BattleThreadGuard)(((BattleExecutionContext)(battleExecutionContext)).ThreadGuard)).IsLogicThread ? 1 : 0);
					goto IL_01e7;
				case 14:
					battleExecutionContext = (BattleExecutionContext)obj2;
					if (battleExecutionContext != null)
					{
						num = 0;
						continue;
					}
					goto IL_00dd;
				case 15:
					reference4 = ref task;
					if (!((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).TryAttach())
					{
						reference3 = ref reference4;
						num = 11;
						continue;
					}
					goto IL_020e;
				case 11:
					reference4 = ref reference3;
					if (!((LocalBattleWorkerState)(((LocalBattleComponent)(self)).WorkerState)).WaitingForReset)
					{
						reference3 = ref reference4;
						num = 8;
						continue;
					}
					goto IL_020e;
				case 12:
					obj = null;
					goto IL_01da;
				case 1:
					reference2 = ref reference3;
					eTTask2 = LocalBattleComponentSystem.EnqueueWorkerTriggerAI((LocalBattleComponent)(self), ((onlyInBattle ? ((byte)1) : ((byte)0))) != 0);
					goto IL_021b;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					if (((BattleExecutionContext)(battleExecutionContext)).WorkerThreadActive)
					{
						num = 13;
						continue;
					}
					goto IL_00dd;
				case 6:
					num = ((!self.PreBattleInitialized) ? 9 : 15);
					continue;
				case 4:
				{
					bool flag = (byte)num3 != 0;
					num = ((ThreadBoundary.IsWorkerThread() | flag) ? 5 : 6);
					continue;
				}
				case 7:
					obj = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					goto IL_01da;
				case 2:
					num2 = 0;
					goto IL_01e7;
				case 3:
					{
						reference = eTTask;
						return (byte)(1) != 0;
					}
					IL_021b:
					eTTask = eTTask2;
					reference = ref reference2;
					num = 3;
					continue;
					IL_00dd:
					num = 2;
					continue;
					IL_01da:
					obj2 = obj;
					num = 14;
					continue;
					IL_01e7:
					num3 = num2;
					num = 4;
					continue;
					IL_020e:
					reference3 = ref reference4;
					num = 1;
					continue;
				}
				task = null;
				BattlePlayerComponent battlePlayerComp = self.battlePlayerComp;
				if (battlePlayerComp == null)
				{
					battlePlayerComponent = battlePlayerComp;
					num = 12;
				}
				else
				{
					battlePlayerComponent = battlePlayerComp;
					num = 7;
				}
			}
		}

		internal static bool HasPendingTriggerAI(this LocalBattleComponent self)
		{
			int num = 2;
			LocalBattleWorkerState localBattleWorkerState = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return localBattleWorkerState.TriggerAIQueue.Count > ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
				num = ((localBattleWorkerState.TriggerAIInFlight != null) ? 1 : 0);
			}
		}

		private static ETTask EnqueueWorkerTriggerAI(this LocalBattleComponent self, bool onlyInBattle)
		{
			ETTask eTTask = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((LocalBattleComponent)(self)).WorkerState.TriggerAIQueue.Enqueue(new TriggerAIRequest
			{
				Task = eTTask,
				OnlyInBattle = onlyInBattle
			});
			return eTTask;
		}

		internal static ETTask WaitTriggerAIIdle(this LocalBattleComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ETTask.CompletedTask;
				default:
					num = ((!((LocalBattleComponent)(self)).HasPendingTriggerAI()) ? 0 : 2);
					break;
				case 2:
				{
					ETTask eTTask = ETTask.Create((((byte)(0))) != 0);
					((LocalBattleComponent)(self)).WorkerState.TriggerAIQueue.Enqueue(new TriggerAIRequest
					{
						Task = eTTask,
						Barrier = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
					});
					return eTTask;
				}
				}
			}
		}

		private static void TryCompleteInFlightTriggerAI(this LocalBattleComponent self, bool resetCompleted)
		{
			LocalBattleWorkerState localBattleWorkerState = default;
			ETTask triggerAIInFlight = default;
						goto __obf_state_23_default;
			__obf_state_23_0:
				if (((LocalBattleWorkerState)(localBattleWorkerState)).ResetAfterCloseAiRequested)
				{
					return;
				}
				goto IL_0100;
			__obf_state_23_5:
				if (!((LocalBattleWorkerState)(localBattleWorkerState)).IsTriggerAICompleted((localBattleWorkerState.TriggerAIInFlightTicket)))
				{
					goto __obf_state_23_1;
				}
				if (!resetCompleted)
				{
					goto __obf_state_23_0;
				}
				goto IL_0100;
			__obf_state_23_default:
				localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
				triggerAIInFlight = localBattleWorkerState.TriggerAIInFlight;
				if (triggerAIInFlight == null)
				{
					return;
				}
				goto __obf_state_23_5;
			__obf_state_23_1:
				if (((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).SessionId == localBattleWorkerState.TriggerAIInFlightSessionId)
				{
					return;
				}
				goto __obf_state_23_4;
			__obf_state_23_4:
				localBattleWorkerState.TriggerAIInFlight = null;
				localBattleWorkerState.TriggerAIInFlightTicket = 0;
				localBattleWorkerState.TriggerAIInFlightSessionId = 0;
				LocalBattleComponentSystem.RequeueTriggerAIAtFront((LocalBattleComponent)(self), (ETTask)(triggerAIInFlight), ((localBattleWorkerState.TriggerAIInFlightOnlyInBattle ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_23_3:
				{
					localBattleWorkerState.TriggerAIInFlight = null;
					localBattleWorkerState.TriggerAIInFlightTicket = ExprUtility.Multiply((-1691519837), (0));
					localBattleWorkerState.TriggerAIInFlightSessionId = ExprUtility.Multiply((-1691519837), (0));
					((ETTask)(triggerAIInFlight)).SetResult();
					return;
				}
			IL_0100:
				goto __obf_state_23_3;


		}

		private static void RequeueTriggerAIAtFront(this LocalBattleComponent self, ETTask task, bool onlyInBattle)
		{
			LocalBattleWorkerState localBattleWorkerState = default;
			int count = default;
			int num2 = default;
						goto __obf_state_24_default;
			__obf_state_24_default:
				localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
				count = localBattleWorkerState.TriggerAIQueue.Count;
				localBattleWorkerState.TriggerAIQueue.Enqueue(new TriggerAIRequest
				{
					Task = task,
					OnlyInBattle = onlyInBattle
				});
				num2 = 0;
				goto IL_0078;
			__obf_state_24_2:
				if (num2 < count)
				{
					goto __obf_state_24_0;
				}
				return;
			__obf_state_24_0:
				{
					localBattleWorkerState.TriggerAIQueue.Enqueue(localBattleWorkerState.TriggerAIQueue.Dequeue());
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0078;
				}
			IL_0078:
				goto __obf_state_24_2;


		}

		private unsafe static void PumpTriggerAI(this LocalBattleComponent self, IBattleThreadHost host)
		{
			int num = 1;
			LocalBattleWorkerState localBattleWorkerState = default;
			int num2 = default;
			bool onlyInBattle = default;
			long num5 = default;
			ref BattleWorkerCommand reference2 = default;
			BattleWorkerCommand battleWorkerCommand = default;
			BattlePlayerComponent battlePlayerComponent = default;
			BattleExecutionContext battleExecutionContext2 = default;
			int num9 = default;
			long num3 = default;
			bool? flag = default;
			ref BattleWorkerCommand reference = default;
			long sequence = default;
			int kind = default;
			while (true)
			{
				bool? flag2;
				ref BattleWorkerCommand reference3;
				long num6;
				int num7;
				int num8;
				switch (num)
				{
				case 13:
				{
					LocalBattleWorkerState localBattleWorkerState2 = localBattleWorkerState;
					num2 = (localBattleWorkerState2.TriggerAITicket = ExprUtility.Add((localBattleWorkerState2.TriggerAITicket), (1)));
					long num4 = (localBattleWorkerState.CommandSequence += 1);
					onlyInBattle = localBattleWorkerState.TriggerAIQueue.Peek().OnlyInBattle;
					if (!onlyInBattle)
					{
						num5 = num4;
						reference2 = ref battleWorkerCommand;
						num = 9;
					}
					else
					{
						num5 = num4;
						reference2 = ref battleWorkerCommand;
						num = 15;
					}
					break;
				}
				case 0:
				{
					BattlePlayerComponent battlePlayerComp = self.battlePlayerComp;
					if (battlePlayerComp == null)
					{
						battlePlayerComponent = battlePlayerComp;
						num = 6;
					}
					else
					{
						battlePlayerComponent = battlePlayerComp;
						num = 11;
					}
					break;
				}
				case 2:
					flag2 = null;
					goto IL_032c;
				case 3:
					((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).TryAttach();
					return;
				case 9:
					reference3 = ref reference2;
					num6 = num5;
					num7 = 6;
					goto IL_0368;
				case 7:
					if (localBattleWorkerState.HasPendingCommand)
					{
						return;
					}
					num = 13;
					break;
				case 16:
					flag2 = ((BattleExecutionContext)(battleExecutionContext2)).WorkerThreadActive;
					goto IL_032c;
				case 12:
					if (num9 != 0)
					{
						goto IL_00e4;
					}
					num = 7;
					break;
				case 14:
					num3 = ((BattleWorkerSession)(((LocalBattleComponent)(self)).WorkerSession)).SessionId;
					if (num3 != 0L && host != null)
					{
						num = 0;
						break;
					}
					goto IL_00e4;
				case 4:
					num8 = (((((int?)flag == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_033a;
				case 15:
					reference3 = ref reference2;
					num6 = num5;
					num7 = 7;
					goto IL_0368;
				case 5:
					if (localBattleWorkerState.TriggerAIQueue.Count == 0)
					{
						return;
					}
					num = 14;
					break;
				default:
					localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
					LocalBattleComponentSystem.TryCompleteInFlightTriggerAI((LocalBattleComponent)(self), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					LocalBattleComponentSystem.CompleteLeadingBarriers((LocalBattleComponent)(self));
					if (localBattleWorkerState.TriggerAIInFlight == null)
					{
						num = 5;
						break;
					}
					return;
				case 6:
					num8 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_033a;
				case 11:
				{
					BattleExecutionContext battleExecutionContext = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					if (battleExecutionContext == null)
					{
						battleExecutionContext2 = battleExecutionContext;
						num = 2;
					}
					else
					{
						battleExecutionContext2 = battleExecutionContext;
						num = 16;
					}
					break;
				}
				case 10:
					reference = new BattleWorkerCommand(sequence, (BattleWorkerCommandKind)kind, num2, default, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, num3, -1777630766 ^ -9010057660333325870L, (byte)(1) != 0);
					if (!((IBattleThreadHost)(host)).TrySubmit(in *(BattleWorkerCommand*)((UIntPtr)(&battleWorkerCommand))))
					{
						return;
					}
					num = 8;
					break;
				case 8:
					{
						localBattleWorkerState.TriggerAIInFlight = localBattleWorkerState.TriggerAIQueue.Dequeue().Task;
						localBattleWorkerState.TriggerAIInFlightTicket = num2;
						localBattleWorkerState.TriggerAIInFlightSessionId = num3;
						localBattleWorkerState.TriggerAIInFlightOnlyInBattle = onlyInBattle;
						return;
					}
					IL_0368:
					kind = num7;
					sequence = num6;
					reference = ref reference3;
					num = 10;
					break;
					IL_033a:
					num9 = num8;
					num = 12;
					break;
					IL_032c:
					flag = flag2;
					num = 4;
					break;
					IL_00e4:
					num = 3;
					break;
				}
			}
		}

		private static void CompleteLeadingBarriers(this LocalBattleComponent self)
		{
			LocalBattleWorkerState localBattleWorkerState = default;
						goto __obf_state_25_default;
			__obf_state_25_1:
				if (!localBattleWorkerState.TriggerAIQueue.Peek().Barrier)
				{
					return;
				}
				goto __obf_state_25_2;
			__obf_state_25_0:
				if (localBattleWorkerState.TriggerAIQueue.Count > 0)
				{
					goto __obf_state_25_1;
				}
				return;
			__obf_state_25_default:
				localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
				goto IL_0060;
			__obf_state_25_2:
				((ETTask)(localBattleWorkerState.TriggerAIQueue.Dequeue().Task)).SetResult();
				goto IL_0060;
			__obf_state_25_3:
				{
					if (localBattleWorkerState.TriggerAIInFlight == null)
					{
						goto __obf_state_25_0;
					}
					return;
				}
			IL_0060:
				goto __obf_state_25_3;


		}

		private static void CompleteAbortedTriggerAI(this LocalBattleComponent self)
		{
			LocalBattleWorkerState localBattleWorkerState = default;
			ETTask triggerAIInFlight = default;
						goto __obf_state_26_default;
			__obf_state_26_1:
				((ETTask)(localBattleWorkerState.TriggerAIQueue.Dequeue().Task)).SetResult();
				goto IL_0057;
			__obf_state_26_2:
				((ETTask)(triggerAIInFlight)).SetResult();
				goto IL_0057;
			__obf_state_26_3:
				if (localBattleWorkerState.TriggerAIQueue.Count > 0)
				{
					goto __obf_state_26_1;
				}
				return;
			__obf_state_26_default:
				{
					localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
					triggerAIInFlight = localBattleWorkerState.TriggerAIInFlight;
					localBattleWorkerState.TriggerAIInFlight = null;
					localBattleWorkerState.TriggerAIInFlightTicket = 0;
					localBattleWorkerState.TriggerAIInFlightSessionId = 0;
					if (triggerAIInFlight != null)
					{
						goto __obf_state_26_2;
					}
					goto IL_0057;
				}
			IL_0057:
				goto __obf_state_26_3;


		}

		internal static void DropAllTriggerAI(this LocalBattleComponent self)
		{
						goto __obf_state_27_default;
			__obf_state_27_default:
				if (((LocalBattleComponent)(self)).HasPendingTriggerAI())
				{
					goto __obf_state_27_1;
				}
				goto IL_0042;
			__obf_state_27_1:
				Log.Warning((string)("TriggerAI dropped: battle scene destroyed before pending requests ran."));
				goto IL_0042;
			__obf_state_27_0:
				{
					LocalBattleWorkerState localBattleWorkerState = ((LocalBattleComponent)(self)).WorkerState;
					localBattleWorkerState.TriggerAIInFlight = null;
					localBattleWorkerState.TriggerAIInFlightTicket = 0;
					localBattleWorkerState.TriggerAIInFlightSessionId = ExprUtility.Multiply((-1691519837), (0));
					localBattleWorkerState.TriggerAIQueue.Clear();
					return;
				}
			IL_0042:
				goto __obf_state_27_0;


		}
	}
}
