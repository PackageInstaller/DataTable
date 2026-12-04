using System;

namespace IQIGame.Onigao.Logic;

[Flags]
public enum EWorldDirection
{
	None = 0,
	North = 1,
	East = 2,
	South = 4,
	West = 8,
	All = North | East | South | West
}
