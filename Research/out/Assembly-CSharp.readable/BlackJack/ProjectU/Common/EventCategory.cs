using System;

namespace BlackJack.ProjectU.Common;

[Flags]
public enum EventCategory
{
	Invalid = 0,
	Basic = 1,
	Character = 2,
	Guild = 4,
	FaBao = 8,
	SBSect = 0x10,
	SouShen = 0x20,
	Xiyou = 0x40,
	StarShift = 0x80,
	GDTribulation = 0x100,
	EquipSeparator = 0x200,
	All = Basic | Character | Guild | FaBao | SBSect | SouShen | Xiyou | StarShift | GDTribulation | EquipSeparator
}
