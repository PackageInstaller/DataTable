using System.Collections.Generic;

namespace Lens.Framework.Utility;

public interface ICombatNumericalUnit
{
	int entityId { get; }

	int configId { get; }

	string configName { get; }

	int level { get; }

	int playerId { get; }

	int entityType { get; }

	int aliveState { get; }

	int campType { get; }

	bool isLocalLogic { get; }

	int ownSkillId { get; }

	ICombatNumericalUnit owner { get; }

	int unitId { get; }

	float LocalHp { get; }

	float maxHp { get; }

	float sp { get; }

	float OverHeal { get; }

	float weaknessPoint { get; }

	float preBreakThreshold { get; }

	bool canBreak { get; }

	bool forceBreak { get; }

	bool lockBreakWeakPoint { get; }

	int lockHpPercent { get; }

	int lockTotalHpPercent { get; }

	int lockHpFullPercent { get; }

	int hpIndex { get; }

	int hpCount { get; }

	int star { get; }

	int curSkillId { get; }

	float chargingTime { get; }

	IReadOnlyDictionary<int, int> consumePackElementCount { get; }

	bool inWeakState { get; }

	bool IsSummon { get; }

	bool isDead { get; }

	bool IsValid();

	void InvokeOnCommonDamageRecordHandler(IDamageRecord damageRecord);

	void InvokeOnWeakPointChangeHandler(ICombatNumericalUnit unit);

	void InvokeOnUncommonDamageRecordHandler(IDamageRecord damageRecord);

	float GetTotalHp();

	float GetTotalMaxHp();

	float GetLinkDmg();

	IBattlePropertyData GetBattlePropertyData(int propertyId);

	void SetHp(float hp);

	bool SetWeaknessPoint(float value, bool force = false);

	void SetOverHeal(float value);

	float GetBattlePropertyCurrentValue(int propertyId, bool isRatio, List<int> tags);

	int GetElementTotalLayer(int elementId);

	IFormulaElement GetExistElement(int elementId);

	bool HasTargetElementType(int damageElementalType);

	ISkillTargetRecord GetSkillTargetRecord(int skillId);

	float GetHitValue(ICombatNumericalUnit source, ICombatNumericalUnit attacker);

	float GetHitValue(ICombatNumericalUnit source);

	void RemoveHitRecord(ICombatNumericalUnit source, int clearEventType);

	float GetTotalConsumeByElementConfig(ulong elementUniqueId);

	float GetBloodDecayCount(int elementId);

	IDamageRecord DealDamage(ICombatNumericalUnit source, float damage, IFormulaElement element, int damageType, int damageElementalType, int skillGroupId, bool isCritical, int shieldId = -1, int extraValue = 0);

	void HealDamage(float value, ICombatNumericalUnit healer);

	bool ShieldHitValue(ICombatNumericalUnit executor, ICombatNumericalUnit source, int outputType1, int outputType2, ref int outputDamage, int skillGroupId, bool isCritical, IFormulaElement element);

	bool ShieldOutputValue(ICombatNumericalUnit executor, ICombatNumericalUnit source, int outputType1, int outputType2, ref int outputDamage, int skillGroupId, bool isCritical, IFormulaElement element, float restraintValue);

	float ShieldOutputValue();

	ICombatNumericalUnit GetConsumeRecordOwner(ICombatNumericalUnit player);
}
