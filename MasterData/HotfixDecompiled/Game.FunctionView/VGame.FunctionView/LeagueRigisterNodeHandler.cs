namespace VGame.FunctionView
{
	public class LeagueRigisterNodeHandler : AExecTriggerNodeHandler<LeagueRigisterNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LeagueRigisterNode node;

			public LeagueRigisterNodeHandler <>4__this;

			public Flow flow;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				LeagueRigisterNodeHandler leagueRigisterNodeHandler = <>4__this;
				try
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							if (!((FlowNode)(node)).isPreparing)
							{
								goto IL_0037;
							}
							break;
						case 0:
						{
							leagueRigisterNodeHandler.cachedNode = node;
							leagueRigisterNodeHandler.cachedNode.cachedFlow = flow;
							((EventDispatcherComponent)(((Entity)(((Node)(leagueRigisterNodeHandler.cachedNode)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CallNodeEnd>)(new Action<Evt_CallNodeEnd>(leagueRigisterNodeHandler.OnCallBack)), (((byte)(0))) != 0);
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
							{
								PanelName = "LeagueRigisterPanel"
							};
							TraceRt.ViewEnter((484818650));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							break;
						}
						}
						break;
						IL_0037:
						num = 0;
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

		private LeagueRigisterNode cachedNode;

		[AsyncStateMachine(typeof(<ExecAsync>d__1))]
		protected unsafe override ETTask ExecAsync(Flow flow, LeagueRigisterNode node)
		{
			<ExecAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LeagueRigisterNodeHandler.<ExecAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCallBack(Evt_CallNodeEnd evt)
		{
			int num = 4;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Node)(cachedNode)).ClientScene())).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 1;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 3;
					}
					break;
				}
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_CallNodeEnd>)(new Action<Evt_CallNodeEnd>(OnCallBack)));
					goto case 1;
				case 1:
					num = 2;
					break;
				default:
					if (evt.NodeName != "LeagueRigisterNode")
					{
						return;
					}
					num = 0;
					break;
				case 2:
				{
					FlowOutput output = cachedNode.output;
					Flow cachedFlow = cachedNode.cachedFlow;
					TraceRt.ViewEnter((504388923));
					((FlowOutput)(output)).Call((cachedFlow));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}
	}
}
