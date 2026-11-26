using System;

namespace Azur.Gameplay.WorldPlayable;

[Flags]
public enum EPlayableUIModule
{
	None = 0,
	Timer = 1,
	Counter = 2,
	ChallengeStart = 4,
	ChallengeResult = 8,
	PopupText = 0x10,
	SkipTip = 0x20,
	Scoreboard = 0x40,
	CommonSettle = 0x80,
	SegmentRewards = 0x100,
	Effect = 0x200
}
