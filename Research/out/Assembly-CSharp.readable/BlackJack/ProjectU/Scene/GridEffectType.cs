using System;

namespace BlackJack.ProjectU.Scene;

[Flags]
public enum GridEffectType
{
	None = 0,
	SkillDirHurtRange = 1,
	Activable = 2,
	Active = 4,
	Attackable = 8,
	SkillHurtRange = 0x10,
	SkillCureRange = 0x20,
	SkillMoveRange = 0x40,
	MineSetup = 0x80,
	MineSetupArrow = 0x100,
	EnemySetup = 0x200,
	EnemySetupArrow = 0x400,
	SpecialSkillSign1 = 0x800,
	DynamicSetUp = 0x1000
}
