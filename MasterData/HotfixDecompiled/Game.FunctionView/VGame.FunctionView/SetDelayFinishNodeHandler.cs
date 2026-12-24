namespace VGame.FunctionView
{
	public class SetDelayFinishNodeHandler : AExecTriggerNodeHandler<SetDelayFinishNode>
	{
		protected override void Exec(Flow flow, SetDelayFinishNode flowNode)
		{
			IBlackboard blackboard = ((Node)(flowNode)).graphBlackboard;
			object obj = flowNode.Delay;
			TraceRt.ViewEnter((ExprUtility.Xor((-1389850836), (-1158304193))));
			((IBlackboard)(blackboard)).SetVariableValue((string)("DELAY_FINISH_IN_SECONDS"), (obj));
			TraceRt.ViewExit();
			FlowOutput output = flowNode.output;
			TraceRt.ViewEnter((417474908));
			((FlowOutput)(output)).Call((flow));
			TraceRt.ViewExit();
		}
	}
}
