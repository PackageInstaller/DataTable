using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class pageCommonCutInUIOptions : UIOptions
{
	public bool autoClose;

	public string name;

	public int type;

	public int tag;

	public Action onOpenDelayEnd;

	public override void OnReset()
	{
		base.OnReset();
		autoClose = false;
		name = string.Empty;
		type = 0;
		tag = 1;
		onOpenDelayEnd = null;
	}
}
