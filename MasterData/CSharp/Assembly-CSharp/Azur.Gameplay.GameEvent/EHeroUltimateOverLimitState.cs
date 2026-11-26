using System;

namespace Azur.Gameplay.GameEvent;

[Flags]
public enum EHeroUltimateOverLimitState
{
	None = 0,
	ClickOverLimit = 1,
	LongPressOverLimit = 2
}
