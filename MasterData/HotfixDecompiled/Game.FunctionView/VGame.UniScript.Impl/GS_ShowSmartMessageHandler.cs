namespace VGame.UniScript.Impl
{
	public class GS_ShowSmartMessageHandler : AFlowNodeHandler<GS_ShowSmartMessage>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowSmartMessage>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GS_ShowSmartMessage flowNode;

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
					int num2 = ((num == 0) ? 13 : 0);
					Scene scene = default;
					int p = default;
					ETTask eTTask = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					int num4 = default;
					IViewMirrorSource viewMirrorSource = default;
					Entity entity = default;
					int num8 = default;
					UnitView unitView2 = default;
					int num3 = default;
					int num6 = default;
					while (true)
					{
						int num5;
						int num7;
						switch (num2)
						{
						case 2:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene3 = scene;
							Evt_ShowUIPanel<int, string> evt_ShowUIPanel = new Evt_ShowUIPanel<int, string>
							{
								PanelName = "SmartMessagePanel",
								p1 = p,
								p2 = ((ValueInput<string>)(flowNode.content)).value
							};
							TraceRt.ViewEnter((432656382));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene3), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_008a;
						}
						case 11:
							p = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num4)).ConfigId;
							goto IL_017f;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008a;
						case 6:
							num5 = ((IViewMirrorSource)(viewMirrorSource)).ViewId;
							goto IL_02f1;
						case 10:
							viewMirrorSource = entity as IViewMirrorSource;
							num2 = ((viewMirrorSource != null) ? 6 : 12);
							continue;
						case 12:
							num5 = 0;
							goto IL_02f1;
						case 8:
							p = num8;
							goto IL_017f;
						case 1:
							num7 = ((UnitView)(unitView2)).ConfigId;
							goto IL_031b;
						case 4:
						{
							num3 = num6;
							Scene scene2 = scene;
							TraceRt.ViewEnter((100753855));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene2));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (battleWorldSnapshot != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_01d3;
						}
						default:
							p = 0;
							entity = ((ValueInput<Entity>)(flowNode.target)).value;
							scene = ((Node)(flowNode)).Domain();
							if (entity != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_017f;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							num7 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_031b;
						case 5:
						{
							UnitView unitView = UnitViewRegistry.ViewOf((num3));
							if (unitView == null)
							{
								unitView2 = unitView;
								num2 = 3;
							}
							else
							{
								unitView2 = unitView;
								num2 = 1;
							}
							continue;
						}
						case 14:
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((num3), out *(int*)((UIntPtr)(&num4))))
							{
								num2 = 11;
								continue;
							}
							goto IL_01d3;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								FlowOutput output = flowNode.output;
								Flow flow = this.flow;
								TraceRt.ViewEnter((142563340));
								((FlowOutput)(output)).Call((flow));
								TraceRt.ViewExit();
								break;
							}
							IL_02f1:
							num6 = num5;
							num2 = 4;
							continue;
							IL_017f:
							num2 = 2;
							continue;
							IL_01d3:
							num2 = 5;
							continue;
							IL_031b:
							num8 = num7;
							num2 = 8;
							continue;
							IL_008a:
							num2 = 7;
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

		public override void RegisterPorts(GS_ShowSmartMessage flowNode)
		{
			TraceRt.ViewEnter((236829642));
			ValueInput<Entity> target = ((FlowNode)(flowNode)).AddValueInput<Entity>((string)("目标"), (string)("target"));
			TraceRt.ViewExit();
			flowNode.target = target;
			TraceRt.ViewEnter((287687945));
			ValueInput<string> content = ((FlowNode)(flowNode)).AddValueInput<string>((string)("内容"), (string)("content"));
			TraceRt.ViewExit();
			flowNode.content = content;
			TraceRt.ViewEnter((390962033));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((217214193));
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
		}

		public unsafe void Exec(Flow flow)
		{
			int num = 1;
			GS_ShowSmartMessage gS_ShowSmartMessage = default;
			while (true)
			{
				switch (num)
				{
				default:
					gS_ShowSmartMessage = ((Flow*)((nint)(&flow)))->node as GS_ShowSmartMessage;
					num = ((!((FlowNode)(gS_ShowSmartMessage)).isPreparing) ? 0 : 2);
					break;
				case 2:
				{
					FlowOutput output = gS_ShowSmartMessage.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((262240505));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					((ETTask)(((GS_ShowSmartMessageHandler)(this)).ShowSmartMessage((flow), (GS_ShowSmartMessage)(gS_ShowSmartMessage)))).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<ShowSmartMessage>d__2))]
		public unsafe ETTask ShowSmartMessage(Flow flow, GS_ShowSmartMessage flowNode)
		{
			<ShowSmartMessage>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GS_ShowSmartMessageHandler.<ShowSmartMessage>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
