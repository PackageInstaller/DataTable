namespace VGame.UniScript.Impl
{
	public class ANI_EntryInitEvtHandler : AFlowNodeHandler<ANI_EntryInitEvt>
	{
		public override void RegisterPorts(ANI_EntryInitEvt flowNode)
		{
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((287831516));
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
			TraceRt.ViewEnter((ExprUtility.Xor((-943558004), (-1030126337))));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
		}

		public unsafe void Exec(Flow flow)
		{
			FlowOutput output = (((Flow*)((nint)(&flow)))->node as ANI_EntryInitEvt).output;
			Flow flow2 = flow;
			TraceRt.ViewEnter((521337618));
			((FlowOutput)(output)).Call((flow2));
			TraceRt.ViewExit();
		}
	}
}
