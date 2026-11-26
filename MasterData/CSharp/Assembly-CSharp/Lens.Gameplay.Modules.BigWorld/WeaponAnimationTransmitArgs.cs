namespace Lens.Gameplay.Modules.BigWorld;

public class WeaponAnimationTransmitArgs : BaseTransmitArgs
{
	public int weaponId;

	public string animationName;

	public override void OnReset()
	{
		weaponId = 0;
		animationName = null;
		base.OnReset();
	}
}
