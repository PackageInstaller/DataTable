using System;

namespace Azur.Gameplay.CommonCounter;

[Flags]
public enum EPlayableCommonCounterMode
{
	None = 0,
	Current = 1,
	Target = 2,
	Combo = 4,
	BestCombo = 8,
	BestHistory = 0x10,
	All = Current | Target | Combo | BestCombo | BestHistory
}
