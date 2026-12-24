namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class StoryServerCmdNodeHandlerBase<T> : AExecTriggerNodeHandler<T> where T : StoryCmdNodeBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public T node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				bool flag;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					((ETTask)(awaiter)).GetResult();
					if (!((FlowNode)(node)).isPreparing)
					{
						flag = (byte)(1) != 0;
					}
					else
					{
						FlowOutput output = node.output;
						Flow flow = this.flow;
						TraceRt.ViewEnter((156317250));
						((FlowOutput)(output)).Call((flow));
						TraceRt.ViewExit();
						flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
				catch (Exception ex)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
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

		[AsyncStateMachine(typeof(StoryServerCmdNodeHandlerBase<>.<Prepare>d__0))]
		public unsafe override ETTask<bool> Prepare(Flow flow, T node)
		{
			<Prepare>d__0 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.flow = flow;
			stateMachine.node = node;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&stateMachine.<>t__builder)))->Task;
		}
	}
}
