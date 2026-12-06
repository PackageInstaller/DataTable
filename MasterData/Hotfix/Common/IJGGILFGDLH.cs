using System;

[Flags]
public enum IJGGILFGDLH
{
	Ignore = 0,
	Cooling = 1,
	UsageCount = 2,
	RoleState = 4,
	AffectRange = 8,
	UseOccupy = 0x10,
	UseAdditionRange = 0x20,
	All = Cooling | UsageCount | RoleState,
	ExceptColling = RoleState
}
