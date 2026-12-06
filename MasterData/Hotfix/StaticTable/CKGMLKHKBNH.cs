using Google.Protobuf.Reflection;

public enum CKGMLKHKBNH
{
	[OriginalName("DzCarState_none")]
	None = 0,
	[OriginalName("unactivated_state")]
	UnactivatedState = 1,
	[OriginalName("off_state")]
	OffState = 2,
	[OriginalName("standby_state")]
	StandbyState = 4,
	[OriginalName("running_state")]
	RunningState = 8,
	[OriginalName("overload_state")]
	OverloadState = 0x10,
	[OriginalName("dead_state")]
	DeadState = 0x20,
	[OriginalName("short_circuit_state")]
	ShortCircuitState = 0x40,
	[OriginalName("over_state")]
	OverState = 0x80,
	[OriginalName("revert_state")]
	RevertState = 0x100
}
