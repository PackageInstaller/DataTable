namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class ATriggerNodeHandler<T> : ATriggerNodeHandler where T : TriggerNode
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					flag = (byte)(1) != 0;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ATriggerNodeHandler<T> <>4__this;

			public Flow flow;

			public FlowNode flowNode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				ATriggerNodeHandler<T> aTriggerNodeHandler = <>4__this;
				bool flag;
				try
				{
					ETTask<bool> awaiter;
					if (num != 0)
					{
						awaiter = ((ETTask<bool>)(aTriggerNodeHandler.Prepare(flow, flowNode as T))).GetAwaiter();
						if (!((ETTask<bool>)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 0);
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
					flag = ((ETTask<bool>)(awaiter)).GetResult();
				}
				catch (Exception ex)
				{
					<>1__state = -2;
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

		public abstract void RegisterPorts(T flowNode);

		public override void RegisterPorts(FlowNode flowNodeBase)
		{
			RegisterPorts(flowNodeBase as T);
		}

		public virtual void OnPostGraphStarted(T flowNode)
		{
		}

		public override void OnPostGraphStarted(Node nodeBase)
		{
			OnPostGraphStarted(nodeBase as T);
		}

		public virtual void OnGraphStarted(T flowNode)
		{
		}

		public override void OnGraphStarted(Node nodeBase)
		{
			OnGraphStarted(nodeBase as T);
		}

		public virtual void OnGraphStoped(T flowNode)
		{
		}

		public override void OnGraphStoped(Node nodeBase)
		{
			OnGraphStoped(nodeBase as T);
		}

		public virtual void OnNodeSkiped(T flowNode, TriggerNode nextNode = null)
		{
		}

		public override void OnNodeSkiped(TriggerNode nodeBase, TriggerNode nextNode = null)
		{
			OnNodeSkiped(nodeBase as T, nextNode);
		}

		public virtual FlowNode GetSimulatedNextNode(T flowNode)
		{
			return ((ATriggerNodeHandler)(this)).DefaultSimulatedNextNode((FlowNode)(flowNode));
		}

		public override FlowNode GetSimulatedNextNode(TriggerNode nodeBase)
		{
			return GetSimulatedNextNode(nodeBase as T);
		}

		public virtual void OnNodePreload(T flowNode, List<string> lstRes)
		{
			if (flowNode is IResCollector resCollector)
			{
				((IResCollector)(resCollector)).GatherResources((List<string>)(lstRes));
			}
		}

		public override void OnNodePreload(TriggerNode nodeBase, List<string> lstRes)
		{
			OnNodePreload(nodeBase as T, lstRes);
		}

		public virtual void OnGraphPrepareStart(T flowNode)
		{
		}

		public override void OnGraphPrepareStart(Node nodeBase)
		{
			OnGraphPrepareStart(nodeBase as T);
		}

		public virtual void OnGraphPrepareFinish(T flowNode)
		{
		}

		public override void OnGraphPrepareFinish(Node nodeBase)
		{
			OnGraphPrepareFinish(nodeBase as T);
		}

		[AsyncStateMachine(typeof(ATriggerNodeHandler<>.<Prepare>d__18))]
		public unsafe virtual ETTask<bool> Prepare(Flow flow, T node)
		{
			<Prepare>d__18 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(ATriggerNodeHandler<>.<Prepare>d__19))]
		public unsafe override ETTask<bool> Prepare(Flow flow, FlowNode flowNode)
		{
			<Prepare>d__19 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.flow = flow;
			stateMachine.flowNode = flowNode;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&stateMachine.<>t__builder)))->Task;
		}
	}
}
