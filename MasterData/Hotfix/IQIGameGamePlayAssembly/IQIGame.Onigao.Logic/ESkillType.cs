using System;

namespace IQIGame.Onigao.Logic;

[Flags]
public enum ESkillType
{
	None = 0,
	NorAtk = 2,
	Skill = 4,
	BigSkill = 8,
	Passive = 0x10,
	PetSkill = 0x20,
	ComboSkill = 0x40
}
