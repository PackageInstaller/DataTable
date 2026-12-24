namespace VGame.FunctionView
{
	public class GetStoryVariableValueNodeHandler : ATriggerNodeHandler<GetStoryVariableValueNode>
	{
		public override void RegisterPorts(GetStoryVariableValueNode flowNode)
		{
			GetStoryVariableValueNode getStoryVariableValueNode = flowNode;
			GetStoryVariableValueNode getStoryVariableValueNode2 = flowNode;
			ValueHandler<int> valueHandler = () => ((ValueInput<StoryVariable>)(flowNode.input)).value.Value;
			TraceRt.ViewEnter((488233015));
			ValueOutput<int> output = ((FlowNode)(getStoryVariableValueNode2)).AddValueOutput((string)("valueOut"), (ValueHandler<int>)(valueHandler), (string)(""));
			TraceRt.ViewExit();
			getStoryVariableValueNode.output = output;
			GetStoryVariableValueNode getStoryVariableValueNode3 = flowNode;
			GetStoryVariableValueNode getStoryVariableValueNode4 = flowNode;
			TraceRt.ViewEnter((ExprUtility.Multiply((-1547808963), (-473145806))));
			ValueInput<StoryVariable> input = ((FlowNode)(getStoryVariableValueNode4)).AddValueInput<StoryVariable>((string)("valueIn"), (string)(""));
			TraceRt.ViewExit();
			getStoryVariableValueNode3.input = input;
		}

		private void Exec(Flow flow)
		{
		}
	}
}
