namespace VGame.FunctionView.NewbieGuide
{
	public class GuideFlowStartNodeHandler : AGuideFlowNodeHandler<GuideFlowStartNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ExecAsync>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncVoidMethodBuilder <>t__builder;

				public <>c__DisplayClass0_0 <>4__this;

				private object <>u__1;

				private void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass0_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 2 : 3);
						ETTask awaiter = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							case 3:
								awaiter = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00ec;
							default:
								awaiter = ((ETTask)(((AGuideFlowNodeHandler<GuideFlowStartNode>)(obj.<>4__this)).CompleteAsync((obj.flow), (GuideFlowStartNode)(obj.node)))).GetAwaiter();
								if (!((ETTask)(awaiter)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00ec;
							case 1:
								{
									((ETTask)(awaiter)).GetResult();
									break;
								}
								IL_00ec:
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
						Exception exception = ex;
						<>1__state = -2;
						<>t__builder.SetException(exception);
						return;
					}
					switch (0)
					{
					}
					<>1__state = -2;
					<>t__builder.SetResult();
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				[DebuggerHidden]
				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					<>t__builder.SetStateMachine(stateMachine);
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public GuideFlowStartNodeHandler <>4__this;

			public Flow flow;

			public GuideFlowStartNode node;

			[AsyncStateMachine(typeof(<<ExecAsync>b__0>d))]
			internal void <ExecAsync>b__0()
			{
				<<ExecAsync>b__0>d stateMachine = default;
				stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
				stateMachine.<>4__this = this;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideFlowStartNodeHandler <>4__this;

			public Flow flow;

			public GuideFlowStartNode node;

			private unsafe void MoveNext()
			{
				try
				{
					int num = 1;
					<>c__DisplayClass0_0 obj5 = default;
					GuideGraph guideGraph = default;
					<>c__DisplayClass0_0 obj2 = default;
					int num3 = default;
					while (true)
					{
						<>c__DisplayClass0_0 obj6;
						int num4;
						switch (num)
						{
						case 0:
							obj6 = obj5;
							num4 = guideGraph.GuideId;
							goto IL_00a9;
						case 3:
							obj6 = obj5;
							num4 = 0;
							goto IL_00a9;
						default:
						{
							<>c__DisplayClass0_0 obj3 = new <>c__DisplayClass0_0();
							obj3.<>4__this = <>4__this;
							obj3.flow = flow;
							obj3.node = node;
							GuideGraph obj4 = ((Node)(obj3.node)).graph as GuideGraph;
							if (obj4 == null)
							{
								guideGraph = obj4;
								obj5 = obj3;
								num = 3;
							}
							else
							{
								guideGraph = obj4;
								obj5 = obj3;
								num = 0;
							}
							continue;
						}
						case 2:
							{
								<>c__DisplayClass0_0 obj = obj2;
								int num2 = num3;
								System.Action completeCallback = [AsyncStateMachine(typeof(<>c__DisplayClass0_0.<<ExecAsync>b__0>d))] () =>
								{
									<>c__DisplayClass0_0.<<ExecAsync>b__0>d stateMachine = default;
									stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
									stateMachine.<>4__this = obj;
									stateMachine.<>1__state = -1;
									stateMachine.<>t__builder.Start(ref stateMachine);
								};
								((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideFlowStart
								{
									GuideId = num2,
									CompleteCallback = completeCallback
								}));
								Log.Info((string)(ZString.Format((string)("[新手引导] 流程图开始节点：已发布流程开始事件 guideId:{0}"), (num2))));
								break;
							}
							IL_00a9:
							num3 = num4;
							obj2 = obj6;
							num = 2;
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

		[AsyncStateMachine(typeof(<ExecAsync>d__0))]
		protected unsafe override ETTask ExecAsync(Flow flow, GuideFlowStartNode node)
		{
			<ExecAsync>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideFlowStartNodeHandler.<ExecAsync>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
