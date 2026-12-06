using System;

[Flags]
public enum PNPHCOMDJDL
{
	eNone = 0,
	eMove = 1,
	eRunOver = 2,
	eFly = 4,
	eClimb = 8,
	eJumpDown = 0x10,
	eDefault = eMove | eFly
}
