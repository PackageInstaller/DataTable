namespace VGame.FunctionView
{
	public class CancelNightHealthCharacterNodeHandler : AFlowNodeHandler<CancelNightHealthCharacterNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Flow flow;

			private unsafe void MoveNext()
			{
				try
				{
					int num = 2;
					CancelNightHealthCharacterNode cancelNightHealthCharacterNode3 = default;
					IStoryDataProvider storyDataProvider = default;
					CancelNightHealthCharacterNode cancelNightHealthCharacterNode = default;
					while (true)
					{
						CancelNightHealthCharacterNode cancelNightHealthCharacterNode2;
						switch (num)
						{
						case 0:
							cancelNightHealthCharacterNode2 = cancelNightHealthCharacterNode3;
							goto IL_00ab;
						default:
						{
							CancelNightHealthCharacterNode obj = ((Flow*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this.flow)))->node as CancelNightHealthCharacterNode;
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							IStoryDataProvider storyDataProvider2 = StoryComponentSystem.GetStoryDataProvider();
							if (storyDataProvider2 == null)
							{
								storyDataProvider = storyDataProvider2;
								cancelNightHealthCharacterNode3 = obj;
								num = 0;
							}
							else
							{
								storyDataProvider = storyDataProvider2;
								cancelNightHealthCharacterNode3 = obj;
								num = 1;
							}
							continue;
						}
						case 1:
							cancelNightHealthCharacterNode2 = cancelNightHealthCharacterNode3;
							((IStoryDataProvider)(storyDataProvider)).SetNightHealingCharacterIP((IPCharacterEnum)(0));
							goto IL_00ab;
						case 3:
							{
								FlowOutput output = cancelNightHealthCharacterNode.output;
								Flow flow = this.flow;
								TraceRt.ViewEnter((ExprUtility.Xor((-519286229), (-247779997))));
								((FlowOutput)(output)).Call((flow));
								TraceRt.ViewExit();
								break;
							}
							IL_00ab:
							cancelNightHealthCharacterNode = cancelNightHealthCharacterNode2;
							num = 3;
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

		public override void RegisterPorts(CancelNightHealthCharacterNode flowNode)
		{
			TraceRt.ViewEnter((ExprUtility.Xor((1586532396), (1159705663))));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((215453698));
			FlowInput input = ((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
			flowNode.input = input;
		}

		private void Exec(Flow flow)
		{
			((ETTask)(((CancelNightHealthCharacterNodeHandler)(this)).ExecAsync((flow)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__2))]
		private unsafe ETTask ExecAsync(Flow flow)
		{
			<ExecAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CancelNightHealthCharacterNodeHandler.<ExecAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
