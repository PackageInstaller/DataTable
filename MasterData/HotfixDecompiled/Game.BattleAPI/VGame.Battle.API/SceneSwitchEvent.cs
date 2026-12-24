namespace VGame.Battle.API
{
	[Event(SceneType.Client)]
	public class SceneSwitchEvent : EventWithRes2<Evt_SwitchScene>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<Dispatch>b__1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass6_0 <>4__this;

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
						int num2 = ((num == 0) ? 9 : 2);
						ETTask eTTask = default;
						IInteractionBlockScope interactionBlockScope2 = default;
						ProgressService progressService = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								obj.loadingHandled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								eTTask = ((ETTask)(((EventWithRes<Evt_SwitchScene>)(obj.<>4__this)).HideLoading((Scene)(obj.clientScene), (obj.evt), (obj.loadingOptions)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 12;
									continue;
								}
								goto IL_0215;
							case 12:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneSwitchEvent.<>c__DisplayClass6_0.<<Dispatch>b__1>d*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							case 8:
							{
								((ETTask)(eTTask)).GetResult();
								IInteractionBlockScope interactionBlockScope = obj.block;
								if (interactionBlockScope == null)
								{
									interactionBlockScope2 = interactionBlockScope;
									num2 = 3;
								}
								else
								{
									interactionBlockScope2 = interactionBlockScope;
									num2 = 7;
								}
								continue;
							}
							case 9:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0295;
							case 4:
								num2 = 1;
								continue;
							case 10:
							{
								((ETTask)(eTTask)).GetResult();
								ProgressService progressService2 = Singleton<ProgressService>.Instance;
								if (progressService2 == null)
								{
									progressService = progressService2;
									num2 = 4;
								}
								else
								{
									progressService = progressService2;
									num2 = 6;
								}
								continue;
							}
							case 11:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0215;
							case 7:
								interactionBlockScope2.Dispose();
								break;
							case 0:
								eTTask = ((ETTask)(((ISceneLoadPipeline)(SceneLoadPipeline.Instance)).CompleteSceneLoad((Scene)(obj.clientScene), (SceneSwitchContext)(obj.<>4__this._sceneContext)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_0295;
							case 5:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneSwitchEvent.<>c__DisplayClass6_0.<<Dispatch>b__1>d*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							case 6:
								((ProgressService)(progressService)).Finish((ProgressSession)(obj.session));
								goto case 4;
							default:
								num2 = ((num != (1)) ? 0 : 11);
								continue;
							case 3:
								break;
								IL_0295:
								num2 = 10;
								continue;
								IL_0215:
								num2 = 8;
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

			public SceneSwitchEvent <>4__this;

			public Scene clientScene;

			public Evt_SwitchScene evt;

			public ProgressSession session;

			public IInteractionBlockScope block;

			public LoadingOptions loadingOptions;

			public bool loadingHandled;

			internal ETTask <Dispatch>b__0()
			{
				return ((EventWithRes<Evt_SwitchScene>)(<>4__this)).ShowLoading((Scene)(clientScene), (evt), (loadingOptions));
			}

			[AsyncStateMachine(typeof(<<Dispatch>b__1>d))]
			internal unsafe ETTask <Dispatch>b__1()
			{
				<<Dispatch>b__1>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneSwitchEvent.<>c__DisplayClass6_0.<<Dispatch>b__1>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Dispatch>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SceneSwitchEvent <>4__this;

			public Scene clientScene;

			public Evt_SwitchScene evt;

			public IInteractionBlockScope block;

			private <>c__DisplayClass6_0 <>8__1;

			private IDisposable <>7__wrap1;

			private object <>u__1;

			private object <>7__wrap2;

			private int <>7__wrap3;

			private bool <>7__wrap4;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneSwitchEvent sceneSwitchEvent = <>4__this;
				bool flag2;
				try
				{
					int num2 = 2;
					<>c__DisplayClass6_0 obj3 = default;
					object session = default;
					<>c__DisplayClass6_0 obj2 = default;
					ProgressService progressService2 = default;
					while (true)
					{
						<>c__DisplayClass6_0 obj4;
						object obj5;
						switch (num2)
						{
						case 4:
							obj3.session = (ProgressSession)session;
							break;
						default:
							if ((uint)num > (uint)(11))
							{
								num2 = 3;
								continue;
							}
							break;
						case 0:
							obj4 = obj2;
							obj5 = null;
							goto IL_012a;
						case 1:
							obj4 = obj2;
							obj5 = ((ProgressService)(progressService2)).Begin((SceneSwitchContext)(sceneSwitchEvent._sceneContext));
							goto IL_012a;
						case 3:
							{
								<>8__1 = new <>c__DisplayClass6_0();
								<>8__1.<>4__this = <>4__this;
								<>8__1.clientScene = clientScene;
								<>8__1.evt = evt;
								<>8__1.block = block;
								<>c__DisplayClass6_0 obj = <>8__1;
								ProgressService progressService = Singleton<ProgressService>.Instance;
								if (progressService == null)
								{
									progressService2 = progressService;
									obj2 = obj;
									num2 = 0;
								}
								else
								{
									progressService2 = progressService;
									obj2 = obj;
									num2 = 1;
								}
								continue;
							}
							IL_012a:
							session = obj5;
							obj3 = obj4;
							num2 = 4;
							continue;
						}
						break;
					}
					try
					{
						ETTask<bool> eTTask = default;
						bool flag3 = default;
						ETTask eTTask2 = default;
						object obj15 = default;
						switch (num)
						{
						default:
						{
							num2 = 1;
							ProgressService progressService3 = default;
							ref <Dispatch>d__6 reference2 = default;
							object obj7 = default;
							ref <Dispatch>d__6 reference3 = default;
							while (true)
							{
								ref <Dispatch>d__6 reference;
								object obj6;
								switch (num2)
								{
								default:
								{
									ProgressService progressService4 = Singleton<ProgressService>.Instance;
									if (progressService4 == null)
									{
										progressService3 = progressService4;
										reference2 = ref this;
										num2 = 0;
									}
									else
									{
										progressService3 = progressService4;
										reference2 = ref this;
										num2 = 2;
									}
									continue;
								}
								case 2:
									reference = ref reference2;
									obj6 = ((ProgressService)(progressService3)).Scope((ProgressSegment)(SceneSwitchProgress.Prepare));
									goto IL_01f9;
								case 0:
									reference = ref reference2;
									obj6 = null;
									goto IL_01f9;
								case 3:
									break;
									IL_01f9:
									obj7 = obj6;
									reference3 = ref reference;
									num2 = 3;
									continue;
								}
								break;
							}
							reference3.<>7__wrap1 = (IDisposable)obj7;
							goto case 0;
						}
						case 0:
							try
							{
								num2 = ((num != 0) ? 3 : 2);
								while (true)
								{
									switch (num2)
									{
									case 1:
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(SceneSwitchEvent.<Dispatch>d__6*)((UIntPtr)Unsafe.AsPointer(ref this)));
										return;
									case 2:
										eTTask = (ETTask<bool>)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0276;
									default:
										Log.LogInfo((string)("[Scene] 场景切换事件，准备开始，场景 ID：{0}，场景类型：{1}"), (sceneSwitchEvent._sceneContext.SceneID), (ESceneType)((int)sceneSwitchEvent._sceneContext.SceneType));
										eTTask = ((ETTask<bool>)(((ISceneLoadPipeline)(SceneLoadPipeline.Instance)).PrepareSceneLoad((Scene)(<>8__1.clientScene), (SceneSwitchContext)(sceneSwitchEvent._sceneContext)))).GetAwaiter();
										if (!((ETTask<bool>)(eTTask)).IsCompleted)
										{
											num2 = 1;
											continue;
										}
										goto IL_0276;
									case 0:
										{
											flag3 = ((ETTask<bool>)(eTTask)).GetResult();
											break;
										}
										IL_0276:
										num2 = 0;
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
									case 1:
										<>7__wrap1.Dispose();
										break;
									default:
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											num2 = 0;
											continue;
										}
										break;
									case 0:
										if (<>7__wrap1 != null)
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
							goto IL_0393;
						case 1:
							num2 = 0;
							goto IL_0393;
						case 2:
						case 3:
						case 4:
						case 5:
						case 6:
						case 7:
						case 8:
						case 9:
						case 10:
							try
							{
								num2 = 3;
								ref <Dispatch>d__6 reference5 = default;
								ProgressService progressService5 = default;
								ref <Dispatch>d__6 reference6 = default;
								object obj9 = default;
								bool flag = default;
								ref <Dispatch>d__6 reference8 = default;
								ProgressService progressService6 = default;
								object obj11 = default;
								ref <Dispatch>d__6 reference9 = default;
								ProgressService progressService8 = default;
								ref <Dispatch>d__6 reference11 = default;
								object obj13 = default;
								ref <Dispatch>d__6 reference12 = default;
								while (true)
								{
									ref <Dispatch>d__6 reference4;
									object obj8;
									switch (num2)
									{
									case 2:
										reference4 = ref reference5;
										obj8 = null;
										goto IL_0684;
									case 1:
									{
										ProgressService progressService10 = Singleton<ProgressService>.Instance;
										if (progressService10 == null)
										{
											progressService5 = progressService10;
											reference5 = ref this;
											num2 = 2;
										}
										else
										{
											progressService5 = progressService10;
											reference5 = ref this;
											num2 = 4;
										}
										continue;
									}
									case 0:
										reference6.<>7__wrap1 = (IDisposable)obj9;
										goto IL_0695;
									default:
										switch (ExprUtility.Subtract((num), (2)))
										{
										case 0:
										case 1:
											goto IL_0695;
										case 2:
											goto IL_0a98;
										case 3:
										case 4:
										case 5:
										case 6:
										case 7:
											goto IL_0b2d;
										case 8:
											goto IL_10ac;
										}
										num2 = 1;
										continue;
									case 4:
										{
											reference4 = ref reference5;
											obj8 = ((ProgressService)(progressService5)).Scope((ProgressSegment)(SceneSwitchProgress.ShowLoading));
											goto IL_0684;
										}
										IL_0a98:
										num2 = 1;
										goto IL_0916;
										IL_0695:
										try
										{
											num2 = 5;
											while (true)
											{
												switch (num2)
												{
												case 3:
													Log.LogInfo((string)("[Scene] 场景切换事件，退出上一个系统，场景 ID：{0}，场景类型：{1}，系统类型：{2}"), (sceneSwitchEvent._sceneContext.SceneID), (ESceneType)((int)sceneSwitchEvent._sceneContext.SceneType), (ESystemDomainType)((int)sceneSwitchEvent._domainContext.NextDomainType));
													eTTask2 = ((ETTask)(((ISystemDomainSwitchPipeline)(sceneSwitchEvent._domainPipeline)).BeginExitPrevDomain((Func<ETTask>)((Func<ETTask>)(() => ((EventWithRes<Evt_SwitchScene>)(<>8__1.<>4__this)).ShowLoading((Scene)(<>8__1.clientScene), (<>8__1.evt), (<>8__1.loadingOptions))))))).GetAwaiter();
													if (!((ETTask)(eTTask2)).IsCompleted)
													{
														num2 = 7;
														continue;
													}
													goto IL_07c5;
												default:
													num2 = ((num != 2) ? 2 : 8);
													continue;
												case 1:
													num = (<>1__state = 3);
													<>u__1 = eTTask;
													((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(SceneSwitchEvent.<Dispatch>d__6*)((UIntPtr)Unsafe.AsPointer(ref this)));
													return;
												case 2:
													num2 = ((num != 3) ? 3 : 0);
													continue;
												case 8:
													eTTask2 = (ETTask)<>u__1;
													<>u__1 = null;
													num = (<>1__state = -1);
													goto IL_07c5;
												case 7:
													num = (<>1__state = 2);
													<>u__1 = eTTask2;
													((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SceneSwitchEvent.<Dispatch>d__6*)((UIntPtr)Unsafe.AsPointer(ref this)));
													return;
												case 6:
													((ETTask)(eTTask2)).GetResult();
													eTTask = ((ETTask<bool>)(((ISystemDomainSwitchPipeline)(sceneSwitchEvent._domainPipeline)).ExitPrevDomain())).GetAwaiter();
													if (!((ETTask<bool>)(eTTask)).IsCompleted)
													{
														num2 = 1;
														continue;
													}
													goto IL_07b9;
												case 0:
													eTTask = (ETTask<bool>)<>u__1;
													<>u__1 = null;
													num = (<>1__state = -1);
													goto IL_07b9;
												case 4:
													{
														flag = ((ETTask<bool>)(eTTask)).GetResult();
														break;
													}
													IL_07b9:
													num2 = 4;
													continue;
													IL_07c5:
													num2 = 6;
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
												case 0:
													<>7__wrap1.Dispose();
													break;
												case 2:
													if (<>7__wrap1 != null)
													{
														num2 = 0;
														continue;
													}
													break;
												default:
													if (num < 0)
													{
														num2 = 2;
														continue;
													}
													break;
												}
												break;
											}
										}
										num2 = 3;
										goto IL_0916;
										IL_10ac:
										try
										{
											num2 = 3;
											while (true)
											{
												switch (num2)
												{
												case 1:
													eTTask2 = (ETTask)<>u__1;
													<>u__1 = null;
													num = (<>1__state = -1);
													goto IL_10ff;
												case 0:
													((ISystemDomainSwitchPipeline)(sceneSwitchEvent._domainPipeline)).SwitchDomainType();
													Log.LogInfo((string)("[Scene] 场景切换事件，进入下一个系统，场景 ID：{0}，场景类型：{1}，系统类型：{2}"), (sceneSwitchEvent._sceneContext.SceneID), (ESceneType)((int)sceneSwitchEvent._sceneContext.SceneType), (ESystemDomainType)((int)sceneSwitchEvent._domainContext.NextDomainType));
													eTTask2 = ((ETTask)(((ISystemDomainSwitchPipeline)(sceneSwitchEvent._domainPipeline)).EnterNextDomain((Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<>c__DisplayClass6_0.<<Dispatch>b__1>d))] () =>
													{
														<>c__DisplayClass6_0.<<Dispatch>b__1>d obj17 = default;
														obj17.<>t__builder = ETAsyncTaskMethodBuilder.Create();
														obj17.<>4__this = <>8__1;
														obj17.<>1__state = -1;
														((ETAsyncTaskMethodBuilder*)((nint)(&obj17.<>t__builder)))->Start(ref *(SceneSwitchEvent.<>c__DisplayClass6_0.<<Dispatch>b__1>d*)((UIntPtr)(&obj17)));
														return ((ETAsyncTaskMethodBuilder*)((nint)(&obj17.<>t__builder)))->Task;
													}))))).GetAwaiter();
													if (!((ETTask)(eTTask2)).IsCompleted)
													{
														num2 = 2;
														continue;
													}
													goto IL_10ff;
												case 2:
													num = (<>1__state = 10);
													<>u__1 = eTTask2;
													((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SceneSwitchEvent.<Dispatch>d__6*)((UIntPtr)Unsafe.AsPointer(ref this)));
													return;
												default:
													num2 = ((num != 10) ? 0 : 1);
													continue;
												case 4:
													{
														((ETTask)(eTTask2)).GetResult();
														break;
													}
													IL_10ff:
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
													if (num < ExprUtility.Multiply((-1691519837), (0)))
													{
														num2 = 1;
														continue;
													}
													break;
												case 0:
													<>7__wrap1.Dispose();
													break;
												case 1:
													if (<>7__wrap1 != null)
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
										IL_0916:
										while (true)
										{
											ref <Dispatch>d__6 reference7;
											object obj10;
											switch (num2)
											{
											case 4:
												break;
											case 0:
												reference7 = ref reference8;
												obj10 = null;
												goto IL_0b1c;
											case 6:
												Log.LogInfo((string)("[Scene] 场景切换事件，加载并进入场景，场景 ID：{0}，场景类型：{1}，系统类型：{2}"), (sceneSwitchEvent._sceneContext.SceneID), (ESceneType)((int)sceneSwitchEvent._sceneContext.SceneType), (ESystemDomainType)((int)sceneSwitchEvent._domainContext.NextDomainType));
												eTTask2 = ((ETTask)(((ISceneLoadPipeline)(SceneLoadPipeline.Instance)).LoadAndEnterScene((Scene)(<>8__1.clientScene), (SceneSwitchContext)(sceneSwitchEvent._sceneContext)))).GetAwaiter();
												if (!((ETTask)(eTTask2)).IsCompleted)
												{
													num2 = 5;
													continue;
												}
												goto IL_09a0;
											case 7:
												goto IL_0a1b;
											default:
												goto IL_0a35;
											case 1:
												eTTask2 = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_09a0;
											case 2:
												reference7 = ref reference8;
												obj10 = ((ProgressService)(progressService6)).Scope((ProgressSegment)(SceneSwitchProgress.Domain));
												goto IL_0b1c;
											case 8:
												goto IL_0aa4;
											case 5:
												{
													num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
													<>u__1 = eTTask2;
													((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SceneSwitchEvent.<Dispatch>d__6*)((UIntPtr)Unsafe.AsPointer(ref this)));
													return;
												}
												IL_0b1c:
												obj11 = obj10;
												reference9 = ref reference7;
												num2 = 7;
												continue;
												IL_09a0:
												num2 = 8;
												continue;
											}
											break;
											IL_0aa4:
											((ETTask)(eTTask2)).GetResult();
											ProgressService progressService7 = Singleton<ProgressService>.Instance;
											if (progressService7 == null)
											{
												progressService6 = progressService7;
												reference8 = ref this;
												num2 = 0;
											}
											else
											{
												progressService6 = progressService7;
												reference8 = ref this;
												num2 = 2;
											}
											continue;
											IL_0a35:
											<>7__wrap1 = null;
											num2 = (flag ? 6 : 4);
										}
										Log.LogError((string)("[Scene] 场景切换事件失败，重新进入时系统准备失败，场景 ID：{0}，场景类型：{1}，系统类型：{2}"), (sceneSwitchEvent._sceneContext.SceneID), (ESceneType)((int)sceneSwitchEvent._sceneContext.SceneType), (ESystemDomainType)((int)sceneSwitchEvent._domainContext.NextDomainType));
										<>7__wrap4 = (byte)(1) != 0;
										num2 = 0;
										break;
										IL_0a1b:
										reference9.<>7__wrap1 = (IDisposable)obj11;
										goto IL_0b2d;
										IL_0b2d:
										try
										{
											num2 = 13;
											while (true)
											{
												switch (num2)
												{
												case 16:
													eTTask2 = (ETTask)<>u__1;
													<>u__1 = null;
													num = (<>1__state = -1);
													goto IL_0d2b;
												case 15:
													eTTask2 = (ETTask)<>u__1;
													<>u__1 = null;
													num = (<>1__state = -1);
													goto IL_0d37;
												default:
													num2 = (num - 5) switch
													{
														1 => 2, 
														0 => 15, 
														4 => 12, 
														3 => 16, 
														2 => 6, 
														_ => 4, 
													};
													continue;
												case 12:
													eTTask2 = (ETTask)<>u__1;
													<>u__1 = null;
													num = (<>1__state = -1);
													goto IL_0cef;
												case 8:
													num = (<>1__state = 8);
													<>u__1 = eTTask2;
													((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SceneSwitchEvent.<Dispatch>d__6*)((UIntPtr)Unsafe.AsPointer(ref this)));
													return;
												case 14:
													num = (<>1__state = 7);
													<>u__1 = eTTask2;
													((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SceneSwitchEvent.<Dispatch>d__6*)((UIntPtr)Unsafe.AsPointer(ref this)));
													return;
												case 9:
													((ETTask)(eTTask2)).GetResult();
													eTTask2 = ((ETTask)(((ISystemDomainSwitchPipeline)(sceneSwitchEvent._domainPipeline)).PreloadNextDomainResources())).GetAwaiter();
													if (!((ETTask)(eTTask2)).IsCompleted)
													{
														num2 = 1;
														continue;
													}
													goto IL_0cef;
												case 0:
													num = (<>1__state = 5);
													<>u__1 = eTTask2;
													((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SceneSwitchEvent.<Dispatch>d__6*)((UIntPtr)Unsafe.AsPointer(ref this)));
													return;
												case 6:
													eTTask2 = (ETTask)<>u__1;
													<>u__1 = null;
													num = (<>1__state = -1);
													goto IL_0f4e;
												case 4:
													Log.LogInfo((string)("[Scene] 场景切换事件，加载系统资源，场景 ID：{0}，场景类型：{1}，系统类型：{2}"), (sceneSwitchEvent._sceneContext.SceneID), (ESceneType)((int)sceneSwitchEvent._sceneContext.SceneType), (ESystemDomainType)((int)sceneSwitchEvent._domainContext.NextDomainType));
													eTTask2 = ((ETTask)(((EventWithRes<Evt_SwitchScene>)(sceneSwitchEvent)).LoadDependentResources((Scene)(<>8__1.clientScene), (<>8__1.evt)))).GetAwaiter();
													if (!((ETTask)(eTTask2)).IsCompleted)
													{
														num2 = 0;
														continue;
													}
													goto IL_0d37;
												case 10:
													((ETTask)(eTTask2)).GetResult();
													eTTask2 = ((ETTask)(((EventWithRes<Evt_SwitchScene>)(sceneSwitchEvent)).LoadDependentResources3((Scene)(<>8__1.clientScene), (<>8__1.evt)))).GetAwaiter();
													if (!((ETTask)(eTTask2)).IsCompleted)
													{
														num2 = 14;
														continue;
													}
													goto IL_0f4e;
												case 2:
													eTTask2 = (ETTask)<>u__1;
													<>u__1 = null;
													num = (<>1__state = -1);
													goto IL_0d07;
												case 5:
													((ETTask)(eTTask2)).GetResult();
													eTTask2 = ((ETTask)(((EventWithRes<Evt_SwitchScene>)(sceneSwitchEvent)).LoadDependentResources4((Scene)(<>8__1.clientScene), (<>8__1.evt)))).GetAwaiter();
													if (!((ETTask)(eTTask2)).IsCompleted)
													{
														num2 = 8;
														continue;
													}
													goto IL_0d2b;
												case 1:
													num = (<>1__state = 9);
													<>u__1 = eTTask2;
													((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SceneSwitchEvent.<Dispatch>d__6*)((UIntPtr)Unsafe.AsPointer(ref this)));
													return;
												case 3:
													num = (<>1__state = 6);
													<>u__1 = eTTask2;
													((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SceneSwitchEvent.<Dispatch>d__6*)((UIntPtr)Unsafe.AsPointer(ref this)));
													return;
												case 7:
													((ETTask)(eTTask2)).GetResult();
													eTTask2 = ((ETTask)(((EventWithRes<Evt_SwitchScene>)(sceneSwitchEvent)).LoadDependentResources2((Scene)(<>8__1.clientScene), (<>8__1.evt)))).GetAwaiter();
													if (!((ETTask)(eTTask2)).IsCompleted)
													{
														num2 = 3;
														continue;
													}
													goto IL_0d07;
												case 11:
													{
														((ETTask)(eTTask2)).GetResult();
														break;
													}
													IL_0d07:
													num2 = 10;
													continue;
													IL_0d37:
													num2 = 7;
													continue;
													IL_0f4e:
													num2 = 5;
													continue;
													IL_0d2b:
													num2 = 9;
													continue;
													IL_0cef:
													num2 = 11;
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
												case 0:
													if (<>7__wrap1 != null)
													{
														num2 = 1;
														continue;
													}
													break;
												case 1:
													<>7__wrap1.Dispose();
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
										num2 = 0;
										while (true)
										{
											ref <Dispatch>d__6 reference10;
											object obj12;
											switch (num2)
											{
											default:
											{
												<>7__wrap1 = null;
												ProgressService progressService9 = Singleton<ProgressService>.Instance;
												if (progressService9 == null)
												{
													progressService8 = progressService9;
													reference11 = ref this;
													num2 = 3;
												}
												else
												{
													progressService8 = progressService9;
													reference11 = ref this;
													num2 = 2;
												}
												continue;
											}
											case 3:
												reference10 = ref reference11;
												obj12 = null;
												goto IL_109b;
											case 1:
												break;
											case 2:
												{
													reference10 = ref reference11;
													obj12 = ((ProgressService)(progressService8)).Scope((ProgressSegment)(SceneSwitchProgress.Finish));
													goto IL_109b;
												}
												IL_109b:
												obj13 = obj12;
												reference12 = ref reference10;
												num2 = 1;
												continue;
											}
											break;
										}
										reference12.<>7__wrap1 = (IDisposable)obj13;
										goto IL_10ac;
										IL_0684:
										obj9 = obj8;
										reference6 = ref reference4;
										num2 = 0;
										continue;
									}
									break;
								}
								switch (num2)
								{
								default:
									<>7__wrap1 = null;
									break;
								case 0:
									<>7__wrap3 = 1;
									break;
								}
							}
							catch (object obj14)
							{
								obj15 = 0 switch
								{
									_ => <>7__wrap2 = obj14, 
								};
							}
							num2 = 5;
							break;
						case 11:
							{
								num2 = 12;
								break;
							}
							IL_0393:
							while (true)
							{
								switch (num2)
								{
								case 2:
									eTTask = ((ETTask<bool>)(((ISystemDomainSwitchPipeline)(sceneSwitchEvent._domainPipeline)).Prepare())).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0537;
								case 1:
									<>8__1.loadingOptions = ((EventWithRes<Evt_SwitchScene>)(sceneSwitchEvent)).GetLoadingOptions((Scene)(<>8__1.clientScene), (<>8__1.evt));
									<>8__1.loadingHandled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									<>7__wrap2 = null;
									<>7__wrap3 = 0;
									break;
								case 6:
									num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 5 : 1);
									continue;
								case 3:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(SceneSwitchEvent.<Dispatch>d__6*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								default:
									<>7__wrap1 = null;
									num2 = (flag3 ? 2 : 7);
									continue;
								case 5:
									Log.LogError((string)("[Scene] 场景切换事件失败，系统准备失败，场景 ID：{0}，场景类型：{1}，系统类型：{2}"), (sceneSwitchEvent._sceneContext.SceneID), (ESceneType)((int)sceneSwitchEvent._sceneContext.SceneType), (ESystemDomainType)((int)sceneSwitchEvent._domainContext.NextDomainType));
									flag2 = (byte)(0) != 0;
									goto end_IL_0393;
								case 7:
									Log.LogError((string)("[Scene] 场景切换事件失败，场景加载准备准备失败，场景 ID：{0}，场景类型：{1}"), (sceneSwitchEvent._sceneContext.SceneID), (ESceneType)((int)sceneSwitchEvent._sceneContext.SceneType));
									flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									goto end_IL_0393;
								case 0:
									{
										eTTask = (ETTask<bool>)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0537;
									}
									IL_0537:
									num2 = 6;
									continue;
								}
								goto case 2;
								continue;
								end_IL_0393:
								break;
							}
							goto end_IL_013b;
						}
						IInteractionBlockScope interactionBlockScope2 = default;
						ProgressService progressService11 = default;
						Exception source = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
							{
								int num3 = <>7__wrap3;
								num2 = ((num3 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 1);
								continue;
							}
							case 10:
							{
								((ETTask)(eTTask2)).GetResult();
								IInteractionBlockScope interactionBlockScope = <>8__1.block;
								if (interactionBlockScope == null)
								{
									interactionBlockScope2 = interactionBlockScope;
									num2 = 7;
								}
								else
								{
									interactionBlockScope2 = interactionBlockScope;
									num2 = 3;
								}
								continue;
							}
							case 2:
								eTTask2 = ((ETTask)(((EventWithRes<Evt_SwitchScene>)(sceneSwitchEvent)).HideLoading((Scene)(<>8__1.clientScene), (<>8__1.evt), (<>8__1.loadingOptions)))).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_1401;
							case 11:
							{
								ProgressService progressService12 = Singleton<ProgressService>.Instance;
								if (progressService12 == null)
								{
									progressService11 = progressService12;
									num2 = 4;
								}
								else
								{
									progressService11 = progressService12;
									num2 = 8;
								}
								continue;
							}
							case 1:
								flag2 = <>7__wrap4;
								goto end_IL_013b;
							case 4:
								num2 = 2;
								continue;
							case 14:
								throw obj15;
							case 8:
								((ProgressService)(progressService11)).Abort((ProgressSession)(<>8__1.session));
								goto case 4;
							case 12:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_1401;
							case 6:
								num = (<>1__state = ExprUtility.Multiply((-1698596379), (-1555418321)));
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SceneSwitchEvent.<Dispatch>d__6*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							case 7:
								num2 = 13;
								continue;
							case 16:
							{
								Exception obj16 = obj15 as Exception;
								if (obj16 == null)
								{
									source = obj16;
									num2 = 14;
								}
								else
								{
									source = obj16;
									num2 = 15;
								}
								continue;
							}
							case 3:
								interactionBlockScope2.Dispose();
								goto case 7;
							case 13:
								obj15 = <>7__wrap2;
								if (obj15 != null)
								{
									num2 = 16;
									continue;
								}
								goto IL_1455;
							default:
								if (!<>8__1.loadingHandled)
								{
									num2 = 11;
									continue;
								}
								goto case 7;
							case 15:
								ExceptionDispatchInfo.Capture(source).Throw();
								goto IL_1455;
							case 9:
								{
									<>7__wrap2 = null;
									break;
								}
								IL_1401:
								num2 = 10;
								continue;
								IL_1455:
								num2 = 0;
								continue;
							}
							break;
						}
						goto IL_1650;
						end_IL_013b:;
					}
					finally
					{
						num2 = 0;
						ProgressService progressService14 = default;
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
							case 3:
								((ProgressService)(progressService14)).Abort((ProgressSession)(<>8__1.session));
								break;
							case 1:
							{
								ProgressService progressService13 = Singleton<ProgressService>.Instance;
								if (progressService13 == null)
								{
									progressService14 = progressService13;
									num2 = 2;
								}
								else
								{
									progressService14 = progressService13;
									num2 = 3;
								}
								continue;
							}
							case 2:
								break;
							}
							break;
						}
					}
					goto end_IL_002b;
					IL_1650:
					flag2 = 0 switch
					{
						_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					};
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag2 ? ((byte)1) : ((byte)0))) != 0);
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Handle>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneSwitchEvent <>4__this;

			public Scene clientScene;

			public Evt_SwitchScene a;

			private IInteractionBlockScope <block>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneSwitchEvent sceneSwitchEvent = <>4__this;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_0043;
							}
							break;
						case 1:
							<block>5__2 = ((EventWithRes<Evt_SwitchScene>)(sceneSwitchEvent)).BeginInteractionBlock();
							break;
						}
						break;
						IL_0043:
						num2 = 1;
					}
					try
					{
						bool flag;
						if (num != 0)
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									goto end_IL_008b;
								}
								if (num != (1))
								{
									num2 = 1;
									continue;
								}
								goto IL_0567;
								continue;
								end_IL_008b:
								break;
							}
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						try
						{
							num2 = ((num == 0) ? 2 : 4);
							ETTask<bool> eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 2:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0334;
								case 5:
									Log.LogError((string)("[[Scene] 场景切换事件失败，无法创建场景间系统切换管线，场景 ID：{0}，场景类型：{1}，系统类型：{2}"), (sceneSwitchEvent._sceneContext.SceneID), (ESceneType)((int)sceneSwitchEvent._sceneContext.SceneType), (ESystemDomainType)((int)sceneSwitchEvent._domainContext.NextDomainType));
									goto end_IL_00de;
								case 8:
									eTTask = ((ETTask<bool>)(((SceneSwitchEvent)(sceneSwitchEvent)).Dispatch((Scene)(clientScene), (a), (IInteractionBlockScope)(<block>5__2)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 7;
										continue;
									}
									goto IL_0334;
								case 7:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(SceneSwitchEvent.<Handle>d__5*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								case 6:
									Log.LogError((string)("[Scene] 场景切换事件失败，指定系统不属于指定场景，场景 ID：{0}，场景类型：{1}，系统类型：{2}"), (sceneSwitchEvent._sceneContext.SceneID), (ESceneType)((int)sceneSwitchEvent._sceneContext.SceneType), (ESystemDomainType)((int)sceneSwitchEvent._domainContext.NextDomainType));
									goto end_IL_00de;
								case 11:
									Log.LogError((string)("[Scene] 场景切换失败，无法构建场景切换上下文，场景 ID：{0}"), (a.Options.SceneID));
									goto end_IL_00de;
								case 1:
									num2 = (SystemDomainUtil.IsDomainBelongToScene((ESystemDomainType)((int)sceneSwitchEvent._domainContext.NextDomainType), (ESceneType)((int)sceneSwitchEvent._sceneContext.SceneType)) ? 10 : 6);
									continue;
								case 0:
									Log.LogError((string)("[Scene] 场景切换事件失败，无法构建系统切换上下文，场景 ID：{0}，场景类型：{1}"), (sceneSwitchEvent._sceneContext.SceneID), (ESceneType)((int)sceneSwitchEvent._sceneContext.SceneType));
									goto end_IL_00de;
								case 3:
									sceneSwitchEvent._domainContext = SystemDomainUtil.BuildDependentDomainContext((Scene)(clientScene), (SceneSwitchContext)(sceneSwitchEvent._sceneContext), (a.Options.DomainOptions));
									num2 = ((sceneSwitchEvent._domainContext != null) ? 1 : 0);
									continue;
								case 10:
									sceneSwitchEvent._domainPipeline = SystemDomainUtil.CreateDependentPipeline((Scene)(clientScene), (SceneSwitchContext)(sceneSwitchEvent._sceneContext), (SystemDomainSwitchContext)(sceneSwitchEvent._domainContext));
									num2 = ((sceneSwitchEvent._domainPipeline == null) ? 5 : 8);
									continue;
								default:
									((EventWithRes<Evt_SwitchScene>)(sceneSwitchEvent)).Init((Scene)(clientScene), ref *(Evt_SwitchScene*)((UIntPtr)Unsafe.AsPointer(ref a)));
									sceneSwitchEvent._sceneContext = SystemDomainUtil.BuildSceneContext((Scene)(clientScene), (a.Options));
									num2 = ((sceneSwitchEvent._sceneContext != null) ? 3 : 11);
									continue;
								case 9:
									{
										flag = ((ETTask<bool>)(eTTask)).GetResult();
										break;
									}
									IL_0334:
									num2 = 9;
									continue;
								}
								break;
							}
							goto IL_0512;
							end_IL_00de:;
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception ex2 = ex;
								Log.LogError((string)("[Scene] 场景切换事件失败，捕获异常 {0}，场景 ID：{1}"), (Exception)(ex2), (a.Options.SceneID));
								flag = (byte)(1) != 0;
								break;
							}
							}
							goto IL_0512;
						}
						finally
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 1:
									if (sceneSwitchEvent._domainContext != null)
									{
										num2 = 0;
										continue;
									}
									break;
								case 0:
									((SystemDomainComponent)(((Entity)(clientScene)).SystemDomainComp())).DiscardCrossStaging((ESystemDomainType)((int)sceneSwitchEvent._domainContext.NextDomainType));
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
						goto end_IL_0082;
						IL_0512:
						if (flag)
						{
							num2 = 0;
							goto IL_04c4;
						}
						goto end_IL_0082;
						IL_0567:
						num2 = 1;
						goto IL_04c4;
						IL_04c4:
						ETTask eTTask2 = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0573;
							default:
								eTTask2 = ((ETTask)(((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(clientScene), (new Evt_SwitchSystemDomainFailed
								{
									DomainContext = sceneSwitchEvent._domainContext
								})))).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0573;
							case 3:
								((ETTask)(eTTask2)).GetResult();
								break;
							case 2:
								{
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SceneSwitchEvent.<Handle>d__5*)((UIntPtr)Unsafe.AsPointer(ref this)));
									return;
								}
								IL_0573:
								num2 = 3;
								continue;
							}
							break;
						}
						end_IL_0082:;
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 2:
								if (<block>5__2 != null)
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								<block>5__2.Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 2;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<block>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<block>5__2 = null;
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
		private struct <Run>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneSwitchEvent.<Run>d__9*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dd;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00dd;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00dd:
							num2 = 1;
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private SceneSwitchContext _sceneContext;

		private SystemDomainSwitchContext _domainContext;

		private ISystemDomainSwitchPipeline _domainPipeline;

		protected override bool IsEventLoaderPinned => (byte)(1) != 0;

		[AsyncStateMachine(typeof(<Handle>d__5))]
		public unsafe override ETTask Handle(Scene clientScene, Evt_SwitchScene a)
		{
			<Handle>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.clientScene = clientScene;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneSwitchEvent.<Handle>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Dispatch>d__6))]
		private unsafe ETTask<bool> Dispatch(Scene clientScene, Evt_SwitchScene evt, IInteractionBlockScope block)
		{
			<Dispatch>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.clientScene = clientScene;
			obj.evt = evt;
			obj.block = block;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneSwitchEvent.<Dispatch>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void GetDependentRes(Scene clientScene, Evt_SwitchScene evt, List<string> lstRes)
		{
			((ISystemDomainSwitchPipeline)(_domainPipeline)).GatherNextDomainResources((List<string>)(lstRes));
		}

		protected override LoadingOptions GetLoadingOptions(Scene clientScene, Evt_SwitchScene evt)
		{
			return ((ISystemDomainSwitchPipeline)(_domainPipeline)).GetLoadingOptions();
		}

		[AsyncStateMachine(typeof(<Run>d__9))]
		protected unsafe override ETTask Run(Scene clientScene, Evt_SwitchScene evt)
		{
			<Run>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneSwitchEvent.<Run>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
