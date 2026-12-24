namespace VGame.FunctionView
{
	[FriendOf(typeof(UnitView))]
	public static class UnitViewGameObjectSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BuildGameObject>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UnitView view;

			public bool asyncInstantiate;

			private Scene <scene>5__2;

			private GameObjectComponent <gameObjectComponent>5__3;

			private CameraComponent <cameraComponent>5__4;

			private CCharacter <conf>5__5;

			private object <>u__1;

			private CPuppet <conf>5__6;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 1;
					GameObject gameObject = default;
					ETTask<GameObject> eTTask = default;
					EntityMono entityMono = default;
					CharacterAnimator characterAnimator = default;
					Animator animator = default;
					CBattleItem cBattleItem = default;
					UnitView unitView7 = default;
					Animator animator3 = default;
					GameObjectComponent gameObjectComponent = default;
					object obj = default;
					Animator animator2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if ((UnityEngine.Object)(((GameObjectComponent)(<gameObjectComponent>5__3)).GameObject) != (UnityEngine.Object)(null))
							{
								goto end_IL_002b;
							}
							goto IL_007d;
						case 2:
							if (view != null)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_002b;
						default:
							if ((uint)num > (uint)2)
							{
								num2 = 2;
								continue;
							}
							break;
						case 6:
							((UnitView)(view)).CreatingGameObject = (((byte)(1))) != 0;
							break;
						case 3:
							if (((Entity)(view)).IsDisposed)
							{
								goto end_IL_002b;
							}
							num2 = 5;
							continue;
						case 5:
							<scene>5__2 = ((Entity)(view)).DomainScene();
							gameObject = null;
							<gameObjectComponent>5__3 = ((Entity)(view)).GetComponent<GameObjectComponent>();
							if (<gameObjectComponent>5__3 != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_007d;
						case 0:
							{
								if (((UnitView)(view)).CreatingGameObject)
								{
									goto end_IL_002b;
								}
								num2 = 6;
								continue;
							}
							IL_007d:
							num2 = 0;
							continue;
						}
						try
						{
							num2 = num switch
							{
								2 => 20, 
								1 => 60, 
								0 => 3, 
								_ => 59, 
							};
							while (true)
							{
								object obj2;
								switch (num2)
								{
								case 23:
									Log.LogError((string)("Cannot Load Puppet Prefab {0}"), (((CUnit)(<conf>5__6)).Id));
									break;
								case 69:
									gameObject = ((ETTask<GameObject>)(eTTask)).GetResult();
									if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
									{
										num2 = 44;
										continue;
									}
									goto IL_093f;
								case 39:
									if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
									{
										num2 = 70;
										continue;
									}
									goto IL_093f;
								case 65:
									if (!BattleBackupResComponentSystem.RequestResFor((UnitView)(view)))
									{
										num2 = 23;
										continue;
									}
									break;
								case 21:
									<cameraComponent>5__4 = ((Entity)(<scene>5__2)).GetComponent<CameraComponent>();
									num2 = ((((UnitView)(view)).Type != (EEntityType)(1)) ? 27 : 5);
									continue;
								case 35:
									if (((UnitView)(view)).Type != (EEntityType)2)
									{
										num2 = 68;
										continue;
									}
									goto IL_040d;
								case 68:
									if (((UnitView)(view)).Type != (EEntityType)(4))
									{
										num2 = 63;
										continue;
									}
									goto IL_040d;
								case 18:
									if ((UnityEngine.Object)(((GameObjectComponent)(<gameObjectComponent>5__3)).GameObject) != (UnityEngine.Object)(null))
									{
										break;
									}
									goto IL_1332;
								case 62:
									if (!((Entity)(view)).IsDisposed)
									{
										num2 = 36;
										continue;
									}
									break;
								case 12:
									((GameObject)(gameObject)).Active((((byte)(0))) != 0);
									goto IL_0a42;
								case 33:
									((GameObjectComponent)(<gameObjectComponent>5__3)).SetGameObject((GameObject)(gameObject));
									entityMono = ((GameObject)(gameObject)).GetComponent<EntityMono>();
									if ((UnityEngine.Object)(entityMono) == (UnityEngine.Object)(null))
									{
										num2 = 54;
										continue;
									}
									goto IL_0d42;
								case 44:
									if (!((Entity)(view)).IsDisposed)
									{
										num2 = 61;
										continue;
									}
									break;
								case 34:
									if (BattleBackupResComponentSystem.TryDeferPrefab((UnitView)(view), (string)(((CUnit)(<conf>5__5)).Prefab)))
									{
										break;
									}
									goto IL_0957;
								case 31:
									characterAnimator = ((GameObject)(gameObject)).GetComponent<CharacterAnimator>();
									if ((UnityEngine.Object)(characterAnimator) == (UnityEngine.Object)(null))
									{
										num2 = 42;
										continue;
									}
									goto IL_0fc0;
								case 24:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 67:
									<conf>5__6 = null;
									goto IL_1332;
								case 58:
								{
									((GameObjectComponent)(<gameObjectComponent>5__3)).SetGameObject((GameObject)(gameObject));
									GameScene gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(<scene>5__2)).Id));
									GameObject gameObject2 = new GameObject("PBCamLookRoot");
									((GameObjectComponent)(<gameObjectComponent>5__3)).PBCamLookRoot = (GameObject)(gameObject2);
									((Transform)(((GameObject)(gameObject2)).transform)).SetParent((Transform)(((GameObject)(gameObject)).transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									((Transform)(((GameObject)(gameObject2)).transform)).localPosition = (new Vector3(1913848805, 1908845755, 1913848805));
									CamLookRootComponent camLookRootComponent = ((GameObject)(gameObject2)).AddComponent<CamLookRootComponent>();
									((CameraComponent)(<cameraComponent>5__4)).AddCLR((CamLookRootComponent)(camLookRootComponent));
									camLookRootComponent.bPreBattle = (byte)(1) != 0;
									((CamLookRootComponent)(camLookRootComponent)).InitBip((string)(((CCharacter)(<conf>5__5)).PrebattleLookAt));
									if (((GameScene)(gameScene)).SceneType == (ESceneType)(4))
									{
										num2 = 6;
										continue;
									}
									goto IL_029e;
								}
								case 2:
									((AnimancerComponent)(characterAnimator)).Animator = (Animator)(animator);
									((AnimancerComponent)(characterAnimator)).ActionOnDisable = (AnimancerComponent.DisableAction)2;
									((CharacterAnimator)(characterAnimator)).BindAnimContext();
									goto IL_040d;
								case 4:
									eTTask = ((ETTask<GameObject>)(UnitViewGameObjectSystem.InstantiateUnitPrefab((UnitView)(view), (GameObjectComponent)(<gameObjectComponent>5__3), (string)(((CUnit)(cBattleItem)).Prefab), ((asyncInstantiate ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
									if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
									{
										num2 = 28;
										continue;
									}
									goto IL_0386;
								case 47:
									if (ResManager.Load((string)(((CUnit)(<conf>5__5)).Prefab)) != null)
									{
										num2 = 51;
										continue;
									}
									goto IL_10fa;
								case 57:
									((GameObjectComponent)(<gameObjectComponent>5__3)).SetParent((Transform)(((GlobalComponent)(GlobalComponent.Instance)).Unit));
									goto IL_11b9;
								case 22:
									eTTask = ((ETTask<GameObject>)(UnitViewGameObjectSystem.InstantiateUnitPrefab((UnitView)(view), (GameObjectComponent)(<gameObjectComponent>5__3), (string)(((CUnit)(<conf>5__6)).Prefab), ((asyncInstantiate ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
									if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
									{
										num2 = 24;
										continue;
									}
									goto IL_10ee;
								case 32:
									if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
									{
										num2 = 0;
										continue;
									}
									goto IL_0453;
								case 20:
									eTTask = (ETTask<GameObject>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_10ee;
								case 37:
									obj2 = ((Entity)(unitView7)).GetComponent<GameObjectComponent>();
									goto IL_1384;
								case 63:
									UnitViewGameObjectSystem.LogUnitGo((UnitView)(view), (GameObject)(gameObject), (string)("no-animator"));
									goto IL_040d;
								case 3:
									eTTask = (ETTask<GameObject>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_133e;
								case 27:
									num2 = ((((UnitView)(view)).Type != (EEntityType)2) ? 19 : 9);
									continue;
								case 70:
									Log.LogError((string)("Cannot Load Npc Prefab {0}"), (((CUnit)(<conf>5__5)).Id));
									break;
								case 30:
									obj2 = null;
									goto IL_1384;
								case 48:
									<conf>5__6 = ((UnitView)(view)).GetConfig<CPuppet>();
									if (<conf>5__6 != null)
									{
										num2 = 25;
										continue;
									}
									goto IL_09b3;
								case 10:
									if (!(UnityEngine.Object)(((GameObjectComponent)(<gameObjectComponent>5__3)).GameObject) != (UnityEngine.Object)(null))
									{
										num2 = 16;
										continue;
									}
									break;
								case 14:
									((Animator)(animator3)).applyRootMotion = (((byte)(0))) != 0;
									goto IL_09b3;
								case 15:
									((GameObjectComponent)(<gameObjectComponent>5__3)).SetGameObject((GameObject)(gameObject));
									goto IL_1332;
								case 66:
									gameObject = ((ETTask<GameObject>)(eTTask)).GetResult();
									num2 = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 38 : 15);
									continue;
								case 46:
									<conf>5__5 = null;
									goto IL_1332;
								case 28:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 8:
									gameObject = ((ETTask<GameObject>)(eTTask)).GetResult();
									num2 = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 17 : 62);
									continue;
								case 6:
								{
									UnitView unitView8 = view;
									int num8 = 0;
									TraceRt.ViewEnter((198746616));
									((Entity)(unitView8)).AddComponent<CharacterCameraComponent>((((byte)num8)) != 0);
									TraceRt.ViewExit();
									GameObject gameObject3 = new GameObject("CamLookRoot");
									((GameObjectComponent)(<gameObjectComponent>5__3)).CamLookRoot = (GameObject)(gameObject3);
									((Transform)(((GameObject)(gameObject3)).transform)).SetParent((Transform)(((GameObject)(gameObject)).transform), (((byte)(0))) != 0);
									((Transform)(((GameObject)(gameObject3)).transform)).localPosition = (new Vector3(1913848805, 1908845755, 1913848805));
									CamLookRootComponent camLookRootComponent2 = ((GameObject)(gameObject3)).AddComponent<CamLookRootComponent>();
									((CameraComponent)(<cameraComponent>5__4)).AddCLR((CamLookRootComponent)(camLookRootComponent2));
									((CamLookRootComponent)(camLookRootComponent2)).InitBip((string)(""));
									GameObject gameObject4 = new GameObject("FixedCamLookRoot");
									((GameObjectComponent)(<gameObjectComponent>5__3)).FixedCamLookRoot = (GameObject)(gameObject4);
									((Transform)(((GameObject)(gameObject4)).transform)).SetParent((Transform)(((GameObject)(gameObject)).transform), (((byte)(0))) != 0);
									((Transform)(((GameObject)(gameObject4)).transform)).localPosition = (new Vector3(1913848805, 1908845755, 1913848805));
									CamLookRootComponent camLookRootComponent3 = ((GameObject)(gameObject4)).AddComponent<CamLookRootComponent>();
									((CameraComponent)(<cameraComponent>5__4)).AddCLR((CamLookRootComponent)(camLookRootComponent3));
									goto IL_029e;
								}
								case 19:
									if (((UnitView)(view)).Type == (EEntityType)3)
									{
										num2 = 48;
										continue;
									}
									goto IL_1332;
								case 41:
									if (!((Entity)(<gameObjectComponent>5__3)).IsDisposed)
									{
										num2 = 18;
										continue;
									}
									break;
								case 5:
									<conf>5__5 = ((UnitView)(view)).GetConfig<CCharacter>();
									if (<conf>5__5 != null)
									{
										num2 = 34;
										continue;
									}
									goto IL_0957;
								case 7:
									gameObjectComponent = (GameObjectComponent)obj;
									num2 = ((gameObjectComponent == null) ? 57 : 29);
									continue;
								case 11:
									gameObject = new GameObject("Director");
									UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(gameObject));
									((GameObjectComponent)(<gameObjectComponent>5__3)).SetGameObject((GameObject)(gameObject));
									goto IL_049e;
								case 64:
								{
									entityMono.AutoInitEntity = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									((EntityMono)(entityMono)).OnCreate((Entity)(view));
									UnitView unitView6 = UnitViewRegistry.ViewOf((((UnitView)(view)).ParentLogicId));
									if (unitView6 == null)
									{
										unitView7 = unitView6;
										num2 = 30;
									}
									else
									{
										unitView7 = unitView6;
										num2 = 37;
									}
									continue;
								}
								case 16:
									if (BattleBackupResComponentSystem.RequestResFor((UnitView)(view)))
									{
										break;
									}
									num2 = 47;
									continue;
								default:
									if (((UnitView)(view)).Type == (EEntityType)(4))
									{
										num2 = 11;
										continue;
									}
									goto IL_049e;
								case 50:
								{
									UnitView unitView5 = view;
									int num7 = 0;
									TraceRt.ViewEnter((225695438));
									((Entity)(unitView5)).AddComponent<CharacterFormShowGroupComponent>((((byte)num7)) != 0);
									TraceRt.ViewExit();
									goto IL_0345;
								}
								case 40:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 9:
									cBattleItem = ((UnitView)(view)).GetConfig<CBattleItem>();
									if (cBattleItem != null)
									{
										num2 = 52;
										continue;
									}
									goto IL_1332;
								case 1:
									eTTask = ((ETTask<GameObject>)(UnitViewGameObjectSystem.InstantiateUnitPrefab((UnitView)(view), (GameObjectComponent)(<gameObjectComponent>5__3), (string)(((CUnit)(<conf>5__5)).Prefab), ((asyncInstantiate ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
									if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
									{
										num2 = 40;
										continue;
									}
									goto IL_133e;
								case 17:
								{
									((GameObjectComponent)(<gameObjectComponent>5__3)).SetGameObject((GameObject)(gameObject));
									UnitView unitView3 = view;
									int num5 = 0;
									TraceRt.ViewEnter((114561959));
									((Entity)(unitView3)).AddComponent<VirtualSkeletonPointComponent>((((byte)num5)) != 0);
									TraceRt.ViewExit();
									UnitView unitView4 = view;
									int num6 = 0;
									TraceRt.ViewEnter((207105252));
									((Entity)(unitView4)).AddComponent<EffectComponent>((((byte)num6)) != 0);
									TraceRt.ViewExit();
									animator3 = ((GameObject)(gameObject)).GetComponent<Animator>();
									if ((UnityEngine.Object)(animator3) != (UnityEngine.Object)(null))
									{
										num2 = 14;
										continue;
									}
									goto IL_09b3;
								}
								case 51:
									gameObject = ResManager.InstantiatePrefabByPath((string)(((CUnit)(<conf>5__5)).Prefab));
									UnitViewGameObjectSystem.HoldSourcePrefab((GameObject)(gameObject), (string)(((CUnit)(<conf>5__5)).Prefab));
									goto IL_10fa;
								case 29:
									((GameObjectComponent)(gameObjectComponent)).AddChildTransform((Entity)(view), (((byte)(0))) != 0, (string)(""));
									goto IL_11b9;
								case 38:
									if (((Entity)(view)).IsDisposed)
									{
										break;
									}
									num2 = 41;
									continue;
								case 45:
									animator2 = ((GameObject)(gameObject)).GetComponent<Animator>();
									if ((UnityEngine.Object)(animator2) != (UnityEngine.Object)(null))
									{
										num2 = 56;
										continue;
									}
									goto IL_03e9;
								case 49:
									if ((UnityEngine.Object)(characterAnimator) != (UnityEngine.Object)(null))
									{
										num2 = 2;
										continue;
									}
									goto IL_040d;
								case 54:
									entityMono = ((GameObject)(gameObject)).AddComponent<EntityMono>();
									goto IL_0d42;
								case 61:
									if (!((Entity)(<gameObjectComponent>5__3)).IsDisposed)
									{
										num2 = 10;
										continue;
									}
									break;
								case 52:
									if (!BattleBackupResComponentSystem.TryDeferPrefab((UnitView)(view), (string)(((CUnit)(cBattleItem)).Prefab)))
									{
										num2 = 4;
										continue;
									}
									break;
								case 0:
									gameObject = new GameObject(ZString.Concat((string)("Unit"), (((UnitView)(view)).LogicId)));
									UnitViewGameObjectSystem.LogUnitGo((UnitView)(view), (GameObject)(gameObject), (string)("empty-fallback"));
									goto IL_0453;
								case 36:
									if (((Entity)(<gameObjectComponent>5__3)).IsDisposed)
									{
										break;
									}
									num2 = 55;
									continue;
								case 60:
									eTTask = (ETTask<GameObject>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0386;
								case 25:
									if (!BattleBackupResComponentSystem.TryDeferPrefab((UnitView)(view), (string)(((CUnit)(<conf>5__6)).Prefab)))
									{
										num2 = 22;
										continue;
									}
									break;
								case 56:
									((Animator)(animator2)).applyRootMotion = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
									goto IL_03e9;
								case 53:
									num2 = ((!((GameObject)(gameObject)).TryGetComponent(out *(Animator*)((UIntPtr)(&animator)))) ? 35 : 31);
									continue;
								case 55:
									if (!(UnityEngine.Object)(((GameObjectComponent)(<gameObjectComponent>5__3)).GameObject) != (UnityEngine.Object)(null))
									{
										num2 = 65;
										continue;
									}
									break;
								case 26:
									((GameObjectComponent)(<gameObjectComponent>5__3)).ApplyPauseState(((((UnitView)(view)).Pause ? ((byte)1) : ((byte)0))) != 0);
									((GameObjectComponent)(<gameObjectComponent>5__3)).AfterGameObjectCreateFinish();
									if (((UnitView)(view)).Hidden)
									{
										num2 = 12;
										continue;
									}
									goto IL_0a42;
								case 43:
								{
									UnitView unitView = view;
									int num3 = 0;
									TraceRt.ViewEnter((1405031013 ^ 0x5BE76597));
									((Entity)(unitView)).AddComponent<VirtualSkeletonPointComponent>((((byte)num3)) != 0);
									TraceRt.ViewExit();
									UnitView unitView2 = view;
									int num4 = ExprUtility.Multiply((-1691519837), (0));
									TraceRt.ViewEnter((56704843));
									((Entity)(unitView2)).AddComponent<EffectComponent>((((byte)num4)) != 0);
									TraceRt.ViewExit();
									if ((UnityEngine.Object)(((GameObject)(gameObject)).GetComponent<CharacterFormShowGroup>()) != (UnityEngine.Object)(null))
									{
										num2 = 50;
										continue;
									}
									goto IL_0345;
								}
								case 42:
									characterAnimator = ((GameObject)(gameObject)).AddComponent<CharacterAnimator>();
									goto IL_0fc0;
								case 13:
									{
										UnitViewGameObjectSystem.PlayPendingEnterFx((UnitView)(view), (GameObjectComponent)(<gameObjectComponent>5__3));
										<cameraComponent>5__4 = null;
										break;
									}
									IL_10ee:
									num2 = 8;
									continue;
									IL_11b9:
									num2 = 53;
									continue;
									IL_10fa:
									num2 = 39;
									continue;
									IL_0386:
									num2 = 66;
									continue;
									IL_03e9:
									num2 = 43;
									continue;
									IL_040d:
									num2 = 26;
									continue;
									IL_029e:
									num2 = 45;
									continue;
									IL_0345:
									num2 = 46;
									continue;
									IL_0fc0:
									num2 = 49;
									continue;
									IL_049e:
									num2 = 21;
									continue;
									IL_0957:
									num2 = 1;
									continue;
									IL_093f:
									num2 = 58;
									continue;
									IL_0d42:
									num2 = 64;
									continue;
									IL_0a42:
									num2 = 13;
									continue;
									IL_09b3:
									num2 = 67;
									continue;
									IL_1332:
									num2 = 32;
									continue;
									IL_133e:
									num2 = 69;
									continue;
									IL_1384:
									obj = obj2;
									num2 = 7;
									continue;
									IL_0453:
									num2 = 33;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 0;
										continue;
									}
									break;
								case 0:
									if (!((Entity)(view)).IsDisposed)
									{
										num2 = 1;
										continue;
									}
									break;
								case 1:
									((UnitView)(view)).CreatingGameObject = (((byte)(0))) != 0;
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_002b:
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
					<scene>5__2 = null;
					<gameObjectComponent>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
				<gameObjectComponent>5__3 = null;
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
		private struct <CreateGameObjectAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UnitView view;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(UnitViewGameObjectSystem.BuildGameObject((UnitView)(view), (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b0;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b0:
							num2 = 3;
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
		private struct <InstantiateUnitPrefab>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public bool asyncInstantiate;

			public string path;

			public UnitView view;

			public GameObjectComponent goComp;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GameObject gameObject2;
				try
				{
					int num2 = ((num != 0) ? 1 : 8);
					GameObject gameObject3 = default;
					ETTask<GameObject> eTTask = default;
					GameObject gameObject = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							gameObject3 = ResManager.InstantiatePrefabByPath((string)(path));
							goto IL_01f0;
						case 13:
							eTTask = ((ETTask<GameObject>)(ResManager.InstantiatePrefabByPathAsync((string)(path)))).GetAwaiter();
							if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01e4;
						case 8:
							eTTask = (ETTask<GameObject>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e4;
						case 6:
							UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject));
							goto IL_00a5;
						default:
							num2 = (asyncInstantiate ? 13 : 12);
							continue;
						case 9:
							gameObject = gameObject3;
							if (!((Entity)(view)).IsDisposed)
							{
								num2 = 4;
								continue;
							}
							goto IL_0194;
						case 5:
							if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							goto IL_00a5;
						case 0:
							gameObject3 = ((ETTask<GameObject>)(eTTask)).GetResult();
							goto IL_01f0;
						case 10:
							if (!((Entity)(goComp)).IsDisposed)
							{
								num2 = 11;
								continue;
							}
							goto IL_0194;
						case 4:
							if (goComp != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0194;
						case 7:
							gameObject2 = null;
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							if (!(UnityEngine.Object)(((GameObjectComponent)(goComp)).GameObject) != (UnityEngine.Object)(null))
							{
								num2 = 2;
								continue;
							}
							goto IL_0194;
						case 2:
							{
								UnitViewGameObjectSystem.HoldSourcePrefab((GameObject)(gameObject), (string)(path));
								gameObject2 = gameObject;
								break;
							}
							IL_00a5:
							num2 = 7;
							continue;
							IL_01f0:
							num2 = 9;
							continue;
							IL_0194:
							num2 = 5;
							continue;
							IL_01e4:
							num2 = 0;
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
					((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GameObject)(gameObject2));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static void CreateGameObject(this UnitView view)
		{
			((ETTask)(UnitViewGameObjectSystem.BuildGameObject((UnitView)(view), (((byte)(0))) != 0))).Coroutine();
		}

		[AsyncStateMachine(typeof(<CreateGameObjectAsync>d__1))]
		public unsafe static ETTask CreateGameObjectAsync(this UnitView view)
		{
			<CreateGameObjectAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.view = view;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UnitViewGameObjectSystem.<CreateGameObjectAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BuildGameObject>d__2))]
		private unsafe static ETTask BuildGameObject(UnitView view, bool asyncInstantiate)
		{
			<BuildGameObject>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.view = view;
			obj.asyncInstantiate = asyncInstantiate;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UnitViewGameObjectSystem.<BuildGameObject>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void LogUnitGo(UnitView view, GameObject go, string reason)
		{
			Log.Error((string)(ZString.Format((string)("[UnitGO] {0} go={1} path={2} type={3} logicId={4} cfg={5}"), (string)(reason), (string)(((UnityEngine.Object)(go)).name), (string)(VGame.Mono.TransformExtensions.GetHierarchyPath((Transform)(((GameObject)(go)).transform))), (EEntityType)((int)((UnitView)(view)).Type), (((UnitView)(view)).LogicId), (((UnitView)(view)).ConfigId))));
		}

		[AsyncStateMachine(typeof(<InstantiateUnitPrefab>d__4))]
		private unsafe static ETTask<GameObject> InstantiateUnitPrefab(UnitView view, GameObjectComponent goComp, string path, bool asyncInstantiate)
		{
			<InstantiateUnitPrefab>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			obj.view = view;
			obj.goComp = goComp;
			obj.path = path;
			obj.asyncInstantiate = asyncInstantiate;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Start(ref *(UnitViewGameObjectSystem.<InstantiateUnitPrefab>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void HoldSourcePrefab(GameObject go, string path)
		{
						goto __obf_state_367_default;
			__obf_state_367_1:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_367_0;
				}
				return;
			__obf_state_367_default:
				if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_367_1;
			__obf_state_367_0:
				((AssetScopeBinder)(AssetScopeBinder.Of((GameObject)(go)))).Hold((string)(path));
				return;


		}

		private static void PlayPendingEnterFx(UnitView view, GameObjectComponent goComp)
		{
						goto __obf_state_368_default;
			__obf_state_368_default:
				if (!((UnitView)(view)).EnterFxPending)
				{
					return;
				}
				goto __obf_state_368_1;
			__obf_state_368_2:
				if (((GameObjectComponent)(goComp)).IsLogicActive((((byte)(1))) != 0))
				{
					goto __obf_state_368_0;
				}
				return;
			__obf_state_368_1:
				((UnitView)(view)).EnterFxPending = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				if (!((UnitView)(view)).Hidden)
				{
					goto __obf_state_368_2;
				}
				return;
			__obf_state_368_0:
				((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).PlayHeroEnterEffect((GameObject)(((GameObjectComponent)(goComp)).GameObject), (Func<System.Threading.Tasks.Task>)(null), (DirectorUpdateMode)(ExprUtility.Xor((-2097817526), (-2097817525))), ((((UnitView)(view)).EnterFxOutBattle ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		public static void ReleaseGameObject(this UnitView self)
		{
			if (self == null)
			{
				return;
			}
			int num = 5;
			EntityMono entityMono = default;
			GameObject gameObject = default;
			CameraComponent cameraComponent2 = default;
			object obj = default;
			Scene scene = default;
			GameObjectComponent gameObjectComponent = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 11:
					entityMono = ((GameObject)(gameObject)).GetComponent<EntityMono>();
					if ((UnityEngine.Object)(entityMono) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_00b8;
				case 3:
					((CameraComponent)(cameraComponent2)).RemoveCLRsUnder((Transform)(((GameObject)(gameObject)).transform));
					goto case 4;
				case 4:
				case 10:
					num = 11;
					break;
				case 6:
					gameObject = (GameObject)obj;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00b8;
				case 1:
				{
					CameraComponent cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (cameraComponent == null)
					{
						cameraComponent2 = cameraComponent;
						num = 10;
					}
					else
					{
						cameraComponent2 = cameraComponent;
						num = 3;
					}
					break;
				}
				case 7:
					obj2 = ((GameObjectComponent)(gameObjectComponent)).GameObject;
					goto IL_0242;
				case 12:
					((EntityMono)(entityMono)).OnRemoveEntity();
					goto IL_00b8;
				case 9:
					gameObjectComponent = ((Entity)(self)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent != null)
					{
						num = 7;
						break;
					}
					obj2 = null;
					goto IL_0242;
				case 2:
					((GameObjectComponent)(gameObjectComponent)).ReleaseGameObject();
					return;
				case 0:
				{
					UnitViewGameObjectSystem.DetachNestedUnitViews((UnitView)(self), (GameObject)(gameObject));
					Scene scene2 = ((Entity)(self)).DomainScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 4;
					}
					else
					{
						scene = scene2;
						num = 1;
					}
					break;
				}
				default:
					if (!((Entity)(self)).IsDisposed)
					{
						num = 9;
						break;
					}
					return;
				case 8:
					{
						TraceRt.ViewEnter((319726275));
						((Entity)(self)).RemoveComponent<CharacterCameraComponent>();
						TraceRt.ViewExit();
						TraceRt.ViewEnter((19017650));
						((Entity)(self)).RemoveComponent<VirtualSkeletonPointComponent>();
						TraceRt.ViewExit();
						TraceRt.ViewEnter((ExprUtility.Add((1872683989), (-1523011091))));
						((Entity)(self)).RemoveComponent<EffectComponent>();
						TraceRt.ViewExit();
						TraceRt.ViewEnter((42090195));
						((Entity)(self)).RemoveComponent<CharacterFormShowGroupComponent>();
						TraceRt.ViewExit();
						if (gameObjectComponent != null)
						{
							num = 2;
							break;
						}
						return;
					}
					IL_00b8:
					num = 8;
					break;
					IL_0242:
					obj = obj2;
					num = 6;
					break;
				}
			}
		}

		private unsafe static void DetachNestedUnitViews(UnitView self, GameObject go)
		{
			switch (0)
			{
			default:
			{
				List<Transform> list = default;
				VGame.Core.Pool.PooledObject<List<Transform>> pooledObject = VGame.Core.Pool.ListPool<Transform>.Get(out *(List<Transform>*)((UIntPtr)(&list)));
				try
				{
					int num = 1;
					Transform transform = default;
					object obj2 = default;
					int num2 = default;
					while (true)
					{
						object obj;
						switch (num)
						{
						case 2:
							obj = ((GlobalComponent)(GlobalComponent.Instance)).Unit;
							break;
						case 7:
							transform = (Transform)obj2;
							num2 = 0;
							goto IL_011b;
						case 3:
							num2 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_011b;
						default:
							UnitViewGameObjectSystem.CollectUnitChildren((UnitView)(self), (Transform)(((GameObject)(go)).transform), (List<Transform>)(list));
							if (GlobalComponent.Instance != null)
							{
								num = 2;
								continue;
							}
							obj = null;
							break;
						case 5:
							((Transform)(list[num2])).SetParent((Transform)(null), (((byte)(1))) != 0);
							goto IL_00e2;
						case 6:
							if (num2 >= list.Count)
							{
								return;
							}
							num = 4;
							continue;
						case 0:
							((Transform)(list[num2])).SetParent((Transform)(transform), (((byte)(1))) != 0);
							goto IL_00e2;
						case 4:
							{
								num = ((!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null)) ? 5 : 0);
								continue;
							}
							IL_00e2:
							num = 3;
							continue;
							IL_011b:
							num = 6;
							continue;
						}
						obj2 = obj;
						num = 7;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static void CollectUnitChildren(UnitView self, Transform root, List<Transform> nodes)
		{
			int num = 5;
			int num2 = default;
			Transform transform = default;
			UnitView unitView = default;
			EntityMono entityMono = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 4:
					UnitViewGameObjectSystem.CollectUnitChildren((UnitView)(self), (Transform)(transform), (List<Transform>)(nodes));
					goto IL_00bf;
				case 0:
					nodes.Add(transform);
					goto IL_00bf;
				case 6:
					unitView = ((EntityMono)(entityMono)).Entity as UnitView;
					if (unitView != null)
					{
						num = 7;
						continue;
					}
					goto IL_0082;
				case 7:
					if (unitView != self)
					{
						num = 0;
						continue;
					}
					goto IL_0082;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
					transform = ((Transform)(root)).GetChild((num2));
					entityMono = ((UnityEngine.Component)(transform)).GetComponent<EntityMono>();
					if ((UnityEngine.Object)(entityMono) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_0082;
				case 3:
					{
						if (num2 < ((Transform)(root)).childCount)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_00bf:
					num = 1;
					continue;
					IL_0082:
					num = 4;
					continue;
				}
				num = 3;
			}
		}
	}
}
