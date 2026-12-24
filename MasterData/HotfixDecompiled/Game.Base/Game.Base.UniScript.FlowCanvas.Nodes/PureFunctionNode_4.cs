namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class PureFunctionNode<TResult, T1, T2, T3> : PureFunctionNodeBase
	{
		public abstract TResult Invoke(T1 a, T2 b, T3 c);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((269158392));
			}
			ValueInput<T1> p1 = node.AddValueInput<T1>(((SimplexNode)(this)).parameters[ExprUtility.Multiply((-1691519837), (0))].Name);
			ValueInput<T2> p2 = node.AddValueInput<T2>(((SimplexNode)(this)).parameters[1].Name);
			ValueInput<T3> p3 = node.AddValueInput<T3>(((SimplexNode)(this)).parameters[2].Name);
			node.AddValueOutput("Value", () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((409006340));
				}
				return Invoke(p1.value, p2.value, p3.value);
			});
		}
	}
}
