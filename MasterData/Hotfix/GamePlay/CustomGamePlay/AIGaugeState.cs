using System;

namespace CustomGamePlay;

[Flags]
public enum AIGaugeState : byte
{
	None = 0,
	LowIncrease = 1,
	Decrease = 2,
	FastIncrease = 4,
	Increase = LowIncrease | FastIncrease
}
