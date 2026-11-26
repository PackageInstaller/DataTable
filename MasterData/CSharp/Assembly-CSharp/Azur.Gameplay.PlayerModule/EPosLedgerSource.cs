using System;

namespace Azur.Gameplay.PlayerModule;

[Flags]
public enum EPosLedgerSource
{
	None = 0,
	ServerSync = 1,
	ServerSceneBirth = 2,
	ClientSceneBirth = 4,
	ClientPostTransfer = 8,
	SwitchControl = 0x10,
	Mount = 0x20,
	Photo = 0x40,
	LiveControlling = 0x80,
	Any = -1
}
