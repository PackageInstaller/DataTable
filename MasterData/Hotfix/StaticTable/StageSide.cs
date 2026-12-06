using System;

[Flags]
public enum StageSide
{
	NAN = 0,
	Player1 = 1,
	Player2 = 2,
	Player3 = 4,
	Player4 = 8,
	Player5 = 0x10
}
