namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class PureFunctionNode<TResult, T1> : PureFunctionNodeBase
	{
		public abstract TResult Invoke(T1 a);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((527760478));
			}
			ValueInput<T1> p1 = node.AddValueInput<T1>(((SimplexNode)(this)).parameters[0].Name);
			node.AddValueOutput("Value", () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((122541614));
				}
				return Invoke(p1.value);
			});
		}
	}
}
