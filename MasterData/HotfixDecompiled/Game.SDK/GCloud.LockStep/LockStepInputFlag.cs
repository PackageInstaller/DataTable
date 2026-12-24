namespace GCloud.LockStep
{
	[Flags]
	public enum LockStepInputFlag
	{
		None = 0,
		Subscribe = 1,
		DuplicateUpstream = 0x10
	}
}
