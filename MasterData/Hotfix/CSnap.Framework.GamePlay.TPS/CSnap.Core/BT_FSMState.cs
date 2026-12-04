using NodeCanvas.Framework;
using NodeCanvas.StateMachines;

namespace CSnap.Core;

public class BT_FSMState : FSMState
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
