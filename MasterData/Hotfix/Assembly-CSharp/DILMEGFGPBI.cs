using System;

[Flags]
public enum DILMEGFGPBI : uint
{
	None = 0u,
	Born = 2u,
	Stand = 4u,
	Move = 8u,
	Run = 0x10u,
	Roll = 0x20u,
	Tac = 0x40u,
	Shoot = 0x80u,
	Reload = 0x100u,
	Throw = 0x200u,
	UseESItem = 0x400u,
	HalfSkill = 0x800u,
	Skill = 0x1000u,
	KnockBack = 0x2000u,
	Stun = 0x4000u,
	Fall = 0x8000u,
	Interact = 0x10000u,
	Grapple = 0x20000u,
	Dying = 0x40000u,
	Death = 0x80000u,
	FullBodyTurn = 0x100000u,
	Aim = 0x200000u
}
