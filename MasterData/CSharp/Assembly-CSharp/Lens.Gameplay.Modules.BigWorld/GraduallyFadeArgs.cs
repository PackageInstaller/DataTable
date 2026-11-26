using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class GraduallyFadeArgs : BaseTransmitArgs
{
	public bool visible;

	public float duration;

	public bool resetProgress = true;

	public Action endCallback;

	public override void OnReset()
	{
		visible = false;
		duration = 1f;
		endCallback = null;
		resetProgress = true;
		base.OnReset();
	}
}
