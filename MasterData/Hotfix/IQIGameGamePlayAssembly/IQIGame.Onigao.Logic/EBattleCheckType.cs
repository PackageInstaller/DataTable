using System;

namespace IQIGame.Onigao.Logic;

[Flags]
public enum EBattleCheckType
{
	None = 0,
	TurnStart = 1,
	TurnEnd = 2,
	UnitDead = 4,
	Damage = 8,
	RoundEnd = 0x10,
	CastSkill = 0x20,
	Guide = 0x40,
	NextWave = 0x80,
	NextStage = 0x100
}
