namespace Lens.Gameplay.Modules.BigWorld;

public class WeaponChangeArgs : BaseEventArgs
{
	public int weaponIndex;

	public bool show;

	public bool hideEffect;

	public override void OnReset()
	{
		base.OnReset();
		weaponIndex = -1;
		show = false;
		hideEffect = false;
	}
}
