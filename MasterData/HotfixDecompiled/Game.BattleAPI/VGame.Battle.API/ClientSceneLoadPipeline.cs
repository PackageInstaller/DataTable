namespace VGame.Battle.API
{
	public class ClientSceneLoadPipeline : ISceneLoadPipeline
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CompleteSceneLoad>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					Func<ETTask> func = default;
					ETTask eTTask2 = default;
					object obj = default;
					ETTask eTTask = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 7:
							obj2 = func();
							break;
						case 3:
							eTTask2 = (ETTask)obj;
							if (eTTask2 != null)
							{
								num2 = 5;
								continue;
							}
							goto end_IL_0030;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ClientSceneLoadPipeline.<CompleteSceneLoad>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 6:
							obj2 = null;
							break;
						default:
						{
							Func<ETTask> beforeCloseLoading = context.BeforeCloseLoading;
							if (beforeCloseLoading == null)
							{
								func = beforeCloseLoading;
								num2 = 6;
							}
							else
							{
								func = beforeCloseLoading;
								num2 = 7;
							}
							continue;
						}
						case 5:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00dd;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 2:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00dd;
							}
							IL_00dd:
							num2 = 0;
							continue;
						}
						obj = obj2;
						num2 = 3;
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAndEnterScene>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene clientScene;

			public SceneSwitchContext context;

			private CurrentScenesComponent <currentScenesComponent>5__2;

			private Scene <previousScene>5__3;

			private Scene <currentScene>5__4;

			private IDisposable <>7__wrap4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					ETTask eTTask = default;
					switch (num)
					{
					default:
					{
						int num2 = 2;
						ref <LoadAndEnterScene>d__1 reference2 = default;
						ProgressService progressService = default;
						object obj2 = default;
						ref <LoadAndEnterScene>d__1 reference3 = default;
						while (true)
						{
							ref <LoadAndEnterScene>d__1 reference;
							object obj;
							switch (num2)
							{
							case 5:
								reference = ref reference2;
								obj = null;
								goto IL_014c;
							case 4:
								throw new InvalidOperationException("Cannot switch scenes while a battle worker is still running.");
							case 1:
								reference = ref reference2;
								obj = ((ProgressService)(progressService)).Scope((ProgressSegment)(SceneSwitchProgress.Swap));
								goto IL_014c;
							case 3:
							{
								ProgressService progressService2 = Singleton<ProgressService>.Instance;
								if (progressService2 == null)
								{
									progressService = progressService2;
									reference2 = ref this;
									num2 = 5;
								}
								else
								{
									progressService = progressService2;
									reference2 = ref this;
									num2 = 1;
								}
								continue;
							}
							case 0:
								break;
							default:
								{
									<currentScenesComponent>5__2 = ((Entity)(clientScene)).GetComponent<CurrentScenesComponent>();
									<previousScene>5__3 = ((CurrentScenesComponent)(<currentScenesComponent>5__2)).Scene;
									num2 = ((!BattleSceneWorkerLifecycle.TryStopBeforeSceneDispose((Scene)(<previousScene>5__3))) ? 4 : 3);
									continue;
								}
								IL_014c:
								obj2 = obj;
								reference3 = ref reference;
								num2 = 0;
								continue;
							}
							break;
						}
						reference3.<>7__wrap4 = (IDisposable)obj2;
						goto case 0;
					}
					case 0:
					case 1:
					case 2:
					case 3:
					case 4:
					{
						int num2;
						try
						{
							num2 = num switch
							{
								2 => 14, 
								4 => 7, 
								3 => 16, 
								0 => 3, 
								1 => 10, 
								_ => 8, 
							};
							Func<ETTask> func = default;
							ETTask eTTask2 = default;
							object obj4 = default;
							while (true)
							{
								object obj3;
								switch (num2)
								{
								case 9:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ClientSceneLoadPipeline.<LoadAndEnterScene>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								default:
									Log.LogInfo((string)("[Scene] 场景切换管线，关闭 Loading 以外的界面，场景 ID：{0}，场景类型：{1}"), (context.SceneID), (ESceneType)((int)context.SceneType));
									eTTask = ((ETTask)(((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(clientScene), (new Evt_CloseAllUIPanelExceptOne(context.LoadingPanelName))))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_047d;
								case 3:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_047d;
								case 4:
									Log.LogInfo((string)("[Scene] 场景切换管线，切换开始，场景 ID：{0}，场景类型：{1}"), (context.SceneID), (ESceneType)((int)context.SceneType));
									eTTask = ((ETTask)(((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(clientScene), (new Evt_SceneChangeStart
									{
										sceneId = context.SceneID,
										gameSceneType = context.SceneType
									})))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 12;
										continue;
									}
									goto IL_0368;
								case 12:
									num = (<>1__state = 3);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ClientSceneLoadPipeline.<LoadAndEnterScene>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 17:
									obj3 = func();
									goto IL_078a;
								case 13:
									((DisposeObject)(<previousScene>5__3)).Dispose();
									Log.LogInfo((string)("[Scene] 场景切换管线，卸载旧场景，场景 ID：{0}，场景类型：{1}"), (context.SceneID), (ESceneType)((int)context.SceneType));
									eTTask = ((ETTask)(((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(clientScene), (new Evt_UnloadScene
									{
										KeepPanelName = context.LoadingPanelName
									})))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 19;
										continue;
									}
									goto IL_06aa;
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ClientSceneLoadPipeline.<LoadAndEnterScene>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 14:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_067d;
								case 6:
									((ETTask)(eTTask)).GetResult();
									goto IL_0671;
								case 16:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0368;
								case 21:
									((ETTask)(eTTask)).GetResult();
									goto IL_04d2;
								case 15:
									((ETTask)(eTTask)).GetResult();
									eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_05f7;
								case 2:
								{
									Log.LogInfo((string)("[Scene] 场景切换管线，创建新场景，场景 ID：{0}，场景类型：{1}"), (context.SceneID), (ESceneType)((int)context.SceneType));
									<currentScene>5__4 = SceneFactory.CreateCurrentScene((context.SceneID), (((Scene)(clientScene)).Zone), (string)(context.SceneRes), (CurrentScenesComponent)(<currentScenesComponent>5__2), (ISceneEntrySetup)(context.EntrySetup));
									((Entity)(<currentScene>5__4)).AddComponent<LogicComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									Func<ETTask> sceneCreated = context.SceneCreated;
									if (sceneCreated == null)
									{
										func = sceneCreated;
										num2 = 18;
									}
									else
									{
										func = sceneCreated;
										num2 = 17;
									}
									continue;
								}
								case 22:
									eTTask2 = (ETTask)obj4;
									if (eTTask2 != null)
									{
										num2 = 20;
										continue;
									}
									goto IL_04d2;
								case 19:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ClientSceneLoadPipeline.<LoadAndEnterScene>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 10:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_06aa;
								case 11:
									((ETTask)(eTTask)).GetResult();
									if (<previousScene>5__3 != null)
									{
										num2 = 13;
										continue;
									}
									goto IL_0671;
								case 18:
									obj3 = null;
									goto IL_078a;
								case 1:
									num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ClientSceneLoadPipeline.<LoadAndEnterScene>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 7:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_05f7;
								case 20:
									eTTask = ((ETTask)(eTTask2)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 9;
										continue;
									}
									goto IL_067d;
								case 5:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_047d:
									num2 = 11;
									continue;
									IL_0368:
									num2 = 15;
									continue;
									IL_05f7:
									num2 = 5;
									continue;
									IL_04d2:
									num2 = 4;
									continue;
									IL_0671:
									num2 = 2;
									continue;
									IL_067d:
									num2 = 21;
									continue;
									IL_06aa:
									num2 = 6;
									continue;
									IL_078a:
									obj4 = obj3;
									num2 = 22;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									<>7__wrap4.Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 2;
										continue;
									}
									break;
								case 2:
									if (<>7__wrap4 != null)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 2;
						ProgressService progressService3 = default;
						ref <LoadAndEnterScene>d__1 reference5 = default;
						object obj6 = default;
						ref <LoadAndEnterScene>d__1 reference6 = default;
						while (true)
						{
							ref <LoadAndEnterScene>d__1 reference4;
							object obj5;
							switch (num2)
							{
							case 3:
								break;
							default:
							{
								<>7__wrap4 = null;
								EngineRuntime.Pause = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								ProgressService progressService4 = Singleton<ProgressService>.Instance;
								if (progressService4 == null)
								{
									progressService3 = progressService4;
									reference5 = ref this;
									num2 = 1;
								}
								else
								{
									progressService3 = progressService4;
									reference5 = ref this;
									num2 = 0;
								}
								continue;
							}
							case 1:
								reference4 = ref reference5;
								obj5 = null;
								goto IL_08ab;
							case 0:
								{
									reference4 = ref reference5;
									obj5 = ((ProgressService)(progressService3)).Scope((ProgressSegment)(SceneSwitchProgress.Load));
									goto IL_08ab;
								}
								IL_08ab:
								obj6 = obj5;
								reference6 = ref reference4;
								num2 = 3;
								continue;
							}
							break;
						}
						reference6.<>7__wrap4 = (IDisposable)obj6;
						goto case 5;
					}
					case 5:
					{
						int num2;
						try
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 3:
									num = (<>1__state = 5);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ClientSceneLoadPipeline.<LoadAndEnterScene>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								default:
									num2 = ((num != 5) ? 2 : 0);
									continue;
								case 2:
									Log.LogInfo((string)("[Scene] 场景切换管线，切换过程，场景 ID：{0}，场景类型：{1}"), (context.SceneID), (ESceneType)((int)context.SceneType));
									eTTask = ((ETTask)(((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(clientScene), (new Evt_SceneChangeLoad
									{
										sceneId = context.SceneID,
										gameSceneType = (int)context.SceneType,
										battleLoadMode = context.BattleLoadMode
									})))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_09e3;
								case 0:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_09e3;
								case 4:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_09e3:
									num2 = 4;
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
									if (num < 0)
									{
										num2 = 0;
										continue;
									}
									break;
								case 0:
									if (<>7__wrap4 != null)
									{
										num2 = 1;
										continue;
									}
									break;
								case 1:
									<>7__wrap4.Dispose();
									break;
								}
								break;
							}
						}
						num2 = 2;
						ProgressService progressService5 = default;
						ref <LoadAndEnterScene>d__1 reference8 = default;
						object obj8 = default;
						ref <LoadAndEnterScene>d__1 reference9 = default;
						while (true)
						{
							ref <LoadAndEnterScene>d__1 reference7;
							object obj7;
							switch (num2)
							{
							case 0:
								break;
							default:
							{
								<>7__wrap4 = null;
								ProgressService progressService6 = Singleton<ProgressService>.Instance;
								if (progressService6 == null)
								{
									progressService5 = progressService6;
									reference8 = ref this;
									num2 = 3;
								}
								else
								{
									progressService5 = progressService6;
									reference8 = ref this;
									num2 = 1;
								}
								continue;
							}
							case 3:
								reference7 = ref reference8;
								obj7 = null;
								goto IL_0af5;
							case 1:
								{
									reference7 = ref reference8;
									obj7 = ((ProgressService)(progressService5)).Scope((ProgressSegment)(SceneSwitchProgress.Entry));
									goto IL_0af5;
								}
								IL_0af5:
								obj8 = obj7;
								reference9 = ref reference7;
								num2 = 0;
								continue;
							}
							break;
						}
						reference9.<>7__wrap4 = (IDisposable)obj8;
						break;
					}
					case 6:
					case 7:
						break;
					}
					try
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 4:
								num = (<>1__state = 7);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ClientSceneLoadPipeline.<LoadAndEnterScene>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							case 5:
								Log.LogInfo((string)("[Scene] 场景切换管线，切换结束，场景 ID：{0}，场景类型：{1}"), (context.SceneID), (ESceneType)((int)context.SceneType));
								eTTask = ((ETTask)(((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(<currentScene>5__4), (new Evt_SceneChangeFinish
								{
									sceneId = context.SceneID,
									gameSceneType = (int)context.SceneType
								})))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0b69;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0b69;
							case 6:
							{
								((ETTask)(eTTask)).GetResult();
								SceneComponent sceneComponent = ((Entity)(clientScene)).GetComponent<SceneComponent>();
								((SceneComponent)(sceneComponent)).SetCurrentSceneID((context.SceneID));
								((SceneComponent)(sceneComponent)).SetCurrentSceneType((ESceneType)((int)context.SceneType));
								Log.LogInfo((string)("[Scene] 场景切换管线，进入开始，场景 ID：{0}，场景类型：{1}"), (context.SceneID), (ESceneType)((int)context.SceneType));
								eTTask = ((ETTask)(((SceneEntryComponent)(SceneEntryComponent.Instance)).Run((Scene)(<currentScene>5__4), (new Evt_SceneEntry
								{
									sceneId = context.SceneID,
									gameSceneType = (int)context.SceneType,
									battleLoadMode = context.BattleLoadMode
								})))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_0db2;
							}
							case 7:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0db2;
							case 2:
								num2 = ((num != 7) ? 5 : 7);
								continue;
							case 0:
								num = (<>1__state = 6);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ClientSceneLoadPipeline.<LoadAndEnterScene>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							default:
								num2 = ((num != 6) ? 2 : 3);
								continue;
							case 8:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0db2:
								num2 = 8;
								continue;
								IL_0b69:
								num2 = 6;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								if (<>7__wrap4 != null)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								<>7__wrap4.Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap4 = null;
						EngineRuntime.Pause = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						Log.LogInfo((string)("[Scene] 场景切换管线，进入结束，场景 ID：{0}，场景类型：{1}"), (context.SceneID), (ESceneType)((int)context.SceneType));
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
					<currentScenesComponent>5__2 = null;
					<previousScene>5__3 = null;
					<currentScene>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<currentScenesComponent>5__2 = null;
				<previousScene>5__3 = null;
				<currentScene>5__4 = null;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrepareSceneLoad>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SceneSwitchContext context;

			public Scene clientScene;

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
					int num2 = ((num == 0) ? 5 : 3);
					bool flag2 = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							flag2 = context.EntrySetup == null;
							if (!flag2)
							{
								num2 = 2;
								continue;
							}
							goto IL_007c;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0137;
						case 2:
							eTTask = ((ETTask<bool>)(((ISceneEntrySetup)(context.EntrySetup)).PrepareAsync((Scene)(clientScene)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0137;
						case 0:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							goto IL_007c;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(ClientSceneLoadPipeline.<PrepareSceneLoad>d__0*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 1:
							{
								flag = flag2;
								break;
							}
							IL_007c:
							num2 = 1;
							continue;
							IL_0137:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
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

		[AsyncStateMachine(typeof(<PrepareSceneLoad>d__0))]
		public unsafe ETTask<bool> PrepareSceneLoad(Scene clientScene, SceneSwitchContext context)
		{
			<PrepareSceneLoad>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.clientScene = clientScene;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ClientSceneLoadPipeline.<PrepareSceneLoad>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadAndEnterScene>d__1))]
		public unsafe ETTask LoadAndEnterScene(Scene clientScene, SceneSwitchContext context)
		{
			<LoadAndEnterScene>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ClientSceneLoadPipeline.<LoadAndEnterScene>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CompleteSceneLoad>d__2))]
		public unsafe ETTask CompleteSceneLoad(Scene clientScene, SceneSwitchContext context)
		{
			<CompleteSceneLoad>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ClientSceneLoadPipeline.<CompleteSceneLoad>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
