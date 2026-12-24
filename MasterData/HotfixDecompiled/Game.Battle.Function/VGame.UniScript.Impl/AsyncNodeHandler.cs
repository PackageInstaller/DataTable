namespace VGame.UniScript.Impl
{
	public abstract class AsyncNodeHandler<T> : AFlowNodeHandler<T> where T : AsyncNode
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Begin>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AsyncNodeHandler<T> <>4__this;

			public T flowNode;

			public Flow f;

			public AsyncNode.Flag cancel;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				AsyncNodeHandler<T> asyncNodeHandler = <>4__this;
				try
				{
					ETTask<bool> awaiter;
					if (num != 0)
					{
						awaiter = ((ETTask<bool>)(asyncNodeHandler.Invoke(flowNode, f, cancel))).GetAwaiter();
						if (!((ETTask<bool>)(awaiter)).IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					if (!((ETTask<bool>)(awaiter)).GetResult())
					{
						asyncNodeHandler.OnCancel(flowNode, f);
					}
					else
					{
						asyncNodeHandler.OnEnd(flowNode, f);
					}
				}
				catch (Exception ex)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Invoke>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private unsafe void MoveNext()
			{
				bool flag;
				try
				{
					flag = (byte)(0) != 0;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public override void RegisterPorts(T flowNode)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((2107286475), (-2093491939))));
			}
			T val = flowNode;
			FlowOutput flowOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("End: 结束后执行"), (string)("end"));
			if (TraceRt.On)
			{
				TraceRt.WO((flowOutput), (ExprUtility.Multiply((-695779869), (-1430714605))));
			}
			val.End = flowOutput;
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((151798489));
				}
				if (((FlowNode)(flowNode)).isPreparing)
				{
					((ETTask<bool>)(((FlowNode)(flowNode)).PrepareNode((f)))).Coroutine();
					OnEnd(flowNode, f);
				}
				else
				{
					if (flowNode.Cancel != null)
					{
						((AsyncNode.Flag)(flowNode.Cancel)).SetCancel((AsyncNode)(flowNode), (f));
						T val2 = flowNode;
						if (TraceRt.On)
						{
							TraceRt.WO((null), (504114606));
						}
						val2.Cancel = null;
					}
					T val3 = flowNode;
					AsyncNode.Flag flag = new AsyncNode.Flag(((Node)(flowNode)).graph.cancellationToken);
					Action<AsyncNode, Flow> action = OnCancel;
					if (TraceRt.On)
					{
						TraceRt.WO((action), (70476163));
					}
					flag.OnCancel = action;
					if (TraceRt.On)
					{
						TraceRt.WO((flag), (227410965));
					}
					val3.Cancel = flag;
					((ETTask)(Begin(flowNode, f, flowNode.Cancel))).Coroutine();
				}
			})), (string)(""));
		}

		[AsyncStateMachine(typeof(AsyncNodeHandler<>.<Begin>d__1))]
		private unsafe ETTask Begin(T flowNode, Flow f, AsyncNode.Flag cancel)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((250442554));
			}
			<Begin>d__1 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.flowNode = flowNode;
			stateMachine.f = f;
			stateMachine.cancel = cancel;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(AsyncNodeHandler<>.<Invoke>d__2))]
		protected unsafe virtual ETTask<bool> Invoke(T flowNode, Flow f, AsyncNode.Flag cancel)
		{
			<Invoke>d__2 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		protected virtual void OnEnd(T flowNode, Flow f)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((347226881));
			}
			((FlowOutput)(flowNode.End)).Call((f));
		}

		protected void OnCancel(AsyncNode flowNode, Flow f)
		{
			OnCancel(flowNode as T, f);
		}

		protected virtual void OnCancel(T flowNode, Flow f)
		{
		}
	}
}
