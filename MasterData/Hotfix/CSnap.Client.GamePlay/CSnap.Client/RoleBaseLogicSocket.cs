using CSnap.Gameplay;

namespace CSnap.Client;

public abstract class RoleBaseLogicSocket : EntityActorLogicSocket
{
	protected RoleEntityActor4Client roleEntityActor => (RoleEntityActor4Client)EntityActor;
}
