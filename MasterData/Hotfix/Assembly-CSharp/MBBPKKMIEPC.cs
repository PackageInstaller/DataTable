using System;

[Flags]
public enum MBBPKKMIEPC
{
	kNone = 0,
	kStunned = 1,
	kDelayDie = 2,
	kSleep = 8,
	kForceStand = 0x20,
	Turret = 0x40,
	kShatter = 0x80,
	kFrozen = 0x100
}
