namespace VGame.UniScript.Impl
{
	public class GS_SetNpcTalkActiveHandler : AFlowNodeHandler<GS_SetNpcTalkActive>
	{
		public override void RegisterPorts(GS_SetNpcTalkActive flowNode)
		{
			TraceRt.ViewEnter((169023193));
			ValueInput<bool> active = ((FlowNode)(flowNode)).AddValueInput<bool>((string)("是否显示"), (string)("active"));
			TraceRt.ViewExit();
			flowNode.active = active;
			TraceRt.ViewEnter((252222177));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((171712894));
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
		}

		public unsafe void Exec(Flow flow)
		{
			int num = 3;
			GS_SetNpcTalkActive gS_SetNpcTalkActive = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					FlowOutput output2 = gS_SetNpcTalkActive.output;
					Flow flow3 = flow;
					TraceRt.ViewEnter((264002894));
					((FlowOutput)(output2)).Call((flow3));
					TraceRt.ViewExit();
					return;
				}
				default:
					gS_SetNpcTalkActive = ((Flow*)((nint)(&flow)))->node as GS_SetNpcTalkActive;
					num = (((FlowNode)(gS_SetNpcTalkActive)).isPreparing ? 2 : 4);
					break;
				case 5:
					UIController.ExitUIMode((InputComponent)(InputComponent.Instance));
					goto IL_0026;
				case 1:
					UIController.EnterUIMode((InputComponent)(InputComponent.Instance));
					goto IL_0026;
				case 4:
					((EventDispatcherComponent)(((Entity)(((Node)(((Flow*)((nint)(&flow)))->node)).ClientScene())).GetComponent<EventDispatcherComponent>())).Dispatch((new Evt_NpcTalkSetActive
					{
						Active = ((ValueInput<bool>)(gS_SetNpcTalkActive.active)).value
					}));
					num = (((ValueInput<bool>)(gS_SetNpcTalkActive.active)).value ? 1 : 5);
					break;
				case 0:
					{
						FlowOutput output = gS_SetNpcTalkActive.output;
						Flow flow2 = flow;
						TraceRt.ViewEnter((0x2A2E178C ^ 649268991));
						((FlowOutput)(output)).Call((flow2));
						TraceRt.ViewExit();
						return;
					}
					IL_0026:
					num = 0;
					break;
				}
			}
		}
	}
}
