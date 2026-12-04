using System;

namespace IQIGame.Onigao.GamePlay;

[Flags]
public enum EDamageType
{
	None = 0,
	Default = 1,
	Physical = 2,
	Magic = 4,
	Ice = 8,
	Fire = 0x10,
	Electricity = 0x20
}
