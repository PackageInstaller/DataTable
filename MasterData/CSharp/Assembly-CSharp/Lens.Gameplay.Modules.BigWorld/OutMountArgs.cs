using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class OutMountArgs : BaseEventArgs
{
	public bool isForce;

	public Action outCallback;

	public bool castSkill;

	public override void OnReset()
	{
		outCallback = null;
		base.OnReset();
	}
}
