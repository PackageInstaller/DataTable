using CSnap.Gameplay;
using CustomGamePlay;

namespace CSnap.Client;

public abstract class MonsterBaseLogicSocket : EntityActorLogicSocket, IKillAction
{
	protected MonsterEntityActor4Client monsterEntityActor => (MonsterEntityActor4Client)EntityActor;

	public virtual void OnKilled(BattleKillNotifyKeyMsg msg)
	{
	}

	public virtual void OnTakenDamage()
	{
	}
}
