using System;

namespace CSnap.Client;

[Flags]
public enum ePlayerSpcStat : short
{
	None = 0,
	InDragonArea = 1,
	InBigDragonArea = 2
}
