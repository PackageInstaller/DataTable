using System;

[Flags]
public enum JCCBDPBBNJP
{
	Hurt = 1,
	Heal = 2,
	Buff = 4,
	Debuff = 8,
	Fire = 0x10,
	ManualSkill = 0x20,
	SuperSkill = 0x40,
	BattleFieldSkill = 0x80,
	Movement = 0x100,
	Sheild = 0x200,
	GMSkill = 0x400,
	LoseControl = 0x800,
	Special = 0x1000
}
