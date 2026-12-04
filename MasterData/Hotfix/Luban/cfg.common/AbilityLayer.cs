using System;

namespace cfg.common;

[Flags]
public enum AbilityLayer
{
	None = 0,
	LeftHand = 1,
	RightHand = 2,
	LowerBody = 4,
	UpperBody = LeftHand | RightHand,
	FullBody = UpperBody | LowerBody
}
