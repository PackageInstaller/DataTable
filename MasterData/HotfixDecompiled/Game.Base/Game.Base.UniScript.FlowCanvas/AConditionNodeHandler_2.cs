namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class AConditionNodeHandler : AFlowNodeHandler
	{
		public abstract bool Execute(FlowNode conditionNode);

		public bool Execute(Entity owner, FlowNode conditionNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((AConditionNodeHandler)(this)).Execute((FlowNode)(conditionNode));
			}
			TraceRt.E0((252618662));
			goto IL_0029;
		}
	}
}
