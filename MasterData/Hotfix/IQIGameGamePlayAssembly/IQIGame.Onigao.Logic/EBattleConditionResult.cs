using System;

namespace IQIGame.Onigao.Logic;

[Flags]
public enum EBattleConditionResult
{
	None = 0,
	RedSuccess = 1,
	BlueSuccess = 2,
	NextWave = 4,
	NextStage = 8,
	Bubble = 0x10,
	ChangeSkillOrder = 0x20
}
