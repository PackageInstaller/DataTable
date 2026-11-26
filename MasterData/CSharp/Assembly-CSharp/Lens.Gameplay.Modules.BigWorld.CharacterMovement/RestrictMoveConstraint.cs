using System;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

[Flags]
public enum RestrictMoveConstraint
{
	None = 0,
	ConstrainXZAxis = 2,
	WaterConstrainXZAxis = 4,
	ConstrainYDownAxis = 8,
	ConstrainYUpAxis = 0x10,
	WaterConstrainYDownAxis = 0x20,
	FlyCorrectionYAxis = 0x40,
	NavmeshConstrain = 0x80
}
