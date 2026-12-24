namespace VGame.FunctionView.Biz.Story
{
	[Event(SceneType.Client)]
	public class PlayLogicStoryEvent : EventWithRes<Evt_PlayLogicStory>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStoryLogicParam, int> <>9__5_0;

			public static Func<CStoryLogicParam, int> <>9__10_0;

			internal int <HandleInternal>b__5_0(CStoryLogicParam story)
			{
				return ((CStoryLogicParam)(story)).StoryID;
			}

			internal int <LoadDependentResources2>b__10_0(CStoryLogicParam story)
			{
				return ((CStoryLogicParam)(story)).StoryID;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HandleInternal>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_PlayLogicStory a;

			public PlayLogicStoryEvent <>4__this;

			public Scene scene;

			private int <logicId>5__2;

			private LoadingOptions <loadingOptions>5__3;

			private object <>u__1;

			private object <>7__wrap3;

			private int <>7__wrap4;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayLogicStoryEvent playLogicStoryEvent = <>4__this;
				try
				{
					int num2 = 0;
					ETTask eTTask2 = default;
					StoryResPreloadUtil.ScenePrewarmBatch scenePrewarmBatch2 = default;
					StoryComponent storyComponent2 = default;
					List<CStoryLogicParam> list2 = default;
					Func<CStoryLogicParam, int> func2 = default;
					object obj2 = default;
					ETTask<bool> eTTask3 = default;
					Exception source = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<logicId>5__2 = a.LogicArgs.LogicID;
							if (StoryPlaybackGuard.TryBegin((<logicId>5__2)))
							{
								break;
							}
							goto end_IL_0032;
						default:
							if ((uint)num > (uint)ExprUtility.Add((-201418147), (201418157)))
							{
								goto IL_008f;
							}
							break;
						}
						try
						{
							switch (num)
							{
							case 3:
								num2 = 13;
								goto IL_00aa;
							case 2:
								num2 = 4;
								goto IL_00aa;
							default:
								num2 = 3;
								goto IL_00aa;
							case 1:
								num2 = 5;
								goto IL_00aa;
							case 0:
								num2 = 9;
								goto IL_00aa;
							case 4:
							case 5:
							case 6:
								try
								{
									num2 = 0;
									while (true)
									{
										StoryResPreloadUtil.ScenePrewarmBatch scenePrewarmBatch;
										StoryComponent storyComponent;
										List<CStoryLogicParam> list;
										Func<CStoryLogicParam, int> func;
										switch (num2)
										{
										case 5:
											((ETTask)(eTTask2)).GetResult();
											eTTask2 = ((ETTask)(((EventWithRes<Evt_PlayLogicStory>)(playLogicStoryEvent)).LoadDependentResources4((Scene)(this.scene), (a)))).GetAwaiter();
											if (!((ETTask)(eTTask2)).IsCompleted)
											{
												num2 = 3;
												continue;
											}
											goto IL_0734;
										case 1:
											scenePrewarmBatch = scenePrewarmBatch2;
											storyComponent = storyComponent2;
											list = list2;
											func = (<>c.<>9__5_0 = (CStoryLogicParam story) => ((CStoryLogicParam)(story)).StoryID);
											goto IL_07c3;
										case 12:
											((StoryResPreloadUtil.ScenePrewarmBatch)(scenePrewarmBatch2)).StartPrepared((StoryComponent)(storyComponent2), (List<CStoryLogicParam>)(list2), (Func<CStoryLogicParam, int>)(func2), (List<CStoryLogicParam>)(playLogicStoryEvent.needPreloadStoryList));
											eTTask2 = ((ETTask)(((EventWithRes<Evt_PlayLogicStory>)(playLogicStoryEvent)).LoadDependentResources2((Scene)(this.scene), (a)))).GetAwaiter();
											if (!((ETTask)(eTTask2)).IsCompleted)
											{
												num2 = 11;
												continue;
											}
											goto IL_05b7;
										case 9:
											eTTask2 = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_05b7;
										default:
											num2 = (num - (4)) switch
											{
												0 => 9, 
												1 => 6, 
												2 => 10, 
												_ => 2, 
											};
											continue;
										case 8:
											((ETTask)(eTTask2)).GetResult();
											eTTask2 = ((ETTask)(((EventWithRes<Evt_PlayLogicStory>)(playLogicStoryEvent)).LoadDependentResources3((Scene)(this.scene), (a)))).GetAwaiter();
											if (!((ETTask)(eTTask2)).IsCompleted)
											{
												num2 = 7;
												continue;
											}
											goto IL_0611;
										case 3:
											num = (<>1__state = 6);
											<>u__1 = eTTask2;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
											return;
										case 7:
											num = (<>1__state = 5);
											<>u__1 = eTTask2;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
											return;
										case 11:
											num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
											<>u__1 = eTTask2;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
											return;
										case 2:
											scenePrewarmBatch = playLogicStoryEvent.scenePrewarm;
											storyComponent = playLogicStoryEvent.storyComp;
											list = playLogicStoryEvent.StoryList;
											func = <>c.<>9__5_0;
											if (func == null)
											{
												func2 = func;
												list2 = list;
												storyComponent2 = storyComponent;
												scenePrewarmBatch2 = scenePrewarmBatch;
												num2 = 1;
												continue;
											}
											goto IL_07c3;
										case 6:
											eTTask2 = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0611;
										case 10:
											eTTask2 = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0734;
										case 4:
											{
												((ETTask)(eTTask2)).GetResult();
												break;
											}
											IL_07c3:
											func2 = func;
											list2 = list;
											storyComponent2 = storyComponent;
											scenePrewarmBatch2 = scenePrewarmBatch;
											num2 = 12;
											continue;
											IL_0611:
											num2 = 5;
											continue;
											IL_0734:
											num2 = 4;
											continue;
											IL_05b7:
											num2 = 8;
											continue;
										}
										break;
									}
								}
								catch (object obj)
								{
									obj2 = 0 switch
									{
										_ => <>7__wrap3 = obj, 
									};
								}
								num2 = 14;
								break;
							case 10:
								num2 = 3;
								break;
							case 9:
								num2 = 5;
								break;
							case 7:
								num2 = 10;
								break;
							case 8:
								{
									num2 = 6;
									break;
								}
								IL_00aa:
								while (true)
								{
									switch (num2)
									{
									case 10:
										num = (<>1__state = 3);
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
										return;
									case 8:
										num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
										return;
									case 5:
										eTTask2 = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_01d0;
									case 12:
										num = (<>1__state = 2);
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
										return;
									default:
										((EventWithRes<Evt_PlayLogicStory>)(playLogicStoryEvent)).Init((Scene)(this.scene), ref a);
										eTTask3 = ((ETTask<bool>)(((PlayLogicStoryEvent)(playLogicStoryEvent)).ValidateStory((Scene)(this.scene), (a)))).GetAwaiter();
										if (!((ETTask<bool>)(eTTask3)).IsCompleted)
										{
											num2 = 6;
											continue;
										}
										goto IL_03ee;
									case 1:
										((ETTask)(eTTask2)).GetResult();
										eTTask2 = ((ETTask)(((PlayLogicStoryEvent)(playLogicStoryEvent)).UnloadStoryResources((Scene)(this.scene), (a)))).GetAwaiter();
										if (!((ETTask)(eTTask2)).IsCompleted)
										{
											num2 = 10;
											continue;
										}
										goto IL_02fc;
									case 0:
										if (((ETTask<bool>)(eTTask3)).GetResult())
										{
											num2 = 2;
											continue;
										}
										goto end_IL_00aa;
									case 7:
									{
										((ETTask)(eTTask2)).GetResult();
										Scene scene2 = this.scene;
										Evt_PlayLogicStory evt_PlayLogicStory2 = a;
										TraceRt.ViewEnter((228465027));
										ETTask eTTask4 = ((EventWithRes<Evt_PlayLogicStory>)(playLogicStoryEvent)).LoadDependentResources((Scene)(scene2), (evt_PlayLogicStory2));
										TraceRt.ViewExit();
										eTTask2 = ((ETTask)(eTTask4)).GetAwaiter();
										if (!((ETTask)(eTTask2)).IsCompleted)
										{
											num2 = 12;
											continue;
										}
										goto IL_0180;
									}
									case 9:
										eTTask3 = (ETTask<bool>)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_03ee;
									case 11:
										((ETTask)(eTTask2)).GetResult();
										<>7__wrap3 = null;
										<>7__wrap4 = 0;
										break;
									case 4:
										eTTask2 = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0180;
									case 13:
										eTTask2 = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_02fc;
									case 6:
										num = (<>1__state = 0);
										<>u__1 = eTTask3;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask3)), ref this);
										return;
									case 2:
										{
											<loadingOptions>5__3 = ((EventWithRes<Evt_PlayLogicStory>)(playLogicStoryEvent)).GetLoadingOptions((Scene)(this.scene), (a));
											Scene scene = this.scene;
											Evt_PlayLogicStory evt_PlayLogicStory = a;
											LoadingOptions loadingOptions = <loadingOptions>5__3;
											TraceRt.ViewEnter((410187936));
											ETTask eTTask = ((EventWithRes<Evt_PlayLogicStory>)(playLogicStoryEvent)).ShowLoading((Scene)(scene), (evt_PlayLogicStory), (loadingOptions));
											TraceRt.ViewExit();
											eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
											if (!((ETTask)(eTTask2)).IsCompleted)
											{
												num2 = 8;
												continue;
											}
											goto IL_01d0;
										}
										IL_0180:
										num2 = 1;
										continue;
										IL_01d0:
										num2 = 7;
										continue;
										IL_02fc:
										num2 = 11;
										continue;
										IL_03ee:
										num2 = 0;
										continue;
									}
									goto case 4;
									continue;
									end_IL_00aa:
									break;
								}
								goto end_IL_009e;
							}
							while (true)
							{
								switch (num2)
								{
								case 16:
									num = (<>1__state = 8);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 0:
									num = (<>1__state = 7);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 15:
									ExceptionDispatchInfo.Capture(source).Throw();
									goto IL_0a2d;
								case 6:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0b92;
								case 7:
								{
									((ETTask)(eTTask2)).GetResult();
									Scene scene4 = this.scene;
									Evt_PlayLogicStory evt_PlayLogicStory4 = a;
									LoadingOptions loadingOptions2 = <loadingOptions>5__3;
									TraceRt.ViewEnter((292209923));
									ETTask eTTask6 = ((EventWithRes<Evt_PlayLogicStory>)(playLogicStoryEvent)).HideLoading((Scene)(scene4), (evt_PlayLogicStory4), (loadingOptions2));
									TraceRt.ViewExit();
									eTTask2 = ((ETTask)(eTTask6)).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 8;
										continue;
									}
									goto IL_0a7b;
								}
								case 1:
								{
									((ETTask)(eTTask2)).GetResult();
									Scene scene3 = this.scene;
									Evt_PlayLogicStory evt_PlayLogicStory3 = a;
									TraceRt.ViewEnter((0x6D13E4DE ^ 1703872651));
									ETTask eTTask5 = ((AAsyncEvent<Evt_PlayLogicStory>)(playLogicStoryEvent)).Run((Scene)(scene3), (evt_PlayLogicStory3));
									TraceRt.ViewExit();
									eTTask2 = ((ETTask)(eTTask5)).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_09d8;
								}
								case 12:
								{
									Exception obj3 = obj2 as Exception;
									if (obj3 == null)
									{
										source = obj3;
										num2 = 13;
									}
									else
									{
										source = obj3;
										num2 = 15;
									}
									continue;
								}
								case 11:
									((ETTask)(eTTask2)).GetResult();
									obj2 = <>7__wrap3;
									if (obj2 != null)
									{
										num2 = 12;
										continue;
									}
									goto IL_0a2d;
								default:
									eTTask2 = ((ETTask)(((StoryResPreloadUtil.ScenePrewarmBatch)(playLogicStoryEvent.scenePrewarm)).JoinAsync())).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0a63;
								case 5:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0a7b;
								case 9:
									<>7__wrap3 = null;
									eTTask2 = ((ETTask)(((PlayLogicStoryEvent)(playLogicStoryEvent)).PrepareStory((Scene)(this.scene), (a)))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 16;
										continue;
									}
									goto IL_0b92;
								case 13:
									throw obj2;
								case 3:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_09d8;
								case 10:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0a63;
								case 8:
									num = (<>1__state = 9);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 2:
									num = (<>1__state = 10);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 4:
									{
										((ETTask)(eTTask2)).GetResult();
										<loadingOptions>5__3 = default;
										break;
									}
									IL_0a7b:
									num2 = 1;
									continue;
									IL_0a63:
									num2 = 11;
									continue;
									IL_0b92:
									num2 = 7;
									continue;
									IL_0a2d:
									num2 = 9;
									continue;
									IL_09d8:
									num2 = 4;
									continue;
								}
								break;
							}
							end_IL_009e:;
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
								case 1:
									((PlayLogicStoryEvent)(playLogicStoryEvent)).ReleaseNeedPreloadStoryList();
									StoryPlaybackGuard.End((<logicId>5__2));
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
						break;
						IL_008f:
						num2 = 1;
						continue;
						end_IL_0032:
						break;
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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
		private struct <LoadDependentResources2>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayLogicStoryEvent <>4__this;

			public Evt_PlayLogicStory a;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayLogicStoryEvent playLogicStoryEvent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 3);
					StoryComponent storyComponent = default;
					List<CStoryLogicParam> list = default;
					LogicStartArgs logicStartArgs = default;
					ETTask eTTask = default;
					Func<CStoryLogicParam, int> func = default;
					List<int> list2 = default;
					object obj = default;
					while (true)
					{
						StoryComponent storyComponent2;
						List<CStoryLogicParam> list3;
						LogicStartArgs logicStartArgs2;
						Func<CStoryLogicParam, int> func2;
						object obj2;
						switch (num2)
						{
						case 8:
							storyComponent2 = storyComponent;
							list3 = list;
							logicStartArgs2 = logicStartArgs;
							func2 = (<>c.<>9__10_0 = (CStoryLogicParam story) => ((CStoryLogicParam)(story)).StoryID);
							goto IL_026d;
						case 6:
							eTTask = ((ETTask)(StoryResPreloadUtil.LoadOwnedStoriesAsync((StoryComponent)(storyComponent), (List<CStoryLogicParam>)(list), (logicStartArgs), (Func<CStoryLogicParam, int>)(func), (StoryResPreloadUtil.ScenePrewarmBatch)(playLogicStoryEvent.scenePrewarm), (((byte)(0))) != 0, (List<int>)(list2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_008f;
						case 5:
							obj2 = a.PreloadCharacterIds;
							goto IL_024b;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008f;
						case 0:
							list2 = (List<int>)obj;
							storyComponent2 = playLogicStoryEvent.storyComp;
							list3 = playLogicStoryEvent.needPreloadStoryList;
							logicStartArgs2 = a.LogicArgs;
							func2 = <>c.<>9__10_0;
							if (func2 == null)
							{
								func = func2;
								logicStartArgs = logicStartArgs2;
								list = list3;
								storyComponent = storyComponent2;
								num2 = 8;
								continue;
							}
							goto IL_026d;
						default:
							Log.LogInfo((string)("[Story] 剧情预加载阶段2开始（owned loader）"));
							((StoryComponent)(playLogicStoryEvent.storyComp)).PreloadCharacterSlots = (List<CharacterTeamSlot>)(((StoryComponent)(playLogicStoryEvent.storyComp)).CharacterSlots);
							if (playLogicStoryEvent.needPreloadStoryList != null)
							{
								num2 = 9;
								continue;
							}
							break;
						case 1:
							if (((CStoryLogicParam)(playLogicStoryEvent.StoryList[0])).StoryID == ((CStoryLogicParam)(playLogicStoryEvent.needPreloadStoryList[0])).StoryID)
							{
								num2 = 5;
								continue;
							}
							obj2 = null;
							goto IL_024b;
						case 9:
							if (playLogicStoryEvent.needPreloadStoryList.Count != 0)
							{
								num2 = 1;
								continue;
							}
							break;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_024b:
							obj = obj2;
							num2 = 0;
							continue;
							IL_026d:
							func = func2;
							logicStartArgs = logicStartArgs2;
							list = list3;
							storyComponent = storyComponent2;
							num2 = 6;
							continue;
							IL_008f:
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
		private struct <LoadDependentResources3>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayLogicStoryEvent <>4__this;

			public Evt_PlayLogicStory a;

			private VGame.Core.Pool.PooledObject<List<int>> <__storyIds>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayLogicStoryEvent playLogicStoryEvent = <>4__this;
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
							if (playLogicStoryEvent.StoryList != null)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0034;
						case 1:
							Log.LogInfo((string)("[Story] 剧情预加载阶段3开始（角色预热）"));
							<__storyIds>5__2 = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
							break;
						case 2:
							if (playLogicStoryEvent.StoryList.Count != 0)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0034;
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
							List<CStoryLogicParam>.Enumerator enumerator = playLogicStoryEvent.StoryList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0129:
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
										CStoryLogicParam current = enumerator.Current;
										list.Add(((CStoryLogicParam)(current)).StoryID);
										goto IL_0129;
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
							num2 = 2;
						}
						else
						{
							num2 = 1;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0255;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								eTTask = ((ETTask)(StoryCharacterPreloadUtil.PreloadForStoriesAsync((StoryComponent)(playLogicStoryEvent.storyComp), (List<int>)(list), (IReadOnlyCollection<int>)(a.PreloadCharacterIds)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0255;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0255:
								num2 = 3;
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
									goto IL_029a;
								}
								break;
							case 1:
								((IDisposable)<__storyIds>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_029a:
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
		private struct <LoadDependentResources>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayLogicStoryEvent <>4__this;

			private VGame.Core.Pool.PooledObject<List<int>> <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayLogicStoryEvent playLogicStoryEvent = <>4__this;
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
							case 3:
								if (playLogicStoryEvent.needPreloadStoryList.Count != 0)
								{
									num2 = 2;
									continue;
								}
								goto end_IL_002b;
							case 2:
								goto end_IL_0034;
							case 1:
								Log.LogInfo((string)("[Story] 剧情预加载阶段1开始"));
								if (playLogicStoryEvent.needPreloadStoryList != null)
								{
									num2 = 3;
									continue;
								}
								goto end_IL_002b;
							}
							if (num != (1))
							{
								num2 = 1;
								continue;
							}
							goto IL_0447;
							continue;
							end_IL_0034:
							break;
						}
						<>7__wrap1 = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
					}
					ETTask eTTask = default;
					List<CStoryLogicParam>.Enumerator enumerator;
					try
					{
						if (num != 0)
						{
							switch (0)
							{
							}
							enumerator = playLogicStoryEvent.needPreloadStoryList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0139:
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
											goto end_IL_010b;
										}
										CStoryLogicParam current = enumerator.Current;
										list.Add(((CStoryLogicParam)(current)).StoryID);
										goto IL_0139;
										continue;
										end_IL_010b:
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
							num2 = 2;
						}
						else
						{
							num2 = 3;
						}
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01df;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								eTTask = ((ETTask)(StoryResPreloadUtil.PreloadStoryGraphsAsync((StoryComponent)(playLogicStoryEvent.storyComp), (IEnumerable<int>)(list), (ALoader)(((EventWithRes<Evt_PlayLogicStory>)(playLogicStoryEvent)).GetLoader())))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_01df;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01df:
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
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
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
					switch (0)
					{
					}
					<>7__wrap1 = default;
					List<ETTask> list2 = new List<ETTask>();
					enumerator = playLogicStoryEvent.needPreloadStoryList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0371:
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_031d;
									}
									num2 = 0;
									continue;
								}
								CStoryLogicParam current2 = enumerator.Current;
								list2.Add(PlayLogicStoryEvent.LoadStoryAsync((StoryComponent)(playLogicStoryEvent.storyComp), (((CStoryLogicParam)(current2)).StoryID)));
								goto IL_0371;
								continue;
								end_IL_031d:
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
									goto IL_03bf;
								}
								break;
							case 0:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_03bf:
							num2 = 0;
						}
					}
					num2 = 3;
					goto IL_03d0;
					IL_03d0:
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_043e;
						default:
							if (list2.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 0;
								continue;
							}
							break;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							break;
						case 1:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_043e;
							}
							IL_043e:
							num2 = 4;
							continue;
						}
						break;
					}
					goto end_IL_002b;
					IL_0447:
					num2 = 1;
					goto IL_03d0;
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
		private struct <LoadStoryAsync>d__14 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 2);
					ETTask<VGame.Model.Story> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<Story>)(((StoryComponent)(comp)).LoadStory((storyId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask<Story>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00bc;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Story>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask<VGame.Model.Story>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bc;
						case 3:
							{
								((ETTask<Story>)(eTTask)).GetResult();
								break;
							}
							IL_00bc:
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
		private struct <PlayStory>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_PlayLogicStory evt;

			public PlayLogicStoryEvent <>4__this;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayLogicStoryEvent playLogicStoryEvent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 6);
					ETTask<bool> eTTask2 = default;
					StoryComponent storyComponent = default;
					ETTask eTTask = default;
					EStoryPlayMode playMode = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 9:
							((ETTask<bool>)(((StoryComponent)(storyComponent)).LoadAndStartStoryLogic((evt.LogicArgs), (List<CStoryLogicParam>)(playLogicStoryEvent.StoryList)))).Coroutine();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							break;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 1:
							Log.LogInfo((string)("[Story] 开始播放剧情，LogicID：{0}，可播放剧情数量：{1}，播放模式：{2}，释放模式：{3}"), (evt.LogicArgs.LogicID), (playLogicStoryEvent.StoryList.Count), (EStoryPlayMode)((int)evt.PlayMode), (EStoryDisposeMode)((int)evt.DisposeMode));
							storyComponent = ((Entity)(scene)).GetComponent<StoryComponent>();
							playMode = evt.PlayMode;
							num2 = ((playMode == EStoryPlayMode.WaitAllEnd) ? 8 : 4);
							continue;
						case 4:
							if (playMode == (EStoryPlayMode)(1))
							{
								num2 = 9;
								continue;
							}
							goto end_IL_0037;
						default:
							num2 = ((num == (1)) ? 0 : 1);
							continue;
						case 10:
							((ETTask<bool>)(eTTask2)).GetResult();
							goto end_IL_0037;
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							eTTask2 = ((ETTask<bool>)(((StoryComponent)(storyComponent)).LoadAndStartStoryLogic((evt.LogicArgs), (List<CStoryLogicParam>)(playLogicStoryEvent.StoryList)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_019f;
						case 6:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019f;
						case 0:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								break;
							}
							IL_019f:
							num2 = 10;
							continue;
						}
						num2 = 2;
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
		private struct <PrepareStory>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_PlayLogicStory evt;

			public PlayLogicStoryEvent <>4__this;

			private object <>u__1;

			private List<CStoryLogicParam>.Enumerator <>7__wrap1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayLogicStoryEvent playLogicStoryEvent = <>4__this;
				try
				{
					ETTask<bool> eTTask3 = default;
					ETTask eTTask = default;
					ETTask eTTask2 = default;
					object obj2 = default;
					Func<ETTask> func = default;
					StoryComponent storyComponent = default;
					VGame.Model.Story story = default;
					int num2;
					bool flag = default;
					switch (num)
					{
					case 0:
						num2 = 14;
						goto IL_0037;
					default:
						num2 = 5;
						goto IL_0037;
					case 1:
						try
						{
							num2 = 3;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num != (1))
									{
										goto IL_04c9;
									}
									num2 = 5;
									continue;
								case 0:
								{
									CStoryLogicParam current2 = <>7__wrap1.Current;
									eTTask3 = ((ETTask<bool>)(((StoryComponent)(playLogicStoryEvent.storyComp)).PrepareStory((((CStoryLogicParam)(current2)).StoryID)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask3)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_0477;
								}
								case 1:
									flag = ((ETTask<bool>)(eTTask3)).GetResult();
									if (!flag)
									{
										goto IL_04c9;
									}
									break;
								case 5:
									eTTask3 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0477;
								case 4:
									num = (<>1__state = 1);
									<>u__1 = eTTask3;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask3)), ref this);
									return;
								case 2:
									{
										if (<>7__wrap1.MoveNext())
										{
											num2 = 0;
											continue;
										}
										break;
									}
									IL_04c9:
									num2 = 2;
									continue;
									IL_0477:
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
										goto IL_0553;
									}
									break;
								case 1:
									((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_0553:
								num2 = 1;
							}
						}
						num2 = 2;
						goto IL_0580;
					case 2:
						{
							num2 = 1;
							goto IL_0580;
						}
						IL_0037:
						while (true)
						{
							object obj;
							switch (num2)
							{
							case 10:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								break;
							case 11:
								goto IL_00d3;
							case 7:
								eTTask2 = (ETTask)obj2;
								if (eTTask2 != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_01d8;
							case 14:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0166;
							case 8:
								num2 = 11;
								continue;
							case 12:
								if (playLogicStoryEvent.storyComp != null)
								{
									num2 = 3;
									continue;
								}
								goto end_IL_0037;
							case 2:
								obj = null;
								goto IL_0229;
							case 1:
								((ETTask)(eTTask)).GetResult();
								goto IL_01d8;
							case 4:
								obj = func();
								goto IL_0229;
							default:
								goto IL_01aa;
							case 13:
								((StoryComponent)(storyComponent)).PauseAllStories((List<int>)(null));
								goto case 8;
							case 6:
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_0166;
							case 3:
								goto IL_0202;
							case 9:
								goto IL_0253;
								IL_0229:
								obj2 = obj;
								num2 = 7;
								continue;
								IL_01d8:
								num2 = 12;
								continue;
								IL_0166:
								num2 = 1;
								continue;
							}
							if (playLogicStoryEvent.StoryList != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_03d6;
							IL_0253:
							List<CStoryLogicParam>.Enumerator enumerator = playLogicStoryEvent.StoryList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_02f3:
									num2 = 2;
									while (true)
									{
										switch (num2)
										{
										case 2:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0269;
											}
											num2 = 0;
											continue;
										case 1:
											((Story)(story)).ReviewSession = (StoryReviewSession)(evt.LogicArgs.ReviewSession);
											break;
										default:
										{
											CStoryLogicParam current = enumerator.Current;
											story = ((StoryComponent)(playLogicStoryEvent.storyComp)).GetPrepareStory((((CStoryLogicParam)(current)).StoryID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
											if (story != null)
											{
												num2 = 1;
												continue;
											}
											break;
										}
										}
										goto IL_02f3;
										continue;
										end_IL_0269:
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
							goto IL_03d6;
							IL_0202:
							StoryComponent storyComp = playLogicStoryEvent.storyComp;
							if (storyComp == null)
							{
								storyComponent = storyComp;
								num2 = 8;
							}
							else
							{
								storyComponent = storyComp;
								num2 = 13;
							}
							continue;
							IL_00d3:
							if (evt.LogicArgs.ReviewSession != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_03d6;
							IL_03d6:
							num2 = 1;
							goto IL_0361;
							IL_01aa:
							Func<ETTask> prepareTask = evt.PrepareTask;
							if (prepareTask == null)
							{
								func = prepareTask;
								num2 = 2;
							}
							else
							{
								func = prepareTask;
								num2 = 4;
							}
							continue;
							end_IL_0037:
							break;
						}
						break;
						IL_0361:
						while (true)
						{
							switch (num2)
							{
							case 2:
								goto IL_0395;
							case 0:
								goto end_IL_0361;
							}
							flag = (byte)(0) != 0;
							if (evt.OverrideStories != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0681;
							IL_0395:
							if (evt.OverrideStories.Count != 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_0681;
							continue;
							end_IL_0361:
							break;
						}
						<>7__wrap1 = evt.OverrideStories.GetEnumerator();
						goto case 1;
						IL_0681:
						if (!flag)
						{
							num2 = 0;
							goto IL_0580;
						}
						break;
						IL_0580:
						while (true)
						{
							switch (num2)
							{
							case 4:
								flag = ((ETTask<bool>)(eTTask3)).GetResult();
								goto end_IL_0580;
							case 0:
								eTTask3 = ((ETTask<bool>)(((StoryComponent)(playLogicStoryEvent.storyComp)).PrepareLogic((evt.LogicArgs.LogicID), (evt.LogicArgs.StartIndex)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask3)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0675;
							case 3:
								num = (<>1__state = 2);
								<>u__1 = eTTask3;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask3)), ref this);
								return;
							case 1:
								eTTask3 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0675;
							default:
								{
									<>7__wrap1 = default;
									break;
								}
								IL_0675:
								num2 = 4;
								continue;
							}
							goto IL_0681;
							continue;
							end_IL_0580:
							break;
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
		private struct <Run>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayLogicStoryEvent <>4__this;

			public Scene scene;

			public Evt_PlayLogicStory evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayLogicStoryEvent playLogicStoryEvent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d0;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(((PlayLogicStoryEvent)(playLogicStoryEvent)).PlayStory((Scene)(scene), (evt)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d0;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d0:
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
		private struct <ShowLoading>d__7 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 2 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = this.scene;
							Evt_CloseTransitionUIPanels evt_CloseTransitionUIPanels = new Evt_CloseTransitionUIPanels
							{
								OpeningPanelName = loadingOptions.UIPath
							};
							TraceRt.ViewEnter((ExprUtility.Add((-357701048), (449177735))));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_CloseTransitionUIPanels));
							TraceRt.ViewExit();
							((ETTask)(eTTask2)).Coroutine();
							goto IL_0054;
						}
						case 0:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene2 = this.scene;
							Evt_ShowLoadingWithOptions evt_ShowLoadingWithOptions = new Evt_ShowLoadingWithOptions
							{
								Options = loadingOptions
							};
							TraceRt.ViewEnter((0x40782504 ^ 1264058927));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_ShowLoadingWithOptions));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_018c;
						}
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018c;
						default:
							if (!string.IsNullOrWhiteSpace(loadingOptions.UIPath))
							{
								num2 = 1;
								continue;
							}
							goto IL_0054;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0054:
							num2 = 0;
							continue;
							IL_018c:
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
		private struct <UnloadStoryResources>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayLogicStoryEvent <>4__this;

			public Evt_PlayLogicStory evt;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayLogicStoryEvent playLogicStoryEvent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							Log.LogInfo((string)("[Story] 保留养成待机剧情，叠加播放 LogicID:{0}"), (evt.LogicArgs.LogicID));
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((!StoryResPreloadUtil.GetIfNeedDisposeStory((StoryComponent)(playLogicStoryEvent.storyComp))) ? 5 : 3);
							continue;
						case 3:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = this.scene;
							Evt_DisposeAllLogicStories evt_DisposeAllLogicStories = new Evt_DisposeAllLogicStories
							{
								DisposeMode = evt.DisposeMode
							};
							TraceRt.ViewEnter((225150238));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_DisposeAllLogicStories));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_018d;
						}
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018d;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								Log.LogInfo((string)("[Story] 卸载剧情，卸载模式：{0}"), (EStoryDisposeMode)((int)evt.DisposeMode));
								break;
							}
							IL_018d:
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
		private struct <ValidateStory>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PlayLogicStoryEvent <>4__this;

			public Scene scene;

			public Evt_PlayLogicStory evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayLogicStoryEvent playLogicStoryEvent = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					CStoryLogicParam current = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							Log.LogInfo((string)("[Story] 无法播放剧情，可播放剧情列表为空，LogicID：{0}"), (evt.LogicArgs.LogicID));
							flag = (byte)(0) != 0;
							break;
						case 6:
							num2 = ((evt.OverrideStories.Count != 0) ? 5 : 10);
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0122;
						case 5:
							playLogicStoryEvent.StoryList = evt.OverrideStories;
							goto IL_01b7;
						case 14:
							playLogicStoryEvent.StoryList = ((StoryComponent)(playLogicStoryEvent.storyComp)).GetStoryListFormLogicId((evt.LogicArgs.LogicID));
							if (playLogicStoryEvent.StoryList != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_007f;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (playLogicStoryEvent.storyComp == null)
							{
								num2 = 13;
								continue;
							}
							goto IL_01f0;
						case 13:
						{
							Scene scene = ((Entity)(this.scene)).ClientScene();
							playLogicStoryEvent.storyComp = ((Entity)(scene)).GetComponent<StoryComponent>();
							goto IL_01f0;
						}
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0122;
						case 12:
							num2 = ((evt.OverrideStories == null) ? 14 : 6);
							continue;
						case 10:
							Log.LogInfo((string)("[Story] 无法播放剧情，指定了覆写剧情列表，但列表数量为零，LogicID：{0}"), (evt.LogicArgs.LogicID));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 4:
							Log.LogInfo((string)("[Story] 预载剧情失败，未找到 StoryComponent"));
							flag = (byte)(0) != 0;
							break;
						case 9:
							if (playLogicStoryEvent.StoryList.Count == 0)
							{
								goto IL_007f;
							}
							goto IL_01b7;
						case 11:
							num2 = ((playLogicStoryEvent.storyComp == null) ? 4 : 12);
							continue;
						case 7:
							{
								playLogicStoryEvent.needPreloadStoryList = null;
								List<CStoryLogicParam>.Enumerator enumerator = playLogicStoryEvent.StoryList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_043d:
										num2 = 4;
										while (true)
										{
											switch (num2)
											{
											default:
												current = enumerator.Current;
												if (((StoryComponent)(playLogicStoryEvent.storyComp)).IsRunning((((CStoryLogicParam)(current)).StoryID)))
												{
													num2 = 3;
													continue;
												}
												goto IL_0449;
											case 1:
												playLogicStoryEvent.needPreloadStoryList = VGame.Core.Pool.ListPool<CStoryLogicParam>.Get();
												goto IL_0380;
											case 5:
												if (playLogicStoryEvent.needPreloadStoryList == null)
												{
													num2 = 1;
													continue;
												}
												goto IL_0380;
											case 0:
												if (((StoryComponent)(playLogicStoryEvent.storyComp)).GetPrepareStory((((CStoryLogicParam)(current)).StoryID), (((byte)(0))) != 0) == null)
												{
													num2 = 5;
													continue;
												}
												break;
											case 6:
												playLogicStoryEvent.needPreloadStoryList.Add(current);
												break;
											case 3:
												((StoryComponent)(playLogicStoryEvent.storyComp)).DisposeStory((((CStoryLogicParam)(current)).StoryID));
												goto IL_0449;
											case 4:
												{
													if (enumerator.MoveNext())
													{
														num2 = 2;
														continue;
													}
													goto end_IL_0340;
												}
												IL_0380:
												num2 = 6;
												continue;
												IL_0449:
												num2 = 0;
												continue;
											}
											goto IL_043d;
											continue;
											end_IL_0340:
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
												goto IL_04ab;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_04ab:
										num2 = 0;
									}
								}
								flag = 0 switch
								{
									_ => (byte)(1) != 0, 
								};
								break;
							}
							IL_007f:
							num2 = 8;
							continue;
							IL_01b7:
							num2 = 7;
							continue;
							IL_0122:
							num2 = 0;
							continue;
							IL_01f0:
							num2 = 11;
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

		protected List<CStoryLogicParam> StoryList;

		[PoolManualRelease("由 PlayLogicStoryEvent 统一 ListPool.Release 归还")]
		private List<CStoryLogicParam> needPreloadStoryList;

		private StoryComponent storyComp;

		private readonly StoryResPreloadUtil.ScenePrewarmBatch scenePrewarm = new StoryResPreloadUtil.ScenePrewarmBatch();

		public override ETTask Handle(Scene scene, Evt_PlayLogicStory a)
		{
			return ((PlayLogicStoryEvent)(new PlayLogicStoryEvent())).HandleInternal((Scene)(scene), (a));
		}

		[AsyncStateMachine(typeof(<HandleInternal>d__5))]
		private unsafe ETTask HandleInternal(Scene scene, Evt_PlayLogicStory a)
		{
			<HandleInternal>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayLogicStoryEvent.<HandleInternal>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ReleaseNeedPreloadStoryList()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (needPreloadStoryList == null)
					{
						return;
					}
					break;
				case 1:
					VGame.Core.Pool.ListPool<CStoryLogicParam>.Release((List<CStoryLogicParam>)(needPreloadStoryList));
					needPreloadStoryList = null;
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<ShowLoading>d__7))]
		protected unsafe override ETTask ShowLoading(Scene scene, Evt_PlayLogicStory evt, LoadingOptions loadingOptions)
		{
			<ShowLoading>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.loadingOptions = loadingOptions;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayLogicStoryEvent.<ShowLoading>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected unsafe override LoadingOptions GetLoadingOptions(Scene scene, Evt_PlayLogicStory evt)
		{
			int num = 4;
			List<CStoryLogicParam> list = default;
			LoadingPanelParamBase param = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					list = ((StoryComponent)(storyComp)).GetStoryListFormLogicId((evt.LogicArgs.LogicID));
					if (list.Count != 0)
					{
						num = 1;
						break;
					}
					return LoadingOptions.Default;
				case 2:
					if (storyComp != null)
					{
						num = 3;
						break;
					}
					return LoadingOptions.Default;
				default:
					num = (string.IsNullOrWhiteSpace(evt.LoadingPanelName) ? 2 : 0);
					break;
				case 0:
					return new LoadingOptions
					{
						UIPath = evt.LoadingPanelName,
						Level = 2,
						DisableWaitHide = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
						LoadingShowedCallback = evt.LoadingShowedCallback
					};
				case 1:
				{
					string uIPath = ((StoryComponent)(storyComp)).GetSwitchStoryLoading((((CStoryLogicParam)(list[0])).StoryID), out *(LoadingPanelParamBase*)((UIntPtr)(&param)));
					return new LoadingOptions
					{
						UIPath = uIPath,
						Level = 2,
						DisableWaitHide = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
						LoadingShowedCallback = evt.LoadingShowedCallback,
						Param = param
					};
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadDependentResources>d__9))]
		protected unsafe override ETTask LoadDependentResources(Scene scene, Evt_PlayLogicStory a)
		{
			<LoadDependentResources>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayLogicStoryEvent.<LoadDependentResources>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadDependentResources2>d__10))]
		protected unsafe override ETTask LoadDependentResources2(Scene scene, Evt_PlayLogicStory a)
		{
			<LoadDependentResources2>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayLogicStoryEvent.<LoadDependentResources2>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadDependentResources3>d__11))]
		protected unsafe override ETTask LoadDependentResources3(Scene scene, Evt_PlayLogicStory a)
		{
			<LoadDependentResources3>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayLogicStoryEvent.<LoadDependentResources3>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Run>d__12))]
		protected unsafe override ETTask Run(Scene scene, Evt_PlayLogicStory evt)
		{
			<Run>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayLogicStoryEvent.<Run>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ValidateStory>d__13))]
		private unsafe ETTask<bool> ValidateStory(Scene scene, Evt_PlayLogicStory evt)
		{
			<ValidateStory>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayLogicStoryEvent.<ValidateStory>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadStoryAsync>d__14))]
		private unsafe static ETTask LoadStoryAsync(StoryComponent comp, int storyId)
		{
			<LoadStoryAsync>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.comp = comp;
			obj.storyId = storyId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayLogicStoryEvent.<LoadStoryAsync>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UnloadStoryResources>d__15))]
		private unsafe ETTask UnloadStoryResources(Scene scene, Evt_PlayLogicStory evt)
		{
			<UnloadStoryResources>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayLogicStoryEvent.<UnloadStoryResources>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PrepareStory>d__16))]
		private unsafe ETTask PrepareStory(Scene scene, Evt_PlayLogicStory evt)
		{
			<PrepareStory>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayLogicStoryEvent.<PrepareStory>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayStory>d__17))]
		private unsafe ETTask PlayStory(Scene scene, Evt_PlayLogicStory evt)
		{
			<PlayStory>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayLogicStoryEvent.<PlayStory>d__17*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
