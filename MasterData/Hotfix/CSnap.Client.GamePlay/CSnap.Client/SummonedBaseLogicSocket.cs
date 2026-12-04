using CSnap.Gameplay;

namespace CSnap.Client;

public abstract class SummonedBaseLogicSocket : EntityActorLogicSocket
{
	protected SummonedEntityActor4Client summonedEntityActor => EntityActor as SummonedEntityActor4Client;

	public virtual void OnKilled()
	{
	}

	public virtual void OnTakeDamage()
	{
	}
}
