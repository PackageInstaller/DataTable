namespace GCloud.LockStep
{
	[Flags]
	public enum LockStepBroadcastFlag
	{
		None = 0,
		Subscribe = 1,
		GameServerOnly = 2,
		DuplicateUpstream = 0x10,
		DuplicateDownstream = 0x20,
		DownstreamReliable = 0x40
	}
}
