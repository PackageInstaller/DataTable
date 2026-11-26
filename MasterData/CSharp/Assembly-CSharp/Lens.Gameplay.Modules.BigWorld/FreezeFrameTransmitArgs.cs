namespace Lens.Gameplay.Modules.BigWorld;

public class FreezeFrameTransmitArgs : BaseTransmitArgs
{
	public float speed;

	public override void OnReset()
	{
		speed = 1f;
		base.OnReset();
	}
}
