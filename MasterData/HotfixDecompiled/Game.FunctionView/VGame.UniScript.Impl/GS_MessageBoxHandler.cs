namespace VGame.UniScript.Impl
{
	public class GS_MessageBoxHandler : AFlowNodeHandler<GS_MessageBox>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public GS_MessageBox flowNode;

			public Flow flow;

			internal void <Exec>b__0(MessageBoxCallbackData data)
			{
				FlowOutput output = flowNode.output;
				Flow flow = this.flow;
				TraceRt.ViewEnter((ExprUtility.Multiply((236815419), (-308009501))));
				((FlowOutput)(output)).Call((flow));
				TraceRt.ViewExit();
			}
		}

		public override void RegisterPorts(GS_MessageBox flowNode)
		{
			TraceRt.ViewEnter((0x5D70ABD1 ^ 1359627407));
			ValueInput<string> msg = ((FlowNode)(flowNode)).AddValueInput<string>((string)("内容"), (string)("msg"));
			TraceRt.ViewExit();
			flowNode.msg = msg;
			TraceRt.ViewEnter((197551074));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((225392389));
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
		}

		private unsafe void Exec(Flow flow)
		{
			int num = 0;
			<>c__DisplayClass1_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass1_0();
					obj.flow = flow;
					obj.flowNode = ((Flow*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.flow)))->node as GS_MessageBox;
					num = (((FlowNode)(obj.flowNode)).isPreparing ? 1 : 2);
					break;
				case 1:
				{
					FlowOutput output = obj.flowNode.output;
					Flow flow2 = obj.flow;
					TraceRt.ViewEnter((300565745));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
				case 2:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Node)(obj.flowNode)).Domain();
					Evt_ShowUIPanel<string, Action<MessageBoxCallbackData>> evt_ShowUIPanel = new Evt_ShowUIPanel<string, Action<MessageBoxCallbackData>>
					{
						PanelName = "MessageBoxPanel",
						p1 = ((ValueInput<string>)(obj.flowNode.msg)).value,
						p2 = obj.<Exec>b__0
					};
					TraceRt.ViewEnter((ExprUtility.Xor((-2129201606), (-1822638229))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}
	}
}
