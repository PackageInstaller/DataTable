using System;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EEntityType
{
	None = 0,
	Hero = 1,
	KiBoBoss = 2,
	KiBoAiFriend = 3,
	[Obsolete]
	Formation = 4,
	[Obsolete("已弃用")]
	Throwable = 5,
	Item = 6,
	[Obsolete]
	Summon = 8,
	[Obsolete]
	AICommander = 9,
	Player = 10,
	Pet = 11,
	Mount = 13,
	Monster = 14,
	GM = 15,
	BigWorldPet = 16,
	Independent = 17,
	KiBoMonster = 18,
	BattleField = 19,
	Bullet = 20,
	HomePet = 21,
	Playthrough = 22,
	RandomEvtObj = 23,
	KiBo = 24,
	KiBoPVEField = 25,
	DefenseTower = 26,
	BaseTower = 27,
	PhotoEntity = 28,
	ControllableEntity = 29,
	KiBoNpcEntity = 30,
	DefaultAvatarHero = 41,
	NPC = 31,
	WorldItem = 32,
	BreakableItem = 33,
	PuzzleItem = 34,
	VehicleItem = 36,
	MoveVehicleItem = 37,
	UIHeroEntity = 35,
	UIPetEntity = 38,
	HomeObject = 50,
	HomeDrop = 51,
	HomeDormFurniture = 52,
	DynaTerrain = 53,
	HomeShowPet = 54,
	KiBoRingNpcEntity = 61,
	WeatherEntity = 62
}
