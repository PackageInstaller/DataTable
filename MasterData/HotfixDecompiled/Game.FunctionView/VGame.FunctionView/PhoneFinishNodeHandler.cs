namespace VGame.FunctionView
{
	public class PhoneFinishNodeHandler : AExecTriggerNodeHandler<PhoneFinishNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Flow flow;

			public PhoneFinishNode node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 8 : 9);
					Graph graph = default;
					ETTask eTTask = default;
					StoryComponent storyComponent5 = default;
					int num10 = default;
					int num11 = default;
					TriggerGraph triggerGraph = default;
					bool flag = default;
					int num7 = default;
					StoryComponent storyComponent = default;
					Story story = default;
					int num4 = default;
					StoryComponent storyComponent3 = default;
					while (true)
					{
						int num8;
						StoryComponent storyComponent2;
						int num3;
						int num5;
						switch (num2)
						{
						case 1:
							graph = ((Graph)(graph)).parentGraph;
							goto IL_01a0;
						case 6:
							num2 = ((!(graph is Macro)) ? 12 : 1);
							continue;
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((254027473));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_022a;
						}
						case 2:
							((StoryComponent)(storyComponent5)).SetPhoneStoryStatus((num10), (EPhoneStoryStatus)(num11));
							goto IL_009c;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							num8 = 0;
							goto IL_0346;
						case 12:
							triggerGraph = graph as TriggerGraph;
							num2 = ((triggerGraph != null) ? 4 : 14);
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_022a;
						case 7:
						{
							Graph graph2 = graph;
							int num9 = 1;
							TraceRt.ViewEnter((ExprUtility.Xor((1539307274), (1535033803))));
							((Graph)(graph2)).Stop((((byte)num9)) != 0);
							TraceRt.ViewExit();
							goto end_IL_0030;
						}
						case 4:
							num8 = (triggerGraph.SilentPhoneMsg ? 1 : 0);
							goto IL_0346;
						case 5:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((55723788));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (default));
							TraceRt.ViewExit();
							if (flag)
							{
								num2 = 7;
								continue;
							}
							goto end_IL_0030;
						}
						case 15:
							flag = (byte)num7 != 0;
							if (storyComponent != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_009c;
						case 10:
						{
							StoryComponent storyComponent4 = storyComponent;
							int num6 = ((Story)(story)).StoryId;
							if (!flag)
							{
								num4 = num6;
								storyComponent3 = storyComponent4;
								num2 = 0;
							}
							else
							{
								num4 = num6;
								storyComponent3 = storyComponent4;
								num2 = 11;
							}
							continue;
						}
						case 11:
							storyComponent2 = storyComponent3;
							num3 = num4;
							num5 = 4;
							break;
						case 0:
							storyComponent2 = storyComponent3;
							num3 = num4;
							num5 = 3;
							break;
						case 13:
							{
								((ETTask)(eTTask)).GetResult();
								storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
								story = ((Node)(((Flow*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref flow)))->node)).GraphAgent<Story>();
								graph = ((Node)(node)).graph;
								goto IL_01a0;
							}
							IL_009c:
							num2 = 5;
							continue;
							IL_01a0:
							num2 = 6;
							continue;
							IL_022a:
							num2 = 13;
							continue;
							IL_0346:
							num7 = num8;
							num2 = 15;
							continue;
						}
						num11 = num5;
						num10 = num3;
						storyComponent5 = storyComponent2;
						num2 = 2;
						continue;
						end_IL_0030:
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
		private struct <Prepare>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PhoneFinishNode node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ed;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00ed;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (((FlowNode)(node)).isPreparing ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
								break;
							}
							IL_00ed:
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

		protected override bool RegisterDefaultOutput => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		[AsyncStateMachine(typeof(<Prepare>d__2))]
		public unsafe override ETTask<bool> Prepare(Flow flow, PhoneFinishNode node)
		{
			<Prepare>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PhoneFinishNodeHandler.<Prepare>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, PhoneFinishNode node)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PhoneFinishNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
