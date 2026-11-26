namespace Lens.Gameplay.Modules.BigWorld;

public class WeaponActiveTransmitArgs : BaseTransmitArgs
{
	public bool hideEffect;

	public bool show;

	public int weaponIndex;

	public int weaponId;

	public override void OnReset()
	{
		show = false;
		hideEffect = false;
		weaponIndex = 0;
		weaponId = 0;
		base.OnReset();
	}
}
