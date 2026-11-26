using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountElementArgs : BaseEventArgs
{
	public bool isForce;

	public Action readyCallback;

	public int mountStatus;

	public ReplacedMountData replacedMountData;

	public override void OnReset()
	{
		replacedMountData.replaced = false;
		readyCallback = null;
		base.OnReset();
	}
}
