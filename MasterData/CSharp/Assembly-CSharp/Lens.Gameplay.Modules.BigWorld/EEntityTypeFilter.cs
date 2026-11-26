using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum EEntityTypeFilter : long
{
	NONE = 0L,
	Hero = 2L,
	KiBoBoss = 4L,
	KiBoMonster = 0x40000L,
	KiBoAiFriend = 8L,
	Formation = 0x10L,
	Throwable = 0x20L,
	Independent = 0x20000L,
	Item = 0x40L,
	Summon = 0x100L,
	Pet = 0x800L,
	Monster = 0x4000L,
	GM = 0x8000L,
	BigWorldPet = 0x10000L,
	NPC = 0x80000000L,
	WorldItem = 0x100000000L,
	KiBo = 0x1000000L,
	DefenseTower = 0x4000000L,
	BaseTower = 0x8000000L,
	Mount = 0x2000L,
	PuzzleItem = 0x400000000L,
	BreakableItem = 0x200000000L,
	Bullet = 0x100000L,
	Player = 0x400L,
	ControllableEntity = 0x20000000L,
	KiBoNpcEntity = 0x40000000L,
	KiBoRingNpcEntity = 0x2000000000000000L,
	Alive = Hero | KiBoBoss | KiBoMonster | KiBoAiFriend | Independent | Item | Summon | Pet | Monster | GM | BigWorldPet | NPC | WorldItem | KiBo | DefenseTower | BaseTower | Mount | PuzzleItem | BreakableItem | Bullet | Player | ControllableEntity | KiBoNpcEntity | KiBoRingNpcEntity,
	SyncEntity = 0x1044002L,
	DpsRecord = 0xD044806L,
	ALL = -1L
}
