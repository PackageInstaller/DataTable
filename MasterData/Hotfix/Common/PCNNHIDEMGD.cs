using System;

[Flags]
public enum PCNNHIDEMGD
{
	eNone = 0,
	eTriggerBirth = 1,
	eTriggerDie = 2,
	eTriggerResult = 4,
	eTriggerOverlay = 8,
	eTriggerTransfer = 0x10
}
