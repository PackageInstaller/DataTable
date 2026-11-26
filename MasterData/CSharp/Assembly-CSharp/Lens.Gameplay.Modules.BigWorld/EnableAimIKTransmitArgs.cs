namespace Lens.Gameplay.Modules.BigWorld;

public class EnableAimIKTransmitArgs : BaseTransmitArgs
{
	public bool enable;

	public bool leftHandAim;

	public bool rightHandAim;

	public bool systemUpdateAimPosition;

	public string aimTransform;

	public override void OnReset()
	{
		enable = false;
		leftHandAim = false;
		rightHandAim = false;
		systemUpdateAimPosition = false;
		base.OnReset();
	}
}
