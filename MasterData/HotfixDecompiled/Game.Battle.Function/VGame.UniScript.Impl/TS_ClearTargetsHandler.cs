namespace VGame.UniScript.Impl
{
	public class TS_ClearTargetsHandler : AFlowNodeHandler<TS_ClearTargets>
	{
		public override void RegisterPorts(TS_ClearTargets flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
				return;
			}
			TraceRt.E0((407660308));
			goto IL_0018;
		}
	}
}
