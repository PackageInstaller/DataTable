using System;

[Flags]
public enum BCCOKHKIOOI
{
	Player = 1,
	PresetPlayer = 2,
	Enemy = 4,
	MultiPartRole = 8,
	SummonEntity = 0x10,
	SummonNoEntity = 0x20
}
