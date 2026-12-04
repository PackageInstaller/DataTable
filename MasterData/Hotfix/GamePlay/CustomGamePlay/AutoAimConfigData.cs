namespace CustomGamePlay;

public struct AutoAimConfigData
{
	public float Distance = 100f;

	public float RotationSpeed = 150f;

	public EAutoAimLockType AutoAimLockType = EAutoAimLockType.BestTarget;

	public EAutoAimActiveType AutoAimActiveType = EAutoAimActiveType.FireInput;

	public AutoAimConfigData()
	{
	}
}
