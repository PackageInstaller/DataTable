using System.Collections.Generic;

namespace Lens.Framework.Utility;

public interface IAliveData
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

	IEntityHandle owner { get; }

	object unitConfig { get; }

	float LocalHp { get; }

	float maxHp { get; }

	float sp { get; }

	float OverHeal { get; }

	float weaknessPoint { get; }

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

	float GetTotalHp();

	float GetTotalMaxHp();

	IBattlePropertyData GetBattlePropertyData(int propertyId);

	void SetHp(float hp);

	bool SetWeaknessPoint(float value, bool force = false);

	void SetOverHeal(float value);

	float GetBattlePropertyCurrentValue(int propertyId, bool isRatio, IReadOnlyList<int> tags);

	int GetElementTotalLayer(int elementId);

	IFormulaElement GetExistElement(int elementId);

	bool HasTargetElementType(int damageElementalType);

	ISkillTargetRecord GetSkillTargetRecord(int skillId);

	float GetHitValue(IAliveData source, IAliveData attacker);

	float GetHitValue(IAliveData source);

	void RemoveHitRecord(IAliveData source, int clearEventType);

	float GetTotalConsumeByElementConfig(ulong elementUniqueId);

	float GetBloodDecayCount(int elementId);

	IDamageRecord DealDamage(IEntityHandle source, float damage, IFormulaElement element, int damageType, int damageElementalType, int skillGroupId, bool isCritical, int shieldId = -1, int extraValue = 0);

	void HealDamage(float value, IAliveData healer);

	bool ShieldHitValue(IEntityHandle executor, IEntityHandle source, int outputType1, int outputType2, ref int outputDamage, int skillGroupId, bool isCritical, IFormulaElement element);

	bool ShieldOutputValue(IEntityHandle executor, IEntityHandle source, int outputType1, int outputType2, ref int outputDamage, int skillGroupId, bool isCritical, IFormulaElement element, float restraintValue);

	float ShieldOutputValue();

	IAliveData GetConsumeRecordOwner(IEntityHandle player);
}
