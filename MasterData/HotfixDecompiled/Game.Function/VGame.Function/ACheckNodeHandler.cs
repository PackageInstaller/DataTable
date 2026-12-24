namespace VGame.Function
{
	public abstract class ACheckNodeHandler<T> : AExecTriggerNodeHandler<T> where T : CheckNode
	{
		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(T flowNode)
		{
			TraceRt.ViewEnter((ExprUtility.Add((1342895772), (-965303737))));
			FlowOutput trueOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("True"), (string)(""));
			TraceRt.ViewExit();
			flowNode.TrueOutput = trueOutput;
			TraceRt.ViewEnter((356859484));
			FlowOutput falseOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("False"), (string)(""));
			TraceRt.ViewExit();
			flowNode.FalseOutput = falseOutput;
			TraceRt.ViewEnter((ExprUtility.Multiply((-351478977), (1417626084))));
			FlowOutput elseOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("Else"), (string)(""));
			TraceRt.ViewExit();
			flowNode.ElseOutput = elseOutput;
		}

		protected override ETTask ExecAsync(Flow flow, T node)
		{
			FlowOutput flowOutput = SelectOutputPort(node);
			if (flowOutput != null)
			{
				TraceRt.ViewEnter((0x4B34A34E ^ 1193593899));
				((FlowOutput)(flowOutput)).Call((flow));
				TraceRt.ViewExit();
			}
			return ETTask.CompletedTask;
		}

		private FlowOutput SelectOutputPort(T node)
		{
			if (!CheckConditionLegality(node))
			{
				return node.ElseOutput;
			}
			if (!CheckCondition(node))
			{
				return node.FalseOutput;
			}
			return node.TrueOutput;
		}

		public override FlowNode GetSimulatedNextNode(T flowNode)
		{
			return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(SelectOutputPort(flowNode)));
		}

		protected virtual bool CheckConditionLegality(T node)
		{
			return (byte)(1) != 0;
		}

		protected abstract bool CheckCondition(T node);
	}
}
