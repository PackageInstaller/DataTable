namespace VGame.FunctionView
{
	public class BulletScreenCommentNodeHandler : AFlowNodeHandler<BulletScreenCommentNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					BulletScreenCommentNode bulletScreenCommentNode = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((ETTask)(eTTask)).GetResult();
							bulletScreenCommentNode = (BulletScreenCommentNode)((Flow*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this.flow)))->node;
							num2 = ((!((FlowNode)(bulletScreenCommentNode)).isPreparing) ? 7 : 6);
							continue;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00dd;
						case 3:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = "BulletScreenCommentsPanel"
							};
							TraceRt.ViewEnter((ExprUtility.Add((589445028), (-77940697))));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							goto IL_020a;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dd;
						case 7:
							num2 = (bulletScreenCommentNode.Open ? 5 : 3);
							continue;
						case 6:
						{
							FlowOutput output2 = bulletScreenCommentNode.output;
							Flow flow2 = this.flow;
							TraceRt.ViewEnter((171928126));
							((FlowOutput)(output2)).Call((flow2));
							TraceRt.ViewExit();
							break;
						}
						case 5:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<int, bool, bool, int> evt_ShowUIPanel = new Evt_ShowUIPanel<int, bool, bool, int>
							{
								PanelName = "BulletScreenCommentsPanel",
								p1 = bulletScreenCommentNode.BulletID,
								p2 = bulletScreenCommentNode.ShowBottom,
								p3 = bulletScreenCommentNode.ShowGiftBtn,
								p4 = bulletScreenCommentNode.TopOffsetY
							};
							TraceRt.ViewEnter((ExprUtility.Xor((844234518), (661400027))));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							goto IL_020a;
						}
						case 2:
							{
								FlowOutput output = bulletScreenCommentNode.output;
								Flow flow = this.flow;
								TraceRt.ViewEnter((293743037));
								((FlowOutput)(output)).Call((flow));
								TraceRt.ViewExit();
								break;
							}
							IL_00dd:
							num2 = 4;
							continue;
							IL_020a:
							num2 = 2;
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

		public override void RegisterPorts(BulletScreenCommentNode flowNode)
		{
			TraceRt.ViewEnter((426916344));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((406179529));
			FlowInput input = ((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
			flowNode.input = input;
		}

		private void Exec(Flow flow)
		{
			((ETTask)(((BulletScreenCommentNodeHandler)(this)).ExecAsync((flow)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__2))]
		private unsafe ETTask ExecAsync(Flow flow)
		{
			<ExecAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BulletScreenCommentNodeHandler.<ExecAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
