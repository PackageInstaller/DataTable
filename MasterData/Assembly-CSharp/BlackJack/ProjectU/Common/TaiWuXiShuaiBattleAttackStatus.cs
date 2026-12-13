using System;

namespace BlackJack.ProjectU.Common;

[Flags]
public enum TaiWuXiShuaiBattleAttackStatus
{
	None = 0,
	Critical = 1,
	Parry = 2,
	Counter = 4
}
