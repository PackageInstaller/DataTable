namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class CallableFunctionNode<TResult, T1, T2> : CallableFunctionNodeBase
	{
		private TResult result;

		public abstract TResult Invoke(T1 a, T2 b);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((456754403));
			}
			FlowOutput o = ((FlowNode)(node)).AddFlowOutput((string)(" "), (string)(""));
			ValueInput<T1> p1 = node.AddValueInput<T1>(((SimplexNode)(this)).parameters[ExprUtility.Multiply((-1691519837), (0))].Name);
			ValueInput<T2> p2 = node.AddValueInput<T2>(((SimplexNode)(this)).parameters[1].Name);
			node.AddValueOutput("Value", () => result);
			((FlowNode)(node)).AddFlowInput((string)(" "), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((109688677));
				}
				CallableFunctionNode<TResult, T1, T2> callableFunctionNode = this;
				TResult val = Invoke(p1.value, p2.value);
				if (TraceRt.On)
				{
					TraceRt.WS((533449276));
				}
				callableFunctionNode.result = val;
				((FlowOutput)(o)).Call((f));
			})), (string)(""));
		}
	}
}
