using System;

namespace CustomGamePlay;

public interface IBeAttackAble
{
	Action<ApplyDamageInfo>? OnTakenDamage { get; set; }

	void OnTakenDamageActor(ApplyDamageInfo damageInfo);

	void OnTakenDamageActor_Client(ApplyDamageInfo damageInfo);

	void OnTakenPointDamageActor(ApplyPointDamageInfo pointDamageInfo);

	void OnTakenRadialDamageActor(ApplyRadialDamageInfo radialDamageInfo);

	void OnKilled(BattleKillNotifyKeyMsg msg);

	void OnRespawn();
}
