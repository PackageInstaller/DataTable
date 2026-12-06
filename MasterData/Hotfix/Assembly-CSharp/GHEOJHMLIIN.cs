using System;

[Flags]
public enum GHEOJHMLIIN : uint
{
	None = 0u,
	Aim = 2u,
	Shoot = 4u,
	Reload = 8u,
	Skill = 0x10u,
	Throw = 0x20u,
	UseItem = 0x40u,
	Move = 0x80u,
	Run = 0x100u,
	Roll = 0x200u,
	Interact = 0x400u
}
