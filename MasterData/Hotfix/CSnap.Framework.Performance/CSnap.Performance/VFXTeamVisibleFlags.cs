using System;

namespace CSnap.Performance;

[Flags]
public enum VFXTeamVisibleFlags
{
	None = 0,
	Player = 1,
	Teammate = 2,
	Enemy = 4,
	All = Player | Teammate | Enemy
}
