using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class WeaponSwitchArgs : BaseEventArgs
{
	public int weaponId;

	public bool add;

	public Action<ModelControl> callback;

	public override void OnReset()
	{
		base.OnReset();
		callback = null;
		weaponId = 0;
		add = false;
	}
}
