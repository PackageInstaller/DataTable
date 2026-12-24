namespace VGame.UniScript.Impl
{
	public class TS_SetAnimatorParamHandler : AFlowNodeHandler<TS_SetAnimatorParam>
	{
		public override void RegisterPorts(TS_SetAnimatorParam flowNode)
		{
			TraceRt.ViewEnter((213154332));
			FlowOutput flowOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			FlowOutput outPut = flowOutput;
			FlowHandler flowHandler = (Flow f) =>
			{
				FlowOutput flowOutput2 = outPut;
				TraceRt.ViewEnter((365981950));
				((FlowOutput)(flowOutput2)).Call((f));
				TraceRt.ViewExit();
			};
			TraceRt.ViewEnter((342456036));
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
		}
	}
}
