using System;

namespace cfg.Level;

[Flags]
public enum NavigationType
{
	None = 0,
	Trigger = 1,
	Guard = 2,
	Monster = Trigger | Guard,
	Drop = 4,
	Build = Trigger | Drop,
	Effect = Guard | Drop,
	ConstLocation = Monster | Drop,
	OccupationArea = 8
}
