using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class TriggerGuideEventArgs : BaseEventArgs
{
	public int guideId;

	public Action callBack;

	public override void OnReset()
	{
		guideId = 0;
		callBack = null;
		base.OnReset();
	}
}
