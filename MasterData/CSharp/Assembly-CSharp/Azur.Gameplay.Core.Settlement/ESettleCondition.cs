using System;

namespace Azur.Gameplay.Core.Settlement;

[Flags]
public enum ESettleCondition : long
{
	None = 0L,
	SkillEnd = 1L
}
