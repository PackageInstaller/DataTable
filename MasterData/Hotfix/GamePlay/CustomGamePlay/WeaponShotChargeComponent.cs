using CSnap.Core;

namespace CustomGamePlay;

public class WeaponShotChargeComponent : BaseComponent
{
	public bool IsCancelCharge;

	public override void OnReset()
	{
		IsCancelCharge = false;
	}
}
