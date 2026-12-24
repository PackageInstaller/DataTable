namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class AExecTriggerNodeHandler<T> : ATriggerNodeHandler<T> where T : TriggerNode
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Process>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public T node;

			public Flow flow;

			public AExecTriggerNodeHandler<T> <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				AExecTriggerNodeHandler<T> aExecTriggerNodeHandler = <>4__this;
				try
				{
					ETTask<bool> awaiter;
					if (num != 0)
					{
						T val = node;
						Flow flow = this.flow;
						TraceRt.ViewEnter((ExprUtility.Xor((-366398979), (-165940649))));
						ETTask<bool> eTTask = ((FlowNode)(val)).PrepareNode((flow));
						TraceRt.ViewExit();
						awaiter = ((ETTask<bool>)(eTTask)).GetAwaiter();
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
					if (((ETTask<bool>)(awaiter)).GetResult())
					{
						StoryReviewSession reviewSessionIfPassThrough = aExecTriggerNodeHandler.GetReviewSessionIfPassThrough(node);
						if (reviewSessionIfPassThrough != null)
						{
							aExecTriggerNodeHandler.ReviewPassThrough(this.flow, node, reviewSessionIfPassThrough);
						}
						else
						{
							aExecTriggerNodeHandler.Exec(this.flow, node);
						}
					}
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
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

		protected virtual bool RegisterDefaultOutput => (byte)(1) != 0;

		public override void RegisterPorts(T flowNode)
		{
			if (RegisterDefaultOutput)
			{
				TraceRt.ViewEnter((244893609));
				FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
				TraceRt.ViewExit();
				flowNode.output = output;
			}
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((71120336));
			FlowInput input = ((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
			flowNode.input = input;
			RegisterCustomPorts(flowNode);
		}

		protected virtual void RegisterCustomPorts(T flowNode)
		{
		}

		private void Exec(Flow flow)
		{
			try
			{
				T node = CastNode(flow);
				((ETTask)(Process(flow, node))).Coroutine();
			}
			catch (Exception ex)
			{
				Log.Error((string)(ZString.Format((string)("[AExecTriggerNodeHandler]Exec err, msg:{0}"), (string)(ex.Message))));
			}
		}

		[AsyncStateMachine(typeof(AExecTriggerNodeHandler<>.<Process>d__5))]
		protected unsafe ETTask Process(Flow flow, T node)
		{
			<Process>d__5 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.flow = flow;
			stateMachine.node = node;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		private StoryReviewSession GetReviewSessionIfPassThrough(T node)
		{
			Story story = ((Node)(node)).GraphAgent<Story>();
			if (story == null || !((Story)(story)).IsReviewing)
			{
				return null;
			}
			if (node is IStoryServersCmdNode)
			{
				return ((Story)(story)).ReviewSession;
			}
			return null;
		}

		private void ReviewPassThrough(Flow flow, T node, StoryReviewSession session)
		{
			if (!((FlowNode)(node)).isPreparing)
			{
				if (node != null)
				{
					((StoryReviewSession)(session)).OnNodeVisited((((INodeIndex)(node)).NodeIndex));
				}
			}
			if (((StoryReviewSession)(session)).IsAdditionStory)
			{
				FlowOutput flowOutput = SelectAdditionStoryOutput(node);
				if (flowOutput != null)
				{
					TraceRt.ViewEnter((ExprUtility.Xor((-1796825366), (-1647728053))));
					((FlowOutput)(flowOutput)).Call((flow));
					TraceRt.ViewExit();
				}
				else
				{
					Log.Warning((string)(ZString.Format((string)("[AExecTriggerNodeHandler]背景剧情回顾透传节点无可推进输出端口，流程可能中断。node:{0}"), (string)(node.GetType().Name))));
				}
			}
			else
			{
				FlowOutput flowOutput2 = ((ATriggerNodeHandler)(this)).SelectReachableOutput((FlowNode)(node), (StoryReviewSession)(session));
				if (flowOutput2 != null)
				{
					TraceRt.ViewEnter((181636323));
					((FlowOutput)(flowOutput2)).Call((flow));
					TraceRt.ViewExit();
				}
				else
				{
					AbortReviewStoryOnUnreachable(node);
				}
			}
		}

		private void AbortReviewStoryOnUnreachable(T node)
		{
			Story story = ((Node)(node)).GraphAgent<Story>();
			int num = ((story != null) ? ((Story)(story)).StoryId : ExprUtility.Multiply((-1691519837), (0)));
			Log.LogInfo((string)(ZString.Format((string)("[AExecTriggerNodeHandler]回顾主剧情无法推进：节点无满足「已读且必经」的可达输出引脚，立刻结束剧情。storyId:{0} node:{1} nodeIndex:{2}"), (num), (string)(node.GetType().Name), ((node != null) ? ((INodeIndex)(node)).NodeIndex : -1))));
			if (story != null)
			{
				StoryComponent storyComponent = ((Entity)(story)).GetParent<StoryComponent>();
				if (storyComponent != null)
				{
					((StoryComponent)(storyComponent)).StopStoryForReviewAbort((Story)(story));
				}
			}
		}

		private FlowOutput SelectAdditionStoryOutput(T node)
		{
			if (node.output != null)
			{
				return node.output;
			}
			using (IEnumerator<FlowOutput> enumerator = ((FlowNode)(node)).GetOutputFlowPorts().GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
			}
			return null;
		}

		protected virtual void Exec(Flow flow, T node)
		{
			((ETTask)(ExecAsync(flow, node))).Coroutine();
		}

		protected virtual ETTask ExecAsync(Flow flow, T node)
		{
			return ETTask.CompletedTask;
		}

		private unsafe T CastNode(Flow flow)
		{
			if (((Flow*)((nint)(&flow)))->node is T result)
			{
				return result;
			}
			string text = ((((Flow*)((nint)(&flow)))->node != null) ? ((Flow*)((nint)(&flow)))->node.GetType().FullName : "null");
			throw new InvalidCastException(ZString.Format((string)("[{0}] flow.node 类型不匹配：期望 {1}，实际 {2}"), (string)(GetType().Name), (string)(typeof(T).FullName), (string)(text)));
		}
	}
}
