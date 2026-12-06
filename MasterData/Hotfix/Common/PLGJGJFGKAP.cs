using System;

[Flags]
public enum PLGJGJFGKAP
{
	None = 0,
	CanNotMove = 1,
	CanNotSelectable = 2,
	CanNotDead = 4,
	DoNotApplyCoverAddition = 8,
	UnControl = 0x10,
	CoveredState = 0x20,
	HealMute = 0x40,
	CanNotTranslateByHostile = 0x80,
	CanNotRecoverPotential = 0x100,
	CannotBeInterrupt = 0x200,
	CanNotGetWill = 0x400,
	CanNotMakeSuppress = 0x800,
	RealInvisible = 0x1000,
	CanNotBeSuppressed = 0x2000,
	CanNotBeBlockMoveByEnemies = 0x4000,
	LockedWeakenElement = 0x8000,
	CanNotTranslateByFriendly = 0x10000,
	TransferDamage2NextDamage = 0x20000,
	SupportSkillNotEnergy = 0x40000,
	LockRotation = 0x80000,
	NotAllowedToBoard = 0x100000,
	NotAccumulateAction = 0x200000,
	FreezeAndDisableWeakenState = 0x400000
}
