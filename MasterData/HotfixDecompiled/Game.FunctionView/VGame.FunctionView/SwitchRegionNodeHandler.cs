namespace VGame.FunctionView
{
	public class SwitchRegionNodeHandler : AFlowNodeHandler<SwitchRegionNode>
	{
		public override void RegisterPorts(SwitchRegionNode flowNode)
		{
			TraceRt.ViewEnter((186188879 ^ 0x3DCCE83));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((ExprUtility.Add((1113427418), (-986710249))));
			FlowInput input = ((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
			flowNode.input = input;
		}

		private unsafe void Exec(Flow flow)
		{
			int num = 0;
			SwitchRegionNode switchRegionNode = default;
			while (true)
			{
				switch (num)
				{
				default:
					switchRegionNode = ((Flow*)((nint)(&flow)))->node as SwitchRegionNode;
					if (switchRegionNode == null)
					{
						return;
					}
					break;
				case 1:
				{
					Log.LogInfo((string)("[SwitchRegionNode] TODO 切换区域至 {0}（区域系统未实现，暂空转）"), (switchRegionNode.RegionID));
					FlowOutput output = switchRegionNode.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((ExprUtility.Xor((715472746), (627193675))));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}
	}
}
