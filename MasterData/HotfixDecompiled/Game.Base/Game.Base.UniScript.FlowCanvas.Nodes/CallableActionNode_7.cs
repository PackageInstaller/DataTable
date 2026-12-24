namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class CallableActionNode<T1, T2, T3, T4, T5, T6> : CallableActionNodeBase
	{
		public abstract void Invoke(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((35882878));
			}
			FlowOutput o = ((FlowNode)(node)).AddFlowOutput((string)(" "), (string)(""));
			ValueInput<T1> p1 = node.AddValueInput<T1>(((SimplexNode)(this)).parameters[ExprUtility.Multiply((-1691519837), (0))].Name);
			ValueInput<T2> p2 = node.AddValueInput<T2>(((SimplexNode)(this)).parameters[1].Name);
			ValueInput<T3> p3 = node.AddValueInput<T3>(((SimplexNode)(this)).parameters[2].Name);
			ValueInput<T4> p4 = node.AddValueInput<T4>(((SimplexNode)(this)).parameters[3].Name);
			ValueInput<T5> p5 = node.AddValueInput<T5>(((SimplexNode)(this)).parameters[4].Name);
			ValueInput<T6> p6 = node.AddValueInput<T6>(((SimplexNode)(this)).parameters[5].Name);
			((FlowNode)(node)).AddFlowInput((string)(" "), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((ExprUtility.Add((1478197564), (-1279909817))));
				}
				Invoke(p1.value, p2.value, p3.value, p4.value, p5.value, p6.value);
				((FlowOutput)(o)).Call((f));
			})), (string)(""));
		}
	}
}
