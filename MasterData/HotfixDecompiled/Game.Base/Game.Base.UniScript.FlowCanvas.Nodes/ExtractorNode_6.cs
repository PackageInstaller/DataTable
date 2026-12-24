namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class ExtractorNode<TInstance, T1, T2, T3, T4, T5, T6> : ExtractorNode
	{
		private T1 a;

		private T2 b;

		private T3 c;

		private T4 d;

		private T5 e;

		private T6 f;

		public abstract void Invoke(TInstance instance, out T1 a, out T2 b, out T3 c, out T4 d, out T5 e, out T6 f);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((-773831254), (1147917751))));
			}
			ValueInput<TInstance> i = node.AddValueInput<TInstance>(((Type)(typeof(TInstance))).FriendlyName((((byte)(0))) != 0));
			node.AddValueOutput(((SimplexNode)(this)).parameters[1].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((458223679));
				}
				Invoke(i.value, out a, out b, out c, out d, out e, out f);
				return a;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[2].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((393206352));
				}
				Invoke(i.value, out a, out b, out c, out d, out e, out f);
				return b;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[3].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((376102369));
				}
				Invoke(i.value, out a, out b, out c, out d, out e, out f);
				return c;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[4].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((40031698));
				}
				Invoke(i.value, out a, out b, out c, out d, out e, out f);
				return d;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[5].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((347825347));
				}
				Invoke(i.value, out a, out b, out c, out d, out e, out f);
				return e;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[6].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((32555924));
				}
				Invoke(i.value, out a, out b, out c, out d, out e, out f);
				return f;
			});
		}
	}
}
