using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum EFsmRotationModeType : uint
{
	None = 0u,
	OrientToMovement = 2u,
	OrientToCameraViewDirection = 4u,
	OrientWithRootMotion = 8u,
	Custom = 0x10u,
	OrientWithCurve = 0x20u,
	RailDirection = 0x40u,
	All = uint.MaxValue
}
