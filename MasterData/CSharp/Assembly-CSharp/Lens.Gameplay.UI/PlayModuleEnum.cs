using System;

namespace Lens.Gameplay.UI;

[Flags]
public enum PlayModuleEnum
{
	None = 0,
	BigWorld = 1,
	HomeScene = 2,
	Dungeon = 4,
	Interim = 8,
	Meeting = 0x10,
	DormScene = 0x20,
	Rogue = 0x40,
	MultiDungeon = 0x80,
	Abbys = 0x100,
	DungeonTask = 0x200,
	HomeStoryScene = 0x400,
	CultTrial = 0x800,
	Battle = 0x8000,
	Playable = 0x10000,
	PetCatchAim = 0x20000,
	All = BigWorld | HomeScene | Dungeon | Interim | Meeting | DormScene | Rogue | MultiDungeon | Abbys | DungeonTask | HomeStoryScene | CultTrial,
	AllExceptDorm = 0xBDF,
	AllExceptHomeDorm = 0xBDD,
	AllExceptRogue = 0xFBF,
	AllExceptAbbys = 0xEFF,
	BothDungeon = 0x284
}
