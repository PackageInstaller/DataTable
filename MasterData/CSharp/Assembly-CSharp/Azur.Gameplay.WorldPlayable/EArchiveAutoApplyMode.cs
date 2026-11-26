using System;

namespace Azur.Gameplay.WorldPlayable;

[Flags]
public enum EArchiveAutoApplyMode : uint
{
	None = 0u,
	PlayableUnitNodeCreate = 2u,
	PlayableUnitNodeCreated = 4u,
	PlayableStart = 8u
}
