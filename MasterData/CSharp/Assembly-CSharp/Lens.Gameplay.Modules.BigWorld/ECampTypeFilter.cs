using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum ECampTypeFilter
{
	NONE = 0,
	Monster = 2,
	Player = 4,
	Neutrality = 8,
	Nature = 0x10,
	Red = 0x20,
	Blue = 0x40,
	Monster2 = 0x80,
	OtherPlayer = 0x100,
	ALL = 0xFF
}
