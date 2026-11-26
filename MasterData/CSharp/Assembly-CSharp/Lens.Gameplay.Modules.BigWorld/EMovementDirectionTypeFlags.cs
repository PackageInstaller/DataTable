using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum EMovementDirectionTypeFlags
{
	Rocker = 2,
	NavAgent = 4,
	AI = 8,
	RemoteControlled = 0x10,
	Rail = 0x20,
	OperaReplay = 0x40,
	LocalControlled = 0x80,
	All = -1
}
