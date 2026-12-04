using System;

namespace FPathFollowingResultFlags;

[Flags]
public enum Type
{
	None = 0,
	Success = 1,
	Blocked = 2,
	OffPath = 4,
	UserAbort = 8,
	OwnerFinished = 0x10,
	InvalidPath = 0x20,
	MovementStop = 0x40,
	NewRequest = 0x80,
	ForcedScript = 0x100,
	AlreadyAtGoal = 0x200,
	FirstGameplayFlagShift = Blocked | UserAbort,
	UserAbortFlagMask = ~(Success | Blocked | OffPath)
}
