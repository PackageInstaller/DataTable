using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public interface ICombatBeAttackAble
{
	bool CanTakeDamageNow(World world, Entity entity, ref DamageSettlementContext damageSettlementContext);

	void CalcFinalDamage(World world, ApplyDamageInfo damageInfo, ref DamageSettlementContext damageSettlementContext);

	void ApplyFinalDamage(ApplyDamageInfo takeDamageInfo, ref DamageSettlementContext damageSettlementContext);

	bool CanKillEntity(ApplyDamageInfo takeDamageInfo);

	void OnKilled_Server(EntityDeathBroadData _broadData, BattleKillNotifyKeyMsg msg);

	void OnKilled_Client(BattleKillNotifyKeyMsg msg);

	bool CanTakeHealNow();

	void ApplyFinalHeal(ApplyHealInfo applyHealInfo);

	int GetKillScore();

	void KilledByDamage(ApplyDamageInfo takeDamageInfo);

	bool IsAttackableToAoe();

	bool IsBlockAoeCheck();
}
