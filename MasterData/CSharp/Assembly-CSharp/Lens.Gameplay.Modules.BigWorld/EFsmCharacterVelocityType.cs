using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum EFsmCharacterVelocityType : uint
{
	None = 0u,
	RootMotion = 1u,
	Logic = 2u,
	Curve = 4u,
	Translate = 8u,
	Forward = 0x10u,
	RailMove = 0x20u,
	All = uint.MaxValue
}
