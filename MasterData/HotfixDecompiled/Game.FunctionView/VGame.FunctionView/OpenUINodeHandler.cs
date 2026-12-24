namespace VGame.FunctionView
{
	public class OpenUINodeHandler : AExecTriggerNodeHandler<OpenUINode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public OpenUINode node;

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
					int num2 = ((num != 0) ? 12 : 20);
					ETTask eTTask = default;
					bool flag = default;
					int num4 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 6:
						{
							ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene3 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel evt_ShowUIPanel3 = new Evt_ShowUIPanel
							{
								PanelName = node.panelName
							};
							TraceRt.ViewEnter((119304356));
							((ET.EventSystem)(eventSystem4)).Publish((Scene)(clientScene3), (evt_ShowUIPanel3));
							TraceRt.ViewExit();
							goto IL_060c;
						}
						case 2:
							num3 = ((node.panelParam.Count > 0) ? 1 : 0);
							break;
						case 19:
						{
							FlowOutput output2 = node.output;
							Flow flow2 = this.flow;
							TraceRt.ViewEnter((123612000));
							((FlowOutput)(output2)).Call((flow2));
							TraceRt.ViewExit();
							if (!((FlowNode)(node)).isPreparing)
							{
								num2 = 13;
								continue;
							}
							goto end_IL_0030;
						}
						default:
							num2 = ((num != (1)) ? 7 : 3);
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0649;
						case 4:
							num2 = ((node.panelParam == null) ? 18 : 2);
							continue;
						case 5:
							flag = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ActiveSelf((string)(node.panelName));
							if (!((FlowNode)(node)).isPreparing)
							{
								num2 = 0;
								continue;
							}
							goto IL_0575;
						case 15:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<List<string>> evt_ShowUIPanel = new Evt_ShowUIPanel<List<string>>
							{
								PanelName = node.panelName,
								p1 = node.panelParam
							};
							TraceRt.ViewEnter((374508927));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							goto IL_060c;
						}
						case 22:
							DialogueUtil.TryCallPreCutToNodeExecution((AGlobalScriptBase)(node));
							goto end_IL_0030;
						case 7:
							num2 = ((!StoryReviewSkipPanels.ShouldSkip((Story)(((Node)(node)).GraphAgent<Story>()), (string)(node.panelName))) ? 5 : 16);
							continue;
						case 17:
						{
							ET.EventSystem eventSystem5 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene4 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<List<string>> evt_ShowUIPanel4 = new Evt_ShowUIPanel<List<string>>
							{
								PanelName = node.panelName,
								p1 = node.panelParam
							};
							TraceRt.ViewEnter((225047720));
							ETTask eTTask4 = ((ET.EventSystem)(eventSystem5)).PublishAsync((Scene)(clientScene4), (evt_ShowUIPanel4));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask4)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0600;
						}
						case 20:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0600;
						case 10:
						{
							bool flag2 = (byte)num4 != 0;
							if (node.waitOpen)
							{
								num2 = ((!flag2) ? 1 : 17);
							}
							else
							{
								num2 = ((!flag2) ? 6 : 15);
							}
							continue;
						}
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 21:
						{
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = ((Node)(node)).ClientScene();
							Evt_CloseTransitionUIPanels evt_CloseTransitionUIPanels = new Evt_CloseTransitionUIPanels
							{
								OpeningPanelName = node.panelName
							};
							TraceRt.ViewEnter((0x3CB36849 ^ 611152255));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem3)).PublishAsync((Scene)(scene), (evt_CloseTransitionUIPanels));
							TraceRt.ViewExit();
							((ETTask)(eTTask3)).Coroutine();
							goto IL_0575;
						}
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							DialogueUtil.TryCallPreCutToNodeExecution((AGlobalScriptBase)(node));
							goto end_IL_0030;
						case 1:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel evt_ShowUIPanel2 = new Evt_ShowUIPanel
							{
								PanelName = node.panelName
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((1132871335), (2074641660))));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(clientScene2), (evt_ShowUIPanel2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0649;
						}
						case 16:
						{
							FlowOutput output = node.output;
							Flow flow = this.flow;
							TraceRt.ViewEnter((134985272));
							((FlowOutput)(output)).Call((flow));
							TraceRt.ViewExit();
							if (!((FlowNode)(node)).isPreparing)
							{
								num2 = 22;
								continue;
							}
							goto end_IL_0030;
						}
						case 18:
							num3 = 0;
							break;
						case 0:
							if (node.reOpend || !flag)
							{
								num2 = 4;
								continue;
							}
							goto IL_0575;
						case 9:
							((ETTask)(eTTask)).GetResult();
							goto IL_060c;
						case 14:
							{
								((ETTask)(eTTask)).GetResult();
								goto IL_060c;
							}
							IL_0575:
							num2 = 19;
							continue;
							IL_060c:
							num2 = 21;
							continue;
							IL_0649:
							num2 = 9;
							continue;
							IL_0600:
							num2 = 14;
							continue;
						}
						num4 = num3;
						num2 = 10;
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

		[AsyncStateMachine(typeof(<ExecAsync>d__0))]
		protected unsafe override ETTask ExecAsync(Flow flow, OpenUINode node)
		{
			<ExecAsync>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(OpenUINodeHandler.<ExecAsync>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
