namespace VGame.FunctionView
{
	[FriendOf(typeof(TerrainViewComponent))]
	public static class TerrainViewComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_TerrainViewComponent_AwakeSystem : AwakeSystem<TerrainViewComponent>
		{
			protected override void Awake(TerrainViewComponent self)
			{
				TerrainViewComponentSystem.Awake((TerrainViewComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_TerrainViewComponent_DestroySystem : DestroySystem<TerrainViewComponent>
		{
			protected override void Destroy(TerrainViewComponent self)
			{
				TerrainViewComponentSystem.Destroy((TerrainViewComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CreateQueued>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int logicId;

			public TerrainViewComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 4 : 2);
							UnitView unitView = default;
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 3:
									if (!((Entity)(unitView)).IsDisposed)
									{
										num2 = 0;
										continue;
									}
									break;
								default:
									unitView = UnitViewRegistry.ViewOf((logicId));
									if (unitView != null)
									{
										num2 = 3;
										continue;
									}
									break;
								case 0:
									eTTask = ((ETTask)(((UnitView)(unitView)).CreateGameObjectAsync())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 5;
										continue;
									}
									goto IL_00c2;
								case 1:
									((ETTask)(eTTask)).GetResult();
									break;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00c2;
								case 5:
									{
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									}
									IL_00c2:
									num2 = 1;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 3;
							while (true)
							{
								switch (num2)
								{
								case 1:
									self.CreatingCount -= ExprUtility.Xor((-2097817526), (-2097817525));
									break;
								case 2:
									if (!((Entity)(self)).IsDisposed)
									{
										num2 = 1;
										continue;
									}
									break;
								case 0:
									if (self != null)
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
		private struct <WaitComplete>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TerrainViewComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							break;
						default:
							((TerrainViewComponent)(self)).TryGetRoot();
							goto IL_011a;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_011a;
						case 4:
							{
								if (self.CreatingCount > 0)
								{
									num2 = 2;
									continue;
								}
								goto end_IL_002c;
							}
							IL_011a:
							num2 = 4;
							continue;
						}
						num2 = 0;
						continue;
						end_IL_002c:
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[EntitySystem]
		private static void Awake(this TerrainViewComponent self)
		{
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_RoundScoreEvent>)(new Action<Evt_RoundScoreEvent>(self.OnRoundScore)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_ResetRoundScore>)(new Action<Evt_ResetRoundScore>(self.OnResetRoundScore)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnPointEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		[EntitySystem]
		private static void Destroy(this TerrainViewComponent self)
		{
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_RoundScoreEvent>)(new Action<Evt_RoundScoreEvent>(self.OnRoundScore)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_ResetRoundScore>)(new Action<Evt_ResetRoundScore>(self.OnResetRoundScore)));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnPointEvent)));
		}

		public static void EnqueueGameObject(this TerrainViewComponent self, int logicId)
		{
			self.CreatingCount = ExprUtility.Add((self.CreatingCount), (1));
			((ETTask)(TerrainViewComponentSystem.CreateQueued((TerrainViewComponent)(self), (logicId)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<CreateQueued>d__3))]
		private unsafe static ETTask CreateQueued(TerrainViewComponent self, int logicId)
		{
			<CreateQueued>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.logicId = logicId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TerrainViewComponentSystem.<CreateQueued>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void TryGetRoot(this TerrainViewComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TerrainViewComponent)(self)).InitPos = (((Transform)(((GameObject)(((TerrainViewComponent)(self)).TerrainRoot)).transform)).position);
					return;
				}
				Scene scene = ((Entity)(self)).ClientScene();
				TraceRt.ViewEnter((409646946));
				SceneLoaderComponent sceneLoaderComponent = ((Entity)(scene)).GetOrAddComponent<SceneLoaderComponent>();
				TraceRt.ViewExit();
				SceneLoaderComponent sceneLoaderComponent2 = sceneLoaderComponent;
				((TerrainViewComponent)(self)).TerrainRoot = (GameObject)(((SceneLoaderComponent)(sceneLoaderComponent2)).CurrentScene);
				if ((UnityEngine.Object)(((TerrainViewComponent)(self)).TerrainRoot) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<WaitComplete>d__5))]
		public unsafe static ETTask WaitComplete(this TerrainViewComponent self)
		{
			<WaitComplete>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TerrainViewComponentSystem.<WaitComplete>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		internal unsafe static void MoveWorldToBattleCenter(Scene scene, int? ownerLogicId = null)
		{
			if (scene == null)
			{
				return;
			}
			int num = 9;
			BattleWorldSnapshot battleWorldSnapshot = default;
			TSVector tSVector3 = default;
			TerrainViewComponent terrainViewComponent = default;
			Vector3 vector = default;
			TSVector tSVector = default;
			StaticInstanceManager staticInstanceManager = default;
			TSVector tSVector2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).TryPositionOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((1)).TeamId))), out *(TSVector*)((UIntPtr)(&tSVector3))))
					{
						return;
					}
					num = 6;
					break;
				default:
					terrainViewComponent = ((Entity)(scene)).GetComponent<TerrainViewComponent>();
					if (terrainViewComponent == null)
					{
						return;
					}
					num = 5;
					break;
				case 2:
					num = (ownerLogicId.HasValue ? 8 : 3);
					break;
				case 5:
					if ((UnityEngine.Object)(((TerrainViewComponent)(terrainViewComponent)).TerrainRoot) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 7:
				{
					TraceRt.ViewEnter((150434890));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 2;
					break;
				}
				case 0:
				{
					Vector3 vector2 = ((Transform)(((GameObject)(((TerrainViewComponent)(terrainViewComponent)).TerrainRoot)).transform)).position;
					vector = ((tSVector).ToVector3()) - (vector2);
					vector.y = 1913848805;
					Transform transform = ((GameObject)(((GameObject)(((TerrainViewComponent)(terrainViewComponent)).TerrainRoot)).gameObject)).transform;
					((Transform)(transform)).position = ((((Transform)(transform)).position) + (vector));
					staticInstanceManager = ((GameObject)(((GameObject)(((TerrainViewComponent)(terrainViewComponent)).TerrainRoot)).gameObject)).GetComponentInChildren<StaticInstanceManager>();
					if ((UnityEngine.Object)(staticInstanceManager) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					return;
				}
				case 8:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).TryPositionOf((ownerLogicId.Value), out *(TSVector*)((UIntPtr)(&tSVector))))
					{
						return;
					}
					goto IL_0293;
				case 3:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount >= 2)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryPositionOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((0)).TeamId))), out *(TSVector*)((UIntPtr)(&tSVector2))))
					{
						num = 1;
						break;
					}
					return;
				case 10:
					((StaticInstanceManager)(staticInstanceManager)).MoveAllInstancePos((vector));
					return;
				case 6:
					{
						tSVector = ((tSVector2) + (tSVector3)) / ((FP)(2));
						goto IL_0293;
					}
					IL_0293:
					num = 0;
					break;
				}
			}
		}

		private static void OnRoundScore(this TerrainViewComponent self, Evt_RoundScoreEvent evt)
		{
			int num = 11;
			BattleWorldSnapshot battleWorldSnapshot = default;
			RedBlueSwitchManager redBlueSwitchManager = default;
			TerrainViewComponent terrainViewComponent = default;
			int num3 = default;
			TerrainViewComponent terrainViewComponent3 = default;
			int num5 = default;
			while (true)
			{
				int num2;
				TerrainViewComponent terrainViewComponent2;
				int num4;
				switch (num)
				{
				case 7:
				{
					Scene scene = ((Entity)(self)).DomainScene();
					TraceRt.ViewEnter((144290999));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 5;
					break;
				}
				case 3:
					((ETTask)(((RedBlueSwitchManager)(redBlueSwitchManager)).SwitchRedFunction((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				case 0:
					num2 = 0;
					goto IL_01d5;
				case 10:
					((TerrainViewComponent)(terrainViewComponent)).RoundScoreType = (ERoundScoreType)(num3);
					redBlueSwitchManager = ((GameObject)(((TerrainViewComponent)(self)).TerrainRoot)).GetComponentInChildren<RedBlueSwitchManager>();
					if ((UnityEngine.Object)(redBlueSwitchManager) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				case 6:
					num2 = ((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == evt.TeamId) ? 1 : 0);
					goto IL_01d5;
				case 5:
					num = ((evt.TeamId == 0) ? 0 : 6);
					break;
				case 1:
					terrainViewComponent2 = terrainViewComponent3;
					num4 = 1;
					goto IL_01fc;
				case 9:
					if (num5 == 0)
					{
						terrainViewComponent3 = self;
						num = 4;
					}
					else
					{
						terrainViewComponent3 = self;
						num = 1;
					}
					break;
				case 4:
					terrainViewComponent2 = terrainViewComponent3;
					num4 = 2;
					goto IL_01fc;
				case 2:
					((ETTask)(((RedBlueSwitchManager)(redBlueSwitchManager)).SwitchBlueFunction((((byte)(1))) != 0))).Coroutine();
					return;
				case 8:
					num = ((((TerrainViewComponent)(self)).RoundScoreType != (ERoundScoreType)(1)) ? 3 : 2);
					break;
				default:
					{
						if (evt.isWinner)
						{
							num = 7;
							break;
						}
						return;
					}
					IL_01fc:
					num3 = num4;
					terrainViewComponent = terrainViewComponent2;
					num = 10;
					break;
					IL_01d5:
					num5 = num2;
					num = 9;
					break;
				}
			}
		}

		private static void OnResetRoundScore(this TerrainViewComponent self, Evt_ResetRoundScore evt)
		{
			TerrainViewComponentSystem.ResetRoundScore((TerrainViewComponent)(self));
		}

		private static void OnPointEvent(this TerrainViewComponent self, Evt_PointEvent evt)
		{
						goto __obf_state_333_default;
			__obf_state_333_0:
				TerrainViewComponentSystem.ResetRoundScore((TerrainViewComponent)(self));
				return;
			__obf_state_333_default:
				if (evt.EventID != BPDef.RoundEndEvtID)
				{
					goto __obf_state_333_1;
				}
				goto IL_0055;
			__obf_state_333_1:
				{
					if (evt.EventID == BPDef.BattleEnd)
					{
						goto IL_0055;
					}
					return;
				}
			IL_0055:
				goto __obf_state_333_0;


		}

		private static void ResetRoundScore(this TerrainViewComponent self)
		{
			int num = 0;
			ERoundScoreType eRoundScoreType = default;
			GameObject gameObject2 = default;
			RedBlueSwitchManager redBlueSwitchManager = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					if (eRoundScoreType == (ERoundScoreType)2)
					{
						num = 5;
						continue;
					}
					return;
				default:
				{
					eRoundScoreType = ((TerrainViewComponent)(self)).RoundScoreType;
					((TerrainViewComponent)(self)).RoundScoreType = (ERoundScoreType)(0);
					GameObject gameObject = ((TerrainViewComponent)(self)).TerrainRoot;
					if ((object)gameObject == null)
					{
						gameObject2 = gameObject;
						num = 4;
					}
					else
					{
						gameObject2 = gameObject;
						num = 6;
					}
					continue;
				}
				case 5:
					((ETTask)(((RedBlueSwitchManager)(redBlueSwitchManager)).SwitchRedFunction((((byte)(0))) != 0))).Coroutine();
					return;
				case 3:
					((ETTask)(((RedBlueSwitchManager)(redBlueSwitchManager)).SwitchBlueFunction((((byte)(0))) != 0))).Coroutine();
					return;
				case 1:
					redBlueSwitchManager = (RedBlueSwitchManager)obj2;
					if ((UnityEngine.Object)(redBlueSwitchManager) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					obj = null;
					break;
				case 6:
					obj = ((GameObject)(gameObject2)).GetComponentInChildren<RedBlueSwitchManager>();
					break;
				case 2:
					num = ((eRoundScoreType == (ERoundScoreType)(1)) ? 3 : 7);
					continue;
				}
				obj2 = obj;
				num = 1;
			}
		}
	}
}
