using NodeCanvas.Framework;

namespace CSnap.Core;

public abstract class BT_ActionTask : ActionTask
{
	protected FTaskContext Context;

	protected GraphOwner AttachedGraphOwner => ownerSystemAgent as GraphOwner;

	protected override string OnInit()
	{
		string result = base.OnInit();
		Context = new FTaskContext(AttachedGraphOwner);
		return result;
	}
}
