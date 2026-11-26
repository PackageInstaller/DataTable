namespace Lens.Gameplay.Modules.BigWorld;

public class ArmIKLockClothWeightTransmitArgs : BaseTransmitArgs
{
	public float leftWeight;

	public float rightWeight;

	public override void OnReset()
	{
		base.OnReset();
		leftWeight = 0f;
		rightWeight = 0f;
	}
}
