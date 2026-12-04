using System;

namespace CSnap.Core;

[Flags]
public enum CheckGoToFightingDragonMask
{
	None = 0,
	CheckIsFightingDragon = 1,
	CheckHasDragonCanFight = 2,
	CheckNotInDragonArea = 4,
	CheckCurTargetNotPawn = 8,
	CheckTurretNotBeAttacked = 0x10,
	CheckDragonAreaTeammate = 0x20,
	CheckChooseFightDragon = 0x40,
	CheckBeAttackNow = 0x80
}
