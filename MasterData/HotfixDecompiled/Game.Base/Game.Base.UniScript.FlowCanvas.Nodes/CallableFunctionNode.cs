namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class CallableFunctionNode<TResult> : CallableFunctionNodeBase
	{
		private TResult result;

		public abstract TResult Invoke();

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((291325189));
			}
			FlowOutput o = ((FlowNode)(node)).AddFlowOutput((string)(" "), (string)(""));
			node.AddValueOutput("Value", () => result);
			((FlowNode)(node)).AddFlowInput((string)(" "), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((10143245));
				}
				CallableFunctionNode<TResult> callableFunctionNode = this;
				TResult val = Invoke();
				if (TraceRt.On)
				{
					TraceRt.WS((523788140));
				}
				callableFunctionNode.result = val;
				((FlowOutput)(o)).Call((f));
			})), (string)(""));
		}
	}
}
