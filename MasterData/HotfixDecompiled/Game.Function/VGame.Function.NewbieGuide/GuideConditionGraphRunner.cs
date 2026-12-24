namespace VGame.Function.NewbieGuide
{
	public sealed class GuideConditionGraphRunner
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public Action<EGuideConditionResult> onResult;

			internal void <EvaluateAsync>b__0(bool success)
			{
				int num = 1;
				Action<EGuideConditionResult> action3 = default;
				Action<EGuideConditionResult> action = default;
				int obj = default;
				while (true)
				{
					Action<EGuideConditionResult> action2;
					int num2;
					switch (num)
					{
					case 0:
						action2 = action3;
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0062;
					case 3:
						action2 = action3;
						num2 = 2;
						goto IL_0062;
					case 2:
						{
							action((EGuideConditionResult)obj);
							return;
						}
						IL_0062:
						obj = num2;
						action = action2;
						num = 2;
						continue;
					}
					Action<EGuideConditionResult> action4 = onResult;
					if (!success)
					{
						action3 = action4;
						num = 3;
					}
					else
					{
						action3 = action4;
						num = 0;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EvaluateAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Action<EGuideConditionResult> onResult;

			public GuideConditionGraphRunner <>4__this;

			public int guideId;

			private <>c__DisplayClass4_0 <>8__1;

			private int <generation>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideConditionGraphRunner guideConditionGraphRunner = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 6);
					ETTask<GuideConditionGraph> eTTask = default;
					GuideConditionGraph guideConditionGraph = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask<GuideConditionGraph>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b5;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GuideConditionGraph>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							guideConditionGraph = ((ETTask<GuideConditionGraph>)(eTTask)).GetResult();
							if (((GuideGraphRunner<GuideConditionGraph>)(guideConditionGraphRunner._runner)).IsGenerationCurrent((<generation>5__2)))
							{
								num2 = ((guideConditionGraph != null) ? 2 : 1);
							}
							else
							{
								num2 = 4;
							}
							continue;
						default:
							<>8__1 = new <>c__DisplayClass4_0();
							<>8__1.onResult = onResult;
							<generation>5__2 = ((GuideGraphRunner<GuideConditionGraph>)(guideConditionGraphRunner._runner)).Generation;
							eTTask = ((ETTask<GuideConditionGraph>)(GuideConditionGraphRunner.LoadConditionGraphAsync((guideId)))).GetAwaiter();
							if (!((ETTask<GuideConditionGraph>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01b5;
						case 4:
							<>8__1.onResult((EGuideConditionResult)2);
							break;
						case 1:
							<>8__1.onResult((EGuideConditionResult)2);
							break;
						case 2:
							{
								((GuideGraphRunner<GuideConditionGraph>)(guideConditionGraphRunner._runner)).Run((GuideConditionGraph)(guideConditionGraph), (guideId), (Action<bool>)((Action<bool>)((bool success) =>
								{
									int num3 = 1;
									Action<EGuideConditionResult> action3 = default;
									Action<EGuideConditionResult> action = default;
									int obj = default;
									while (true)
									{
										Action<EGuideConditionResult> action4;
										int num4;
										switch (num3)
										{
										case 0:
											action4 = action3;
											num4 = ExprUtility.Xor((-2097817526), (-2097817525));
											goto IL_0062;
										case 3:
											action4 = action3;
											num4 = 2;
											goto IL_0062;
										default:
										{
											Action<EGuideConditionResult> action2 = <>8__1.onResult;
											if (!success)
											{
												action3 = action2;
												num3 = 3;
											}
											else
											{
												action3 = action2;
												num3 = 0;
											}
											break;
										}
										case 2:
											{
												action((EGuideConditionResult)obj);
												return;
											}
											IL_0062:
											obj = num4;
											action = action4;
											num3 = 2;
											break;
										}
									}
								})));
								break;
							}
							IL_01b5:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadConditionGraphAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GuideConditionGraph> <>t__builder;

			public int guideId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideConditionGraph guideConditionGraph;
				try
				{
					int num2 = ((num != 0) ? 5 : 7);
					ETTask<GuideConditionGraph> eTTask = default;
					NewbieGuideComponent newbieGuideComponent = default;
					Scene scene2 = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 4:
							eTTask = ((ETTask<GuideConditionGraph>)(((NewbieGuideComponent)(newbieGuideComponent)).LoadConditionGraphAsync((guideId)))).GetAwaiter();
							if (!((ETTask<GuideConditionGraph>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00f9;
						case 0:
							Log.Error((string)("[新手引导] LoadConditionGraphAsync: NewbieGuideComponent 不存在"));
							guideConditionGraph = null;
							break;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GuideConditionGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GuideConditionGraph>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							obj = ((Entity)(scene2)).GetComponent<NewbieGuideComponent>();
							goto IL_0195;
						case 7:
							eTTask = (ETTask<GuideConditionGraph>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f9;
						case 8:
							newbieGuideComponent = (NewbieGuideComponent)obj2;
							num2 = ((newbieGuideComponent != null) ? 4 : 0);
							continue;
						default:
						{
							Scene scene = SceneUtil.FirstClientScene();
							if (scene == null)
							{
								scene2 = scene;
								num2 = 1;
							}
							else
							{
								scene2 = scene;
								num2 = 2;
							}
							continue;
						}
						case 1:
							obj = null;
							goto IL_0195;
						case 3:
							{
								guideConditionGraph = ((ETTask<GuideConditionGraph>)(eTTask)).GetResult();
								break;
							}
							IL_00f9:
							num2 = 3;
							continue;
							IL_0195:
							obj2 = obj;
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
					((ETAsyncTaskMethodBuilder<GuideConditionGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<GuideConditionGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GuideConditionGraph)(guideConditionGraph));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GuideConditionGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly GuideGraphRunner<GuideConditionGraph> _runner = new GuideGraphRunner<GuideConditionGraph>();

		public GuideGraphRunner<GuideConditionGraph> Runner => _runner;

		public EGuideConditionResult Evaluate(int guideId, Action<EGuideConditionResult> onResult = null)
		{
			int num;
			if (onResult != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return (EGuideConditionResult)ExprUtility.Multiply((-1691519837), (0));
			}
			((ETTask)(((GuideConditionGraphRunner)(this)).EvaluateAsync((guideId), (Action<EGuideConditionResult>)(onResult)))).Coroutine();
			goto IL_0020;
		}

		[AsyncStateMachine(typeof(<EvaluateAsync>d__4))]
		private unsafe ETTask EvaluateAsync(int guideId, Action<EGuideConditionResult> onResult)
		{
			<EvaluateAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.guideId = guideId;
			obj.onResult = onResult;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideConditionGraphRunner.<EvaluateAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadConditionGraphAsync>d__5))]
		private unsafe static ETTask<GuideConditionGraph> LoadConditionGraphAsync(int guideId)
		{
			<LoadConditionGraphAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GuideConditionGraph>.Create();
			obj.guideId = guideId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GuideConditionGraph>*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideConditionGraphRunner.<LoadConditionGraphAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GuideConditionGraph>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
