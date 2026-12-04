using System;

namespace IQIGame.Onigao.Logic;

[Flags]
public enum EBattleMapObstructType
{
	None = 0,
	Role = 1,
	OutSide = 2,
	All = -1
}
