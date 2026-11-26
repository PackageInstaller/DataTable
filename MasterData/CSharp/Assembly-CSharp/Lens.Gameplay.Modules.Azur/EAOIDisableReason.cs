using System;

namespace Lens.Gameplay.Modules.Azur;

[Flags]
public enum EAOIDisableReason
{
	None = 0,
	GM = 1,
	Battle = 2,
	KiboDuel = 4,
	PurifySimulator = 8,
	Blueprint = 0x10,
	WorldPlayable = 0x20
}
