using Lens.Gameplay.Modules.BigWorld.CanvasCore;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

public abstract class BTComposite : BTNode
{
	public override string name => base.name.ToUpper();

	public sealed override int maxOutConnections => -1;

	public sealed override Alignment2x2 commentsAlignment => Alignment2x2.Right;
}
