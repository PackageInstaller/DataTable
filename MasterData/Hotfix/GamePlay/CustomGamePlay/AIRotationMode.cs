using System;

namespace CustomGamePlay;

[Serializable]
public enum AIRotationMode
{
	Velocity,
	LookingDirection,
	Aiming,
	AlignWithControlRotation
}
