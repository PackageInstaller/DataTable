using System;

namespace Lens.Gameplay.Modules.Azur;

[Flags]
public enum EAOIItemBusinessShowReason
{
	None = 0,
	Playable = 1,
	Time = 2,
	Task = 4,
	GM = 8,
	CommonCondition = 0x10
}
