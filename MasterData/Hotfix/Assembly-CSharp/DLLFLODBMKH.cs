using System;

[Flags]
public enum DLLFLODBMKH
{
	None = 0,
	FreezeCombatTarget = 1,
	SuppressVisionTargetUpdate = 2,
	SuppressDamageRetarget = 4,
	SuppressDamagePosition = 8
}
