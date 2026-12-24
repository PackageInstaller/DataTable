namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class CallableActionNode<T1, T2, T3, T4, T5> : CallableActionNodeBase
	{
		public abstract void Invoke(T1 a, T2 b, T3 c, T4 d, T5 e);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((-713609440), (861484743))));
			}
			FlowOutput o = ((FlowNode)(node)).AddFlowOutput((string)(" "), (string)(""));
			ValueInput<T1> p1 = node.AddValueInput<T1>(((SimplexNode)(this)).parameters[ExprUtility.Multiply((-1691519837), (0))].Name);
			ValueInput<T2> p2 = node.AddValueInput<T2>(((SimplexNode)(this)).parameters[1].Name);
			ValueInput<T3> p3 = node.AddValueInput<T3>(((SimplexNode)(this)).parameters[2].Name);
			ValueInput<T4> p4 = node.AddValueInput<T4>(((SimplexNode)(this)).parameters[3].Name);
			ValueInput<T5> p5 = node.AddValueInput<T5>(((SimplexNode)(this)).parameters[ExprUtility.Add((2018297415), (-2018297411))].Name);
			((FlowNode)(node)).AddFlowInput((string)(" "), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((ExprUtility.Xor((2081035257), (2098439359))));
				}
				Invoke(p1.value, p2.value, p3.value, p4.value, p5.value);
				((FlowOutput)(o)).Call((f));
			})), (string)(""));
		}
	}
}
