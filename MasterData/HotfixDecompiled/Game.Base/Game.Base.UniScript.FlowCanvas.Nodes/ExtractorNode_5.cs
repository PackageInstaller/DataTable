namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class ExtractorNode<TInstance, T1, T2, T3, T4, T5> : ExtractorNode
	{
		private T1 a;

		private T2 b;

		private T3 c;

		private T4 d;

		private T5 e;

		public abstract void Invoke(TInstance instance, out T1 a, out T2 b, out T3 c, out T4 d, out T5 e);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((482347366));
			}
			ValueInput<TInstance> i = node.AddValueInput<TInstance>(((Type)(typeof(TInstance))).FriendlyName((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			node.AddValueOutput(((SimplexNode)(this)).parameters[1].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((176711334));
				}
				Invoke(i.value, out a, out b, out c, out d, out e);
				return a;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[2].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((449946005));
				}
				Invoke(i.value, out a, out b, out c, out d, out e);
				return b;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[3].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((179868676));
				}
				Invoke(i.value, out a, out b, out c, out d, out e);
				return c;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[4].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((183413148));
				}
				Invoke(i.value, out a, out b, out c, out d, out e);
				return d;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[5].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((1941590 ^ 0x1B1A805B));
				}
				Invoke(i.value, out a, out b, out c, out d, out e);
				return e;
			});
		}
	}
}
