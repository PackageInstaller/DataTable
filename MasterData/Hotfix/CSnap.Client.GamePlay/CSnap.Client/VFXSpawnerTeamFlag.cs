using System;

namespace CSnap.Client;

[Flags]
public enum VFXSpawnerTeamFlag
{
	Player = 1,
	Teammate = 2,
	Enemy = 4
}
