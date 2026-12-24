namespace VGame.FunctionView
{
	[FriendOf(typeof(BattleSettleComponent))]
	public static class BattleSettleComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_BattleSettleComponent_AwakeSystem : AwakeSystem<BattleSettleComponent>
		{
			protected override void Awake(BattleSettleComponent self)
			{
				BattleSettleComponentSystem.Awake((BattleSettleComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_BattleSettleComponent_DestroySystem : DestroySystem<BattleSettleComponent>
		{
			protected override void Destroy(BattleSettleComponent self)
			{
				BattleSettleComponentSystem.Destroy((BattleSettleComponent)(self));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public bool bound;

			public AssetScopeBinder.LoaderLease lease;

			internal bool <OpenReconnectSettleScene>b__0(GameObject instance)
			{
				return bound = AssetScopeBinder.Bind((UnityEngine.Component)(((GameObject)(instance)).transform), (lease));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnRealBattleEnd>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettleComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 7 : 16);
					BattleSettleData battleSettleData = default;
					PVPArenaComponent pVPArenaComponent = default;
					object obj2 = default;
					int num5 = default;
					int num7 = default;
					int num9 = default;
					ETTask<bool> eTTask = default;
					int num13 = default;
					EDungeonType eDungeonType = default;
					BattleTestSession battleTestSession = default;
					DungeonComponent dungeonComponent4 = default;
					DungeonComponent dungeonComponent5 = default;
					BattleSettleInfo battleSettleInfo4 = default;
					object obj5 = default;
					DungeonComponent dungeonComponent2 = default;
					BattleSettleInfo battleSettleInfo2 = default;
					object obj4 = default;
					int num10 = default;
					int num11 = default;
					int num12 = default;
					while (true)
					{
						object obj;
						int num4;
						int num6;
						int num8;
						DungeonComponent dungeonComponent;
						BattleSettleInfo battleSettleInfo;
						object obj3;
						int num3;
						switch (num2)
						{
						case 1:
							PlayerPrefs.SetInt((string)(BattleSettleConst.TestBattleSettleKey), ((int)battleSettleData.MatchResult));
							goto end_IL_0030;
						case 5:
							Log.LogInfo((string)("[Settle] PVP 单局结束，上报 ZoneCsFightPvpEnd"));
							pVPArenaComponent = ((Entity)(((Entity)(self)).ClientScene())).PVPArenaComp();
							if (pVPArenaComponent != null)
							{
								num2 = 10;
								continue;
							}
							goto end_IL_0030;
						case 0:
							obj = obj2;
							num4 = num5;
							num6 = num7;
							num8 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0429;
						case 10:
							((PVPArenaComponent)(pVPArenaComponent)).CaptureBattleReport((BattleSettleComponentSystem.ResolveMvpScore((BattleSettleData)(battleSettleData))), (((byte)(0))) != 0);
							((ETTask<bool>)(((PVPArenaComponent)(pVPArenaComponent)).PVPFightPvpEndReportReq())).Coroutine();
							goto end_IL_0030;
						case 2:
							if (num9 != 0)
							{
								goto end_IL_0030;
							}
							num2 = 4;
							continue;
						case 16:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f1;
						case 14:
						{
							battleSettleData = ((BattleSettleComponent)(self)).GenerateBattleSettleData();
							int num14 = num13;
							EDungeonType eDungeonType2 = eDungeonType;
							if (battleSettleData == null)
							{
								num7 = (int)eDungeonType2;
								num5 = num14;
								obj2 = "[Battle][Settle] 战斗流程：请求预结算，战斗 ID：{0}，战斗类型：{1}，战斗结果：{2}";
								num2 = 0;
							}
							else
							{
								num7 = (int)eDungeonType2;
								num5 = num14;
								obj2 = "[Battle][Settle] 战斗流程：请求预结算，战斗 ID：{0}，战斗类型：{1}，战斗结果：{2}";
								num2 = 8;
							}
							continue;
						}
						default:
						{
							BattleTestSession battleTestSession2 = BattleTestSession.Current;
							if (battleTestSession2 == null)
							{
								battleTestSession = battleTestSession2;
								num2 = 15;
							}
							else
							{
								battleTestSession = battleTestSession2;
								num2 = 19;
							}
							continue;
						}
						case 4:
							dungeonComponent4 = ((Entity)(((Entity)(self)).ClientScene())).DungeonComp();
							num13 = ((DungeonComponent)(dungeonComponent4)).GetDungeonID();
							eDungeonType = ((DungeonComponent)(dungeonComponent4)).GetDungeonType();
							num2 = ((!((DungeonComponent)(dungeonComponent4)).IsBattleBacktracking()) ? 14 : 13);
							continue;
						case 12:
							eTTask = ((ETTask<bool>)(((DungeonComponent)(dungeonComponent5)).RequestFightPvePreSettle((BattleSettleInfo)(battleSettleInfo4), (FightDetail)(obj5)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_01f1;
						case 9:
							dungeonComponent = dungeonComponent2;
							battleSettleInfo = battleSettleInfo2;
							obj3 = null;
							break;
						case 17:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							Log.LogInfo((string)("[Battle][Settle] 战斗流程：回溯中，忽略战斗结束事件，不请求预结算，战斗 ID：{0}，战斗类型：{1}"), (num13), (EDungeonType)((int)eDungeonType));
							goto end_IL_0030;
						case 6:
							Log.LogInfo((string)(obj4), (num10), (EDungeonType)(num11), (((byte)num12)) != 0);
							switch (eDungeonType)
							{
							case EDungeonType.FairMatchPVP:
							case EDungeonType.CustomRoom:
							case EDungeonType.Ladder:
								num2 = 5;
								break;
							default:
								num2 = 3;
								break;
							case EDungeonType.Unknown:
								num2 = 1;
								break;
							case EDungeonType.Cultivation:
							case EDungeonType.Coach:
							case EDungeonType.CultivationNight:
							case EDungeonType.VtuberChallenge:
								num2 = 11;
								break;
							}
							continue;
						case 15:
							num3 = 0;
							goto IL_03f7;
						case 11:
						{
							DungeonComponent dungeonComponent3 = dungeonComponent4;
							BattleSettleInfo battleSettleInfo3 = BattleSettleUtils.ConvertSettleDataToServer((BattleSettleData)(battleSettleData));
							if (battleSettleData == null)
							{
								battleSettleInfo2 = battleSettleInfo3;
								dungeonComponent2 = dungeonComponent3;
								num2 = 9;
							}
							else
							{
								battleSettleInfo2 = battleSettleInfo3;
								dungeonComponent2 = dungeonComponent3;
								num2 = 20;
							}
							continue;
						}
						case 18:
							((ETTask<bool>)(eTTask)).GetResult();
							goto end_IL_0030;
						case 3:
							Log.LogWarning((string)("[Battle][Settle] 战斗流程：请求预结算失败，未知战斗类型：{0}"), (EDungeonType)((int)eDungeonType));
							goto end_IL_0030;
						case 20:
							dungeonComponent = dungeonComponent2;
							battleSettleInfo = battleSettleInfo2;
							obj3 = battleSettleData.FightDetail;
							break;
						case 8:
							obj = obj2;
							num4 = num5;
							num6 = num7;
							num8 = (((BattleSettleData)(battleSettleData)).IsWin ? 1 : 0);
							goto IL_0429;
						case 19:
							{
								num3 = (((BattleTestSession)(battleTestSession)).Owns((Entity)(self)) ? 1 : 0);
								goto IL_03f7;
							}
							IL_03f7:
							num9 = num3;
							num2 = 2;
							continue;
							IL_01f1:
							num2 = 18;
							continue;
							IL_0429:
							num12 = num8;
							num11 = num6;
							num10 = num4;
							obj4 = obj;
							num2 = 6;
							continue;
						}
						obj5 = obj3;
						battleSettleInfo4 = battleSettleInfo;
						dungeonComponent5 = dungeonComponent;
						num2 = 12;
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
		private struct <OpenReconnectSettleScene>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<SceneCharacterManager> <>t__builder;

			public BattleSettlementData viewData;

			private <>c__DisplayClass2_0 <>8__1;

			public Func<bool> isCurrent;

			private TaskAwaiter<GameObject> <>u__1;

			private object <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneCharacterManager sceneCharacterManager;
				try
				{
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							<>8__1 = new <>c__DisplayClass2_0();
							<>8__1.lease = AssetScopeBinder.AcquireLoader((string)("BattleSettlementReconnect"));
							<>8__1.bound = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_003c;
							}
							break;
						}
						break;
						IL_003c:
						num2 = 0;
					}
					try
					{
						num2 = ((num == 0) ? 1 : 2);
						ETTask<SceneCharacterManager> eTTask = default;
						TaskAwaiter<GameObject> taskAwaiter = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask<SceneCharacterManager>)<>u__2;
								<>u__2 = null;
								num = (<>1__state = -1);
								goto IL_01b7;
							case 4:
								taskAwaiter = BattleSettleUtils.PreloadBattleSettlementUI((<>8__1.lease)).GetAwaiter();
								if (!taskAwaiter.IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_029a;
							case 5:
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__2 = eTTask;
								((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<SceneCharacterManager>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								taskAwaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_029a;
							case 6:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = taskAwaiter;
								((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter<GameObject>*)((UIntPtr)(&taskAwaiter)), ref this);
								return;
							default:
								num2 = ((num != (1)) ? 4 : 3);
								continue;
							case 0:
							{
								GameObject result = taskAwaiter.GetResult();
								eTTask = ((ETTask<SceneCharacterManager>)(BattleSettleUtils.ShowBattleSettleScene((viewData), (GameObject)(result), (<>8__1.lease), (Func<bool>)(isCurrent), (Func<GameObject, bool>)((Func<GameObject, bool>)((GameObject instance) => <>8__1.bound = AssetScopeBinder.Bind((UnityEngine.Component)(((GameObject)(instance)).transform), (<>8__1.lease))))))).GetAwaiter();
								if (!((ETTask<SceneCharacterManager>)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_01b7;
							}
							case 7:
								{
									sceneCharacterManager = ((ETTask<SceneCharacterManager>)(eTTask)).GetResult();
									break;
								}
								IL_01b7:
								num2 = 7;
								continue;
								IL_029a:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 2:
								AssetScopeBinder.Release((<>8__1.lease));
								break;
							case 0:
								if (!<>8__1.bound)
								{
									num2 = 2;
									continue;
								}
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((SceneCharacterManager)(sceneCharacterManager));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenSettlementScene>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<SceneCharacterManager> <>t__builder;

			public Scene scene;

			public BattleSettlementData viewData;

			public Func<bool> isCurrent;

			private AssetScopeBinder.LoaderLease <lease>5__2;

			private object <>u__1;

			private TaskAwaiter<GameObject> <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneCharacterManager sceneCharacterManager;
				try
				{
					int num2 = num switch
					{
						1 => 1, 
						2 => 3, 
						0 => 4, 
						_ => 2, 
					};
					ETTask<SceneCharacterManager> eTTask = default;
					TaskAwaiter<GameObject> taskAwaiter = default;
					BattleSettleComponent battleSettleComponent2 = default;
					BattleSettleComponent battleSettleComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask<SceneCharacterManager>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0298;
						case 3:
							eTTask = (ETTask<SceneCharacterManager>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0071;
						case 11:
							eTTask = ((ETTask<SceneCharacterManager>)(BattleSettleComponentSystem.OpenReconnectSettleScene((viewData), (Func<bool>)(isCurrent)))).GetAwaiter();
							if (!((ETTask<SceneCharacterManager>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0298;
						case 9:
							sceneCharacterManager = ((ETTask<SceneCharacterManager>)(eTTask)).GetResult();
							break;
						case 10:
						{
							GameObject result = taskAwaiter.GetResult();
							eTTask = ((ETTask<SceneCharacterManager>)(BattleSettleUtils.ShowBattleSettleScene((viewData), (GameObject)(result), (<lease>5__2), (Func<bool>)(isCurrent), (Func<GameObject, bool>)(null)))).GetAwaiter();
							if (!((ETTask<SceneCharacterManager>)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0071;
						}
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<SceneCharacterManager>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							taskAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_025f;
						case 0:
							battleSettleComponent2.SettlementScenePrefabTask = BattleSettleUtils.PreloadBattleSettlementUI((<lease>5__2));
							goto IL_01f3;
						case 13:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<SceneCharacterManager>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							<lease>5__2 = battleSettleComponent.SettlementLease;
							battleSettleComponent2 = battleSettleComponent;
							if (battleSettleComponent2.SettlementScenePrefabTask == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_01f3;
						default:
							battleSettleComponent = ((Entity)(scene)).GetComponent<BattleSettleComponent>();
							num2 = ((battleSettleComponent != null) ? 7 : 11);
							continue;
						case 12:
							num = (<>1__state = 1);
							<>u__2 = taskAwaiter;
							((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter<GameObject>*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 5:
							taskAwaiter = battleSettleComponent.SettlementScenePrefabTask.GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_025f;
						case 6:
							{
								sceneCharacterManager = ((ETTask<SceneCharacterManager>)(eTTask)).GetResult();
								break;
							}
							IL_0298:
							num2 = 9;
							continue;
							IL_0071:
							num2 = 6;
							continue;
							IL_01f3:
							num2 = 5;
							continue;
							IL_025f:
							num2 = 10;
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
					<lease>5__2 = default;
					((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<lease>5__2 = default;
				((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((SceneCharacterManager)(sceneCharacterManager));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[EntitySystem]
		private static void Awake(this BattleSettleComponent self)
		{
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_RealBattleEnd>)(new Action<Evt_RealBattleEnd>(self.OnEvt_RealBattleEnd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_OpenBattleSettlementWinner>)(new Action<Evt_UI_OpenBattleSettlementWinner>(BattleSettleUtils.OnOpenBattleSettlementWinner)), (((byte)(0))) != 0);
			self.SettlementLease = AssetScopeBinder.AcquireLoader((string)("BattleSettlement"));
			self.SettlementScenePrefabTask = BattleSettleUtils.PreloadBattleSettlementUI((self.SettlementLease));
		}

		[AsyncStateMachine(typeof(<OpenSettlementScene>d__1))]
		internal unsafe static ETTask<SceneCharacterManager> OpenSettlementScene(Scene scene, BattleSettlementData viewData, Func<bool> isCurrent)
		{
			<OpenSettlementScene>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<SceneCharacterManager>.Create();
			obj.scene = scene;
			obj.viewData = viewData;
			obj.isCurrent = isCurrent;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleComponentSystem.<OpenSettlementScene>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenReconnectSettleScene>d__2))]
		private unsafe static ETTask<SceneCharacterManager> OpenReconnectSettleScene(BattleSettlementData viewData, Func<bool> isCurrent)
		{
			<OpenReconnectSettleScene>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<SceneCharacterManager>.Create();
			obj.viewData = viewData;
			obj.isCurrent = isCurrent;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleComponentSystem.<OpenReconnectSettleScene>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void OnEvt_RealBattleEnd(this BattleSettleComponent self, Evt_RealBattleEnd evt)
		{
			((ETTask)(BattleSettleComponentSystem.OnRealBattleEnd((BattleSettleComponent)(self)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnRealBattleEnd>d__4))]
		private unsafe static ETTask OnRealBattleEnd(this BattleSettleComponent self)
		{
			<OnRealBattleEnd>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleComponentSystem.<OnRealBattleEnd>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static int ResolveMvpScore(BattleSettleData settleData)
		{
			object obj = settleData?.Characters;
			int num = 0;
			List<CharacterSettleData> list = default;
			CharacterSettleData current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				default:
					list = (List<CharacterSettleData>)obj;
					num = ((list == null) ? 2 : 1);
					break;
				case 1:
				{
					long num2 = 0;
					List<CharacterSettleData>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_009c:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_007c;
									}
									num = 0;
									continue;
								default:
									current = enumerator.Current;
									if (current.score > num2)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									num2 = current.score;
									break;
								}
								goto IL_009c;
								continue;
								end_IL_007c:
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
						_ => (int)num2, 
					};
				}
				}
			}
		}

		public static BattleSettleData GenerateBattleSettleData(this BattleSettleComponent self)
		{
			int num = 6;
			bool flag = default;
			Scene scene = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			BattleSettleSource battleSettleSource = default;
			while (true)
			{
				bool flag2;
				switch (num)
				{
				case 2:
					flag = ((BattleSettleComponent)(self)).CheckIsWinFromBattle();
					goto IL_00bd;
				default:
				{
					scene = ((Entity)(self)).CurrentScene();
					Scene scene2 = scene;
					TraceRt.ViewEnter((274870203));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					flag = (byte)(0) != 0;
					if (battleWorldSnapshot != null)
					{
						num = 4;
						break;
					}
					goto IL_00bd;
				}
				case 0:
					if (num2 == 0)
					{
						num = 2;
						break;
					}
					goto IL_00bd;
				case 5:
					flag2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).Fail;
					goto IL_00fa;
				case 4:
				{
					BattleSettleSource battleSettleSource2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).Settle;
					if (battleSettleSource2 == null)
					{
						battleSettleSource = battleSettleSource2;
						num = 5;
					}
					else
					{
						battleSettleSource = battleSettleSource2;
						num = 1;
					}
					break;
				}
				case 1:
					flag2 = battleSettleSource.Fail;
					goto IL_00fa;
				case 3:
					{
						BattleSettleData battleSettleData = BattleSettleUtils.CreateSettleDataFromBattle(((flag ? ((byte)1) : ((byte)0))) != 0, (Scene)(scene));
						((BattleSettleComponent)(self)).SetBattleSettleData((BattleSettleData)(battleSettleData));
						return battleSettleData;
					}
					IL_00bd:
					num = 3;
					break;
					IL_00fa:
					num2 = (flag2 ? 1 : 0);
					num = 0;
					break;
				}
			}
		}

		[EntitySystem]
		private static void Destroy(this BattleSettleComponent self)
		{
			BattleSettleSceneHelper.DestroySceneForOwner((BattleSettleComponent)(self));
			AssetScopeBinder.Release((self.SettlementLease));
			self.SettlementLease = default;
			self.SettlementScenePrefabTask = null;
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_RealBattleEnd>)(new Action<Evt_RealBattleEnd>(self.OnEvt_RealBattleEnd)));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_OpenBattleSettlementWinner>)(new Action<Evt_UI_OpenBattleSettlementWinner>(BattleSettleUtils.OnOpenBattleSettlementWinner)));
		}

		public static void BattleSettlementStart(this BattleSettleComponent self)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene scene = ((Entity)(self)).ClientScene();
			TraceRt.ViewEnter((197825252));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
			TraceRt.ViewExit();
		}

		public static bool CheckIsWinFromBattle(this BattleSettleComponent self)
		{
			int num = 4;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleSettleSource battleSettleSource = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = ((BattleWorldSnapshot)(battleWorldSnapshot)).Settle;
					goto IL_00f1;
				case 6:
					if (!battleSettleSource.Fail)
					{
						num = 0;
						break;
					}
					goto IL_00d5;
				case 5:
					battleSettleSource = (BattleSettleSource)obj2;
					if (battleSettleSource == null)
					{
						num = 2;
						break;
					}
					goto IL_00ba;
				default:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((429407247));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						obj = null;
						goto IL_00f1;
					}
					num = 1;
					break;
				}
				case 0:
					return battleSettleSource.WinnerTeamId == ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
				case 2:
					Log.Error((string)("[Settle] CheckIsWinFromBattle settle source is null"));
					goto IL_00ba;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_00f1:
					obj2 = obj;
					num = 5;
					break;
					IL_00d5:
					num = 3;
					break;
					IL_00ba:
					if (battleSettleSource != null)
					{
						num = 6;
						break;
					}
					goto IL_00d5;
				}
			}
		}

		public static BattleSettleData GetBattleSettleData(this BattleSettleComponent self)
		{
			return self.SettleData;
		}

		public static void SetBattleSettleData(this BattleSettleComponent self, BattleSettleData data)
		{
			self.SettleData = data;
		}

		public static void ClearBattleSettleData(this BattleSettleComponent self)
		{
			self.SettleData = null;
		}
	}
}
