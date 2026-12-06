using System;

namespace GF2.Data;

[Flags]
public enum SpecialTargetTag
{
	NONE = 0,
	ATTACK_FIRST = 2,
	DEFEND_FIRST = 4,
	MOVE_FIRST = 8,
	GRID_IN_OUT = 0x10
}
