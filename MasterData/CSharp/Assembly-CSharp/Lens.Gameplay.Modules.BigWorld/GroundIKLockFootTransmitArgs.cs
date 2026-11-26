namespace Lens.Gameplay.Modules.BigWorld;

public class GroundIKLockFootTransmitArgs : BaseTransmitArgs
{
	public bool active;

	public int index;

	public override void OnReset()
	{
		active = false;
		index = 0;
		base.OnReset();
	}
}
