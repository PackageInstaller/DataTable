using System;

namespace IQIGame.Onigao.GamePlay;

[Flags]
public enum EBattleFunction
{
	None = 0,
	Move = 2,
	Skill = 4,
	StanBy = 8,
	Skip = 0x10,
	Accelerate = 0x20,
	Auto = 0x40,
	Detail = 0x80,
	Setting = 0x100,
	All = -1
}
