using System;

namespace Gameplay.Modules.BigWorld;

[Flags]
public enum EAILayer
{
	None = 0,
	Default = 1,
	Water = 0x10,
	Character = 0x80,
	WorldUnit = 0x200,
	AirWall = 0xA,
	Terrain = 0xC,
	HeightLimit = 0x20000,
	Photo = 0x100000,
	Home = 0x200000,
	SpecialHit = 0x4000000,
	KiboDuelSimpleTerrain = 0x40000000,
	CharacterHit = int.MinValue
}
