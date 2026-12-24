namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	public abstract class BTNode : Node
	{
		public sealed override Type outConnectionType => typeof(BTConnection);

		public sealed override bool allowAsPrime => (byte)(1) != 0;

		public sealed override bool canSelfConnect => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override Alignment2x2 commentsAlignment => (Alignment2x2)ExprUtility.Add((2018297415), (-2018297411));

		public override Alignment2x2 iconAlignment => (Alignment2x2)(0);

		public override int maxInConnections => 1;

		public override int maxOutConnections => 0;
	}
}
