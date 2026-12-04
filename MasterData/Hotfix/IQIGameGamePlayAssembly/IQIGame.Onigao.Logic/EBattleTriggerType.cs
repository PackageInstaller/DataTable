namespace IQIGame.Onigao.Logic;

public enum EBattleTriggerType
{
	Min,
	Battle_BattleStart,
	Battle_RoundStart,
	Battle_TurnStart,
	Battle_SkillExecuteState,
	Battle_TurnEnd,
	Battle_RoundEnd,
	Battle_BattleEnd,
	Battle_ExecuteSkill,
	Battle_ExecuteSkillComplete,
	Battle_SkillDamage,
	Battle_SkillDamageBefore,
	Battle_SkillEffectTempModify,
	Battle_TriggerCombo,
	Battle_SkillCure,
	Battle_BeforeDamage,
	Battle_AddBuff,
	Battle_AddBuffAfter,
	Battle_RemoveBuff,
	Battle_DestroyBuff,
	Battle_BuffDamage,
	Battle_UnitDie,
	Battle_UnitDying,
	Battle_WeaknessBreak,
	Battle_SetCustomProperty,
	Battle_SkillFirstEffectiveTargetSelected,
	Max
}
