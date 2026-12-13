using System;

namespace BlackJack.ProjectU.Common;

[Flags]
public enum BattleMode
{
	BanPick = 1,
	PlayOff = 2,
	BO3 = 4,
	Practice = 8
}
