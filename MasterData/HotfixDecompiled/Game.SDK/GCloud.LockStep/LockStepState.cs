namespace GCloud.LockStep
{
	public enum LockStepState
	{
		None = -1,
		Fighting,
		Reconnecting,
		Reconnected,
		StayInQueue,
		Error
	}
}
