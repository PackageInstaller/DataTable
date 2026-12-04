using NodeCanvas.BehaviourTrees;
using NodeCanvas.Framework;

namespace CSnap.Core;

public class BT_Node : BTNode
{
	protected FTaskContext Context;

	protected GraphOwner AttachedGraphOwner => graph.agent as GraphOwner;

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
		if (Context.EntityActor == null)
		{
			Context = new FTaskContext(AttachedGraphOwner);
		}
	}
}
