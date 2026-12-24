namespace VGame.UniScript.Impl
{
	public class GS_ShowTipsHandler : AFlowNodeHandler<GS_ShowTips>
	{
		public override void RegisterPorts(GS_ShowTips flowNode)
		{
			TraceRt.ViewEnter((ExprUtility.Multiply((1885744501), (708213935))));
			ValueInput<string> msg = ((FlowNode)(flowNode)).AddValueInput<string>((string)("内容"), (string)("msg"));
			TraceRt.ViewExit();
			flowNode.msg = msg;
			TraceRt.ViewEnter((337051019));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((390016224));
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
		}

		public unsafe void Exec(Flow flow)
		{
			int num = 1;
			GS_ShowTips gS_ShowTips = default;
			while (true)
			{
				switch (num)
				{
				default:
					gS_ShowTips = ((Flow*)((nint)(&flow)))->node as GS_ShowTips;
					num = ((!((FlowNode)(gS_ShowTips)).isPreparing) ? 0 : 2);
					break;
				case 2:
				{
					FlowOutput output2 = gS_ShowTips.output;
					Flow flow3 = flow;
					TraceRt.ViewEnter((340317677));
					((FlowOutput)(output2)).Call((flow3));
					TraceRt.ViewExit();
					return;
				}
				case 0:
				{
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("TipsPanel"), (string)(((ValueInput<string>)(gS_ShowTips.msg)).value), (TipsMode)(1), (EWindowOpenOption)(0)))).Coroutine();
					FlowOutput output = gS_ShowTips.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((260657025));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}
	}
}
