using System;

namespace Azur.Gameplay.WorldElapse;

[Flags]
public enum ETimePauseFlag : long
{
	None = 0L,
	AzurWorld = 1L,
	TimeTick = 2L,
	TimeChange = 4L,
	UnitLogic = 8L,
	Monster = 0x10L,
	Player = 0x20L,
	Effect = 0x40L,
	Animator = 0x80L,
	BattleSkill = 0x100L,
	BattleState = 0x200L,
	AI = 0x400L,
	TimeClock = 0x800L,
	TaskLogic = 0x1000L,
	Sound = 0x2000L,
	BGM = 0x4000L,
	All = -1L,
	AllWithoutTimeChange = ~TimeChange,
	OnlyTime = 6L,
	LockTime = 0x806L,
	OnlyTick = TimeTick,
	CatchPet = 0x110L,
	OnlyAI = AI,
	StoryTimeLine = 0xF1AL
}
