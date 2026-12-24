namespace VGame.FunctionView
{
	internal static class ShowcaseBattleEntryFlow
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public bool settled;

			public bool confirmed;

			public ETTask tcs;

			internal void <NotifyReadyAndWaitConfirmAsync>b__2()
			{
				Settle((((byte)(0))) != 0);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<RunCoreAsync>b__1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass6_0 <>4__this;

				private object <>u__1;

				private VGame.Core.Pool.PooledObject<List<string>> <__lstRes>5__2;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass6_0 obj = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 8 : 10);
						Scene scene = default;
						ETTask eTTask = default;
						Func<ALoader> func = default;
						List<string> list = default;
						ALoader aLoader = default;
						object obj2 = default;
						while (true)
						{
							object obj3;
							switch (num2)
							{
							case 7:
							{
								scene = (obj.stageOneScene = ((Scene)(obj.scene)).CurrentScene());
								Scene scene2 = scene;
								EngineRuntime engineRuntime = obj.engine;
								TraceRt.ViewEnter((423725328));
								BattleAPI.BootPveCore((Scene)(scene2), (EngineRuntime)(engineRuntime));
								TraceRt.ViewExit();
								Scene scene3 = scene;
								int num3 = 3;
								TraceRt.ViewEnter((36253746));
								BattleAPI.SetPreBattleType((Scene)(scene3), (EPreBattleType)(num3));
								TraceRt.ViewExit();
								Scene scene4 = scene;
								int num4 = 0;
								TraceRt.ViewEnter((ExprUtility.Multiply((-975726245), (350388771))));
								((Entity)(scene4)).AddComponent<BattleScriptViewComponent>((((byte)num4)) != 0);
								TraceRt.ViewExit();
								if (obj.options.StageOneSceneCreatedAsync != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_0191;
							}
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0273;
							case 9:
							{
								Func<ALoader> getResLoader = obj.options.GetResLoader;
								if (getResLoader == null)
								{
									func = getResLoader;
									num2 = 5;
								}
								else
								{
									func = getResLoader;
									num2 = 6;
								}
								continue;
							}
							case 0:
								((ETTask)(eTTask)).GetResult();
								goto IL_0191;
							case 6:
								obj3 = func();
								goto IL_02a9;
							case 5:
								obj3 = null;
								goto IL_02a9;
							case 1:
								eTTask = ((ETTask)(obj.options.StageOneSceneCreatedAsync(scene))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0273;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								if (num != (1))
								{
									num2 = 7;
									continue;
								}
								break;
							case 4:
								<__lstRes>5__2 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
								break;
							case 2:
								{
									aLoader = (ALoader)obj2;
									if (aLoader != null)
									{
										num2 = 4;
										continue;
									}
									goto end_IL_0037;
								}
								IL_0191:
								num2 = 9;
								continue;
								IL_0273:
								num2 = 0;
								continue;
								IL_02a9:
								obj2 = obj3;
								num2 = 2;
								continue;
							}
							try
							{
								num2 = 4;
								while (true)
								{
									switch (num2)
									{
									case 0:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_03aa;
									case 3:
										ShowcaseCameraComponentSystem.CollectShowcaseCamCurveKeys((ICollection<string>)(list));
										((ALoader)(aLoader)).AddLoadTask((List<string>)(list));
										eTTask = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 1;
											continue;
										}
										goto IL_03aa;
									case 1:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									default:
										num2 = ((num == (1)) ? 0 : 3);
										continue;
									case 2:
										{
											((ETTask)(eTTask)).GetResult();
											break;
										}
										IL_03aa:
										num2 = 2;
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
									default:
										if (num < 0)
										{
											goto IL_0414;
										}
										break;
									case 1:
										((IDisposable)<__lstRes>5__2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0414:
									num2 = 1;
								}
							}
							switch (0)
							{
							default:
								<__lstRes>5__2 = default;
								break;
							}
							break;
							continue;
							end_IL_0037:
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

			[StructLayout(LayoutKind.Auto)]
			private struct <<RunCoreAsync>b__2>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass6_0 <>4__this;

				private Scene <currentScene>5__2;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass6_0 obj = <>4__this;
					try
					{
						int num2 = num switch
						{
							3 => 12, 
							2 => 2, 
							0 => 17, 
							1 => 5, 
							_ => 8, 
						};
						ETTask eTTask = default;
						PreBattleViewComponent preBattleViewComponent = default;
						CameraComponent cameraComponent2 = default;
						while (true)
						{
							switch (num2)
							{
							case 16:
								eTTask = ((ETTask)(((ShowcasePositionTransition)(obj.positionTransition)).PlaceForDisplayAsync((Scene)(<currentScene>5__2)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_008f;
							case 10:
								num2 = 4;
								continue;
							case 12:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01e5;
							default:
								ShowcaseFormationHelper.ApplyShowcaseFormation((Scene)(obj.scene));
								((PreBattleViewComponent)(((Entity)(obj.stageOneScene)).GetComponent<PreBattleViewComponent>())).CreateStage();
								BattleContentLoader.StartManualLogicTick((Scene)(obj.scene));
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((500), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 11;
									continue;
								}
								goto IL_0338;
							case 14:
							{
								((ETTask)(eTTask)).GetResult();
								PreBattleViewComponent preBattleViewComponent2 = ((Entity)(<currentScene>5__2)).GetComponent<PreBattleViewComponent>();
								if (preBattleViewComponent2 == null)
								{
									preBattleViewComponent = preBattleViewComponent2;
									num2 = 10;
								}
								else
								{
									preBattleViewComponent = preBattleViewComponent2;
									num2 = 0;
								}
								continue;
							}
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02b2;
							case 9:
								((ETTask)(eTTask)).GetResult();
								eTTask = ((ETTask)(ShowcaseFormationHelper.AlignOpponentFormationAsync((Scene)(obj.scene)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_02b2;
							case 11:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 13:
								throw new InvalidOperationException("Showcase camera component is not ready");
							case 4:
							{
								CameraComponent cameraComponent3 = ((Entity)(<currentScene>5__2)).GetComponent<CameraComponent>();
								if (cameraComponent3 == null)
								{
									cameraComponent2 = cameraComponent3;
									num2 = 13;
								}
								else
								{
									cameraComponent2 = cameraComponent3;
									num2 = 7;
								}
								continue;
							}
							case 18:
								((ETTask)(eTTask)).GetResult();
								<currentScene>5__2 = ((Scene)(obj.scene)).CurrentScene();
								obj.positionTransition = ShowcasePositionTransition.Capture((Scene)(<currentScene>5__2));
								if (obj.positionTransition != null)
								{
									num2 = 16;
									continue;
								}
								goto case 10;
							case 3:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 15:
								((ETTask)(eTTask)).GetResult();
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_01e5;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_008f;
							case 0:
								((PreBattleViewComponent)(preBattleViewComponent)).InitPos();
								goto case 10;
							case 6:
								num = (<>1__state = 3);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 17:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0338;
							case 7:
								{
									CameraComponent cameraComponent = cameraComponent2;
									((CameraComponent)(cameraComponent)).EnterShowcaseSingleCamera();
									((CameraComponent)(cameraComponent)).PlayShowcaseCamSegment((EShowcaseCamSegment)(0), (Func<bool>)(null));
									break;
								}
								IL_008f:
								num2 = 15;
								continue;
								IL_0338:
								num2 = 9;
								continue;
								IL_01e5:
								num2 = 14;
								continue;
								IL_02b2:
								num2 = 18;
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
						<currentScene>5__2 = null;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
						return;
					}
					switch (0)
					{
					}
					<>1__state = -2;
					<currentScene>5__2 = null;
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

			public ShowcaseBattleEntryOptions options;

			public Scene scene;

			public Scene stageOneScene;

			public EngineRuntime engine;

			public ShowcasePositionTransition positionTransition;

			public bool moveFinished;

			[AsyncStateMachine(typeof(<<RunCoreAsync>b__1>d))]
			internal unsafe ETTask <RunCoreAsync>b__1()
			{
				<<RunCoreAsync>b__1>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowcaseBattleEntryFlow.<>c__DisplayClass6_0.<<RunCoreAsync>b__1>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			[AsyncStateMachine(typeof(<<RunCoreAsync>b__2>d))]
			internal unsafe ETTask <RunCoreAsync>b__2()
			{
				<<RunCoreAsync>b__2>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowcaseBattleEntryFlow.<>c__DisplayClass6_0.<<RunCoreAsync>b__2>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			internal bool <RunCoreAsync>b__3()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((ShowcasePositionTransition)(positionTransition)).HasBattleMoveStarted();
					case 1:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					num = (moveFinished ? 1 : 0);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <NotifyReadyAndWaitConfirmAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EventDispatcherComponent dispatcher;

			private <>c__DisplayClass3_0 <>8__1;

			private ETCancellationToken <timeoutToken>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2;
					if (num != 0)
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 3:
								break;
							default:
								goto IL_0067;
							case 1:
								Log.Error((string)("[BattleEntry] EventDispatcherComponent 为空，无法等待入口界面确认，直接进入第二阶段"));
								goto end_IL_0024;
							case 0:
								goto end_IL_002d;
							}
							<>8__1 = new <>c__DisplayClass3_0();
							num2 = ((dispatcher == null) ? 1 : 0);
							continue;
							IL_0067:
							if (num != (1))
							{
								num2 = 3;
								continue;
							}
							goto IL_031e;
							continue;
							end_IL_002d:
							break;
						}
						<>8__1.settled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						<>8__1.confirmed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						<>8__1.tcs = ETTask.Create((((byte)(0))) != 0);
						<timeoutToken>5__2 = new ETCancellationToken();
						((EventDispatcherComponent)(dispatcher)).RegisterEvent((Action<Evt_BattleEntryConfirm>)(new Action<Evt_BattleEntryConfirm>(OnConfirm)), (((byte)(0))) != 0);
					}
					ETTask eTTask = default;
					try
					{
						num2 = ((num == 0) ? 0 : 1);
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0254;
							default:
								((EventDispatcherComponent)(dispatcher)).FireEvent((default));
								((ETTask)(ShowcaseBattleEntryFlow.RunEntryConfirmTimeout((System.Action)((System.Action)(() =>
								{
									Settle((((byte)(0))) != 0);
								})), (ETCancellationToken)(<timeoutToken>5__2)))).Coroutine();
								eTTask = ((ETTask)(<>8__1.tcs)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0254;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0254:
								num2 = 2;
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
								((ETCancellationToken)(<timeoutToken>5__2)).Cancel();
								((EventDispatcherComponent)(dispatcher)).UnRegisterEvent((Action<Evt_BattleEntryConfirm>)(new Action<Evt_BattleEntryConfirm>(OnConfirm)));
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					num2 = 4;
					goto IL_02f1;
					IL_031e:
					num2 = 2;
					goto IL_02f1;
					IL_02f1:
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_03b6;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03b6;
						case 1:
							Log.Error((string)(ZString.Format((string)("[BattleEntry] 等待入口界面确认超时 {0}ms，继续进入第二阶段"), (30000))));
							goto IL_03aa;
						default:
							if (!<>8__1.confirmed)
							{
								num2 = 1;
								continue;
							}
							goto IL_03aa;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_03b6:
							num2 = 0;
							continue;
							IL_03aa:
							num2 = 5;
							continue;
						}
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					<timeoutToken>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<timeoutToken>5__2 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				void OnConfirm(Evt_BattleEntryConfirm evt)
				{
					Settle((((byte)(1))) != 0);
				}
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
		private struct <RunAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public EngineRuntime engine;

			public ShowcaseBattleEntryOptions options;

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
							int num2 = ((num == 0) ? 2 : 0);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_006b;
								default:
									eTTask = ((ETTask)(ShowcaseBattleEntryFlow.RunCoreAsync((Scene)(this.scene), (EngineRuntime)(engine), (ShowcaseBattleEntryOptions)(options)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_006b;
								case 3:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_006b:
									num2 = 3;
									continue;
								}
								break;
							}
						}
						catch
						{
							int num2 = 2;
							Scene scene = default;
							CameraComponent cameraComponent = default;
							while (true)
							{
								switch (num2)
								{
								case 0:
									if (!((Entity)(this.scene)).IsDisposed)
									{
										num2 = 1;
										continue;
									}
									break;
								default:
									if (this.scene != null)
									{
										num2 = 0;
										continue;
									}
									break;
								case 1:
								{
									Scene scene2 = ((Scene)(this.scene)).CurrentScene();
									if (scene2 == null)
									{
										scene = scene2;
										num2 = 3;
									}
									else
									{
										scene = scene2;
										num2 = 6;
									}
									continue;
								}
								case 6:
								{
									CameraComponent cameraComponent2 = ((Entity)(scene)).GetComponent<CameraComponent>();
									if (cameraComponent2 == null)
									{
										cameraComponent = cameraComponent2;
										num2 = 5;
									}
									else
									{
										cameraComponent = cameraComponent2;
										num2 = 4;
									}
									continue;
								}
								case 4:
									((CameraComponent)(cameraComponent)).ExitShowcaseSingleCamera();
									break;
								case 3:
								case 5:
									break;
								}
								break;
							}
							throw;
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
		private struct <RunCoreAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ShowcaseBattleEntryOptions options;

			public Scene scene;

			public EngineRuntime engine;

			private <>c__DisplayClass6_0 <>8__1;

			private CameraComponent <cameraComp>5__2;

			private ProgressSession <session>5__3;

			private ETTask <moveTask>5__4;

			private object <>u__1;

			private IDisposable <>7__wrap4;

			private object <>7__wrap5;

			private int <>7__wrap6;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					ETTask eTTask = default;
					object obj17 = default;
					int num2;
					ET.EventSystem eventSystem3 = default;
					Scene scene4 = default;
					ref Evt_ShowLoading reference5 = default;
					object uIPath = default;
					Evt_ShowLoading evt_ShowLoading = default;
					ET.EventSystem eventSystem2 = default;
					Scene scene3 = default;
					ref Evt_ShowLoading reference4 = default;
					CameraComponent cameraComponent3 = default;
					CameraComponent cameraComponent2 = default;
					PreBattleViewComponent preBattleViewComponent = default;
					EventDispatcherComponent eventDispatcherComponent = default;
					ref <RunCoreAsync>d__6 reference2 = default;
					ProgressService progressService2 = default;
					ref <RunCoreAsync>d__6 reference6 = default;
					object obj2 = default;
					switch (num)
					{
					default:
						num2 = 1;
						goto IL_0030;
					case 1:
						num2 = 17;
						goto IL_0030;
					case 0:
						num2 = 18;
						goto IL_0030;
					case 3:
						num2 = 27;
						goto IL_0030;
					case 2:
						num2 = 8;
						goto IL_0030;
					case 4:
					case 5:
					case 6:
					case 7:
					{
						try
						{
							num2 = 3;
							ProgressService progressService3 = default;
							ref <RunCoreAsync>d__6 reference8 = default;
							ref <RunCoreAsync>d__6 reference9 = default;
							object obj4 = default;
							Func<Scene, ETTask> func3 = default;
							ETTask eTTask4 = default;
							object obj6 = default;
							Func<Scene, ETTask> func5 = default;
							Scene scene7 = default;
							Scene scene8 = default;
							Func<Scene, ETTask> func6 = default;
							object obj8 = default;
							ProgressService progressService4 = default;
							ref <RunCoreAsync>d__6 reference11 = default;
							object obj11 = default;
							ref <RunCoreAsync>d__6 reference12 = default;
							while (true)
							{
								ref <RunCoreAsync>d__6 reference7;
								object obj3;
								switch (num2)
								{
								case 4:
								{
									ProgressService progressService6 = ET.Singleton<ProgressService>.Instance;
									if (progressService6 == null)
									{
										progressService3 = progressService6;
										reference8 = ref this;
										num2 = 1;
									}
									else
									{
										progressService3 = progressService6;
										reference8 = ref this;
										num2 = 2;
									}
									continue;
								}
								case 0:
									reference9.<>7__wrap4 = (IDisposable)obj4;
									goto IL_09d0;
								default:
									switch (ExprUtility.Subtract((num), (ExprUtility.Add((2018297415), (-2018297411)))))
									{
									case 0:
										goto IL_09d0;
									case 1:
										goto IL_0c9f;
									case 3:
										goto IL_0f9c;
									case 2:
										goto IL_0fa8;
									}
									num2 = 4;
									continue;
								case 2:
									reference7 = ref reference8;
									obj3 = ((ProgressService)(progressService3)).Scope((ProgressSegment)(BattleProgress.Content));
									goto IL_09bf;
								case 1:
									{
										reference7 = ref reference8;
										obj3 = null;
										goto IL_09bf;
									}
									IL_09bf:
									obj4 = obj3;
									reference9 = ref reference7;
									num2 = 0;
									continue;
									IL_0fa8:
									num2 = 5;
									break;
									IL_0f9c:
									num2 = 7;
									break;
									IL_0c9f:
									try
									{
										num2 = 4;
										while (true)
										{
											object obj5;
											switch (num2)
											{
											case 8:
											{
												Func<Scene, ETTask> waitBattleSyncAsync = <>8__1.options.WaitBattleSyncAsync;
												if (waitBattleSyncAsync == null)
												{
													func3 = waitBattleSyncAsync;
													num2 = 0;
												}
												else
												{
													func3 = waitBattleSyncAsync;
													num2 = 5;
												}
												continue;
											}
											case 5:
												obj5 = func3(((Scene)(<>8__1.scene)).CurrentScene());
												break;
											case 6:
												((ETTask)(eTTask)).GetResult();
												goto end_IL_0ca6;
											default:
												num2 = ((num == 5) ? 2 : 8);
												continue;
											case 3:
												eTTask4 = (ETTask)obj6;
												if (eTTask4 != null)
												{
													num2 = 7;
													continue;
												}
												goto end_IL_0ca6;
											case 7:
												eTTask = ((ETTask)(eTTask4)).GetAwaiter();
												if (!((ETTask)(eTTask)).IsCompleted)
												{
													num2 = 1;
													continue;
												}
												goto IL_0cf7;
											case 2:
												eTTask = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_0cf7;
											case 1:
												num = (<>1__state = 5);
												<>u__1 = eTTask;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
												return;
											case 0:
												{
													obj5 = null;
													break;
												}
												IL_0cf7:
												num2 = 6;
												continue;
											}
											obj6 = obj5;
											num2 = 3;
											continue;
											end_IL_0ca6:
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
													num2 = 1;
													continue;
												}
												break;
											case 0:
												<>7__wrap4.Dispose();
												break;
											case 1:
												if (<>7__wrap4 != null)
												{
													num2 = 0;
													continue;
												}
												break;
											}
											break;
										}
									}
									num2 = 1;
									break;
									IL_09d0:
									try
									{
										num2 = 5;
										while (true)
										{
											Scene scene6;
											Func<Scene, ETTask> func4;
											object obj7;
											switch (num2)
											{
											case 2:
											{
												Scene scene10 = <>8__1.scene;
												Func<Scene, ETTask> func8 = SetupUpperLayerComponentsAsync;
												if (<>8__1.positionTransition == null)
												{
													func5 = func8;
													scene7 = scene10;
													num2 = 0;
												}
												else
												{
													func5 = func8;
													scene7 = scene10;
													num2 = 3;
												}
												continue;
											}
											case 3:
												scene6 = scene7;
												func4 = func5;
												obj7 = new Action<Scene>(<>8__1.positionTransition.PreserveDisplayPositions);
												goto IL_0b8a;
											case 4:
											{
												Scene scene9 = scene8;
												Func<Scene, ETTask> func7 = func6;
												object obj9 = obj8;
												System.Action action = ((Entity)(<>8__1.stageOneScene)).GetComponent<PreBattleViewComponent>().CreateStage;
												TraceRt.ViewEnter((142995155));
												ETTask eTTask5 = BattleContentLoader.LoadBattleContentAsync((Scene)(scene9), (Func<Scene, ETTask>)(func7), (Action<Scene>)(obj9), (System.Action)(action));
												TraceRt.ViewExit();
												eTTask = ((ETTask)(eTTask5)).GetAwaiter();
												if (!((ETTask)(eTTask)).IsCompleted)
												{
													num2 = 6;
													continue;
												}
												goto IL_0ac4;
											}
											default:
												num2 = ((num != ExprUtility.Add((2018297415), (-2018297411))) ? 2 : 1);
												continue;
											case 1:
												eTTask = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_0ac4;
											case 6:
												num = (<>1__state = 4);
												<>u__1 = eTTask;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
												return;
											case 0:
												scene6 = scene7;
												func4 = func5;
												obj7 = null;
												goto IL_0b8a;
											case 7:
												{
													((ETTask)(eTTask)).GetResult();
													break;
												}
												IL_0b8a:
												obj8 = obj7;
												func6 = func4;
												scene8 = scene6;
												num2 = 4;
												continue;
												IL_0ac4:
												num2 = 7;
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
											default:
												if (num < 0)
												{
													num2 = 2;
													continue;
												}
												break;
											case 0:
												<>7__wrap4.Dispose();
												break;
											case 2:
												if (<>7__wrap4 != null)
												{
													num2 = 0;
													continue;
												}
												break;
											}
											break;
										}
									}
									num2 = 2;
									while (true)
									{
										ref <RunCoreAsync>d__6 reference10;
										object obj10;
										switch (num2)
										{
										default:
										{
											<>7__wrap4 = null;
											ProgressService progressService5 = ET.Singleton<ProgressService>.Instance;
											if (progressService5 == null)
											{
												progressService4 = progressService5;
												reference11 = ref this;
												num2 = 1;
											}
											else
											{
												progressService4 = progressService5;
												reference11 = ref this;
												num2 = 0;
											}
											continue;
										}
										case 1:
											reference10 = ref reference11;
											obj10 = null;
											goto IL_0c8e;
										case 0:
											reference10 = ref reference11;
											obj10 = ((ProgressService)(progressService4)).Scope((ProgressSegment)(BattleProgress.CatchUp));
											goto IL_0c8e;
										case 3:
											break;
											IL_0c8e:
											obj11 = obj10;
											reference12 = ref reference10;
											num2 = 3;
											continue;
										}
										break;
									}
									reference12.<>7__wrap4 = (IDisposable)obj11;
									goto IL_0c9f;
								}
								break;
							}
							ProgressService progressService8 = default;
							while (true)
							{
								switch (num2)
								{
								case 11:
									ShowcaseFormationHelper.ApplyShowcaseFormation((Scene)(<>8__1.scene));
									eTTask = ((ETTask)(ShowcaseFormationHelper.AlignOpponentFormationAsync((Scene)(<>8__1.scene)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 6;
										continue;
									}
									goto IL_0fc0;
								case 9:
									break;
								case 3:
									((ETTask)(eTTask)).GetResult();
									goto IL_0f25;
								case 4:
									eTTask = ((ETTask)(((ShowcasePositionTransition)(<>8__1.positionTransition)).PlaceForDisplayAsync((Scene)(((Scene)(<>8__1.scene)).CurrentScene())))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_0ed0;
								case 0:
									((ProgressService)(progressService8)).Finish((ProgressSession)(<session>5__3));
									break;
								default:
									<>7__wrap4 = null;
									num2 = ((<>8__1.positionTransition != null) ? 4 : 11);
									continue;
								case 10:
									((ETTask)(eTTask)).GetResult();
									goto IL_0f25;
								case 6:
									num = (<>1__state = 7);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 2:
									num = (<>1__state = 6);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 8:
								{
									ProgressService progressService7 = ET.Singleton<ProgressService>.Instance;
									if (progressService7 == null)
									{
										progressService8 = progressService7;
										num2 = 9;
									}
									else
									{
										progressService8 = progressService7;
										num2 = 0;
									}
									continue;
								}
								case 5:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0ed0;
								case 7:
									{
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0fc0;
									}
									IL_0ed0:
									num2 = 10;
									continue;
									IL_0f25:
									num2 = 8;
									continue;
									IL_0fc0:
									num2 = 3;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							ProgressService progressService10 = default;
							while (true)
							{
								switch (num2)
								{
								case 3:
									break;
								default:
									if (num < 0)
									{
										num2 = 2;
										continue;
									}
									break;
								case 1:
									((ProgressService)(progressService10)).Abort((ProgressSession)(<session>5__3));
									break;
								case 2:
								{
									ProgressService progressService9 = ET.Singleton<ProgressService>.Instance;
									if (progressService9 == null)
									{
										progressService10 = progressService9;
										num2 = 3;
									}
									else
									{
										progressService10 = progressService9;
										num2 = 1;
									}
									continue;
								}
								}
								break;
							}
						}
						num2 = 8;
						PreBattleViewComponent preBattleViewComponent3 = default;
						ref <RunCoreAsync>d__6 reference14 = default;
						Func<bool> func9 = default;
						object obj13 = default;
						CameraComponent cameraComponent6 = default;
						ref <RunCoreAsync>d__6 reference15 = default;
						object obj14 = default;
						ShowcasePositionTransition showcasePositionTransition = default;
						while (true)
						{
							ref <RunCoreAsync>d__6 reference13;
							object obj12;
							object obj15;
							switch (num2)
							{
							case 9:
							{
								PreBattleViewComponent preBattleViewComponent4 = ((Entity)(<>8__1.stageOneScene)).GetComponent<PreBattleViewComponent>();
								if (preBattleViewComponent4 == null)
								{
									preBattleViewComponent3 = preBattleViewComponent4;
									num2 = 5;
								}
								else
								{
									preBattleViewComponent3 = preBattleViewComponent4;
									num2 = 6;
								}
								continue;
							}
							default:
								if (<>8__1.positionTransition != null)
								{
									num2 = 11;
									continue;
								}
								goto case 5;
							case 2:
								break;
							case 4:
								reference13 = ref reference14;
								obj12 = null;
								goto IL_1463;
							case 1:
							{
								func9 = (Func<bool>)obj13;
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30205), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
								CameraComponent cameraComponent5 = <cameraComp>5__2;
								if (cameraComponent5 == null)
								{
									cameraComponent6 = cameraComponent5;
									num2 = 14;
								}
								else
								{
									cameraComponent6 = cameraComponent5;
									num2 = 12;
								}
								continue;
							}
							case 11:
								if (!((Entity)(<>8__1.stageOneScene)).IsDisposed)
								{
									num2 = 13;
									continue;
								}
								goto case 5;
							case 7:
								obj15 = (Func<bool>)(() =>
								{
									int num4 = 2;
									while (true)
									{
										switch (num4)
										{
										case 0:
											return ((ShowcasePositionTransition)(<>8__1.positionTransition)).HasBattleMoveStarted();
										default:
											num4 = (<>8__1.moveFinished ? 1 : 0);
											break;
										case 1:
											return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										}
									}
								});
								goto IL_1473;
							case 12:
								((CameraComponent)(cameraComponent6)).PlayShowcaseCamSegment((EShowcaseCamSegment)(3), (Func<bool>)(func9));
								goto case 14;
							case 13:
								if (<>8__1.stageOneScene == ((Scene)(<>8__1.scene)).CurrentScene())
								{
									num2 = 9;
									continue;
								}
								goto case 5;
							case 10:
								reference15.<moveTask>5__4 = (ETTask)obj14;
								<>8__1.moveFinished = (byte)(0) != 0;
								if (<>8__1.positionTransition != null)
								{
									num2 = 7;
									continue;
								}
								obj15 = null;
								goto IL_1473;
							case 5:
								num2 = 3;
								continue;
							case 3:
							{
								FakeViewComponentSystem.SetFakeViewState((Scene)(((Scene)(<>8__1.scene)).CurrentScene()), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								ShowcasePositionTransition showcasePositionTransition2 = <>8__1.positionTransition;
								if (showcasePositionTransition2 == null)
								{
									showcasePositionTransition = showcasePositionTransition2;
									reference14 = ref this;
									num2 = 4;
								}
								else
								{
									showcasePositionTransition = showcasePositionTransition2;
									reference14 = ref this;
									num2 = 0;
								}
								continue;
							}
							case 14:
								num2 = 2;
								continue;
							case 0:
								reference13 = ref reference14;
								obj12 = ((ShowcasePositionTransition)(showcasePositionTransition)).MoveToBattleAsync((Scene)(((Scene)(<>8__1.scene)).CurrentScene()));
								goto IL_1463;
							case 6:
								{
									((PreBattleViewComponent)(preBattleViewComponent3)).InitPos((((ShowcasePositionTransition)(<>8__1.positionTransition)).BattleStagePosition));
									goto case 5;
								}
								IL_1463:
								obj14 = obj12;
								reference15 = ref reference13;
								num2 = 10;
								continue;
								IL_1473:
								obj13 = obj15;
								num2 = 1;
								continue;
							}
							break;
						}
						<>7__wrap5 = null;
						<>7__wrap6 = 0;
						goto case 8;
					}
					case 8:
						try
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									num2 = ((num != 8) ? 2 : 4);
									continue;
								case 3:
									num = (<>1__state = 8);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 2:
								{
									ET.EventSystem eventSystem7 = ET.Singleton<ET.EventSystem>.Instance;
									Scene clientScene3 = YIUIComponent.ClientScene;
									TraceRt.ViewEnter((319254211));
									ETTask eTTask6 = ((ET.EventSystem)(eventSystem7)).PublishAsync((Scene)(clientScene3), (default));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(eTTask6)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_14cb;
								}
								case 4:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_14cb;
								case 0:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_14cb:
									num2 = 0;
									continue;
								}
								break;
							}
						}
						catch (object obj16)
						{
							obj17 = 0 switch
							{
								_ => <>7__wrap5 = obj16, 
							};
						}
						num2 = 8;
						break;
					case 9:
						num2 = 3;
						break;
					case 11:
						num2 = 18;
						break;
					case 10:
						{
							num2 = 2;
							break;
						}
						IL_0030:
						while (true)
						{
							ET.EventSystem eventSystem;
							Scene scene2;
							ref Evt_ShowLoading reference3;
							string text;
							ref <RunCoreAsync>d__6 reference;
							object obj;
							switch (num2)
							{
							case 6:
							{
								ET.EventSystem eventSystem6 = eventSystem3;
								Scene scene5 = scene4;
								reference5.UIPath = (string)uIPath;
								Evt_ShowLoading evt_ShowLoading2 = evt_ShowLoading;
								TraceRt.ViewEnter((504803635));
								ETTask eTTask3 = ((ET.EventSystem)(eventSystem6)).PublishAsync((Scene)(scene5), (evt_ShowLoading2));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask3)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 26;
									continue;
								}
								goto IL_037f;
							}
							case 28:
								num2 = 21;
								continue;
							case 32:
								eventSystem = eventSystem2;
								scene2 = scene3;
								reference3 = ref reference4;
								text = "PVEMatchLoadingPanel";
								goto IL_08aa;
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0342;
							case 20:
								if (((Entity)(<>8__1.stageOneScene)).IsDisposed)
								{
									goto end_IL_0030;
								}
								num2 = 4;
								continue;
							case 29:
							{
								CameraComponent cameraComponent4 = <cameraComp>5__2;
								if (cameraComponent4 == null)
								{
									cameraComponent3 = cameraComponent4;
									num2 = 28;
								}
								else
								{
									cameraComponent3 = cameraComponent4;
									num2 = 11;
								}
								continue;
							}
							case 25:
							{
								((ETTask)(eTTask)).GetResult();
								CameraComponent cameraComponent = <cameraComp>5__2;
								if (cameraComponent == null)
								{
									cameraComponent2 = cameraComponent;
									num2 = 34;
								}
								else
								{
									cameraComponent2 = cameraComponent;
									num2 = 13;
								}
								continue;
							}
							case 7:
								((PreBattleViewComponent)(preBattleViewComponent)).SetShowcase((ExprUtility.Xor((-2097817526), (-2097817525))));
								goto case 12;
							case 5:
								((ETTask)(eTTask)).GetResult();
								if (<>8__1.stageOneScene == null)
								{
									goto end_IL_0030;
								}
								num2 = 20;
								continue;
							case 4:
								<cameraComp>5__2 = ((Entity)(<>8__1.stageOneScene)).GetComponent<CameraComponent>();
								eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
								if (<>8__1.options.WaitEntryConfirm)
								{
									num2 = 15;
									continue;
								}
								if (eventDispatcherComponent != null)
								{
									num2 = 19;
									continue;
								}
								goto IL_02b7;
							case 27:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_037f;
							case 24:
								reference = ref reference2;
								obj = ((ProgressService)(progressService2)).Begin((BattleProgress.Incremental()));
								goto IL_08de;
							case 19:
								((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
								goto IL_02b7;
							case 13:
								((CameraComponent)(cameraComponent2)).PlayShowcaseCamSegment((EShowcaseCamSegment)(2), (Func<bool>)(null));
								goto case 34;
							case 9:
								if (((Scene)(<>8__1.scene)).CurrentScene() == <>8__1.stageOneScene)
								{
									goto IL_02b7;
								}
								goto IL_0312;
							case 2:
								((ETTask)(eTTask)).GetResult();
								if (!((Entity)(<>8__1.stageOneScene)).IsDisposed)
								{
									num2 = 9;
									continue;
								}
								goto IL_0312;
							case 10:
								Log.Warning((string)("[BattleEntry] 等待入口界面确认期间场景已切换，终止进战斗流程"));
								goto end_IL_0030;
							case 16:
							{
								ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_BattleAudio evt_BattleAudio = new Evt_BattleAudio
								{
									dungeonID = ((BattleSetupData)(((BattleEntryData)(<>8__1.options.Entry)).Setup)).BattleId,
									stageType = (CommonState)3,
									signalState = (SignalStateType)(0)
								};
								TraceRt.ViewEnter((396839121));
								((ET.EventSystem)(eventSystem4)).Publish((Scene)(clientScene), (evt_BattleAudio));
								TraceRt.ViewExit();
								ET.EventSystem eventSystem5 = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene2 = YIUIComponent.ClientScene;
								evt_ShowLoading = default;
								if (!string.IsNullOrWhiteSpace(<>8__1.options.StageTwoLoadingPanelName))
								{
									reference4 = ref evt_ShowLoading;
									scene3 = clientScene2;
									eventSystem2 = eventSystem5;
									num2 = 0;
								}
								else
								{
									reference4 = ref evt_ShowLoading;
									scene3 = clientScene2;
									eventSystem2 = eventSystem5;
									num2 = 32;
								}
								continue;
							}
							case 11:
								((CameraComponent)(cameraComponent3)).PlayShowcaseCamSegment((EShowcaseCamSegment)(1), (Func<bool>)(null));
								goto case 28;
							case 17:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_020f;
							case 12:
								num2 = 29;
								continue;
							case 33:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								eventSystem = eventSystem2;
								scene2 = scene3;
								reference3 = ref reference4;
								text = <>8__1.options.StageTwoLoadingPanelName;
								goto IL_08aa;
							case 31:
								reference6.<session>5__3 = (ProgressSession)obj2;
								break;
							case 23:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 15:
								eTTask = ((ETTask)(ShowcaseBattleEntryFlow.NotifyReadyAndWaitConfirmAsync((EventDispatcherComponent)(eventDispatcherComponent)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 23;
									continue;
								}
								goto IL_020f;
							case 18:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0103;
							case 3:
							{
								PreBattleViewComponent preBattleViewComponent2 = ((Entity)(<>8__1.stageOneScene)).GetComponent<PreBattleViewComponent>();
								if (preBattleViewComponent2 == null)
								{
									preBattleViewComponent = preBattleViewComponent2;
									num2 = 12;
								}
								else
								{
									preBattleViewComponent = preBattleViewComponent2;
									num2 = 7;
								}
								continue;
							}
							case 34:
								num2 = 16;
								continue;
							case 22:
							{
								((ETTask)(eTTask)).GetResult();
								ProgressService progressService = ET.Singleton<ProgressService>.Instance;
								if (progressService == null)
								{
									progressService2 = progressService;
									reference2 = ref this;
									num2 = 14;
								}
								else
								{
									progressService2 = progressService;
									reference2 = ref this;
									num2 = 24;
								}
								continue;
							}
							case 14:
								reference = ref reference2;
								obj = null;
								goto IL_08de;
							case 21:
								eTTask = ((ETTask)(ShowcaseBattleEntryFlow.WaitShowcaseCamSegment((CameraComponent)(<cameraComp>5__2)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 33;
									continue;
								}
								goto IL_0342;
							default:
							{
								<>8__1 = new <>c__DisplayClass6_0();
								<>8__1.options = options;
								<>8__1.scene = this.scene;
								<>8__1.engine = engine;
								<>8__1.positionTransition = null;
								<>8__1.stageOneScene = null;
								Scene scene = <>8__1.scene;
								BattleEntryData entry = <>8__1.options.Entry;
								Func<ETTask> func = [AsyncStateMachine(typeof(<>c__DisplayClass6_0.<<RunCoreAsync>b__1>d))] () =>
								{
									<>c__DisplayClass6_0.<<RunCoreAsync>b__1>d obj19 = default;
									obj19.<>t__builder = ETAsyncTaskMethodBuilder.Create();
									obj19.<>4__this = <>8__1;
									obj19.<>1__state = -1;
									((ETAsyncTaskMethodBuilder*)((nint)(&obj19.<>t__builder)))->Start(ref *(ShowcaseBattleEntryFlow.<>c__DisplayClass6_0.<<RunCoreAsync>b__1>d*)((UIntPtr)(&obj19)));
									return ((ETAsyncTaskMethodBuilder*)((nint)(&obj19.<>t__builder)))->Task;
								};
								Func<ETTask> func2 = [AsyncStateMachine(typeof(<>c__DisplayClass6_0.<<RunCoreAsync>b__2>d))] () =>
								{
									<>c__DisplayClass6_0.<<RunCoreAsync>b__2>d obj19 = default;
									obj19.<>t__builder = ETAsyncTaskMethodBuilder.Create();
									obj19.<>4__this = <>8__1;
									obj19.<>1__state = -1;
									((ETAsyncTaskMethodBuilder*)((nint)(&obj19.<>t__builder)))->Start(ref *(ShowcaseBattleEntryFlow.<>c__DisplayClass6_0.<<RunCoreAsync>b__2>d*)((UIntPtr)(&obj19)));
									return ((ETAsyncTaskMethodBuilder*)((nint)(&obj19.<>t__builder)))->Task;
								};
								string entryPanelName = <>8__1.options.EntryPanelName;
								int num3 = 1;
								TraceRt.ViewEnter((33975098));
								ETTask eTTask2 = SceneChangeHelper.GotoBattleAsync((Scene)(scene), (BattleEntryData)(entry), (Func<ETTask>)(func), (Func<ETTask>)(func2), (string)(entryPanelName), (EBattleLoadMode)(num3));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 30;
									continue;
								}
								goto IL_0103;
							}
							case 26:
								num = (<>1__state = 3);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 30:
								{
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								}
								IL_0342:
								num2 = 25;
								continue;
								IL_0103:
								num2 = 5;
								continue;
								IL_08aa:
								uIPath = text;
								reference5 = ref reference3;
								scene4 = scene2;
								eventSystem3 = eventSystem;
								num2 = 6;
								continue;
								IL_020f:
								num2 = 2;
								continue;
								IL_0312:
								num2 = 10;
								continue;
								IL_08de:
								obj2 = obj;
								reference6 = ref reference;
								num2 = 31;
								continue;
								IL_037f:
								num2 = 22;
								continue;
								IL_02b7:
								num2 = 3;
								continue;
							}
							goto case 4;
							continue;
							end_IL_0030:
							break;
						}
						goto end_IL_0024;
					}
					Exception source = default;
					PreBattleViewComponent preBattleViewComponent10 = default;
					PreBattleViewComponent preBattleViewComponent9 = default;
					PreBattleViewComponent preBattleViewComponent6 = default;
					PreBattleViewComponent preBattleViewComponent7 = default;
					Action<Scene> action2 = default;
					CameraComponent cameraComponent8 = default;
					Scene scene11 = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					CameraComponent cameraComponent10 = default;
					while (true)
					{
						PreBattleViewComponent preBattleViewComponent8;
						switch (num2)
						{
						case 11:
							if (<cameraComp>5__2 != null)
							{
								num2 = 16;
								break;
							}
							goto end_IL_1603;
						case 23:
							num2 = 14;
							break;
						case 12:
						{
							Exception obj18 = obj17 as Exception;
							if (obj18 == null)
							{
								source = obj18;
								num2 = 19;
							}
							else
							{
								source = obj18;
								num2 = 22;
							}
							break;
						}
						case 28:
						{
							<>7__wrap5 = null;
							PreBattleViewComponent preBattleViewComponent11 = ((Entity)(((Scene)(<>8__1.scene)).CurrentScene())).GetComponent<PreBattleViewComponent>();
							if (preBattleViewComponent11 == null)
							{
								preBattleViewComponent10 = preBattleViewComponent11;
								preBattleViewComponent9 = preBattleViewComponent11;
								num2 = 5;
							}
							else
							{
								preBattleViewComponent10 = preBattleViewComponent11;
								preBattleViewComponent9 = preBattleViewComponent11;
								num2 = 30;
							}
							break;
						}
						case 27:
							num = (<>1__state = ExprUtility.Multiply((-1698596379), (-1555418321)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_1727;
						case 5:
							preBattleViewComponent8 = preBattleViewComponent9;
							goto IL_1ba8;
						case 18:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_1a87;
						case 25:
						{
							PreBattleViewComponent preBattleViewComponent5 = preBattleViewComponent6;
							if (preBattleViewComponent5 == null)
							{
								preBattleViewComponent7 = preBattleViewComponent5;
								num2 = 15;
							}
							else
							{
								preBattleViewComponent7 = preBattleViewComponent5;
								num2 = 29;
							}
							break;
						}
						case 10:
							num2 = 20;
							break;
						case 1:
							obj17 = <>7__wrap5;
							if (obj17 != null)
							{
								num2 = 12;
								break;
							}
							goto IL_1925;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_19d1;
						default:
							if (<moveTask>5__4 != null)
							{
								num2 = 0;
								break;
							}
							goto IL_1b55;
						case 19:
							throw obj17;
						case 16:
							eTTask = ((ETTask)(((CameraComponent)(<cameraComp>5__2)).CompleteShowcaseBattleCameraHandoffAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 27;
								break;
							}
							goto IL_1a87;
						case 24:
							num2 = 11;
							break;
						case 33:
							action2(<>8__1.scene);
							goto case 24;
						case 22:
							ExceptionDispatchInfo.Capture(source).Throw();
							goto IL_1925;
						case 31:
							((CameraComponent)(cameraComponent8)).BeginShowcaseBattleCameraHandoff();
							goto case 23;
						case 20:
						{
							Action<Scene> onEnteredBattle = <>8__1.options.OnEnteredBattle;
							if (onEnteredBattle == null)
							{
								action2 = onEnteredBattle;
								num2 = 24;
							}
							else
							{
								action2 = onEnteredBattle;
								num2 = 33;
							}
							break;
						}
						case 14:
						{
							scene11 = ((Scene)(<>8__1.scene)).CurrentScene();
							Scene scene12 = scene11;
							TraceRt.ViewEnter((126742837));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene12));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (battleWorldSnapshot != null)
							{
								num2 = 7;
								break;
							}
							goto IL_16d7;
						}
						case 0:
							eTTask = ((ETTask)(<moveTask>5__4)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 26;
								break;
							}
							goto IL_1727;
						case 17:
							((CameraComponent)(cameraComponent10)).PlayShowcaseCamSegment((EShowcaseCamSegment)(4), (Func<bool>)(null));
							goto case 10;
						case 21:
							eTTask = ((ETTask)(ShowcaseBattleEntryFlow.WaitShowcaseCamSegment((CameraComponent)(<cameraComp>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 32;
								break;
							}
							goto IL_19d1;
						case 32:
							num = (<>1__state = ExprUtility.Add((-201418147), (201418157)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 15:
							num2 = 13;
							break;
						case 30:
							preBattleViewComponent8 = preBattleViewComponent9;
							((PreBattleViewComponent)(preBattleViewComponent10)).SetShowcase((0));
							goto IL_1ba8;
						case 34:
						{
							((ETTask)(eTTask)).GetResult();
							CameraComponent cameraComponent9 = <cameraComp>5__2;
							if (cameraComponent9 == null)
							{
								cameraComponent10 = cameraComponent9;
								num2 = 10;
							}
							else
							{
								cameraComponent10 = cameraComponent9;
								num2 = 17;
							}
							break;
						}
						case 29:
							((PreBattleViewComponent)(preBattleViewComponent7)).SetState((EPreBattleState)(6));
							goto case 15;
						case 6:
							((ETTask)(eTTask)).GetResult();
							<>8__1.moveFinished = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto IL_1b55;
						case 7:
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).PreBattleType == (EPreBattleType)3)
							{
								num2 = 4;
								break;
							}
							goto IL_16d7;
						case 26:
							num = (<>1__state = 9);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_1603;
						case 4:
							BattleLineupGate.ExitPreBattle((Scene)(scene11));
							goto IL_16d7;
						case 13:
							{
								CameraComponent cameraComponent7 = <cameraComp>5__2;
								if (cameraComponent7 == null)
								{
									cameraComponent8 = cameraComponent7;
									num2 = 23;
								}
								else
								{
									cameraComponent8 = cameraComponent7;
									num2 = 31;
								}
								break;
							}
							IL_1a87:
							num2 = 9;
							break;
							IL_1ba8:
							preBattleViewComponent6 = preBattleViewComponent8;
							num2 = 25;
							break;
							IL_16d7:
							num2 = 21;
							break;
							IL_1727:
							num2 = 6;
							break;
							IL_1b55:
							num2 = 1;
							break;
							IL_19d1:
							num2 = 34;
							break;
							IL_1925:
							num2 = 28;
							break;
						}
						continue;
						end_IL_1603:
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<>8__1 = null;
					<cameraComp>5__2 = null;
					<session>5__3 = null;
					<moveTask>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				<cameraComp>5__2 = null;
				<session>5__3 = null;
				<moveTask>5__4 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				[AsyncStateMachine(typeof(<>c__DisplayClass6_0.<<RunCoreAsync>g__SetupUpperLayerComponentsAsync|0>d))]
				unsafe ETTask SetupUpperLayerComponentsAsync(Scene currentScene)
				{
					<>c__DisplayClass6_0.<<RunCoreAsync>g__SetupUpperLayerComponentsAsync|0>d obj19 = default;
					obj19.<>t__builder = ETAsyncTaskMethodBuilder.Create();
					obj19.<>4__this = this;
					obj19.currentScene = currentScene;
					obj19.<>1__state = -1;
					((ETAsyncTaskMethodBuilder*)((nint)(&obj19.<>t__builder)))->Start(ref *(ShowcaseBattleEntryFlow.<>c__DisplayClass6_0.<<RunCoreAsync>g__SetupUpperLayerComponentsAsync|0>d*)((UIntPtr)(&obj19)));
					return ((ETAsyncTaskMethodBuilder*)((nint)(&obj19.<>t__builder)))->Task;
				}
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
		private struct <RunEntryConfirmTimeout>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ETCancellationToken token;

			public System.Action onTimeout;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((30000), (ETCancellationToken)(token), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a7;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a7;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								onTimeout();
								break;
							}
							IL_00a7:
							num2 = 2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitShowcaseCamSegment>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CameraComponent cameraComp;

			private int <waited>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							Log.Error((string)("[Showcase] 相机过渡段超时未播完，强制继续"));
							break;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((16), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0183;
						case 2:
							num2 = ((<waited>5__2 < 5000) ? 5 : 6);
							continue;
						case 8:
							((ETTask)(eTTask)).GetResult();
							<waited>5__2 += 16;
							goto IL_00f8;
						case 7:
							if (((CameraComponent)(cameraComp)).IsShowcaseCamSegmentFinished())
							{
								break;
							}
							num2 = 2;
							continue;
						case 0:
							<waited>5__2 = 0;
							goto IL_00f8;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0183;
						default:
							{
								if (cameraComp == null)
								{
									break;
								}
								num2 = 0;
								continue;
							}
							IL_0183:
							num2 = 8;
							continue;
							IL_00f8:
							num2 = 7;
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

		private const int EntryConfirmTimeoutMs = 30000;

		private const int SoundEnterBattle = 30205;

		[AsyncStateMachine(typeof(<WaitShowcaseCamSegment>d__2))]
		private unsafe static ETTask WaitShowcaseCamSegment(CameraComponent cameraComp)
		{
			<WaitShowcaseCamSegment>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.cameraComp = cameraComp;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowcaseBattleEntryFlow.<WaitShowcaseCamSegment>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<NotifyReadyAndWaitConfirmAsync>d__3))]
		private unsafe static ETTask NotifyReadyAndWaitConfirmAsync(EventDispatcherComponent dispatcher)
		{
			<NotifyReadyAndWaitConfirmAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.dispatcher = dispatcher;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowcaseBattleEntryFlow.<NotifyReadyAndWaitConfirmAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RunEntryConfirmTimeout>d__4))]
		private unsafe static ETTask RunEntryConfirmTimeout(System.Action onTimeout, ETCancellationToken token)
		{
			<RunEntryConfirmTimeout>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.onTimeout = onTimeout;
			obj.token = token;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowcaseBattleEntryFlow.<RunEntryConfirmTimeout>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RunAsync>d__5))]
		public unsafe static ETTask RunAsync(Scene scene, EngineRuntime engine, ShowcaseBattleEntryOptions options)
		{
			<RunAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.engine = engine;
			obj.options = options;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowcaseBattleEntryFlow.<RunAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RunCoreAsync>d__6))]
		private unsafe static ETTask RunCoreAsync(Scene scene, EngineRuntime engine, ShowcaseBattleEntryOptions options)
		{
			<RunCoreAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.engine = engine;
			obj.options = options;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowcaseBattleEntryFlow.<RunCoreAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
