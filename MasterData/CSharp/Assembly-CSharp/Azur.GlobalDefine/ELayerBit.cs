using System;

namespace Azur.GlobalDefine;

[Flags]
public enum ELayerBit
{
	None = 0,
	Default = 1,
	Transparent_FX = 2,
	Ignore_Raycast = 4,
	Water = 0x10,
	UI = 0x20,
	FX = 0x40,
	Character = 0x80,
	Editor_Temp = 0x100,
	WorldUnit = 0x200,
	Air_Wall = 0x400,
	Billboard = 0x800,
	Terrain = 0x1000,
	Hidden = 0x2000,
	Brush = 0x4000,
	UI_TopLayer = 0x8000,
	UI_3D = 0x10000,
	SDFAO = 0x20000,
	Timeline = 0x40000,
	Photo = 0x100000,
	Home = 0x200000,
	Audio_Trigger = 0x400000,
	Audio_Obstruction = 0x800000,
	IKOnly = 0x1000000,
	Special_Hit = 0x4000000,
	UI_PersistentLayer = 0x20000000,
	KiboDuelSimpleTerrain = 0x40000000,
	Character_Hit = int.MinValue,
	All = -1
}
