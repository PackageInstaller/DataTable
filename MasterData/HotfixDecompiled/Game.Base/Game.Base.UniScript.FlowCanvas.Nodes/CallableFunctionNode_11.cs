namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class CallableFunctionNode<TResult, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> : CallableFunctionNodeBase
	{
		private TResult result;

		public abstract TResult Invoke(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g, T8 h, T9 i, T10 j);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((204501066));
			}
			FlowOutput o = ((FlowNode)(node)).AddFlowOutput((string)(" "), (string)(""));
			ValueInput<T1> p1 = node.AddValueInput<T1>(((SimplexNode)(this)).parameters[0].Name);
			ValueInput<T2> p2 = node.AddValueInput<T2>(((SimplexNode)(this)).parameters[ExprUtility.Xor((-2097817526), (-2097817525))].Name);
			ValueInput<T3> p3 = node.AddValueInput<T3>(((SimplexNode)(this)).parameters[2].Name);
			ValueInput<T4> p4 = node.AddValueInput<T4>(((SimplexNode)(this)).parameters[3].Name);
			ValueInput<T5> p5 = node.AddValueInput<T5>(((SimplexNode)(this)).parameters[4].Name);
			ValueInput<T6> p6 = node.AddValueInput<T6>(((SimplexNode)(this)).parameters[5].Name);
			ValueInput<T7> p7 = node.AddValueInput<T7>(((SimplexNode)(this)).parameters[6].Name);
			ValueInput<T8> p8 = node.AddValueInput<T8>(((SimplexNode)(this)).parameters[7].Name);
			ValueInput<T9> p9 = node.AddValueInput<T9>(((SimplexNode)(this)).parameters[8].Name);
			ValueInput<T10> p10 = node.AddValueInput<T10>(((SimplexNode)(this)).parameters[9].Name);
			node.AddValueOutput("Value", () => result);
			((FlowNode)(node)).AddFlowInput((string)(" "), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((19860314 ^ 0x1BFB642B));
				}
				CallableFunctionNode<TResult, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> callableFunctionNode = this;
				TResult val = Invoke(p1.value, p2.value, p3.value, p4.value, p5.value, p6.value, p7.value, p8.value, p9.value, p10.value);
				if (TraceRt.On)
				{
					TraceRt.WS((109839260));
				}
				callableFunctionNode.result = val;
				((FlowOutput)(o)).Call((f));
			})), (string)(""));
		}
	}
}
