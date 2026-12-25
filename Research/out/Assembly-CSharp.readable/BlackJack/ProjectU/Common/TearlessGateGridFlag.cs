using System;

namespace BlackJack.ProjectU.Common;

[Flags]
public enum TearlessGateGridFlag
{
	None = 0,
	ForbidPlaceEvent = 1,
	CanSkip = 2
}
