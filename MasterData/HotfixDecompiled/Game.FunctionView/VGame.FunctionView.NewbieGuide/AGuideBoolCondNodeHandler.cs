namespace VGame.FunctionView.NewbieGuide
{
	public abstract class AGuideBoolCondNodeHandler<T> : AFlowNodeHandler<T> where T : GuideBoolCondNodeBase
	{
		public override void RegisterPorts(T flowNode)
		{
			T val = flowNode;
			T val2 = flowNode;
			TraceRt.ViewEnter((394042359));
			FlowOutput trueOutput = ((FlowNode)(val2)).AddFlowOutput((string)("true"), (string)(""));
			TraceRt.ViewExit();
			val.TrueOutput = trueOutput;
			T val3 = flowNode;
			T val4 = flowNode;
			TraceRt.ViewEnter((151568538));
			FlowOutput falseOutput = ((FlowNode)(val4)).AddFlowOutput((string)("false"), (string)(""));
			TraceRt.ViewExit();
			val3.FalseOutput = falseOutput;
			T val5 = flowNode;
			T val6 = flowNode;
			FlowHandler flowHandler = (Flow f) =>
			{
				Exec(f, flowNode);
			};
			TraceRt.ViewEnter((274716093));
			FlowInput input = ((FlowNode)(val6)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
			val5.input = input;
		}

		protected virtual void Exec(Flow flow, T node)
		{
			bool flag = Evaluate(node);
			FlowOutput flowOutput = (flag ? node.TrueOutput : node.FalseOutput);
			object obj;
			if (flowOutput == null)
			{
				obj = null;
			}
			else
			{
				TraceRt.ViewEnter((ExprUtility.Add((-230517756), (502201383))));
				obj = ((Port)(flowOutput)).GetFirstOutputConnection();
				TraceRt.ViewExit();
			}
			if (obj != null)
			{
				TraceRt.ViewEnter((92096165));
				((FlowOutput)(flowOutput)).Call((flow));
				TraceRt.ViewExit();
				return;
			}
			string text = (flag ? "true" : "false");
			TraceRt.ViewEnter((98986741));
			string text2 = ((Node)(node)).name;
			TraceRt.ViewExit();
			Log.LogInfo((string)(ZString.Format((string)("[新手引导] 条件节点分支({0})引脚未连接，视为执行失败停止图(success=false) 节点:{1}({2})"), (string)(text), (string)(text2), (string)(node.GetType().Name))));
			Graph graph = ((Node)(node)).graph;
			if (graph != null)
			{
				int num = ExprUtility.Multiply((-1691519837), (0));
				TraceRt.ViewEnter((0x7A76F9A6 ^ 1919373659));
				((Graph)(graph)).Stop((((byte)num)) != 0);
				TraceRt.ViewExit();
			}
		}

		protected virtual bool Evaluate(T node)
		{
			return (byte)(0) != 0;
		}
	}
}
