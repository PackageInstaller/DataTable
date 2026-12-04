using NodeCanvas.BehaviourTrees;
using NodeCanvas.Framework;

namespace CSnap.Core;

public class BT_Decorator : BTDecorator
{
	protected FTaskContext Context;

	protected GraphOwner AttachedGraphOwner => graphAgent as GraphOwner;

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
		if (Context.EntityActor == null)
		{
			Context = new FTaskContext(AttachedGraphOwner);
		}
	}

	public override void OnGraphShutDown()
	{
		base.OnGraphShutDown();
		Context.Clear();
	}
}
