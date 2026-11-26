using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class TriggerGuideParamEventArgs : BaseEventArgs
{
	public Action callBack;

	public List<GuideParam> guideParams = new List<GuideParam>();

	public override void OnReset()
	{
		callBack = null;
		guideParams.Clear();
		base.OnReset();
	}
}
