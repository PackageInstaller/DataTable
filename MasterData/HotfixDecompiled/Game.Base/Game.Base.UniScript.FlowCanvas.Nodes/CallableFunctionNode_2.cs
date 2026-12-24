namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class CallableFunctionNode<TResult, T1> : CallableFunctionNodeBase
	{
		private TResult result;

		public abstract TResult Invoke(T1 a);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Multiply((-12791541), (1440828536))));
			}
			FlowOutput o = ((FlowNode)(node)).AddFlowOutput((string)(" "), (string)(""));
			ValueInput<T1> p1 = node.AddValueInput<T1>(((SimplexNode)(this)).parameters[ExprUtility.Multiply((-1691519837), (0))].Name);
			node.AddValueOutput("Value", () => result);
			((FlowNode)(node)).AddFlowInput((string)(" "), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((198535671));
				}
				CallableFunctionNode<TResult, T1> callableFunctionNode = this;
				TResult val = Invoke(p1.value);
				if (TraceRt.On)
				{
					TraceRt.WS((275602398));
				}
				callableFunctionNode.result = val;
				((FlowOutput)(o)).Call((f));
			})), (string)(""));
		}
	}
}
