using System;

namespace CustomGamePlay;

[Flags]
public enum EFireColliderHardness
{
	None = 0,
	Normal = 1,
	Weak = 2,
	Hard = 4,
	Additive = 8,
	LeftArm = 0x10,
	RightArm = 0x20,
	LeftLeg = 0x40,
	RightLeg = 0x80,
	Extra = 0x100,
	Head = 0x200,
	NormalPart = 0x400,
	Armor = 0x800,
	NoneArm = LeftArm | RightArm
}
