using System;

namespace Gameplay.Modules.BigWorld.Core.Enum;

[Flags]
public enum EHeroBattleTag
{
	None = 0,
	EnemyDebuff = 2,
	Defendse = 4,
	Controller = 8,
	AllyBuff = 0x10,
	Healer = 0x20,
	Dots = 0x40,
	Attacker = 0x80,
	Helper = 0x100,
	Breaker = 0x200,
	SBreaker = 0x400,
	NormalAttacker = 0x800,
	SkillAttacker = 0x1000
}
