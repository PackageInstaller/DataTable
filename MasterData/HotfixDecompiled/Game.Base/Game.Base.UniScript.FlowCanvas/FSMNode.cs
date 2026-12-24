namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class FSMNode : Node
	{
		[fsSerializeAs("eTag")]
		[MemoryPackOrder(-50)]
		public new int tag;

		public override bool allowAsPrime => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override bool canSelfConnect => (byte)(0) != 0;

		public override int maxInConnections => -1;

		public override int maxOutConnections => -1;

		public sealed override Type outConnectionType => typeof(FSMConnection);

		public sealed override Alignment2x2 commentsAlignment => (Alignment2x2)ExprUtility.Add((2018297415), (-2018297411));

		public sealed override Alignment2x2 iconAlignment => (Alignment2x2)(4);

		public FSM FSM => (FSM)((Node)(this)).graph;
	}
}
