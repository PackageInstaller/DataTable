using System;

[Flags]
public enum IJEMFHANPMA
{
	Start = 0,
	TimelineEffects = 1,
	MagicField = 2,
	BuffEffects = 4,
	Timeline = 8,
	UltraSkill = 0x10,
	SpeicalSkill = 0x40,
	AllDone = TimelineEffects | MagicField | BuffEffects | Timeline | UltraSkill | SpeicalSkill
}
