using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum EKiboSummonSrcType
{
	None = 0,
	SelfSummon = 1,
	EnemySummon = 2,
	NpcSummon = 4,
	NetSummon = 0x400,
	LocalSummon = SelfSummon | EnemySummon | NpcSummon
}
