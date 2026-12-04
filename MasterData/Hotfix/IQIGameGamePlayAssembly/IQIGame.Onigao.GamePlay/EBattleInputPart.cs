using System;

namespace IQIGame.Onigao.GamePlay;

[Flags]
public enum EBattleInputPart
{
	None = 0,
	Joystick = 2,
	SkillSlot1 = 4,
	SkillSlot2 = 8,
	SkillSlot3 = 0x10,
	SkillSlot4 = 0x20,
	SkillPet = 0x40,
	StanBy = 0x80,
	Skip = 0x100,
	Accelerate = 0x200,
	Auto = 0x400,
	Detail = 0x800,
	Setting = 0x1000,
	All = -1
}
