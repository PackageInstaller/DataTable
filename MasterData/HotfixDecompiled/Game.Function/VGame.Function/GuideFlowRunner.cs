namespace VGame.Function
{
	public sealed class GuideFlowRunner
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public Action<int, bool> onFinished;

			public int guideId;

			internal void <RunAsync>b__0(bool success)
			{
				int num = 1;
				Action<int, bool> action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 0:
						action(guideId, success);
						return;
					}
					Action<int, bool> action2 = onFinished;
					if (action2 == null)
					{
						action = action2;
						num = 2;
					}
					else
					{
						action = action2;
						num = 0;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadFlowGraphAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GuideFlowGraph> <>t__builder;

			public int guideId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideFlowGraph guideFlowGraph;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					Scene scene2 = default;
					ETTask<GuideFlowGraph> eTTask = default;
					NewbieGuideComponent newbieGuideComponent = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 5:
							obj = null;
							goto IL_019b;
						default:
						{
							Scene scene = SceneUtil.FirstClientScene();
							if (scene == null)
							{
								scene2 = scene;
								num2 = 5;
							}
							else
							{
								scene2 = scene;
								num2 = 8;
							}
							continue;
						}
						case 3:
							eTTask = (ETTask<GuideFlowGraph>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0167;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GuideFlowGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GuideFlowGraph>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							newbieGuideComponent = (NewbieGuideComponent)obj2;
							num2 = ((newbieGuideComponent == null) ? 6 : 2);
							continue;
						case 8:
							obj = ((Entity)(scene2)).GetComponent<NewbieGuideComponent>();
							goto IL_019b;
						case 2:
							eTTask = ((ETTask<GuideFlowGraph>)(((NewbieGuideComponent)(newbieGuideComponent)).LoadFlowGraphAsync((guideId)))).GetAwaiter();
							if (!((ETTask<GuideFlowGraph>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0167;
						case 6:
							Log.Error((string)("[新手引导] LoadFlowGraphAsync: NewbieGuideComponent 不存在"));
							guideFlowGraph = null;
							break;
						case 7:
							{
								guideFlowGraph = ((ETTask<GuideFlowGraph>)(eTTask)).GetResult();
								break;
							}
							IL_019b:
							obj2 = obj;
							num2 = 0;
							continue;
							IL_0167:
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
					((ETAsyncTaskMethodBuilder<GuideFlowGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<GuideFlowGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GuideFlowGraph)(guideFlowGraph));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GuideFlowGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RunAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Action<int, bool> onFinished;

			public int guideId;

			public GuideFlowRunner <>4__this;

			private <>c__DisplayClass7_0 <>8__1;

			public bool skipResume;

			public System.Action onWillStart;

			private int <generation>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideFlowRunner guideFlowRunner = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					System.Action action4 = default;
					ETTask<GuideFlowGraph> eTTask = default;
					GuideFlowGraph guideFlowGraph = default;
					Action<int, bool> action2 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
						{
							System.Action action3 = onWillStart;
							if (action3 == null)
							{
								action4 = action3;
								num2 = 7;
							}
							else
							{
								action4 = action3;
								num2 = 1;
							}
							continue;
						}
						case 7:
							num2 = 10;
							continue;
						case 12:
							if (!skipResume)
							{
								num2 = 6;
								continue;
							}
							goto IL_0077;
						case 4:
							break;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GuideFlowGraph>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							action4();
							goto case 7;
						case 6:
							GuideFlowRunner.SetupResume((GuideFlowGraph)(guideFlowGraph), (<>8__1.guideId));
							goto IL_0077;
						case 11:
							action2(<>8__1.guideId, (byte)(0) != 0);
							break;
						case 5:
							guideFlowGraph = ((ETTask<GuideFlowGraph>)(eTTask)).GetResult();
							num2 = (((GuideGraphRunner<GuideFlowGraph>)(guideFlowRunner._runner)).IsGenerationCurrent((<generation>5__2)) ? 12 : 9);
							continue;
						case 0:
							eTTask = (ETTask<GuideFlowGraph>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0160;
						case 9:
						{
							Action<int, bool> action = <>8__1.onFinished;
							if (action == null)
							{
								action2 = action;
								num2 = 4;
							}
							else
							{
								action2 = action;
								num2 = 11;
							}
							continue;
						}
						default:
							<>8__1 = new <>c__DisplayClass7_0();
							<>8__1.onFinished = onFinished;
							<>8__1.guideId = guideId;
							<generation>5__2 = ((GuideGraphRunner<GuideFlowGraph>)(guideFlowRunner._runner)).Generation;
							eTTask = ((ETTask<GuideFlowGraph>)(GuideFlowRunner.LoadFlowGraphAsync((<>8__1.guideId)))).GetAwaiter();
							if (!((ETTask<GuideFlowGraph>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0160;
						case 10:
							{
								((GuideGraphRunner<GuideFlowGraph>)(guideFlowRunner._runner)).Run((GuideFlowGraph)(guideFlowGraph), (<>8__1.guideId), (Action<bool>)((Action<bool>)((bool success) =>
								{
									int num3 = 1;
									Action<int, bool> action5 = default;
									while (true)
									{
										switch (num3)
										{
										default:
										{
											Action<int, bool> action6 = <>8__1.onFinished;
											if (action6 == null)
											{
												action5 = action6;
												num3 = 2;
											}
											else
											{
												action5 = action6;
												num3 = 0;
											}
											break;
										}
										case 2:
											return;
										case 0:
											action5(<>8__1.guideId, success);
											return;
										}
									}
								})));
								break;
							}
							IL_0160:
							num2 = 5;
							continue;
							IL_0077:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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

		private readonly GuideGraphRunner<GuideFlowGraph> _runner = new GuideGraphRunner<GuideFlowGraph>();

		public GuideGraphRunner<GuideFlowGraph> Runner => _runner;

		public bool IsRunning => ((GuideGraphRunner<GuideFlowGraph>)(_runner)).IsRunning;

		public void Run(int guideId, Action<int, bool> onFinished, System.Action onWillStart = null)
		{
			((ETTask)(((GuideFlowRunner)(this)).RunAsync((guideId), (Action<int, bool>)(onFinished), (((byte)(0))) != 0, (System.Action)(onWillStart)))).Coroutine();
		}

		public void RunFromStart(int guideId, Action<int, bool> onFinished)
		{
			((ETTask)(((GuideFlowRunner)(this)).RunAsync((guideId), (Action<int, bool>)(onFinished), (((byte)(1))) != 0, (System.Action)(null)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<RunAsync>d__7))]
		private unsafe ETTask RunAsync(int guideId, Action<int, bool> onFinished, bool skipResume, System.Action onWillStart)
		{
			<RunAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.guideId = guideId;
			obj.onFinished = onFinished;
			obj.skipResume = skipResume;
			obj.onWillStart = onWillStart;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideFlowRunner.<RunAsync>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SetupResume(GuideFlowGraph graph, int guideId)
		{
			if (graph == null)
			{
				return;
			}
			int num = 1;
			Scene scene2 = default;
			int num2 = default;
			NewbieGuideComponent newbieGuideComponent = default;
			object obj = default;
			Node current = default;
			GuideFlowNodeBase guideFlowNodeBase = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					obj2 = ((Entity)(scene2)).GetComponent<NewbieGuideComponent>();
					goto IL_00ea;
				default:
				{
					graph.StartNodeId = 0;
					Scene scene = SceneUtil.FirstClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 3;
					}
					else
					{
						scene2 = scene;
						num = 4;
					}
					break;
				}
				case 2:
					if (((Graph)(graph)).allNodes == null)
					{
						return;
					}
					num = 5;
					break;
				case 3:
					obj2 = null;
					goto IL_00ea;
				case 0:
					num2 = ((NewbieGuideComponent)(newbieGuideComponent)).GetNewbieGuideCurStepByID((guideId));
					if (num2 > 0)
					{
						num = 2;
						break;
					}
					return;
				case 6:
					newbieGuideComponent = (NewbieGuideComponent)obj;
					if (newbieGuideComponent == null)
					{
						return;
					}
					num = 0;
					break;
				case 5:
					{
						List<Node>.Enumerator enumerator = ((Graph)(graph)).allNodes.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										guideFlowNodeBase = current as GuideFlowNodeBase;
										if (guideFlowNodeBase != null)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										if (guideFlowNodeBase.IsCheckpoint)
										{
											num = 4;
											continue;
										}
										break;
									case 3:
										graph.StartNodeId = ((Node)(current)).ID;
										return;
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									case 4:
										if (guideFlowNodeBase.CheckpointStepId == num2)
										{
											num = 3;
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
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_00ea:
					obj = obj2;
					num = 6;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadFlowGraphAsync>d__9))]
		private unsafe static ETTask<GuideFlowGraph> LoadFlowGraphAsync(int guideId)
		{
			<LoadFlowGraphAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GuideFlowGraph>.Create();
			obj.guideId = guideId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GuideFlowGraph>*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideFlowRunner.<LoadFlowGraphAsync>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GuideFlowGraph>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
