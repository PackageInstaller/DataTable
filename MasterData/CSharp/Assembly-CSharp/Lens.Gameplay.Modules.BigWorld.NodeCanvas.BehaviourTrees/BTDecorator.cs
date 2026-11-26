using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

public abstract class BTDecorator : BTNode
{
	public sealed override int maxOutConnections => 1;

	public sealed override Alignment2x2 commentsAlignment => Alignment2x2.Right;

	protected Connection decoratedConnection
	{
		get
		{
			if (outConnections.Count <= 0)
			{
				return null;
			}
			return outConnections.get_Item(0);
		}
	}

	protected Node decoratedNode => decoratedConnection?.targetNode;
}
