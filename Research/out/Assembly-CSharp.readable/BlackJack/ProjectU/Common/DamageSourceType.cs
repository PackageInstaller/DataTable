using System;

namespace BlackJack.ProjectU.Common;

[Flags]
public enum DamageSourceType
{
	None = 0,
	Skill = 1,
	Buff = 2,
	ShareHp = 4
}
