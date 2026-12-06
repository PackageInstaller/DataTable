using System;

[Flags]
public enum BLENIJGJIDN
{
	eEnemy = 1,
	eFriend = 2,
	eNeutral = 4,
	eTarget = 8,
	eSelf = 0x10,
	eGrid = 0x20,
	eRefindBySelect = 0x40,
	eInteraction = 0x80,
	eUnEntity = 0x100,
	eMagicFieldMoudle = 0x200,
	eRangeSelf = 0x400
}
