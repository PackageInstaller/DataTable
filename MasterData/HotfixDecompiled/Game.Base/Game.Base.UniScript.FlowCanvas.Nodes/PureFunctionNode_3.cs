namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class PureFunctionNode<TResult, T1, T2> : PureFunctionNodeBase
	{
		public abstract TResult Invoke(T1 a, T2 b);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((233217465));
			}
			ValueInput<T1> p1 = node.AddValueInput<T1>(((SimplexNode)(this)).parameters[0].Name);
			ValueInput<T2> p2 = node.AddValueInput<T2>(((SimplexNode)(this)).parameters[ExprUtility.Xor((-2097817526), (-2097817525))].Name);
			node.AddValueOutput("Value", () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((146770710));
				}
				return Invoke(p1.value, p2.value);
			});
		}
	}
}
