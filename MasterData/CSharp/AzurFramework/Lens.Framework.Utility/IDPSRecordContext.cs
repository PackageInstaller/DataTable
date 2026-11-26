namespace Lens.Framework.Utility;

public interface IDPSRecordContext
{
	int skillId { get; set; }

	int elementId { get; set; }

	float damage { get; set; }

	float rDamage { get; set; }

	float atk { get; set; }

	float pDef { get; set; }

	float mDef { get; set; }

	float pDmgUp { get; set; }

	float pDefUp { get; set; }

	float phyDmgUp { get; set; }

	float phyDef { get; set; }

	float magDmgUp { get; set; }

	float magDef { get; set; }

	float dmgUp { get; set; }

	float sDmgUp { get; set; }

	float critDmg { get; set; }

	float critDef { get; set; }

	bool isCritical { get; set; }

	float criticalValue { get; set; }

	float realCriValue { get; set; }

	int criticalRandom { get; set; }

	float criticalRateDef { get; set; }

	float masteryCriValue { get; set; }

	float skillDmgUp { get; set; }

	float weaknessRatioUp { get; set; }

	float restraintValue { get; set; }

	float attackerRestraintDamageRate { get; set; }

	float executorBeRestraintDamageRate { get; set; }

	float restraintDamageRate { get; set; }

	string formula { get; set; }

	float baseAtk { get; set; }

	bool isBreakState { get; set; }

	float breakDmgUp { get; set; }

	float breakDirectDmgUp { get; set; }

	float mastery { get; set; }

	float masteryConstant { get; set; }

	int damageType { get; set; }

	int damageElementalType { get; set; }

	float weaknessDamageRate { get; set; }

	float weaknessSkillDmgUp { get; set; }

	float weaknessTypeDmgUp { get; set; }

	float weaknessDmgUp { get; set; }

	float breakValue { get; set; }

	float minBreakValue { get; set; }

	float maxBreakValue { get; set; }

	float levelpressure { get; set; }

	bool isMasteryCrit { get; set; }

	float breakAbility { get; set; }

	float breakLevelPressure { get; set; }

	int hitInterruptionLevel { get; set; }

	int interruptionLevel { get; set; }

	bool isShielded { get; set; }

	float shieldedValue { get; set; }

	bool isLockBlood { get; set; }

	string hpLockDesc { get; set; }

	float hpRequested { get; set; }

	float hpBefore { get; set; }

	float miscellaneous { get; set; }

	ulong elementUniqueId { get; set; }

	string appendixCategory { get; set; }

	string appendixDetails { get; set; }

	void OutputRecordContext(int attackerLevel, int executorLevel, int attackerEntityId, int executorEntityId, int sourceEntityId);

	void OutputRealRecordContext(int attackerLevel);

	void OutputAppendixContext(int attackerEntityId, int executorEntityId);
}
