namespace VGame.FunctionView.Biz.Story
{
	[Event(SceneType.Client)]
	public class RefreshRunningStoryResourcesEvent : EventWithRes2<Evt_RefreshRunningStoryResources>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStoryLogicParam, int> <>9__8_0;

			internal int <LoadDependentResources2>b__8_0(CStoryLogicParam story)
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

			public RefreshRunningStoryResourcesEvent <>4__this;

			public Scene scene;

			public Evt_RefreshRunningStoryResources a;

			private LoadingOptions <loadingOptions>5__2;

			private object <>u__1;

			private object <>7__wrap2;

			private int <>7__wrap3;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RefreshRunningStoryResourcesEvent refreshRunningStoryResourcesEvent = <>4__this;
				try
				{
					switch (0)
					{
					default:
						_ = 5;
						try
						{
							ETTask eTTask = default;
							object obj2 = default;
							int num2;
							switch (num)
							{
							case 0:
								num2 = 2;
								goto IL_005d;
							default:
								num2 = 0;
								goto IL_005d;
							case 1:
							case 2:
								try
								{
									num2 = 6;
									while (true)
									{
										switch (num2)
										{
										case 3:
											num = (<>1__state = 2);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 5:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0353;
										case 4:
											num2 = ((num != 2) ? 1 : 5);
											continue;
										default:
											num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 7);
											continue;
										case 8:
											num = (<>1__state = 1);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 1:
											eTTask = ((ETTask)(((EventWithRes<Evt_RefreshRunningStoryResources>)(refreshRunningStoryResourcesEvent)).LoadDependentResources2((Scene)(this.scene), (a)))).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 8;
												continue;
											}
											goto IL_0347;
										case 0:
											((ETTask)(eTTask)).GetResult();
											eTTask = ((ETTask)(((EventWithRes<Evt_RefreshRunningStoryResources>)(refreshRunningStoryResourcesEvent)).LoadDependentResources3((Scene)(this.scene), (a)))).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 3;
												continue;
											}
											goto IL_0353;
										case 7:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0347;
										case 2:
											{
												((ETTask)(eTTask)).GetResult();
												break;
											}
											IL_0353:
											num2 = 2;
											continue;
											IL_0347:
											num2 = 0;
											continue;
										}
										break;
									}
								}
								catch (object obj)
								{
									obj2 = 0 switch
									{
										_ => <>7__wrap2 = obj, 
									};
								}
								num2 = 6;
								break;
							case 3:
								num2 = 0;
								break;
							case 5:
								num2 = 9;
								break;
							case 4:
								{
									num2 = 1;
									break;
								}
								IL_005d:
								while (true)
								{
									switch (num2)
									{
									default:
										((EventWithRes<Evt_RefreshRunningStoryResources>)(refreshRunningStoryResourcesEvent)).Init((Scene)(this.scene), ref a);
										if (!((RefreshRunningStoryResourcesEvent)(refreshRunningStoryResourcesEvent)).Validate((Scene)(this.scene), (a)))
										{
											goto end_IL_005d;
										}
										num2 = 3;
										continue;
									case 3:
									{
										<loadingOptions>5__2 = ((EventWithRes<Evt_RefreshRunningStoryResources>)(refreshRunningStoryResourcesEvent)).GetLoadingOptions((Scene)(this.scene), (a));
										Scene scene = this.scene;
										Evt_RefreshRunningStoryResources evt_RefreshRunningStoryResources = a;
										LoadingOptions loadingOptions = <loadingOptions>5__2;
										TraceRt.ViewEnter((ExprUtility.Xor((738336195), (600092643))));
										ETTask eTTask2 = ((EventWithRes<Evt_RefreshRunningStoryResources>)(refreshRunningStoryResourcesEvent)).ShowLoading((Scene)(scene), (evt_RefreshRunningStoryResources), (loadingOptions));
										TraceRt.ViewExit();
										eTTask = ((ETTask)(eTTask2)).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 4;
											continue;
										}
										goto IL_0205;
									}
									case 1:
										((ETTask)(eTTask)).GetResult();
										<>7__wrap2 = null;
										<>7__wrap3 = 0;
										break;
									case 2:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0205;
									case 4:
										{
											num = (<>1__state = 0);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										}
										IL_0205:
										num2 = 1;
										continue;
									}
									goto case 1;
									continue;
									end_IL_005d:
									break;
								}
								goto end_IL_0051;
							}
							Exception source = default;
							while (true)
							{
								switch (num2)
								{
								case 10:
									throw obj2;
								case 12:
								{
									<>7__wrap2 = null;
									Scene scene3 = this.scene;
									Evt_RefreshRunningStoryResources evt_RefreshRunningStoryResources3 = a;
									LoadingOptions loadingOptions2 = <loadingOptions>5__2;
									TraceRt.ViewEnter((328800716));
									ETTask eTTask4 = ((EventWithRes<Evt_RefreshRunningStoryResources>)(refreshRunningStoryResourcesEvent)).HideLoading((Scene)(scene3), (evt_RefreshRunningStoryResources3), (loadingOptions2));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(eTTask4)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 7;
										continue;
									}
									goto IL_049a;
								}
								case 0:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_047b;
								case 9:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_04a3;
								case 2:
									num = (<>1__state = 5);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 4:
									ExceptionDispatchInfo.Capture(source).Throw();
									goto IL_063b;
								default:
									eTTask = ((ETTask)(((StoryResPreloadUtil.ScenePrewarmBatch)(refreshRunningStoryResourcesEvent.scenePrewarm)).JoinAsync())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 13;
										continue;
									}
									goto IL_047b;
								case 8:
								{
									Exception obj3 = obj2 as Exception;
									if (obj3 == null)
									{
										source = obj3;
										num2 = 10;
									}
									else
									{
										source = obj3;
										num2 = 4;
									}
									continue;
								}
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_049a;
								case 5:
									((ETTask)(eTTask)).GetResult();
									obj2 = <>7__wrap2;
									if (obj2 != null)
									{
										num2 = 8;
										continue;
									}
									goto IL_063b;
								case 13:
									num = (<>1__state = 3);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 7:
									num = (<>1__state = 4);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 11:
								{
									((ETTask)(eTTask)).GetResult();
									Scene scene2 = this.scene;
									Evt_RefreshRunningStoryResources evt_RefreshRunningStoryResources2 = a;
									TraceRt.ViewEnter((388011445));
									ETTask eTTask3 = ((AAsyncEvent<Evt_RefreshRunningStoryResources>)(refreshRunningStoryResourcesEvent)).Run((Scene)(scene2), (evt_RefreshRunningStoryResources2));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(eTTask3)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_04a3;
								}
								case 3:
									{
										((ETTask)(eTTask)).GetResult();
										<loadingOptions>5__2 = default;
										break;
									}
									IL_047b:
									num2 = 5;
									continue;
									IL_049a:
									num2 = 11;
									continue;
									IL_063b:
									num2 = 12;
									continue;
									IL_04a3:
									num2 = 3;
									continue;
								}
								break;
							}
							end_IL_0051:;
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
						break;
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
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
		private struct <LoadDependentResources2>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RefreshRunningStoryResourcesEvent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RefreshRunningStoryResourcesEvent refreshRunningStoryResourcesEvent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
					ETTask eTTask = default;
					StoryComponent storyComponent2 = default;
					List<CStoryLogicParam> list2 = default;
					LogicStartArgs logicStartArgs2 = default;
					Func<CStoryLogicParam, int> func2 = default;
					while (true)
					{
						StoryComponent storyComponent;
						List<CStoryLogicParam> list;
						LogicStartArgs logicStartArgs;
						Func<CStoryLogicParam, int> func;
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask)(StoryResPreloadUtil.LoadOwnedStoriesAsync((StoryComponent)(storyComponent2), (List<CStoryLogicParam>)(list2), (logicStartArgs2), (Func<CStoryLogicParam, int>)(func2), (StoryResPreloadUtil.ScenePrewarmBatch)(refreshRunningStoryResourcesEvent.scenePrewarm), (((byte)(1))) != 0, (List<int>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0099;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0099;
						default:
							storyComponent = refreshRunningStoryResourcesEvent.storyComp;
							list = refreshRunningStoryResourcesEvent.StoryList;
							logicStartArgs = refreshRunningStoryResourcesEvent.reusedArgs;
							func = <>c.<>9__8_0;
							if (func == null)
							{
								func2 = func;
								logicStartArgs2 = logicStartArgs;
								list2 = list;
								storyComponent2 = storyComponent;
								num2 = 2;
								continue;
							}
							goto IL_0170;
						case 2:
							storyComponent = storyComponent2;
							list = list2;
							logicStartArgs = logicStartArgs2;
							func = (<>c.<>9__8_0 = (CStoryLogicParam story) => ((CStoryLogicParam)(story)).StoryID);
							goto IL_0170;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0099:
							num2 = 5;
							continue;
							IL_0170:
							func2 = func;
							logicStartArgs2 = logicStartArgs;
							list2 = list;
							storyComponent2 = storyComponent;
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
		private struct <LoadDependentResources3>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RefreshRunningStoryResourcesEvent <>4__this;

			public Evt_RefreshRunningStoryResources a;

			private VGame.Core.Pool.PooledObject<List<int>> <__storyIds>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RefreshRunningStoryResourcesEvent refreshRunningStoryResourcesEvent = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00ab;
					}
					int num2 = 2;
					List<int> list = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							Log.LogInfo((string)("[Story] 剧情资源刷新-角色预热开始"));
							<__storyIds>5__2 = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
							break;
						default:
							if (refreshRunningStoryResourcesEvent.StoryList == null)
							{
								goto end_IL_0034;
							}
							num2 = 0;
							continue;
						case 0:
							if (refreshRunningStoryResourcesEvent.StoryList.Count == 0)
							{
								goto end_IL_0034;
							}
							num2 = 1;
							continue;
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
							List<CStoryLogicParam>.Enumerator enumerator = refreshRunningStoryResourcesEvent.StoryList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_012b:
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
											goto end_IL_00e7;
										}
										CStoryLogicParam current = enumerator.Current;
										list.Add(((CStoryLogicParam)(current)).StoryID);
										goto IL_012b;
										continue;
										end_IL_00e7:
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
											goto IL_0173;
										}
										break;
									case 0:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0173:
									num2 = 0;
								}
							}
							num2 = 3;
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
								goto IL_01be;
							default:
								eTTask = ((ETTask)(StoryCharacterPreloadUtil.PreloadForStoriesAsync((StoryComponent)(refreshRunningStoryResourcesEvent.storyComp), (List<int>)(list), (IReadOnlyCollection<int>)(a.PreloadCharacterIds)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01be;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01be:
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
							case 0:
								((IDisposable)<__storyIds>5__2/*cast due to constrained. prefix*/).Dispose();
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
		private struct <Run>d__10 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0044;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0044;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0044:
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

		private StoryComponent storyComp;

		private readonly StoryResPreloadUtil.ScenePrewarmBatch scenePrewarm = new StoryResPreloadUtil.ScenePrewarmBatch();

		private List<CStoryLogicParam> StoryList;

		private LogicStartArgs reusedArgs;

		public override ETTask Handle(Scene scene, Evt_RefreshRunningStoryResources a)
		{
			return ((RefreshRunningStoryResourcesEvent)(new RefreshRunningStoryResourcesEvent())).HandleInternal((Scene)(scene), (a));
		}

		[AsyncStateMachine(typeof(<HandleInternal>d__5))]
		private unsafe ETTask HandleInternal(Scene scene, Evt_RefreshRunningStoryResources a)
		{
			<HandleInternal>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(RefreshRunningStoryResourcesEvent.<HandleInternal>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool Validate(Scene scene, Evt_RefreshRunningStoryResources evt)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					Log.LogError((string)("[Story] RefreshRunningStoryResources: 无可重载剧情，LogicID={0}"), (evt.LogicID));
					return (byte)(0) != 0;
				case 1:
					Log.LogError((string)("[Story] RefreshRunningStoryResources: StoryComponent 未找到"));
					return (byte)(0) != 0;
				case 3:
					if (StoryList.Count == 0)
					{
						goto IL_00c6;
					}
					num = 5;
					break;
				case 0:
					StoryList = ((StoryComponent)(storyComp)).GetStoryListFormLogicId((evt.LogicID));
					if (StoryList != null)
					{
						num = 3;
						break;
					}
					goto IL_00c6;
				default:
				{
					Scene scene2 = ((Entity)(scene)).ClientScene();
					storyComp = ((Entity)(scene2)).GetComponent<StoryComponent>();
					num = ((storyComp == null) ? 1 : 0);
					break;
				}
				case 5:
					{
						reusedArgs = new LogicStartArgs(evt.LogicID, (ESystemType)(0), ExprUtility.Multiply((-1691519837), (0)), 0, null, null, null, null, null, (byte)(0) != 0);
						return (byte)(1) != 0;
					}
					IL_00c6:
					num = 4;
					break;
				}
			}
		}

		protected override LoadingOptions GetLoadingOptions(Scene scene, Evt_RefreshRunningStoryResources evt)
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
						Level = 2,
						DisableWaitHide = ((byte)(1) != 0)
					};
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<LoadDependentResources2>d__8))]
		protected unsafe override ETTask LoadDependentResources2(Scene scene, Evt_RefreshRunningStoryResources a)
		{
			<LoadDependentResources2>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(RefreshRunningStoryResourcesEvent.<LoadDependentResources2>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadDependentResources3>d__9))]
		protected unsafe override ETTask LoadDependentResources3(Scene scene, Evt_RefreshRunningStoryResources a)
		{
			<LoadDependentResources3>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(RefreshRunningStoryResourcesEvent.<LoadDependentResources3>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Run>d__10))]
		protected unsafe override ETTask Run(Scene scene, Evt_RefreshRunningStoryResources evt)
		{
			<Run>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(RefreshRunningStoryResourcesEvent.<Run>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
