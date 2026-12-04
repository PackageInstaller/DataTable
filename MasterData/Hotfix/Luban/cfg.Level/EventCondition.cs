using System;

namespace cfg.Level;

[Flags]
public enum EventCondition
{
	AllKill = 0,
	KillTargetObject = 1,
	KillTargetTypeObject = 2,
	MoveToTarget = KillTargetObject | KillTargetTypeObject,
	GuardTarget = 4,
	OccupationArea = KillTargetObject | GuardTarget,
	InteractStateChange = KillTargetTypeObject | GuardTarget,
	TimeCount = MoveToTarget | GuardTarget,
	CheckAreaPlayerNumGreater = 8,
	CheckAreaPlayerNumLess = KillTargetObject | CheckAreaPlayerNumGreater,
	CheckAreaEnemyNumGreater = KillTargetTypeObject | CheckAreaPlayerNumGreater,
	CheckAreaEnemyNumLess = MoveToTarget | CheckAreaPlayerNumGreater,
	StrongHoldStateChange = GuardTarget | CheckAreaPlayerNumGreater
}
