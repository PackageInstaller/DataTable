using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum StatePriorityMask
{
	None = 0,
	Lod0 = 1,
	Lod1 = 2,
	Lod2 = 4,
	Lod3 = 8,
	Lod4 = 0x10,
	All = -1
}
