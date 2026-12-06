using System;

[Flags]
public enum HGJDECBFOBJ
{
	eNone = 0,
	eBuff = 1,
	eDebuff = 2,
	ePassive = 4,
	eOther = 8,
	eMark = 0x10,
	eBreakDelaySkill = 0x40,
	eTools = 0x400
}
