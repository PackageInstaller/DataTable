namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	public abstract class BTComposite : BTNode
	{
		public override string name => ((Node)(this)).name.ToUpper();

		public sealed override int maxOutConnections => -1;

		public sealed override Alignment2x2 commentsAlignment => (Alignment2x2)2;
	}
}
