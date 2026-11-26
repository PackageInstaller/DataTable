namespace Lens.Gameplay.Modules.BigWorld;

public class GroundIKClothConstraintTransmitArgs : BaseTransmitArgs
{
	public bool active;

	public bool forceSet;

	public override void OnReset()
	{
		active = false;
		forceSet = false;
		base.OnReset();
	}
}
