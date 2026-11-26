using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum EColliderDefinitionType
{
	[Obsolete("Use Default instead")]
	DefaultNull = 0,
	Default = 1,
	Player = 2,
	NormalMonster = 4,
	BossMonster = 8,
	SmallPet = 0x10,
	BigPet = 0x20,
	SmallObstacle = 0x40,
	BigObstacle = 0x80,
	Terrain = 0x100,
	Wall = 0x200,
	Pierce = 0x400,
	Blocked = 0x800,
	AirWall = 0x1000,
	PierceAirWall = 0x2000,
	PierceObstacle = 0x4000,
	WorldMonster = 0x8000,
	HomePet = 0x10000,
	KiBo = 0x20000,
	Npc = 0x40000,
	HomeObject = 0x80000,
	KiBoAirWall = 0x100000,
	SoftAirWall = 0x200000,
	ReboundObstacle = 0x400000,
	KiBoStartLimitWall = 0x800000,
	AllyShield = 0x1000000,
	PhantomPlayer = 0x2000000,
	PhantomPenetratable = 0x4000000
}
