namespace VGame.FunctionView.Biz.Story
{
	[Event(SceneType.Client)]
	public class PlayStoryListEvent : EventWithRes<Evt_PlayStoryList>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<PlayStoryData, int> <>9__6_0;

			public static Func<PlayStoryData, int> <>9__12_0;

			internal int <HandleInternal>b__6_0(PlayStoryData story)
			{
				return story.StoryID;
			}

			internal int <LoadDependentResources2>b__12_0(PlayStoryData story)
			{
				return story.StoryID;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HandleInternal>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_PlayStoryList a;

			public PlayStoryListEvent <>4__this;

			private IDisposable <enterBlend>5__2;

			private int <logicId>5__3;

			private LoadingOptions <loadingOptions>5__4;

			private object <>u__1;

			private object <>7__wrap4;

			private int <>7__wrap5;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayStoryListEvent playStoryListEvent = <>4__this;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)(10))
							{
								goto IL_005c;
							}
							break;
						case 1:
							<enterBlend>5__2 = CultivationDisplayNodeHandler.BindBubbleStory((Scene)(this.scene), (a));
							break;
						}
						break;
						IL_005c:
						num2 = 1;
					}
					try
					{
						num2 = 0;
						ETTask eTTask2 = default;
						StoryResPreloadUtil.ScenePrewarmBatch scenePrewarmBatch2 = default;
						StoryComponent storyComponent2 = default;
						List<PlayStoryData> list2 = default;
						Func<PlayStoryData, int> func2 = default;
						object obj2 = default;
						ETTask<bool> eTTask = default;
						Exception source = default;
						while (true)
						{
							switch (num2)
							{
							default:
								if ((uint)num > (uint)(10))
								{
									goto IL_00ac;
								}
								break;
							case 1:
								<logicId>5__3 = a.LogicArgs.LogicID;
								if (StoryPlaybackGuard.TryBegin((<logicId>5__3)))
								{
									break;
								}
								goto end_IL_008b;
							}
							try
							{
								switch (num)
								{
								case 1:
									num2 = 5;
									goto IL_00fa;
								case 0:
									num2 = 11;
									goto IL_00fa;
								default:
									num2 = 9;
									goto IL_00fa;
								case 3:
									num2 = 12;
									goto IL_00fa;
								case 2:
									num2 = 6;
									goto IL_00fa;
								case 4:
								case 5:
								case 6:
									try
									{
										num2 = 8;
										while (true)
										{
											StoryResPreloadUtil.ScenePrewarmBatch scenePrewarmBatch;
											StoryComponent storyComponent;
											List<PlayStoryData> list;
											Func<PlayStoryData, int> func;
											switch (num2)
											{
											case 9:
												((ETTask)(eTTask2)).GetResult();
												eTTask2 = ((ETTask)(((EventWithRes<Evt_PlayStoryList>)(playStoryListEvent)).LoadDependentResources3((Scene)(this.scene), (a)))).GetAwaiter();
												if (!((ETTask)(eTTask2)).IsCompleted)
												{
													num2 = 5;
													continue;
												}
												goto IL_07bb;
											case 7:
												((ETTask)(eTTask2)).GetResult();
												eTTask2 = ((ETTask)(((EventWithRes<Evt_PlayStoryList>)(playStoryListEvent)).LoadDependentResources4((Scene)(this.scene), (a)))).GetAwaiter();
												if (!((ETTask)(eTTask2)).IsCompleted)
												{
													num2 = 11;
													continue;
												}
												goto IL_0710;
											case 4:
												eTTask2 = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_0710;
											case 6:
												eTTask2 = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_07bb;
											case 0:
												((StoryResPreloadUtil.ScenePrewarmBatch)(scenePrewarmBatch2)).StartPrepared((StoryComponent)(storyComponent2), (List<PlayStoryData>)(list2), (Func<PlayStoryData, int>)(func2), (List<PlayStoryData>)(playStoryListEvent.needPreloadStoryList));
												eTTask2 = ((ETTask)(((EventWithRes<Evt_PlayStoryList>)(playStoryListEvent)).LoadDependentResources2((Scene)(this.scene), (a)))).GetAwaiter();
												if (!((ETTask)(eTTask2)).IsCompleted)
												{
													num2 = 1;
													continue;
												}
												goto IL_0820;
											case 3:
												scenePrewarmBatch = playStoryListEvent.scenePrewarm;
												storyComponent = playStoryListEvent.storyComp;
												list = playStoryListEvent.StoryList;
												func = <>c.<>9__6_0;
												if (func == null)
												{
													func2 = func;
													list2 = list;
													storyComponent2 = storyComponent;
													scenePrewarmBatch2 = scenePrewarmBatch;
													num2 = 2;
													continue;
												}
												goto IL_084c;
											case 10:
												eTTask2 = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_0820;
											default:
												num2 = (num - ExprUtility.Add((2018297415), (-2018297411))) switch
												{
													1 => 6, 
													0 => 10, 
													2 => 4, 
													_ => 3, 
												};
												continue;
											case 1:
												num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
												<>u__1 = eTTask2;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
												return;
											case 11:
												num = (<>1__state = 6);
												<>u__1 = eTTask2;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
												return;
											case 2:
												scenePrewarmBatch = scenePrewarmBatch2;
												storyComponent = storyComponent2;
												list = list2;
												func = (<>c.<>9__6_0 = (PlayStoryData story) => story.StoryID);
												goto IL_084c;
											case 5:
												num = (<>1__state = 5);
												<>u__1 = eTTask2;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
												return;
											case 12:
												{
													((ETTask)(eTTask2)).GetResult();
													break;
												}
												IL_0710:
												num2 = 12;
												continue;
												IL_084c:
												func2 = func;
												list2 = list;
												storyComponent2 = storyComponent;
												scenePrewarmBatch2 = scenePrewarmBatch;
												num2 = 0;
												continue;
												IL_0820:
												num2 = 9;
												continue;
												IL_07bb:
												num2 = 7;
												continue;
											}
											break;
										}
									}
									catch (object obj)
									{
										obj2 = 0 switch
										{
											_ => <>7__wrap4 = obj, 
										};
									}
									num2 = 13;
									break;
								case 7:
									num2 = 12;
									break;
								case 9:
									num2 = 1;
									break;
								case 8:
									num2 = 5;
									break;
								case 10:
									{
										num2 = 0;
										break;
									}
									IL_00fa:
									while (true)
									{
										switch (num2)
										{
										case 8:
										{
											((ETTask)(eTTask2)).GetResult();
											Scene scene2 = this.scene;
											Evt_PlayStoryList evt_PlayStoryList2 = a;
											TraceRt.ViewEnter((667844023 ^ 0x36483E63));
											ETTask eTTask4 = ((EventWithRes<Evt_PlayStoryList>)(playStoryListEvent)).LoadDependentResources((Scene)(scene2), (evt_PlayStoryList2));
											TraceRt.ViewExit();
											eTTask2 = ((ETTask)(eTTask4)).GetAwaiter();
											if (!((ETTask)(eTTask2)).IsCompleted)
											{
												num2 = 1;
												continue;
											}
											goto IL_051f;
										}
										default:
											((EventWithRes<Evt_PlayStoryList>)(playStoryListEvent)).Init((Scene)(this.scene), ref a);
											FPSSetting.RequestFPS((120));
											eTTask = ((ETTask<bool>)(((PlayStoryListEvent)(playStoryListEvent)).ValidateStory((Scene)(this.scene), (a)))).GetAwaiter();
											if (!((ETTask<bool>)(eTTask)).IsCompleted)
											{
												num2 = 4;
												continue;
											}
											goto IL_02a8;
										case 2:
											((ETTask)(eTTask2)).GetResult();
											eTTask2 = ((ETTask)(((PlayStoryListEvent)(playStoryListEvent)).UnloadStoryResources((Scene)(this.scene), (a)))).GetAwaiter();
											if (!((ETTask)(eTTask2)).IsCompleted)
											{
												num2 = 13;
												continue;
											}
											goto IL_013e;
										case 12:
											eTTask2 = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_013e;
										case 1:
											num = (<>1__state = 2);
											<>u__1 = eTTask2;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
											return;
										case 4:
											num = (<>1__state = 0);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 11:
											eTTask = (ETTask<bool>)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_02a8;
										case 5:
											eTTask2 = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0229;
										case 13:
											num = (<>1__state = 3);
											<>u__1 = eTTask2;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
											return;
										case 7:
											num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
											<>u__1 = eTTask2;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
											return;
										case 0:
											((ETTask)(eTTask2)).GetResult();
											<>7__wrap4 = null;
											<>7__wrap5 = ExprUtility.Multiply((-1691519837), (0));
											break;
										case 10:
										{
											<loadingOptions>5__4 = ((EventWithRes<Evt_PlayStoryList>)(playStoryListEvent)).GetLoadingOptions((Scene)(this.scene), (a));
											Scene scene = this.scene;
											Evt_PlayStoryList evt_PlayStoryList = a;
											LoadingOptions loadingOptions = <loadingOptions>5__4;
											TraceRt.ViewEnter((138155661));
											ETTask eTTask3 = ((EventWithRes<Evt_PlayStoryList>)(playStoryListEvent)).ShowLoading((Scene)(scene), (evt_PlayStoryList), (loadingOptions));
											TraceRt.ViewExit();
											eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
											if (!((ETTask)(eTTask2)).IsCompleted)
											{
												num2 = 7;
												continue;
											}
											goto IL_0229;
										}
										case 6:
											eTTask2 = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_051f;
										case 3:
											{
												if (((ETTask<bool>)(eTTask)).GetResult())
												{
													num2 = 10;
													continue;
												}
												goto end_IL_00fa;
											}
											IL_051f:
											num2 = 2;
											continue;
											IL_02a8:
											num2 = 3;
											continue;
											IL_0229:
											num2 = 8;
											continue;
											IL_013e:
											num2 = 0;
											continue;
										}
										goto case 4;
										continue;
										end_IL_00fa:
										break;
									}
									goto end_IL_00ee;
								}
								while (true)
								{
									switch (num2)
									{
									default:
										eTTask2 = ((ETTask)(((StoryResPreloadUtil.ScenePrewarmBatch)(playStoryListEvent.scenePrewarm)).JoinAsync())).GetAwaiter();
										if (!((ETTask)(eTTask2)).IsCompleted)
										{
											num2 = 14;
											continue;
										}
										goto IL_0a1b;
									case 6:
										num = (<>1__state = 8);
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
										return;
									case 9:
										throw obj2;
									case 10:
										ExceptionDispatchInfo.Capture(source).Throw();
										goto IL_0a0f;
									case 7:
										((ETTask)(eTTask2)).GetResult();
										obj2 = <>7__wrap4;
										if (obj2 != null)
										{
											num2 = 3;
											continue;
										}
										goto IL_0a0f;
									case 3:
									{
										Exception obj3 = obj2 as Exception;
										if (obj3 == null)
										{
											source = obj3;
											num2 = 9;
										}
										else
										{
											source = obj3;
											num2 = 10;
										}
										continue;
									}
									case 0:
										eTTask2 = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_09c3;
									case 5:
										eTTask2 = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_09cf;
									case 8:
										num = (<>1__state = 9);
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
										return;
									case 4:
										num = (<>1__state = 10);
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
										return;
									case 15:
									{
										((ETTask)(eTTask2)).GetResult();
										FPSSetting.RestoreFPS();
										Scene scene4 = this.scene;
										Evt_PlayStoryList evt_PlayStoryList4 = a;
										LoadingOptions loadingOptions2 = <loadingOptions>5__4;
										TraceRt.ViewEnter((437214574));
										ETTask eTTask6 = ((EventWithRes<Evt_PlayStoryList>)(playStoryListEvent)).HideLoading((Scene)(scene4), (evt_PlayStoryList4), (loadingOptions2));
										TraceRt.ViewExit();
										eTTask2 = ((ETTask)(eTTask6)).GetAwaiter();
										if (!((ETTask)(eTTask2)).IsCompleted)
										{
											num2 = 8;
											continue;
										}
										goto IL_08ff;
									}
									case 16:
									{
										((ETTask)(eTTask2)).GetResult();
										Scene scene3 = this.scene;
										Evt_PlayStoryList evt_PlayStoryList3 = a;
										TraceRt.ViewEnter((383230712));
										ETTask eTTask5 = ((AAsyncEvent<Evt_PlayStoryList>)(playStoryListEvent)).Run((Scene)(scene3), (evt_PlayStoryList3));
										TraceRt.ViewExit();
										eTTask2 = ((ETTask)(eTTask5)).GetAwaiter();
										if (!((ETTask)(eTTask2)).IsCompleted)
										{
											num2 = 4;
											continue;
										}
										goto IL_09c3;
									}
									case 12:
										eTTask2 = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0a1b;
									case 1:
										eTTask2 = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_08ff;
									case 11:
										<>7__wrap4 = null;
										eTTask2 = ((ETTask)(((PlayStoryListEvent)(playStoryListEvent)).PrepareStory((Scene)(this.scene), (a)))).GetAwaiter();
										if (!((ETTask)(eTTask2)).IsCompleted)
										{
											num2 = 6;
											continue;
										}
										goto IL_09cf;
									case 14:
										num = (<>1__state = 7);
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
										return;
									case 2:
										{
											((ETTask)(eTTask2)).GetResult();
											<loadingOptions>5__4 = default;
											break;
										}
										IL_0a0f:
										num2 = 11;
										continue;
										IL_08ff:
										num2 = 16;
										continue;
										IL_09cf:
										num2 = 15;
										continue;
										IL_09c3:
										num2 = 2;
										continue;
										IL_0a1b:
										num2 = 7;
										continue;
									}
									break;
								}
								end_IL_00ee:;
							}
							catch (Exception ex)
							{
								switch (0)
								{
								default:
									Log.Error((Exception)(ex));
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
											goto IL_0cde;
										}
										break;
									case 1:
										FPSSetting.RestoreFPS();
										((PlayStoryListEvent)(playStoryListEvent)).ReleaseNeedPreloadStoryList();
										StoryPlaybackGuard.End((<logicId>5__3));
										break;
									}
									break;
									IL_0cde:
									num2 = 1;
								}
							}
							break;
							IL_00ac:
							num2 = 1;
							continue;
							end_IL_008b:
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
								<enterBlend>5__2.Dispose();
								break;
							case 2:
								if (<enterBlend>5__2 != null)
								{
									num2 = 1;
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
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					<enterBlend>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<enterBlend>5__2 = null;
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
		private struct <HideLoading>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayStoryListEvent <>4__this;

			public Scene scene;

			public Evt_PlayStoryList evt;

			public LoadingOptions loadingOptions;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayStoryListEvent playStoryListEvent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask)(((PlayStoryListEvent)(playStoryListEvent)).<>n__0((Scene)(scene), (evt), (loadingOptions)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b6;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b6;
						default:
							if (playStoryListEvent.StoryList.Count <= 0)
							{
								break;
							}
							num2 = 3;
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b6:
							num2 = 4;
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
		private struct <LoadDependentResources2>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayStoryListEvent <>4__this;

			public Evt_PlayStoryList a;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayStoryListEvent playStoryListEvent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 0);
					ETTask eTTask = default;
					StoryComponent storyComponent2 = default;
					List<PlayStoryData> list2 = default;
					LogicStartArgs logicStartArgs2 = default;
					Func<PlayStoryData, int> func2 = default;
					while (true)
					{
						StoryComponent storyComponent;
						List<PlayStoryData> list;
						LogicStartArgs logicStartArgs;
						Func<PlayStoryData, int> func;
						switch (num2)
						{
						default:
							Log.LogInfo((string)("[Story] 剧情预加载阶段2开始（owned loader）"));
							((StoryComponent)(playStoryListEvent.storyComp)).PreloadCharacterSlots = (List<CharacterTeamSlot>)(((StoryComponent)(playStoryListEvent.storyComp)).CharacterSlots);
							if (playStoryListEvent.needPreloadStoryList != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 1:
							eTTask = ((ETTask)(StoryResPreloadUtil.LoadOwnedStoriesAsync((StoryComponent)(storyComponent2), (List<PlayStoryData>)(list2), (logicStartArgs2), (Func<PlayStoryData, int>)(func2), (StoryResPreloadUtil.ScenePrewarmBatch)(playStoryListEvent.scenePrewarm), (((byte)(0))) != 0, (List<int>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01ce;
						case 3:
							if (playStoryListEvent.needPreloadStoryList.Count == 0)
							{
								break;
							}
							num2 = 5;
							continue;
						case 5:
							storyComponent = playStoryListEvent.storyComp;
							list = playStoryListEvent.needPreloadStoryList;
							logicStartArgs = a.LogicArgs;
							func = <>c.<>9__12_0;
							if (func == null)
							{
								func2 = func;
								logicStartArgs2 = logicStartArgs;
								list2 = list;
								storyComponent2 = storyComponent;
								num2 = 2;
								continue;
							}
							goto IL_01ee;
						case 2:
							storyComponent = storyComponent2;
							list = list2;
							logicStartArgs = logicStartArgs2;
							func = (<>c.<>9__12_0 = (PlayStoryData story) => story.StoryID);
							goto IL_01ee;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ce;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01ee:
							func2 = func;
							logicStartArgs2 = logicStartArgs;
							list2 = list;
							storyComponent2 = storyComponent;
							num2 = 1;
							continue;
							IL_01ce:
							num2 = 4;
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
		private struct <LoadDependentResources3>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayStoryListEvent <>4__this;

			public Evt_PlayStoryList a;

			private VGame.Core.Pool.PooledObject<List<int>> <__storyIds>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayStoryListEvent playStoryListEvent = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00ab;
					}
					int num2 = 0;
					List<int> list = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (playStoryListEvent.StoryList == null)
							{
								goto end_IL_0034;
							}
							num2 = 2;
							continue;
						case 2:
							if (playStoryListEvent.StoryList.Count == 0)
							{
								goto end_IL_0034;
							}
							num2 = 1;
							continue;
						case 1:
							Log.LogInfo((string)("[Story] 剧情预加载阶段3开始（角色预热）"));
							<__storyIds>5__2 = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
							break;
						}
						goto IL_00ab;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_00ab:
					try
					{
						if (num != 0)
						{
							switch (0)
							{
							}
							List<PlayStoryData>.Enumerator enumerator = playStoryListEvent.StoryList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0112:
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00e7;
											}
											num2 = 1;
											continue;
										}
										PlayStoryData current = enumerator.Current;
										list.Add(current.StoryID);
										goto IL_0112;
										continue;
										end_IL_00e7:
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
							num2 = 1;
						}
						else
						{
							num2 = 2;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01ad;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								eTTask = ((ETTask)(StoryCharacterPreloadUtil.PreloadForStoriesAsync((StoryComponent)(playStoryListEvent.storyComp), (List<int>)(list), (IReadOnlyCollection<int>)(a.PreloadCharacterIds)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_01ad;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01ad:
								num2 = 0;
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
									goto IL_02b1;
								}
								break;
							case 1:
								((IDisposable)<__storyIds>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_02b1:
							num2 = 1;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__storyIds>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__storyIds>5__2 = default;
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
		private struct <LoadDependentResources>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayStoryListEvent <>4__this;

			private bool <hasNormal>5__2;

			private bool <hasSkipTwo>5__3;

			private VGame.Core.Pool.PooledObject<List<int>> <>7__wrap3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayStoryListEvent playStoryListEvent = <>4__this;
				try
				{
					List<int> list = default;
					int num2;
					if (num != 0)
					{
						num2 = 4;
						ref <LoadDependentResources>d__11 reference6 = default;
						ref <LoadDependentResources>d__11 reference2 = default;
						ref <LoadDependentResources>d__11 reference3 = default;
						int num4 = default;
						int num6 = default;
						ref <LoadDependentResources>d__11 reference5 = default;
						while (true)
						{
							ref <LoadDependentResources>d__11 reference4;
							int num5;
							ref <LoadDependentResources>d__11 reference;
							int num3;
							switch (num2)
							{
							case 0:
								break;
							case 3:
								reference4 = ref reference6;
								num5 = ((playStoryListEvent.skipTwoPreloadList.Count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
								goto IL_01e8;
							case 7:
								goto IL_00bb;
							case 6:
								reference4 = ref reference6;
								num5 = 0;
								goto IL_01e8;
							case 9:
								goto IL_00ec;
							case 1:
								if (<hasSkipTwo>5__3)
								{
									goto IL_010c;
								}
								goto end_IL_002b;
							case 2:
								reference = ref reference2;
								num3 = ((playStoryListEvent.needPreloadStoryList.Count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
								goto IL_01bc;
							case 8:
								reference3.<hasSkipTwo>5__3 = (byte)num4 != 0;
								if (!<hasNormal>5__2)
								{
									num2 = 1;
									continue;
								}
								goto IL_010c;
							case 5:
								reference = ref reference2;
								num3 = 0;
								goto IL_01bc;
							default:
								goto IL_0184;
								IL_01e8:
								num4 = num5;
								reference3 = ref reference4;
								num2 = 8;
								continue;
								IL_01bc:
								num6 = num3;
								reference5 = ref reference;
								num2 = 7;
								continue;
								IL_010c:
								num2 = 0;
								continue;
							}
							break;
							IL_0184:
							if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 9;
								continue;
							}
							goto IL_0732;
							IL_00bb:
							reference5.<hasNormal>5__2 = (byte)num6 != 0;
							if (playStoryListEvent.skipTwoPreloadList != null)
							{
								reference6 = ref this;
								num2 = 3;
							}
							else
							{
								reference6 = ref this;
								num2 = 6;
							}
							continue;
							IL_00ec:
							Log.LogInfo((string)("[Story] 剧情预加载阶段1开始"));
							if (playStoryListEvent.needPreloadStoryList != null)
							{
								reference2 = ref this;
								num2 = 2;
							}
							else
							{
								reference2 = ref this;
								num2 = 5;
							}
						}
						<>7__wrap3 = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
					}
					ETTask eTTask = default;
					try
					{
						if (num != 0)
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (<hasNormal>5__2)
									{
										goto IL_0229;
									}
									break;
								case 1:
								{
									List<PlayStoryData>.Enumerator enumerator = playStoryListEvent.needPreloadStoryList.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0284:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 0:
													if (enumerator.MoveNext())
													{
														num2 = 1;
														continue;
													}
													goto end_IL_0250;
												}
												PlayStoryData current = enumerator.Current;
												list.Add(current.StoryID);
												goto IL_0284;
												continue;
												end_IL_0250:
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
													goto IL_02b2;
												}
												break;
											case 0:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_02b2:
											num2 = 0;
										}
									}
									break;
								}
								}
								break;
								IL_0229:
								num2 = 1;
							}
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (<hasSkipTwo>5__3)
									{
										goto IL_031b;
									}
									break;
								case 0:
								{
									List<PlayStoryData>.Enumerator enumerator = playStoryListEvent.skipTwoPreloadList.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0379:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 0:
													if (enumerator.MoveNext())
													{
														num2 = 1;
														continue;
													}
													goto end_IL_033a;
												}
												PlayStoryData current2 = enumerator.Current;
												list.Add(current2.StoryID);
												goto IL_0379;
												continue;
												end_IL_033a:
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
									break;
								}
								}
								break;
								IL_031b:
								num2 = 0;
							}
							num2 = 0;
						}
						else
						{
							num2 = 1;
						}
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03f1;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								eTTask = ((ETTask)(StoryResPreloadUtil.PreloadStoryGraphsAsync((StoryComponent)(playStoryListEvent.storyComp), (IEnumerable<int>)(list), (ALoader)(((EventWithRes<Evt_PlayStoryList>)(playStoryListEvent)).GetLoader())))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_03f1;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_03f1:
								num2 = 3;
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
									goto IL_04fb;
								}
								break;
							case 0:
								((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_04fb:
							num2 = 0;
						}
					}
					num2 = 1;
					List<ETTask> list2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							<>7__wrap3 = default;
							list2 = new List<ETTask>();
							if (<hasNormal>5__2)
							{
								goto IL_0545;
							}
							break;
						case 0:
						{
							List<PlayStoryData>.Enumerator enumerator = playStoryListEvent.needPreloadStoryList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_059d:
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 0:
											if (enumerator.MoveNext())
											{
												num2 = 1;
												continue;
											}
											goto end_IL_0564;
										}
										PlayStoryData current3 = enumerator.Current;
										list2.Add(PlayStoryListEvent.LoadStoryAsync((StoryComponent)(playStoryListEvent.storyComp), (current3.StoryID)));
										goto IL_059d;
										continue;
										end_IL_0564:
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
											goto IL_05d6;
										}
										break;
									case 1:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_05d6:
									num2 = 1;
								}
							}
							break;
						}
						}
						break;
						IL_0545:
						num2 = 0;
					}
					num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							if (<hasSkipTwo>5__3)
							{
								goto IL_063f;
							}
							break;
						case 1:
						{
							List<PlayStoryData>.Enumerator enumerator = playStoryListEvent.skipTwoPreloadList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_06ad:
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 0:
											if (enumerator.MoveNext())
											{
												num2 = 1;
												continue;
											}
											goto end_IL_065e;
										}
										PlayStoryData current4 = enumerator.Current;
										list2.Add(PlayStoryListEvent.LoadStoryAsync((StoryComponent)(playStoryListEvent.storyComp), (current4.StoryID)));
										goto IL_06ad;
										continue;
										end_IL_065e:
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
							break;
						}
						}
						break;
						IL_063f:
						num2 = 1;
					}
					num2 = 2;
					goto IL_0715;
					IL_0715:
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_07be;
						default:
							if (list2.Count > 0)
							{
								num2 = 3;
								break;
							}
							goto end_IL_0715;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0715;
						case 3:
							{
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list2)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									break;
								}
								goto IL_07be;
							}
							IL_07be:
							num2 = 0;
							break;
						}
						continue;
						end_IL_0715:
						break;
					}
					goto end_IL_002b;
					IL_0732:
					num2 = 4;
					goto IL_0715;
					end_IL_002b:;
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
		private struct <LoadStoryAsync>d__16 : IAsyncStateMachine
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
						default:
							eTTask = ((ETTask<Story>)(((StoryComponent)(comp)).LoadStory((storyId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<Story>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00ab;
						case 0:
							eTTask = (ETTask<VGame.Model.Story>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Story>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask<Story>)(eTTask)).GetResult();
								break;
							}
							IL_00ab:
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
		private struct <PlayStory>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_PlayStoryList evt;

			public PlayStoryListEvent <>4__this;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayStoryListEvent playStoryListEvent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 0);
					StoryComponent storyComponent = default;
					EStoryPlayMode playMode = default;
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							Log.LogInfo((string)("[Story] 开始播放剧情，LogicID：{0}，可播放剧情数量：{1}，播放模式：{2}，释放模式：{3}"), (evt.LogicArgs.LogicID), (playStoryListEvent.StoryList.Count), (EStoryPlayMode)((int)evt.PlayMode), (EStoryDisposeMode)((int)evt.DisposeMode));
							storyComponent = ((Entity)(scene)).GetComponent<StoryComponent>();
							playMode = evt.PlayMode;
							num2 = ((playMode == EStoryPlayMode.WaitAllEnd) ? 7 : 1);
							break;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 0:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014b;
						case 1:
							if (playMode == (EStoryPlayMode)(1))
							{
								num2 = 9;
								break;
							}
							goto end_IL_0037;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0078;
						case 7:
							eTTask2 = ((ETTask<bool>)(((StoryComponent)(storyComponent)).PlayStoryList((evt.LogicArgs), (List<PlayStoryData>)(playStoryListEvent.StoryList)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_014b;
						default:
							num2 = ((num == (1)) ? 4 : 8);
							break;
						case 3:
							((ETTask<bool>)(eTTask2)).GetResult();
							goto end_IL_0037;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 9:
							{
								((ETTask<bool>)(((StoryComponent)(storyComponent)).PlayStoryList((evt.LogicArgs), (List<PlayStoryData>)(playStoryListEvent.StoryList)))).Coroutine();
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									break;
								}
								goto IL_0078;
							}
							IL_014b:
							num2 = 3;
							break;
							IL_0078:
							num2 = 10;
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
		private struct <PrepareStory>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_PlayStoryList evt;

			public PlayStoryListEvent <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayStoryListEvent playStoryListEvent = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out *(List<ETTask>*)((UIntPtr)(&list)));
					}
					try
					{
						int num2 = ((num == 0) ? 8 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 6:
								((StoryComponent)(playStoryListEvent.storyComp)).PauseAllStories((List<int>)(null));
								list.Add(((PlayStoryListEvent)(playStoryListEvent)).PrepareStoryList((evt)));
								goto IL_0144;
							case 4:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0070;
							case 7:
								if (list.Count > 0)
								{
									num2 = 0;
									break;
								}
								goto end_IL_0070;
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01f5;
							case 2:
								if (playStoryListEvent.storyComp != null)
								{
									num2 = 6;
									break;
								}
								goto IL_0144;
							case 5:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								if (evt.PrepareTask != null)
								{
									num2 = 3;
									break;
								}
								goto IL_01a0;
							case 3:
								list.Add(evt.PrepareTask());
								goto IL_01a0;
							case 0:
								{
									eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 5;
										break;
									}
									goto IL_01f5;
								}
								IL_0144:
								num2 = 7;
								break;
								IL_01a0:
								num2 = 2;
								break;
								IL_01f5:
								num2 = 4;
								break;
							}
							continue;
							end_IL_0070:
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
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
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__tasks>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__tasks>5__2 = default;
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
		private struct <PrepareStoryList>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayStoryListEvent <>4__this;

			public Evt_PlayStoryList evt;

			private List<PlayStoryData>.Enumerator <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayStoryListEvent playStoryListEvent = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_009c;
					}
					int num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (playStoryListEvent.StoryList.Count != 0)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0034;
						default:
							if (playStoryListEvent.StoryList != null)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0034;
						case 0:
							<>7__wrap1 = playStoryListEvent.StoryList.GetEnumerator();
							break;
						}
						goto IL_009c;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_009c:
					try
					{
						if (num == 0)
						{
							num2 = 5;
							goto IL_00a8;
						}
						goto IL_020b;
						IL_00a8:
						PlayStoryData current = default;
						ETTask<bool> eTTask = default;
						VGame.Model.Story story = default;
						while (true)
						{
							switch (num2)
							{
							default:
								current = <>7__wrap1.Current;
								if (evt.LogicArgs.ReviewSession != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_00d1;
							case 4:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 5:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0249;
							case 6:
								eTTask = ((ETTask<bool>)(((StoryComponent)(playStoryListEvent.storyComp)).PrepareStory((current.StoryID)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_0249;
							case 2:
								story = ((StoryComponent)(playStoryListEvent.storyComp)).GetPrepareStory((current.StoryID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								if (story != null)
								{
									num2 = 7;
									continue;
								}
								goto IL_00d1;
							case 3:
								if (!((ETTask<bool>)(eTTask)).GetResult())
								{
									break;
								}
								goto end_IL_00a8;
							case 7:
								((Story)(story)).ReviewSession = (StoryReviewSession)(evt.LogicArgs.ReviewSession);
								goto IL_00d1;
							case 0:
								{
									if (<>7__wrap1.MoveNext())
									{
										num2 = 1;
										continue;
									}
									goto end_IL_00a8;
								}
								IL_00d1:
								num2 = 6;
								continue;
								IL_0249:
								num2 = 3;
								continue;
							}
							goto IL_020b;
							continue;
							end_IL_00a8:
							break;
						}
						goto end_IL_009c;
						IL_020b:
						num2 = 0;
						goto IL_00a8;
						end_IL_009c:;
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
									goto IL_027f;
								}
								break;
							case 1:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_027f:
							num2 = 1;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = default;
						break;
					}
					end_IL_002b:;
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
		private struct <Run>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayStoryListEvent <>4__this;

			public Scene scene;

			public Evt_PlayStoryList evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayStoryListEvent playStoryListEvent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((PlayStoryListEvent)(playStoryListEvent)).PlayStory((Scene)(scene), (evt)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008a;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008a;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_008a:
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
		private struct <ShowLoading>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoadingOptions loadingOptions;

			public Scene scene;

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
						case 5:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = this.scene;
							Evt_CloseTransitionUIPanels evt_CloseTransitionUIPanels = new Evt_CloseTransitionUIPanels
							{
								OpeningPanelName = loadingOptions.UIPath
							};
							TraceRt.ViewEnter((ExprUtility.Add((-136229032), (169372903))));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_CloseTransitionUIPanels));
							TraceRt.ViewExit();
							((ETTask)(eTTask2)).Coroutine();
							goto IL_0195;
						}
						case 4:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene2 = this.scene;
							Evt_ShowLoadingWithOptions evt_ShowLoadingWithOptions = new Evt_ShowLoadingWithOptions
							{
								Options = loadingOptions
							};
							TraceRt.ViewEnter((159808407));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_ShowLoadingWithOptions));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01c3;
						}
						default:
							if (!string.IsNullOrWhiteSpace(loadingOptions.UIPath))
							{
								num2 = 5;
								continue;
							}
							goto IL_0195;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c3;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0195:
							num2 = 4;
							continue;
							IL_01c3:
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
		private struct <UnloadStoryResources>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayStoryListEvent <>4__this;

			public Evt_PlayStoryList evt;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayStoryListEvent playStoryListEvent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005b;
						case 4:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = this.scene;
							Evt_DisposeAllLogicStories evt_DisposeAllLogicStories = new Evt_DisposeAllLogicStories
							{
								DisposeMode = evt.DisposeMode
							};
							TraceRt.ViewEnter((163576094));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_DisposeAllLogicStories));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_005b;
						}
						case 2:
							Log.LogInfo((string)("[Story] 保留养成待机剧情，叠加播放 LogicID:{0}"), (evt.LogicArgs.LogicID));
							break;
						default:
							num2 = ((!StoryResPreloadUtil.GetIfNeedDisposeStory((StoryComponent)(playStoryListEvent.storyComp))) ? 2 : 4);
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								Log.LogInfo((string)("[Story] 卸载剧情，卸载模式：{0}"), (EStoryDisposeMode)((int)evt.DisposeMode));
								break;
							}
							IL_005b:
							num2 = 5;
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
		private struct <ValidateStory>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PlayStoryListEvent <>4__this;

			public Scene scene;

			public Evt_PlayStoryList evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayStoryListEvent playStoryListEvent = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 9 : 7);
					ETTask eTTask = default;
					PlayStoryData current = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							Log.LogInfo((string)("[Story] 预载剧情失败，未找到 StoryComponent"));
							flag = (byte)(0) != 0;
							break;
						case 5:
							num2 = ((playStoryListEvent.storyComp != null) ? 6 : 0);
							continue;
						case 11:
							Log.LogInfo((string)("[Story] 无法播放剧情，可播放剧情列表为空，LogicID：{0}"), (evt.LogicArgs.LogicID));
							flag = (byte)(0) != 0;
							break;
						case 6:
							num2 = ((evt.StoryList != null) ? 2 : 11);
							continue;
						case 12:
							playStoryListEvent.StoryList = evt.StoryList;
							num2 = 3;
							continue;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_012f;
						case 4:
						{
							Scene scene = ((Entity)(this.scene)).ClientScene();
							playStoryListEvent.storyComp = ((Entity)(scene)).GetComponent<StoryComponent>();
							goto IL_0077;
						}
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							Log.LogInfo((string)("[Story] 无法播放剧情，指定了覆写剧情列表，但列表数量为零，LogicID：{0}"), (evt.LogicArgs.LogicID));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 10:
							((ETTask)(eTTask)).GetResult();
							if (playStoryListEvent.storyComp == null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0077;
						case 2:
							num2 = ((evt.StoryList.Count == 0) ? 1 : 12);
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012f;
						case 3:
							{
								playStoryListEvent.needPreloadStoryList = null;
								playStoryListEvent.skipTwoPreloadList = null;
								List<PlayStoryData>.Enumerator enumerator = playStoryListEvent.StoryList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0332:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 2:
												playStoryListEvent.needPreloadStoryList.Add(current);
												break;
											case 6:
												if (playStoryListEvent.needPreloadStoryList == null)
												{
													num2 = 0;
													continue;
												}
												goto IL_031f;
											case 4:
												((StoryComponent)(playStoryListEvent.storyComp)).DisposeStory((current.StoryID));
												goto IL_02fe;
											default:
												current = enumerator.Current;
												if (((StoryComponent)(playStoryListEvent.storyComp)).IsRunning((current.StoryID)))
												{
													num2 = 4;
													continue;
												}
												goto IL_02fe;
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 5;
													continue;
												}
												goto end_IL_02d0;
											case 0:
												playStoryListEvent.needPreloadStoryList = VGame.Core.Pool.ListPool<PlayStoryData>.Get();
												goto IL_031f;
											case 3:
												{
													if (((StoryComponent)(playStoryListEvent.storyComp)).GetPrepareStory((current.StoryID), (((byte)(0))) != 0) == null)
													{
														num2 = 6;
														continue;
													}
													break;
												}
												IL_031f:
												num2 = 2;
												continue;
												IL_02fe:
												num2 = 3;
												continue;
											}
											goto IL_0332;
											continue;
											end_IL_02d0:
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
												goto IL_0411;
											}
											break;
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0411:
										num2 = 1;
									}
								}
								flag = 0 switch
								{
									_ => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 
								};
								break;
							}
							IL_0077:
							num2 = 5;
							continue;
							IL_012f:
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

		protected List<PlayStoryData> StoryList;

		private StoryComponent storyComp;

		private readonly StoryResPreloadUtil.ScenePrewarmBatch scenePrewarm = new StoryResPreloadUtil.ScenePrewarmBatch();

		[PoolManualRelease("由 PlayStoryListEvent 统一 ListPool.Release 归还")]
		private List<PlayStoryData> needPreloadStoryList;

		[PoolManualRelease("由 PlayStoryListEvent 统一 ListPool.Release 归还")]
		private List<PlayStoryData> skipTwoPreloadList;

		public override ETTask Handle(Scene scene, Evt_PlayStoryList a)
		{
			return ((PlayStoryListEvent)(new PlayStoryListEvent())).HandleInternal((Scene)(scene), (a));
		}

		[AsyncStateMachine(typeof(<HandleInternal>d__6))]
		private unsafe ETTask HandleInternal(Scene scene, Evt_PlayStoryList a)
		{
			<HandleInternal>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryListEvent.<HandleInternal>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ReleaseNeedPreloadStoryList()
		{
						goto __obf_state_402_default;
			__obf_state_402_2:
				VGame.Core.Pool.ListPool<PlayStoryData>.Release((List<PlayStoryData>)(needPreloadStoryList));
				needPreloadStoryList = null;
				goto IL_003f;
			__obf_state_402_0:
				VGame.Core.Pool.ListPool<PlayStoryData>.Release((List<PlayStoryData>)(skipTwoPreloadList));
				skipTwoPreloadList = null;
				return;
			__obf_state_402_default:
				if (needPreloadStoryList != null)
				{
					goto __obf_state_402_2;
				}
				goto IL_003f;
			__obf_state_402_3:
				{
					if (skipTwoPreloadList != null)
					{
						goto __obf_state_402_0;
					}
					return;
				}
			IL_003f:
				goto __obf_state_402_3;


		}

		[AsyncStateMachine(typeof(<ShowLoading>d__8))]
		protected unsafe override ETTask ShowLoading(Scene scene, Evt_PlayStoryList evt, LoadingOptions loadingOptions)
		{
			<ShowLoading>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.loadingOptions = loadingOptions;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryListEvent.<ShowLoading>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideLoading>d__9))]
		protected unsafe override ETTask HideLoading(Scene scene, Evt_PlayStoryList evt, LoadingOptions loadingOptions)
		{
			<HideLoading>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.evt = evt;
			obj.loadingOptions = loadingOptions;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryListEvent.<HideLoading>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected unsafe override LoadingOptions GetLoadingOptions(Scene scene, Evt_PlayStoryList evt)
		{
			int num = 3;
			LoadingPanelParamBase param = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (storyComp != null)
					{
						num = 2;
						break;
					}
					return LoadingOptions.Default;
				case 2:
					if (StoryList.Count == 0)
					{
						return LoadingOptions.Default;
					}
					num = 1;
					break;
				case 4:
					return new LoadingOptions
					{
						UIPath = evt.LoadingPanelName,
						Level = 2,
						DisableWaitHide = ((byte)(1) != 0),
						LoadingShowedCallback = evt.LoadingShowedCallback
					};
				default:
					num = ((!string.IsNullOrWhiteSpace(evt.LoadingPanelName)) ? 4 : 0);
					break;
				case 1:
				{
					string uIPath = ((StoryComponent)(storyComp)).GetSwitchStoryLoading((StoryList[ExprUtility.Multiply((-1691519837), (0))].StoryID), out *(LoadingPanelParamBase*)((UIntPtr)(&param)));
					return new LoadingOptions
					{
						UIPath = uIPath,
						Level = 2,
						DisableWaitHide = ((byte)(1) != 0),
						LoadingShowedCallback = evt.LoadingShowedCallback,
						Param = param
					};
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadDependentResources>d__11))]
		protected unsafe override ETTask LoadDependentResources(Scene scene, Evt_PlayStoryList a)
		{
			<LoadDependentResources>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryListEvent.<LoadDependentResources>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadDependentResources2>d__12))]
		protected unsafe override ETTask LoadDependentResources2(Scene scene, Evt_PlayStoryList a)
		{
			<LoadDependentResources2>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryListEvent.<LoadDependentResources2>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadDependentResources3>d__13))]
		protected unsafe override ETTask LoadDependentResources3(Scene scene, Evt_PlayStoryList a)
		{
			<LoadDependentResources3>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryListEvent.<LoadDependentResources3>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Run>d__14))]
		protected unsafe override ETTask Run(Scene scene, Evt_PlayStoryList evt)
		{
			<Run>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryListEvent.<Run>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ValidateStory>d__15))]
		private unsafe ETTask<bool> ValidateStory(Scene scene, Evt_PlayStoryList evt)
		{
			<ValidateStory>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryListEvent.<ValidateStory>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadStoryAsync>d__16))]
		private unsafe static ETTask LoadStoryAsync(StoryComponent comp, int storyId)
		{
			<LoadStoryAsync>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.comp = comp;
			obj.storyId = storyId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryListEvent.<LoadStoryAsync>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UnloadStoryResources>d__17))]
		private unsafe ETTask UnloadStoryResources(Scene scene, Evt_PlayStoryList evt)
		{
			<UnloadStoryResources>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryListEvent.<UnloadStoryResources>d__17*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PrepareStory>d__18))]
		private unsafe ETTask PrepareStory(Scene scene, Evt_PlayStoryList evt)
		{
			<PrepareStory>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryListEvent.<PrepareStory>d__18*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PrepareStoryList>d__19))]
		private unsafe ETTask PrepareStoryList(Evt_PlayStoryList evt)
		{
			<PrepareStoryList>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryListEvent.<PrepareStoryList>d__19*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayStory>d__20))]
		private unsafe ETTask PlayStory(Scene scene, Evt_PlayStoryList evt)
		{
			<PlayStory>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryListEvent.<PlayStory>d__20*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
