using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum ECollisionLayer
{
	None = 0,
	Physical = 1,
	Magic = 2,
	Melee = 4,
	Range = 8,
	Throwable = 0x10,
	Barrier = 0x20,
	All = -1
}
