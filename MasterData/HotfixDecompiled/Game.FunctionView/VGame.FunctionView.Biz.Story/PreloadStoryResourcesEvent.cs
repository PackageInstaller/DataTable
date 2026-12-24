namespace VGame.FunctionView.Biz.Story
{
	[Event(SceneType.Client)]
	public class PreloadStoryResourcesEvent : EventWithRes<Evt_PreloadStoryResources>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<PlayStoryData, int> <>9__7_0;

			internal int <LoadDependentResources2>b__7_0(PlayStoryData story)
			{
				return story.StoryID;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HandleInternal>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PreloadStoryResourcesEvent <>4__this;

			public Scene scene;

			public Evt_PreloadStoryResources a;

			private HashSet<int> <crossStageIds>5__2;

			private Stopwatch <preloadTimer>5__3;

			private long <ownerId>5__4;

			private LoadingOptions <loadingOptions>5__5;

			private object <>u__1;

			private object <>7__wrap5;

			private int <>7__wrap6;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PreloadStoryResourcesEvent preloadStoryResourcesEvent = <>4__this;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<crossStageIds>5__2 = null;
							<preloadTimer>5__3 = null;
							break;
						default:
							if ((uint)num > (uint)8)
							{
								goto IL_0043;
							}
							break;
						}
						break;
						IL_0043:
						num2 = 1;
					}
					HashSet<int>.Enumerator enumerator3;
					try
					{
						ETTask eTTask2 = default;
						object obj2 = default;
						ETTask<bool> eTTask = default;
						PlayStoryData current = default;
						Exception source = default;
						switch (num)
						{
						default:
							num2 = 4;
							goto IL_007c;
						case 0:
							num2 = 1;
							goto IL_007c;
						case 2:
							num2 = 1;
							goto IL_03ff;
						case 1:
							num2 = 4;
							goto IL_03ff;
						case 3:
						case 4:
						case 5:
							try
							{
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 9:
										num = (<>1__state = 5);
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
										return;
									case 10:
										((ETTask)(eTTask2)).GetResult();
										eTTask2 = ((ETTask)(((EventWithRes<Evt_PreloadStoryResources>)(preloadStoryResourcesEvent)).LoadDependentResources4((Scene)(this.scene), (a)))).GetAwaiter();
										if (!((ETTask)(eTTask2)).IsCompleted)
										{
											num2 = 9;
											continue;
										}
										goto IL_0691;
									case 6:
										num = (<>1__state = 3);
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
										return;
									default:
										num2 = (num - 3) switch
										{
											1 => 2, 
											2 => 0, 
											0 => 4, 
											_ => 7, 
										};
										continue;
									case 0:
										eTTask2 = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0691;
									case 2:
										eTTask2 = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_067f;
									case 3:
										((ETTask)(eTTask2)).GetResult();
										eTTask2 = ((ETTask)(((EventWithRes<Evt_PreloadStoryResources>)(preloadStoryResourcesEvent)).LoadDependentResources3((Scene)(this.scene), (a)))).GetAwaiter();
										if (!((ETTask)(eTTask2)).IsCompleted)
										{
											num2 = 8;
											continue;
										}
										goto IL_067f;
									case 7:
										eTTask2 = ((ETTask)(((EventWithRes<Evt_PreloadStoryResources>)(preloadStoryResourcesEvent)).LoadDependentResources2((Scene)(this.scene), (a)))).GetAwaiter();
										if (!((ETTask)(eTTask2)).IsCompleted)
										{
											num2 = 6;
											continue;
										}
										goto IL_08af;
									case 8:
										num = (<>1__state = 4);
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
										return;
									case 4:
										eTTask2 = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_08af;
									case 5:
										{
											((ETTask)(eTTask2)).GetResult();
											break;
										}
										IL_08af:
										num2 = 3;
										continue;
										IL_0691:
										num2 = 5;
										continue;
										IL_067f:
										num2 = 10;
										continue;
									}
									break;
								}
							}
							catch (object obj)
							{
								obj2 = 0 switch
								{
									_ => <>7__wrap5 = obj, 
								};
							}
							num2 = 3;
							goto IL_0911;
						case 6:
							num2 = 1;
							goto IL_0911;
						case 7:
							num2 = 4;
							goto IL_0c72;
						case 8:
							{
								num2 = 6;
								goto IL_0c72;
							}
							IL_007c:
							while (true)
							{
								switch (num2)
								{
								case 2:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 0:
									if (!((ETTask<bool>)(eTTask)).GetResult())
									{
										goto end_IL_007c;
									}
									num2 = 3;
									continue;
								default:
									((EventWithRes<Evt_PreloadStoryResources>)(preloadStoryResourcesEvent)).Init((Scene)(this.scene), ref a);
									eTTask = ((ETTask<bool>)(((PreloadStoryResourcesEvent)(preloadStoryResourcesEvent)).ValidateStory((Scene)(this.scene), (a)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_00a2;
								case 1:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00a2;
								case 3:
									{
										List<(LogicStartArgs, List<PlayStoryData>, List<VGame.Model.StoryCharacterData>)>.Enumerator enumerator = preloadStoryResourcesEvent.PreloadEntryList.GetEnumerator();
										try
										{
											while (true)
											{
												switch (0)
												{
												default:
												{
													if (!enumerator.MoveNext())
													{
														break;
													}
													switch (0)
													{
													}
													List<PlayStoryData>.Enumerator enumerator2 = enumerator.Current.Item2.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0268:
															num2 = 6;
															while (true)
															{
																switch (num2)
																{
																case 2:
																	Log.LogInfo((string)("[Story][CrossStagePreload][Start] story={0}"), (current.StoryID));
																	break;
																case 0:
																	<preloadTimer>5__3 = Stopwatch.StartNew();
																	goto IL_02c7;
																case 6:
																	if (!enumerator2.MoveNext())
																	{
																		goto end_IL_0200;
																	}
																	num2 = 4;
																	continue;
																case 7:
																	<crossStageIds>5__2 = new HashSet<int>();
																	goto IL_024d;
																case 1:
																	if (<preloadTimer>5__3 == null)
																	{
																		num2 = 0;
																		continue;
																	}
																	goto IL_02c7;
																case 5:
																	if (<crossStageIds>5__2 == null)
																	{
																		num2 = 7;
																		continue;
																	}
																	goto IL_024d;
																case 3:
																	if (((HashSet<int>)(<crossStageIds>5__2)).Add((current.StoryID)))
																	{
																		num2 = 1;
																		continue;
																	}
																	break;
																default:
																	{
																		current = enumerator2.Current;
																		if (((StoryComponent)(preloadStoryResourcesEvent.storyComp)).IsCrossStagePreloadRegistered((current.StoryID)))
																		{
																			num2 = 5;
																			continue;
																		}
																		break;
																	}
																	IL_02c7:
																	num2 = 2;
																	continue;
																	IL_024d:
																	num2 = 3;
																	continue;
																}
																goto IL_0268;
																continue;
																end_IL_0200:
																break;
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
																((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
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
													continue;
												}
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
													((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
										num2 = 0;
										break;
									}
									IL_00a2:
									num2 = 0;
									continue;
								}
								goto IL_03ff;
								continue;
								end_IL_007c:
								break;
							}
							break;
							IL_03ff:
							while (true)
							{
								switch (num2)
								{
								case 6:
								{
									((ETTask)(eTTask2)).GetResult();
									Scene scene2 = this.scene;
									Evt_PreloadStoryResources evt_PreloadStoryResources2 = a;
									TraceRt.ViewEnter((441964983));
									ETTask eTTask4 = ((EventWithRes<Evt_PreloadStoryResources>)(preloadStoryResourcesEvent)).LoadDependentResources((Scene)(scene2), (evt_PreloadStoryResources2));
									TraceRt.ViewExit();
									eTTask2 = ((ETTask)(eTTask4)).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0627;
								}
								case 3:
									num = (<>1__state = 2);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 1:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0627;
								case 5:
									break;
								case 2:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
									return;
								default:
								{
									<ownerId>5__4 = ((Entity)(preloadStoryResourcesEvent.storyComp)).InstanceId;
									<loadingOptions>5__5 = ((EventWithRes<Evt_PreloadStoryResources>)(preloadStoryResourcesEvent)).GetLoadingOptions((Scene)(this.scene), (a));
									Scene scene = this.scene;
									Evt_PreloadStoryResources evt_PreloadStoryResources = a;
									LoadingOptions loadingOptions = <loadingOptions>5__5;
									TraceRt.ViewEnter((125975194));
									ETTask eTTask3 = ((EventWithRes<Evt_PreloadStoryResources>)(preloadStoryResourcesEvent)).ShowLoading((Scene)(scene), (evt_PreloadStoryResources), (loadingOptions));
									TraceRt.ViewExit();
									eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_056a;
								}
								case 4:
									{
										eTTask2 = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_056a;
									}
									IL_0627:
									num2 = 5;
									continue;
									IL_056a:
									num2 = 6;
									continue;
								}
								break;
							}
							((ETTask)(eTTask2)).GetResult();
							<>7__wrap5 = null;
							<>7__wrap6 = ExprUtility.Multiply((-1691519837), (0));
							goto case 3;
							IL_0d66:
							num2 = 5;
							goto IL_0c72;
							IL_0c72:
							while (true)
							{
								switch (num2)
								{
								case 5:
								{
									Scene scene4 = this.scene;
									Evt_PreloadStoryResources evt_PreloadStoryResources4 = a;
									LoadingOptions loadingOptions2 = <loadingOptions>5__5;
									TraceRt.ViewEnter((163769922));
									ETTask eTTask6 = ((EventWithRes<Evt_PreloadStoryResources>)(preloadStoryResourcesEvent)).HideLoading((Scene)(scene4), (evt_PreloadStoryResources4), (loadingOptions2));
									TraceRt.ViewExit();
									eTTask2 = ((ETTask)(eTTask6)).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0dab;
								}
								case 4:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0dab;
								default:
									<crossStageIds>5__2 = null;
									break;
								case 6:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0d9f;
								case 0:
									num = (<>1__state = 7);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 3:
								{
									((ETTask)(eTTask2)).GetResult();
									Scene scene3 = this.scene;
									Evt_PreloadStoryResources evt_PreloadStoryResources3 = a;
									TraceRt.ViewEnter((369323976));
									ETTask eTTask5 = ((AAsyncEvent<Evt_PreloadStoryResources>)(preloadStoryResourcesEvent)).Run((Scene)(scene3), (evt_PreloadStoryResources3));
									TraceRt.ViewExit();
									eTTask2 = ((ETTask)(eTTask5)).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_0d9f;
								}
								case 2:
									num = (<>1__state = 8);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 7:
									{
										((ETTask)(eTTask2)).GetResult();
										<loadingOptions>5__5 = default;
										goto end_IL_0c72;
									}
									IL_0dab:
									num2 = 3;
									continue;
									IL_0d9f:
									num2 = 7;
									continue;
								}
								goto IL_0d66;
								continue;
								end_IL_0c72:
								break;
							}
							break;
							IL_0911:
							while (true)
							{
								switch (num2)
								{
								case 1:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_096d;
								case 6:
									break;
								case 2:
									ExceptionDispatchInfo.Capture(source).Throw();
									goto IL_0941;
								case 0:
									((ETTask)(eTTask2)).GetResult();
									obj2 = <>7__wrap5;
									if (obj2 != null)
									{
										num2 = 7;
										continue;
									}
									goto IL_0941;
								case 8:
									throw obj2;
								case 4:
									num = (<>1__state = 6);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 7:
									goto IL_0a08;
								default:
									eTTask2 = ((ETTask)(((StoryResPreloadUtil.ScenePrewarmBatch)(preloadStoryResourcesEvent.scenePrewarm)).JoinAsync())).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_096d;
								case 5:
									goto end_IL_0911;
									IL_096d:
									num2 = 0;
									continue;
									IL_0941:
									num2 = 6;
									continue;
								}
								<>7__wrap5 = null;
								if (<crossStageIds>5__2 != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_0d66;
								IL_0a08:
								Exception obj3 = obj2 as Exception;
								if (obj3 == null)
								{
									source = obj3;
									num2 = 8;
								}
								else
								{
									source = obj3;
									num2 = 2;
								}
								continue;
								end_IL_0911:
								break;
							}
							enumerator3 = <crossStageIds>5__2.GetEnumerator();
							try
							{
								int num3 = default;
								ALoader aLoader = default;
								object obj5 = default;
								while (true)
								{
									IL_0bdf:
									num2 = 6;
									while (true)
									{
										object obj4;
										switch (num2)
										{
										default:
											num3 = ((HashSet<int>.Enumerator*)((nint)(&enumerator3)))->Current;
											if (((Entity)(preloadStoryResourcesEvent.storyComp)).InstanceId == <ownerId>5__4)
											{
												num2 = 3;
												continue;
											}
											obj4 = null;
											goto IL_0c05;
										case 6:
											if (!((HashSet<int>.Enumerator*)((nint)(&enumerator3)))->MoveNext())
											{
												goto end_IL_0a90;
											}
											num2 = 4;
											continue;
										case 2:
											Log.LogInfo((string)("[Story][CrossStagePreload][Completed] story={0} elapsedMs={1} loader={2} lease={3}"), (num3), (((Stopwatch)(<preloadTimer>5__3)).ElapsedMilliseconds), (string)(aLoader.Name), (aLoader.LeaseId));
											break;
										case 0:
											Log.LogWarning((string)("[Story][CrossStagePreload][NotReady] story={0} elapsedMs={1} 请求结束时已无有效资源作用域"), (num3), (((Stopwatch)(<preloadTimer>5__3)).ElapsedMilliseconds));
											break;
										case 1:
											obj4 = ((StoryComponent)(preloadStoryResourcesEvent.storyComp)).GetStory((num3));
											goto IL_0c05;
										case 5:
										{
											VGame.Model.Story story = (VGame.Model.Story)obj5;
											aLoader = ((StoryComponent)(preloadStoryResourcesEvent.storyComp)).GetActiveStoryLoader((Story)(story));
											num2 = ((aLoader == null) ? 0 : 2);
											continue;
										}
										case 3:
											{
												obj4 = ((StoryComponent)(preloadStoryResourcesEvent.storyComp)).GetPrepareStory((num3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
												if (obj4 == null)
												{
													obj5 = obj4;
													num2 = 1;
													continue;
												}
												goto IL_0c05;
											}
											IL_0c05:
											obj5 = obj4;
											num2 = 5;
											continue;
										}
										goto IL_0bdf;
										continue;
										end_IL_0a90:
										break;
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
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											goto IL_0c30;
										}
										break;
									case 1:
										((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0c30:
									num2 = 1;
								}
							}
							num2 = 1;
							goto IL_0c72;
						}
					}
					catch (Exception ex)
					{
						num2 = 1;
						Exception ex2 = default;
						while (true)
						{
							switch (num2)
							{
							default:
								ex2 = ex;
								if (<crossStageIds>5__2 != null)
								{
									goto IL_0ea5;
								}
								break;
							case 0:
								enumerator3 = <crossStageIds>5__2.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0ee0:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (((HashSet<int>.Enumerator*)((nint)(&enumerator3)))->MoveNext())
												{
													num2 = 1;
													continue;
												}
												goto end_IL_0ecf;
											}
											int num4 = ((HashSet<int>.Enumerator*)((nint)(&enumerator3)))->Current;
											Log.LogWarning((string)("[Story][CrossStagePreload][Failed] story={0} elapsedMs={1}"), (num4), (((Stopwatch)(<preloadTimer>5__3)).ElapsedMilliseconds));
											goto IL_0ee0;
											continue;
											end_IL_0ecf:
											break;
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
												goto IL_0f68;
											}
											break;
										case 0:
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0f68:
										num2 = 0;
									}
								}
								break;
							}
							break;
							IL_0ea5:
							num2 = 0;
						}
						switch (0)
						{
						default:
							Log.Error((Exception)(ex2));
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
					<crossStageIds>5__2 = null;
					<preloadTimer>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<crossStageIds>5__2 = null;
				<preloadTimer>5__3 = null;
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
		private struct <LoadDependentResources2>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PreloadStoryResourcesEvent <>4__this;

			private List<(LogicStartArgs LogicArgs, List<PlayStoryData> Stories, List<VGame.Model.StoryCharacterData> CharacterDatas)>.Enumerator <>7__wrap1;

			private VGame.Core.Pool.PooledObject<List<CharacterTeamSlot>> <>7__wrap2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PreloadStoryResourcesEvent preloadStoryResourcesEvent = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						Log.LogInfo((string)("[Story] 剧情预加载阶段2开始（owned loader）"));
						<>7__wrap1 = preloadStoryResourcesEvent.PreloadEntryList.GetEnumerator();
					}
					try
					{
						if (num == 0)
						{
							goto IL_00d0;
						}
						goto IL_0463;
						IL_0463:
						int num2 = 1;
						goto IL_0429;
						IL_0429:
						switch (num2)
						{
						case 1:
							goto IL_0451;
						}
						<>7__wrap2 = default;
						goto IL_0463;
						IL_0451:
						LogicStartArgs item = default;
						List<PlayStoryData> item2 = default;
						List<VGame.Model.StoryCharacterData> item3 = default;
						List<CharacterTeamSlot> list = default;
						if (<>7__wrap1.MoveNext())
						{
							switch (0)
							{
							}
							(LogicStartArgs LogicArgs, List<PlayStoryData> Stories, List<VGame.Model.StoryCharacterData> CharacterDatas) current = <>7__wrap1.Current;
							item = current.LogicArgs;
							item2 = current.Stories;
							item3 = current.CharacterDatas;
							<>7__wrap2 = VGame.Core.Pool.ListPool<CharacterTeamSlot>.Get(out *(List<CharacterTeamSlot>*)((UIntPtr)(&list)));
							goto IL_00d0;
						}
						goto end_IL_0072;
						IL_00d0:
						try
						{
							if (num != 0)
							{
								if (item3 != null)
								{
									switch (0)
									{
									}
									List<VGame.Model.StoryCharacterData>.Enumerator enumerator = item3.GetEnumerator();
									try
									{
										VGame.Model.StoryCharacterData current2 = default;
										while (true)
										{
											IL_014c:
											num2 = 2;
											while (true)
											{
												switch (num2)
												{
												case 2:
													if (!enumerator.MoveNext())
													{
														goto end_IL_0112;
													}
													num2 = 1;
													continue;
												default:
													current2 = enumerator.Current;
													if (current2 != null)
													{
														num2 = 0;
														continue;
													}
													break;
												case 0:
													list.Add(new CharacterTeamSlot(current2.CharacterID, current2));
													break;
												}
												goto IL_014c;
												continue;
												end_IL_0112:
												break;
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
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
								}
								switch (0)
								{
								}
								((StoryComponent)(preloadStoryResourcesEvent.storyComp)).PreloadCharacterSlots = (List<CharacterTeamSlot>)(list);
							}
							try
							{
								num2 = ((num == 0) ? 5 : 2);
								ETTask eTTask = default;
								Func<PlayStoryData, int> func = default;
								LogicStartArgs logicStartArgs = default;
								List<PlayStoryData> list2 = default;
								StoryComponent storyComponent = default;
								while (true)
								{
									StoryComponent storyComponent2;
									List<PlayStoryData> list3;
									LogicStartArgs logicStartArgs2;
									Func<PlayStoryData, int> func2;
									switch (num2)
									{
									case 5:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0264;
									default:
										storyComponent2 = preloadStoryResourcesEvent.storyComp;
										list3 = item2;
										logicStartArgs2 = item;
										func2 = <>c.<>9__7_0;
										if (func2 == null)
										{
											func = func2;
											logicStartArgs = logicStartArgs2;
											list2 = list3;
											storyComponent = storyComponent2;
											num2 = 3;
											continue;
										}
										goto IL_034a;
									case 3:
										storyComponent2 = storyComponent;
										list3 = list2;
										logicStartArgs2 = logicStartArgs;
										func2 = (<>c.<>9__7_0 = (PlayStoryData story) => story.StoryID);
										goto IL_034a;
									case 0:
										num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 1:
										eTTask = ((ETTask)(StoryResPreloadUtil.LoadOwnedStoriesAsync((StoryComponent)(storyComponent), (List<PlayStoryData>)(list2), (logicStartArgs), (Func<PlayStoryData, int>)(func), (StoryResPreloadUtil.ScenePrewarmBatch)(preloadStoryResourcesEvent.scenePrewarm), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (List<int>)(null)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 0;
											continue;
										}
										goto IL_0264;
									case 4:
										{
											((ETTask)(eTTask)).GetResult();
											break;
										}
										IL_0264:
										num2 = 4;
										continue;
										IL_034a:
										func = func2;
										logicStartArgs = logicStartArgs2;
										list2 = list3;
										storyComponent = storyComponent2;
										num2 = 1;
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
										((StoryComponent)(preloadStoryResourcesEvent.storyComp)).PreloadCharacterSlots = (List<CharacterTeamSlot>)(((StoryComponent)(preloadStoryResourcesEvent.storyComp)).CharacterSlots);
										break;
									default:
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											num2 = 1;
											continue;
										}
										break;
									}
									break;
								}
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
										goto IL_0405;
									}
									break;
								case 0:
									((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_0405:
								num2 = 0;
							}
						}
						num2 = 0;
						goto IL_0429;
						end_IL_0072:;
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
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
						<>7__wrap1 = default;
						Log.LogInfo((string)("[Story] 剧情预加载阶段2结束"));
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
		[CompilerGenerated]
		private struct <LoadDependentResources>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PreloadStoryResourcesEvent <>4__this;

			private VGame.Core.Pool.PooledObject<List<int>> <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PreloadStoryResourcesEvent preloadStoryResourcesEvent = <>4__this;
				try
				{
					List<int> list = default;
					int num2;
					if (num != 0)
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								break;
							default:
								goto IL_007f;
							}
							break;
							IL_007f:
							if (num != (1))
							{
								num2 = 1;
								continue;
							}
							goto IL_0534;
						}
						Log.LogInfo((string)("[Story] 剧情预加载阶段1开始"));
						<>7__wrap1 = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
					}
					ETTask eTTask = default;
					List<(LogicStartArgs, List<PlayStoryData>, List<VGame.Model.StoryCharacterData>)>.Enumerator enumerator;
					try
					{
						if (num != 0)
						{
							switch (0)
							{
							}
							enumerator = preloadStoryResourcesEvent.PreloadEntryList.GetEnumerator();
							try
							{
								while (true)
								{
									switch (0)
									{
									default:
									{
										if (!enumerator.MoveNext())
										{
											break;
										}
										switch (0)
										{
										}
										List<PlayStoryData>.Enumerator enumerator2 = enumerator.Current.Item2.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0146:
												num2 = 0;
												while (true)
												{
													switch (num2)
													{
													case 0:
														if (enumerator2.MoveNext())
														{
															num2 = 1;
															continue;
														}
														goto end_IL_0107;
													}
													PlayStoryData current = enumerator2.Current;
													list.Add(current.StoryID);
													goto IL_0146;
													continue;
													end_IL_0107:
													break;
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
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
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
										continue;
									}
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
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
							num2 = 0;
						}
						else
						{
							num2 = 2;
						}
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(StoryResPreloadUtil.PreloadStoryGraphsAsync((StoryComponent)(preloadStoryResourcesEvent.storyComp), (IEnumerable<int>)(list), (ALoader)(((EventWithRes<Evt_PreloadStoryResources>)(preloadStoryResourcesEvent)).GetLoader())))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_026d;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_026d;
							case 3:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_026d:
								num2 = 1;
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
									goto IL_032f;
								}
								break;
							case 1:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_032f:
							num2 = 1;
						}
					}
					switch (0)
					{
					}
					<>7__wrap1 = default;
					List<ETTask> list2 = new List<ETTask>();
					enumerator = preloadStoryResourcesEvent.PreloadEntryList.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
							{
								if (!enumerator.MoveNext())
								{
									break;
								}
								switch (0)
								{
								}
								List<PlayStoryData>.Enumerator enumerator2 = enumerator.Current.Item2.GetEnumerator();
								try
								{
									while (true)
									{
										IL_03f6:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (enumerator2.MoveNext())
												{
													num2 = 1;
													continue;
												}
												goto end_IL_03d1;
											}
											PlayStoryData current2 = enumerator2.Current;
											list2.Add(PreloadStoryResourcesEvent.LoadStoryAsync((StoryComponent)(preloadStoryResourcesEvent.storyComp), (current2.StoryID)));
											goto IL_03f6;
											continue;
											end_IL_03d1:
											break;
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
												goto IL_044c;
											}
											break;
										case 1:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_044c:
										num2 = 1;
									}
								}
								continue;
							}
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
					num2 = 3;
					goto IL_04f6;
					IL_04f6:
					while (true)
					{
						switch (num2)
						{
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto IL_05d5;
						case 5:
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_052b;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_052b;
						default:
							if (list2.Count > 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_05d5;
						case 1:
							{
								Log.LogInfo((string)("[Story] 剧情预加载阶段1结束"));
								break;
							}
							IL_05d5:
							num2 = 1;
							continue;
							IL_052b:
							num2 = 4;
							continue;
						}
						break;
					}
					goto end_IL_002b;
					IL_0534:
					num2 = 0;
					goto IL_04f6;
					end_IL_002b:;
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
		private struct <LoadStoryAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryComponent comp;

			public int storyId;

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
					ETTask<VGame.Model.Story> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<VGame.Model.Story>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004c;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Story>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask<Story>)(((StoryComponent)(comp)).LoadStory((storyId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<Story>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_004c;
						case 3:
							{
								((ETTask<Story>)(eTTask)).GetResult();
								break;
							}
							IL_004c:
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
		private struct <Run>d__8 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d5;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d5;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d5:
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
		private struct <ValidateStory>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PreloadStoryResourcesEvent <>4__this;

			public Scene scene;

			public Evt_PreloadStoryResources evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PreloadStoryResourcesEvent preloadStoryResourcesEvent = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 11 : 6);
					List<LogicStartArgs> logicArgsList = default;
					List<List<VGame.Model.StoryCharacterData>> storyCharacterDatas = default;
					List<List<int>> storyIdsList = default;
					int num3 = default;
					ETTask eTTask = default;
					List<int> list2 = default;
					List<PlayStoryData> list = default;
					LogicStartArgs item = default;
					object obj2 = default;
					int num4 = default;
					LogicStartArgs item2 = default;
					List<PlayStoryData> list4 = default;
					object obj3 = default;
					while (true)
					{
						List<VGame.Model.StoryCharacterData> item4;
						switch (num2)
						{
						case 12:
							logicArgsList = evt.LogicArgsList;
							storyCharacterDatas = evt.StoryCharacterDatas;
							storyIdsList = evt.StoryIdsList;
							if (storyIdsList != null)
							{
								num2 = 10;
								break;
							}
							goto IL_0501;
						case 2:
							num3 = 0;
							goto IL_04cd;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0080;
						case 1:
						{
							Scene scene = ((Entity)(this.scene)).ClientScene();
							preloadStoryResourcesEvent.storyComp = ((Entity)(scene)).GetComponent<StoryComponent>();
							goto IL_01ef;
						}
						case 9:
							((ETTask)(eTTask)).GetResult();
							preloadStoryResourcesEvent.PreloadEntryList = new List<(LogicStartArgs, List<PlayStoryData>, List<VGame.Model.StoryCharacterData>)>();
							if (preloadStoryResourcesEvent.storyComp == null)
							{
								num2 = 1;
								break;
							}
							goto IL_01ef;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							Log.LogInfo((string)("[Story] 预载剧情失败，未找到 StoryComponent"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_0037;
						case 7:
							list2 = storyIdsList[num3];
							if (list2 != null)
							{
								num2 = 5;
								break;
							}
							goto IL_04d9;
						case 3:
							num2 = ((preloadStoryResourcesEvent.storyComp != null) ? 12 : 4);
							break;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_0080;
						case 10:
							if (storyIdsList.Count > 0)
							{
								num2 = 2;
								break;
							}
							goto IL_0501;
						case 5:
							if (list2.Count != 0)
							{
								num2 = 8;
								break;
							}
							goto IL_04d9;
						case 8:
							{
								list = new List<PlayStoryData>(list2.Count);
								List<int>.Enumerator enumerator = list2.GetEnumerator();
								try
								{
									while (true)
									{
										IL_02cf:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 0;
													continue;
												}
												goto end_IL_02bc;
											}
											int current = enumerator.Current;
											list.Add(new PlayStoryData
											{
												StoryID = current
											});
											goto IL_02cf;
											continue;
											end_IL_02bc:
											break;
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
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												goto IL_0341;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0341:
										num2 = 0;
									}
								}
								num2 = 0;
								goto IL_036a;
							}
							IL_021d:
							num2 = 7;
							break;
							IL_0501:
							if (logicArgsList != null)
							{
								num2 = 1;
								goto IL_036a;
							}
							goto IL_0491;
							IL_04cd:
							num2 = 6;
							goto IL_036a;
							IL_0491:
							num2 = 9;
							goto IL_036a;
							IL_036a:
							while (true)
							{
								object obj;
								switch (num2)
								{
								case 4:
									obj = storyCharacterDatas[num3];
									goto IL_0512;
								case 2:
									break;
								case 7:
									if (num3 < storyCharacterDatas.Count)
									{
										num2 = 4;
										continue;
									}
									goto IL_049d;
								default:
									item = new LogicStartArgs(list2[ExprUtility.Multiply((-1691519837), (0))], (ESystemType)ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), 0, null, null, null, null, null, (byte)(0) != 0);
									if (storyCharacterDatas != null)
									{
										num2 = 7;
										continue;
									}
									goto IL_049d;
								case 5:
									goto end_IL_036a;
								case 6:
									goto IL_047e;
								case 9:
									Log.LogInfo((string)("[Story] 预载剧情失败，LogicArgsList 与 StoryIdsList 均为空"));
									flag = (byte)(0) != 0;
									goto end_IL_0037;
								case 1:
									goto IL_04c0;
								case 3:
									goto IL_04e5;
								case 8:
									goto IL_0520;
									IL_049d:
									obj = null;
									goto IL_0512;
									IL_0512:
									obj2 = obj;
									num2 = 3;
									continue;
								}
								num4 = 0;
								goto IL_071d;
								IL_0520:
								item2 = logicArgsList[num4];
								List<CStoryLogicParam> list3 = ((StoryComponent)(preloadStoryResourcesEvent.storyComp)).GetStoryListFormLogicId((item2.LogicID));
								list4 = new List<PlayStoryData>(list3.Count);
								List<CStoryLogicParam>.Enumerator enumerator2 = list3.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0571:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_055e;
												}
												num2 = 1;
												continue;
											}
											CStoryLogicParam current2 = enumerator2.Current;
											list4.Add(new PlayStoryData
											{
												StoryID = ((CStoryLogicParam)(current2)).StoryID,
												LogicID = item2.LogicID
											});
											goto IL_0571;
											continue;
											end_IL_055e:
											break;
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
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
								if (storyCharacterDatas != null)
								{
									num2 = 6;
									goto IL_061c;
								}
								goto IL_0644;
								IL_0653:
								num2 = 4;
								goto IL_061c;
								IL_0729:
								object obj4;
								obj3 = obj4;
								num2 = 5;
								goto IL_061c;
								IL_04c0:
								if (logicArgsList.Count != 0)
								{
									num2 = 2;
									continue;
								}
								goto IL_0491;
								IL_067f:
								List<VGame.Model.StoryCharacterData> item3 = (List<VGame.Model.StoryCharacterData>)obj3;
								preloadStoryResourcesEvent.PreloadEntryList.Add((item2, list4, item3));
								num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_071d;
								IL_047e:
								if (num3 < storyIdsList.Count)
								{
									goto IL_021d;
								}
								goto IL_0653;
								IL_06e1:
								if (num4 < logicArgsList.Count)
								{
									num2 = 8;
									continue;
								}
								goto IL_0653;
								IL_071d:
								num2 = 2;
								goto IL_061c;
								IL_061c:
								while (true)
								{
									switch (num2)
									{
									case 4:
										break;
									case 3:
										goto end_IL_061c;
									case 5:
										goto IL_067f;
									case 2:
										goto IL_06e1;
									default:
										goto IL_06f3;
									case 0:
										flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										goto end_IL_0037;
									case 1:
										flag = (byte)(1) != 0;
										goto end_IL_0037;
									}
									num2 = ((preloadStoryResourcesEvent.PreloadEntryList.Count == 0) ? 0 : 1);
									continue;
									IL_06f3:
									if (num4 < storyCharacterDatas.Count)
									{
										num2 = 3;
										continue;
									}
									goto IL_0644;
									continue;
									end_IL_061c:
									break;
								}
								obj4 = storyCharacterDatas[num4];
								goto IL_0729;
								IL_0644:
								obj4 = null;
								goto IL_0729;
								continue;
								end_IL_036a:
								break;
							}
							num3 += 1;
							goto IL_04cd;
							IL_04e5:
							item4 = (List<VGame.Model.StoryCharacterData>)obj2;
							preloadStoryResourcesEvent.PreloadEntryList.Add((item, list, item4));
							goto IL_04d9;
							IL_04d9:
							num2 = 5;
							goto IL_036a;
							IL_01ef:
							num2 = 3;
							break;
							IL_0080:
							num2 = 9;
							break;
						}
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected List<(LogicStartArgs LogicArgs, List<PlayStoryData> Stories, List<VGame.Model.StoryCharacterData> CharacterDatas)> PreloadEntryList;

		private StoryComponent storyComp;

		private readonly StoryResPreloadUtil.ScenePrewarmBatch scenePrewarm = new StoryResPreloadUtil.ScenePrewarmBatch();

		public override ETTask Handle(Scene scene, Evt_PreloadStoryResources a)
		{
			return ((PreloadStoryResourcesEvent)(new PreloadStoryResourcesEvent())).HandleInternal((Scene)(scene), (a));
		}

		[AsyncStateMachine(typeof(<HandleInternal>d__4))]
		private unsafe ETTask HandleInternal(Scene scene, Evt_PreloadStoryResources a)
		{
			<HandleInternal>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreloadStoryResourcesEvent.<HandleInternal>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override LoadingOptions GetLoadingOptions(Scene scene, Evt_PreloadStoryResources evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrWhiteSpace(evt.LoadingPanelName))
					{
						return LoadingOptions.Default;
					}
					break;
				case 0:
					return new LoadingOptions
					{
						UIPath = evt.LoadingPanelName,
						Level = 2
					};
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<LoadDependentResources>d__6))]
		protected unsafe override ETTask LoadDependentResources(Scene scene, Evt_PreloadStoryResources a)
		{
			<LoadDependentResources>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreloadStoryResourcesEvent.<LoadDependentResources>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadDependentResources2>d__7))]
		protected unsafe override ETTask LoadDependentResources2(Scene scene, Evt_PreloadStoryResources a)
		{
			<LoadDependentResources2>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreloadStoryResourcesEvent.<LoadDependentResources2>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Run>d__8))]
		protected unsafe override ETTask Run(Scene scene, Evt_PreloadStoryResources evt)
		{
			<Run>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreloadStoryResourcesEvent.<Run>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ValidateStory>d__9))]
		private unsafe ETTask<bool> ValidateStory(Scene scene, Evt_PreloadStoryResources evt)
		{
			<ValidateStory>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PreloadStoryResourcesEvent.<ValidateStory>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadStoryAsync>d__10))]
		private unsafe static ETTask LoadStoryAsync(StoryComponent comp, int storyId)
		{
			<LoadStoryAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.comp = comp;
			obj.storyId = storyId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreloadStoryResourcesEvent.<LoadStoryAsync>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
