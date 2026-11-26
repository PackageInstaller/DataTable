namespace Lens.Gameplay.Modules.BigWorld;

public class ChangeEffectSpeedArgs : BaseTransmitArgs
{
	public float speed;

	public bool resume;

	public override void OnReset()
	{
		speed = 0f;
		resume = false;
		base.OnReset();
	}
}
