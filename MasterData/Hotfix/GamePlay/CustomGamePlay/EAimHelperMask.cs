using System;

namespace CustomGamePlay;

[Flags]
public enum EAimHelperMask
{
	None = 0,
	InteractMask = 1,
	Place1Mask = 2,
	Place2Mask = 4,
	Place3Mask = 8
}
