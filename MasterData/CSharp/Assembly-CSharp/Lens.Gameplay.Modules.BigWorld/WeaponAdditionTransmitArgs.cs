using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class WeaponAdditionTransmitArgs : BaseTransmitArgs
{
	public bool add = true;

	public int weaponId;

	public Action<ModelControl> callback;

	public override void OnReset()
	{
		weaponId = 0;
		add = false;
		callback = null;
		base.OnReset();
	}
}
