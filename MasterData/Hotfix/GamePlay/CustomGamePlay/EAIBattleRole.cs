using System;

namespace CustomGamePlay;

[Flags]
public enum EAIBattleRole
{
	None = 0,
	IgnorePlayerAbsoluteArea = 1,
	IgnoreAbsoluteArea = 2,
	NoConsumeFireNum = 4,
	Engager = 0x400,
	Ambuser = 0x800,
	Defender = 0x1000,
	Sentry = 0x100000,
	FireAuth = 0x200000,
	Firing = 0x400000
}
