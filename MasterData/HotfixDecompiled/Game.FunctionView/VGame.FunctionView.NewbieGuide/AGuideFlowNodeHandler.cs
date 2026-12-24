namespace VGame.FunctionView.NewbieGuide
{
	public abstract class AGuideFlowNodeHandler<T> : AFlowNodeHandler<T> where T : GuideFlowNodeBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CompleteAsync>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AGuideFlowNodeHandler<T> <>4__this;

			public Flow flow;

			public T node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				AGuideFlowNodeHandler<T> aGuideFlowNodeHandler = <>4__this;
				try
				{
					ETTask<bool> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0113;
					}
					if (!GuideTriggerService.IsPreviewRunning)
					{
						if (node.IsCheckpoint && ((Node)(node)).graph is GuideGraph guideGraph && guideGraph.GuideId > 0)
						{
							awaiter = ((ETTask<bool>)(GuideTriggerScheduler.SaveFirstLockStoryModeFlag((guideGraph.GuideId), (node.CheckpointStepId), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(awaiter)).IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0113;
						}
						goto IL_011f;
					}
					aGuideFlowNodeHandler.CallOutput(flow, node);
					goto end_IL_000e;
					IL_0113:
					((ETTask<bool>)(awaiter)).GetResult();
					goto IL_011f;
					IL_011f:
					aGuideFlowNodeHandler.CallOutput(flow, node);
					end_IL_000e:;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <ExecAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AGuideFlowNodeHandler<T> <>4__this;

			public Flow flow;

			public T node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				AGuideFlowNodeHandler<T> aGuideFlowNodeHandler = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						if (num == (1))
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0110;
						}
						awaiter = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 0);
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
					awaiter = ((ETTask)(aGuideFlowNodeHandler.CompleteAsync(flow, node))).GetAwaiter();
					if (!((ETTask)(awaiter)).IsCompleted)
					{
						num = (<>1__state = 1);
						<>u__1 = awaiter;
						<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0110;
					IL_0110:
					((ETTask)(awaiter)).GetResult();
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsyncSafely>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AGuideFlowNodeHandler<T> <>4__this;

			public Flow flow;

			public T node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				AGuideFlowNodeHandler<T> aGuideFlowNodeHandler = <>4__this;
				try
				{
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							awaiter = ((ETTask)(aGuideFlowNodeHandler.ExecAsync(flow, node))).GetAwaiter();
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
					}
					catch (Exception ex)
					{
						T val = node;
						TraceRt.ViewEnter((ExprUtility.Multiply((-433848535), (1004696358))));
						string text = ((Node)(val)).name;
						TraceRt.ViewExit();
						Log.Error((string)(ZString.Format((string)("[新手引导] 节点执行异常，补发恢复并按失败终止图 节点:{0}({1}) 异常:{2}"), (string)(text), (string)(node.GetType().Name), (Exception)(ex))));
						aGuideFlowNodeHandler.PublishResume(node);
						Graph graph = ((Node)(node)).graph;
						if (graph != null)
						{
							int num2 = 0;
							TraceRt.ViewEnter((411613794));
							((Graph)(graph)).Stop((((byte)num2)) != 0);
							TraceRt.ViewExit();
						}
					}
				}
				catch (Exception ex2)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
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

		private bool _presentSuspended;

		protected virtual bool RegisterDefaultOutput => (byte)(1) != 0;

		protected virtual bool RegisterFailureOutput => (byte)(1) != 0;

		public override void RegisterPorts(T flowNode)
		{
			if (RegisterDefaultOutput)
			{
				T val = flowNode;
				T val2 = flowNode;
				TraceRt.ViewEnter((245909705));
				FlowOutput output = ((FlowNode)(val2)).AddFlowOutput((string)("Out"), (string)(""));
				TraceRt.ViewExit();
				val.output = output;
			}
			if (RegisterFailureOutput)
			{
				T val3 = flowNode;
				T val4 = flowNode;
				TraceRt.ViewEnter((161283925));
				FlowOutput failureOutput = ((FlowNode)(val4)).AddFlowOutput((string)("Failure"), (string)(""));
				TraceRt.ViewExit();
				val3.failureOutput = failureOutput;
			}
			T val5 = flowNode;
			T val6 = flowNode;
			FlowHandler flowHandler = (Flow f) =>
			{
				Exec(f, flowNode);
			};
			TraceRt.ViewEnter((1559466712 ^ 0x52C07667));
			FlowInput input = ((FlowNode)(val6)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
			val5.input = input;
			RegisterCustomPorts(flowNode);
		}

		protected virtual void RegisterCustomPorts(T flowNode)
		{
		}

		protected virtual void Exec(Flow flow, T node)
		{
			if (((Node)(node)).graph is GuideFlowGraph flowGraph && ShouldResumeSkip(flowGraph, node))
			{
				CallOutput(flow, node);
				return;
			}
			if (CheckFailure(node))
			{
				OnFailure(flow, node);
				return;
			}
			PublishSuspend(node);
			((ETTask)(ExecAsyncSafely(flow, node))).Coroutine();
		}

		[AsyncStateMachine(typeof(AGuideFlowNodeHandler<>.<ExecAsyncSafely>d__8))]
		private unsafe ETTask ExecAsyncSafely(Flow flow, T node)
		{
			<ExecAsyncSafely>d__8 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.flow = flow;
			stateMachine.node = node;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		private void PublishSuspend(T node)
		{
			_presentSuspended = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			int guideId = ((((Node)(node)).graph is GuideGraph guideGraph) ? guideGraph.GuideId : ExprUtility.Multiply((-1691519837), (0)));
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene scene = SceneUtil.FirstClientScene();
			Evt_GuidePresentSuspend evt_GuidePresentSuspend = new Evt_GuidePresentSuspend
			{
				GuideId = guideId
			};
			TraceRt.ViewEnter((501505533));
			string nodeName = ((Node)(node)).name;
			TraceRt.ViewExit();
			evt_GuidePresentSuspend.NodeName = nodeName;
			Evt_GuidePresentSuspend evt_GuidePresentSuspend2 = evt_GuidePresentSuspend;
			TraceRt.ViewEnter((0x53E4579E ^ 1308113035));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_GuidePresentSuspend2));
			TraceRt.ViewExit();
		}

		private void PublishResume(T node)
		{
			if (_presentSuspended)
			{
				_presentSuspended = (byte)(0) != 0;
				int guideId = ((((Node)(node)).graph is GuideGraph guideGraph) ? guideGraph.GuideId : (0));
				ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
				Scene scene = SceneUtil.FirstClientScene();
				Evt_GuidePresentResume evt_GuidePresentResume = new Evt_GuidePresentResume
				{
					GuideId = guideId
				};
				TraceRt.ViewEnter((327340412));
				string nodeName = ((Node)(node)).name;
				TraceRt.ViewExit();
				evt_GuidePresentResume.NodeName = nodeName;
				Evt_GuidePresentResume evt_GuidePresentResume2 = evt_GuidePresentResume;
				TraceRt.ViewEnter((468191234));
				((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_GuidePresentResume2));
				TraceRt.ViewExit();
			}
		}

		private static bool ShouldResumeSkip(GuideFlowGraph flowGraph, GuideFlowNodeBase node)
		{
			if (flowGraph.StartNodeId == 0)
			{
				return (byte)(0) != 0;
			}
			if (((Node)(node)).ID == flowGraph.StartNodeId)
			{
				flowGraph.StartNodeId = 0;
			}
			return (byte)(1) != 0;
		}

		protected virtual bool CheckFailure(T node)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected virtual void OnFailure(Flow flow, T node)
		{
			CallFailure(flow, node);
		}

		protected void CallFailure(Flow flow, T node)
		{
			PublishResume(node);
			FlowOutput failureOutput = node.failureOutput;
			object obj;
			if (failureOutput == null)
			{
				obj = null;
			}
			else
			{
				TraceRt.ViewEnter((518596667));
				obj = ((Port)(failureOutput)).GetFirstOutputConnection();
				TraceRt.ViewExit();
			}
			if (obj != null)
			{
				FlowOutput failureOutput2 = node.failureOutput;
				TraceRt.ViewEnter((357252697));
				((FlowOutput)(failureOutput2)).Call((flow));
				TraceRt.ViewExit();
				return;
			}
			TraceRt.ViewEnter((315901553));
			string text = ((Node)(node)).name;
			TraceRt.ViewExit();
			Log.LogInfo((string)(ZString.Format((string)("[新手引导] 节点失败且失败引脚未连线，结束图执行(按失败) 节点:{0}"), (string)(text))));
			Graph graph = ((Node)(node)).graph;
			int num = 0;
			TraceRt.ViewEnter((236751850));
			((Graph)(graph)).Stop((((byte)num)) != 0);
			TraceRt.ViewExit();
		}

		protected void CallOutput(Flow flow, T node)
		{
			CallPort(flow, node, node.output);
		}

		protected void CallPort(Flow flow, T node, FlowOutput port)
		{
			PublishResume(node);
			object obj;
			if (port == null)
			{
				obj = null;
			}
			else
			{
				TraceRt.ViewEnter((234561534));
				obj = ((Port)(port)).GetFirstOutputConnection();
				TraceRt.ViewExit();
			}
			if (obj != null)
			{
				TraceRt.ViewEnter((110511166));
				((FlowOutput)(port)).Call((flow));
				TraceRt.ViewExit();
				return;
			}
			string obj2 = ((port != null) ? ((Port)(port)).name : null) ?? "无";
			TraceRt.ViewEnter((390016233));
			string text = ((Node)(node)).name;
			TraceRt.ViewExit();
			Log.LogInfo((string)(ZString.Format((string)("[新手引导] 节点输出({0})引脚未连接，视为执行失败停止图(success=false) 节点:{1}({2})"), (string)(obj2), (string)(text), (string)(node.GetType().Name))));
			Graph graph = ((Node)(node)).graph;
			if (graph != null)
			{
				int num = 0;
				TraceRt.ViewEnter((ExprUtility.Xor((-1352598178), (-1592182133))));
				((Graph)(graph)).Stop((((byte)num)) != 0);
				TraceRt.ViewExit();
			}
		}

		[AsyncStateMachine(typeof(AGuideFlowNodeHandler<>.<CompleteAsync>d__17))]
		protected unsafe ETTask CompleteAsync(Flow flow, T node)
		{
			<CompleteAsync>d__17 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.flow = flow;
			stateMachine.node = node;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(AGuideFlowNodeHandler<>.<ExecAsync>d__18))]
		protected unsafe virtual ETTask ExecAsync(Flow flow, T node)
		{
			<ExecAsync>d__18 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.flow = flow;
			stateMachine.node = node;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}
	}
}
