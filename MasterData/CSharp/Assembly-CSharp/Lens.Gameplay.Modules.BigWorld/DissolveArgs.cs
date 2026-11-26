using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class DissolveArgs : BaseTransmitArgs
{
	public bool isShow;

	public float dissolveTime = 1f;

	public float delaySolveTime;

	public bool resetProgress = true;

	public DissolveConfig customConfig;

	public Action startCallback;

	public Action endCallback;

	public override void OnReset()
	{
		isShow = false;
		resetProgress = true;
		startCallback = null;
		endCallback = null;
		dissolveTime = 1f;
		delaySolveTime = 0f;
		customConfig = null;
		base.OnReset();
	}
}
