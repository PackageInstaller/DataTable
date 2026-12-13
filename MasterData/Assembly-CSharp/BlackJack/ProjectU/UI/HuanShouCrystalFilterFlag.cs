using System;

namespace BlackJack.ProjectU.UI;

[Flags]
public enum HuanShouCrystalFilterFlag
{
	SeasonReset = 1,
	NoSeasonReset = 2,
	Equipped = 4,
	NotEquipped = 8,
	Locked = 0x10,
	NotLocked = 0x20,
	Fire = 0x40,
	Ice = 0x80,
	Electricity = 0x100,
	Light = 0x200,
	Shadow = 0x400,
	Dusk = 0x800,
	EvolveStage1 = 0x1000,
	EvolveStage2 = 0x2000,
	EvolveStage3 = 0x4000,
	EvolveStage4 = 0x8000,
	CrystalKindA = 0x10000,
	CrystalKindB = 0x20000,
	CrystalKindC = 0x40000
}
