namespace VGame.Function.NewbieGuide
{
	public static class GuideTriggerService
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<int, bool> <>9__13_0;

			internal void <RunPreviewAsync>b__13_0(int id, bool success)
			{
				_previewRunning = (byte)(0) != 0;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RunPreviewAsync>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideTriggerScheduler scheduler;

			public int guideId;

			private GuideGraphRunner<GuideFlowGraph> <flowRunner>5__2;

			private int <generation>5__3;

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
							int num2 = ((num == 0) ? 0 : 3);
							ETTask eTTask = default;
							NewbieGuideComponent newbieGuideComponent = default;
							Scene scene2 = default;
							object obj = default;
							GuideFlowRunner guideFlowRunner = default;
							int num3 = default;
							Action<int, bool> action = default;
							while (true)
							{
								object obj2;
								GuideFlowRunner guideFlowRunner2;
								int num4;
								Action<int, bool> action2;
								switch (num2)
								{
								case 11:
									eTTask = ((ETTask)(((NewbieGuideComponent)(newbieGuideComponent)).PreloadGuideGraphResourcesAsync((guideId)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_00cd;
								default:
								{
									Scene scene = SceneUtil.FirstClientScene();
									if (scene == null)
									{
										scene2 = scene;
										num2 = 9;
									}
									else
									{
										scene2 = scene;
										num2 = 10;
									}
									continue;
								}
								case 9:
									obj2 = null;
									goto IL_0293;
								case 7:
									_previewRunning = (byte)(0) != 0;
									break;
								case 2:
									((ETTask)(eTTask)).GetResult();
									goto IL_026b;
								case 6:
									newbieGuideComponent = (NewbieGuideComponent)obj;
									<flowRunner>5__2 = ((GuideFlowRunner)(((GuideTriggerScheduler)(scheduler)).FlowRunner)).Runner;
									<generation>5__3 = ((GuideGraphRunner<GuideFlowGraph>)(<flowRunner>5__2)).Generation;
									if (newbieGuideComponent != null)
									{
										num2 = 11;
										continue;
									}
									goto IL_026b;
								case 0:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00cd;
								case 1:
									guideFlowRunner2 = guideFlowRunner;
									num4 = num3;
									action2 = (<>c.<>9__13_0 = (int id, bool success) =>
									{
										_previewRunning = (byte)(0) != 0;
									});
									goto IL_02b3;
								case 12:
									guideFlowRunner2 = ((GuideTriggerScheduler)(scheduler)).FlowRunner;
									num4 = guideId;
									action2 = <>c.<>9__13_0;
									if (action2 == null)
									{
										action = action2;
										num3 = num4;
										guideFlowRunner = guideFlowRunner2;
										num2 = 1;
										continue;
									}
									goto IL_02b3;
								case 10:
									obj2 = ((Entity)(scene2)).GetComponent<NewbieGuideComponent>();
									goto IL_0293;
								case 5:
									num2 = (((GuideGraphRunner<GuideFlowGraph>)(<flowRunner>5__2)).IsGenerationCurrent((<generation>5__3)) ? 12 : 7);
									continue;
								case 4:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 8:
									{
										((GuideFlowRunner)(guideFlowRunner)).RunFromStart((num3), (Action<int, bool>)(action));
										<flowRunner>5__2 = null;
										break;
									}
									IL_0293:
									obj = obj2;
									num2 = 6;
									continue;
									IL_02b3:
									action = action2;
									num3 = num4;
									guideFlowRunner = guideFlowRunner2;
									num2 = 8;
									continue;
									IL_00cd:
									num2 = 2;
									continue;
									IL_026b:
									num2 = 5;
									continue;
								}
								break;
							}
						}
						catch (Exception)
						{
							switch (0)
							{
							default:
								_previewRunning = (byte)(0) != 0;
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

		private static GuideTriggerScheduler _scheduler;

		private static bool _previewRunning;

		public static GuideTriggerScheduler Scheduler
		{
			get
			{
				int num = 0;
				GuideTriggerScheduler result = default;
				while (true)
				{
					GuideTriggerScheduler guideTriggerScheduler;
					switch (num)
					{
					case 2:
						guideTriggerScheduler = GuideTriggerService.EnsureScheduler();
						goto IL_0043;
					default:
						guideTriggerScheduler = _scheduler;
						if (guideTriggerScheduler == null)
						{
							result = guideTriggerScheduler;
							num = 2;
							break;
						}
						goto IL_0043;
					case 1:
						{
							return result;
						}
						IL_0043:
						result = guideTriggerScheduler;
						num = 1;
						break;
					}
				}
			}
		}

		public static bool IsAnyGuideExecuting => ((GuideFlowRunner)(((GuideTriggerScheduler)(GuideTriggerService.Scheduler)).FlowRunner)).IsRunning;

		public static bool IsGuideRunning => ((GuideFlowRunner)(((GuideTriggerScheduler)(GuideTriggerService.Scheduler)).FlowRunner)).IsRunning;

		public static int RunningGuideId
		{
			get
			{
				int num = 1;
				GuideFlowGraph guideFlowGraph = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return 0;
					case 0:
						return guideFlowGraph.GuideId;
					}
					GuideFlowGraph runningGraph = ((GuideFlowRunner)(((GuideTriggerScheduler)(GuideTriggerService.Scheduler)).FlowRunner)).Runner.RunningGraph;
					if (runningGraph == null)
					{
						guideFlowGraph = runningGraph;
						num = 2;
					}
					else
					{
						guideFlowGraph = runningGraph;
						num = 0;
					}
				}
			}
		}

		public static bool IsPreviewRunning => _previewRunning;

		public static bool RunPreview(int guideId)
		{
			GuideTriggerScheduler guideTriggerScheduler = default;
						goto __obf_state_188_default;
			__obf_state_188_1:
				if (((GuideFlowRunner)(((GuideTriggerScheduler)(guideTriggerScheduler)).FlowRunner)).IsRunning)
				{
					goto IL_006f;
				}
				goto __obf_state_188_2;
			__obf_state_188_0:
				return (byte)(0) != 0;
			__obf_state_188_default:
				guideTriggerScheduler = GuideTriggerService.Scheduler;
				if (!_previewRunning)
				{
					goto __obf_state_188_1;
				}
				goto IL_006f;
			__obf_state_188_2:
				{
					_previewRunning = (byte)(1) != 0;
					((ETTask)(GuideTriggerService.RunPreviewAsync((GuideTriggerScheduler)(guideTriggerScheduler), (guideId)))).Coroutine();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_006f:
				goto __obf_state_188_0;


		}

		[AsyncStateMachine(typeof(<RunPreviewAsync>d__13))]
		private unsafe static ETTask RunPreviewAsync(GuideTriggerScheduler scheduler, int guideId)
		{
			<RunPreviewAsync>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scheduler = scheduler;
			obj.guideId = guideId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideTriggerService.<RunPreviewAsync>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static GuideTriggerScheduler EnsureScheduler()
		{
			if (_scheduler == null)
			{
				switch (0)
				{
				}
				_scheduler = new GuideTriggerScheduler();
				((GuideTriggerScheduler)(_scheduler)).RebuildIndex();
			}
			return _scheduler;
		}

		public static void ForceResetAll()
		{
			int num = 0;
			GuideTriggerScheduler scheduler = default;
			while (true)
			{
				switch (num)
				{
				default:
					scheduler = _scheduler;
					num = ((scheduler == null) ? 1 : 2);
					break;
				case 1:
					_previewRunning = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 2:
					((GuideTriggerScheduler)(scheduler)).BumpResetVersion();
					((GuideGraphRunner<GuideConditionGraph>)(((GuideConditionGraphRunner)(((GuideTriggerScheduler)(scheduler)).ConditionRunner)).Runner)).ForceStop();
					((GuideGraphRunner<GuideFlowGraph>)(((GuideFlowRunner)(((GuideTriggerScheduler)(scheduler)).FlowRunner)).Runner)).ForceStop();
					GuideTriggerService.Reset();
					return;
				}
			}
		}

		public static void Reset()
		{
			int num = 1;
			GuideTriggerScheduler guideTriggerScheduler = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((GuideTriggerScheduler)(guideTriggerScheduler)).Reset();
					return;
				}
				_previewRunning = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				GuideTriggerScheduler scheduler = _scheduler;
				if (scheduler == null)
				{
					guideTriggerScheduler = scheduler;
					num = 0;
				}
				else
				{
					guideTriggerScheduler = scheduler;
					num = 2;
				}
			}
		}

		public static void Dispose()
		{
			_previewRunning = (byte)(0) != 0;
			_scheduler = null;
		}
	}
}
