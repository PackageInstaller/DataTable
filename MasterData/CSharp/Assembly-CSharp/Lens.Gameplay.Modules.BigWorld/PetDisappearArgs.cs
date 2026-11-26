namespace Lens.Gameplay.Modules.BigWorld;

public class PetDisappearArgs : BaseTransmitArgs
{
	public ControlProperty.EMoveType disappearType;

	public override void OnReset()
	{
		disappearType = ControlProperty.EMoveType.None;
		base.OnReset();
	}
}
